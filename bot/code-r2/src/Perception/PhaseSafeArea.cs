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
