namespace Bot.Contracts;
public sealed record SustainedPressureTarget(EntityRef Entity, Fact<bool> EnemyAlive,
    Fact<bool> FriendlyWaveTanking, Fact<WorldPoint> EffectiveStand, Fact<bool> StandUsable, Fact<Units> Distance)
{ public Fact<int>? NearbyAlliedHeroes {get;init;} }
public sealed record SustainedPressureObservation(MessageEnvelope Envelope, Fact<bool> HotStove,
    Fact<bool> WalkerSlam, Optional<EntityRef> CurrentTarget, OwnedValues<SustainedPressureTarget> Targets);
public sealed record SustainedPressureDecision(bool Commit, Optional<EntityRef> Target,
    Optional<WorldPoint> Stand, float Score, string Reason);
// This is a utility opportunity, not permission to invoke a specific native ability.
public enum AbilityUseDisposition { None, Request }
public enum AbilityTargetKind { None, Hero, Structure }
public sealed record AbilityUseIntent(MessageEnvelope Envelope, DecisionId Decision,
    FocusSelection Focus, AbilityUseDisposition Disposition, AbilityTargetKind TargetKind);
public sealed record AbilityOpportunityObservation(MessageEnvelope Envelope, DecisionId Decision,
    EntityRef Target, Fact<EntityKind> Kind, Fact<bool> AdmittedAliveEnemy, Fact<bool> InRange,
    Fact<bool> CombatAllowed);

// Evidence-safe, flat projection of AbilityUseIntent: primitives only. The intent itself
// carries FocusSelection.AllowedTargets (OwnedValues -> ReadOnlySpan), which
// System.Text.Json cannot serialise and which killed the evidence worker in run 63.
public sealed record AbilityUseIntentReceipt(long IssuedTick, long ExpiresAfterTick, ulong Decision,
    string Disposition, string TargetKind, string FocusMode, ulong? TargetId, uint? TargetGeneration,
    ulong? TargetMatch, int AllowedTargetCount)
{
    public static AbilityUseIntentReceipt? From(AbilityUseIntent? intent)
    {
        if(intent is null)return null;
        var target=intent.Focus.Target;
        return new(intent.Envelope.Issued.Tick.Value,intent.Envelope.ExpiresAfterTick.Value,intent.Decision.Value,
            intent.Disposition.ToString(),intent.TargetKind.ToString(),intent.Focus.Mode.ToString(),
            target.HasValue?target.Value.Id.Value:null,target.HasValue?target.Value.Generation.Value:null,
            target.HasValue?target.Value.Match.Value:null,intent.Focus.AllowedTargets.Count);
    }
    // Emission throttle: on change, otherwise at most once per interval (per actor).
    public static bool ShouldEmit(AbilityUseIntentReceipt? current,AbilityUseIntentReceipt? last,long tick,long lastTick,int intervalTicks=64)
        =>lastTick<0||tick<lastTick||!SameIntent(current,last)||tick-lastTick>=intervalTicks;
    // Reissued envelopes/decision revisions do not change the requested action.
    // Keep their exact values in emitted evidence without defeating the interval.
    private static bool SameIntent(AbilityUseIntentReceipt? current,AbilityUseIntentReceipt? last)
        =>current is null||last is null?current is null&&last is null:
          current.Disposition==last.Disposition&&current.TargetKind==last.TargetKind&&current.FocusMode==last.FocusMode&&
          current.TargetId==last.TargetId&&current.TargetGeneration==last.TargetGeneration&&current.TargetMatch==last.TargetMatch&&
          current.AllowedTargetCount==last.AllowedTargetCount;
}
