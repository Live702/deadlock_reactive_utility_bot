using System.Numerics;
using Bot.Contracts;
namespace MetaBot.Movement.Legacy;

// Executor mechanics only. Never writes utility state or reports goal completion.
internal static class OwnArrivalInhibit
{
    internal const float MechanicalRadius=25;
    internal const ulong RecoveryMask=2UL|(1UL<<48)|(1UL<<44); // Jump, Mantle, Innate1; SDK d210ecf2.
    internal static ulong ObservedRecoveryBits(ulong held,ulong changed,ulong scroll)=>(held|changed|scroll)&RecoveryMask;
    internal static bool AttemptFrameIsFresh(int observedTick,int tick,uint observedLife,uint life,ulong observedEpoch,ulong epoch)
    {
        long age=(long)tick-observedTick;
        return observedTick>=0&&age is >=0 and <=1&&observedLife!=0&&observedLife==life&&observedEpoch==epoch;
    }
    internal static bool CommandIsFresh(bool fresh,int decisionTick,int lifeStartedTick,uint intentLife,uint life)
        =>fresh&&decisionTick>=lifeStartedTick&&intentLife==life;
    internal static Vector2? CommandOverride(bool running,bool released,bool fresh,Vector2 world)
        =>!running?Vector2.Zero:released||!fresh?null:world;
    internal static bool MustStop(bool current,bool selfKnown,bool standKnown,bool moveRequested,bool holdOnly,
        Vector3 self,Vector3 stand,float radius,DistanceMetric metric)
        =>!current||!selfKnown||holdOnly||!moveRequested||!standKnown||!Finite(self)||!Finite(stand)
            ||!float.IsFinite(radius)||radius<0||metric is not (DistanceMetric.PlanarXY or DistanceMetric.SpatialXYZ)
            ||WithinArrival(self,stand,radius,metric);

    internal static bool WithinArrival(Vector3 self,Vector3 stand,float radius,DistanceMetric metric)
    {
        // The local route radius is not permission to complete a common utility goal.
        double dx=(double)stand.X-self.X,dy=(double)stand.Y-self.Y;
        double dz=metric==DistanceMetric.SpatialXYZ?(double)stand.Z-self.Z:0;
        return dx*dx+dy*dy+dz*dz<=(double)radius*radius;
    }
    internal static bool HasHorizontalMove(Vector3 self,Vector3 waypoint)
        =>Finite(self)&&Finite(waypoint)&&Vector2.DistanceSquared(new(self.X,self.Y),new(waypoint.X,waypoint.Y))>1;
    private static bool Finite(Vector3 v)=>float.IsFinite(v.X)&&float.IsFinite(v.Y)&&float.IsFinite(v.Z);
}

// Per-actor executor ownership only. A stale feed cannot create a permanent Hold.
internal sealed class OwnArrivalFreshness
{
    internal const float StaleLimitSeconds=0; // n2 21.43: immediate RELEASE, zero stale lease extension.
    private uint life;
    private float staleAt=float.NaN,lastTime=float.NaN;
    internal uint CurrentLife=>life;
    internal bool Released {get;private set;}
    internal long StaleCalls {get;private set;}
    internal long ReleaseTransitions {get;private set;}
    internal float StaleSeconds {get;private set;}
    internal bool Observe(uint currentLife,float now,bool fresh)
    {
        if(life!=currentLife||float.IsFinite(now)&&float.IsFinite(lastTime)&&now<lastTime)
        {life=currentLife;staleAt=float.NaN;Released=false;StaleSeconds=0;StaleCalls=0;ReleaseTransitions=0;}
        lastTime=now;
        if(fresh){staleAt=float.NaN;Released=false;StaleSeconds=0;return false;}
        StaleCalls++;
        if(!float.IsFinite(now)){if(!Released)ReleaseTransitions++;Released=true;return true;}
        if(!float.IsFinite(staleAt))staleAt=now;
        StaleSeconds=MathF.Max(0,now-staleAt);
        if(!Released){Released=true;ReleaseTransitions++;}
        return Released;
    }
}
