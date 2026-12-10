using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using MetaBot.NativeBridge;

// A scripted world behind the botcore host table. Every call the DLL makes is recorded.
internal static unsafe class FakeHost
{
    public sealed record MoveOrder(int Slot, Vector3 Goal, int Run, float Tolerance);

    public static readonly Dictionary<int, BotcoreBotState> Bots = new();
    public static readonly Dictionary<int, string> Schedules = new();
    public static readonly List<string> Logs = [];
    public static readonly List<string> Receipts = [];
    public static readonly List<MoveOrder> MoveOrders = [];
    public static readonly List<int> Stops = [];
    public static readonly List<int> PathQueries = [];
    public static int ApplyCalls;
    public static uint LastApplyStructSize;
    // What the fake movement executor writes.
    public static BotcoreUsercmd ExecutorOutput;

    public static readonly List<uint> EnemiesSet = [];

    public static BotcoreHostTable Table(Vector3 goal, bool move, bool aim = false, bool goalsFromHost = false) => new()
    {
        StructSize = (uint)sizeof(BotcoreHostTable),
        ConfigFlags = (move ? BotcoreAbi.ConfigMoveToTestGoal : 0) | (aim ? BotcoreAbi.ConfigNativeAim : 0) |
                      (goalsFromHost ? BotcoreAbi.ConfigGoalsFromHost : 0),
        TestGoal = new BotcoreVec3(goal),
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

    public static void AddBot(int slot, Vector3 position) => Bots[slot] = new BotcoreBotState
    {
        Slot = slot,
        PawnHandle = (uint)(0x1000 + slot),
        Team = 2,
        Flags = BotcoreAbi.BotAlive | BotcoreAbi.BotHasBrain,
        Position = new BotcoreVec3(position),
        EyePosition = new BotcoreVec3(position + new Vector3(0, 0, 64)),
        EyeAngles = new BotcoreVec3(new Vector3(0, 45, 0)),
    };

    public static void SetGoal(int slot, int lane, Vector3 goal)
    {
        BotcoreBotState bot = Bots[slot];
        bot.Lane = lane;
        bot.Goal = new BotcoreVec3(goal);
        bot.Flags |= BotcoreAbi.BotHasGoal;
        Bots[slot] = bot;
    }

    public static void MoveBot(int slot, Vector3 position)
    {
        BotcoreBotState bot = Bots[slot];
        bot.Position = new BotcoreVec3(position);
        Bots[slot] = bot;
    }

    [UnmanagedCallersOnly]
    private static void Log(int level, byte* message) => Logs.Add($"{level}:{Marshal.PtrToStringUTF8((nint)message)}");

    [UnmanagedCallersOnly]
    private static void EmitReceipt(byte* tag, byte* json) =>
        Receipts.Add(Marshal.PtrToStringUTF8((nint)tag) + " " + Marshal.PtrToStringUTF8((nint)json));

    [UnmanagedCallersOnly]
    private static int GetHeroes(BotcoreHero* output, int capacity) => 0;

    // A process without server.dll has no brain to hand out.
    [UnmanagedCallersOnly]
    private static int GetNativeObjects(int slot, void** brain, void** pawn)
    {
        *brain = null;
        *pawn = null;
        return 0;
    }

    [UnmanagedCallersOnly]
    private static int GetEntityPosition(uint handle, BotcoreVec3* output) => 0;

    [UnmanagedCallersOnly]
    private static int SetEnemy(int slot, uint enemyHandle)
    {
        EnemiesSet.Add(enemyHandle);
        return 1;
    }

    [UnmanagedCallersOnly]
    private static int GetOwnedBots(BotcoreBotState* output, int capacity)
    {
        int i = 0;
        foreach (BotcoreBotState bot in Bots.Values)
        {
            if (i < capacity)
                output[i] = bot;
            i++;
        }
        return Bots.Count;
    }

    [UnmanagedCallersOnly]
    private static int FindPath(int slot, BotcoreVec3* start, BotcoreVec3* goal, BotcoreVec3* waypoints, int capacity, float* length)
    {
        PathQueries.Add(slot);
        if (capacity >= 2)
        {
            waypoints[0] = *start;
            waypoints[1] = *goal;
        }
        *length = Vector3.Distance(start->ToVector3(), goal->ToVector3());
        return 2;
    }

    [UnmanagedCallersOnly]
    private static int MoveTo(int slot, BotcoreVec3* goal, int run, float tolerance)
    {
        MoveOrders.Add(new MoveOrder(slot, goal->ToVector3(), run, tolerance));
        Schedules[slot] = "SCHED_FORCED_GO";  // what CAI_BaseNPC::MoveTo installs
        return 1;
    }

    [UnmanagedCallersOnly]
    private static int Stop(int slot)
    {
        Stops.Add(slot);
        return 1;
    }

    [UnmanagedCallersOnly]
    private static int GetSchedule(int slot, byte* buffer, int capacity)
    {
        if (!Bots.ContainsKey(slot))
            return -1;
        string name = Schedules.GetValueOrDefault(slot, "");
        byte[] bytes = Encoding.UTF8.GetBytes(name);
        int written = Math.Min(bytes.Length, capacity - 1);
        bytes.AsSpan(0, written).CopyTo(new Span<byte>(buffer, capacity));
        buffer[written] = 0;
        return bytes.Length;
    }

    [UnmanagedCallersOnly]
    private static int ApplyMovement(int slot, BotcoreVec3* lookAt, BotcoreUsercmd* cmd)
    {
        ApplyCalls++;
        LastApplyStructSize = cmd->StructSize;
        BotcoreUsercmd output = ExecutorOutput;
        output.StructSize = cmd->StructSize;
        *cmd = output;
        return 1;
    }
}
