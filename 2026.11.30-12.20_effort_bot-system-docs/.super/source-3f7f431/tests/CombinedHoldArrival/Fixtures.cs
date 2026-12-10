using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Decision.Activities;
using MetaBot.Movement.Legacy;
#pragma warning disable CS0649
namespace DeadworksManaged.Api
{
 public enum InputButton:ulong {Attack=1,Jump=2,Forward=8,Back=16,MoveLeft=512,MoveRight=1024,Reload=8192,Mantle=1UL<<48}
 public sealed class Buttons {internal ulong Buttonstate1,Buttonstate2,Buttonstate3;}
 public sealed class BaseCommand {internal float Forwardmove,Leftmove;internal Buttons? ButtonsPb=new();internal Angles? Viewangles=new();internal Vector3 View=>new(Viewangles!.X,Viewangles.Y,Viewangles.Z);}
 public sealed class Angles {internal float X=5,Y=45,Z;}
 public sealed class CCitadelUserCmdPB {internal BaseCommand? Base=new();}
 internal sealed class Brain
 {
  internal bool IsValid=true,Throws;internal string Schedule="SCHED_FORCED_GO";internal object? Schema=new DeadworksManaged.Game.Schema.CAI_BaseNPC();internal int Stops,Moves,ApplyCalls;internal Action? OnStop;internal uint EntityHandle=10;
  internal void Stop(){OnStop?.Invoke();Stops++;if(Throws)throw new InvalidOperationException("scripted refusal");}
  internal void MoveTo(){Moves++;}
  internal void MoveTo(Vector3 goal,bool run,float tolerance){Moves++;}
  internal void ApplyMovement(CCitadelUserCmdPB command,Vector3? lookAt){ApplyCalls++;}
  internal bool SetSchedule(string name)=>true;
 }
 internal sealed class Body {internal object? SceneNode=new();}
 internal sealed class CCitadelPlayerPawn {internal bool IsValid=true,IsAlive=true,IsOnGround=true;internal Brain? BotBrain=new();internal Body? BodyComponent=new();internal Vector3 Position,EyeAngles,AbsVelocity;internal Vector3 EyePosition=>Position+new Vector3(0,0,64);}
}
namespace MetaBot.Decision
{
 public enum SourceId {None,OwnNative,Admission}
 public readonly record struct PositionEstimate(bool HasValue,Vector3 Value,SourceId Source=SourceId.OwnNative,float Age=0)
 {
  internal static PositionEstimate From(Vector3 p,SourceId source)=>new(true,p,source);
  internal static bool Finite(Vector3 p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
 }
}
namespace MetaBot.Decision.Motor {public readonly record struct MotorOutput(float Pitch,float Yaw);}
namespace MetaBot.Decision.Activities
{internal enum LeashTargetClass {None}
 internal readonly record struct LeashCommand(uint Actor,int Tick,ulong Epoch,bool HoldOnly,bool MoveRequested,
  MetaBot.Decision.PositionEstimate Stand=default,uint Target=0,bool FireRequested=false);}
internal enum LeashMovementExecutor {Ours,Valve,Delegation}
internal enum Channel {None}
internal enum TraceRowType {Parameter}
internal static class GlobalVars {internal static int TickCount;internal static float CurTime;}
internal static class LeashAiGuard {internal static bool Stopped;}
internal static class PluginFrameCosts {internal static bool WindowEnded;}
internal static class EvidenceJournalWorker {internal static object? Last;internal static void EnqueueDiagnostic(string kind,object receipt)=>Last=receipt;}
internal sealed class MechanicalOrder {internal bool Active;internal void Clear()=>Active=false;}
internal static partial class LeashingNativeController
{
 internal sealed class Actor
 {
  internal uint Handle=1,Life=1;internal int Team=2,Lane=1;internal LeashMovementExecutor Executor=LeashMovementExecutor.Ours;
  internal readonly HoldDeliveryState HoldDelivery=new();
  internal bool PendingIntervalCancellation;internal uint PendingCancellationLife,PendingCancellationBrain;
        internal long CommonCancellationDeferred,CommonCancellationDrained,CommonCancellationDropped;
        internal int CommonStopReturnedTick=-1;internal ulong CommonStopReturnedInterval;
  internal readonly OwnArrivalFreshness OwnArrivalFreshness=new(),OwnArrivalCommandFreshness=new();
  internal int OwnArrivalLifeStartedTick;internal uint OwnArrivalIntentLife,OwnArrivalLeaseLife;internal ulong OwnArrivalLeaseEpoch;
  internal bool OwnRouteNullShortLeg,OwnNullLegDelegated;internal uint OwnNullLegLife;internal ulong OwnNullLegEpoch;internal int OwnNullLegFrame=-1;
  internal bool OwnArrivalInhibited;internal int OwnArrivalObservedTick=-1;internal float OwnArrivalVerticalOffset;internal bool SelfPoseKnown=true;internal readonly SceneState Scene=new();internal readonly PortState Port=new();
  internal MetaBot.Decision.Motor.NativeMovementOrder NativeOrder,NativeFacingOrder;
  internal readonly MetaBot.Decision.Motor.GoalDelegationAdapter Delegation=new();
  internal Follower? Follower;internal bool BootstrapActive,NeedsJump;internal Vector2 NativeWorldMove;
  internal ulong AppliedUtilityUrgency;internal readonly UtilityGoalState UtilityGoals=new();
  internal bool HotCancelNative;internal int HotTriggerTick;internal uint NativeChosen,Controller;
  internal float NextPath,Range=1000,NextContext=float.PositiveInfinity,NextDelegationReadback,DelegationMeasuredAt=-1,LastStructureDamage=float.NegativeInfinity;
  internal readonly DangerProfile DangerProfile=new();internal bool DelegationThreatOverride;internal ulong DelegationUrgentRevision;
  internal MetaBot.Decision.PositionEstimate CommittedGoal;internal long DelegationMoveRequests,DelegationStopRequests,NativeGunFired;
  internal readonly Runner Runner=new();internal double ExecutorMs,ExecutorTotalMs,ExecutorMaxMs;internal long ExecutorCalls;
  internal bool RouteUnavailable;internal int WalkCalls,AimCalls;internal long NativeInputCalls;
  internal long HoldLastRetaskAttempts;internal ulong HoldLastEdge,HoldCancelledEdge;internal bool HoldLastRequested;internal int HoldReceiptTick=-64;
 }
 internal sealed class UtilityGoalState {internal ulong UrgentRevision;internal GoalReference? Current;}
 internal readonly record struct GoalReference(GoalIdentity Goal);
 internal sealed class GoalIdentity {internal ulong Value;}
 internal sealed class SceneState {internal MetaBot.Decision.PositionEstimate Self=new(true,Vector3.Zero);}
 internal sealed class PortState {internal readonly ParameterState Parameters=new();internal LeashCommand Command;}
 internal sealed class ParameterState {internal ulong Epoch=1;}
 private sealed record Readback(string? Schedule,int? TaskIndex,int? TaskStatus);
 private static Readback ReadDelegationState(Brain? brain)=>new(brain?.Schedule,0,0);
 internal sealed class Follower {internal float ArriveRadius=25;}
 internal sealed class DangerProfile {internal float IncomingMemorySeconds=5;}
 internal sealed class Runner {internal void Tick(object context,Channel channel){}}
 private static object Context(Actor a)=>a;
 private static void ReactHotStoveFromCopiedPoints(Actor a,CCitadelPlayerPawn pawn){}
 private static bool TryZiplineTravel(Actor a,CCitadelPlayerPawn p,LeashCommand original,out LeashCommand routed){routed=original;return false;}
 private static void PlanRuneMelee(Actor a,CCitadelPlayerPawn p){}
 private static void PlanMidBossFire(Actor a,CCitadelPlayerPawn p){}
 private static void PlanAbility(Actor a,CCitadelPlayerPawn p){}
 private static void PlanLevelUp(Actor a,CCitadelPlayerPawn p){}
 private static void FlushNativeAbilityCounts(bool final){}
 private static void FinishTowerTrade(){}
 private static void FinishWalkerDamageEvidence(){}
 private static void SetNativeEnemy(Actor a,CCitadelPlayerPawn pawn,int tick,string phase)=>a.AimCalls++;
 private static void ObserveNativeActions(Actor a,CCitadelPlayerPawn pawn){}
 private static void ConfirmNativeKills(){}
 private static void RecordOwnArrivalFrame(Actor a){}
 private static void Emit(Actor a,TraceRowType type,ReadOnlySpan<float> values,ushort reason,uint flags=0){}
 private readonly record struct Motor(float A,float B,float C,float D,bool E,bool F,string G);
 private static void EmitContext(Actor a,CCitadelPlayerPawn pawn,Motor motor,LeashCommand command){}
 private static MetaBot.Decision.PositionEstimate OwnPosition(CCitadelPlayerPawn pawn)=>new(true,pawn.Position);
 private static Vector3 Walk(Actor a,CCitadelPlayerPawn pawn,Vector3 destination){a.WalkCalls++;a.OwnRouteNullShortLeg=a.RouteUnavailable;return a.RouteUnavailable?pawn.Position:destination;}
 internal static bool Run(Actor a,CCitadelPlayerPawn pawn,CCitadelUserCmdPB cmd,LeashCommand intent)
 {a.Port.Command=intent;return ApplyNativeAim(a,pawn,cmd);}

 internal static bool DelegatedForTest(Actor a,CCitadelPlayerPawn pawn,in LeashCommand intent)
 {a.Port.Command=intent;return ApplyDelegatedMovement(a,pawn,new(),intent,false);}
 internal static bool CancelForTest(Actor a,CCitadelPlayerPawn pawn)=>CancelNativeOrder(a,pawn);
 internal static readonly Dictionary<uint,Actor> Actors=new();
 internal static void CloseForTest(Actor a){Actors.Clear();Actors[a.Handle]=a;FinishBoundary();}
 internal static bool Frame(Actor a,CCitadelPlayerPawn pawn,CCitadelUserCmdPB cmd,in LeashCommand intent,bool alreadyStopped=false)
  =>ApplyHoldFrame(a,pawn,cmd,intent,alreadyStopped);
 internal static bool Command(Actor a,in MetaBot.Model.ScalarCommandIntent intent,int tick,bool running,CCitadelUserCmdPB cmd)
 {
  bool joined=HoldCommandJoined(a,intent,tick,running);
  if(joined&&a.Executor==LeashMovementExecutor.Ours)ZeroHoldTranslation(cmd);
  return joined;
 }
}
internal sealed class ContractDifference(string message):Exception(message);

namespace DeadworksManaged.Game
{
 internal static class Schema
 {
  internal sealed class CAI_BaseNPC {internal Scheduler m_Scheduler=new();}
  internal sealed class Scheduler {internal State m_ScheduleState=new();}
  internal sealed class State {internal int m_nCurTask=0,m_nTaskStatus=0;}
 }
}

namespace MetaBot.Decision.Fixtures {}
