using System.Numerics;
using System.Text.Json;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Assessments;
using MetaBot.Decision.Fixtures;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Positioning;
using MetaBot.Perception.Legacy;
namespace Bot.Replay.ExecutorIndependence;
// Inert engine read providers only: no game assembly, plugin, native call or process is loaded.
internal sealed class CCitadelPlayerPawn { public Vector3 Position=Vector3.Zero; }
internal static class GlobalVars { public static float CurTime; public static int TickCount=640; }
internal static class Nav
{
    public static readonly List<Vector3> Queries=[];
    public static Vector3? GetNearestPoint(Vector3 point,float maxDistance,int hull){Queries.Add(point);return point;}
}
internal sealed class FixtureFollower { public bool IsFinished=false; }
internal static partial class Subject
{
    internal sealed class Actor
    {
        internal uint Handle=1,Life=1; internal int Team=2,Snaps;
        internal LeashMovementExecutor Executor;internal bool SelfPoseKnown=true;
        internal JsonDocument Profile=JsonDocument.Parse("{\"position\":{\"threat\":0,\"safety\":0,\"travel\":0,\"safetyFloor\":0.01,\"hysteresis\":0}}");
        internal PositionNetProfile NetProfile=new(5,.02f,10000,100,0,0,1,5,0,0,100,200,5,0,0);
        internal StructureDangerProfile DangerProfile=new(0,0,320,0,0,100,0,0,0,0,0,0,0,1,0,0,1,200,100);
        internal HotStoveProfile HotProfile=new(.4f,.3f,.15f,2,2,100,100,200,0,0,0);
        internal HotStoveView HotView=default; internal HoldPositionHistory HoldHistory;
        internal readonly GoalDelegationAdapter Delegation=new();
        internal readonly Bot.Utility.CommonGoalState UtilityGoals=new();internal readonly Bot.Contracts.BotId UtilityIdentity=new(1);internal readonly Bot.Contracts.MatchId UtilityMatch=new(1);internal ulong UtilityObservation,UtilityCompletionEvent;
        internal PositionEstimate CommittedGoal=>CommonCommittedGoal(this);internal PositionEstimate Wave=default,OwnGuardian=default;internal float LastStructureDamage=float.NegativeInfinity;internal Vector3 PathGoal;
        internal FixtureFollower? Follower;internal float StructureRouteCost,Range=100,Dps;
        internal ulong DelegationUrgentRevision=>UtilityGoals.UrgentRevision;internal bool DelegationThreatOverride=>UtilityGoals.ThreatOverride;
        internal readonly LegacyPerceptionFacade Perception=new();
        internal readonly LeashScene Scene=new();internal readonly List<Combatant> Combatants=[];
        internal readonly List<StructureHazard> StructureHazards=[];
        internal PositionShot[] Shots=[];
        internal readonly Vector3[] Proposals=new Vector3[8];
        internal readonly PositionCandidate[] Positions=new PositionCandidate[9];
        internal readonly PositionScore[] PositionTrace=new PositionScore[9];
        internal readonly StructureDangerTerms[] DangerTerms=new StructureDangerTerms[9];
        internal readonly float[] CommitmentCosts=new float[9];
        internal PositionNetTerms[] LastNet=[];internal HoldPositionTerms[] LastHold=[];
        internal Actor(){HoldHistory=new(NetProfile);Scene.Actor=Handle;Scene.Alive=true;Scene.Tick=640;Scene.Self=P(Vector3.Zero,SourceId.OwnNative);}
    }
    internal static readonly Dictionary<uint,Actor> Actors=[];
    private static PositionShot[] CurrentPositionShots(Actor a)=>a.Shots.ToArray();
    private static void EmitStructurePoint(Actor a,int i,Vector3 at){}
    private static void EmitPositionChoice(Actor a,int purpose,string evaluation,in PositionChoice choice,ReadOnlySpan<PositionNetTerms> net,ReadOnlySpan<HoldPositionTerms> hold)
    {a.LastNet=net.ToArray();a.LastHold=hold.ToArray();}
    internal static PositionEstimate P(Vector3 p,SourceId source=SourceId.Admission)=>PositionEstimate.From(p,source);
    internal static Estimate K(float n)=>Estimate.From(n,SourceId.Admission);
    internal static Actor New(LeashMovementExecutor executor)
    {
        GlobalVars.CurTime=10;GlobalVars.TickCount=640;Nav.Queries.Clear();Actors.Clear();
        var a=new Actor{Executor=executor};Actors[a.Handle]=a;BeginCommonUtility(a);return a;
    }
    internal static void Candidate(Actor a,int id,Vector3 point,float incoming=0)
    {a.Positions[id]=new(id,P(point),true,new(K(incoming),K(1)),default,K(0));}
    internal static PositionChoice Choose(Actor a,Vector3 reference,int purpose=0)=>ChoosePoint(a,new(){Position=a.Scene.Self.Value},P(reference),purpose:purpose);
    internal static void SeedIncumbent(Actor a,Vector3 point)
    {a.UtilityGoals.Select(new(1),World(point),CommonArrival);a.Delegation.Update(1,2,1,1,0,P(Vector3.Zero,SourceId.OwnNative),P(point),true,false);}
    internal static void Commit(Actor a,Vector3 point)
    {a.Scene.LanePoint=new(true,1,P(point),K(1),false,EstimateStatus.Known);CommitSelected(a,0);}
    internal static void Prepare(Actor a)=>PreparePoints(a,new(){Position=a.Scene.Self.Value});
    internal static void StepOwn(Actor a,Vector3 position)
    {
        StepOwnAt(a,position,GlobalVars.CurTime+.2f);
    }
    internal static void StepOwnAt(Actor a,Vector3 position,float simulation)
    {
        GlobalVars.TickCount++;GlobalVars.CurTime=simulation;a.Scene.Tick=GlobalVars.TickCount;
        a.Scene.Self=P(position,SourceId.OwnNative);BeginCommonUtility(a);ObserveCommonGoalCompletion(a);
    }
    internal static void Arrive(Actor a,Vector3 point)
    {StepOwn(a,point-new Vector3(100,0,0));Commit(a,point);StepOwn(a,point);}
    internal static void FinalizeGoal(Actor a)=>ApplyCommonSelectedGoal(a,0);
    internal static StructureDangerTerms Structure(Actor a,Vector3 at)=>ScoreStructurePoint(a,Vector3.Zero,at);
}
