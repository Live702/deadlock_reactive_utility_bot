using System.Numerics;

namespace MetaBot.Decision.Motor;

public enum RouteJumpReason { NoObstacle, NoForwardRouteIntent, NotGrounded, AlreadyPulsed, Obstacle }
public readonly record struct RouteJumpDecision(bool Press,RouteJumpReason Reason);

// A nav Jump/Climb waypoint is obstacle evidence, not a stuck timer. One press
// per waypoint/life; replanning or landing at the SAME waypoint never rearms it.
public sealed class RouteJumpPulse
{
    private uint life;
    private Vector3? waypoint;
    private bool pulsed;

    public static bool TowardWaypoint(Vector2 worldMove,Vector3 self,Vector3 target)
    {
        if(!float.IsFinite(worldMove.X)||!float.IsFinite(worldMove.Y)
            ||!float.IsFinite(self.X)||!float.IsFinite(self.Y)||!float.IsFinite(self.Z)
            ||!float.IsFinite(target.X)||!float.IsFinite(target.Y)||!float.IsFinite(target.Z))return false;
        float progress=Vector2.Dot(worldMove,new Vector2(target.X-self.X,target.Y-self.Y));
        return float.IsFinite(progress)&&progress>0;
    }

    public RouteJumpDecision Decide(uint currentLife,Vector3? routeWaypoint,bool obstacle,bool forwardRouteIntent,bool grounded)
    {
        if(life!=currentLife){life=currentLife;waypoint=null;pulsed=false;}
        bool finite=routeWaypoint is{} point&&float.IsFinite(point.X)&&float.IsFinite(point.Y)&&float.IsFinite(point.Z);
        if(finite&&waypoint!=routeWaypoint){waypoint=routeWaypoint;pulsed=false;}
        // Keep the latch through a transient missing route, e.g. a re-path retry.
        if(!finite||!obstacle)return new(false,RouteJumpReason.NoObstacle);
        if(!forwardRouteIntent)return new(false,RouteJumpReason.NoForwardRouteIntent);
        if(!grounded)return new(false,RouteJumpReason.NotGrounded);
        if(pulsed)return new(false,RouteJumpReason.AlreadyPulsed);
        pulsed=true;return new(true,RouteJumpReason.Obstacle);
    }
}
