using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Decision;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
internal static partial class LeashingNativeController
{
    private static PositionEstimate ResolveRouteAlternative(Actor a,in LeashCommand intent,PositionEstimate self,uint brain,bool valid,DelegationNativeState ownership)
    {
        float now=GlobalVars.CurTime;int tick=GlobalVars.TickCount;a.RouteRecoveryChecked=false;
        bool moving=valid&&self.HasValue&&intent.MoveRequested&&!intent.HoldOnly&&!DelegationHoldExperiment;
        a.RouteRecovery.Sync(a.Life,brain,a.DelegationUrgentRevision,now,intent.Stand,moving);
        a.RouteRecoveryStatus=a.RouteRecovery.Alternative.HasValue?"cached-alternative":"not-triggered";
        if(moving&&a.RouteRecovery.ShouldCheck(tick,now,ownership.Schedule!=null,ownership.Schedule=="SCHED_MOVE_WITHOUT_GOAL",ownership.Schedule=="SCHED_FORCED_GO"))
        {
            a.RouteRecovery.Checked(now);a.RouteRecoveryChecked=true;a.RouteRecoveryStatus="no-fresh-behind-candidate";
            // Fresh means capture time, not the estimate's carried age. Never query every candidate.
            if(a.Home.HasValue&&now>=a.RecoveryCandidatesAt&&now-a.RecoveryCandidatesAt<=.5f)
            {
                var lane=LaneGeometryCatalog.Current[a.Lane];float progress=lane.ProjectXY(self.Value,a.Team).Progress;
                PositionEstimate selected=default;float best=float.PositiveInfinity;
                float currentDanger=ScoreStructurePoint(a,self.Value,self.Value).Total;
                foreach(var candidate in a.Positions)
                {
                    if(!candidate.NativeSnapConfirmed||!candidate.Point.HasValue)continue;
                    var at=candidate.Point.Value;
                    if(!RouteAlternativeRecovery.Candidate(self.Value,a.Home.Value,at,intent.Stand.Value)
                        ||a.RouteRecovery.LastRequestedPoint is{} failedPoint&&Vector3.Distance(at,failedPoint)<RouteAlternativeRecovery.MinimumSeparation
                        ||lane.ProjectXY(at,a.Team).Progress>progress-RouteAlternativeRecovery.BackwardDistance
                        ||ScoreStructurePoint(a,self.Value,at).Total>currentDanger)continue;
                    float distance=Vector3.Distance(self.Value,at);if(distance<best){best=distance;selected=candidate.Point;}
                }
                if(selected.HasValue)
                {
                    // Current floor origin only; selected endpoint was already natively snapped in PreparePoints.
                    a.Snaps++;var origin=Nav.GetNearestPoint(self.Value,maxDistance:100,hull:0);
                    if(origin is{} from&&Vector3.Distance(from,self.Value)<=50)
                    {
                        try
                        {
                            var path=GlobalNav.FindPath(from,selected.Value,hull:0,allowPartial:false,retreat:true);
                            bool admitted=GlobalNav.LastStatus=="admitted",complete=path!=null&&!GlobalNav.LastNativeFailed;
                            a.RouteRecovery.Queried(admitted,complete,selected);
                            a.RouteRecoveryStatus=complete?"validated-alternative":admitted?"alternative-route-failed":GlobalNav.LastStatus;
                        }
                        catch(Exception error)
                        {a.RouteRecovery.Queried(true,false,selected);a.RouteRecoveryStatus="query-exception:"+error.GetType().Name;}
                    }
                    else a.RouteRecoveryStatus="origin-snap-unavailable";
                }
            }
        }
        return a.RouteRecovery.Resolve(intent.Stand);
    }
}
