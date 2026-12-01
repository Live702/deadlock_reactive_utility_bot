using System.Globalization;
using System.Numerics;

namespace MetaBot.NativeBridge;

// Environment settings of the native bridge. Everything defaults to off.
internal sealed record NativeBridgeSettings
{
    public const string EnabledVariable = "N1_NATIVE_BRIDGE";
    public const string DllVariable = "N1_NATIVE_BRIDGE_DLL";
    public const string MoveVariable = "N1_NATIVE_BRIDGE_MOVE";
    public const string GoalVariable = "N1_NATIVE_BRIDGE_GOAL";
    public const string YieldVariable = "N1_FIRSTBOT_YIELD";
    public const string AimVariable = "N1_NATIVE_AIM";
    public const string GoalModeVariable = "N1_NATIVE_BRIDGE_GOAL_MODE";
    public const string AimCompareVariable = "N1_AIM_RECONSTRUCT_COMPARE";
    public const string AimDriveVariable = "N1_AIM_RECONSTRUCT_DRIVE";
    public const string AimObserveVariable = "N1_AIM_RECONSTRUCT_OBSERVE";
    public const string AimDrawCaptureVariable = "N1_AIM_RECONSTRUCT_DRAW_CAPTURE";

    public bool Enabled { get; init; }
    public string? DllPath { get; init; }
    // Send owned bots to a goal: TestGoal for everyone (GoalMode.Fixed, requires the goal),
    // or each bot's lane goal (GoalMode.Lane, see LaneGoals).
    public bool MoveToTestGoal { get; init; }
    public BridgeGoalMode GoalMode { get; init; }
    public Vector3? TestGoal { get; init; }
    // Aim owned bots with Valve's AimUpdate, bound by signature in server.dll.
    public bool NativeAim { get; init; }
    // Aim reconstruction (native/botcore/src/reconstructed_aim.h). Compare: Valve's AimUpdate
    // drives the bridge's bots and ours is compared call by call. Drive: ours drives them and
    // Valve's is not called; only after the comparison has shown the two equal. Both need
    // NativeAim and exclude each other.
    public bool AimReconstructCompare { get; init; }
    public bool AimReconstructDrive { get; init; }
    // With compare: swap server.dll's RandomFloat import slot for a forwarding recorder so the
    // draws are replayed and checked. Off, compare patches nothing in Valve's memory.
    public bool AimReconstructDrawCapture { get; init; }
    // Pure-Valve runs: the bridge stays off (N1_NATIVE_BRIDGE unset), the DLL is loaded to
    // observe and compare each of Valve's own AimUpdate calls, and drives nothing.
    public bool AimReconstructObserve { get; init; }
    // FirstBot keeps seating its bots and guarding the AI flag but drives none of them.
    // The bridge implies it, so a seat never has two drivers; set alone it gives seated
    // bots that nobody drives.
    public bool FirstBotYieldsSeats { get; init; }
    // Reasons the settings are unusable; the loader refuses to start when any exist.
    public IReadOnlyList<string> Problems { get; init; } = [];

    public static NativeBridgeSettings FromEnvironment() => Parse(Environment.GetEnvironmentVariable);

    public static NativeBridgeSettings Parse(Func<string, string?> read)
    {
        var problems = new List<string>();
        bool enabled = read(EnabledVariable) == "1";
        string? dll = read(DllVariable);
        bool move = read(MoveVariable) == "1";

        Vector3? goal = null;
        string? goalText = read(GoalVariable);
        if (!string.IsNullOrEmpty(goalText))
        {
            if (TryParseVector(goalText, out Vector3 value))
                goal = value;
            else
                problems.Add($"{GoalVariable} must be x,y,z");
        }

        bool nativeAim = read(AimVariable) == "1";
        bool compare = read(AimCompareVariable) == "1";
        bool drive = read(AimDriveVariable) == "1";
        bool observe = read(AimObserveVariable) == "1";
        bool drawCapture = read(AimDrawCaptureVariable) == "1";
        if (drawCapture && !compare)
            problems.Add($"{AimDrawCaptureVariable} needs {AimCompareVariable}=1");
        if ((enabled || observe) && string.IsNullOrWhiteSpace(dll))
            problems.Add($"{DllVariable} is required");
        if ((compare || drive) && !nativeAim)
            problems.Add($"{AimCompareVariable} and {AimDriveVariable} need {AimVariable}=1");
        if (compare && drive)
            problems.Add($"{AimCompareVariable} and {AimDriveVariable} exclude each other");
        if (observe && enabled)
            problems.Add($"{AimObserveVariable} is for pure-Valve runs; it excludes {EnabledVariable}=1");
        BridgeGoalMode mode = BridgeGoalMode.Fixed;
        switch (read(GoalModeVariable))
        {
            case null or "" or "fixed":
                break;
            case "lane":
                mode = BridgeGoalMode.Lane;
                break;
            case var other:
                problems.Add($"{GoalModeVariable} must be fixed or lane, not '{other}'");
                break;
        }
        if (move && mode == BridgeGoalMode.Fixed && goal is null)
            problems.Add($"{MoveVariable}=1 requires {GoalVariable}=x,y,z or {GoalModeVariable}=lane");

        return new NativeBridgeSettings
        {
            Enabled = enabled,
            DllPath = dll,
            MoveToTestGoal = move,
            GoalMode = mode,
            TestGoal = goal,
            NativeAim = nativeAim,
            AimReconstructCompare = compare,
            AimReconstructDrive = drive,
            AimReconstructObserve = observe,
            AimReconstructDrawCapture = drawCapture,
            FirstBotYieldsSeats = enabled || read(YieldVariable) == "1",
            Problems = problems,
        };
    }

    // Parses "x,y,z" in invariant culture; all three components must be finite.
    public static bool TryParseVector(string? text, out Vector3 value)
    {
        value = default;
        string[] parts = text?.Split(',') ?? [];
        if (parts.Length != 3)
            return false;
        Span<float> components = stackalloc float[3];
        for (int i = 0; i < 3; i++)
        {
            if (!float.TryParse(parts[i].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out components[i]) ||
                !float.IsFinite(components[i]))
                return false;
        }
        value = new Vector3(components[0], components[1], components[2]);
        return true;
    }
}

internal enum BridgeGoalMode
{
    Fixed,
    Lane,
}

// Who drives a bot seated by FirstBot's fixtures.
internal static class SeatDriverPolicy
{
    public static bool FirstBotYields(bool yieldEnabled, bool seatedByFirstBot) => yieldEnabled && seatedByFirstBot;
}
