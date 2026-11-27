using System.Numerics;
using MetaBot.Decision.Motor;
internal enum LeashMovementExecutor {Ours,Valve,Delegation}
internal readonly record struct Point(bool HasValue,Vector3 Value);
internal readonly record struct Intent(bool MoveRequested,Point Stand,bool HoldOnly=false,uint Actor=1,int Tick=0,ulong Epoch=1);
internal sealed class Brain {internal bool IsValid=true;internal uint EntityHandle=2;internal int Moves,Stops;internal void Stop()=>Stops++;}
internal sealed class Pawn {internal Vector3 Position=Vector3.Zero;internal Brain BotBrain=new();}
internal sealed class Actor
{
 internal uint Life=1,Handle=1;internal int Team=2,Lane=1,NativeInputCalls=0;
 internal LeashMovementExecutor Executor=LeashMovementExecutor.Ours;
 internal readonly MetaBot.Movement.Legacy.OwnArrivalFreshness OwnArrivalFreshness=new();
 internal uint OwnArrivalIntentLife=1,OwnArrivalLeaseLife;internal ulong OwnArrivalLeaseEpoch;
 internal bool OwnArrivalInhibited,OwnArrivalStopRequested;internal int OwnArrivalObservedTick=-1;internal float OwnArrivalVerticalOffset;
 internal NativeMovementOrder NativeOrder,NativeFacingOrder;
 internal bool BootstrapActive=false,NeedsJump=false,SelfPoseKnown=true;
 internal int WalkCalls;internal NavWaypoint[]? RouteAnswer=null;internal float NextPath=0;
 internal NavPathFollower? Follower=null;internal Vector2 NativeWorldMove=Vector2.Zero;
}
internal static class GlobalVars {internal static float CurTime;internal static int TickCount=0;}
internal static class LeashAiGuard {internal static bool Stopped=false;}
internal enum TraceRowType {Parameter}
internal static class EvidenceJournalWorker {internal static void EnqueueDiagnostic(string marker,object value){}}
internal static class ValveAimResearchAdapter
{
 internal static string RequestValveMove(Pawn pawn,Vector3 goal,bool run,float tolerance)
 {pawn.BotBrain.Moves++;return "REQUESTED: inert MoveTo";}
}
internal static partial class LegacySubject
{
 // A finished/arrived SDK follower returns self, as the production Walk tail does.
 private static Vector3 Walk(Actor a,Pawn pawn,Vector3 destination)
 {
  a.WalkCalls++;
  if(a.RouteAnswer is{} points)a.Follower??=new(new(points),25);
  var target=a.Follower?.Update(pawn.Position);
  if(target is null){a.NeedsJump=false;return pawn.Position;}
  a.NeedsJump=a.Follower!.ShouldJump(pawn.Position);return target.Value;
 }
 private static void Emit(Actor a,TraceRowType type,ReadOnlySpan<float> values,ushort reason,uint flags){}
}
public enum NavTraverse {Ground,Jump,Climb}
public sealed record NavWaypoint(Vector3 Position,NavTraverse Traverse=NavTraverse.Ground);
public sealed record NavPath(IReadOnlyList<NavWaypoint> Waypoints)
{internal Vector3 End=>Waypoints[^1].Position;}

internal static class PositionEstimate {internal static bool Finite(Vector3 v)=>float.IsFinite(v.X)&&float.IsFinite(v.Y)&&float.IsFinite(v.Z);}

internal sealed class ContractDifference(string message):Exception(message);
