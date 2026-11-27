using Bot.Contracts;
namespace Bot.Perception;
// Development geometry defaults; inferred safety is not an omniscient certificate.
public sealed record PhaseSafeAreaInput(float? BehindWaveUnits,float? NearbyAllyDistance,float? EnemyFarmLead,
    bool? StrongEnemyNearby,bool? UnseenEnemyArriving,float UnknownEnemyMargin=100,float TeammateRadius=600);
public static class PhaseSafeArea
{
    public static PhaseSafetyAssessment Assess(PhaseSafeAreaInput x)
    {
        float farm=x.EnemyFarmLead is{} f&&float.IsFinite(f)?Math.Clamp(f,0,3)*100:50;
        float unseen=x.UnseenEnemyArriving==false?0:x.UnknownEnemyMargin;
        if(x.StrongEnemyNearby==true||x.UnseenEnemyArriving==true)
            return new(PhaseSafetyState.Dangerous,x.BehindWaveUnits,x.NearbyAllyDistance,farm,unseen,"AdmittedStrongOrUnseenThreat");
        bool wave=x.BehindWaveUnits is{} lag&&float.IsFinite(lag)&&lag>0&&lag>=farm+unseen;
        bool allies=x.NearbyAllyDistance is{} distance&&float.IsFinite(distance)&&distance>=0&&distance<=Math.Max(0,x.TeammateRadius-farm-unseen);
        var state=wave||allies?PhaseSafetyState.Safe:x.BehindWaveUnits is null&&x.NearbyAllyDistance is null?PhaseSafetyState.Unknown:PhaseSafetyState.Dangerous;
        return new(state,x.BehindWaveUnits,x.NearbyAllyDistance,farm,unseen,"EstimatedCover; unknownFarm=50u/unseen=100u defaults; not proof of no enemies");
    }
}
