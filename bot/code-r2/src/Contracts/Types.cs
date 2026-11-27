namespace Bot.Contracts;

public readonly record struct MatchId(ulong Value);
public readonly record struct BotId(ulong Value);
public readonly record struct EntityId(ulong Value);
public readonly record struct Generation(uint Value);
public readonly record struct TeamId(int Value);
public readonly record struct LaneId(int Value);
public readonly record struct EntityRef(EntityId Id, Generation Generation, MatchId Match);
public readonly record struct BotSession(MatchId Match, BotId Bot, Generation Session, Generation Life);
public readonly record struct GameBuild(int Value); // provenance, never an executor selector
public readonly record struct EngineTick(long Value);
public readonly record struct SimulationSeconds(double Value);
public readonly record struct MatchSeconds(double Value);
public readonly record struct Seconds(double Value);
public readonly record struct WorkMicroseconds(long Value);
public readonly record struct ClockRate(double TicksPerSimulationSecond);
public readonly record struct Units(float Value);
public readonly record struct UnitsPerSecond(float Value);
public readonly record struct Hp(float Value);
public readonly record struct HpPerSecond(float Value);
public readonly record struct Degrees(float Value);
public readonly record struct Fraction(float Value);
public readonly record struct WorldPoint(float X, float Y, float Z);
public readonly record struct WorldVelocity(float X, float Y, float Z); // units/s
public readonly record struct WorldDirection(float X, float Y, float Z); // normalized, dimensionless
public readonly record struct WorldAngles(Degrees Yaw, Degrees Pitch);
public readonly record struct WorldPose(WorldPoint Position, Optional<WorldAngles> Orientation);
public readonly record struct Revision(ulong Value);
public readonly record struct EvidenceId(ulong Value);
public readonly record struct AuditId(ulong Value);
public readonly record struct EventId(ulong Value);
public readonly record struct IntentId(ulong Value);
public readonly record struct GoalId(ulong Value);
public readonly record struct GoalRef(BotSession Actor, GoalId Goal, Revision Revision);
public readonly record struct LeaseId(ulong Value);
public readonly record struct BudgetId(ulong Value);
public readonly record struct ReasonId(uint Value);
public readonly record struct ActivityId(uint Value);
public readonly record struct DecisionId(ulong Value);
public readonly record struct CandidateId(ulong Value);
public readonly record struct ProfileId(ulong Value);
public readonly record struct Optional<T>(bool HasValue, T Value);
public sealed class OwnedValues<T>
{
    private readonly T[] values;
    public OwnedValues(ReadOnlySpan<T> source) => values = source.ToArray();
    public static OwnedValues<T> Empty { get; } = new(ReadOnlySpan<T>.Empty);
    public int Count => values.Length;
    public T this[int index] => values[index];
    public ReadOnlySpan<T> AsSpan() => values;
}

public enum KnowledgeState { Unknown, Known, Estimated, Stale, Unavailable, Unsupported }
public enum EvidenceSource { OwnObservable, OwnEvent, SelfSeen, TeamKnowledge, PublicMap, PublicEvent, SharedAssessment, DeclaredPrior }
public readonly record struct TimePoint(EngineTick Tick, SimulationSeconds Simulation, Optional<MatchSeconds> MatchClock);
public readonly record struct Validity(TimePoint Captured, EngineTick ExpiresAfterTick, Revision Revision);
public readonly record struct EvidenceRef(EvidenceId Id, AuditId Audit, Revision Observation);
public readonly record struct EvidenceStamp(Validity Validity, EvidenceSource Source, EvidenceRef Evidence);
public sealed record Fact<T>(KnowledgeState State, Optional<T> Value,
    Optional<double> AbsoluteError, EvidenceStamp Evidence);
// AbsoluteError: same units as numeric T; radial units for a point. Absent for IDs/bools.
public sealed record MessageEnvelope(BotSession Actor, TimePoint Issued,
    EngineTick ExpiresAfterTick, Revision Observation, Revision Configuration, GameBuild Build);
public readonly record struct BudgetRef(BudgetId Id, BotSession Owner, EngineTick Tick);
public sealed record WorkBudget(WorkMicroseconds Limit, BudgetRef SharedRayBudget);
public sealed record BotTickContext(BotSession Actor, TimePoint Now, ClockRate Clock,
    Revision Configuration, WorkBudget Budget);

public enum EntityKind { Unknown, Hero, Trooper, Guardian, Walker, OtherStructure, Neutral,
    SoulOrb, Shop, Rune, OtherObjective }
public sealed record HealthObservation(Fact<Hp> Current, Fact<Hp> Maximum,
    Fact<Hp> Shield, Fact<HpPerSecond> Regeneration);
public sealed record WeaponObservation(Fact<Units> Range, Fact<Hp> DamagePerActivation,
    Fact<HpPerSecond> Dps, Fact<Seconds> Cycle, Fact<int> Ammunition,
    Fact<bool> Reloading, Fact<bool> Ready);
public sealed record ResourceObservation(Fact<int> Souls, Fact<int> LastHits, Fact<int> Denies);
public sealed record EntityObservation(EntityRef Entity, Fact<EntityKind> Kind,
    Fact<TeamId> Team, Fact<LaneId> Lane, Fact<bool> Alive, Fact<bool> Dormant,
    Fact<WorldPoint> Position, Fact<WorldVelocity> Velocity, HealthObservation Health,
    Fact<WeaponObservation> Weapon, OwnedValues<EvidenceRef> Admission);
public sealed record SelfObservation(EntityRef Entity, Fact<WorldPose> Pose,
    Fact<WorldVelocity> Velocity, Fact<bool> Alive, Fact<bool> Grounded,
    HealthObservation Health, WeaponObservation Weapon, ResourceObservation Resources);
public sealed record PublicLandmark(EntityRef Entity, Fact<EntityKind> Kind,
    Fact<TeamId> Team, Fact<LaneId> Lane, Fact<WorldPoint> Position,
    Fact<Units> AttackRange, Fact<bool> Destroyed);
public sealed record LaneGeometry(LaneId Lane, OwnedValues<WorldPoint> GroundPolyline,
    OwnedValues<WorldPoint> TransitPolyline, EvidenceStamp Evidence);
public sealed record MapObservation(Revision Revision, OwnedValues<LaneGeometry> Lanes,
    OwnedValues<PublicLandmark> Landmarks);
public sealed record RangeAssessment(EntityRef Subject, EntityRef Target,
    Fact<Units> Distance, Fact<Units> EffectiveRange, Fact<bool> InRange);
public sealed record CorridorKey(CandidateId Candidate, WorldPoint From, WorldPoint To);
public sealed record CorridorAssessment(CorridorKey Key, Fact<Seconds> TravelTime,
    Fact<bool> Reachable, Fact<Hp> ExpectedDamage, Fact<HpPerSecond> DefenderDps,
    OwnedValues<EvidenceRef> Contributors);
public sealed record WaveAssessment(LaneId Lane, Fact<Units> FrontProgress,
    Fact<WorldPoint> Front, Fact<int> GroundedFriendlyCount);
public readonly record struct TargetState(bool HasTarget, EntityRef Target);
public sealed record TankAssessment(EntityRef Tower, Fact<int> FriendlyTroopersInsideRange,
    Fact<Fraction> FriendlyTankProbability, Fact<TargetState> ObservedTowerTarget);
public sealed record AssessmentSnapshot(OwnedValues<RangeAssessment> Ranges,
    OwnedValues<CorridorAssessment> Corridors, OwnedValues<WaveAssessment> Waves,
    OwnedValues<TankAssessment> TowerSupport);
public enum CombatEventKind { Fired, Hit, AppliedDamage, LethalHealthLoss,
    ConfirmedKill, Assist, ObjectiveDestroyed, OwnDeath }
public sealed record CombatOutcome(MessageEnvelope Envelope, EventId Event,
    CombatEventKind Kind, Fact<TargetState> Recipient, Fact<Hp> AppliedHpLoss,
    Fact<bool> IncomingToSelf, Fact<IntentRef> CausalIntent, OwnedValues<EvidenceRef> Evidence);
public sealed record ObservationSnapshot(MessageEnvelope Envelope, Revision SnapshotRevision,
    SelfObservation Self, OwnedValues<EntityObservation> AdmittedEntities, MapObservation PublicMap,
    AssessmentSnapshot Assessments, CapabilitySnapshot Capabilities,
    OwnedValues<MovementOutcome> Movement, OwnedValues<AimOutcome> Aim,
    OwnedValues<CombatOutcome> Combat);

public enum IntentOperation { Replace, Repeat, Cancel }
public enum Urgency { Ordinary, Urgent, Safety }
public enum Interruption { Normal, SupersedePriorIntent }
public readonly record struct IntentRef(BotSession Actor, IntentId Intent, Revision Revision);
public sealed record CommandHeader(MessageEnvelope Envelope, IntentId Intent,
    Revision IntentRevision, IntentOperation Operation, Optional<IntentRef> Supersedes);
public sealed record DecisionRationale(DecisionId Decision, ActivityId Activity,
    OwnedValues<ReasonId> Reasons, OwnedValues<EvidenceRef> Evidence);
public enum MovementMode { Move, Hold, Release }
public enum DistanceMetric { PlanarXY, SpatialXYZ }
public readonly record struct ArrivalTolerance(Units Position, Optional<Degrees> Orientation,
    DistanceMetric Metric, Seconds StableFor);
public enum UtilityGoalAction { NoGoal, Adopt, Continue, Retire, Reacquire }
public sealed record GoalPolicyDirective(UtilityGoalAction Action, ReasonId Reason,
    Optional<EvidenceRef> Trigger);
public sealed record MovementIntent(CommandHeader Header, Optional<GoalRef> Goal,
    GoalPolicyDirective GoalPolicy, MovementMode Mode, Optional<WorldPose> GoalPose,
    ArrivalTolerance Arrival, Urgency Urgency, Revision UrgencyRevision,
    Interruption Interruption, DecisionRationale Rationale);
public enum FocusMode { NoTarget, ExplicitTarget, ChooseWithinAdmittedSet }
public sealed record FocusSelection(FocusMode Mode, Optional<EntityRef> Target,
    Revision AdmissionSetRevision, OwnedValues<EntityRef> AllowedTargets);
public enum FacingMode { Unspecified, WorldDirection, AdmittedLookPoint }
public sealed record FacingRequest(FacingMode Mode, Optional<WorldDirection> Direction,
    Optional<WorldPoint> LookPoint, Optional<EvidenceRef> Evidence, Degrees Tolerance);
public enum FireDisposition { None, Request, Cease }
public sealed record TargetFireIntent(FocusSelection Focus, FireDisposition Fire,
    OwnedValues<EvidenceRef> AdmissionEvidence, Optional<EngineTick> CeaseDeadline);
// Target and fire have ONE parent revision and ONE atomic delivery/validation unit.
public sealed record AimIntent(CommandHeader Header, TargetFireIntent TargetAndFire,
    FacingRequest Facing, Urgency Urgency, Revision UrgencyRevision,
    DecisionRationale Rationale);
public sealed record ActorIntent(MessageEnvelope Envelope, DecisionId Decision,
    MovementIntent Movement, AimIntent Aim)
{ public AbilityUseIntent? Ability {get;init;} }

public enum Support { Unknown, Supported, Conditional, Unsupported }
public enum ExecutionChannel { Movement, Facing, Fire }
public sealed record Capability(Fact<Support> Support, OwnedValues<ReasonId> Conditions);
public sealed record ChannelCoupling(ExecutionChannel Requested,
    ExecutionChannel Affected, Capability CanIsolate);
public sealed record MovementCapabilities(Capability GoalPose, Capability Hold,
    Capability Stop, Capability Cancel, Capability Jump, Capability Mantle,
    Fact<UnitsPerSecond> ExpectedSpeed, OwnedValues<ChannelCoupling> Couplings);
public sealed record AimCapabilities(Capability ExplicitFocus, Capability Facing,
    Capability FireRequest, Capability CeaseByDeadline, Capability ExclusiveAdmittedTarget,
    Capability Interrupt, Fact<Fraction> ExpectedHitProbability,
    OwnedValues<ChannelCoupling> Couplings);
public sealed record CapabilitySnapshot(MessageEnvelope Envelope, Revision Revision,
    MovementCapabilities Movement, AimCapabilities Aim);

public enum SubmissionStatus { Unknown, Accepted, Refused, Unsupported }
public enum ExecutionStatus { Unknown, Pending, Progressing, Arrived, Blocked,
    Stalled, Overridden, Cancelled }
public sealed record ExecutionLease(LeaseId Id, IntentRef Intent,
    ExecutionChannel Channel, EngineTick ExpiresAfterTick);
public sealed record SubmissionReceipt(MessageEnvelope Envelope, IntentRef Intent,
    ExecutionChannel Channel, SubmissionStatus Status, Optional<ExecutionLease> Lease,
    OwnedValues<ReasonId> Reasons);
public enum MovementGoalResultKind { Unknown, InProgress, GoalCompletedChooseNext, Interrupted }
public sealed record MovementGoalResult(GoalRef Goal, MovementGoalResultKind Kind,
    Optional<EventId> CompletionEvent);
public sealed record MovementOutcome(MessageEnvelope Envelope, IntentRef Intent,
    Fact<ExecutionStatus> Status, Fact<MovementGoalResult> GoalResult,
    Fact<WorldPose> Pose, Fact<Units> GoalDistance, Fact<Units> Progress,
    Fact<UnitsPerSecond> Speed, Fact<bool> WithinTolerance,
    Fact<Seconds> TimeWithinTolerance, OwnedValues<EvidenceRef> Evidence);
public sealed record AimOutcome(MessageEnvelope Envelope, IntentRef Intent,
    FocusSelection RequestedFocus, Fact<WorldAngles> AppliedAngles,
    Fact<Degrees> AlignmentError, Fact<bool> ShotObserved,
    Fact<TargetState> ShotRecipient, OwnedValues<EvidenceRef> Evidence);
public sealed record LifecycleEvent(MessageEnvelope Envelope, LifecycleKind Kind);
public enum LifecycleKind { Activate, ResetLife, EndSession, Deactivate }

public enum FirePermissionStatus { Unknown, Allowed, Denied, Unsupported }
public sealed record FireCheckRequest(MessageEnvelope Envelope, IntentRef AimIntent,
    EntityRef Focus, Revision AdmissionSetRevision, OwnedValues<EvidenceRef> Evidence,
    BudgetRef RayBudget);
public sealed record FirePermission(MessageEnvelope Envelope, IntentRef AimIntent,
    EntityRef Focus, Revision AdmissionSetRevision, FirePermissionStatus Status, OwnedValues<ReasonId> Reasons,
    OwnedValues<EvidenceRef> Evidence);
public interface IObservationSnapshots { ObservationSnapshot Read(in BotTickContext context); }
public interface IMovementIntents { SubmissionReceipt Submit(in MovementIntent intent, in BotTickContext context); }
public interface IAimIntents { SubmissionReceipt Submit(in AimIntent intent, in BotTickContext context); }
public interface IFirePermission { FirePermission Check(in FireCheckRequest request, in BotTickContext context); }
public interface IExecutionOutcomeIntake
{
    void Accept(in SubmissionReceipt receipt);
    void Accept(in MovementOutcome outcome);
    void Accept(in AimOutcome outcome);
    void Accept(in CombatOutcome outcome);
}
public interface IReactiveUtility { ActorIntent Decide(ObservationSnapshot snapshot, in BotTickContext context); }
public interface IMovementAdapter { SubmissionReceipt Apply(in MovementIntent intent, in BotTickContext context); }
public interface IAimAdapter { SubmissionReceipt Apply(in AimIntent intent, in FirePermission permission, in BotTickContext context); }
public interface IBotSessionLifecycle : IDisposable { void Reset(in LifecycleEvent lifecycle); }

public readonly record struct BotSlot(BotId Bot, TeamId Team, LaneId Lane);
public sealed record BotSessionStart(BotSlot Slot, BotSession Session,
    GameBuild Build, Revision Configuration);
public sealed record MatchStartContext(MatchId Match, GameBuild Build,
    TimePoint Now, Revision Configuration);
public sealed record ModuleReadiness(bool Ready, OwnedValues<ReasonId> Reasons);
public interface IMatchInitializable
{
    ModuleReadiness Initialize(MatchStartContext context); // engine thread; no activation
}
public interface IBotActivatable
{
    ModuleReadiness Activate(in BotTickContext context); // after all prerequisites ready
    void Deactivate(in BotTickContext context); // revoke authority before teardown
}
public interface IPerceptionSession : IObservationSnapshots, IFirePermission,
    IExecutionOutcomeIntake, IBotSessionLifecycle, IBotActivatable { }
public interface IUtilitySession : IReactiveUtility, IBotSessionLifecycle { }
public interface IMovementSession : IMovementIntents, IBotSessionLifecycle,
    IBotActivatable
{
    void Advance(in BotTickContext context);
}
public interface IAimSession : IAimIntents, IBotSessionLifecycle, IBotActivatable
{
    void Advance(in BotTickContext context);
}
public interface IMovementAdapterSession : IMovementAdapter,
    IBotSessionLifecycle, IBotActivatable { }
public interface IAimAdapterSession : IAimAdapter,
    IBotSessionLifecycle, IBotActivatable { }
public interface IBotBrain : IUtilitySession { }
public interface IBotRuntimeSession : IBotSessionLifecycle, IBotActivatable
{
    void Tick(in BotTickContext context);
}
public interface IPerceptionFactory
{ IPerceptionSession Create(BotSessionStart start); }
public interface IReactiveUtilityFactory
{ IUtilitySession Create(BotSessionStart start); }
public interface IMovementFactory
{ IMovementSession Create(BotSessionStart start, IExecutionOutcomeIntake outcomes); }
public interface IAimFactory
{ IAimSession Create(BotSessionStart start, IFirePermission firePermission,
    IExecutionOutcomeIntake outcomes); }
public interface IMovementAdapterFactory
{ IMovementAdapterSession Create(BotSessionStart start, IExecutionOutcomeIntake outcomes); }
public interface IAimAdapterFactory
{ IAimAdapterSession Create(BotSessionStart start, IExecutionOutcomeIntake outcomes); }
public interface IBotBrainFactory
{
    IBotBrain Create(BotSessionStart start);
}
public interface IBotSessionFactory
{
    IBotRuntimeSession Create(BotSlot slot);
    void Release(IBotRuntimeSession session);
}
