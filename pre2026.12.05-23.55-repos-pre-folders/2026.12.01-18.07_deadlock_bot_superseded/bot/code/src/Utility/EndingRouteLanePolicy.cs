using Bot.Contracts;

namespace Bot.Utility;

public static class EndingRouteLanePolicy
{
    // Patron lane 3 is an objective label, not a physical lane centerline.
    // This selects a routing hint only; admission and the objective remain intact.
    public static int Resolve(bool enabled, EndingObjectiveKind kind, int objectiveLane,
        int actorLane, bool objectiveGeometryKnown, bool actorGeometryKnown)
        => enabled && kind is (EndingObjectiveKind.Patron or EndingObjectiveKind.PatronPit)
            && !objectiveGeometryKnown && actorLane is (1 or 4 or 6) && actorGeometryKnown
            ? actorLane : objectiveLane;
}
