using System.Numerics;
using DeadworksManaged.Api;
using Bot.Contracts;
using Bot.Utility;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Positioning;
internal static partial class LeashingNativeController
{
    internal static readonly bool WalkerSlamAvoidanceEnabled=Environment.GetEnvironmentVariable("N5_WALKER_SLAM_AVOIDANCE")=="1";
    // Legacy-host identity mapping; these owned IDs are not native handles.
    private static ulong nextUtilityBotId;
    private static ulong utilityMatchGeneration=1;
    // Shared policy configuration copied from legacy declared priors; never read an adapter profile.
    private static readonly ArrivalTolerance CommonArrival=new(new(50),default,DistanceMetric.SpatialXYZ,new(0));
    private const float CommonReacquireDistance=600;
    private const double CommonHoldRecheckSeconds=.2; // Existing scheduled Plan period, not a movement lease.
    private static TimePoint UtilityNow()=>new(new(GlobalVars.TickCount),new(GlobalVars.CurTime),default);
    private static WorldPoint World(Vector3 value)=>new(value.X,value.Y,value.Z);
    private static Vector3 Vector(WorldPoint value)=>new(value.X,value.Y,value.Z);
    private static ActivityId Objective(int purpose)=>new((uint)purpose+1);
    private static void BeginCommonUtility(Actor a)
    {
        a.UtilityGoals.Begin(new(a.UtilityMatch,a.UtilityIdentity,new(1),new(a.Life)),UtilityNow());
    }
    private static Fact<T> CurrentOwnFact<T>(Actor a,T value)
    {
        var now=UtilityNow();ulong id=checked(++a.UtilityObservation);
        var stamp=new EvidenceStamp(new(now,now.Tick,new(id)),EvidenceSource.OwnObservable,new(new(id),new(id),new(id)));
        return new(KnowledgeState.Known,new(true,value),default,stamp);
    }
    // Migration bridge for a common observed arrival. Uses only the already-copied own pose.
    // Step6 replaces this host bridge with the Movement -> Perception outcome intake.
    private static void ObserveCommonGoalCompletion(Actor a)
    {
        if(!a.SelfPoseKnown||!a.Scene.Self.HasValue||!a.UtilityGoals.Current.HasValue
            ||!Bot.Utility.CommonGoalState.Equivalent(World(a.Scene.Self.Value),a.UtilityGoals.RequestedPose.Value,a.UtilityGoals.CurrentTolerance))return;
        var pose=CurrentOwnFact(a,new WorldPose(World(a.Scene.Self.Value),default));
        var stable=CurrentOwnFact(a,new Seconds(0)); // Existing declared arrival has no stability interval.
        a.UtilityGoals.CompleteIfSatisfied(a.UtilityGoals.Actor,pose,stable,new(checked(++a.UtilityCompletionEvent)));
    }
    private static PositionEstimate CommonCommittedGoal(Actor a)
        =>a.UtilityGoals.Incumbent is{HasValue:true} incumbent?PositionEstimate.From(Vector(incumbent.Value),SourceId.Utility,estimated:true):default;
    private static bool CommonReacquire(Actor a,Vector3 point)
        =>a.SelfPoseKnown&&a.Scene.Self.HasValue&&Vector3.Distance(a.Scene.Self.Value,point)>CommonArrival.Position.Value
            &&(a.UtilityGoals.ThreatOverride||Vector3.Distance(a.Scene.Self.Value,point)>CommonReacquireDistance);
    // Arrival must not remove standing still from utility's options in a quiet scene.
    // This is reconsidered from current own evidence on each Plan, not a perpetual executor lease.
    private static bool CurrentPoseHold(Actor a,Vector3 point)
        =>!a.UtilityGoals.ThreatOverride&&a.SelfPoseKnown&&a.Scene.Self.HasValue
            &&Vector3.Distance(a.Scene.Self.Value,point)<=CommonArrival.Position.Value;
    private static bool IsCommonGoalCandidate(Actor a,int purpose,Vector3 point)
        =>!SuppressStalledCurrentPose(a,purpose,point)&&(a.UtilityGoals.CanPropose(Objective(purpose),World(point))||a.UtilityGoals.IsRetired(Objective(purpose),World(point))
            &&(CommonReacquire(a,point)||CurrentPoseHold(a,point)));
    private static void ApplyCommonSelectedGoal(Actor a,int index)
    {
        var point=index==0?a.Scene.LanePoint:index==1?a.Scene.TowerPoint:a.Scene.RetreatPoint;
        point=ApplyCommonGoalPoint(a,point,Objective(index));
        if(index==0)a.Scene.LanePoint=point;else if(index==1)a.Scene.TowerPoint=point;else a.Scene.RetreatPoint=point;
    }
    private static PositionChoice ApplyCommonGoalPoint(Actor a,PositionChoice point,ActivityId objective)
    {
        if(!point.HasChoice||point.HoldOnly||!point.Point.HasValue){a.UtilityGoals.Release();return point;}
        if(CurrentPoseHold(a,point.Point.Value))
        {
            ObserveCommonGoalCompletion(a);
            a.UtilityGoals.HoldFor(new(CommonHoldRecheckSeconds),new(8));return point with{HoldOnly=true};
        }
        var directive=a.UtilityGoals.Select(objective,World(point.Point.Value),CommonArrival,CommonReacquire(a,point.Point.Value),new(7));
        ObserveCommonGoalCompletion(a);
        return directive.Action is UtilityGoalAction.Retire or UtilityGoalAction.NoGoal||!a.UtilityGoals.Current.HasValue
            ?point with{HoldOnly=true}:point;
    }
    internal static void SetDelegatedThreatOverride(uint actor,bool active)
    {
        if(!Actors.TryGetValue(actor,out var owned))return;
        BeginCommonUtility(owned);
        bool recent=GlobalVars.CurTime>=owned.LastStructureDamage&&GlobalVars.CurTime-owned.LastStructureDamage<=owned.DangerProfile.IncomingMemorySeconds;
        bool slam=WalkerSlamAvoidanceEnabled&&owned.SelfPoseKnown&&owned.Scene.Self.HasValue&&owned.StructureHazards.Any(h=>h.Walker&&
            Bot.Perception.WalkerSlamAssessment.Threatens(World(owned.Scene.Self.Value),World(h.Position),
                Bot.Perception.WalkerSlamAssessment.CurrentTelegraph(GlobalVars.CurTime,owned.VisibleWalkerAt.TryGetValue(h.Handle,out var seen)?seen:null,h.Windup,
                    owned.SeenStompUntil.TryGetValue(h.Handle,out var until)?until:null),new(StructureDanger.StompRadius),
                new(owned.DangerProfile.HullMargin+owned.DangerProfile.PositionMargin+owned.DangerProfile.EscapeSpeed*owned.DangerProfile.EscapeLatency)));
        owned.UtilityGoals.SetThreat(active||recent||slam);
        if(WalkerSlamAvoidanceEnabled&&slam!=owned.SlamZoneThreat)
            EvidenceJournalWorker.EnqueueDiagnostic("N5_WALKER_SLAM_SAFETY",new{actor=owned.Handle,life=owned.Life,tick=GlobalVars.TickCount,threat=slam,
                radius=StructureDanger.StompRadius,margin=owned.DangerProfile.HullMargin+owned.DangerProfile.PositionMargin+owned.DangerProfile.EscapeSpeed*owned.DangerProfile.EscapeLatency,
                urgency=owned.UtilityGoals.UrgentRevision,scope="current admitted windup inside horizontal slam envelope; shared utility goal safety/reacquire, not native movement or immunity proof"});
        owned.SlamZoneThreat=slam;
    }
}
