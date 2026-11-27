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
    static void Main()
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
        var bounded=New(1);bounded.Select(new(1),Goal,Arrival);Check(Complete(bounded),"bounded retire first");
        bounded.Select(new(1),new(2000,0,0),Arrival);Check(Complete(bounded,at:new(2000,0,0)),"bounded retire overflow");
        Check(bounded.HistoryFull&&!bounded.CanPropose(new(1),new(3000,0,0)),"history exhaustion explicit, no eviction");
        Check(bounded.Select(new(1),Goal,Arrival,true,new(9)).Action==UtilityGoalAction.NoGoal,"full history cannot bypass retirement");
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
