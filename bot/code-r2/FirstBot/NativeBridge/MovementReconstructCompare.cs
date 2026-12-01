using System.Runtime.InteropServices;
using System.Text.Json;
using DeadworksManaged.Api;

namespace MetaBot.NativeBridge;

// N1_MOVE_RECONSTRUCT_COMPARE=1 (default OFF): benchmark comparison of our movement
// reconstruction with Valve's own UpdateMovement on PURE-VALVE bots.
//
// For every usercmd of a bot whose brain is Valve's (the AI flag on), it hands botcore.dll
// the command Valve's motor built (forward/left axes, button states 1 and 3) and the brain
// and pawn pointers. botcore reads the brain read-only, runs src/reconstructed_movement.cpp
// on the same inputs and logs N1_MOVE_RECON rows and N1_MOVE_RECON_SUMMARY every 10 s of
// game time (native/botcore/include/botcore_move_compare.h). Nothing here or in botcore
// writes game state, issues an order or changes a usercmd.
//
// It needs N1_NATIVE_BRIDGE_DLL (the botcore.dll path) and refuses to run alongside the
// driving bridge (N1_NATIVE_BRIDGE=1): the comparison is of Valve's brain, not ours.
// N1_MOVE_RECONSTRUCT_COMPARE_ROWS=all logs one row per usercmd instead of mismatches and
// 4 Hz samples.
public sealed unsafe class MovementReconstructCompare : DeadworksPluginBase
{
    public const string EnabledVariable = "N1_MOVE_RECONSTRUCT_COMPARE";
    public const string RowsVariable = "N1_MOVE_RECONSTRUCT_COMPARE_ROWS";
    private const string ReceiptTag = "N1_MOVE_RECON_BIND";
    private const uint AbiVersion = 2;
    private const uint ButtonsPresent = 0x1;
    private const uint AllRows = 0x1;
    private const float DefaultStepHeight = 24.0f;  // 0xb911a0 without hero VData: see the scope doc, section 6

    [StructLayout(LayoutKind.Sequential)]
    private struct Observation
    {
        public uint StructSize;
        public int Slot;
        public int Tick;
        public float Time;
        public float StepHeight;
        public float ForwardMove;
        public float LeftMove;
        public uint Flags;
        public ulong ButtonState1;
        public ulong ButtonState3;
        public ulong Brain;
        public ulong Pawn;
    }

    private nint _library;
    private delegate* unmanaged<uint> _abiVersion;
    private delegate* unmanaged<delegate* unmanaged<byte*, byte*, void>, uint, int> _start;
    private delegate* unmanaged<Observation*, void> _observe;
    private delegate* unmanaged<void> _stop;
    private bool _running;

    public override string Name => "MovementReconstructCompare";

    public override void OnLoad(bool isReload)
    {
        if (Environment.GetEnvironmentVariable(EnabledVariable) != "1")
            return;
        if (Environment.GetEnvironmentVariable(NativeBridgeSettings.EnabledVariable) == "1")
        {
            Emit(new { @event = "refused", reason = "N1_NATIVE_BRIDGE=1: the comparison observes pure-Valve bots only" });
            return;
        }
        if (NativeFieldReader.Refusal is { } refusal)
        {
            Emit(new { @event = "refused", reason = refusal });
            return;
        }
        string? path = Environment.GetEnvironmentVariable(NativeBridgeSettings.DllVariable);
        if (string.IsNullOrWhiteSpace(path) || !Path.IsPathFullyQualified(path))
        {
            Emit(new { @event = "refused", reason = "N1_NATIVE_BRIDGE_DLL must be an absolute path to botcore.dll" });
            return;
        }
        try
        {
            _library = NativeLibrary.Load(path);
            _abiVersion = (delegate* unmanaged<uint>)NativeLibrary.GetExport(_library, "botcore_move_compare_abi_version");
            _start = (delegate* unmanaged<delegate* unmanaged<byte*, byte*, void>, uint, int>)NativeLibrary.GetExport(_library, "botcore_move_compare_start");
            _observe = (delegate* unmanaged<Observation*, void>)NativeLibrary.GetExport(_library, "botcore_move_compare_observe");
            _stop = (delegate* unmanaged<void>)NativeLibrary.GetExport(_library, "botcore_move_compare_stop");
        }
        catch (Exception error)
        {
            Emit(new { @event = "refused", dll = path, reason = error.Message });
            Unload();
            return;
        }
        uint version = _abiVersion();
        if (version != AbiVersion)
        {
            Emit(new { @event = "refused", dll = path, reason = $"compare ABI {version}, plugin ABI {AbiVersion}" });
            Unload();
            return;
        }
        uint flags = Environment.GetEnvironmentVariable(RowsVariable) == "all" ? AllRows : 0;
        int status = _start(&Log, flags);  // botcore prints its own bound/refused receipt
        if (status != 0)
        {
            Unload();
            return;
        }
        _running = true;
        Emit(new { @event = "load", dll = path, allRows = flags != 0, isReload, observeOnly = true });
    }

    public override void OnUnload() => Unload();

    public override void OnProcessUsercmds(ProcessUsercmdsEvent e)
    {
        if (!_running || e.Paused)
            return;
        try
        {
            // Valve's motor only builds commands while its brain is on.
            if (!GameRules.IsValid || !Bots.AiEnabled)
                return;
            var pawn = Players.FromSlot(e.PlayerSlot)?.GetHeroPawn();
            if (pawn is not { IsValid: true } || pawn.BotBrain is not { IsValid: true } brain ||
                brain.Handle == IntPtr.Zero || pawn.Handle == IntPtr.Zero)
                return;
            foreach (CCitadelUserCmdPB cmd in e.Usercmds)
            {
                CBaseUserCmdPB? input = cmd.Base;
                Observation o = new()
                {
                    StructSize = (uint)sizeof(Observation),
                    Slot = e.PlayerSlot,
                    Tick = GlobalVars.TickCount,
                    Time = GlobalVars.CurTime,
                    StepHeight = DefaultStepHeight,
                    ForwardMove = input?.Forwardmove ?? 0f,
                    LeftMove = input?.Leftmove ?? 0f,
                    ButtonState1 = input?.ButtonsPb?.Buttonstate1 ?? 0,
                    ButtonState3 = input?.ButtonsPb?.Buttonstate3 ?? 0,
                    Flags = input?.ButtonsPb is not null ? ButtonsPresent : 0,
                    Brain = (ulong)brain.Handle,
                    Pawn = (ulong)pawn.Handle,
                };
                _observe(&o);
            }
        }
        catch (Exception error)
        {
            Emit(new { @event = "fault", error = error.GetType().Name + ": " + error.Message });
            Unload();
        }
    }

    [UnmanagedCallersOnly]
    private static void Log(byte* tag, byte* json)
    {
        try
        {
            Console.WriteLine((Marshal.PtrToStringUTF8((nint)tag) ?? "?") + " " + (Marshal.PtrToStringUTF8((nint)json) ?? "{}"));
        }
        catch (Exception)
        {
        }
    }

    private void Unload()
    {
        if (_running && _stop != null)
            _stop();
        _running = false;
        if (_library != 0)
        {
            NativeLibrary.Free(_library);
            _library = 0;
        }
    }

    private static void Emit(object payload) => Console.WriteLine(ReceiptTag + " " + JsonSerializer.Serialize(payload));
}
