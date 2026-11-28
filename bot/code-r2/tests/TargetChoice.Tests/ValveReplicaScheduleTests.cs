using Bot.Utility.ValveReplica;
using Xunit;
// N5_VALVE_REPLICA schedule layer: every element of the scheduling loop, against the decoded data.
public class ValveReplicaScheduleTests
{
 static ValveScheduleLadder Ladder(params ValveLadderRow[] rows)=>new(rows);
 static ValveLadderRow R(string rule,ValveSchedule s,Func<ValveBrainFacts,bool?> when)=>new(rule,s,when);
 static readonly ValveBrainFacts Facts=new();
 [Fact] public void EveryDecodedScheduleHasItsTaskListInOrder()
 {
  Assert.Equal(19,ValveSchedules.Tasks.Count); // 17 bot-loader definitions + FORCED_GO + FAIL
  Assert.Equal(new[]{ValveTask.BotGetPathToLocation,ValveTask.WaitForMovement},ValveSchedules.Tasks[ValveSchedule.BotPushLane]);
  Assert.Equal(new[]{ValveTask.BotGetPathToLocation,ValveTask.BotWaitMovementRetreat},ValveSchedules.Tasks[ValveSchedule.BotRetreatWalk]);
  Assert.Equal(new[]{ValveTask.BotStopZiplining,ValveTask.BotGetPathToTarget,ValveTask.WaitForMovement},ValveSchedules.Tasks[ValveSchedule.BotDefendBase]);
  Assert.Equal(new[]{ValveTask.BotGetPathToTarget,ValveTask.WaitForMovement,ValveTask.BotPickupIdol},ValveSchedules.Tasks[ValveSchedule.BotRetrieveIdol]);
  Assert.Equal("SCHED_BOT_USE_ZIPLINE_FROM_BASE",ValveSchedules.NativeName(ValveSchedule.BotUseZiplineFromBase));
  Assert.Equal("SCHED_WAIT_FOR_REEVALUATE",ValveSchedules.NativeName(ValveSchedule.WaitForReevaluate));
  Assert.Equal("SCHED_BOT_PUSH_LANE",ValveSchedules.NativeName(ValveSchedule.BotPushLane));
 }
 [Fact] public void TasksRunInOrderAndTheLastCompleteReselects()
 {
  var s=new ValveScheduler(Ladder(R("push",ValveSchedule.BotPushLane,_=>true)));
  var step=s.Tick(0,ValveTaskStatus.Running,ValveCondition.None,Facts);
  Assert.Equal(ValveSchedule.BotPushLane,step.Schedule);Assert.Equal(ValveTask.BotGetPathToLocation,step.Task);
  step=s.Tick(1,ValveTaskStatus.Running,ValveCondition.None,Facts);Assert.Equal(ValveTask.BotGetPathToLocation,step.Task); // Running holds
  step=s.Tick(2,ValveTaskStatus.Complete,ValveCondition.None,Facts);Assert.Equal(ValveTask.WaitForMovement,step.Task);
  step=s.Tick(3,ValveTaskStatus.Complete,ValveCondition.None,Facts);
  Assert.Equal(ValveScheduleEnd.Completed,step.Ended);Assert.Equal(ValveSchedule.BotPushLane,step.Schedule);Assert.Equal(0,step.TaskIndex); // re-selected, restarted
 }
 [Fact] public void AFailedTaskGoesToFailThenReselects()
 {
  var s=new ValveScheduler(Ladder(R("push",ValveSchedule.BotPushLane,_=>true)));s.Tick(0,ValveTaskStatus.Running,ValveCondition.None,Facts);
  var step=s.Tick(1,ValveTaskStatus.Failed,ValveCondition.None,Facts);Assert.Equal(ValveSchedule.Fail,step.Schedule);Assert.Equal(ValveScheduleEnd.Failed,step.Ended);
  step=s.Tick(2,ValveTaskStatus.Running,ValveCondition.None,Facts);Assert.Equal(ValveSchedule.BotPushLane,step.Schedule);
 }
 [Fact] public void AnInterruptConditionEndsOnlyTheSchedulesThatListIt()
 {
  const ValveCondition seeEnemy=(ValveCondition)1;
  var interrupts=new Dictionary<ValveSchedule,ValveCondition>{[ValveSchedule.BotPushLane]=seeEnemy};
  bool enemy=false;
  var s=new ValveScheduler(Ladder(R("attack",ValveSchedule.BotAttackEnemy,f=>f.HasEnemy),R("push",ValveSchedule.BotPushLane,_=>true)),interrupts);
  s.Tick(0,ValveTaskStatus.Running,ValveCondition.None,new(){HasEnemy=enemy});Assert.Equal(ValveSchedule.BotPushLane,s.Current);
  var step=s.Tick(1,ValveTaskStatus.Running,seeEnemy,new(){HasEnemy=true});
  Assert.Equal(ValveScheduleEnd.Interrupted,step.Ended);Assert.Equal(ValveSchedule.BotAttackEnemy,step.Schedule);
  step=s.Tick(2,ValveTaskStatus.Running,seeEnemy,new(){HasEnemy=true});Assert.Equal(ValveScheduleEnd.None,step.Ended); // ATTACK does not list it
 }
 [Fact] public void LadderTakesTheFirstTrueRowAndUnknownRowsFailClosed()
 {
  var l=Ladder(R("retreat",ValveSchedule.BotRetreatWalk,f=>f.OwnHealthFraction is{} hp?hp<.3f:null),
               R("defend",ValveSchedule.BotDefendBase,f=>f.OwnBaseUnderAttack),
               R("push",ValveSchedule.BotPushLane,_=>true));
  var sel=l.Select(new(){OwnHealthFraction=.2f});Assert.Equal(ValveSchedule.BotRetreatWalk,sel.Schedule);
  sel=l.Select(new(){OwnHealthFraction=.9f,OwnBaseUnderAttack=true});Assert.Equal(ValveSchedule.BotDefendBase,sel.Schedule);
  sel=l.Select(new());                                                      // HP and base unknown: both rows skipped, never taken
  Assert.Equal(ValveSchedule.BotPushLane,sel.Schedule);Assert.Equal(new[]{"retreat","defend"},sel.UnknownSkipped);
  Assert.Equal(ValveSchedule.WaitForReevaluate,Ladder().Select(new()).Schedule); // exhausted: the decoded fallback
 }
 [Fact] public void TimedReevaluationIsAParameterAndOffByDefault()
 {
  var off=new ValveScheduler(Ladder(R("push",ValveSchedule.BotPushLane,_=>true)));off.Tick(0,ValveTaskStatus.Running,ValveCondition.None,Facts);
  Assert.Equal(ValveScheduleEnd.None,off.Tick(100,ValveTaskStatus.Running,ValveCondition.None,Facts).Ended);
  var on=new ValveScheduler(Ladder(R("push",ValveSchedule.BotPushLane,_=>true)),reevaluateSeconds:1);on.Tick(0,ValveTaskStatus.Running,ValveCondition.None,Facts);
  Assert.Equal(ValveScheduleEnd.Reevaluated,on.Tick(1,ValveTaskStatus.Running,ValveCondition.None,Facts).Ended);
 }
 [Fact] public void TheDecodedLadderIsEmptyUntilN8sReadSoNothingUndecodedDrivesBehaviour()
  =>Assert.Empty(ValveScheduleLadder.Decoded().Rows);
}
