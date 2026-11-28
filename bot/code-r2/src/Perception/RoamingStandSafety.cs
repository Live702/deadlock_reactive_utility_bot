using Bot.Contracts;
namespace Bot.Perception;

// n2 19:05 GO / n1 21:4x (N5_SAFE_TEAM_FACTS, default OFF): the roaming Safe() test for a stand judged only from the
// acting bot's OWN local troop/ally facts refused remote and ENDING DefendWalker stands as Unknown (run 95: 20 of 117
// DefendWalker rows, all ENDING). The fix changes the INPUTS, not the rule and not any score:
// - the wave lag also uses TEAM-KNOWN own grounded troopers (minimap allies, USER policy 2026.11.25);
// - our own structure covering the stand (the existing LaningPlay Covers rule) is OwnStructureCover, unless an
//   ADMITTED enemy hero (corrected TeamKnowledge only) is nearer to the stand than the covering structure.
// The same PhaseSafeArea.Assess decides; the same StructureSafetyRules.MayOccupy still applies at the call site.
public readonly record struct RoamingStandFacts(
    float? LocalLag,float? TeamLag,float? NearbyAllyDistance,bool StrongEnemyNearby,
    float? CoveringStructureDistance,float? NearestAdmittedEnemyHeroDistance);

public static class RoamingStandSafety
{
    public static PhaseSafetyAssessment Assess(bool teamFacts,RoamingStandFacts f)
    {
        if(!teamFacts)return PhaseSafeArea.Assess(new(f.LocalLag,f.NearbyAllyDistance,null,f.StrongEnemyNearby,null));
        return PhaseSafeArea.Assess(new(Lag(f.LocalLag,f.TeamLag),f.NearbyAllyDistance,null,f.StrongEnemyNearby,null,OwnStructureCover:CoverHolds(f)?true:null));
    }

    // Team-known troopers are a superset of the local ones; the farthest-forward own wave defines the lag. Without a
    // finite team lag the local value passes through UNCHANGED (null / NaN included), so no input is reinterpreted.
    public static float? Lag(float? local,float? team)
        =>!Finite(team)?local:Finite(local)?MathF.Max(local!.Value,team!.Value):team;

    // Cover holds when an own structure covers the stand and no admitted enemy hero is nearer to the stand than it.
    // An unknown enemy distance is no admitted enemy (positive evidence only, as everywhere in Safe()).
    public static bool CoverHolds(RoamingStandFacts f)
        =>Finite(f.CoveringStructureDistance)&&f.CoveringStructureDistance>=0
          &&!(Finite(f.NearestAdmittedEnemyHeroDistance)&&f.NearestAdmittedEnemyHeroDistance<f.CoveringStructureDistance);

    static bool Finite(float? x)=>x is{} v&&float.IsFinite(v);
}
