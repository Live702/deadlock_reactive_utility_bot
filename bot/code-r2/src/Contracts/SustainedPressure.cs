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
