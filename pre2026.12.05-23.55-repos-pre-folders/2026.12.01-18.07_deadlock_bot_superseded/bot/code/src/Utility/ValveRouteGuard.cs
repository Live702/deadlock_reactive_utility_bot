using System.Numerics;
namespace Bot.Utility;

// Fix D (n4 behaviour 5, run 88): on Valve's movement executor the same unreachable goal was
// re-issued every 3 s and every transient non-move tick released the order, so the handover
// flapped FORCED_GO / MOVE_WITHOUT_GOAL / PUSH_LANE while the goal distance stayed flat.
// Developer priors: no progress = under 150 u gained toward the goal in 5 s.
public sealed record ValveRouteGuardProfile(double FlatSeconds=5,float FlatDistance=150,float GoalChange=150,
    float DetourMinimum=400,float Arrival=150,double DetourSeconds=8,double ReleaseDebounceSeconds=.4)
{
    public void Validate()
    {
        if(!double.IsFinite(FlatSeconds)||FlatSeconds<=0||!float.IsFinite(FlatDistance)||FlatDistance<=0||!float.IsFinite(GoalChange)||GoalChange<=0||
            !float.IsFinite(DetourMinimum)||DetourMinimum<0||!float.IsFinite(Arrival)||Arrival<=0||!double.IsFinite(DetourSeconds)||DetourSeconds<=0||
            !double.IsFinite(ReleaseDebounceSeconds)||ReleaseDebounceSeconds<0||ReleaseDebounceSeconds>1)
            throw new ArgumentException("Invalid Valve route guard profile");
    }
}
public readonly record struct RouteGuardResult(Vector3 Destination,bool Detour,string Reason,bool RouteFailure,float GoalDistance);

public sealed class ValveRouteGuard
{
    private readonly ValveRouteGuardProfile p;
    private uint life;private bool begun,hasGoal,detourUsed;private double last=double.NegativeInfinity,windowAt,detourAt,nonMoveSince=double.NaN;
    private Vector3 goal;private float windowDistance;private Vector3? detour;
    public ValveRouteGuard(ValveRouteGuardProfile? profile=null){p=profile??new();p.Validate();}
    public ValveRouteGuardProfile Profile=>p;
    public long Failures {get;private set;}
    public Vector3? ActiveDetour=>detour;
    private void Own(uint actorLife,double now)
    {
        if(!begun||actorLife!=life||now<last){begun=true;life=actorLife;hasGoal=false;detour=null;detourUsed=false;nonMoveSince=double.NaN;}
        last=now;
    }
    // Called each frame a Move toward destination is requested. Returns the point Valve should
    // be given: the goal, or once per goal a known lane waypoint after a flat-distance failure.
    public RouteGuardResult Route(uint actorLife,double now,Vector3 self,Vector3 destination,ReadOnlySpan<Vector3> waypoints)
    {
        Own(actorLife,now);nonMoveSince=double.NaN;
        if(!hasGoal||Vector3.Distance(goal,destination)>=p.GoalChange)
        {goal=destination;hasGoal=true;windowAt=now;windowDistance=Vector3.Distance(self,destination);detour=null;detourUsed=false;}
        float distance=Vector3.Distance(self,goal);
        if(detour is{} d)
        {
            if(Vector3.Distance(self,d)>p.Arrival&&now-detourAt<p.DetourSeconds)return new(d,true,"Detour",false,distance);
            detour=null;windowAt=now;windowDistance=distance;
        }
        if(distance<=p.Arrival||windowDistance-distance>=p.FlatDistance){windowAt=now;windowDistance=distance;return new(goal,false,"Goal",false,distance);}
        if(now-windowAt<p.FlatSeconds)return new(goal,false,"Goal",false,distance);
        windowAt=now;windowDistance=distance;Failures++;
        if(!detourUsed&&Choose(self,goal,waypoints) is{} w){detour=w;detourAt=now;detourUsed=true;return new(w,true,"FlatDistanceDetour",true,distance);}
        return new(goal,false,"FlatDistanceNoDetour",true,distance);
    }
    // Called on a non-move tick while a Valve order is active: true when the release has
    // persisted past the debounce, so a transient hold does not flap the handover.
    public bool ShouldRelease(uint actorLife,double now)
    {
        Own(actorLife,now);
        if(double.IsNaN(nonMoveSince))nonMoveSince=now;
        return now-nonMoveSince>=p.ReleaseDebounceSeconds;
    }
    // The detour could not be snapped: keep the goal, and the one detour for this goal is spent.
    public void CancelDetour()=>detour=null;
    public void Released(){hasGoal=false;detour=null;detourUsed=false;nonMoveSince=double.NaN;}
    // Nearest known waypoint to the bot that is a real detour: not on top of the bot or the goal.
    public Vector3? Choose(Vector3 self,Vector3 target,ReadOnlySpan<Vector3> waypoints)
    {
        Vector3? best=null;float distance=float.PositiveInfinity;
        foreach(var w in waypoints)
        {
            if(!float.IsFinite(w.X)||!float.IsFinite(w.Y)||!float.IsFinite(w.Z))continue;
            float fromSelf=Vector3.Distance(self,w);
            if(fromSelf<p.DetourMinimum||Vector3.Distance(w,target)<p.DetourMinimum)continue;
            if(fromSelf<distance){best=w;distance=fromSelf;}
        }
        return best;
    }
}
