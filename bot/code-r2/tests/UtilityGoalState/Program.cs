using Bot.Contracts;
using Bot.Utility;
static class Tests
{
    static int checks;
    static void Check(bool condition,string name){checks++;if(!condition)throw new Exception(name);}
    static readonly BotSession Actor=new(new(1),new(2),new(1),new(1));
    static TimePoint Now(long tick=10,double time=1)=>new(new(tick),new(time),default);
    static readonly ArrivalTolerance Arrival=new(new(50),default,DistanceMetric.PlanarXY,new(0));
    static readonly WorldPoint Goal=new(1000,0,0);
    static Fact<T> Known<T>(T value,TimePoint? time=null,KnowledgeState state=KnowledgeState.Known)
    {
        var t=time??Now();return new(state,new(true,value),default,new(new(t,t.Tick,new(1)),EvidenceSource.OwnObservable,new(new(1),new(1),new(1))));
    }
    static CommonGoalState New(int capacity=256){var s=new CommonGoalState(capacity);s.Begin(Actor,Now());return s;}
    static bool Complete(CommonGoalState s,GoalRef? goal=null,WorldPoint? at=null,TimePoint? time=null,KnowledgeState state=KnowledgeState.Known)
    {
        var completion=new MovementGoalResult(goal??s.Current.Value,MovementGoalResultKind.GoalCompletedChooseNext,new(true,new EventId(1)));
        return s.Complete(s.Actor,Known(completion,time,state),Known(new WorldPose(at??Goal,default),time),Known(new Seconds(0),time));
    }
    static int Main()
    {
        try{Run();return 0;}catch(Exception error){Console.Error.WriteLine("DIVERGED: "+error.Message);return 1;}
    }
    static void Run()
    {
        var s=New();Check(s.Select(new(1),Goal,Arrival).Action==UtilityGoalAction.Adopt,"adopt");var first=s.Current.Value;
        Check(s.Select(new(1),Goal,Arrival).Action==UtilityGoalAction.Continue&&s.Current.Value==first,"repeat keeps identity");
        Check(s.MayRetainIncumbent,"retains common current goal");
        Check(!s.Complete(Actor with{Bot=new(3)},Known(new MovementGoalResult(first,MovementGoalResultKind.GoalCompletedChooseNext,new(true,new EventId(1)))),Known(new WorldPose(Goal,default)),Known(new Seconds(0))),"wrong observation owner rejected");
        Check(!Complete(s,first with{Actor=Actor with{Life=new(2)}}),"wrong life rejected");
        Check(!Complete(s,first with{Goal=new(99)}),"wrong goal rejected");
        Check(!Complete(s,time:Now(11,1.1)),"future observation rejected");
        Check(!Complete(s,time:Now(9,.9)),"stale observation rejected");
        Check(!Complete(s,state:KnowledgeState.Estimated),"estimated completion not arrival");
        var validPose=Known(new WorldPose(Goal,default));var noEvidence=validPose with{Evidence=validPose.Evidence with{Evidence=default}};
        Check(!s.Complete(s.Actor,Known(new MovementGoalResult(first,MovementGoalResultKind.GoalCompletedChooseNext,new(true,new EventId(1)))),noEvidence,Known(new Seconds(0))),"missing evidence cannot certify arrival");
        Check(!Complete(s,at:new(0,0,0)),"distant pose not arrival");
        Check(Complete(s,at:new(1000,0,100)),"planar goal arrival ignores Z by declared metric");
        Check(!s.Current.HasValue&&!s.MayRetainIncumbent&&s.RetirementCount==1,"completed goal retired before retention");
        Check(!Complete(s,first),"duplicate completion ignored");
        for(int i=0;i<100;i++)Check(s.Select(new(1),Goal,Arrival).Action==UtilityGoalAction.Retire&&!s.Current.HasValue,"no fresh-ID resurrection");
        Check(!s.CanPropose(new(1),new(1020,0,0)),"equivalent pose blocked");
        Check(s.CanPropose(new(1),new(1200,0,0)),"distinct objective pose available");
        Check(s.Select(new(1),Goal,Arrival,true).Action==UtilityGoalAction.Retire,"reacquire requires reason");
        Check(s.Select(new(1),Goal,Arrival,true,new(9)).Action==UtilityGoalAction.Reacquire,"explicit reacquire");
        var second=s.Current.Value;Check(second.Goal.Value>first.Goal.Value,"fresh reacquire identity");
        Check(!Complete(s,first)&&s.Current.Value==second,"old completion cannot retire reacquired goal");
        s.SetThreat(true);Check(s.ThreatOverride&&!s.MayRetainIncumbent&&s.UrgentRevision==1,"common threat edge urgent");
        s.SetThreat(true);Check(s.UrgentRevision==1,"same threat not renewed each tick");
        s.SetThreat(false);Check(s.UrgentRevision==1&&s.MayRetainIncumbent,"clear threat no new edge");
        s.SetThreat(true);Check(s.UrgentRevision==2,"new threat new revision");s.InvalidateUrgently();Check(s.UrgentRevision==3,"explicit urgency");
        s.Begin(Actor with{Life=new(2)},Now(11,1.1));Check(!s.Current.HasValue&&s.RetirementCount==0&&s.UrgentRevision==0&&!s.ThreatOverride,"life reset");
        s.Select(new(1),Goal,Arrival);var third=s.Current.Value;s.Begin(Actor with{Life=new(2)},Now(1,0));s.Select(new(1),Goal,Arrival);
        Check(s.Current.Value.Goal.Value>third.Goal.Value,"clock reversal cannot reuse goal identities");
        Check(!Complete(s,third),"pre-clock-reset completion rejected");
        s.Release();Check(!s.Current.HasValue&&s.LastDirective.Action==UtilityGoalAction.NoGoal,"release");
        // Default-capacity mutation 256 -> 1 must fail: nearby recent distinct arrivals coexist.
        var recent=new CommonGoalState();recent.Begin(Actor,Now());
        for(int i=0;i<3;i++)
        {var p=new WorldPoint(1000+i*100,0,0);recent.Select(new(1),p,Arrival);Check(Complete(recent,at:p),"retain recent arrival");}
        Check(recent.RetirementCount==3&&recent.IsRetired(new(1),Goal),"recent distinct retirement memory retained");
        recent.Begin(Actor,Now(11,10.999));Check(recent.IsRetired(new(1),Goal),"retirement retained before deadline");
        recent.Begin(Actor,Now(12,11));Check(recent.CanPropose(new(1),Goal)&&recent.RetirementCount==0,"retirement expires at simulation deadline");
        foreach(int capacity in new[]{1,256})
        {
            var bounded=New(capacity);ulong previous=0;
            for(int i=0;i<1024;i++)
            {
                var t=Now(10+i,1+i*.2);bounded.Begin(Actor,t);var at=new WorldPoint(1000+i*100,0,0);
                Check(bounded.CanPropose(new(1),at),"long life can propose after capacity pressure");
                Check(bounded.Select(new(1),at,Arrival).Action==UtilityGoalAction.Adopt,"long life adopts every new arrival");
                Check(bounded.Current.Value.Goal.Value>previous,"long life identity remains monotonic");previous=bounded.Current.Value.Goal.Value;
                Check(Complete(bounded,at:at,time:t),"long life completes arrival");
                Check(bounded.RetirementCount<=capacity,"long life memory bounded");
            }
        }
        var fifo=New(3);
        for(int i=0;i<4;i++)
        {var at=new WorldPoint(1000+i*100,0,0);fifo.Select(new(1),at,Arrival);Check(Complete(fifo,at:at),"capacity-fill completion");}
        Check(fifo.RetirementCount==3,"FIFO memory stays at capacity");
        Check(!fifo.IsRetired(new(1),new(1000,0,0)),"FIFO evicts the oldest entry");
        foreach(float x in new[]{1100f,1200f,1300f})Check(fifo.IsRetired(new(1),new(x,0,0)),"FIFO retains every newer entry including prior newest");
        var hold=New();hold.HoldFor(new(.2),new(8));
        Check(!hold.Current.HasValue&&hold.HoldRecheckAt.HasValue&&hold.LastDirective.Reason.Value==8,"bounded Hold has explicit reason and no Move goal");
        hold.Begin(Actor,Now(11,1.1));Check(hold.HoldRecheckAt.HasValue&&hold.HoldRecheckAt.Value.Value==1.2,"own refresh cannot renew Hold");
        hold.Begin(Actor,Now(12,1.2));Check(!hold.HoldRecheckAt.HasValue&&hold.LastDirective.Reason.Value==9,"Hold expires and requires fresh decision");
        var stable=New();stable.Select(new(1),Goal,Arrival with{StableFor=new(1)});
        Check(!Complete(stable),"insufficient stability rejected");
        var spatial=New();spatial.Select(new(1),Goal,Arrival with{Metric=DistanceMetric.SpatialXYZ});Check(!Complete(spatial,at:new(1000,0,100)),"spatial arrival respects Z");
        Check(!CommonGoalState.Equivalent(new(float.MaxValue,0,0),new(-float.MaxValue,0,0),Arrival),"finite coordinates cannot overflow to false arrival");
        Check(!CommonGoalState.Equivalent(Goal,Goal,Arrival with{Position=new(float.NaN)}),"invalid tolerance rejected");
        Check(!CommonGoalState.Equivalent(Goal,Goal,Arrival with{Orientation=new(true,new Degrees(5))}),"unsupported orientation not silently certified");
        Check(!typeof(CommonGoalState).Assembly.GetReferencedAssemblies().Any(a=>a.Name?.Contains("Deadworks")==true),"utility independent of framework");
        var adapter=new MetaBot.Decision.Motor.GoalDelegationAdapter();
        MetaBot.Decision.PositionEstimate P(System.Numerics.Vector3 p)=>MetaBot.Decision.PositionEstimate.From(p,MetaBot.Decision.SourceId.OwnNative);
        var nativeGoal=new System.Numerics.Vector3(1000,0,0);
        var issued=adapter.Update(1,2,1,1,0,P(System.Numerics.Vector3.Zero),P(nativeGoal),true,false,utilityOwnsGoalLifecycle:true,currentUtilityGoalIdentity:1);
        Check(issued.Action==MetaBot.Decision.Motor.DelegationAction.MoveTo,"common goal dispatched");
        adapter.Update(1,2,1,2,1,P(nativeGoal),P(nativeGoal),true,false,utilityOwnsGoalLifecycle:true,currentUtilityGoalIdentity:1);
        var reacquired=adapter.Update(1,2,1,3,2,P(System.Numerics.Vector3.Zero),P(nativeGoal),true,false,utilityOwnsGoalLifecycle:true,currentUtilityGoalIdentity:2);
        Check(reacquired.Action==MetaBot.Decision.Motor.DelegationAction.MoveTo,"explicit utility goal identity re-arms completed adapter request");
        Check(reacquired.Reason!=MetaBot.Decision.Motor.DelegationReason.StandReacquire,"adapter did not choose autonomous reacquire");
        Console.WriteLine($"PASS {checks} common utility lifecycle checks");
    }
}
