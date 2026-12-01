using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using DeadworksManaged.Api;

namespace MetaBot.NativeBridge;

// The development implementation of the bot core's execution interface: the botcore
// host table, backed by the Deadworks API. Each entry is an [UnmanagedCallersOnly] static
// method that botcore.dll calls on the game thread.
//
// Actuating entries (move_to, stop, apply_movement) refuse unless the loader has set
// Driving, which it does only while the brain-off guard passes.
internal static unsafe class NativeBridgeHost
{
    private const int Refused = 0;
    private const int Issued = 1;

    private static readonly List<int> OwnedSlots = [];
    private static int s_usercmdSlot = -1;
    private static CCitadelUserCmdPB? s_usercmd;

    public static bool Driving { get; set; }

    // Lane id to goal, for N1_NATIVE_BRIDGE_GOAL_MODE=lane; null in fixed mode.
    public static IReadOnlyDictionary<int, Vector3>? LaneGoals { get; set; }

    public static IReadOnlyList<int> Owned => OwnedSlots;

    public static BotcoreHostTable CreateTable(NativeBridgeSettings settings) => new()
    {
        StructSize = (uint)sizeof(BotcoreHostTable),
        ConfigFlags = (settings.MoveToTestGoal ? BotcoreAbi.ConfigMoveToTestGoal : 0) |
                      (settings.NativeAim ? BotcoreAbi.ConfigNativeAim : 0) |
                      (settings.GoalMode == BridgeGoalMode.Lane ? BotcoreAbi.ConfigGoalsFromHost : 0) |
                      (settings.AimReconstructCompare ? BotcoreAbi.ConfigAimReconstructCompare : 0) |
                      (settings.AimReconstructDrive ? BotcoreAbi.ConfigAimReconstructDrive : 0) |
                      (settings.AimReconstructObserve ? BotcoreAbi.ConfigAimReconstructObserve : 0) |
                      (settings.AimReconstructDrawCapture ? BotcoreAbi.ConfigAimReconstructDrawCapture : 0),
        TestGoal = new BotcoreVec3(settings.TestGoal ?? Vector3.Zero),
        Log = &Log,
        GetOwnedBots = &GetOwnedBots,
        FindPath = &FindPath,
        MoveTo = &MoveTo,
        Stop = &Stop,
        GetSchedule = &GetSchedule,
        ApplyMovement = &ApplyMovement,
        EmitReceipt = &EmitReceipt,
        GetHeroes = &GetHeroes,
        GetNativeObjects = &GetNativeObjects,
        SetEnemy = &SetEnemy,
        GetEntityPosition = &GetEntityPosition,
    };

    // The bridge owns every bot FirstBot's fixtures seated (BotOwnership); FirstBot yields
    // them (NativeBridgeSeats). Returns true when the set of owned slots changed.
    public static bool RefreshOwned()
    {
        var slots = new List<int>();
        foreach (uint handle in BotOwnership.Snapshot())
        {
            if (CBaseEntity.FromHandle<CCitadelPlayerPawn>(handle) is { IsValid: true, Controller: { } controller })
                slots.Add(controller.Slot);
        }
        slots.Sort();
        if (slots.SequenceEqual(OwnedSlots))
            return false;
        OwnedSlots.Clear();
        OwnedSlots.AddRange(slots);
        return true;
    }

    public static bool IsOwned(int slot) => OwnedSlots.Contains(slot);

    public static void Reset()
    {
        OwnedSlots.Clear();
        Driving = false;
        EndUsercmd();
    }

    // Marks `cmd` as the usercmd being processed for `slot`, the only command
    // apply_movement may write.
    public static void BeginUsercmd(int slot, CCitadelUserCmdPB cmd)
    {
        s_usercmdSlot = slot;
        s_usercmd = cmd;
    }

    public static void EndUsercmd()
    {
        s_usercmdSlot = -1;
        s_usercmd = null;
    }

    public static BotcoreUsercmd ReadUsercmd(CCitadelUserCmdPB cmd)
    {
        BotcoreUsercmd value = BotcoreAbi.NewUsercmd();
        if (cmd.Base is not { } input)
            return value;
        value.ForwardMove = input.Forwardmove;
        value.LeftMove = input.Leftmove;
        if (input.Viewangles is { } angles)
            value.ViewAngles = new BotcoreVec3 { X = angles.X, Y = angles.Y, Z = angles.Z };
        if (input.ButtonsPb is { } buttons)
        {
            value.ButtonState1 = buttons.Buttonstate1;
            value.ButtonState2 = buttons.Buttonstate2;
            value.ButtonState3 = buttons.Buttonstate3;
        }
        return value;
    }

    public static void WriteUsercmd(in BotcoreUsercmd value, CCitadelUserCmdPB cmd)
    {
        CBaseUserCmdPB input = cmd.Base ??= new CBaseUserCmdPB();
        input.Forwardmove = value.ForwardMove;
        input.Leftmove = value.LeftMove;
        CMsgQAngle angles = input.Viewangles ??= new CMsgQAngle();
        angles.X = value.ViewAngles.X;
        angles.Y = value.ViewAngles.Y;
        angles.Z = value.ViewAngles.Z;
        CInButtonStatePB buttons = input.ButtonsPb ??= new CInButtonStatePB();
        buttons.Buttonstate1 = value.ButtonState1;
        buttons.Buttonstate2 = value.ButtonState2;
        buttons.Buttonstate3 = value.ButtonState3;
    }

    private static CCitadelPlayerPawn? HeroPawn(int slot) =>
        IsOwned(slot) ? Players.FromSlot(slot)?.GetHeroPawn() : null;

    private static CCitadelPlayerBotNPCBrain? Brain(int slot) => HeroPawn(slot)?.BotBrain;

    [UnmanagedCallersOnly]
    private static void Log(int level, byte* message)
    {
        try
        {
            string text = Marshal.PtrToStringUTF8((nint)message) ?? "";
            string name = level switch
            {
                BotcoreAbi.LogWarning => "warning",
                BotcoreAbi.LogError => "error",
                _ => "info",
            };
            Console.WriteLine("N1_NATIVE_BRIDGE_CORE " + JsonSerializer.Serialize(new { level = name, message = text }));
        }
        catch (Exception error)
        {
            Fault(nameof(Log), error);
        }
    }

    // The core formats the JSON; the host only frames the line.
    [UnmanagedCallersOnly]
    private static void EmitReceipt(byte* tag, byte* json)
    {
        try
        {
            Console.WriteLine(Marshal.PtrToStringUTF8((nint)tag) + " " + Marshal.PtrToStringUTF8((nint)json));
        }
        catch (Exception error)
        {
            Fault(nameof(EmitReceipt), error);
        }
    }

    [UnmanagedCallersOnly]
    private static int GetOwnedBots(BotcoreBotState* output, int capacity)
    {
        try
        {
            int written = 0;
            int total = 0;
            foreach (int slot in OwnedSlots)
            {
                CCitadelPlayerPawn? pawn = HeroPawn(slot);
                if (pawn is not { IsValid: true })
                    continue;
                total++;
                if (written >= capacity)
                    continue;
                int lane = (int)pawn.BotLane;
                bool hasGoal = LaneGoals is { } goals && goals.ContainsKey(lane);
                output[written++] = new BotcoreBotState
                {
                    Slot = slot,
                    PawnHandle = pawn.EntityHandle,
                    Team = pawn.TeamNum,
                    Flags = (pawn.IsAlive ? BotcoreAbi.BotAlive : 0) | (pawn.BotBrain is not null ? BotcoreAbi.BotHasBrain : 0) |
                            (hasGoal ? BotcoreAbi.BotHasGoal : 0),
                    Lane = lane,
                    Position = new BotcoreVec3(pawn.Position),
                    EyePosition = new BotcoreVec3(pawn.EyePosition),
                    EyeAngles = new BotcoreVec3(pawn.EyeAngles),
                    Goal = hasGoal ? new BotcoreVec3(LaneGoals![lane]) : default,
                };
            }
            return total;
        }
        catch (Exception error)
        {
            Fault(nameof(GetOwnedBots), error);
            return 0;
        }
    }

    [UnmanagedCallersOnly]
    private static int GetHeroes(BotcoreHero* output, int capacity)
    {
        try
        {
            int total = 0;
            foreach (CCitadelPlayerPawn pawn in Players.GetAllPawns())
            {
                if (!pawn.IsValid)
                    continue;
                if (total < capacity)
                {
                    output[total] = new BotcoreHero
                    {
                        Handle = pawn.EntityHandle,
                        Team = pawn.TeamNum,
                        Position = new BotcoreVec3(pawn.Position),
                        EyePosition = new BotcoreVec3(pawn.EyePosition),
                        Flags = pawn.IsAlive ? BotcoreAbi.HeroAlive : 0,
                    };
                }
                total++;
            }
            return total;
        }
        catch (Exception error)
        {
            Fault(nameof(GetHeroes), error);
            return 0;
        }
    }

    // The brain and pawn objects the native aim binding works on. Re-resolved on every call.
    [UnmanagedCallersOnly]
    private static int GetNativeObjects(int slot, void** brain, void** pawn)
    {
        try
        {
            *brain = null;
            *pawn = null;
            if (!Driving || HeroPawn(slot) is not { IsValid: true } hero || hero.BotBrain is not { IsValid: true } botBrain)
                return Refused;
            nint brainPointer = botBrain.Handle;
            nint pawnPointer = hero.Handle;
            if (brainPointer == 0 || pawnPointer == 0)
                return Refused;
            *brain = (void*)brainPointer;
            *pawn = (void*)pawnPointer;
            return Issued;
        }
        catch (Exception error)
        {
            Fault(nameof(GetNativeObjects), error);
            return Refused;
        }
    }

    [UnmanagedCallersOnly]
    private static int SetEnemy(int slot, uint enemyHandle)
    {
        try
        {
            if (!Driving || Brain(slot) is not { } brain)
                return Refused;
            CBaseEntity? enemy = enemyHandle == BotcoreAbi.NoHandle ? null : CBaseEntity.FromHandle(enemyHandle);
            if (enemyHandle != BotcoreAbi.NoHandle && enemy is not { IsValid: true })
                return Refused;
            brain.SetEnemy(enemy!);
            return Issued;
        }
        catch (Exception error)
        {
            Fault(nameof(SetEnemy), error);
            return Refused;
        }
    }

    [UnmanagedCallersOnly]
    private static int GetEntityPosition(uint handle, BotcoreVec3* output)
    {
        try
        {
            if (handle == BotcoreAbi.NoHandle || CBaseEntity.FromHandle(handle) is not { IsValid: true } entity)
                return Refused;
            *output = new BotcoreVec3(entity.Position);
            return Issued;
        }
        catch (Exception error)
        {
            Fault(nameof(GetEntityPosition), error);
            return Refused;
        }
    }

    [UnmanagedCallersOnly]
    private static int FindPath(int slot, BotcoreVec3* start, BotcoreVec3* goal, BotcoreVec3* waypoints, int capacity, float* length)
    {
        try
        {
            if (HeroPawn(slot) is not { } pawn)
                return -1;
            // Both ends must lie on the nav mesh.
            if (Nav.GetNearestPoint(start->ToVector3()) is not { } from || Nav.GetNearestPoint(goal->ToVector3()) is not { } to)
                return -1;
            if (Nav.FindPath(from, to, pawn, allowPartial: false, simplify: true) is not { } path)
                return -1;
            int count = path.Waypoints.Count;
            for (int i = 0; i < Math.Min(count, capacity); i++)
                waypoints[i] = new BotcoreVec3(path.Waypoints[i].Position);
            *length = path.Length;
            return count;
        }
        catch (Exception error)
        {
            Fault(nameof(FindPath), error);
            return -1;
        }
    }

    [UnmanagedCallersOnly]
    private static int MoveTo(int slot, BotcoreVec3* goal, int run, float tolerance)
    {
        try
        {
            if (!Driving || Brain(slot) is not { } brain)
                return Refused;
            brain.MoveTo(goal->ToVector3(), run != 0, tolerance);
            return Issued;
        }
        catch (Exception error)
        {
            Fault(nameof(MoveTo), error);
            return Refused;
        }
    }

    [UnmanagedCallersOnly]
    private static int Stop(int slot)
    {
        try
        {
            if (!Driving || Brain(slot) is not { } brain)
                return Refused;
            brain.Stop(instant: false);
            return Issued;
        }
        catch (Exception error)
        {
            Fault(nameof(Stop), error);
            return Refused;
        }
    }

    [UnmanagedCallersOnly]
    private static int GetSchedule(int slot, byte* buffer, int capacity)
    {
        try
        {
            if (Brain(slot) is not { } brain)
                return -1;
            string name = brain.Schedule ?? "";
            if (capacity > 0)
            {
                var destination = new Span<byte>(buffer, capacity);
                int written = Encoding.UTF8.GetBytes(name.AsSpan(0, Math.Min(name.Length, capacity - 1)), destination);
                destination[written] = 0;
            }
            return Encoding.UTF8.GetByteCount(name);
        }
        catch (Exception error)
        {
            Fault(nameof(GetSchedule), error);
            return -1;
        }
    }

    [UnmanagedCallersOnly]
    private static int ApplyMovement(int slot, BotcoreVec3* lookAt, BotcoreUsercmd* cmd)
    {
        try
        {
            if (slot != s_usercmdSlot || s_usercmd is null)
                return BotcoreAbi.ApplyNotInUsercmd;
            if (!Driving || Brain(slot) is not { } brain)
                return Refused;
            WriteUsercmd(*cmd, s_usercmd);
            Vector3? look = lookAt is null ? null : lookAt->ToVector3();
            if (!brain.ApplyMovement(s_usercmd, look))
                return Refused;
            *cmd = ReadUsercmd(s_usercmd);
            return Issued;
        }
        catch (Exception error)
        {
            Fault(nameof(ApplyMovement), error);
            return Refused;
        }
    }

    private static void Fault(string entry, Exception error) =>
        Console.WriteLine("N1_NATIVE_BRIDGE_FAULT " + JsonSerializer.Serialize(new { entry, error = error.ToString() }));
}
