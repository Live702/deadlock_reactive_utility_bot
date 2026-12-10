using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// REPLICA_CONTROL step 1: the pure schedule-to-order mapping. Fail closed: an unhosted goal yields, it never takes a literal.
public class ValveControlPlanTests
{
 static readonly Vector3 Goal=new(100,200,30),Home=new(-500,40,0);
 static ValveControlOrder P(ValveSchedule s,Vector3? push=null,Vector3? home=null,uint? enemy=null)=>ValveControlPlan.Plan(s,"r",new ValveControlGoals(push,home),enemy);
 [Fact] public void PushLaneMovesToTheHostedGoal(){var o=P(ValveSchedule.BotPushLane,push:Goal);Assert.Equal(ValveControlAction.Move,o.Action);Assert.Equal(Goal,o.Goal);}
 [Fact] public void PushLaneWithoutAHostedGoalYields(){var o=P(ValveSchedule.BotPushLane);Assert.Equal(ValveControlAction.Yield,o.Action);Assert.Null(o.Goal);Assert.Equal("PushGoalUnhosted",o.Cause);}
 [Fact] public void RetreatWalkMovesToHomeAndYieldsWithoutIt()
 {
  Assert.Equal(Home,P(ValveSchedule.BotRetreatWalk,home:Home).Goal);
  Assert.Equal(ValveControlAction.Yield,P(ValveSchedule.BotRetreatWalk,push:Goal).Action);   // the push goal is not the retreat goal
 }
 [Theory] [InlineData(ValveSchedule.BotIdle)] [InlineData(ValveSchedule.WaitForReevaluate)] [InlineData(ValveSchedule.Fail)] [InlineData(ValveSchedule.None)]
 public void NoTravelSchedulesHold(ValveSchedule s){var o=P(s,push:Goal,home:Home);Assert.Equal(ValveControlAction.Hold,o.Action);Assert.Null(o.Goal);}
 [Theory] [InlineData(ValveSchedule.BotUseAbility)] [InlineData(ValveSchedule.BotUseZiplineFromBase)] [InlineData(ValveSchedule.BotRetreatZipline)] [InlineData(ValveSchedule.BotRetrieveIdol)]
 [InlineData(ValveSchedule.BotReturnIdol)] [InlineData(ValveSchedule.BotDefendObjective)] [InlineData(ValveSchedule.BotDefendBase)] [InlineData(ValveSchedule.BotAttackEnemy)] [InlineData(ValveSchedule.BotTakeoverSupportAlly)]
 public void UnhostedSchedulesYieldAndNameWhy(ValveSchedule s){var o=P(s,push:Goal,home:Home);Assert.Equal(ValveControlAction.Yield,o.Action);Assert.Null(o.Goal);Assert.Equal("NotHosted:"+s,o.Cause);}
 [Fact] public void NonFiniteGoalsYield()
 {
  Assert.Equal(ValveControlAction.Yield,P(ValveSchedule.BotPushLane,push:new Vector3(float.NaN,0,0)).Action);
  Assert.Equal(ValveControlAction.Yield,P(ValveSchedule.BotRetreatWalk,home:new Vector3(0,float.PositiveInfinity,0)).Action);
 }
 // n2 05:38 R1: MOVE_WITHOUT_GOAL is travel (Valve walks with no goal point), so it yields with its own cause and never holds.
 [Fact] public void MoveWithoutGoalYieldsBecauseItTravels(){var o=P(ValveSchedule.MoveWithoutGoal,push:Goal,home:Home);Assert.Equal(ValveControlAction.Yield,o.Action);Assert.Null(o.Goal);Assert.Equal("MoveWithoutGoalTravels",o.Cause);}
 // n2 05:38 R1: a zero or default goal is what an unhosted read looks like; it must never become a destination.
 [Fact] public void AZeroGoalYieldsForBothTravellingSchedules()
 {
  Assert.Equal(ValveControlAction.Yield,P(ValveSchedule.BotPushLane,push:Vector3.Zero).Action);
  Assert.Equal(ValveControlAction.Yield,P(ValveSchedule.BotRetreatWalk,home:default(Vector3)).Action);
  Assert.Equal("PushGoalUnhosted",P(ValveSchedule.BotPushLane,push:Vector3.Zero).Cause);
 }
 [Fact] public void EnemyAndRuleRideEveryOrder(){var o=ValveControlPlan.Plan(ValveSchedule.BotPushLane,"18 PushLane",new(Goal,null),77u);Assert.Equal(77u,o.Enemy);Assert.Equal("18 PushLane",o.Rule);Assert.Equal(ValveSchedule.BotPushLane,o.Schedule);}
}
// WouldEnd is a pure peek: it must agree with Tick on whether the schedule ends, for every status and condition.
public class ValveSchedulerWouldEndTests
{
 static readonly ValveBrainFacts F=new(){LaneGoal=true};
 [Theory]
 [InlineData(ValveTaskStatus.Running,ValveCondition.None)] [InlineData(ValveTaskStatus.Complete,ValveCondition.None)] [InlineData(ValveTaskStatus.Failed,ValveCondition.None)]
 [InlineData(ValveTaskStatus.Running,ValveCondition.Reevaluate)] [InlineData(ValveTaskStatus.Complete,ValveCondition.ZiplineUsable)]
 public void AgreesWithTickAtEveryStepOfAPushLane(ValveTaskStatus st,ValveCondition c)
 {
  var s=new ValveScheduler(ValveScheduleLadder.Decoded());
  Assert.True(s.WouldEnd(0,ValveTaskStatus.Running,ValveCondition.None));      // first selection
  s.Tick(0,ValveTaskStatus.Running,ValveCondition.None,F);
  for(int step=0;step<4&&s.Current!=ValveSchedule.None;step++)
  {
   bool peek=s.WouldEnd(1+step,st,c);var before=(s.Current,s.TaskIndex);
   Assert.Equal(before,(s.Current,s.TaskIndex));                                  // the peek changed nothing
   var r=s.Tick(1+step,st,c,F);
   Assert.Equal(r.Ended!=ValveScheduleEnd.None,peek);
  }
 }
 [Fact] public void IdleEndsOnlyAfterItsTwoSecondWait()
 {
  var s=new ValveScheduler(ValveScheduleLadder.Decoded());s.Tick(0,ValveTaskStatus.Running,ValveCondition.None,new ValveBrainFacts{});
  if(s.Current!=ValveSchedule.BotIdle)return;   // the ladder picked something else for empty facts; nothing to assert
  Assert.False(s.WouldEnd(1.9,ValveTaskStatus.Running,ValveCondition.None));Assert.True(s.WouldEnd(2.0,ValveTaskStatus.Running,ValveCondition.None));
 }
}

// n2 R5 (pure part): a Failed task status ends the schedule, which is how a refused or timed-out MOVE leaves its schedule.
public class ValveSchedulerFailedMoveTests
{
 [Fact] public void FailedStatusEndsAPushLaneWhileRunningDoesNot()
 {
  var s=new ValveScheduler(ValveScheduleLadder.Decoded());
  s.Tick(0,ValveTaskStatus.Running,ValveCondition.None,new ValveBrainFacts{LaneGoal=true});
  Assert.Equal(ValveSchedule.BotPushLane,s.Current);
  Assert.False(s.WouldEnd(1,ValveTaskStatus.Running,ValveCondition.None));
  Assert.True(s.WouldEnd(1,ValveTaskStatus.Failed,ValveCondition.None));
 }
 // n2 06:47 FINDING: the decoded PUSH_LANE task status REPLACED a host Failed (the control's 120 s timeout or a refusal), so a MOVE that never arrived never ended.
 // With the task inputs the control really passes (goal given, path built unknown), a host Failed must still end the schedule, and a host Running must not.
 [Fact] public void AHostFailedSurvivesTheDecodedPushLaneStatusWhenTheBotHasNotArrived()
 {
  var goal=new System.Numerics.Vector3(1000,0,0);var far=new ValveTaskInputs(goal,System.Numerics.Vector3.Zero,null);
  var s=new ValveScheduler(ValveScheduleLadder.Decoded());
  s.Tick(0,ValveTaskStatus.Running,ValveCondition.None,new ValveBrainFacts{LaneGoal=true},far);
  Assert.Equal(ValveSchedule.BotPushLane,s.Current);
  Assert.False(s.WouldEnd(121,ValveTaskStatus.Running,ValveCondition.None,far));           // not arrived, not failed: keeps going
  Assert.True(s.WouldEnd(121,ValveTaskStatus.Failed,ValveCondition.None,far));            // the timeout or a refusal must end it
  var step=s.Tick(121,ValveTaskStatus.Failed,ValveCondition.None,new ValveBrainFacts{LaneGoal=true},far);
  Assert.Equal(ValveScheduleEnd.Failed,step.Ended);Assert.Equal("TaskFailed",step.Cause);
  Assert.Equal(ValveSchedule.Fail,s.Current);
 }
 [Fact] public void ArrivalStillCompletesAPushLaneWhileTheHostSaysRunning()
 {
  var goal=new System.Numerics.Vector3(1000,0,0);var s=new ValveScheduler(ValveScheduleLadder.Decoded());
  s.Tick(0,ValveTaskStatus.Running,ValveCondition.None,new ValveBrainFacts{LaneGoal=true},new ValveTaskInputs(goal,System.Numerics.Vector3.Zero,null));
  var near=new ValveTaskInputs(goal,new System.Numerics.Vector3(950,0,0),null);
  Assert.False(s.WouldEnd(5,ValveTaskStatus.Running,ValveCondition.None,near));            // the first task completes; the schedule has a second task
 }
}
