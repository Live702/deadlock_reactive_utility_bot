using Bot.Utility;
using Bot.Utility.ValveReplica;
using Xunit;
// Element 2 shadow comparison: "Valve" is simulated by the replica scheduler itself (event-driven re-selection with the
// spec interrupt sets). The observer's Reselected() marks the instants exactly as in a run, and the shadow pick is
// the ladder over the same facts. A faithful replica must agree 100% AT THE INSTANTS. A per-think comparison would
// mis-score committed legs. A wrong replica must show up as disagreements attributed to the right rule.
public class ValveShadowCompareTests
{
 const ValveCondition Rv=ValveCondition.Reevaluate;
 static readonly ValveDifficulty D=ValveDifficulty.Medium;
 static ValveBrainFacts F(float hp=100,bool pending=false,bool zip=false,bool laneGoal=true)
  =>new(){TestModeConVar=-1,BrainDisabled=false,GameState=4,Alive=true,ReevaluateFlag=false,InFountain=false,HealthPercent=hp,
   Retreat=ValveRetreat.Decide(D,new(hp,100,ValveLaneFlag.NotModeled,5000,zip,zip,zip)),PendingAbility=pending,DefendBase=false,UsingZipline=false,
   ZiplineFromBase=false,ReturnIdol=false,SupportAlly=false,Attack=false,LaneMode=0,LaneGoal=laneGoal,RetrieveIdol=false};
 // One simulated bot: per tick (status, conditions, facts). Native = the scheduler; replica = `replica` ladder on the same facts.
 static List<ValveShadowRow> Trace(IEnumerable<(ValveTaskStatus S,ValveCondition C,ValveBrainFacts F)> ticks,ValveScheduleLadder? replica=null,uint life=1)
 {
  var native=new ValveScheduler(ValveScheduleLadder.Decoded(),ValveReselectionTests.Spec);var sampler=new NativeBrainObserveSampler();
  var rep=replica??ValveScheduleLadder.Decoded();var rows=new List<ValveShadowRow>();int t=0;
  foreach(var (s,c,f) in ticks)
  {
   var step=native.Tick(t++,s,c,f);string n=ValveSchedules.NativeName(step.Schedule);
   bool re=sampler.Reselected(1,life,n,step.TaskIndex);var pick=rep.Select(f);string p=ValveSchedules.NativeName(pick.Schedule);
   rows.Add(new(1,life,n,step.TaskIndex,re,re?p:null,re?pick.Rule:null,re?p:null,re?pick.Rule:null,p));
  }
  return rows;
 }
 static IEnumerable<(ValveTaskStatus,ValveCondition,ValveBrainFacts)> Run(int n,ValveBrainFacts f,ValveTaskStatus s=ValveTaskStatus.Running,ValveCondition c=0)
  =>Enumerable.Repeat((s,c,f),n);
 static (ValveTaskStatus,ValveCondition,ValveBrainFacts) One(ValveBrainFacts f,ValveTaskStatus s=ValveTaskStatus.Running,ValveCondition c=0)=>(s,c,f);
 // Push leg: select, path done, walk 50 ticks (HP falls to 5% at tick 10), arrive -> RETREAT_WALK.
 static List<ValveShadowRow> HpDropMidLeg(ValveScheduleLadder? replica=null)
  =>Trace(new[]{One(F()),One(F(),ValveTaskStatus.Complete)}.Concat(Run(8,F())).Concat(Run(40,F(hp:5))).Append(One(F(hp:5),ValveTaskStatus.Complete)).Concat(Run(5,F(hp:5))),replica);
 [Fact] public void AFaithfulReplicaAgreesAtEveryReselectionInstant()
 {
  var r=ValveShadowScore.Score(HpDropMidLeg());
  Assert.Equal(2,r.Assumed.Instants);Assert.Equal(1.0,r.Assumed.Rate);Assert.Empty(r.Disagreements);   // PUSH_LANE start, RETREAT_WALK at arrival
  Assert.Equal(1.0,r.AssumedByRule["08 Retreat"].Rate);Assert.Equal(1.0,r.AssumedByRule["18 PushLane"].Rate);
 }
 [Fact] public void APerThinkComparisonWouldMisScoreTheCommittedLeg()
 {
  var r=ValveShadowScore.Score(HpDropMidLeg());
  Assert.True(r.Think.Rate<0.5,$"think agreement {r.Think.Rate}");           // 40 committed rows: replica-think says retreat, Valve still pushes
  Assert.Equal(1.0,r.Assumed.Rate);                                            // ...but no real disagreement exists
 }
 [Fact] public void MidLegRowsAreNeverScored()
 {
  var rows=HpDropMidLeg();var r=ValveShadowScore.Score(rows);
  Assert.Equal(rows.Count(x=>x.Reselect),r.Assumed.Instants);Assert.True(rows.Count>r.Assumed.Instants*10);
  Assert.All(rows.Where(x=>!x.Reselect),x=>Assert.Null(x.ReplicaAssumed));
 }
 [Fact] public void ReevaluateMidLegIsAnInstantAndTheAbilityPickAgrees()
 {
  var r=ValveShadowScore.Score(Trace(new[]{One(F()),One(F(),ValveTaskStatus.Complete)}.Concat(Run(5,F())).Append(One(F(pending:true),c:Rv)).Concat(Run(3,F()))));
  Assert.Equal(2,r.Assumed.Instants);Assert.Equal(1.0,r.AssumedByNative["SCHED_BOT_USE_ABILITY"].Rate);
 }
 [Fact] public void ZiplineUpgradeOfAWalkingRetreatIsAnInstant()
 {
  var r=ValveShadowScore.Score(Trace(new[]{One(F(hp:10))}.Concat(Run(5,F(hp:10))).Append(One(F(hp:10,zip:true),c:ValveCondition.ZiplineUsable)).Concat(Run(3,F(hp:10,zip:true)))));
  Assert.Equal(2,r.Assumed.Instants);Assert.Equal(1.0,r.AssumedByNative["SCHED_BOT_RETREAT_ZIPLINE"].Rate);
 }
 [Fact] public void ReselectingTheSameScheduleIsAnInstantByTaskReset()
 {
  // Two push legs back to back: the second PUSH_LANE shows only as task 1 -> 0.
  var rows=Trace(new[]{One(F()),One(F(),ValveTaskStatus.Complete)}.Concat(Run(3,F())).Append(One(F(),ValveTaskStatus.Complete)).Concat(Run(3,F())));
  Assert.Equal(2,ValveShadowScore.Score(rows).Assumed.Instants);
 }
 [Fact] public void LimitASingleTaskScheduleRepickedOnTask0IsInvisible()
 {
  // MOVE_WITHOUT_GOAL has one task: completing it re-selects MOVE_WITHOUT_GOAL at task 0 with no visible change.
  var f=F(laneGoal:false);var rows=Trace(new[]{One(f)}.Concat(Run(3,f)).Append(One(f,ValveTaskStatus.Complete)).Concat(Run(3,f)));
  Assert.Equal(1,ValveShadowScore.Score(rows).Assumed.Instants);                 // the second re-selection is not observable
 }
 [Fact] public void AWrongReplicaIsCaughtAndAttributedToTheRuleItFiredInstead()
 {
  // A replica without the retreat rule: at arrival Valve retreats, the replica pushes.
  var noRetreat=new ValveScheduleLadder(ValveScheduleLadder.Decoded().Rows.Where(x=>x.Rule!="08 Retreat"),ValveSchedule.MoveWithoutGoal);
  var r=ValveShadowScore.Score(HpDropMidLeg(noRetreat));
  Assert.Equal(0.5,r.Assumed.Rate);var d=Assert.Single(r.Disagreements);
  Assert.Equal(("SCHED_BOT_RETREAT_WALK","SCHED_BOT_PUSH_LANE","18 PushLane"),(d.NativeSchedule,d.ReplicaAssumed,d.RuleAssumed));
  Assert.Equal(0.0,r.AssumedByNative["SCHED_BOT_RETREAT_WALK"].Rate);
 }
 [Fact] public void StrictAndAssumedAreScoredSeparatelyAndRowsWithoutANativeScheduleAreSkipped()
 {
  var rows=new List<ValveShadowRow>{
   new(1,1,"SCHED_BOT_PUSH_LANE",0,true,"SCHED_MOVE_WITHOUT_GOAL","Fallback","SCHED_BOT_PUSH_LANE","18 PushLane","SCHED_BOT_PUSH_LANE"),
   new(1,1,null,null,false,null,null,null,null,null)};
  var r=ValveShadowScore.Score(rows);
  Assert.Equal((1,0,1,1),(r.Strict.Instants,r.Strict.Agree,r.Assumed.Instants,r.Assumed.Agree));Assert.Equal(2,r.Rows);Assert.Equal(1,r.Think.Instants);
 }
}
