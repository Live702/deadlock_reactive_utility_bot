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
 [Theory] [InlineData(ValveSchedule.BotIdle)] [InlineData(ValveSchedule.WaitForReevaluate)] [InlineData(ValveSchedule.MoveWithoutGoal)] [InlineData(ValveSchedule.Fail)] [InlineData(ValveSchedule.None)]
 public void NoTravelSchedulesHold(ValveSchedule s){var o=P(s,push:Goal,home:Home);Assert.Equal(ValveControlAction.Hold,o.Action);Assert.Null(o.Goal);}
 [Theory] [InlineData(ValveSchedule.BotUseAbility)] [InlineData(ValveSchedule.BotUseZiplineFromBase)] [InlineData(ValveSchedule.BotRetreatZipline)] [InlineData(ValveSchedule.BotRetrieveIdol)]
 [InlineData(ValveSchedule.BotReturnIdol)] [InlineData(ValveSchedule.BotDefendObjective)] [InlineData(ValveSchedule.BotDefendBase)] [InlineData(ValveSchedule.BotAttackEnemy)] [InlineData(ValveSchedule.BotTakeoverSupportAlly)]
 public void UnhostedSchedulesYieldAndNameWhy(ValveSchedule s){var o=P(s,push:Goal,home:Home);Assert.Equal(ValveControlAction.Yield,o.Action);Assert.Null(o.Goal);Assert.Equal("NotHosted:"+s,o.Cause);}
 [Fact] public void NonFiniteGoalsYield()
 {
  Assert.Equal(ValveControlAction.Yield,P(ValveSchedule.BotPushLane,push:new Vector3(float.NaN,0,0)).Action);
  Assert.Equal(ValveControlAction.Yield,P(ValveSchedule.BotRetreatWalk,home:new Vector3(0,float.PositiveInfinity,0)).Action);
 }
 [Fact] public void EnemyAndRuleRideEveryOrder(){var o=ValveControlPlan.Plan(ValveSchedule.BotPushLane,"18 PushLane",new(Goal,null),77u);Assert.Equal(77u,o.Enemy);Assert.Equal("18 PushLane",o.Rule);Assert.Equal(ValveSchedule.BotPushLane,o.Schedule);}
}
