#pragma warning disable CS0649, CS0414
using System.Numerics;
using System.Text.Json;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Assessments;
using MetaBot.Decision.Fixtures;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Scheduling;
using MetaBot.Decision.Selection;
using MetaBot.Decision.Trace;
namespace Bot.Replay.Production;

public sealed record ResolverAnswer(string Name,uint RequestedHandle,bool Resolved,int Reference,bool? Valid=null,bool? Alive=null);
public sealed record EntityValue(uint Handle,int Team,Vector3 Position,string Kind,bool Valid=true,int? Category=null,
    bool HandleCaptured=true,bool TeamCaptured=true,bool PositionCaptured=true,bool ValidCaptured=true,bool? StructureCaptured=null,int Reference=0);
public sealed record PawnValue(uint Handle,int Team,Vector3 Position,Vector3 Eye,int Health,int MaximumHealth,bool Alive,
    bool PoseKnown,float Range,float BulletDamage,float CycleTime,int Bullets,string PrimaryStatus="Bound",bool EyeCaptured=true,[property:System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] string[]? WeaponMapKeys=null,[property:System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] string[]? AvailableReads=null);
public sealed record SnapAnswer(Vector3 Query,float MaximumDistance,int Hull,Vector3? Result);
public sealed record DamageValue(float Applied, bool Structure);
public sealed record ConstructedSeed(Vector3[]? RoutePoints=null,Vector3? RouteGoal=null,int RouteIndex=0,
    KeyValuePair<uint,float>[]? SeenStompUntil=null,bool InvalidateDelegatedGoal=false);
public sealed record ControllerFrame(string Schema,string Run,uint Actor,uint Life,int Tick,int Phase,int Ordinal,
    float CurTime,float FrameTime,bool Reset,bool Complete,string[] MissingInputs,string ProfileId,int Team,int Lane,
    LeashMovementExecutor Executor,PositionEstimate Home,bool Plan,bool Apply,PawnValue Pawn,EntityValue[] Inventory,
    PolicyFrame PlanObservation,PolicyFrame? AimObservation,Vector3[] LanePoints,SnapAnswer[] Snaps,
    bool ConstructedIdentitySnaps,float? GuardianRange,DamageValue[] Damage,Vector3? Velocity=null,string? NativeSchedule=null,int? NativeTaskIndex=null,ConstructedSeed? Seed=null,[property:System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] bool? GuardianRangeCaptured=null,[property:System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] ResolverAnswer[]? Resolvers=null,[property:System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] string? ConstructedSnapOracle=null,[property:System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] bool? WindowEndedCaptured=null)
{
    public const string Version="production-controller-tape-v2";
}
internal sealed class MissingAnswer(string message):Exception(message);
internal static class Input
{
    internal static ControllerFrame Current=null!;
    internal static int SnapIndex,ResolverIndex;
    internal static readonly Dictionary<int,CBaseEntity> ResolvedReferences=[];
    internal static void NeedOwn(string name)
    {if(Current.Pawn.AvailableReads is{} allowed&&!allowed.Contains(name))throw new MissingAnswer("unrecorded own "+name);}
    internal static void NoChoice(uint chosen)
    {if(UtilityReads&&chosen==0)UtilityBoundaryCapture.Current?.AddTap("chosen-resolve",new{requestedHandle=0u,resolverInvoked=false,resolved=false,status="NotInvoked.NoChoice",reference=(int?)null});}
    internal static bool UtilityReads=true,WeaponBoundBefore;
    internal static T Answer<T>(string name,T value)=>UtilityReads?UtilityBoundaryCapture.Tap(name,value):value;
    internal static T EntityAnswer<T>(CBaseEntity entity,string name,T value)=>!UtilityReads?value:entity is CCitadelPlayerPawn?Answer("pawn."+name,value):UtilityBoundaryCapture.TapEntity("candidate."+name,entity,value);
    internal static int SnapCalls,PlanCaptures,AimCaptures;
    internal static readonly List<(int Category,CBaseEntity Entity)> Candidates=[];
    internal static void Set(ControllerFrame frame)
    {
        UtilityReads=true;Current=frame;ResolverIndex=0;SnapIndex=SnapCalls=PlanCaptures=AimCaptures=0;
        CBaseEntity.Entities.Clear();Candidates.Clear();ResolvedReferences.Clear();
        foreach(var e in frame.Inventory)
        {
            var entity=new CBaseEntity{Recorded=e,EntityHandle=e.Handle,TeamNum=e.Team,Position=e.Position,IsValid=e.Valid,Schema=Schema.For(e.Kind)};
            if(e.HandleCaptured)CBaseEntity.Entities[e.Handle]=entity;
            int category=e.Category??(e.Kind switch {"Hero"=>NativeCandidateInventory.Hero,"Trooper"=>NativeCandidateInventory.Trooper,"guardian"=>NativeCandidateInventory.Guardian,"walker"=>NativeCandidateInventory.Walker,_=>-1});
            Candidates.Add((category,entity));
        }
        var p=frame.Pawn;
        CBaseEntity.Entities[p.Handle]=new CCitadelPlayerPawn{EntityHandle=p.Handle,TeamNum=p.Team,Position=p.Position,EyePosition=p.Eye,Health=p.Health,MaximumHealth=p.MaximumHealth,IsAlive=p.Alive,
            BodyComponent=p.PoseKnown?new():null,AbilityComponent=p.PrimaryStatus=="AbilityComponentUnavailable"?null:new(new(){m_flRange=p.Range,m_flBulletDamage=p.BulletDamage,m_flCycleTime=p.CycleTime,m_iBullets=p.Bullets},p.PrimaryStatus),BotBrain=new(){EntityHandle=9999,IsValid=true}};
        GlobalVars.TickCount=frame.Tick;GlobalVars.CurTime=frame.CurTime;GlobalVars.FrameTime=frame.FrameTime;
        LaneGeometryCatalog.Current=new Dictionary<int,LaneGeometry>{{frame.Lane,new(frame.Lane,2,frame.LanePoints,"explicit offline tape geometry")}};
    }
}
// These providers are copied native values, not utility substitutes. They never score.
internal class CBaseEntity
{
    internal static readonly Dictionary<uint,CBaseEntity> Entities=[];
    internal EntityValue? Recorded;internal bool WeaponPrimary,ResolvedTarget;
    internal uint RawHandle=>handle;
    private uint handle;private int team;private bool valid=true;private Vector3 position;private object schema=new();
    internal uint EntityHandle {get{if(this is CCitadelPlayerPawn)Input.NeedOwn("pawn.EntityHandle");return Recorded is{HandleCaptured:false}?throw new MissingAnswer("unrecorded candidate.EntityHandle"):Input.EntityAnswer(this,"EntityHandle",handle);}set=>handle=value;}
    internal int TeamNum {get=>Recorded is{TeamCaptured:false}?throw new MissingAnswer("unrecorded candidate.TeamNum"):Input.EntityAnswer(this,"TeamNum",team);set=>team=value;}
    internal bool IsValid {get{if(this is CCitadelPlayerPawn)Input.NeedOwn(Input.Current.Phase==2?"command-pawn.IsValid":"pawn.IsValid");return Recorded is{ValidCaptured:false}?throw new MissingAnswer("unrecorded candidate.IsValid"):WeaponPrimary?Input.Answer("own-primary-valid",valid):ResolvedTarget?UtilityBoundaryCapture.TapEntity("target.IsValid",this,valid):this is CCitadelPlayerPawn&&Input.Current.Phase==2?UtilityBoundaryCapture.TapEntity("command-pawn.IsValid",this,valid):Input.EntityAnswer(this,"IsValid",valid);}set=>valid=value;}
    internal Vector3 Position {get{if(this is CCitadelPlayerPawn)Input.NeedOwn("pawn.Position");return Recorded is{PositionCaptured:false}?throw new MissingAnswer("unrecorded candidate.Position"):Input.EntityAnswer(this,"Position",position);}set=>position=value;}
    internal object Schema {get=>Recorded is{Category:not null,StructureCaptured:null}?throw new MissingAnswer("unrecorded candidate schema-group answer"):CaptureSchema();set=>schema=value;}
    private object CaptureSchema(){if(WeaponPrimary){UtilityBoundaryCapture.Current?.WeaponStep("PrimarySchema",schema is global::Bot.Replay.Production.Schema.CCitadel_Ability_PrimaryWeapon);return schema;}if(Input.UtilityReads&&this is not CCitadelPlayerPawn)UtilityBoundaryCapture.TapEntity("candidate.is-structure",this,schema is global::Bot.Replay.Production.Schema.CNPC_TrooperBoss or global::Bot.Replay.Production.Schema.CNPC_Boss_Tier2);return schema;}
    internal int MaximumHealth=100;
    internal int GetMaxHealth(){Input.NeedOwn("pawn.GetMaxHealth()");return Input.Answer("pawn.GetMaxHealth()",MaximumHealth);}
    internal static CBaseEntity? FromHandle(uint h)
    {
        if(Input.Current.Resolvers is not{} answers)return Entities.GetValueOrDefault(h);
        if(Input.ResolverIndex>=answers.Length)throw new MissingAnswer("unrecorded native resolver call");
        var answer=answers[Input.ResolverIndex++];
        if(answer.RequestedHandle!=h)throw new MissingAnswer("native resolver handle/order mismatch");
        CBaseEntity? value=null;
        if(answer.Resolved)
        {
            if(Input.ResolvedReferences.TryGetValue(answer.Reference,out var cached))value=cached;
            else if(answer.Name=="owned-pawn-resolve")
            {
                value=Entities.GetValueOrDefault(h)??throw new MissingAnswer("owned resolved pawn provider");
                value.IsValid=answer.Valid??false;((CCitadelPlayerPawn)value).IsAlive=answer.Alive??false;
            }
            else value=new(){EntityHandle=h,IsValid=answer.Valid??false,ResolvedTarget=true,
                Recorded=new(h,0,default,"opaque-resolved",answer.Valid??false,-1,true,false,false,answer.Valid.HasValue,null,answer.Reference)};
        }
        if(value!=null)Input.ResolvedReferences[answer.Reference]=value;
        if(Input.UtilityReads)UtilityBoundaryCapture.TapResolved(answer.Name,h,value);
        return value;
    }
    internal static T? FromHandle<T>(uint h) where T:CBaseEntity=>FromHandle(h) as T;
}
internal sealed class CCitadelPlayerPawn:CBaseEntity
{
    private Vector3 eyePosition;
    internal Vector3 EyePosition {get=>Input.Current.Pawn.EyeCaptured?Input.Answer("pawn.EyePosition",eyePosition):throw new MissingAnswer("unrecorded own EyePosition read");set=>eyePosition=value;}
    private int health;private bool alive=true;
    internal int Health{get{Input.NeedOwn("pawn.Health");return Input.Answer("pawn.Health",health);}set=>health=value;}
    internal bool IsAlive{get{Input.NeedOwn(Input.Current.Phase==2?"command-pawn.IsAlive":"pawn.IsAlive");return Input.Current.Phase==2&&Input.UtilityReads?UtilityBoundaryCapture.TapEntity("command-pawn.IsAlive",this,alive):Input.Answer("pawn.IsAlive",alive);}set=>alive=value;}
    internal Vector3 AbsVelocity=>Input.Current.Velocity??throw new MissingAnswer("own native velocity");
    private Body? body;
    internal Body? BodyComponent{get{Input.NeedOwn("own-scene-node");Input.Answer("own-scene-node",body?.SceneNode!=null);return body;}set=>body=value;}
    private AbilityComponent? ability;
    internal AbilityComponent? AbilityComponent
    {
        get
        {
            var result=UtilityReadsReference("own-ability-component",ability);
            if(result==null&&Input.UtilityReads)
            {
                UtilityBoundaryCapture.TapReference<CBaseEntity>("own-primary",null);
                if(!Input.WeaponBoundBefore)Input.Answer("own-primary-valid",false);
            }
            return result;
        }
        set=>ability=value;
    }
    private static T? UtilityReadsReference<T>(string name,T? value) where T:class=>Input.UtilityReads?UtilityBoundaryCapture.TapReference(name,value):value;
    internal Brain? BotBrain;
}
internal sealed class Body {internal object? SceneNode=new();}
internal sealed class Brain {internal bool IsValid;internal uint EntityHandle;internal CBaseEntity? Enemy;internal void Stop(){} }
internal enum EAbilitySlot { WeaponPrimary }
internal sealed class AbilityComponent(WeaponInfo info,string status)
{
    internal CBaseEntity? GetAbilityBySlot(EAbilitySlot slot)
    {
        var result=Create();if(result!=null)result.WeaponPrimary=true;
        if(Input.UtilityReads)UtilityBoundaryCapture.TapReference("own-primary",result);
        if(result==null&&!Input.WeaponBoundBefore)Input.Answer("own-primary-valid",false);
        return result;
    }
    private CBaseEntity? Create()=>status switch
    {
        "PrimaryUnavailable"=>null,
        "PrimaryInvalid"=>new(){IsValid=false},
        "PrimarySchemaMismatch"=>new(){Schema=new object()},
        "VDataUnavailable"=>new(){Schema=new Schema.CCitadel_Ability_PrimaryWeapon{VData=null}},
        "MapEntryMissing"=>new(){Schema=new Schema.CCitadel_Ability_PrimaryWeapon{VData=new(){Keys=Input.Current.Pawn.WeaponMapKeys??[]}}},
        "Bound" or "AlreadyBound"=>new(){Schema=new Schema.CCitadel_Ability_PrimaryWeapon{VData=new(){Keys=Input.Current.Pawn.WeaponMapKeys??["primary"],Info=info}}},
        _=>throw new MissingAnswer("unsupported native weapon bind status "+status)
    };
}
internal sealed class WeaponInfo
{
    private float range,bullet,cycle;private int bullets;
    internal float m_flRange{get=>Input.Answer("w.m_flRange",range);set=>range=value;}
    internal float m_flBulletDamage{get=>Input.Answer("w.m_flBulletDamage",bullet);set=>bullet=value;}
    internal float m_flCycleTime{get=>Input.Answer("w.m_flCycleTime",cycle);set=>cycle=value;}
    internal int m_iBullets{get=>Input.Answer("w.m_iBullets",bullets);set=>bullets=value;}
}
internal sealed class WeaponData
{
    private string[] keys=[];internal WeaponInfo Info=new();
    internal IEnumerable<WeaponEntry> m_mapWeaponInfos{get=>keys.Select(key=>new WeaponEntry(key,Info));}
    internal string[] Keys{set=>keys=value;}
}
internal sealed class WeaponEntry(string key,WeaponInfo info)
{
    internal string Key{get{Input.Answer("own-map-key",key);Input.Answer("own-map-entry",key=="primary");return key;}}
    internal WeaponInfo Value=>info;
}
internal static class Schema
{
    internal sealed class CNPC_TrooperBoss;
    internal sealed class CNPC_Boss_Tier2;
    internal sealed class CCitadel_Ability_PrimaryWeapon {private WeaponData? data;internal WeaponData? VData{get=>Input.UtilityReads?UtilityBoundaryCapture.TapReference("own-vdata",data):data;set=>data=value;}}
    internal static object For(string kind)=>kind switch {"guardian"=>new CNPC_TrooperBoss(),"walker"=>new CNPC_Boss_Tier2(),_=>new object()};
}
internal static class GlobalVars
{
    private static int tick;private static float time;
    internal static int TickCount{get=>Input.Answer("GlobalVars.TickCount",tick);set=>tick=value;}
    internal static float CurTime{get=>Input.Answer("GlobalVars.CurTime",time);set=>time=value;}
    internal static float FrameTime;
}
internal static class PolicyPerception
{
    internal static PolicyFrame Capture(CCitadelPlayerPawn pawn,IEnumerable<CBaseEntity> candidates,string consumer,bool requireSelfShot=false)
    {
        if(consumer=="leash-plan"){Input.PlanCaptures++;UtilityBoundaryCapture.Current?.Add("policyFrame",Input.Current.PlanObservation);return Input.Current.PlanObservation;}
        if(consumer=="native-aim-utility-target"){Input.AimCaptures++;return Input.Current.AimObservation??throw new MissingAnswer("native aim observation");}
        throw new MissingAnswer("unexpected observation consumer: "+consumer);
    }
}
internal static class NativeCandidateInventory
{
    internal const int Hero=1,Trooper=0,Guardian=2,Walker=3;
    internal static IReadOnlyList<CBaseEntity> For(int category){var values=Input.Candidates.Where(v=>v.Category==category).Select(v=>v.Entity).ToArray();return Input.UtilityReads?UtilityBoundaryCapture.TapInventory(category,values):values;}
}
internal static class Nav
{
    internal static Vector3? GetNearestPoint(Vector3 point,float maxDistance,int hull)
    {
        Input.SnapCalls++;if(Input.UtilityReads)UtilityBoundaryCapture.TapNavQuery(maxDistance,hull,point);
        if(Input.Current.ConstructedSnapOracle is{} oracle)
        {
            if(oracle!="first-null-then-query-plus12")throw new MissingAnswer("unknown constructed SDK oracle");
            Vector3? result=Input.SnapCalls==1?null:point+new Vector3(12,0,0);
            return Input.UtilityReads?UtilityBoundaryCapture.Tap("nav-snap",result):result;
        }
        if(Input.Current.ConstructedIdentitySnaps)return Input.UtilityReads?UtilityBoundaryCapture.Tap<Vector3?>("nav-snap",point):point; // counterfactual fixture only, never recorded input
        if(Input.SnapIndex>=Input.Current.Snaps.Length)throw new MissingAnswer("native snap answer exhausted");
        var answer=Input.Current.Snaps[Input.SnapIndex++];
        if(answer.Query!=point||answer.MaximumDistance!=maxDistance||answer.Hull!=hull)throw new MissingAnswer("native snap query mismatch");
        return Input.UtilityReads?UtilityBoundaryCapture.Tap("nav-snap",answer.Result):answer.Result;
    }
}
internal static class LaneGeometryCatalog {internal static IReadOnlyDictionary<int,LaneGeometry> Current=new Dictionary<int,LaneGeometry>();}
internal static class TeamKnowledge {internal const float ObserverRange=2500;}
internal static class StructureSafetyObserver {internal static float? RuntimeGuardianRange()=>Input.Current.GuardianRangeCaptured==false?throw new MissingAnswer("unrecorded runtime-guardian-range"):Input.Answer("runtime-guardian-range",Input.Current.GuardianRange);}
internal sealed class CCitadelUserCmdPB {internal object? Base=new();}
internal sealed class NavPathFollower
{
    internal bool IsFinished;internal int Index;internal float ArriveRadius=25;internal Route Path=new();
}
internal sealed class Route {internal List<Waypoint> Waypoints=[];}
internal sealed record Waypoint(Vector3 Position);
internal sealed class ActivityFaultJournal(string path):IActivityFaultSink
{public bool TryRecord(in ActivityFault fault)=>path.Length>=0;}
internal static class LeashAiGuard {internal static bool NativeAim=true;internal static bool Stopped=false;}
internal static class PluginFrameCosts
{
    internal static bool RawWindowEnded;
    internal static bool WindowEnded{get{if(Input.Current.WindowEndedCaptured==false)throw new MissingAnswer("unrecorded PluginFrameCosts.WindowEnded");return Input.Answer("PluginFrameCosts.WindowEnded",RawWindowEnded);}set=>RawWindowEnded=value;}
}
internal sealed class ValveAimResearchAdapter
{
    internal sealed record Receipt(uint Chosen,uint? EnemyBefore,uint? EnemyAfter,string Status,bool? DisagreesBefore,bool? DisagreesAfter,bool? EnemyChangedBetweenSamples);
    internal Receipt TickTarget(CCitadelPlayerPawn pawn,CBaseEntity chosen)=>new(chosen.RawHandle,null,chosen.RawHandle,"copied inert actuator",false,false,false);
}
internal static class EvidenceJournalWorker {internal static void EnqueueDiagnostic(string marker,object value){} }
internal static partial class ProductionSubject
{
    private static readonly bool Enabled=true;
    private const int ActivityTraceTermCount=LeashActivityScoring.TermCount+3;
    private static readonly Dictionary<uint,Actor> Actors=[];
    private static readonly WorkScheduler Scheduler=new(12);
    private static readonly ValveAimResearchAdapter NativeAdapter=new();
    private static readonly NativeTargetReceiptSampler TargetReceiptSampler=new();
    private static readonly bool DelegationHoldExperiment=false;
    private sealed record DelegationNativeState(string? Schedule,int? TaskIndex);
    private static DelegationNativeState ReadDelegationState(Brain? brain)=>new(Input.Current.NativeSchedule,Input.Current.NativeTaskIndex);
    private static readonly List<object> PositionEvaluations=[];
    private static SelectionResult? LastSelection;
    private static LeashCommand LastIntent;
    private static object? LastDelegationBoundary;
    private static void Emit(Actor a,TraceRowType type,ReadOnlySpan<float> values,ushort reason=0,uint flags=0){}
    private static TraceHeader Header(Actor a,TraceRowType type,ushort reason=0,uint flags=0)=>default;
    private static DecisionTraceWriter? Trace=null;
    private static void EmitStructurePoint(Actor a,int candidate,Vector3 point){}
    private static void EmitPositionChoice(Actor a,int purpose,string evaluation,in PositionChoice choice,ReadOnlySpan<PositionNetTerms> net,ReadOnlySpan<HoldPositionTerms> hold)=>PositionEvaluations.Add(new{purpose,evaluation,choice});
    private static void EmitDecision(Actor a,SelectionResult selected,bool changed){LastSelection=selected;UtilityBoundaryCapture.Current?.Add("utilityTapCount",UtilityBoundaryCapture.Current.TapCount);Input.UtilityReads=false;}
    private static void CaptureBearing(Actor a,CCitadelPlayerPawn pawn,PolicyFrame frame){}
    internal static void ResetPass(){foreach(var a in Actors.Values)a.Profile.Dispose();Actors.Clear();LastSelection=null;}
    internal static ReplayRow Execute(ControllerFrame f,JsonElement profile,Action? beforeSnapshot=null)
    {
        Input.Set(f);PositionEvaluations.Clear();LastDelegationBoundary=null;
        if(f.Reset)
        {
            if(Actors.Remove(f.Actor,out var prior))prior.Profile.Dispose();
            Actors[f.Actor]=new(JsonDocument.Parse(profile.GetRawText()),f.Actor,"offline-no-io"){Team=f.Team,Lane=f.Lane,Life=f.Life,Executor=f.Executor,Home=f.Home};
        }
        if(!Actors.TryGetValue(f.Actor,out var a)||a.Life!=f.Life)throw new MissingAnswer("initial controller state/life");
        Input.WeaponBoundBefore=a.WeaponBound;
        if(f.Seed is{} seed)
        {
            if(!f.ConstructedIdentitySnaps)throw new MissingAnswer("constructed seed is not a recorded checkpoint");
            if(seed.RoutePoints!=null){a.Follower=new(){Index=seed.RouteIndex};foreach(var point in seed.RoutePoints)a.Follower.Path.Waypoints.Add(new(point));a.PathGoal=seed.RouteGoal??throw new MissingAnswer("constructed route goal");}
            if(seed.SeenStompUntil!=null)foreach(var entry in seed.SeenStompUntil)a.SeenStompUntil[entry.Key]=entry.Value;
            if(seed.InvalidateDelegatedGoal)InvalidateDelegatedGoal(a.Handle);
        }
        var pawn=(CCitadelPlayerPawn)CBaseEntity.Entities[f.Actor];
        foreach(var damage in f.Damage)
        {
            RecordHotStoveDamage(a,pawn,(int)damage.Applied);
            if(damage.Structure)RecordStructureDamage(a,new(){EntityHandle=777,Schema=new Schema.CNPC_TrooperBoss()});
        }
        if(f.Plan){LastSelection=null;Plan(a,pawn);}
        if(f.Apply)Apply(pawn,new());
        beforeSnapshot?.Invoke();
        if(f.Resolvers is{} resolverAnswers&&Input.ResolverIndex!=resolverAnswers.Length)throw new MissingAnswer("unconsumed native resolver answers");
        if(f.ConstructedSnapOracle is null&&!f.ConstructedIdentitySnaps&&Input.SnapIndex!=f.Snaps.Length)throw new MissingAnswer("unconsumed native snap answers");
        if(a.Runner.FaultCount!=0)throw new InvalidDataException("Production activity fault");
        var state=JsonSerializer.SerializeToElement(new {curTime=f.CurTime,frameTime=f.FrameTime,context=Context(a),a.Focus,a.Activity,a.LastFace,a.TargetAt,a.EnteredAt,a.CommittedGoal,a.Front,a.Wave,a.OwnGuardian,a.EnemyGuardian,
            delegationBoundary=LastDelegationBoundary,a.DelegationUrgentRevision,a.DelegationThreatOverride,lane=a.Scene.LanePoint,tower=a.Scene.TowerPoint,retreat=a.Scene.RetreatPoint,threat=a.Scene.Threat,commitmentCosts=a.CommitmentCosts,netEnabled=PositionValueEnabled(a),holdAtSelf=a.HoldHistory.Cost(f.Pawn.Position,f.CurTime,false),positionEvaluations=PositionEvaluations.ToArray(),targets=a.Scene.Targets.ToArray(),positions=a.Positions,scores=a.PositionTrace,terms=a.ActivityTerms,a.HotView,a.StructureRetreatBonus,
            Input.SnapCalls,Input.PlanCaptures,Input.AimCaptures},TapeJson.Options);
        return new("leash-slice-trace-v1",f.Run,f.Actor,f.Life,f.Tick,f.Phase,f.Ordinal,"COVERED",[],LastSelection,a.Port.Command,a.Options.ToArray(),null,a.Runner.Released,a.Runner.FaultCount,state);
    }
}
