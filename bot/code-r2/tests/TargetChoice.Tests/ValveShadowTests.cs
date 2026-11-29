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
 [Fact] public void Rule15IsDeadSoNoEnemyEverYieldsAttackInEitherReading()
 {
  // n8 14:47: the ATTACK gate needs Priority >= 1 and Priority is always 0 on 6882. Hero or NPC, Valve's CAI enemy never
  // makes the replica pick ATTACK_ENEMY; it is decided false (not Unknown) in STRICT too.
  foreach(bool player in new[]{true,false})
  {
   var r=T(O(enemy:true,player:player));
   Assert.Equal(ValveSchedule.BotPushLane,r.Assumed.Schedule);Assert.DoesNotContain("15 Attack",r.Strict.UnknownSkipped);
  }
 }
 [Fact] public void HoldingIdolReturnsAssumed()=>Assert.Equal(ValveSchedule.BotReturnIdol,T(O(idol:true)).Assumed.Schedule);
 [Fact] public void EveryAssumptionIsDeclaredAndReported()
 {
  var r=T(O());Assert.Equal(ValveShadow.AssumptionTable.Count,r.Assumptions.Count);
  Assert.All(ValveShadow.AssumptionTable,a=>Assert.False(string.IsNullOrWhiteSpace(a.Why)));
 }
 // D2 (n7 17:4x): the replica now picks its own enemy (ValveEnemyPicker); without a hosted eye it says so instead of a stale reason.
 [Fact] public void ReplicaEnemyIsNullWithAReasonWhenTheEyeIsNotHosted()
 {var r=T(O(enemy:true));Assert.Null(r.ReplicaEnemy);Assert.Equal("EyeNotHosted",r.ReplicaEnemyReason);}
 [Fact] public void NativeNamesMatchValvesStrings()
 {
  Assert.Equal("SCHED_BOT_PUSH_LANE",ValveSchedules.NativeName(T(O()).Assumed.Schedule));
  Assert.Equal(ValveSchedule.BotPushLane,ValveSchedules.FromNative("SCHED_BOT_PUSH_LANE"));
 }
}
