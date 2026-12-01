using System.Numerics;
using System.Reflection;
using System.Text.Json;
using DeadworksManaged.Api;

namespace MetaBot.NativeBridge;

// Loads the native bot core (botcore.dll), hands it the host table and forwards the
// game-frame and usercmd callbacks to it. Enabled only by N1_NATIVE_BRIDGE=1.
//
// The bridge drives the bots FirstBot's fixtures seat; FirstBot yields those seats
// (NativeBridgeSeats) and keeps only the seating and its own AI-off guard.
//
// The loader enforces the brain-off invariant before every callback it forwards: if
// Valve's bot brain is on while the bridge is enabled it logs N1_NATIVE_BRIDGE_ABORT,
// unloads the core and stays inert for the rest of the session. It never writes the AI
// flag.
//
// N1_AIM_RECONSTRUCT_OBSERVE=1 (with the bridge off) loads the same DLL for a pure-Valve
// run instead: Valve's brain drives every bot, the loader owns no seat, forwards only the
// game frame, and the core compares each of Valve's own AimUpdate calls with our
// reconstruction (native/botcore/src/aim_observe_hook.h). Nothing is driven; the host's
// actuating entries refuse because Driving stays false.
//
// It derives from DeadworksPluginBase rather than N5PluginBase on purpose: the N5 base
// requires the evidence journal and stops frames when the frame-cost window closes, and
// neither may decide whether the bridge runs.
public sealed class NativeBridgeLoader : DeadworksPluginBase
{
    private const string ReceiptTag = "N1_NATIVE_BRIDGE";
    private const string AbortTag = "N1_NATIVE_BRIDGE_ABORT";

    private NativeBridgeSettings _settings = new();
    private BotcoreLibrary? _library;
    private ConVar? _soloBotMatch;
    private BridgeVerdict? _lastVerdict;
    private LaneGoals? _laneGoals;
    private bool _laneMapChecked;
    private bool _observeOnly;

    public override string Name => "NativeBridgeLoader";

    public override void OnLoad(bool isReload)
    {
        _settings = NativeBridgeSettings.FromEnvironment();
        if (!_settings.Enabled && _settings.AimReconstructObserve)
        {
            LoadObserveOnly(isReload);
            return;
        }
        if (!_settings.Enabled)
            return;
        if (_settings.Problems.Count > 0)
        {
            Emit(ReceiptTag, new { @event = "refused", problems = _settings.Problems });
            return;
        }

        if (_settings.MoveToTestGoal && _settings.GoalMode == BridgeGoalMode.Lane)
        {
            try
            {
                using Stream geometry = Resource(LaneGoals.GeometryResource);
                using Stream guardians = Resource(LaneGoals.GuardianResource);
                _laneGoals = LaneGoals.FromResources(geometry, guardians);
            }
            catch (Exception error)
            {
                Emit(ReceiptTag, new { @event = "refused", goalMode = "lane", error = error.Message });
                return;
            }
        }

        try
        {
            _library = BotcoreLibrary.Load(_settings.DllPath!);
        }
        catch (Exception error)
        {
            Emit(ReceiptTag, new { @event = "refused", dll = _settings.DllPath, error = error.Message });
            return;
        }

        var (aiEnabled, soloBotMatch) = ReadBrainFlags();
        BridgeGuardDecision guard = NativeBridgeGuard.Evaluate(true, aiEnabled, soloBotMatch);
        uint dllAbi = _library.AbiVersion;
        Emit(ReceiptTag, new
        {
            @event = "load",
            dll = _library.Path,
            abiVersion = dllAbi,
            hostAbiVersion = BotcoreAbi.Version,
            aiEnabled,
            soloBotMatch,
            verdict = guard.Verdict.ToString(),
            reason = guard.Reason,
            moveToTestGoal = _settings.MoveToTestGoal,
            goalMode = _settings.GoalMode.ToString(),
            testGoal = Point(_settings.TestGoal),
            laneGeometryMap = _laneGoals?.Map,
            laneGoals = _laneGoals?.Goals.ToDictionary(goal => goal.Key.ToString(), goal => Point(goal.Value)),
            nativeAim = _settings.NativeAim,
            aimReconstructCompare = _settings.AimReconstructCompare,
            aimReconstructDrive = _settings.AimReconstructDrive,
            aimReconstructDrawCapture = _settings.AimReconstructDrawCapture,
            firstBotYieldsSeats = _settings.FirstBotYieldsSeats,
            isReload,
        });

        if (guard.Verdict == BridgeVerdict.Abort)
        {
            Abort(guard, aiEnabled, soloBotMatch);
            return;
        }
        if (dllAbi != BotcoreAbi.Version)
        {
            Emit(ReceiptTag, new { @event = "refused", error = $"DLL ABI {dllAbi}, loader ABI {BotcoreAbi.Version}" });
            Unload();
            return;
        }

        int status = _library.Init(NativeBridgeHost.CreateTable(_settings));
        if (status != BotcoreAbi.Ok)
        {
            Emit(ReceiptTag, new { @event = "refused", error = "botcore_init: " + BotcoreAbi.DescribeStatus(status) });
            Unload();
        }
    }

    // Pure-Valve observe mode: load, check the ABI, init with the observe flag alone.
    private void LoadObserveOnly(bool isReload)
    {
        const string tag = "N1_AIM_RECONSTRUCT_OBSERVE";
        if (_settings.Problems.Count > 0)
        {
            Emit(tag, new { @event = "refused", problems = _settings.Problems });
            return;
        }
        try
        {
            _library = BotcoreLibrary.Load(_settings.DllPath!);
        }
        catch (Exception error)
        {
            Emit(tag, new { @event = "refused", dll = _settings.DllPath, error = error.Message });
            return;
        }
        var (aiEnabled, soloBotMatch) = ReadBrainFlags();
        Emit(tag, new { @event = "load", dll = _library.Path, abiVersion = _library.AbiVersion, hostAbiVersion = BotcoreAbi.Version, aiEnabled, soloBotMatch, isReload });
        if (_library.AbiVersion != BotcoreAbi.Version)
        {
            Emit(tag, new { @event = "refused", error = $"DLL ABI {_library.AbiVersion}, loader ABI {BotcoreAbi.Version}" });
            Unload();
            return;
        }
        NativeBridgeSettings observeOnly = _settings with
        {
            MoveToTestGoal = false,
            GoalMode = BridgeGoalMode.Fixed,
            NativeAim = false,
            AimReconstructCompare = false,
            AimReconstructDrive = false,
            AimReconstructDrawCapture = false,
        };
        int status = _library.Init(NativeBridgeHost.CreateTable(observeOnly));
        if (status != BotcoreAbi.Ok)
        {
            Emit(tag, new { @event = "refused", error = "botcore_init: " + BotcoreAbi.DescribeStatus(status) });
            Unload();
            return;
        }
        _observeOnly = true;
    }

    public override void OnUnload() => Unload();

    public override void OnStartupServer()
    {
        // Player slots do not survive a map change. Ownership and Driving are re-established
        // on the next game frame.
        NativeBridgeHost.Reset();
        NativeBridgeHost.LaneGoals = null;
        _laneMapChecked = false;
    }

    public override void OnGameFrame(bool simulating, bool firstTick, bool lastTick)
    {
        if (_observeOnly && _library is { Initialized: true })
        {
            _library.Frame(BotcoreAbi.NewFrame(GlobalVars.TickCount, GlobalVars.CurTime, GlobalVars.FrameTime,
                simulating ? BotcoreAbi.FrameSimulating : 0));
            return;
        }
        if (_library is not { Initialized: true } || !CheckGuard())
            return;
        ApplyLaneGoalsForMap();
        if (NativeBridgeHost.RefreshOwned())
            Emit(ReceiptTag, new { @event = "owned", slots = NativeBridgeHost.Owned, tick = GlobalVars.TickCount });
        uint flags = (simulating ? BotcoreAbi.FrameSimulating : 0) |
                     (firstTick ? BotcoreAbi.FrameFirstTick : 0) |
                     (lastTick ? BotcoreAbi.FrameLastTick : 0);
        _library.Frame(BotcoreAbi.NewFrame(GlobalVars.TickCount, GlobalVars.CurTime, GlobalVars.FrameTime, flags));
    }

    public override void OnProcessUsercmds(ProcessUsercmdsEvent e)
    {
        if (_observeOnly || _library is not { Initialized: true } || e.Paused || !NativeBridgeHost.IsOwned(e.PlayerSlot) || !CheckGuard())
            return;
        foreach (CCitadelUserCmdPB cmd in e.Usercmds)
        {
            BotcoreUsercmd native = NativeBridgeHost.ReadUsercmd(cmd);
            bool claimed;
            NativeBridgeHost.BeginUsercmd(e.PlayerSlot, cmd);
            try
            {
                claimed = _library.Usercmd(e.PlayerSlot, ref native);
            }
            finally
            {
                NativeBridgeHost.EndUsercmd();
            }
            if (claimed)
                NativeBridgeHost.WriteUsercmd(native, cmd);
        }
    }

    // Re-reads both brain flags. Returns true only while our bot may drive.
    private bool CheckGuard()
    {
        var (aiEnabled, soloBotMatch) = ReadBrainFlags();
        BridgeGuardDecision guard = NativeBridgeGuard.Evaluate(true, aiEnabled, soloBotMatch);
        if (guard.Verdict != _lastVerdict)
        {
            _lastVerdict = guard.Verdict;
            Emit(ReceiptTag, new { @event = "guard", verdict = guard.Verdict.ToString(), reason = guard.Reason, aiEnabled, soloBotMatch, tick = GlobalVars.TickCount });
        }
        if (guard.Verdict == BridgeVerdict.Abort)
        {
            Abort(guard, aiEnabled, soloBotMatch);
            return false;
        }
        NativeBridgeHost.Driving = guard.Verdict == BridgeVerdict.Drive;
        return NativeBridgeHost.Driving;
    }

    // A failed read counts as unavailable, which holds the bridge without aborting it.
    private (bool? AiEnabled, bool? SoloBotMatch) ReadBrainFlags()
    {
        bool? aiEnabled = null;
        bool? soloBotMatch = null;
        try
        {
            if (GameRules.IsValid)
                aiEnabled = Bots.AiEnabled;
        }
        catch (Exception)
        {
            aiEnabled = null;
        }
        try
        {
            _soloBotMatch ??= ConVar.Find("citadel_solo_bot_match");
            soloBotMatch = _soloBotMatch?.GetBool();
        }
        catch (Exception)
        {
            soloBotMatch = null;
        }
        return (aiEnabled, soloBotMatch);
    }

    private void Abort(BridgeGuardDecision guard, bool? aiEnabled, bool? soloBotMatch)
    {
        NativeBridgeHost.Driving = false;
        Emit(AbortTag, new
        {
            reason = guard.Reason,
            aiEnabled,
            soloBotMatch,
            action = "our bot will not drive this session; the AI flag was not changed",
        });
        Unload();
    }

    // Lane goals are used only on the map their geometry was recorded on.
    private void ApplyLaneGoalsForMap()
    {
        if (_laneGoals is null || _laneMapChecked)
            return;
        _laneMapChecked = true;
        string map = Server.MapName;
        if (map != _laneGoals.Map)
        {
            NativeBridgeHost.LaneGoals = null;
            Emit(ReceiptTag, new { @event = "refused", goalMode = "lane", error = $"lane geometry is for {_laneGoals.Map}, the map is {map}; no bot gets a goal" });
            return;
        }
        NativeBridgeHost.LaneGoals = _laneGoals.Goals;
        Emit(ReceiptTag, new { @event = "lane-goals", map, tick = GlobalVars.TickCount });
    }

    private void Unload()
    {
        // Shut the core down while Driving still reflects the guard, so it can release its orders.
        _library?.Dispose();
        _library = null;
        _observeOnly = false;
        NativeBridgeHost.Reset();
        NativeBridgeHost.LaneGoals = null;
    }

    private static Stream Resource(string name) => Assembly.GetExecutingAssembly().GetManifestResourceStream(name)
        ?? throw new InvalidDataException($"resource {name} is missing");

    private static object? Point(Vector3? value) => value is { } p ? new[] { p.X, p.Y, p.Z } : null;

    private static void Emit(string tag, object payload) => Console.WriteLine(tag + " " + JsonSerializer.Serialize(payload));
}
