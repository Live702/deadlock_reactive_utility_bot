using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;

internal sealed record TrooperDeath(uint Handle,int Team,int Lane,Vector3 Position,float Time);
internal sealed record OriginCorrelation(TrooperDeath? Death,int CandidateCount,int? Lane,float? TimeDelta,float? DistanceDelta,string Evidence);
internal static class SoulOriginTracker
{
    internal const float MaximumDelay=1f;
    internal const float DiagnosticHistory=5f;
    internal const float MaximumSeparation=200f;
    private static readonly List<TrooperDeath> Deaths=new();
    internal static void Clear()=>Deaths.Clear();
    internal static void Record(CNPC_Trooper victim)
    {
        var death=new TrooperDeath(victim.EntityHandle,victim.TeamNum,victim.Lane,victim.Position,GlobalVars.CurTime);
        Deaths.Add(death);
        Deaths.RemoveAll(d=>GlobalVars.CurTime-d.Time>DiagnosticHistory);
        if(Deaths.Count>128) Deaths.RemoveAt(0);
        Console.WriteLine("N5_TROOPER_DEATH "+JsonSerializer.Serialize(new {
            handle=death.Handle,team=death.Team,lane=death.Lane,time=death.Time,
            position=new{x=death.Position.X,y=death.Position.Y,z=death.Position.Z},source="entity_killed event resolved to CNPC_Trooper"
        }));
    }
    internal static OriginCorrelation Match(CBaseEntity pickup)
    {
        var lanes=LaneGeometryCatalog.Current.Values
            .Where(lane=>lane.Project(pickup.Position,2).LateralDistance<=new MetaBot.Model.LaneThresholds().CorridorWidth).ToArray();
        if(lanes.Length!=1)
        {
            LogUnmatched(pickup,null,0,"pickup lane corridor absent/ambiguous");
            return new(null,0,null,null,null,"unknown pickup lane; corridor absent/ambiguous");
        }
        int laneId=lanes[0].Lane;
        var candidates=Deaths.Where(d=>d.Lane==laneId && d.Team==pickup.TeamNum &&
            GlobalVars.CurTime-d.Time>=0 && GlobalVars.CurTime-d.Time<=MaximumDelay &&
            Vector3.Distance(d.Position,pickup.Position)<=MaximumSeparation).ToArray();
        var chosen=candidates.Length==1?candidates[0]:null;
        if(chosen==null) LogUnmatched(pickup,laneId,candidates.Length,"zero-or-multiple-team-and-lane-matches");
        return new(chosen,candidates.Length,laneId,chosen==null?null:GlobalVars.CurTime-chosen.Time,
            chosen==null?null:Vector3.Distance(chosen.Position,pickup.Position),
            "developer-default event/time/position correlation, unverified origin");
    }    private static void LogUnmatched(CBaseEntity pickup,int? lane,int candidateCount,string reason)
    {
        var nearby=Deaths.Where(d=>GlobalVars.CurTime-d.Time>=0 && GlobalVars.CurTime-d.Time<=DiagnosticHistory &&
            Vector3.Distance(d.Position,pickup.Position)<=800f).Select(d=>new {
                d.Handle,d.Team,d.Lane,timeDelta=GlobalVars.CurTime-d.Time,
                distanceDelta=Vector3.Distance(d.Position,pickup.Position),matchesPickupTeam=d.Team==pickup.TeamNum,
                matchesInferredLane=d.Lane==lane
            }).ToArray();
        Console.WriteLine("N5_SOUL_ORIGIN_UNMATCHED "+JsonSerializer.Serialize(new {
            time=GlobalVars.CurTime,pickup=pickup.EntityHandle,pickupTeam=pickup.TeamNum,inferredLane=lane,
            candidateCount,reason,nearbyDeaths=nearby,inspectionRadius=800f,matchRadius=MaximumSeparation,
            matchTimeWindow=MaximumDelay,diagnosticTimeWindow=DiagnosticHistory,
            teamAssumption="pickup.TeamNum equals victim trooper TeamNum; unverified"
        }));
    }

}
