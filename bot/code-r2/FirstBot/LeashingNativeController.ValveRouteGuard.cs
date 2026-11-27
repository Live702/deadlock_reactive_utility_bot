using Bot.Utility;
using DeadworksManaged.Api;
using MetaBot.Decision;
using MetaBot.Decision.Fixtures;
using MetaBot.Decision.Motor;
using System.Numerics;
// Fix D (n4 behaviour 5): one stable Valve handover per goal and a flat-distance route-failure
// detour through a known lane waypoint. Valve executor only. Default OFF; N5_VALVE_ROUTE_GUARD=1.
internal static partial class LeashingNativeController
{
    internal static readonly bool ValveRouteGuardEnabled=Environment.GetEnvironmentVariable("N5_VALVE_ROUTE_GUARD")=="1";
    internal const float LaneWaypointSpacing=400;
    private sealed class ValveRouteState {internal readonly ValveRouteGuard Guard=new();internal Vector3? SnappedDetour;internal int StallReissues;internal long Debounced,SuppressedStallReissues;}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,ValveRouteState> ValveRouteStates=new();
    private static readonly Dictionary<(int Lane,int Team),Vector3[]> LaneWaypoints=new();
    private static Vector3[] KnownLaneWaypoints(int lane,int team)
    {
        if(LaneWaypoints.TryGetValue((lane,team),out var cached))return cached;
        if(!LaneGeometryCatalog.Current.TryGetValue(lane,out var geometry))return LaneWaypoints[(lane,team)]=[];
        var points=new List<Vector3>();for(float s=0;s<=geometry.Length;s+=LaneWaypointSpacing)points.Add(geometry.AtProgress(s,team));
        return LaneWaypoints[(lane,team)]=points.ToArray();
    }
    // Move frame: the destination Valve is handed (the goal, or once per goal a snapped lane detour).
    private static Vector3 RouteValveGoal(Actor a,CCitadelPlayerPawn pawn,Vector3 destination)
    {
        if(!ValveRouteGuardEnabled||a.Executor!=LeashMovementExecutor.Valve||!PositionEstimate.Finite(destination))return destination;
        var state=ValveRouteStates.GetValue(a,_=>new());
        var routed=state.Guard.Route(a.Life,GlobalVars.CurTime,pawn.Position,destination,KnownLaneWaypoints(a.Lane,a.Team));
        if(routed.RouteFailure)
        {
            Vector3? snapped=routed.Detour?Nav.GetNearestPoint(routed.Destination,maxDistance:250,hull:0):null;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_VALVE_ROUTE_GUARD",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,tick=GlobalVars.TickCount,
                reason=routed.Reason,goal=new{x=destination.X,y=destination.Y,z=destination.Z},goalDistance=routed.GoalDistance,
                detour=snapped is{} w?new{x=w.X,y=w.Y,z=w.Z}:null,failures=state.Guard.Failures,debounced=state.Debounced,suppressedStallReissues=state.SuppressedStallReissues,
                scope="flat goal distance (<150 u gain in 5 s) on Valve's executor; one detour per goal through a known lane waypoint; not native path-failure proof"});
            state.SnappedDetour=snapped;
            if(routed.Detour&&snapped is null){state.Guard.CancelDetour();return destination;}
        }
        return routed.Detour&&state.SnappedDetour is{} point?point:destination;
    }
    // One stable handover per goal: the identical goal is re-asserted on a stall at most once;
    // further stalls are left to the flat-distance detour above.
    private static MoveOrderReason StableValveHandover(Actor a,MoveOrderReason reason)
    {
        if(!ValveRouteGuardEnabled||a.Executor!=LeashMovementExecutor.Valve)return reason;
        var state=ValveRouteStates.GetValue(a,_=>new());
        if(reason==MoveOrderReason.Goal)state.StallReissues=0;
        else if(reason==MoveOrderReason.Stall&&state.StallReissues++>=1){state.SuppressedStallReissues++;return MoveOrderReason.None;}
        return reason;
    }
    // Non-move tick with an active Valve order: keep the order through a transient hold.
    private static bool DebounceValveRelease(Actor a,uint intentActor,int intentTick)
    {
        if(!ValveRouteGuardEnabled||a.Executor!=LeashMovementExecutor.Valve||!a.NativeOrder.Active||LeashAiGuard.Stopped||PluginFrameCosts.WindowEnded||
            intentActor!=a.Handle||intentTick!=GlobalVars.TickCount)return false;
        var state=ValveRouteStates.GetValue(a,_=>new());
        if(state.Guard.ShouldRelease(a.Life,GlobalVars.CurTime))return false;
        state.Debounced++;return true;
    }
    private static void ValveOrderReleased(Actor a){if(ValveRouteGuardEnabled&&ValveRouteStates.TryGetValue(a,out var state)){state.Guard.Released();state.StallReissues=0;}}
}
