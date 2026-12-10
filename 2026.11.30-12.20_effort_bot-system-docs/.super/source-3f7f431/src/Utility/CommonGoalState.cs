using Bot.Contracts;
namespace Bot.Utility;

// Utility-owned state. No adapter identity, native object, route or acknowledgment is an input.
public sealed class CommonGoalState
{
    private readonly record struct Retired(ActivityId Objective,WorldPoint Pose,ArrivalTolerance Tolerance,GoalRef Goal,double CompletedAt);
    private readonly Retired[] retired;
    private int retiredCount;
    private ulong nextGoal;
    private TimePoint now;
    private bool initialized,active;
    private ActivityId objective;
    private WorldPoint pose;
    private ArrivalTolerance tolerance;
    private GoalRef goal;
    public BotSession Actor {get;private set;}
    public ulong UrgentRevision {get;private set;}
    public bool ThreatOverride {get;private set;}
    // Untuned common policy prior; retirement suppresses immediate repeats, never lifetime work.
    public const double RetirementMemorySeconds=10;
    public bool MayRetainIncumbent=>active&&!ThreatOverride;
    public Optional<WorldPoint> Incumbent=>MayRetainIncumbent?new(true,pose):default;
    public Optional<GoalRef> Current=>active?new(true,goal):default;
    public Optional<WorldPoint> RequestedPose=>active?new(true,pose):default;
    public ActivityId CurrentObjective=>objective;
    public ArrivalTolerance CurrentTolerance=>tolerance;
    public GoalPolicyDirective LastDirective {get;private set;}=Directive(UtilityGoalAction.NoGoal,1);
    public int RetirementCount=>retiredCount;
    public Optional<Seconds> HoldRecheckAt {get;private set;}
    public CommonGoalState(int retirementCapacity=256)
    {if(retirementCapacity<=0)throw new ArgumentOutOfRangeException(nameof(retirementCapacity));retired=new Retired[retirementCapacity];}
    private static GoalPolicyDirective Directive(UtilityGoalAction action,uint reason)=>new(action,new(reason),default);
    public void Begin(BotSession actor,TimePoint time)
    {
        if(actor.Bot.Value==0||actor.Match.Value==0||actor.Session.Value==0||actor.Life.Value==0||!double.IsFinite(time.Simulation.Value)||time.Tick.Value<0)
            throw new ArgumentException("Valid owned identity and simulation time required");
        if(!initialized||actor!=Actor||time.Tick.Value<now.Tick.Value||time.Simulation.Value<now.Simulation.Value)
        {active=false;retiredCount=0;HoldRecheckAt=default;ThreatOverride=false;UrgentRevision=0;LastDirective=Directive(UtilityGoalAction.NoGoal,1);}
        // Goal identities never rewind on clock reset; late pre-reset completion cannot match.
        Actor=actor;now=time;initialized=true;
        int kept=0;
        for(int i=0;i<retiredCount;i++)
            if(now.Simulation.Value-retired[i].CompletedAt<RetirementMemorySeconds)retired[kept++]=retired[i];
        retiredCount=kept;
        if(HoldRecheckAt.HasValue&&now.Simulation.Value>=HoldRecheckAt.Value.Value)
        {HoldRecheckAt=default;LastDirective=Directive(UtilityGoalAction.NoGoal,9);}
    }
    public void InvalidateUrgently(){if(!initialized)throw new InvalidOperationException("Begin required");UrgentRevision=checked(UrgentRevision+1);}
    public void SetThreat(bool value)
    {if(!initialized)throw new InvalidOperationException("Begin required");if(value&&!ThreatOverride)InvalidateUrgently();ThreatOverride=value;}
    public bool IsRetired(ActivityId key,WorldPoint point)
    {
        for(int i=0;i<retiredCount;i++)if(retired[i].Objective==key&&Equivalent(point,retired[i].Pose,retired[i].Tolerance))return true;
        return false;
    }
    public bool CanPropose(ActivityId key,WorldPoint point)=>initialized&&Finite(point)&&!IsRetired(key,point);
    public GoalPolicyDirective Select(ActivityId key,WorldPoint point,ArrivalTolerance arrival,bool explicitReacquire=false,ReasonId reacquireReason=default)
    {
        if(!initialized||key.Value==0||!Finite(point)||!Valid(arrival))throw new ArgumentException("Invalid goal selection");
        HoldRecheckAt=default;
        if(IsRetired(key,point)&&(!explicitReacquire||reacquireReason.Value==0))
        {active=false;return LastDirective=Directive(UtilityGoalAction.Retire,2);}
        if(active&&objective==key&&Equivalent(point,pose,tolerance))return LastDirective=Directive(UtilityGoalAction.Continue,3);
        bool reacquiring=IsRetired(key,point);
        goal=new(Actor,new(checked(++nextGoal)),new(1));pose=point;tolerance=arrival;objective=key;active=true;
        return LastDirective=new(reacquiring?UtilityGoalAction.Reacquire:UtilityGoalAction.Adopt,reacquiring?reacquireReason:new ReasonId(4),default);
    }
    public bool Complete(BotSession observer,Fact<MovementGoalResult> completion,Fact<WorldPose> observed,Fact<Seconds> stable)
    {
        if(observer!=Actor||!active||!CurrentFact(completion)||!CurrentFact(observed)||!CurrentFact(stable))return false;
        var result=completion.Value.Value;
        if(result.Kind!=MovementGoalResultKind.GoalCompletedChooseNext||result.Goal!=goal||!result.CompletionEvent.HasValue||result.CompletionEvent.Value.Value==0)return false;
        if(!double.IsFinite(stable.Value.Value.Value)||stable.Value.Value.Value<tolerance.StableFor.Value||!Equivalent(observed.Value.Value.Position,pose,tolerance))return false;
        RetireActive();return true;
    }
    // Already-satisfied candidates use the SAME current own-pose evidence, without inventing an arrival ACK.
    public bool CompleteIfSatisfied(BotSession observer,Fact<WorldPose> observed,Fact<Seconds> stable,EventId eventId)
    {
        if(observer!=Actor||!active||eventId.Value==0||!CurrentFact(observed)||!CurrentFact(stable)||!Equivalent(observed.Value.Value.Position,pose,tolerance)||stable.Value.Value.Value<tolerance.StableFor.Value)return false;
        var result=new MovementGoalResult(goal,MovementGoalResultKind.GoalCompletedChooseNext,new(true,eventId));
        return Complete(observer,new(KnowledgeState.Known,new(true,result),default,observed.Evidence),observed,stable);
    }
    // A fresh scored current-position selection may Hold until a declared re-evaluation.
    // Begin never renews it; only a new utility decision may do so. Physical lease delivery is step6.
    public void HoldFor(Seconds recheckAfter,ReasonId reason)
    {
        if(!initialized||!double.IsFinite(recheckAfter.Value)||recheckAfter.Value<=0||reason.Value==0)
            throw new ArgumentException("Finite positive Hold and reason required");
        active=false;HoldRecheckAt=new(true,new(now.Simulation.Value+recheckAfter.Value));
        LastDirective=Directive(UtilityGoalAction.NoGoal,reason.Value);
    }
    public void Release(){active=false;HoldRecheckAt=default;LastDirective=Directive(UtilityGoalAction.NoGoal,5);}
    private void RetireActive()
    {
        // Refresh the same retirement rather than wasting capacity on a reacquired pose.
        int existing=-1;
        for(int i=0;i<retiredCount;i++)
            if(retired[i].Objective==objective&&Equivalent(pose,retired[i].Pose,tolerance)){existing=i;break;}
        if(existing>=0){Array.Copy(retired,existing+1,retired,existing,retiredCount-existing-1);retiredCount--;}
        // Bounded FIFO eviction affects this short-term memory only, never goal adoption.
        if(retiredCount==retired.Length){Array.Copy(retired,1,retired,0,retiredCount-1);retiredCount--;}
        retired[retiredCount++]=new(objective,pose,tolerance,goal,now.Simulation.Value);
        active=false;HoldRecheckAt=default;LastDirective=Directive(UtilityGoalAction.Retire,2);
    }
    private bool CurrentFact<T>(Fact<T>? fact)=>fact is{State:KnowledgeState.Known,Value.HasValue:true}
        &&fact.Value.Value is not null&&fact.Evidence.Source==EvidenceSource.OwnObservable&&fact.Evidence.Validity.Captured.Tick==now.Tick
        &&fact.Evidence.Validity.Captured.Simulation==now.Simulation&&fact.Evidence.Validity.ExpiresAfterTick.Value>=now.Tick.Value
        &&fact.Evidence.Evidence.Id.Value!=0&&fact.Evidence.Evidence.Audit.Value!=0&&fact.Evidence.Evidence.Observation.Value!=0;
    private static bool Valid(ArrivalTolerance value)=>(value.Metric is DistanceMetric.PlanarXY or DistanceMetric.SpatialXYZ)&&!value.Orientation.HasValue&&float.IsFinite(value.Position.Value)&&value.Position.Value>=0
        &&double.IsFinite(value.StableFor.Value)&&value.StableFor.Value>=0;
    public static bool Finite(WorldPoint point)=>float.IsFinite(point.X)&&float.IsFinite(point.Y)&&float.IsFinite(point.Z);
    public static bool Equivalent(WorldPoint a,WorldPoint b,ArrivalTolerance value)
    {
        if(!Finite(a)||!Finite(b)||!Valid(value))return false;
        double dx=(double)a.X-b.X,dy=(double)a.Y-b.Y,dz=value.Metric==DistanceMetric.PlanarXY?0:(double)a.Z-b.Z;
        return dx*dx+dy*dy+dz*dz<=(double)value.Position.Value*value.Position.Value;
    }
}
