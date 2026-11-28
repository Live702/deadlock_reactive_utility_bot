using Bot.Contracts;
namespace Bot.Perception;
// Development geometry defaults; inferred safety is not an omniscient certificate.
public sealed record PhaseSafeAreaInput(float? BehindWaveUnits,float? NearbyAllyDistance,float? EnemyFarmLead,
    bool? StrongEnemyNearby,bool? UnseenEnemyArriving,float UnknownEnemyMargin=100,float TeammateRadius=600,bool? OwnStructureCover=null)
{
    // N5_SAFE_AREA_EVIDENCE (n2 22:11; default OFF = false = today's expression exactly).
    public bool EvidenceMode {get;init;}
}
public static class PhaseSafeArea
{
    public const string NoCoverUnknown="NoCoverNoEnemyUnknown";
    // (b) UNSEEN by native decay (n2 22:11). Evidence is fresh for the native reveal (citadel_default_reveal_duration
    // 0.25 s, n8 21:43); after that a hero is a BELIEF that it may arrive: distance <= reach + age x speed, where
    // reach = citadel_fow_player_range 2500 (sourced; the enemy's own sight reach, not our weapon range) and speed =
    // 400 u/s (the existing developer prior). CAPPED: after 10 s (disclosed prior) the hero stops counting near any
    // stand, so the radius never exceeds 2500 + 10 x 400 = 6500 u. Replaces the uncapped a.Range + age x 400.
    public const float FreshSeconds=.25f,EnemyReachUnits=2500f,HeroSpeedUnitsPerSecond=400f,BeliefCapSeconds=10f;
    public static float BeliefRadius(float ageSeconds)=>EnemyReachUnits+Math.Clamp(ageSeconds,0,BeliefCapSeconds)*HeroSpeedUnitsPerSecond;
    public static bool UnseenBelief(float? evidenceAt,float now,float distance)
    {
        if(evidenceAt is not{} at||!float.IsFinite(at)||!float.IsFinite(now)||!float.IsFinite(distance)||distance<0)return false;
        float age=now-at;
        if(age<0||age<=FreshSeconds||age>BeliefCapSeconds)return false; // fresh = seen (not unseen); stale past the cap = gone
        return distance<=BeliefRadius(age);
    }
    public static PhaseSafetyAssessment Assess(PhaseSafeAreaInput x)
    {
        float farm=x.EnemyFarmLead is{} f&&float.IsFinite(f)?Math.Clamp(f,0,3)*100:50;
        float unseen=x.UnseenEnemyArriving==false?0:x.UnknownEnemyMargin;
        if(x.StrongEnemyNearby==true||x.UnseenEnemyArriving==true)
            return new(PhaseSafetyState.Dangerous,x.BehindWaveUnits,x.NearbyAllyDistance,farm,unseen,"AdmittedStrongOrUnseenThreat");
        bool wave=x.BehindWaveUnits is{} lag&&float.IsFinite(lag)&&lag>0&&lag>=farm+unseen;
        bool allies=x.NearbyAllyDistance is{} distance&&float.IsFinite(distance)&&distance>=0&&distance<=Math.Max(0,x.TeammateRadius-farm-unseen);
        // USER: just behind our own structure is the safest place for a laner (FIX F, N5_STRUCTURE_COVER).
        bool cover=x.OwnStructureCover==true;
        // (a) FAB: DANGEROUS = near strong or unseen enemies (handled above). Under the flag, no cover with no such
        // enemy is UNKNOWN, not Dangerous; the real-threat stand danger carries any cost.
        if(x.EvidenceMode&&!wave&&!allies&&!cover)
            return new(PhaseSafetyState.Unknown,x.BehindWaveUnits,x.NearbyAllyDistance,farm,unseen,NoCoverUnknown);
        var state=wave||allies||cover?PhaseSafetyState.Safe:x.BehindWaveUnits is null&&x.NearbyAllyDistance is null?PhaseSafetyState.Unknown:PhaseSafetyState.Dangerous;
        return new(state,x.BehindWaveUnits,x.NearbyAllyDistance,farm,unseen,cover&&!wave&&!allies?"OwnStructureCover":"EstimatedCover; unknownFarm=50u/unseen=100u defaults; not proof of no enemies");
    }
}
