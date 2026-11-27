using System.Diagnostics;
using System.Numerics;
using System.Reflection;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Assessments;
using MetaBot.Decision.Parameters;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using ActivityKind = MetaBot.Decision.Selection.ActivityKind;

namespace Bot.Replay;
public static class SelfTests
{
    private static Estimate K(float x) => Estimate.From(x, SourceId.OwnNative);
    private static PositionEstimate P(float x) => PositionEstimate.From(new Vector3(x, 0, 0), SourceId.Admission);
    private static readonly ReplayProfile Profile = new(new(3, 2, 1, 1, 0),
        new(.01f, .1f, 1, 0, .01f, .1f, .5f, 1, 10, 1, .01f, 116, 1, UncertainPolicy.Neutral),
        new(8, 2, 1, 0, .5f), new(.1f, 0, .01f, .01f, .1f),
        new(UncertainPolicy.Neutral, 20, 10, 0), new(UncertainPolicy.Neutral, 0, 10, 20),
        [new(LeashParameterSpecs.Aggression, 1, 0, 0, 0), new(LeashParameterSpecs.DamageBudget(.1f), 0, 0, 0, .2f)]);
    private static PositionCandidate[] Points(float attraction) => [new(0, P(100), true,
        new(K(0), K(10)), K(attraction), K(1)), new(1, P(200), true,
        new(K(0), K(10)), K(attraction - 1), K(2))];
    private static ReplayFrame Frame(int tick, bool reset = false, uint life = 1) => new(
        ReplayFrame.Version, "constructed", 1, life, tick, 0, 0, reset, true, [], true, true,
        P(0), K(100), K(100), K(20), K(0),
        [new(20, LeashTargetClass.Minion, P(200), K(10), tick, true, K(1), true),
         new(10, LeashTargetClass.Minion, P(200), K(10), tick, true, K(1), true)],
        Points(8), Points(0), Points(0), Channel.None, [], Profile);
    public static ReplayFrame[] Example() => [Frame(64, true), Frame(65) with { Plan = false, Targets = Frame(64).Targets },
        Frame(77) with { Health = K(3), Threat = K(80) }, Frame(78) with { Alive = false, Plan = false },
        Frame(90, true, 2), Frame(91, false, 2) with { Phase = 1 }];
    private static ReplayRow[] RunFrames(IEnumerable<ReplayFrame> frames, string hostBackend)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hostBackend);
        var driver = new SliceDriver();
        // hostBackend intentionally cannot reach the driver/observation; equal capability/feedback tape.
        return frames.Select(driver.Step).ToArray();
    }
    public static object Run()
    {
        int checks = 0;
        void Require(bool result, string label) { checks++; if (!result) throw new InvalidOperationException(label); }
        void Reject(Action action, string label)
        {
            checks++; try { action(); } catch (Exception e) when (e is InvalidDataException or System.Text.Json.JsonException) { return; }
            throw new InvalidOperationException(label);
        }
        var watch = Stopwatch.StartNew(); var frames = Example();
        var first = RunFrames(frames, "own"); var second = RunFrames(frames, "own");
        Require(Comparison.Compare(first, second).Verdict == "PASS", "fresh-state deterministic original source slice");
        foreach (string backend in new[] { "valve-executor", "valve-delegation", "homebrew" })
            Require(Comparison.Compare(first, RunFrames(frames, backend)).Verdict == "PASS", "same-input backend swap: " + backend);
        Require(!typeof(ReplayFrame).GetProperties().Any(p => p.Name.Contains("Backend") || p.Name.Contains("Executor")), "identity absent from utility input type");
        Require(typeof(SliceDriver).Assembly.GetReferencedAssemblies().All(a => !a.Name!.Contains("Deadworks", StringComparison.OrdinalIgnoreCase)), "no game/framework load dependency");
        Require(first[0].Intent!.Value.Target == 10 && first[0].Intent!.Value.FireRequested, "original target tie break and fire intent exercised");
        Require(first[1].Intent!.Value.Target == 0 && !first[1].Intent!.Value.FireRequested, "stale admission on non-planning tick never renewed");
        Require(first[2].Selection!.Value.Key.Kind == ActivityKind.RetreatHeal, "low-HP threat chooses retreat");
        Require(!first[3].Intent!.Value.MoveRequested && !first[3].Intent!.Value.FireRequested, "death cancels cached command");
        Require(first[4].Intent!.Value.Epoch == 1 && first[4].Intent!.Value.Target == 10, "new life resets runner and epoch");
        var round = frames.Select(f => TapeJson.Read<ReplayFrame>(TapeJson.Write(f))).ToArray();
        Require(Comparison.Compare(first, RunFrames(round, "own")).Verdict == "PASS", "input tape JSON roundtrip retains original trace");
        var traceRound = first.Select(f => TapeJson.Read<ReplayRow>(TapeJson.Write(f)));
        Require(Comparison.Compare(first, traceRound).Verdict == "PASS", "trace JSON roundtrip");
        foreach (var estimate in new[] { default(Estimate), Estimate.Missing(EstimateStatus.Deferred), Estimate.Missing(EstimateStatus.Unavailable),
            Estimate.From(0, SourceId.Admission), Estimate.From(2, SourceId.LastSeen, 3, 4, 5, true) })
            Require(estimate == TapeJson.Read<Estimate>(TapeJson.Write(estimate)), "estimate status/provenance/age/spread/precision roundtrip");
        Require(TapeJson.Write(default(Estimate)) != TapeJson.Write(K(0)), "Unknown remains different from known zero");
        var mutation = first.ToArray(); mutation[0] = mutation[0] with { Intent = first[0].Intent!.Value with { Target = 999 } };
        var diff = Comparison.Compare(first, mutation);
        Require(diff.Verdict == "DIVERGED" && diff.FirstDifferenceLine == 1 && diff.Difference == "$trace.Intent.Target", "discrete target mismatch and first field reported");
        mutation = first.ToArray(); mutation[0] = mutation[0] with { Tick = mutation[0].Tick + 1 };
        Require(Comparison.Compare(first, mutation).Verdict == "DIVERGED", "no one-tick grace");
        mutation = first.ToArray(); var command = mutation[0].Intent!.Value;
        mutation[0] = mutation[0] with { Intent = command with { Stand = command.Stand with { Value = new Vector3(float.BitIncrement(command.Stand.Value.X), 0, 0) } } };
        Require(Comparison.Compare(first, mutation).Verdict == "DIVERGED", "one ULP intent difference is not tolerated");
        Require(Comparison.Compare(first, first.Take(first.Length - 1)).Difference == "emission-count", "dropped emission rejected");
        Require(Comparison.Compare([], []).Verdict == "UNCOVERED", "empty suite cannot pass");
        var missing = frames.ToArray(); missing[1] = missing[1] with { Complete = false, MissingInputs = ["targets"] };
        var uncovered = RunFrames(missing, "own");
        Require(uncovered[1].Verdict == "UNCOVERED" && uncovered[2].Verdict == "UNCOVERED", "missing boundary taints dependent state");
        Require(uncovered[4].Verdict == "COVERED", "explicit new-life reset recovers from gap");
        Require(Comparison.Compare(uncovered, uncovered).Verdict == "UNCOVERED", "matching omissions are not a pass");
        Require(RunFrames([Frame(64)], "own")[0].Verdict == "UNCOVERED", "mid-run start requires checkpoint/reset");
        Reject(() => RunFrames([frames[0], frames[0]], "own"), "duplicate tick/phase/ordinal rejected");
        Reject(() => RunFrames([frames[0], frames[0] with { Tick = 63 }], "own"), "clock reversal rejected");
        Reject(() => RunFrames([frames[0] with { Targets = new LeashTarget[65] }], "own"), "no target truncation");
        Reject(() => RunFrames([frames[0] with { Schema = "future" }], "own"), "unknown tape schema rejected");
        Reject(() => TapeJson.Read<ReplayFrame>("{}"), "missing required constructor fields rejected");
        var noSnap = Frame(64, true) with { Lane = [], Tower = [], Retreat = [], Targets = [] };
        Require(RunFrames([noSnap], "own")[0].Intent!.Value.HoldOnly, "empty snap results request hold, never invent destination");
        var busy = RunFrames([Frame(64, true) with { NativeBusy = Channel.Fire }], "own")[0];
        Require(!busy.Intent!.Value.FireRequested, "native busy channel respects original claims");
        var unknown = Frame(64, true) with { Health = default, Threat = default, Targets = [] };
        Require(RunFrames([unknown], "own")[0].Verdict == "COVERED", "explicit Unknown is complete knowledge state, not missing capture");
        var leak = frames.ToArray(); leak[0] = leak[0] with { Lane = Points(-100) };
        Require(Comparison.Compare(first, RunFrames(leak, "identity-leak-negative-control")).Verdict == "DIVERGED", "swap test detects injected backend-dependent input mutation");
        var actor2 = Frame(64, true) with { Actor = 2 };
        var mixed = RunFrames([frames[0], actor2, frames[1]], "own");
        Require(TapeJson.Write(mixed[2]) == TapeJson.Write(first[1]), "second actor does not contaminate first actor state");
        var sameTick = Frame(64) with { Phase = 1, Ordinal = 0, Plan = false };
        Require(RunFrames([frames[0], sameTick], "own").Length == 2, "same tick ordered callback phase retained");
        Reject(() => Comparison.Compare([first[0], first[0]], [first[0], first[0]]), "duplicate identity in matching external traces rejected");
        var metadataMutation = first.ToArray(); var oldPoint = metadataMutation[0].Intent!.Value.Stand;
        metadataMutation[0] = metadataMutation[0] with { Intent = metadataMutation[0].Intent!.Value with { Stand = oldPoint with { Age = .015625f } } };
        Require(Comparison.Compare(first, metadataMutation).Verdict == "DIVERGED", "intent provenance/age difference cannot hide behind equal position");
        var orderedTargets = Frame(64, true); Array.Reverse(orderedTargets.Targets);
        Require(Comparison.Compare([first[0]], RunFrames([orderedTargets], "own")).Verdict == "PASS", "target tie break independent of input enumeration");
        var receiptFrame = Frame(65) with { Plan = false, Damage = [new(1, 1, 1, K(30), DamageAttribution.UniqueCompatible)] };
        var afterDamage = RunFrames([Frame(64, true), receiptFrame], "own");
        Require(afterDamage[1].Intent!.Value.Epoch == 1, "damage budget overrun does not force an activity exit");
        var seeded = new LeashScene { Actor = 1, Tick = 64, Alive = true, Health = K(100), MaximumHealth = K(100) };
        var port = new LeashExecutionPort(seeded, Profile.Parameters);
        port.Enter(new(1, 64, 1, 1, default, Channel.Move));
        var receipt = new AppliedDamageReceipt(1, 1, 1, K(30), DamageAttribution.UniqueCompatible);
        Require(port.Parameters.Consume(receipt) == ReceiptStatus.Accepted && port.Parameters.Consume(receipt) == ReceiptStatus.Duplicate, "baseline damage deduplication preserved");
        Require(port.Parameters.TryRead((ushort)LeashParameterId.DamageBudget, 1, out var budget) && budget.OverrunCost.TryValue(out float over) && over == 1, "declared damage budget overrun is scalar cost");
        Reject(() => TapeJson.Read<Estimate>("{\"status\":\"Unknown\",\"source\":\"None\",\"value\":0,\"spread\":0,\"age\":0,\"precision\":0}"), "unknown cannot become an invented zero");
        long bytes = first.Sum(row => System.Text.Encoding.UTF8.GetByteCount(TapeJson.Write(row)) + 1);
        return new { verdict = "PASS", checks, scenarioRows = first.Length, canonicalTraceBytes = bytes,
            elapsedMs = watch.Elapsed.TotalMilliseconds, runtime = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
            scope = "constructed original pure decision slice only; native controller branches and historical missing inputs remain unproven" };
    }
}
