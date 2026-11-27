namespace Bot.Contracts;

// Narrow migration seams. RaySubjectKey is an opaque binding-scoped cache identity,
// not an admitted entity, session or target authorization. Never cast native handles.
// The legacy binding owns lifetime/serial mapping. Query/results stay on the engine thread.
public readonly record struct RaySubjectKey(ulong Value);
public readonly record struct FireRayQuery(RaySubjectKey Observer, RaySubjectKey Target,
    EngineTick Tick, WorldPoint Origin, WorldPoint Endpoint);
public readonly record struct FireRaySample(float Fraction, bool StartInSolid, bool HitTarget);
public readonly record struct FireRayResult(KnowledgeState State, bool Clear,
    bool BudgetDenied, EngineTick Tick, float ObservedAt, float Fov);
public interface ISynchronousFireRayBudget
{ bool TrySpend(RaySubjectKey observer, EngineTick tick); }
public interface IFireRayBinding
{ FireRaySample Trace(in FireRayQuery query); }
public interface ISynchronousFireRay
{
    FireRayResult Check(in FireRayQuery query, EngineTick currentTick,
        float observedAt, float fov);
}
// Assessment of the legacy point-distance predicate, not admission or a fire permit.
public readonly record struct PointRangeAssessment(bool GeometryValid, bool InRange);
public interface IPointRangeAssessment
{ PointRangeAssessment Assess(WorldPoint eye, WorldPoint point, Units range); }

// Narrow migration observation projected from the same admitted target/own-eye inputs.
// Pure values only; neither range flag is admission, visibility or firing authority.
public readonly record struct TargetRangeObservation(PointRangeAssessment Observer, PointRangeAssessment Primary);
