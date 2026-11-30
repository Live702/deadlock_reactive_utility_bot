using System.Numerics;
using System.Text.Json;
using Bot.Utility.ValveReplica;
using Xunit;
// Run 165: the first PUSH_LANE goal (about 6 s, spawn-side) was never re-read. These tests pin the 1 s refresh and push its row through the same System.Text.Json writer.
public class ReplicaGoalRefreshTests
{
 static ValveControlOrder Push(Vector3 g)=>new(ValveControlAction.Move,ValveSchedule.BotPushLane,"18",g,null,"push");
 [Fact] public void APushLaneOrderIsRefreshedAfterOneSecondNotBefore()
 {
  var o=Push(new(-7905,-1991,0));
  Assert.False(ReplicaGoalRefresh.Due(o,10.0,10.9));Assert.True(ReplicaGoalRefresh.Due(o,10.0,11.0));Assert.True(ReplicaGoalRefresh.Due(o,10.0,25.0));
 }
 [Fact] public void OnlyAPushLaneMoveRefreshes()
 {
  Assert.False(ReplicaGoalRefresh.Due(new(ValveControlAction.Move,ValveSchedule.BotRetreatWalk,"08",new Vector3(1,2,3),null,"home"),0,50));
  Assert.False(ReplicaGoalRefresh.Due(new(ValveControlAction.Yield,ValveSchedule.BotPushLane,"x",null,null,"y"),0,50));
  Assert.False(ReplicaGoalRefresh.Due(null,0,50));
 }
 [Fact] public void ARefreshedGoalReplacesTheOldOneAndTheRowSerializes()
 {
  var oldG=new Vector3(-7905,-1991,0);var newG=new Vector3(-6200,-900,0);
  var next=ReplicaGoalRefresh.Accept(Push(newG));
  Assert.NotNull(next);Assert.Equal(newG,next!.Value.Goal);
  var row=ReplicaGoalRefresh.Row(7,1,100,11.0,oldG,newG,3,1,"SCHED_BOT_PUSH_LANE");
  Assert.NotNull(row);
  var j=JsonDocument.Parse(JsonSerializer.Serialize(row)).RootElement;   // the writer throws on non-finite
  Assert.Equal(-6200f,j.GetProperty("to")[0].GetSingle());Assert.Equal(-7905f,j.GetProperty("from")[0].GetSingle());Assert.True(j.GetProperty("moved").GetSingle()>1000);
  Assert.Equal("GoalRefresh=1.0s(declared)",j.GetProperty("assumption").GetString());
 }
 [Fact] public void ASmallMoveWritesNoRowAndANonMoveOrNonFiniteGoalKeepsTheOldGoal()
 {
  Assert.Null(ReplicaGoalRefresh.Row(7,1,100,11.0,new(0,0,0),new(10,0,0),1,0,"s"));
  Assert.Null(ReplicaGoalRefresh.Accept(new(ValveControlAction.Yield,ValveSchedule.BotPushLane,"x",null,null,"y")));
  Assert.Null(ReplicaGoalRefresh.Accept(Push(new(float.NaN,0,0))));
 }
}
