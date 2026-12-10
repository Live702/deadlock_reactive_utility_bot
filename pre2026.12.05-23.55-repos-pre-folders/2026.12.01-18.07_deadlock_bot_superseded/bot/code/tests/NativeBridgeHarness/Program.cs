using System.Numerics;
using MetaBot.NativeBridge;

// ABI round trip: loads botcore.dll with FakeHost's table and checks every entry point and
// the movement policy the skeleton implements. Usage: NativeBridgeHarness <path to botcore.dll>
if (args.Length != 1)
{
    Console.Error.WriteLine("usage: NativeBridgeHarness <botcore.dll>");
    return 2;
}

var checks = new Checks();
var goal = new Vector3(1000, 0, 0);
const int Mover = 3;      // starts 1000 u from the goal
const int Arrived = 5;    // starts at the goal
const int Stranger = 9;   // not owned

using (BotcoreLibrary library = BotcoreLibrary.Load(args[0]))
{
    checks.Equal(BotcoreAbi.Version, library.AbiVersion, "DLL reports the loader's ABI version");

    BotcoreHostTable table = FakeHost.Table(goal, move: true);
    checks.Equal(BotcoreAbi.ErrorAbiVersion, library.Init(table, abiVersion: 99), "init rejects another ABI version");
    BotcoreHostTable shortTable = table;
    shortTable.StructSize -= 8;
    checks.Equal(BotcoreAbi.ErrorHostTable, library.Init(shortTable), "init rejects a wrong table size");
    BotcoreHostTable incomplete = table;
    unsafe { incomplete.Stop = null; }
    checks.Equal(BotcoreAbi.ErrorHostTable, library.Init(incomplete), "init rejects a missing function");
    checks.True(!library.Initialized, "rejected inits leave the core stopped");

    FakeHost.AddBot(Mover, Vector3.Zero);
    FakeHost.AddBot(Arrived, goal + new Vector3(30, 0, 0));
    checks.Equal(BotcoreAbi.Ok, library.Init(table), "init succeeds");
    checks.Equal(BotcoreAbi.ErrorAlreadyInitialized, library.Init(table), "second init is refused");
    checks.True(FakeHost.Logs.Any(l => l.Contains($"init abi={BotcoreAbi.Version} moveToTestGoal=true")), "init is logged");

    // Frame: the far bot gets a path receipt and one MoveTo; the bot at the goal gets none.
    library.Frame(BotcoreAbi.NewFrame(tick: 100, curTime: 0f, frameTime: 1 / 64f, BotcoreAbi.FrameSimulating));
    checks.Equal(1, FakeHost.PathQueries.Count(s => s == Mover), "path receipt queried once for the mover");
    checks.Equal(1, FakeHost.MoveOrders.Count, "one MoveTo issued");
    checks.Equal(new FakeHost.MoveOrder(Mover, goal, 1, 40f), FakeHost.MoveOrders[0], "MoveTo carries slot, goal, run and tolerance");
    checks.True(FakeHost.Logs.Any(l => l.Contains($"slot {Arrived} reached its goal")), "bot at the goal is marked arrived");
    checks.True(FakeHost.Logs.Any(l => l.Contains("heartbeat frames=1")), "first frame logs a heartbeat");

    // Usercmd under our FORCED_GO order: Valve's executor output is copied back untouched.
    FakeHost.ExecutorOutput = new BotcoreUsercmd
    {
        ForwardMove = 1f,
        LeftMove = -0.5f,
        ViewAngles = new BotcoreVec3(new Vector3(0, 90, 0)),
        ButtonState1 = 0x8,
        ButtonState2 = 0x8,
        ButtonState3 = 0,
    };
    BotcoreUsercmd cmd = Input();
    checks.True(library.Usercmd(Mover, ref cmd), "mover usercmd is claimed");
    checks.Equal(1, FakeHost.ApplyCalls, "movement executor ran once");
    checks.Equal((uint)48, FakeHost.LastApplyStructSize, "executor received a sized usercmd");
    checks.Equal(1f, cmd.ForwardMove, "forward move round-trips");
    checks.Equal(-0.5f, cmd.LeftMove, "left move round-trips");
    checks.Equal(90f, cmd.ViewAngles.Y, "view yaw round-trips");
    checks.Equal(0x8UL, cmd.ButtonState1, "held buttons round-trip");
    checks.Equal(0x8UL, cmd.ButtonState2, "changed buttons round-trip");
    checks.True(LastReceipt().Contains("\"state\":\"moving\"") && LastReceipt().Contains("\"nonZeroAxes\":true"), "moving receipt");

    // Usercmd of the arrived bot: held, executor not run.
    cmd = Input();
    checks.True(library.Usercmd(Arrived, ref cmd), "arrived usercmd is claimed");
    checks.True(cmd.ForwardMove == 0 && cmd.LeftMove == 0 && cmd.ButtonState1 == 0, "arrived bot holds still");
    checks.Equal(5f, cmd.ViewAngles.X, "hold keeps the view");
    checks.Equal(1, FakeHost.ApplyCalls, "executor not run for the arrived bot");
    checks.True(LastReceipt().Contains("\"state\":\"arrived\""), "arrived receipt");

    // An unowned slot is never touched.
    cmd = Input();
    checks.True(!library.Usercmd(Stranger, ref cmd), "unowned usercmd is not claimed");

    // Leak case: the brain left our order for its own schedule. Hold, do not run the executor.
    FakeHost.Schedules[Mover] = "SCHED_MOVE_WITHOUT_GOAL";
    cmd = Input();
    checks.True(library.Usercmd(Mover, ref cmd), "leaking usercmd is claimed");
    checks.Equal(1, FakeHost.ApplyCalls, "executor not run under a foreign schedule");
    checks.True(cmd.ForwardMove == 0 && cmd.LeftMove == 0 && cmd.ButtonState1 == 0 && cmd.ButtonState2 == 0, "leak is held");
    checks.True(LastReceipt().Contains("\"leak\":true") && LastReceipt().Contains("\"schedule\":\"SCHED_MOVE_WITHOUT_GOAL\""), "leak receipt");

    // Re-order only after the re-order interval.
    library.Frame(BotcoreAbi.NewFrame(101, 0.1f, 1 / 64f, BotcoreAbi.FrameSimulating));
    checks.Equal(1, FakeHost.MoveOrders.Count, "no re-order inside 0.5 s");
    library.Frame(BotcoreAbi.NewFrame(140, 0.6f, 1 / 64f, BotcoreAbi.FrameSimulating));
    checks.Equal(2, FakeHost.MoveOrders.Count, "re-ordered after the brain dropped our order");
    checks.True(FakeHost.Logs.Any(l => l.Contains("-> 'SCHED_MOVE_WITHOUT_GOAL'")), "schedule transition logged");

    // Arrival ends ordering; a bot pushed far away is ordered again.
    FakeHost.MoveBot(Mover, goal - new Vector3(50, 0, 0));
    library.Frame(BotcoreAbi.NewFrame(150, 0.7f, 1 / 64f, BotcoreAbi.FrameSimulating));
    checks.Equal(2, FakeHost.MoveOrders.Count, "no order at the goal");
    FakeHost.MoveBot(Mover, Vector3.Zero);
    library.Frame(BotcoreAbi.NewFrame(160, 1.5f, 1 / 64f, BotcoreAbi.FrameSimulating));
    checks.Equal(3, FakeHost.MoveOrders.Count, "pushed-away bot is ordered again");

    // A bot that leaves ownership is forgotten.
    FakeHost.Bots.Remove(Arrived);
    library.Frame(BotcoreAbi.NewFrame(161, 1.6f, 1 / 64f, BotcoreAbi.FrameSimulating));
    cmd = Input();
    checks.True(!library.Usercmd(Arrived, ref cmd), "released bot is no longer claimed");

    // Shutdown releases the outstanding order and stops the core.
    library.Shutdown();
    checks.Equal(new[] { Mover }, FakeHost.Stops.ToArray(), "shutdown stops only bots with an outstanding order");
    checks.True(FakeHost.Logs.Any(l => l.Contains("shutdown frames=6 aimCalls=0")), "shutdown reports the frame count");
    int ordersBefore = FakeHost.MoveOrders.Count;
    library.Frame(BotcoreAbi.NewFrame(170, 2f, 1 / 64f, BotcoreAbi.FrameSimulating));
    cmd = Input();
    checks.True(!library.Usercmd(Mover, ref cmd), "no usercmd after shutdown");
    checks.Equal(ordersBefore, FakeHost.MoveOrders.Count, "no orders after shutdown");

    // The DLL holds no state across a restart.
    checks.Equal(BotcoreAbi.Ok, library.Init(FakeHost.Table(goal, move: false)), "re-init after shutdown");
    cmd = Input();
    checks.True(!library.Usercmd(Mover, ref cmd), "movement disabled: usercmds are left alone");
    library.Shutdown();

    // Native aim without server.dll in the process: refused loudly, the rest keeps running.
    FakeHost.Receipts.Clear();
    checks.Equal(BotcoreAbi.Ok, library.Init(FakeHost.Table(goal, move: true, aim: true)), "init with native aim requested");
    string? abort = FakeHost.Receipts.FirstOrDefault(r => r.StartsWith("N1_NATIVE_AIM_ABORT "));
    checks.True(abort is not null && abort.Contains("\"signature\":\"not-found\"") && abort.Contains("server.dll is not loaded"),
        "unresolved AimUpdate is refused with an abort receipt");
    library.Frame(BotcoreAbi.NewFrame(200, 3f, 1 / 64f, BotcoreAbi.FrameSimulating));
    checks.True(!FakeHost.Receipts.Any(r => r.StartsWith("N1_NATIVE_AIM ")), "no aim calls after the refusal");
    checks.Equal(0, FakeHost.EnemiesSet.Count, "no SetEnemy after the refusal");
    cmd = Input();
    checks.True(library.Usercmd(Mover, ref cmd), "movement still runs with aim refused");
    library.Shutdown();

    // Per-bot goals from the host (N1_NATIVE_BRIDGE_GOAL_MODE=lane) cross the ABI intact.
    var laneGoal = new Vector3(-500.5f, 250.25f, 7f);
    FakeHost.SetGoal(Mover, lane: 4, laneGoal);
    FakeHost.MoveOrders.Clear();
    FakeHost.Receipts.Clear();
    checks.Equal(BotcoreAbi.Ok, library.Init(FakeHost.Table(goal, move: true, goalsFromHost: true)), "init with host goals");
    library.Frame(BotcoreAbi.NewFrame(300, 4f, 1 / 64f, BotcoreAbi.FrameSimulating));
    checks.True(FakeHost.MoveOrders.Count == 1 && FakeHost.MoveOrders[0].Goal == laneGoal, "MoveTo uses the bot's own goal");
    checks.True(FakeHost.Receipts.Any(r => r.StartsWith("N1_NATIVE_MOVE {\"event\":\"goal\"") && r.Contains("\"lane\":4") &&
        r.Contains("\"goal\":[-500.50,250.25,7.00]")), "goal row records lane and goal");
}

Console.WriteLine($"NativeBridgeHarness: {checks.Passed} checks passed, {checks.Failed} failed");
return checks.Failed == 0 ? 0 : 1;

static BotcoreUsercmd Input()
{
    BotcoreUsercmd cmd = BotcoreAbi.NewUsercmd();
    cmd.ViewAngles = new BotcoreVec3(new Vector3(5, 6, 0));
    cmd.ButtonState1 = 0x1;
    return cmd;
}

static string LastReceipt() => FakeHost.Receipts.Count > 0 ? FakeHost.Receipts[^1] : "";

internal sealed class Checks
{
    public int Passed { get; private set; }
    public int Failed { get; private set; }

    public void True(bool condition, string what)
    {
        if (condition)
        {
            Passed++;
            return;
        }
        Failed++;
        Console.WriteLine("FAIL " + what);
    }

    public void Equal<T>(T expected, T actual, string what) =>
        True(EqualityComparer<T>.Default.Equals(expected, actual), $"{what} (expected {expected}, got {actual})");

    public void Equal(int[] expected, int[] actual, string what) =>
        True(expected.SequenceEqual(actual), $"{what} (expected [{string.Join(",", expected)}], got [{string.Join(",", actual)}])");
}
