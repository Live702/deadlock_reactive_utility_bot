using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Parameters;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;

namespace Bot.Replay;

public sealed record ReplayRow(string Schema, string Run, uint Actor, uint Life, int Tick,
    int Phase, int Ordinal, string Verdict, string[] MissingInputs,
    SelectionResult? Selection, LeashCommand? Intent, ScoredOption[] Scores,
    ActivityOutcome? Outcome, Channel Released, long Faults);

// A fresh instance is used for each pass. Backend labels belong to the host only.
public sealed class SliceDriver
{
    private sealed class Session(ReplayProfile profile)
    {
        public readonly UtilitySelector Selector = new();
        public readonly ActivityRunner Runner = new();
        public readonly ReplayProfile Profile = profile;
        public LeashExecutionPort Port { get; } = new(new LeashScene(), profile.Parameters);
        public IActivity[] Activities { get; private set; } = [];
        public OptionKey? Incumbent;
        public SelectionResult? Selection;
        public ScoredOption[] Scores = [];
        public int?[] PositionIncumbents = new int?[3];
        public bool Tainted;
        public uint Life;
        public void Initialize()
        {
            // Use exactly the same scene for the runner and scoring.
            Port.Scene.TargetWeights = Profile.TargetWeights; Port.Scene.TargetUtility = Profile.TargetUtility;
            Activities = [new LanePresence(Port), new PressureStructure(Port), new RetreatHeal(Port)];
        }
    }
    private readonly Dictionary<uint, Session> sessions = [];
    private readonly Dictionary<uint, (uint Life, int Tick, int Phase, int Ordinal)> previous = [];
    private static readonly ActivityKind[] Kinds = [ActivityKind.LanePresence, ActivityKind.PressureStructure, ActivityKind.RetreatHeal];
    public ReplayRow Step(ReplayFrame f)
    {
        Validate(f);
        var order = (f.Tick, f.Phase, f.Ordinal);
        if (previous.TryGetValue(f.Actor, out var old) && (f.Life < old.Life || order.CompareTo((old.Tick, old.Phase, old.Ordinal)) <= 0))
            throw new InvalidDataException("Frame identity/order is not strictly increasing");
        previous[f.Actor] = (f.Life, f.Tick, f.Phase, f.Ordinal);
        bool exists = sessions.TryGetValue(f.Actor, out var s);
        if (!exists || f.Reset || s!.Life != f.Life)
        {
            // Every life starts at an explicit initial state; no fabricated mid-run checkpoint.
            if (!f.Reset) return Missing(f, ["initial-state/reset"]);
            s = new Session(f.Profile) { Life = f.Life }; s.Initialize(); sessions[f.Actor] = s;
        }
        if (TapeJson.Write(s!.Profile) != TapeJson.Write(f.Profile)) throw new InvalidDataException("Profile changed within a life");
        if (!f.Complete || f.MissingInputs.Length != 0 || s.Tainted)
        {
            s.Tainted = true;
            return Missing(f, f.MissingInputs.Length != 0 ? f.MissingInputs : ["state-after-uncovered-boundary"]);
        }
        var scene = s.Port.Scene;
        scene.Actor = f.Actor; scene.Tick = f.Tick; scene.Alive = f.Alive; scene.Self = f.Self;
        scene.Health = f.Health; scene.MaximumHealth = f.MaximumHealth; scene.WeaponDamage = f.WeaponDamage; scene.Threat = f.Threat;
        if (!scene.SetTargets(f.Targets)) throw new InvalidDataException("Target capacity exceeded; no truncation");
        var context = new ActivityContext(f.Actor, f.Tick, f.Time, 0, default, Channel.None);
        foreach (var receipt in f.Damage) s.Port.Parameters.Consume(receipt);
        if (!f.Alive) { s.Runner.Yield(context); s.Incumbent = null; s.Selection = null; s.Scores = []; }
        else if (f.Plan)
        {
            var candidates = new[] { f.Lane, f.Tower, f.Retreat };
            PositionChoice[] points = new PositionChoice[3];
            for (int i = 0; i < 3; i++)
            {
                points[i] = PositionalScorer.Choose(candidates[i], new PositionScore[candidates[i].Length],
                    f.Profile.PositionWeights, f.Profile.ThreatPrior, f.Profile.SupportPrior,
                    s.PositionIncumbents[i], f.Self);
                if (points[i].HasChoice && !points[i].HoldOnly) s.PositionIncumbents[i] = points[i].Id;
            }
            scene.LanePoint = points[0]; scene.TowerPoint = points[1]; scene.RetreatPoint = points[2];
            var options = new ScoredOption[3];
            for (int i = 0; i < 3; i++)
            {
                var target = LeashTargetSelection.Choose(scene, Kinds[i]);
                float position = points[i].Score.TryValue(out float v) ? v : 0;
                float opportunity = i == 1 && target.HasTarget && target.Target.InPrimaryRange ? target.Score : 0;
                var key = new OptionKey(Kinds[i], target.HasTarget ? target.Target.Handle : 0, 0);
                var budget = i == 1 && s.Incumbent?.Kind == ActivityKind.PressureStructure ? s.Port.OverBudgetCost : Estimate.From(0, SourceId.OwnNative);
                var score = LeashActivityScoring.Score(position, opportunity, budget, scene.Health, scene.MaximumHealth,
                    scene.Threat, f.Profile.ActivityHealth, key, s.Runner.Running ? s.Incumbent : null, new float[7], out _);
                options[i] = new(key, score);
            }
            var selection = s.Selector.Select(options, new OptionAssessment[3], s.Runner.Running ? s.Incumbent : null);
            s.Selection = selection; s.Scores = options;
            if (selection.HasChoice)
            {
                int index = Array.IndexOf(Kinds, selection.Key.Kind);
                if (index < 0) throw new InvalidDataException("Unexpected activity");
                s.Runner.Select(s.Activities[index], selection.Key, context, f.NativeBusy); s.Incumbent = selection.Key;
            }
            else { s.Runner.Yield(context); s.Incumbent = null; }
        }
        var outcome = s.Runner.Tick(context, f.NativeBusy);
        if (s.Runner.FaultCount != 0) throw new InvalidDataException("Baseline activity fault");
        return new("leash-slice-trace-v1", f.Run, f.Actor, f.Life, f.Tick, f.Phase, f.Ordinal,
            "COVERED", [], s.Selection, s.Port.Command, s.Scores, outcome, s.Runner.Released, s.Runner.FaultCount);
    }
    private static ReplayRow Missing(ReplayFrame f, string[] why) => new("leash-slice-trace-v1", f.Run,
        f.Actor, f.Life, f.Tick, f.Phase, f.Ordinal, "UNCOVERED", why, null, null, [], null, Channel.None, 0);
    private static void Validate(ReplayFrame f)
    {
        if (f.Schema != ReplayFrame.Version || string.IsNullOrWhiteSpace(f.Run) || f.Actor == 0 || f.Life == 0 || f.Tick < 0 || f.Phase < 0 || f.Ordinal < 0)
            throw new InvalidDataException("Invalid schema or frame identity");
        if (f.Profile is null || f.MissingInputs is null || f.Targets is null || f.Lane is null || f.Tower is null || f.Retreat is null || f.Damage is null)
            throw new InvalidDataException("Missing required input, never implicit empty");
        if (f.Targets.Length > 64 || new[] { f.Lane.Length, f.Tower.Length, f.Retreat.Length }.Any(n => n > 16))
            throw new InvalidDataException("Bounded input capacity exceeded");
        if (f.Self.HasValue && !PositionEstimate.Finite(f.Self.Value)) throw new InvalidDataException("Invalid position");
    }
}
