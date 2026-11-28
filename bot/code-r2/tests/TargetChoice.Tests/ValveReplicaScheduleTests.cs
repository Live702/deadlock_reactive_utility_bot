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
  var s=new ValveScheduler(Ladder(R("attack",ValveSchedule.BotAttackEnemy,f=>f.Attack),R("push",ValveSchedule.BotPushLane,_=>true)),interrupts);
  s.Tick(0,ValveTaskStatus.Running,ValveCondition.None,new(){Attack=enemy});Assert.Equal(ValveSchedule.BotPushLane,s.Current);
  var step=s.Tick(1,ValveTaskStatus.Running,seeEnemy,new(){Attack=true});
  Assert.Equal(ValveScheduleEnd.Interrupted,step.Ended);Assert.Equal(ValveSchedule.BotAttackEnemy,step.Schedule);
  step=s.Tick(2,ValveTaskStatus.Running,seeEnemy,new(){Attack=true});Assert.Equal(ValveScheduleEnd.None,step.Ended); // ATTACK does not list it
 }
 [Fact] public void LadderTakesTheFirstTrueRowAndUnknownRowsFailClosed()
 {
  var l=Ladder(R("retreat",ValveSchedule.BotRetreatWalk,f=>f.HealthPercent is{} hp?hp<20:null),
               R("defend",ValveSchedule.BotDefendBase,f=>f.DefendBase),
               R("push",ValveSchedule.BotPushLane,_=>true));
  var sel=l.Select(new(){HealthPercent=10});Assert.Equal(ValveSchedule.BotRetreatWalk,sel.Schedule);
  sel=l.Select(new(){HealthPercent=90,DefendBase=true});Assert.Equal(ValveSchedule.BotDefendBase,sel.Schedule);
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
}
// Spec 1 (6882 SelectSchedule 0x864390): one test per rule, in order. Each starts from all-neutral facts (falls to the
// fallback), flips ONE rule's input, and checks that rule fires; the "outranks" checks pin the order.
public class ValveSelectScheduleLadderTests
{
 static readonly ValveScheduleLadder L=ValveScheduleLadder.Decoded();
 static readonly ValveRetreatDecision NoRetreat=new(false,ValveSchedule.None,"NoRetreat",100,20);
 static ValveBrainFacts N()=>new(){TestModeConVar=-1,BrainDisabled=false,GameState=4,Alive=true,ReevaluateFlag=false,InFountain=false,HealthPercent=100,
  Retreat=NoRetreat,PendingAbility=false,DefendBase=false,UsingZipline=false,ZiplineFromBase=false,ReturnIdol=false,SupportAlly=false,Attack=false,
  LaneMode=0,LaneGoal=false,RetrieveIdol=false};
 static ValveSelection S(ValveBrainFacts f)=>L.Select(f);
 [Fact] public void Has18EvaluatedRulesInSpecOrderAndTheFallback()
 {
  Assert.Equal(new[]{"01 TestOverride","02 BrainDisabled","03 GameOver","04 NotAlive","05 Reevaluate","07 FountainHeal","08 Retreat","09 PendingAbility",
   "10 DefendBase","11 Riding","12 ZiplineFromBase","13 ReturnIdol","14 SupportAlly","15 Attack","16 DefendObjective","17 RetrieveIdol","18 PushLane"},L.Rows.Select(r=>r.Rule));
  Assert.Equal(ValveSchedule.MoveWithoutGoal,S(N()).Schedule);                                  // 19 fallback
  Assert.Empty(S(N()).UnknownSkipped);
 }
 [Fact] public void R01TestOverride()
 {
  Assert.Equal(ValveSchedule.BotTestSchedule,S(N() with{TestModeConVar=1,BrainDisabled=true}).Schedule);
  Assert.Equal(ValveSchedule.BotTestIdle,S(N() with{TestModeConVar=0}).Schedule);
  Assert.Equal(ValveSchedule.BotTestIdle,S(N() with{TestModeConVar=3}).Schedule);
  Assert.Equal(ValveSchedule.MoveWithoutGoal,S(N() with{TestModeConVar=-1}).Schedule);
 }
 [Fact] public void R02BrainDisabled()=>Assert.Equal(("02 BrainDisabled",ValveSchedule.BotIdle),(S(N() with{BrainDisabled=true,Alive=false}).Rule,S(N() with{BrainDisabled=true}).Schedule));
 [Fact] public void R03GameOverIsState6()
 {Assert.Equal(ValveSchedule.BotIdle,S(N() with{GameState=6,Alive=false}).Schedule);Assert.Equal("03 GameOver",S(N() with{GameState=6,Alive=false}).Rule);Assert.Equal(ValveSchedule.MoveWithoutGoal,S(N() with{GameState=5}).Schedule);}
 [Fact] public void R04NotAlive()=>Assert.Equal(("04 NotAlive",ValveSchedule.BotIdle),(S(N() with{Alive=false,ReevaluateFlag=true}).Rule,S(N() with{Alive=false}).Schedule));
 [Fact] public void R05Reevaluate()=>Assert.Equal(("05 Reevaluate",ValveSchedule.WaitForReevaluate),(S(N() with{ReevaluateFlag=true,InFountain=true,HealthPercent=10}).Rule,S(N() with{ReevaluateFlag=true}).Schedule));
 [Fact] public void R07FountainHealBelow90OutranksRetreat()
 {
  var low=new ValveRetreatDecision(true,ValveSchedule.BotRetreatWalk,"BelowThreshold",10,20);
  Assert.Equal("07 FountainHeal",S(N() with{InFountain=true,HealthPercent=89.9f,Retreat=low}).Rule);
  Assert.Equal(ValveSchedule.MoveWithoutGoal,S(N() with{InFountain=true,HealthPercent=90}).Schedule);       // 90 is not < 90
  Assert.Equal(ValveSchedule.MoveWithoutGoal,S(N() with{InFountain=false,HealthPercent=10}).Schedule);
 }
 [Fact] public void R08RetreatTakesItsScheduleAndSetsTheLatch()
 {
  var walk=new ValveRetreatDecision(true,ValveSchedule.BotRetreatWalk,"BelowThreshold",10,20);
  var sel=S(N() with{Retreat=walk,PendingAbility=true});Assert.Equal(ValveSchedule.BotRetreatWalk,sel.Schedule);Assert.Equal(ValveLatch.Set,sel.Latch);
  Assert.Equal(ValveSchedule.BotIdle,S(N() with{Retreat=walk with{Schedule=ValveSchedule.BotIdle}}).Schedule); // home
 }
 [Fact] public void R09PendingAbility()=>Assert.Equal(("09 PendingAbility",ValveSchedule.BotUseAbility),(S(N() with{PendingAbility=true,DefendBase=true}).Rule,S(N() with{PendingAbility=true}).Schedule));
 [Fact] public void R10DefendBaseOutranksAttackAndPush()=>Assert.Equal(ValveSchedule.BotDefendBase,S(N() with{DefendBase=true,UsingZipline=true,Attack=true,LaneGoal=true}).Schedule);
 [Fact] public void R11Riding()=>Assert.Equal(("11 Riding",ValveSchedule.BotZiplining),(S(N() with{UsingZipline=true,ZiplineFromBase=true}).Rule,S(N() with{UsingZipline=true}).Schedule));
 [Fact] public void R12ZiplineFromBaseClearsTheLatch()
 {var sel=S(N() with{ZiplineFromBase=true,ReturnIdol=true});Assert.Equal(ValveSchedule.BotUseZiplineFromBase,sel.Schedule);Assert.Equal(ValveLatch.Cleared,sel.Latch);}
 [Fact] public void R13ReturnIdol()=>Assert.Equal(("13 ReturnIdol",ValveSchedule.BotReturnIdol),(S(N() with{ReturnIdol=true,SupportAlly=true}).Rule,S(N() with{ReturnIdol=true}).Schedule));
 [Fact] public void R14SupportAlly()=>Assert.Equal(("14 SupportAlly",ValveSchedule.BotTakeoverSupportAlly),(S(N() with{SupportAlly=true,Attack=true}).Rule,S(N() with{SupportAlly=true}).Schedule));
 [Fact] public void R15AttackIsReachedOnlyWhenNothingAboveFires()
 {
  Assert.Equal(ValveSchedule.BotAttackEnemy,S(N() with{Attack=true,LaneMode=2,LaneGoal=true}).Schedule);
  var walk=new ValveRetreatDecision(true,ValveSchedule.BotRetreatWalk,"BelowThreshold",10,20);
  Assert.Equal(ValveSchedule.BotRetreatWalk,S(N() with{Attack=true,Retreat=walk}).Schedule); // no fight-or-flight weighing
 }
 [Fact] public void R16DefendObjectiveOnlyInLaneMode2()
 {
  Assert.Equal(ValveSchedule.BotDefendObjective,S(N() with{LaneMode=2,LaneGoal=true,RetrieveIdol=true}).Schedule);
  Assert.Equal(ValveSchedule.BotPushLane,S(N() with{LaneMode=1,LaneGoal=true}).Schedule);
 }
 [Fact] public void R17RetrieveIdolOutranksPush()=>Assert.Equal(ValveSchedule.BotRetrieveIdol,S(N() with{RetrieveIdol=true,LaneGoal=true}).Schedule);
 [Fact] public void R18PushLaneIsTheDefaultWithALaneGoal()=>Assert.Equal(("18 PushLane",ValveSchedule.BotPushLane),(S(N() with{LaneGoal=true}).Rule,S(N() with{LaneGoal=true}).Schedule));
 [Fact] public void R19FallbackMovesWithoutGoal()=>Assert.Equal(("Fallback",ValveSchedule.MoveWithoutGoal),(S(N()).Rule,S(N()).Schedule));
 [Fact] public void UnknownInputsFailClosedAndAreReported()
 {
  var sel=S(N() with{DefendBase=null,LaneGoal=true});
  Assert.Equal(ValveSchedule.BotPushLane,sel.Schedule);Assert.Contains("10 DefendBase",sel.UnknownSkipped);
  Assert.Equal(ValveSchedule.MoveWithoutGoal,S(new ValveBrainFacts()).Schedule);               // nothing known: never a guessed rule
 }
 [Fact] public void SchedulerAppliesTheRetreatLatchFromTheLadder()
 {
  var walk=new ValveRetreatDecision(true,ValveSchedule.BotRetreatWalk,"BelowThreshold",10,20);
  var s=new ValveScheduler(L);s.Tick(0,ValveTaskStatus.Running,ValveCondition.None,N() with{Retreat=walk});Assert.True(s.RetreatLatch);
  s.Tick(1,ValveTaskStatus.Failed,ValveCondition.None,N());s.Tick(2,ValveTaskStatus.Running,ValveCondition.None,N() with{ZiplineFromBase=true});Assert.False(s.RetreatLatch);
 }
}
// Spec 2 (6882 ShouldRetreat 0x8075a0, RetreatChooser 0x81dc60): one test per behaviour.
public class ValveRetreatTests
{
 static readonly ValveDifficulty D=new();
 static ValveRetreatInput I(float hp,ValveLaneFlag f=ValveLaneFlag.Set,bool hold=false,double start=double.NaN,double? len=null,double now=10,float home=5000,bool cap=false,bool node=false,bool reach=false)
  =>new(hp,100,f,hold,start,len,now,home,cap,node,reach);
 [Fact] public void DefaultsAre20And15()=>Assert.Equal((20,15),(D.LowHealth,D.LowHealthPushed));
 [Fact] public void ThresholdByLaneFlag()
 {
  Assert.Equal(20,ValveRetreat.Threshold(D,ValveLaneFlag.Set));Assert.Equal(15,ValveRetreat.Threshold(D,ValveLaneFlag.Clear));
  Assert.Equal(15,ValveRetreat.Threshold(D,ValveLaneFlag.EntryMissing));Assert.Equal(20,ValveRetreat.Threshold(D,ValveLaneFlag.NotModeled)); // n8's replica note
 }
 [Fact] public void StrictBelowThreshold()
 {
  Assert.True(ValveRetreat.Decide(D,I(19.99f)).Retreat);Assert.False(ValveRetreat.Decide(D,I(20)).Retreat);    // strict <
  Assert.True(ValveRetreat.Decide(D,I(14.9f,ValveLaneFlag.Clear)).Retreat);Assert.False(ValveRetreat.Decide(D,I(16,ValveLaneFlag.Clear)).Retreat);
  Assert.False(ValveRetreat.Decide(D,I(25)).Retreat);                                                        // not our 30%
 }
 [Fact] public void MinimumHoldKeepsRetreatingAboveTheThresholdOnlyInsideTheHold()
 {
  Assert.True(ValveRetreat.Decide(D,I(50,hold:true,start:8,len:5,now:12)).Retreat);                          // 12 < 8 + 5
  Assert.Equal("MinimumHold",ValveRetreat.Decide(D,I(50,hold:true,start:8,len:5,now:12)).Reason);
  Assert.False(ValveRetreat.Decide(D,I(50,hold:true,start:8,len:5,now:13)).Retreat);                         // hold over: no latch to full HP
  Assert.False(ValveRetreat.Decide(D,I(50,hold:true,start:8,len:null,now:9)).Retreat);                       // hold length Unknown: no hold
 }
 [Fact] public void HomeWithin250IsIdle()
 {
  Assert.Equal(ValveSchedule.BotIdle,ValveRetreat.Decide(D,I(10,home:249)).Schedule);
  Assert.Equal(ValveSchedule.BotRetreatWalk,ValveRetreat.Decide(D,I(10,home:250)).Schedule);                 // < 250, strict
 }
 [Fact] public void ZiplineUpgradeNeedsCapabilityNodeAndReachability()
 {
  Assert.Equal(ValveSchedule.BotRetreatZipline,ValveRetreat.Decide(D,I(10,cap:true,node:true,reach:true)).Schedule);
  Assert.Equal(ValveSchedule.BotRetreatWalk,ValveRetreat.Decide(D,I(10,cap:false,node:true,reach:true)).Schedule);
  Assert.Equal(ValveSchedule.BotRetreatWalk,ValveRetreat.Decide(D,I(10,cap:true,node:false,reach:true)).Schedule);
  Assert.Equal(ValveSchedule.BotRetreatWalk,ValveRetreat.Decide(D,I(10,cap:true,node:true,reach:false)).Schedule);
 }
}
