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

    public bool Enabled { get; init; }
    public string? DllPath { get; init; }
    // Send owned bots to a goal: TestGoal for everyone (GoalMode.Fixed, requires the goal),
    // or each bot's lane goal (GoalMode.Lane, see LaneGoals).
    public bool MoveToTestGoal { get; init; }
    public BridgeGoalMode GoalMode { get; init; }
    public Vector3? TestGoal { get; init; }
    // Aim owned bots with Valve's AimUpdate, bound by signature in server.dll.
    public bool NativeAim { get; init; }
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

        if (enabled && string.IsNullOrWhiteSpace(dll))
            problems.Add($"{DllVariable} is required");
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
            NativeAim = read(AimVariable) == "1",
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
