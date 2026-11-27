using System.Numerics;
namespace MetaBot.Movement.Legacy;

internal enum ShortHoldStatus { Empty, Ready, NotHold, Continuing, Expired, Stale, Safety, OwnerChanged, NoRecentLeg, Arrived, Invalid }

// Experimental executor grace, never a utility goal/arrival/completion decision.
// A renewed Hold/epoch cannot extend one episode. Only an actual fresh Move with
// a usable leg can arm another grace interval. No route lookup or native call.
internal sealed class OwnShortHoldContinuation
{
    internal const double MaximumSeconds=.2; // Existing common Hold recheck period; provisional motor prior.
    internal const float ArrivalRadius=25;
    private uint actor,life,brain;private int moveTick=-1,lastFrame=-1;private double movedAt,startedAt,lastNow;
    private bool hasLeg,started;private Vector3 leg;private ulong frameEpoch;
    internal ShortHoldStatus Status {get;private set;}
    internal bool FrameWasContinuation {get;private set;}
    internal Vector2 FrameAxes {get;private set;}
    internal Vector3 Leg=>leg;
    internal double Age=>started?Math.Max(0,lastNow-startedAt):0;
    internal long ContinuedFrames {get;private set;}
    internal long ExpiredEpisodes {get;private set;}
    private static bool Finite(Vector3 p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
    private static bool Arrived(Vector3 self,Vector3 goal)=>Vector2.Distance(new(self.X,self.Y),new(goal.X,goal.Y))<=ArrivalRadius;
    internal void BeginFrame()=>FrameWasContinuation=false;
    internal void Clear(ShortHoldStatus reason=ShortHoldStatus.Empty)
    {hasLeg=false;started=false;FrameWasContinuation=false;FrameAxes=Vector2.Zero;Status=reason;}
    internal void RememberMove(uint owner,uint currentLife,uint currentBrain,int tick,double now,Vector3 self,Vector3 waypoint)
    {
        if(owner==0||currentLife==0||currentBrain==0||!double.IsFinite(now)||!Finite(self)||!Finite(waypoint)||Arrived(self,waypoint))
        {Clear(ShortHoldStatus.NoRecentLeg);return;}
        actor=owner;life=currentLife;brain=currentBrain;moveTick=tick;movedAt=now;leg=waypoint;
        hasLeg=true;started=false;FrameWasContinuation=false;lastNow=now;Status=ShortHoldStatus.Ready;
    }
    internal bool Continue(uint owner,uint currentLife,uint currentBrain,ulong epoch,int tick,double now,Vector3 self,bool fresh,bool safety,bool stopped)
    {
        BeginFrame();
        if(!fresh){Clear(ShortHoldStatus.Stale);return false;}
        if(safety||stopped){Clear(ShortHoldStatus.Safety);return false;}
        if(!hasLeg){Status=ShortHoldStatus.NoRecentLeg;return false;}
        if(owner!=actor||currentLife!=life||currentBrain!=brain){Clear(ShortHoldStatus.OwnerChanged);return false;}
        if(!double.IsFinite(now)||!Finite(self)||now<lastNow){Clear(ShortHoldStatus.Invalid);return false;}
        if((!started&&(tick-moveTick!=1||now-movedAt>MaximumSeconds))||(started&&(tick<lastFrame||tick-lastFrame>1)))
        {Clear(ShortHoldStatus.NoRecentLeg);return false;}
        lastNow=now;
        if(Arrived(self,leg)){Clear(ShortHoldStatus.Arrived);return false;}
        if(!started){started=true;startedAt=now;}
        if(now-startedAt>=MaximumSeconds)
        {hasLeg=false;Status=ShortHoldStatus.Expired;ExpiredEpisodes++;return false;}
        var delta=new Vector2(leg.X-self.X,leg.Y-self.Y);float length=delta.Length();
        FrameAxes=delta/length*Math.Clamp(length/80,0,1);frameEpoch=epoch;lastFrame=tick;
        FrameWasContinuation=true;Status=ShortHoldStatus.Continuing;ContinuedFrames++;return true;
    }
    // Stale/lost ownership RELEASES axes. A joined command at the deadline zeros
    // axes until the next frame enters the existing Hold Stop path.
    internal Vector2? CommandAxes(uint owner,uint currentLife,uint currentBrain,ulong epoch,int decisionTick,int tick,double now,bool fresh,bool safety)
    {
        if(!FrameWasContinuation||!fresh||owner!=actor||currentLife!=life||currentBrain!=brain||epoch!=frameEpoch
            ||decisionTick!=lastFrame||tick<lastFrame||tick-lastFrame>1||!double.IsFinite(now)||now<lastNow)return null;
        return safety||now-startedAt>=MaximumSeconds?Vector2.Zero:FrameAxes;
    }
}
