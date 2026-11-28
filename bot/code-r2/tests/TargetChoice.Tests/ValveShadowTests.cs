using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// N5_VALVE_REPLICA shadow: the replica's schedule from observed inputs, strict (fail-closed) and with declared assumptions.
public class ValveShadowTests
{
 static readonly ValveDifficulty D=ValveDifficulty.Medium;
 static ValveShadowObservation O(float hp=100,bool alive=true,bool? fountain=false,bool? zip=false,bool? idol=false,bool enemy=false,bool player=true,int? state=4,float? home=null)
  =>new(alive,hp,100,state,fountain,zip,idol,home,enemy,enemy,player,enemy?new Vector3(100,0,0):null,null,null);
 static ValveShadowResult T(ValveShadowObservation o)=>ValveShadow.Think(D,o);
 [Fact] public void HealthyLaneBotAssumedPushesStrictReportsUnknowns()
 {
  var r=T(O());
  Assert.Equal(ValveSchedule.BotPushLane,r.Assumed.Schedule);Assert.Equal("18 PushLane",r.Assumed.Rule);
  Assert.Equal(ValveSchedule.MoveWithoutGoal,r.Strict.Schedule);
  Assert.Contains("18 PushLane",r.Strict.UnknownSkipped);Assert.Contains("10 DefendBase",r.Strict.UnknownSkipped);
 }
 [Fact] public void LowHpRetreatsInBothReadingsAt20Percent()
 {
  Assert.Equal(ValveSchedule.BotRetreatWalk,T(O(hp:19)).Strict.Schedule);Assert.Equal(ValveSchedule.BotRetreatWalk,T(O(hp:19)).Assumed.Schedule);
  Assert.Equal(ValveSchedule.BotPushLane,T(O(hp:21)).Assumed.Schedule);
  Assert.Equal(ValveSchedule.BotIdle,T(O(hp:10,home:100)).Assumed.Schedule);                                  // home < 250
 }
 [Fact] public void DeadOrGameOverIsIdleWithNoAssumptionNeeded()
 {Assert.Equal(("04 NotAlive",ValveSchedule.BotIdle),(T(O(alive:false)).Strict.Rule,T(O(alive:false)).Strict.Schedule));Assert.Equal("03 GameOver",T(O(state:6)).Strict.Rule);}
 [Fact] public void FountainBelow90IdlesInBothReadings()=>Assert.Equal(ValveSchedule.BotIdle,T(O(hp:50,fountain:true)).Strict.Schedule);
 [Fact] public void RidingAZiplineIsZiplining()=>Assert.Equal(ValveSchedule.BotZiplining,T(O(zip:true)).Assumed.Schedule);
 [Fact] public void NativeHeroEnemyAttacksInBothReadingsNpcEnemyIsUnknownStrict()
 {
  var hero=T(O(enemy:true,player:true));                                                                   // training test decoded false; heroes skip the NPC test
  Assert.Equal(ValveSchedule.BotAttackEnemy,hero.Strict.Schedule);Assert.Equal(ValveSchedule.BotAttackEnemy,hero.Assumed.Schedule);
  var npc=T(O(enemy:true,player:false));
  Assert.Equal(ValveSchedule.BotAttackEnemy,npc.Assumed.Schedule);Assert.Contains("15 Attack",npc.Strict.UnknownSkipped); // the NPC test is still undecoded
 }
 [Fact] public void HoldingIdolReturnsAssumed()=>Assert.Equal(ValveSchedule.BotReturnIdol,T(O(idol:true)).Assumed.Schedule);
 [Fact] public void EveryAssumptionIsDeclaredAndReported()
 {
  var r=T(O());Assert.Equal(ValveShadow.AssumptionTable.Count,r.Assumptions.Count);
  Assert.All(ValveShadow.AssumptionTable,a=>Assert.False(string.IsNullOrWhiteSpace(a.Why)));
 }
 [Fact] public void ReplicaEnemyIsNullWithAReasonWhilePriorityIsUnknown()
 {var r=T(O(enemy:true));Assert.Null(r.ReplicaEnemy);Assert.StartsWith("PriorityUnknown",r.ReplicaEnemyReason);}
 [Fact] public void NativeNamesMatchValvesStrings()
 {
  Assert.Equal("SCHED_BOT_PUSH_LANE",ValveSchedules.NativeName(T(O()).Assumed.Schedule));
  Assert.Equal(ValveSchedule.BotPushLane,ValveSchedules.FromNative("SCHED_BOT_PUSH_LANE"));
 }
}
