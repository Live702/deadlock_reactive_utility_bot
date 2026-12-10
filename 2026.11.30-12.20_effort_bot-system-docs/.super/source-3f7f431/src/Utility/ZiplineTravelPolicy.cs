using Bot.Contracts;
namespace Bot.Utility;
public static class ZiplineTravelPolicy
{
    // Conservative developer ETA priors; node-chord distance*1.15 covers some curve uncertainty.
    // No boost, live speed or native accessibility is fabricated by this estimate.
    public const float WalkSpeed=280,RideSpeed=900,Overhead=3,MinimumSaving=4,FarDistance=3000;
    public static ZiplineRoute Choose(bool enabled,ZiplineTravelObservation o)
    {
        if(!enabled||!o.Unlocked||o.NativeRiding||o.AbilityReady!=true||o.Team is not(2 or 3)||o.Lane!=o.Path.Lane
            ||!float.IsFinite(o.HealthFraction)||o.HealthFraction<.6f||!Finite(o.Self)||!Finite(o.Goal)||Distance(o.Self,o.Goal)<FarDistance)return default;
        var nodes=o.Path.Nodes;int n=nodes.Count;if(n<2||o.Safety.Count!=n)return default;
        float[] prefix=new float[n];for(int i=1;i<n;i++)prefix[i]=prefix[i-1]+Distance(nodes[i-1].Position,nodes[i].Position);
        bool Safe(int i)=>o.Safety[i].Index==i&&o.Safety[i].Safe==true;
        bool Usable(int i)=>nodes[i].Enabled&&!nodes[i].MountDisabled&&!nodes[i].OneWay&&Safe(i);
        var entries=Enumerable.Range(0,n).Where(Usable).OrderBy(i=>Distance(o.Self,nodes[i].Position)).Take(4).ToArray();
        var exits=Enumerable.Range(0,n).Where(Usable).OrderBy(i=>Distance(o.Goal,nodes[i].Position)).Take(6).ToArray();
        ZiplineRoute best=default;float walk=Distance(o.Self,o.Goal)/WalkSpeed;
        foreach(int entry in entries)foreach(int exit in exits)
        {
            if(entry==exit||Distance(o.Self,nodes[entry].Position)>1800)continue;
            bool safe=true;for(int i=Math.Min(entry,exit);i<=Math.Max(entry,exit);i++)if(!Safe(i)||!nodes[i].Enabled){safe=false;break;}
            if(!safe)continue;
            float seconds=(Distance(o.Self,nodes[entry].Position)+Distance(o.Goal,nodes[exit].Position))/WalkSpeed
                +MathF.Abs(prefix[exit]-prefix[entry])*1.15f/RideSpeed+Overhead;
            float saving=walk-seconds;
            if(saving<MinimumSaving||saving<walk*.2f)continue;
            if(!best.Offer||saving>best.Saving)best=new(true,o.Path.Id,o.Path.Lane,entry,exit,Math.Sign(exit-entry),nodes[entry].Position,nodes[exit].Position,walk,seconds,saving,"EstimatedFasterSafeZipline;NativeAvailabilityUnproven");
        }
        return best;
    }
    public static bool DismountAllowed(BotSession owner,BotSession current,int frameTick,int commandTick,
        bool active,bool request,ulong pulse,ulong consumed,bool? usingNow)
        =>owner==current&&commandTick>=frameTick&&(long)commandTick-frameTick<=1&&active&&request&&pulse>consumed&&usingNow==true;
    public static string BoardingSchedule(ZiplinePath path,int team,int direction)
    {
        int away=path.FirstTeam==team?1:-1;
        return direction==away?"SCHED_BOT_USE_ZIPLINE_FROM_BASE":"SCHED_BOT_RETREAT_ZIPLINE";
    }
    private static bool Finite(WorldPoint p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
    public static float Distance(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y)+(a.Z-b.Z)*(a.Z-b.Z));
}

public sealed class ZiplineTravelState
{
    private BotSession actor;private ZiplineRoute route;private WorldPoint goal,board,exit;
    private double started,phaseAt,nextDismount;private float entryProgress,exitProgress,lastProgress;
    private int requests;private ulong pulse;private bool live;
    public ZiplineTravelStage Stage {get;private set;}
    public double RetryAfter {get;private set;}
    public void Begin(BotSession owner,ZiplineRoute chosen,WorldPoint destination,WorldPoint boardingGround,WorldPoint exitGround,double now,float beginProgress,float endProgress)
    {actor=owner;route=chosen;goal=destination;board=boardingGround;exit=exitGround;started=phaseAt=now;entryProgress=lastProgress=beginProgress;exitProgress=endProgress;requests=0;live=true;Stage=ZiplineTravelStage.Approach;}
    public void Abort(double now){live=false;Stage=ZiplineTravelStage.Failed;RetryAfter=now+30;}
    public bool Active=>live;
    public bool SameGoal(WorldPoint current)=>ZiplineTravelPolicy.Distance(goal,current)<=300;
    public WorldPoint Goal=>goal;
    public ZiplineTripCommand Tick(ZiplineTripObservation o)
    {
        ZiplineTripCommand C(bool own=false,bool mount=false,bool detach=false,string why="")=>new(Stage,own,mount,detach,pulse,why);
        ZiplineTripCommand Fail(string why){live=false;Stage=ZiplineTravelStage.Failed;RetryAfter=o.Time+30;return C(why:why);}
        if(!live)return C();
        if(o.Actor!=actor||!double.IsFinite(o.Time)||o.Time<started)return Fail("LifeOrClockChanged;ReleaseNoInput");
        if(!o.ScopeFresh||o.Time-started>45)return Fail("StaleWithdrawnOrTripTimeout;ReleaseNativeControl");
        if(Stage==ZiplineTravelStage.Approach)
        {
            if(o.UsingZipline)return Fail("NativeAlreadyRiding;NeverOverride");
            if(ZiplineTravelPolicy.Distance(o.Self,board)>125)
                return o.Time-started>12?Fail("BoardingApproachTimeout"):C(own:false,why:"ApproachGroundBoardingPoint");
            if(!o.Ready)return Fail("AbilityUnavailable");
            Stage=ZiplineTravelStage.Boarding;phaseAt=o.Time;return C(true,true,why:"OneNativeBoardScheduleRequest");
        }
        if(Stage==ZiplineTravelStage.Boarding)
        {
            if(o.UsingZipline&&o.AttachState is 2 or 3)
            {if(o.AttachedLane!=route.Lane)return Fail("WrongAttachedLane;ReleaseNativeControl");Stage=ZiplineTravelStage.Riding;phaseAt=o.Time;lastProgress=o.Progress;}
            else return o.Time-phaseAt>5?Fail("NativeBoardingNotConfirmed"):C(true,why:"NativeOwnsReadinessFacingAndMountInput");
        }
        if(!o.UsingZipline&&o.AttachState==0)
        {
            if(o.OnGround&&ZiplineTravelPolicy.Distance(o.Self,exit)<=400)
            {live=false;Stage=ZiplineTravelStage.Completed;RetryAfter=o.Time+10;return C(why:"ObservedDetachedGroundArrival");}
            return Fail("DetachedWithoutQualifiedLanding;NoCompletionCredit");
        }
        if(Stage==ZiplineTravelStage.Riding)
        {
            if((o.Progress-lastProgress)*route.Direction<-250)return Fail("WrongDirection;ReleaseNativeControl");
            if((o.Progress-lastProgress)*route.Direction>0)lastProgress=o.Progress;
            bool atExit=(o.Progress-exitProgress)*route.Direction>=-250&&Horizontal(o.Self,exit)<=400&&MathF.Abs(o.Self.Z-exit.Z)<=350;
            if(atExit&&o.LandingSafe){Stage=ZiplineTravelStage.Detaching;phaseAt=o.Time;nextDismount=o.Time;}
            else return o.Time-phaseAt>30?Fail("RideTimeout;ReleaseNativeControl"):C(true,why:"ObserveNativeRide;NoMoveToStopOrAxesOverride");
        }
        if(Stage==ZiplineTravelStage.Detaching)
        {
            if(!o.LandingSafe)return Fail("LandingSafetyWithdrawn;ReleaseNativeControl");
            if(o.Time>=nextDismount&&requests<3&&o.UsingZipline)
            {requests++;pulse++;nextDismount=o.Time+1;return C(true,detach:true,why:"OneFreshMantlePress;NativeDetachLockStillApplies");}
            return o.Time-phaseAt>4?Fail("DetachNotConfirmed;ReleaseNativeControl"):C(true,why:"WaitActualDetachNotMountRelease");
        }
        return C();
    }
    private static float Horizontal(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y));
}
