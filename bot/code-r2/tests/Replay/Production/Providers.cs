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

public sealed record EntityValue(uint Handle,int Team,Vector3 Position,string Kind,bool Valid=true);
public sealed record PawnValue(uint Handle,int Team,Vector3 Position,Vector3 Eye,int Health,int MaximumHealth,bool Alive,
    bool PoseKnown,float Range,float BulletDamage,float CycleTime,int Bullets);
public sealed record SnapAnswer(Vector3 Query,float MaximumDistance,int Hull,Vector3? Result);
public sealed record DamageValue(float Applied, bool Structure);
public sealed record ControllerFrame(string Schema,string Run,uint Actor,uint Life,int Tick,int Phase,int Ordinal,
    float CurTime,float FrameTime,bool Reset,bool Complete,string[] MissingInputs,string ProfileId,int Team,int Lane,
    LeashMovementExecutor Executor,PositionEstimate Home,bool Plan,bool Apply,PawnValue Pawn,EntityValue[] Inventory,
    PolicyFrame PlanObservation,PolicyFrame? AimObservation,Vector3[] LanePoints,SnapAnswer[] Snaps,
    bool ConstructedIdentitySnaps,float? GuardianRange,DamageValue[] Damage)
{
    public const string Version="production-controller-tape-v2";
}
internal sealed class MissingAnswer(string message):Exception(message);
internal static class Input
{
    internal static ControllerFrame Current=null!;
    internal static int SnapIndex;
    internal static int SnapCalls,PlanCaptures,AimCaptures;
    internal static void Set(ControllerFrame frame)
    {
        Current=frame;SnapIndex=SnapCalls=PlanCaptures=AimCaptures=0;
        CBaseEntity.Entities.Clear();
        foreach(var e in frame.Inventory)CBaseEntity.Entities[e.Handle]=new(){EntityHandle=e.Handle,TeamNum=e.Team,Position=e.Position,IsValid=e.Valid,Schema=Schema.For(e.Kind)};
        var p=frame.Pawn;
        CBaseEntity.Entities[p.Handle]=new CCitadelPlayerPawn{EntityHandle=p.Handle,TeamNum=p.Team,Position=p.Position,EyePosition=p.Eye,Health=p.Health,MaximumHealth=p.MaximumHealth,IsAlive=p.Alive,
            BodyComponent=p.PoseKnown?new():null,AbilityComponent=new(new(){m_flRange=p.Range,m_flBulletDamage=p.BulletDamage,m_flCycleTime=p.CycleTime,m_iBullets=p.Bullets}),BotBrain=new(){EntityHandle=9999,IsValid=true}};
        GlobalVars.TickCount=frame.Tick;GlobalVars.CurTime=frame.CurTime;GlobalVars.FrameTime=frame.FrameTime;
        LaneGeometryCatalog.Current=new Dictionary<int,LaneGeometry>{{frame.Lane,new(frame.Lane,2,frame.LanePoints,"explicit offline tape geometry")}};
    }
}
// These providers are copied native values, not utility substitutes. They never score.
internal class CBaseEntity
{
    internal static readonly Dictionary<uint,CBaseEntity> Entities=[];
    internal uint EntityHandle;internal int TeamNum;internal bool IsValid=true;internal Vector3 Position;
    internal object Schema=new();internal int MaximumHealth=100;
    internal int GetMaxHealth()=>MaximumHealth;
    internal static CBaseEntity? FromHandle(uint h)=>Entities.GetValueOrDefault(h);
}
internal sealed class CCitadelPlayerPawn:CBaseEntity
{
    internal Vector3 EyePosition;internal int Health;internal bool IsAlive=true;
    internal Body? BodyComponent;internal AbilityComponent? AbilityComponent;internal Brain? BotBrain;
}
internal sealed class Body {internal object? SceneNode=new();}
internal sealed class Brain {internal bool IsValid;internal uint EntityHandle;internal CBaseEntity? Enemy;internal void Stop(){OwnArrivalActuatorEvidence.Stop();} }
internal enum EAbilitySlot { WeaponPrimary }
internal sealed class AbilityComponent(WeaponInfo info)
{
    internal CBaseEntity GetAbilityBySlot(EAbilitySlot slot)=>new(){Schema=new Schema.CCitadel_Ability_PrimaryWeapon{VData=new(){m_mapWeaponInfos=new(){{"primary",info}}}}};
}
internal sealed class WeaponInfo {internal float m_flRange,m_flBulletDamage,m_flCycleTime;internal int m_iBullets;}
internal sealed class WeaponData {internal Dictionary<string,WeaponInfo> m_mapWeaponInfos=[];}
internal static class Schema
{
    internal sealed class CNPC_TrooperBoss;
    internal sealed class CNPC_Boss_Tier2;
    internal sealed class CCitadel_Ability_PrimaryWeapon {internal WeaponData? VData;}
    internal static object For(string kind)=>kind switch {"guardian"=>new CNPC_TrooperBoss(),"walker"=>new CNPC_Boss_Tier2(),_=>new object()};
}
internal static class GlobalVars {internal static int TickCount;internal static float CurTime,FrameTime;}
internal static class PolicyPerception
{
    internal static PolicyFrame Capture(CCitadelPlayerPawn pawn,IEnumerable<CBaseEntity> candidates,string consumer,bool requireSelfShot=false)
    {
        if(consumer=="leash-plan"){Input.PlanCaptures++;return Input.Current.PlanObservation;}
        if(consumer=="native-aim-utility-target"){Input.AimCaptures++;return Input.Current.AimObservation??throw new MissingAnswer("native aim observation");}
        throw new MissingAnswer("unexpected observation consumer: "+consumer);
    }
}
internal static class NativeCandidateInventory
{
    internal const int Hero=1,Trooper=2,Guardian=3,Walker=4;
    internal static IEnumerable<CBaseEntity> For(int category)=>Input.Current.Inventory.Where(v=>v.Kind switch {"Hero"=>category==Hero,"Trooper"=>category==Trooper,"guardian"=>category==Guardian,"walker"=>category==Walker,_=>false}).Select(v=>CBaseEntity.Entities[v.Handle]);
}
internal static class Nav
{
    internal static Vector3? GetNearestPoint(Vector3 point,float maxDistance,int hull)
    {
        Input.SnapCalls++;
        if(Input.Current.ConstructedIdentitySnaps)return point; // counterfactual fixture only, never recorded input
        if(Input.SnapIndex>=Input.Current.Snaps.Length)throw new MissingAnswer("native snap answer exhausted");
        var answer=Input.Current.Snaps[Input.SnapIndex++];
        if(answer.Query!=point||answer.MaximumDistance!=maxDistance||answer.Hull!=hull)throw new MissingAnswer("native snap query mismatch");
        return answer.Result;
    }
}
internal static class LaneGeometryCatalog {internal static IReadOnlyDictionary<int,LaneGeometry> Current=new Dictionary<int,LaneGeometry>();}
internal static class TeamKnowledge {internal const float ObserverRange=2500;}
internal static class StructureSafetyObserver {internal static float? RuntimeGuardianRange()=>Input.Current.GuardianRange;}
internal sealed class CCitadelUserCmdPB;
internal sealed class NavPathFollower
{
    internal bool IsFinished;internal int Index;internal float ArriveRadius=25;internal Route Path=new();
}
internal sealed class Route {internal List<Waypoint> Waypoints=[];}
internal sealed record Waypoint(Vector3 Position);
internal sealed class ActivityFaultJournal(string path):IActivityFaultSink
{public bool TryRecord(in ActivityFault fault)=>path.Length>=0;}
internal static class LeashAiGuard {internal static bool NativeAim=true;internal static bool Stopped=false;}
internal sealed class ValveAimResearchAdapter
{
    internal static string RequestValveMove(CCitadelPlayerPawn pawn,Vector3 goal,bool run,float tolerance)
    {OwnArrivalActuatorEvidence.Move();return "REQUESTED: inert native MoveTo provider";}
    internal sealed record Receipt(uint Chosen,uint? EnemyBefore,uint? EnemyAfter,string Status,bool? DisagreesBefore,bool? DisagreesAfter,bool? EnemyChangedBetweenSamples);
    internal Receipt TickTarget(CCitadelPlayerPawn pawn,CBaseEntity chosen)=>new(chosen.EntityHandle,null,chosen.EntityHandle,"copied inert actuator",false,false,false);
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
    private static SelectionResult? LastSelection;
    private static LeashCommand LastIntent;
    private static void Emit(Actor a,TraceRowType type,ReadOnlySpan<float> values,ushort reason=0,uint flags=0){}
    private static TraceHeader Header(Actor a,TraceRowType type,ushort reason=0,uint flags=0)=>default;
    private static DecisionTraceWriter? Trace=null;
    private static void EmitStructurePoint(Actor a,int candidate,Vector3 point){}
    private static void EmitPositionChoice(Actor a,int purpose,string evaluation,in PositionChoice choice,ReadOnlySpan<PositionNetTerms> net,ReadOnlySpan<HoldPositionTerms> hold){}
    private static void EmitDecision(Actor a,SelectionResult selected,bool changed)=>LastSelection=selected;
    private static void CaptureBearing(Actor a,CCitadelPlayerPawn pawn,PolicyFrame frame){}
    internal static void ResetPass(){foreach(var a in Actors.Values)a.Profile.Dispose();Actors.Clear();LastSelection=null;nextUtilityBotId=0;utilityMatchGeneration=1;}
    internal static ReplayRow Execute(ControllerFrame f,JsonElement profile)
    {
        Input.Set(f);
        if(f.Reset)
        {
            if(Actors.Remove(f.Actor,out var prior))prior.Profile.Dispose();
            Actors[f.Actor]=new(JsonDocument.Parse(profile.GetRawText()),f.Actor,"offline-no-io"){Team=f.Team,Lane=f.Lane,Life=f.Life,Executor=f.Executor,Home=f.Home};
        }
        if(!Actors.TryGetValue(f.Actor,out var a)||a.Life!=f.Life)throw new MissingAnswer("initial controller state/life");
        var pawn=(CCitadelPlayerPawn)CBaseEntity.FromHandle(f.Actor)!;
        foreach(var damage in f.Damage)
        {
            RecordHotStoveDamage(a,pawn,(int)damage.Applied);
            if(damage.Structure)RecordStructureDamage(a,new(){EntityHandle=777,Schema=new Schema.CNPC_TrooperBoss()});
        }
        if(f.Plan){LastSelection=null;Plan(a,pawn);}
        if(f.Apply)Apply(pawn,new());
        if(a.Runner.FaultCount!=0)throw new InvalidDataException("Production activity fault");
        var state=JsonSerializer.SerializeToElement(new {curTime=f.CurTime,frameTime=f.FrameTime,context=Context(a),a.Focus,a.Activity,a.LastFace,a.TargetAt,a.EnteredAt,a.CommittedGoal,a.Front,a.Wave,a.OwnGuardian,a.EnemyGuardian,
            targets=a.Scene.Targets.ToArray(),positions=a.Positions,scores=a.PositionTrace,terms=a.ActivityTerms,a.HotView,a.StructureRetreatBonus,
            Input.SnapCalls,Input.PlanCaptures,Input.AimCaptures},TapeJson.Options);
        return new("leash-slice-trace-v1",f.Run,f.Actor,f.Life,f.Tick,f.Phase,f.Ordinal,"COVERED",[],LastSelection,a.Port.Command,a.Options.ToArray(),null,a.Runner.Released,a.Runner.FaultCount,state);
    }
}
