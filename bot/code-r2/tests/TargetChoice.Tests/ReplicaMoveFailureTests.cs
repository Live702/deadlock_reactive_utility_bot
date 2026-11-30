using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// n2 R5 (06:47, 06:51): the 120 s MOVE timeout never fired under PUSH_LANE because the decoded task status replaced the host's Failed.
// These drive the real ValveScheduler on a real ValveControlPlan order, with the same host-status/inputs pairing ReplicaControl uses.
public class ReplicaMoveFailureTests
{
 static readonly ValveBrainFacts F=new(){LaneGoal=true};
 static readonly Vector3 Goal=new(-7905,-1991,0),Far=new(-3000,-9000,0);
 static (ValveScheduler S,ValveControlOrder O) OnPushLane()
 {
  var s=new ValveScheduler(ValveScheduleLadder.Decoded());
  for(int i=0;i<8&&s.Current!=ValveSchedule.BotPushLane;i++)s.Tick(i,ValveTaskStatus.Running,ValveCondition.None,F);
  Assert.Equal(ValveSchedule.BotPushLane,s.Current);
  var o=ValveControlPlan.Plan(s.Current,s.Rule,new ValveControlGoals(Goal,null),null);
  Assert.Equal(ValveControlAction.Move,o.Action);return(s,o);
 }
 [Fact] public void TheOldPairingNeverEndsAHeldPushLane_thisIsTheBug()
 {
  var(s,o)=OnPushLane();
  Assert.False(s.WouldEnd(121,ValveTaskStatus.Failed,ValveCondition.None,new ValveTaskInputs(Goal,Far,null)));   // what 8e030d8..046933c did: Failed overwritten by Running
 }
 [Fact] public void AHostFailedAt121sEndsThePushLaneAsTaskFailedThenReselects()
 {
  var(s,o)=OnPushLane();
  var inputs=ReplicaMoveFailure.Inputs(o,ValveTaskStatus.Failed,Far);
  Assert.Null(inputs);
  Assert.True(s.WouldEnd(121,ValveTaskStatus.Failed,ValveCondition.None,inputs));
  var r=s.Tick(121,ValveTaskStatus.Failed,ValveCondition.None,F,inputs);
  Assert.NotEqual(ValveScheduleEnd.None,r.Ended);Assert.Equal(ValveScheduleEnd.Failed,r.Ended);
  Assert.Equal(ValveSchedule.Fail,s.Current);                                                                       // the next schedule is SCHED_FAIL, selected again on the following frame
  Assert.True(s.WouldEnd(122,ValveTaskStatus.Running,ValveCondition.None));
 }
 [Fact] public void ARunningOrArrivedMoveStillGetsTheDecodedStatus()
 {
  var(s,o)=OnPushLane();
  var inputs=ReplicaMoveFailure.Inputs(o,ValveTaskStatus.Running,Far);
  Assert.NotNull(inputs);Assert.Equal(Goal,inputs!.Value.Goal);
  Assert.False(s.WouldEnd(60,ValveTaskStatus.Running,ValveCondition.None,inputs));                                // within the timeout: keeps pushing
  Assert.Null(ReplicaMoveFailure.Inputs(new(ValveControlAction.Hold,ValveSchedule.BotIdle,"x",null,null,"y"),ValveTaskStatus.Running,Far));
 }
 [Fact] public void TheControlAppliesThePairingAtBothCallSitesAndARefreshKeepsARefusal()
 {
  var dir=new DirectoryInfo(AppContext.BaseDirectory);while(dir is not null&&!File.Exists(Path.Combine(dir.FullName,"FirstBot","ReplicaControl.cs")))dir=dir.Parent;
  var r=File.ReadAllText(Path.Combine(dir!.FullName,"FirstBot","ReplicaControl.cs"));
  Assert.Equal(2,System.Text.RegularExpressions.Regex.Matches(r,@"ReplicaMoveFailure\.Inputs\(s\.Order,host,pawn\)").Count);   // Ends (the peek) and Select (the tick)
  Assert.DoesNotContain("TaskInputs(s,pawn)",r);
  Assert.DoesNotContain("s.Order=next;s.Refused=false;",r);
 }
}
