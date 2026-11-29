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
 [Fact] public void ThereIsNoTimedReselection()
 {
  var s=new ValveScheduler(Ladder(R("push",ValveSchedule.BotPushLane,_=>true)));s.Tick(0,ValveTaskStatus.Running,ValveCondition.None,Facts);
  Assert.Equal(ValveScheduleEnd.None,s.Tick(1e6,ValveTaskStatus.Running,ValveCondition.None,Facts).Ended);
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
  Assert.Equal(new[]{"01 TestOverride","02 BrainDisabled","03 PreGameWait","04 NotAlive","05 Reevaluate","07 FountainHeal","08 Retreat","09 PendingAbility",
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
 {Assert.Equal(ValveSchedule.BotIdle,S(N() with{GameState=6,Alive=false}).Schedule);Assert.Equal("03 PreGameWait",S(N() with{GameState=6,Alive=false}).Rule);Assert.Equal(ValveSchedule.MoveWithoutGoal,S(N() with{GameState=5}).Schedule);}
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
// Spec 2 (6882 ShouldRetreat 0x8075a0, RetreatChooser 0x81dc60; corrected 13:02: no hold): one test per behaviour.
public class ValveRetreatTests
{
 static readonly ValveDifficulty D=ValveDifficulty.Medium;
 static ValveRetreatInput I(float hp,ValveLaneFlag f=ValveLaneFlag.Set,float home=5000,bool cap=false,bool node=false,bool reach=false)=>new(hp,100,f,home,cap,node,reach);
 [Fact] public void DefaultsAre20And15()=>Assert.Equal((20f,15f),(D.LowHealth,D.LowHealthPushed));
 [Fact] public void ThresholdByLaneFlag()
 {
  Assert.Equal(20,ValveRetreat.Threshold(D,ValveLaneFlag.Set));Assert.Equal(15,ValveRetreat.Threshold(D,ValveLaneFlag.Clear));
  Assert.Equal(15,ValveRetreat.Threshold(D,ValveLaneFlag.EntryMissing));Assert.Equal(20,ValveRetreat.Threshold(D,ValveLaneFlag.NotModeled));
 }
 [Fact] public void StrictBelowThreshold()
 {
  Assert.True(ValveRetreat.Decide(D,I(19.99f)).Retreat);Assert.False(ValveRetreat.Decide(D,I(20)).Retreat);
  Assert.True(ValveRetreat.Decide(D,I(14.9f,ValveLaneFlag.Clear)).Retreat);Assert.False(ValveRetreat.Decide(D,I(16,ValveLaneFlag.Clear)).Retreat);
  Assert.False(ValveRetreat.Decide(D,I(25)).Retreat);                                   // not our 30%
 }
 [Fact] public void NoHoldAndNoLatchTheRetreatEndsTheMomentHpIsBackAtTheThreshold()
 {Assert.True(ValveRetreat.Decide(D,I(19)).Retreat);Assert.False(ValveRetreat.Decide(D,I(21)).Retreat);}
 [Fact] public void TakeoverWindowIsAnUnknownRowNeverTrueForOurBots()
 {
  Assert.False(ValveRetreat.Decide(D,I(50)).Retreat);                                                  // null: never taken
  Assert.False(ValveRetreat.Decide(D,I(50) with{TakeoverInWindow=false}).Retreat);
  Assert.Equal("TakeoverWindow",ValveRetreat.Decide(D,I(50) with{TakeoverInWindow=true}).Reason);      // Valve's takeover bots only
 }
 [Fact] public void HomeWithin250IsIdle()
 {Assert.Equal(ValveSchedule.BotIdle,ValveRetreat.Decide(D,I(10,home:249)).Schedule);Assert.Equal(ValveSchedule.BotRetreatWalk,ValveRetreat.Decide(D,I(10,home:250)).Schedule);}
 [Fact] public void ZiplineUpgradeNeedsCapabilityNodeAndReachability()
 {
  Assert.Equal(ValveSchedule.BotRetreatZipline,ValveRetreat.Decide(D,I(10,cap:true,node:true,reach:true)).Schedule);
  Assert.Equal(ValveSchedule.BotRetreatWalk,ValveRetreat.Decide(D,I(10,cap:false,node:true,reach:true)).Schedule);
  Assert.Equal(ValveSchedule.BotRetreatWalk,ValveRetreat.Decide(D,I(10,cap:true,node:false,reach:true)).Schedule);
  Assert.Equal(ValveSchedule.BotRetreatWalk,ValveRetreat.Decide(D,I(10,cap:true,node:true,reach:false)).Schedule);
 }
}

// Spec 5 (6882 UnderFire 0x807b30, AttackPosition 0x827aa0) and spec 4 rules 10 / 15: one test per branch.
public class ValveEngageTests
{
 sealed class Fixed(float v):IValveRandom{public float Float(float lo,float hi)=>Math.Clamp(v,lo,hi);public int Int(int lo,int hi)=>lo;}
 static readonly ValveDifficulty D=ValveDifficulty.Medium;
 static readonly System.Numerics.Vector3 Stand=new(-1,-1,-1);
 static System.Numerics.Vector3 V(float x,float y)=>new(x,y,0);
 static ValveEngageInput E(int cls=0,bool? npc=true,System.Numerics.Vector3? dir=null,bool uf=false,ValveTower[]? towers=null,float? range=500)
  =>new(V(0,0),V(1000,0),cls,npc,dir??V(1,0),uf,towers??[],range);
 static ValveEngageResult A(ValveEngageInput x,float r=0)=>ValveAttackPosition.Decide(D,x,new Fixed(r),()=>Stand,p=>p);
 // UnderFire
 [Fact] public void UnderFireRecentDamageOver10PercentOfCurrentHealth()
 {Assert.True(ValveUnderFire.Test(51,[],500));Assert.False(ValveUnderFire.Test(50,[],500));}
 [Fact] public void UnderFireHeavyClassMemoryOver5Percent()
 {
  Assert.True(ValveUnderFire.Test(0,[new(5,20),new(29,6)],500));   // 26/500 = 5.2%
  Assert.False(ValveUnderFire.Test(0,[new(5,25)],500));             // exactly 5%: not > 5
  Assert.False(ValveUnderFire.Test(0,[new(1,400)],500));            // hero / trooper class is not in {5,29,31}
 }
 // AttackPosition special targets
 [Fact] public void Class8MidbossOnlyWhenFightMidboss()
 {
  Assert.Equal("Class8Midboss",ValveAttackPosition.Decide(D with{FightMidboss=true},E(8),new Fixed(300),()=>Stand,p=>p).Branch);
  Assert.Equal(V(1256,256),ValveAttackPosition.Decide(D with{FightMidboss=true},E(8),new Fixed(300),()=>Stand,p=>p).Point); // clamped to +/-256
  Assert.Equal("Engage",A(E(8)).Branch);                            // Medium: fight_midboss false -> general case
 }
 [Fact] public void Class28Jitter128()=>Assert.Equal(("Class28",V(1128,128)),(A(E(28),999).Branch,A(E(28),999).Point));
 [Fact] public void Class31Jitter512()=>Assert.Equal(("Class31",V(1512,512)),(A(E(31),999).Branch,A(E(31),999).Point));
 // General case
 [Fact] public void DropBackUnderFire()=>Assert.Equal(("DropUnderFire",Stand),(A(E(uf:true)).Branch,A(E(uf:true)).Point));
 [Fact] public void DropBackInsideScaledTowerRange()
 {
  Assert.Equal("DropTowerRange",A(E(towers:[new(V(300,0),400)])).Branch);
  Assert.Equal("Engage",A(E(towers:[new(V(500,0),400)])).Branch);                                     // 500 >= 400
  Assert.Equal("DropTowerRange",ValveAttackPosition.Decide(D with{SafetyDistanceAwayFromTowerRange=1.5f},E(towers:[new(V(500,0),400)]),new Fixed(0),()=>Stand,p=>p).Branch);
 }
 [Fact] public void DropBackWhenTargetFailsNpcTestOrItIsUnknown()
 {Assert.Equal("DropNpcTest",A(E(npc:false)).Branch);Assert.Equal("DropNpcTestUnknown",A(E(npc:null)).Branch);}
 [Fact] public void DropBackWhenThreatDirectionUnknown()=>Assert.Equal("DropThreatDirectionUnknown",A(E(dir:V(0,0))).Branch);
 [Fact] public void EngageAtWeaponRangeAlongD()=>Assert.Equal(("Engage",V(500,0)),(A(E()).Branch,A(E()).Point)); // E - d x R
 [Fact] public void EngageLateralOffsetIsPlusMinus200OnThePerpendicular()
 {Assert.Equal(V(500,-200),A(E(),999).Point);Assert.Equal(V(500,200),A(E(),-999).Point);}
 [Fact] public void EngageWithoutWeaponTakesASmallStep()=>Assert.Equal(("EngageNoWeapon",V(.9f,0)),(A(E(range:null)).Branch,A(E(range:null)).Point));
 [Fact] public void EngagePassesThroughSafeSpot()=>Assert.Equal(V(7,7),ValveAttackPosition.Decide(D,E(),new Fixed(0),()=>Stand,_=>V(7,7)).Point);
 // Rule 10 DEFEND_BASE
 [Fact] public void DefendBaseFairCountsOnlyTeamSeenUnitsWithin2000()
 {
  var b=V(0,0);
  var r=ValveDefendBase.Test(b,[new(V(1500,0),true,true),new(V(900,0),true,false),new(V(500,0),false,true)]);
  Assert.True(r.Fires);Assert.Equal(V(1500,0),r.Target!.Value.Position);Assert.Equal(1,r.UnseenIgnored);   // unseen 900 ignored, dead ignored
  Assert.False(ValveDefendBase.Test(b,[new(V(2000,0),true,true)]).Fires);                                   // strict < 2000
  Assert.False(ValveDefendBase.Test(b,[new(V(900,0),true,null)]).Fires);                                     // sight Unknown: not counted
  Assert.Equal(V(900,0),ValveDefendBase.Test(b,[new(V(1500,0),true,true),new(V(900,0),true,false)],valveOmniscient:true).Target!.Value.Position); // Valve's omniscient read
 }
 // Rule 15 ATTACK gate
 static ValveAttackGateInput G(System.Numerics.Vector3 e,System.Numerics.Vector3? front,bool player=true,bool? npc=true,bool? phase=false,bool? hostile=true,bool alive=true)
  =>new(true,alive,player,npc,phase,hostile,e,V(0,0),front){Priority=1}; // gate logic beyond the dead Priority check
 [Fact] public void Rule15IsDeadOn6882PriorityIsAlwaysZero()
 {
  Assert.Equal(false,ValveAttackGate.Test(G(V(100,0),null) with{Priority=0}));
  Assert.Equal(false,ValveAttackGate.Test(new(true,true,true,true,false,true,V(100,0),V(0,0),null)));          // the default is the decoded 0
  Assert.Equal("PriorityZeroDead",ValveObjectives.AttackGate(new(new ValveUnit(1,V(100,0),true),true,true,false,1,default,null,null)).Reason);
 }
 [Fact] public void AttackGateLeashesToTheWaveFront()
 {
  Assert.Equal(true,ValveAttackGate.Test(G(V(3000,0),V(2000,0))));                                         // within 1200 of front
  Assert.Equal(false,ValveAttackGate.Test(G(V(3300,0),V(2000,0))));                                        // 1300 past the front, enemy side
  Assert.Equal(true,ValveAttackGate.Test(G(V(500,0),V(2000,0))));                                          // our side of the front
  Assert.Equal(true,ValveAttackGate.Test(G(V(9000,0),null)));                                              // no front: no leash
 }
 [Fact] public void AttackGateValidityTestsFailClosed()
 {
  Assert.Equal(false,ValveAttackGate.Test(G(V(100,0),null,alive:false)));
  Assert.Null(ValveAttackGate.Test(G(V(100,0),null,player:false,npc:null)));
  Assert.Equal(false,ValveAttackGate.Test(G(V(100,0),null,player:false,npc:false)));
  Assert.Equal(true,ValveAttackGate.Test(G(V(100,0),null,player:true,npc:null)));                          // NPC test only for non-players
  Assert.Null(ValveAttackGate.Test(G(V(100,0),null,phase:null)));Assert.Equal(false,ValveAttackGate.Test(G(V(100,0),null,phase:true)));
  Assert.Null(ValveAttackGate.Test(G(V(100,0),null,hostile:null)));Assert.Equal(false,ValveAttackGate.Test(G(V(100,0),null,hostile:false)));
 }
 [Fact] public void FairInfoTagsCoverEveryInputAndFlagValvesOmniscientDefendBase()
 {
  Assert.Contains(ValveFairInfo.Tags,t=>t.Input.StartsWith("DefendBase")&&t.Valve==ValveInfo.Omniscient&&t.Replica==ValveInfo.TeamSight);
  Assert.DoesNotContain(ValveFairInfo.Tags,t=>t.Replica==ValveInfo.Omniscient);
 }
}

// Element 2 (n8 13:29, re-selection cadence): event-driven re-selection only, per-schedule interrupt sets as DATA, and
// Valve's mid-leg commitment (n2 13:31 / 13:37).
public class ValveReselectionTests
{
 const ValveCondition Rv=ValveCondition.Reevaluate;
 // The decoded interrupt sets (loader 0x832d00), as the spec tables them. n4's ValveSchedules.Interrupts must equal this.
 internal static readonly Dictionary<ValveSchedule,ValveCondition> Spec=new()
 {
  [ValveSchedule.BotIdle]=Rv,[ValveSchedule.BotAttackEnemy]=Rv,[ValveSchedule.BotUseAbility]=Rv,[ValveSchedule.BotUseZiplineFromBase]=Rv,
  [ValveSchedule.BotZiplining]=Rv,[ValveSchedule.BotRetreatZipline]=Rv,[ValveSchedule.BotPushLane]=Rv,[ValveSchedule.BotTakeoverSupportAlly]=Rv,
  [ValveSchedule.BotDefendBase]=Rv|ValveCondition.ObjectiveLost,[ValveSchedule.BotDefendObjective]=Rv|ValveCondition.ObjectiveLost,
  [ValveSchedule.BotRetreatWalk]=Rv|ValveCondition.ZiplineUsable,
  [ValveSchedule.BotRetrieveIdol]=Rv|ValveCondition.ObjectiveLost|ValveCondition.HoldingIdol,
  [ValveSchedule.BotReturnIdol]=Rv|ValveCondition.HealthCritical,
  [ValveSchedule.WaitForReevaluate]=ValveCondition.None,[ValveSchedule.MoveWithoutGoal]=ValveCondition.None,
  [ValveSchedule.BotTestSchedule]=Rv|ValveCondition.OutOfAmmo,[ValveSchedule.BotTestIdle]=Rv|ValveCondition.ObjectiveLost,
 };
 static readonly ValveDifficulty D=ValveDifficulty.Medium;
 static ValveBrainFacts F(float hp=100,bool pending=false,bool zipReady=false,bool retrieve=false,bool holding=false,bool reevaluateFlag=false)
  =>new(){TestModeConVar=-1,BrainDisabled=false,GameState=4,Alive=true,ReevaluateFlag=reevaluateFlag,InFountain=false,HealthPercent=hp,
   Retreat=ValveRetreat.Decide(D,new(hp,100,ValveLaneFlag.NotModeled,5000,zipReady,zipReady,zipReady)),PendingAbility=pending,DefendBase=false,UsingZipline=false,
   ZiplineFromBase=false,ReturnIdol=holding,SupportAlly=false,Attack=false,LaneMode=0,LaneGoal=true,RetrieveIdol=retrieve};
 static ValveScheduler New(){var s=new ValveScheduler(ValveScheduleLadder.Decoded(),Spec);return s;}
 static ValveSchedulerStep T(ValveScheduler s,double now,ValveTaskStatus st,ValveCondition c,ValveBrainFacts f)=>s.Tick(now,st,c,f);
 [Fact] public void CompletionOfTheLastTaskReselects()
 {
  var s=New();Assert.Equal(ValveSchedule.BotPushLane,T(s,0,ValveTaskStatus.Running,0,F()).Schedule);
  var a=T(s,1,ValveTaskStatus.Complete,0,F());Assert.Equal((ValveScheduleEnd.None,1),(a.Ended,a.TaskIndex));       // GET_PATH done -> WAIT_FOR_MOVEMENT
  Assert.Equal(ValveScheduleEnd.Completed,T(s,2,ValveTaskStatus.Complete,0,F()).Ended);                       // arrival -> re-select
 }
 [Fact] public void TaskFailureGoesToFailThenReselects()
 {
  var s=New();T(s,0,ValveTaskStatus.Running,0,F());
  var a=T(s,1,ValveTaskStatus.Failed,0,F());Assert.Equal((ValveScheduleEnd.Failed,ValveSchedule.Fail),(a.Ended,a.Schedule));
  Assert.Equal(ValveSchedule.BotPushLane,T(s,2,ValveTaskStatus.Running,0,F()).Schedule);
 }
 [Fact] public void ReevaluateInterruptsAPushLegAndTheAbilityRuleRuns()
 {
  var s=New();T(s,0,ValveTaskStatus.Running,0,F());
  var a=T(s,1,ValveTaskStatus.Running,Rv,F(pending:true));
  Assert.Equal((ValveScheduleEnd.Interrupted,ValveSchedule.BotUseAbility),(a.Ended,a.Schedule));
 }
 [Fact] public void ZiplineUsableInterruptsOnlyAWalkingRetreatAndUpgradesIt()
 {
  var s=New();Assert.Equal(ValveSchedule.BotRetreatWalk,T(s,0,ValveTaskStatus.Running,0,F(hp:10)).Schedule);
  var a=T(s,1,ValveTaskStatus.Running,ValveCondition.ZiplineUsable,F(hp:10,zipReady:true));
  Assert.Equal((ValveScheduleEnd.Interrupted,ValveSchedule.BotRetreatZipline),(a.Ended,a.Schedule));
  var p=New();T(p,0,ValveTaskStatus.Running,0,F());
  Assert.Equal(ValveScheduleEnd.None,T(p,1,ValveTaskStatus.Running,ValveCondition.ZiplineUsable,F()).Ended);   // not in PUSH_LANE's set
 }
 [Fact] public void HoldingIdolInterruptsRetrieveIdolAndTheLadderReturnsIt()
 {
  var s=New();Assert.Equal(ValveSchedule.BotRetrieveIdol,T(s,0,ValveTaskStatus.Running,0,F(retrieve:true)).Schedule);
  var a=T(s,1,ValveTaskStatus.Running,ValveCondition.HoldingIdol,F(holding:true));
  Assert.Equal((ValveScheduleEnd.Interrupted,ValveSchedule.BotReturnIdol),(a.Ended,a.Schedule));
 }
 [Fact] public void MidLegCommitmentAPushLegRunsToArrivalAndAnHpDropDoesNotRetreatUntilItEnds()
 {
  var s=New();T(s,0,ValveTaskStatus.Running,0,F());T(s,1,ValveTaskStatus.Complete,0,F());                     // walking the leg
  for(int t=2;t<200;t++)
  {var r=T(s,t,ValveTaskStatus.Running,0,F(hp:5));Assert.Equal((ValveScheduleEnd.None,ValveSchedule.BotPushLane),(r.Ended,r.Schedule));}
  var end=T(s,200,ValveTaskStatus.Complete,0,F(hp:5));                                                         // arrival
  Assert.Equal((ValveScheduleEnd.Completed,ValveSchedule.BotRetreatWalk),(end.Ended,end.Schedule));
 }
 [Fact] public void MidLegLowHpRetreatsAsSoonAsReevaluateFires()
 {
  var s=New();T(s,0,ValveTaskStatus.Running,0,F());
  Assert.Equal(ValveScheduleEnd.None,T(s,1,ValveTaskStatus.Running,0,F(hp:5)).Ended);
  Assert.Equal(ValveSchedule.BotRetreatWalk,T(s,2,ValveTaskStatus.Running,Rv,F(hp:5)).Schedule);               // retreat (8) outranks ability (9)
 }
 [Fact] public void UninterruptibleSchedulesIgnoreEveryCondition()
 {
  var s=New();var f=F() with{LaneGoal=false};Assert.Equal(ValveSchedule.MoveWithoutGoal,T(s,0,ValveTaskStatus.Running,0,f).Schedule);
  Assert.Equal(ValveScheduleEnd.None,T(s,1,ValveTaskStatus.Running,(ValveCondition)127,f).Ended);
 }
 [Fact] public void ReevaluateIsDeferredWhileGroundOrAirDashingAndConsumedOnceRaised()
 {
  Assert.Equal(ValveCondition.None,ValveConditions.Gather(new(true,true,false,null,null,null),out bool c1));Assert.False(c1);
  Assert.Equal(ValveCondition.None,ValveConditions.Gather(new(true,false,true,null,null,null),out bool c2));Assert.False(c2);
  Assert.Equal(Rv,ValveConditions.Gather(new(true,false,false,null,null,null),out bool c3));Assert.True(c3);
  Assert.Equal(ValveCondition.None,ValveConditions.Gather(new(false,false,false,null,null,null),out bool c4));Assert.False(c4);
 }
 [Fact] public void AFlagStillPendingWhenTheLegEndsSelectsWaitForReevaluate()
 {
  var s=New();T(s,0,ValveTaskStatus.Running,0,F());T(s,1,ValveTaskStatus.Complete,0,F());
  Assert.Equal(ValveSchedule.WaitForReevaluate,T(s,2,ValveTaskStatus.Complete,0,F(reevaluateFlag:true)).Schedule); // rule 5
 }
 [Fact] public void GatherMapsTheOtherConditionsAndNeverRaisesTheThreeWithNoSetter()
 {
  Assert.Equal(ValveCondition.ZiplineUsable|ValveCondition.Silenced|ValveCondition.HoldingIdol,ValveConditions.Gather(new(false,false,false,true,true,true),out _));
  foreach(bool p in new[]{false,true})foreach(bool g in new[]{false,true})foreach(bool a in new[]{false,true})foreach(bool? z in new bool?[]{null,false,true})
   foreach(bool? si in new bool?[]{null,false,true})foreach(bool? h in new bool?[]{null,false,true})
    Assert.Equal(ValveCondition.None,ValveConditions.Gather(new(p,g,a,z,si,h),out _)&(ValveCondition.HealthCritical|ValveCondition.ObjectiveLost|ValveCondition.OutOfAmmo));
 }
 [Fact] public void NoTimerExistsInTheSchedulerOrAnyHost()
 {
  Assert.All(typeof(ValveScheduler).GetConstructors(),c=>Assert.DoesNotContain(c.GetParameters(),p=>p.ParameterType==typeof(double)||p.ParameterType==typeof(float)));
  Assert.DoesNotContain("Reevaluated",Enum.GetNames<ValveScheduleEnd>());
  var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;
  foreach(var dir in new[]{"FirstBot","src"})foreach(var f in Directory.EnumerateFiles(Path.Combine(d!.FullName,dir),"*.cs",SearchOption.AllDirectories))
  {if(f.Contains("/obj/")||f.Contains("/bin/"))continue;var t=File.ReadAllText(f);Assert.DoesNotContain("reevaluateSeconds",t);}
 }
 [Fact] public void EveryScheduleWithATaskListHasAnInterruptEntry()
  =>Assert.All(ValveSchedules.Tasks.Keys.Where(k=>k is not(ValveSchedule.Fail or ValveSchedule.ForcedGo)),k=>Assert.True(Spec.ContainsKey(k),k.ToString()));
}
// n8 18:23: SCHED_BOT_IDLE = TASK_WAIT 2.0 s + COND_BOT_REEVALUATE; Valve re-selects at min(IDLE start + 2 s, the interrupt).
public class ValveIdleWaitTests
{
 static ValveBrainFacts Dead=>new(){TestModeConVar=-1,BrainDisabled=false,GameState=7,Alive=false};
 static ValveBrainFacts AlivePush=>new(){TestModeConVar=-1,BrainDisabled=false,GameState=7,Alive=true,ReevaluateFlag=false,InFountain=false,HealthPercent=100,
  Retreat=new(false,ValveSchedule.None,"NoRetreat",100,20),PendingAbility=false,DefendBase=false,UsingZipline=false,ZiplineFromBase=false,ReturnIdol=false,SupportAlly=false,Attack=false,LaneMode=0,LaneGoal=true,RetrieveIdol=false};
 [Fact] public void IdleHoldsForTwoSecondsThenReselects()
 {
  var s=new ValveScheduler(ValveScheduleLadder.Decoded());
  Assert.Equal(ValveSchedule.BotIdle,s.Tick(10,ValveTaskStatus.Running,0,Dead).Schedule);
  Assert.Equal(ValveScheduleEnd.None,s.Tick(11.9,ValveTaskStatus.Complete,0,AlivePush).Ended);                // the host's status is ignored for TASK_WAIT; respawned, still IDLE
  var r=s.Tick(12.0,ValveTaskStatus.Running,0,AlivePush);
  Assert.Equal((ValveScheduleEnd.Completed,ValveSchedule.BotPushLane,"IdleWait2s"),(r.Ended,r.Schedule,r.Cause));
 }
 [Fact] public void ReevaluateInterruptsIdleEarly()
 {
  var s=new ValveScheduler(ValveScheduleLadder.Decoded());s.Tick(10,ValveTaskStatus.Running,0,Dead);
  var r=s.Tick(10.5,ValveTaskStatus.Running,ValveCondition.Reevaluate,AlivePush);
  Assert.Equal(ValveScheduleEnd.Interrupted,r.Ended);Assert.StartsWith("Interrupt:",r.Cause);Assert.Equal(ValveSchedule.BotPushLane,r.Schedule);
 }
 [Fact] public void EveryReselectionCarriesItsCause()
 {
  var s=new ValveScheduler(ValveScheduleLadder.Decoded());
  Assert.Equal("FirstSelection",s.Tick(0,ValveTaskStatus.Running,0,AlivePush).Cause);
  Assert.Null(s.Tick(1,ValveTaskStatus.Running,0,AlivePush).Cause);
  s.Tick(2,ValveTaskStatus.Complete,0,AlivePush);Assert.Equal("Completed",s.Tick(3,ValveTaskStatus.Complete,0,AlivePush).Cause);
  Assert.Equal("TaskFailed",s.Tick(4,ValveTaskStatus.Failed,0,AlivePush).Cause);
 }
}
// I-10 (n8 18:53): PUSH_LANE = GET_PATH (tolerance 100; completes when the path is built) then WAIT_FOR_MOVEMENT (arrive within 100).
public class ValvePushLaneTaskTests
{
 static readonly System.Numerics.Vector3 G=new(1000,0,0);
 static ValveTaskStatus? S(ValveTask t,float x,bool? built=null)=>ValveTaskSemantics.Status(ValveSchedule.BotPushLane,t,new(G,new(x,0,0),built));
 [Fact] public void GetPathSucceedsAtOnceWithin100ElseOnTheBuild()
 {
  Assert.Equal(ValveTaskStatus.Complete,S(ValveTask.BotGetPathToLocation,950));                 // 50 u: success with no path
  Assert.Equal(ValveTaskStatus.Complete,S(ValveTask.BotGetPathToLocation,0,true));
  Assert.Equal(ValveTaskStatus.Failed,S(ValveTask.BotGetPathToLocation,0,false));
  Assert.Equal(ValveTaskStatus.Running,S(ValveTask.BotGetPathToLocation,0,null));              // build unknown: never a guessed completion
 }
 [Fact] public void WaitForMovementCompletesOnArrivalWithin100()
 {Assert.Equal(ValveTaskStatus.Running,S(ValveTask.WaitForMovement,800));Assert.Equal(ValveTaskStatus.Complete,S(ValveTask.WaitForMovement,901));Assert.Equal(ValveTaskStatus.Running,S(ValveTask.WaitForMovement,900));}
 [Fact] public void OtherSchedulesKeepTheHostsStatus()=>Assert.Null(ValveTaskSemantics.Status(ValveSchedule.BotRetreatWalk,ValveTask.WaitForMovement,new(G,new(990,0,0),true)));
 [Fact] public void TheSchedulerRunsThePushLegToArrivalThenReselects()
 {
  var f=new ValveBrainFacts{TestModeConVar=-1,BrainDisabled=false,GameState=7,Alive=true,ReevaluateFlag=false,InFountain=false,HealthPercent=100,
   Retreat=new(false,ValveSchedule.None,"NoRetreat",100,20),PendingAbility=false,DefendBase=false,UsingZipline=false,ZiplineFromBase=false,ReturnIdol=false,SupportAlly=false,Attack=false,LaneMode=0,LaneGoal=true,RetrieveIdol=false};
  var s=new ValveScheduler(ValveScheduleLadder.Decoded());
  Assert.Equal(ValveSchedule.BotPushLane,s.Tick(0,ValveTaskStatus.Running,0,f).Schedule);
  Assert.Equal(ValveTask.WaitForMovement,s.Tick(1,ValveTaskStatus.Running,0,f,new(G,new(0,0,0),true)).Task);    // path built -> walking
  Assert.Equal(ValveScheduleEnd.None,s.Tick(2,ValveTaskStatus.Complete,0,f,new(G,new(500,0,0),true)).Ended);  // the host says complete; decoded says not arrived
  var r=s.Tick(3,ValveTaskStatus.Running,0,f,new(G,new(950,0,0),true));
  Assert.Equal((ValveScheduleEnd.Completed,"Completed"),(r.Ended,r.Cause));
 }
}
// Rule 17 idol assignment, DERIVED (n8 18:55): per alive idol, the nearest candidate within 4500 u (strict, first wins).
public class ValveIdolAssignmentTests
{
 static System.Numerics.Vector3 V(float x,float y,float z=0)=>new(x,y,z);
 static readonly ValveIdol[] I={new(100,V(0,0),true)};
 [Fact] public void NoAliveIdolIsFalseExactly()
 {Assert.Equal(false,ValveIdolAssignment.IsAssigned([],[new(1,V(10,0),true,true)],1));Assert.Equal(false,ValveIdolAssignment.IsAssigned([new(100,V(0,0),false)],[new(1,V(10,0),true,true)],1));}
 [Fact] public void TheNearestWithin4500GetsIt()
 {
  ValveIdolCandidate[] c=[new(1,V(1000,0),true,true),new(2,V(500,0),true,true)];
  Assert.Equal(true,ValveIdolAssignment.IsAssigned(I,c,2));Assert.Equal(false,ValveIdolAssignment.IsAssigned(I,c,1));
  Assert.Equal(false,ValveIdolAssignment.IsAssigned(I,[new(1,V(4500,0),true,true)],1));                          // strict: 4500 is out
 }
 [Fact] public void TiesGoToTheFirstInListOrder()
  =>Assert.Equal(true,ValveIdolAssignment.IsAssigned(I,[new(1,V(300,0),true,true),new(2,V(-300,0),true,true)],1));
 [Fact] public void A2DVersus3DDisagreementIsUnknown()
 {
  // candidate 1 is nearer in 2-D but far above; candidate 2 is nearer in 3-D: the metric decides, so Unknown.
  ValveIdolCandidate[] c=[new(1,V(100,0,2000),true,true),new(2,V(500,0,0),true,true)];
  Assert.Null(ValveIdolAssignment.IsAssigned(I,c,1));Assert.Null(ValveIdolAssignment.IsAssigned(I,c,2));
 }
 [Fact] public void ANearerNonBotMakesTheCandidateListMatter()
 {
  ValveIdolCandidate[] c=[new(9,V(100,0),true,false),new(1,V(500,0),true,true)];
  Assert.Null(ValveIdolAssignment.IsAssigned(I,c,1));                                                             // bots-only: 1; all players: 9
 }
}
// Rule 13 (n1 19:3x; run 154: 30 re-selections, 12 eligible FAILs): Valve RETURN_IDOL vs replica PUSH_LANE because the return
// sites were unhosted (13 Unknown). Hosting (ValveReturnIdol, n8 I-3): nearest enabled site, ONE projection, no fallback.
public class ValveReturnIdolTests
{
 static System.Numerics.Vector3 V(float x,float y,float z=0)=>new(x,y,z);
 [Fact] public void NotHoldingIsFalseAndUnreadHoldingIsUnknown()
 {Assert.Equal(false,ValveReturnIdol.Decide(false,[],V(0,0),_=>true));Assert.Null(ValveReturnIdol.Decide(null,[],V(0,0),_=>true));}
 [Fact] public void TheNearestEnabledSiteIsProjectedOnceWithNoFallback()
 {
  ValveReturnSite[] s=[new(1,V(100,0),true),new(2,V(500,0),false),new(3,V(900,0),false)];
  System.Numerics.Vector3? asked=null;
  Assert.Equal(true,ValveReturnIdol.Decide(true,s,V(0,0),p=>{asked=p;return true;}));Assert.Equal(V(500,0,32),asked);   // disabled 1 skipped; z + 32
  Assert.Equal(false,ValveReturnIdol.Decide(true,s,V(0,0),p=>p.X<600?false:true));                                    // nearest fails: FALSE, site 3 never tried
  Assert.Equal(false,ValveReturnIdol.Decide(true,[new(1,V(5,0),true)],V(0,0),_=>true));                                  // no enabled site
 }
 [Fact] public void MetricDisagreementOrAnUnreadNearerFlagIsUnknown()
 {
  Assert.Null(ValveReturnIdol.Decide(true,[new(1,V(100,0,3000),false),new(2,V(500,0),false)],V(0,0),_=>true));          // 2-D picks 1, 3-D picks 2
  Assert.Null(ValveReturnIdol.Decide(true,[new(1,V(100,0),null),new(2,V(500,0),false)],V(0,0),_=>true));
 }
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 // REPLAY of run 154's 30 rows: the logged replicaFacts (rules 1-12 decided false, 13 and 17 Unknown) with rule 13 hosted
 // TRUE (holding + a reachable nearest site) -> RETURN_IDOL on every row, as Valve chose.
 [Fact] public void Run154RowsPickReturnIdolOnceRule13IsHosted()
 {
  var lines=File.ReadAllLines(Path.Combine(Root().FullName,"tests","TargetChoice.Tests","Fixtures","run154-rule13-returnidol-facts.jsonl"));
  Assert.Equal(30,lines.Length);
  var opts=new System.Text.Json.JsonSerializerOptions{PropertyNameCaseInsensitive=true};
  foreach(var l in lines)
  {
   var o=System.Text.Json.JsonDocument.Parse(l).RootElement;
   var f=System.Text.Json.JsonSerializer.Deserialize<ValveBrainFacts>(o.GetProperty("facts").GetRawText(),opts)!;
   Assert.Equal(ValveSchedule.BotPushLane,ValveScheduleLadder.Decoded().Select(f).Schedule);                       // the logged pick, reproduced
   var s=ValveScheduleLadder.Decoded().Select(f with{ReturnIdol=true});
   Assert.Equal((ValveSchedule.BotReturnIdol,"13 ReturnIdol"),(s.Schedule,s.Rule));
  }
 }
}
// Rule 12 ZIPLINE_FROM_BASE hosted (n8 18:19; gate EXACT n8 19:34).
public class ValveZipFromBaseTests
{
 static System.Numerics.Vector3 V(float x,float y,float z=0)=>new(x,y,z);
 [Fact] public void ItIsAThreeValuedAndOfTheFiveConditions()
 {
  Assert.Equal(true,ValveZipFromBase.Decide(true,false,true,true,true));
  Assert.Equal(false,ValveZipFromBase.Decide(false,null,null,null,null));   // outside the base: decided even with F Unknown
  Assert.Null(ValveZipFromBase.Decide(true,null,true,true,true));            // F Unknown in the base
  Assert.Equal(false,ValveZipFromBase.Decide(true,true,true,true,true));     // F set
  Assert.Equal(false,ValveZipFromBase.Decide(true,false,true,false,null));   // no node
  Assert.Equal(false,ValveZipFromBase.Decide(true,false,true,true,false));   // projection fails
 }
 [Fact] public void ALiveEnemyWithin30mBlocks2DWithTheDecodedConversion()
 {
  Assert.Equal(30/0.0254f,ValveZipFromBase.EnemyClearUnits);                             // 0x3d75e0 = x / 0.0254 (n8 19:43)
  Assert.Equal(1181.1f,ValveZipFromBase.EnemyClearUnits!.Value,1);
  Assert.Equal(true,ValveZipFromBase.EnemyClear(false,false,null,V(0,0)));
  Assert.Equal(true,ValveZipFromBase.EnemyClear(true,false,V(10,0),V(0,0)));             // dead enemy ignored
  Assert.Equal(false,ValveZipFromBase.EnemyClear(true,true,V(1181,0,5000),V(0,0)));       // 2-D
  Assert.Equal(true,ValveZipFromBase.EnemyClear(true,true,V(1181.2f,0),V(0,0)));
  Assert.Null(ValveZipFromBase.EnemyClear(true,true,null,V(0,0)));
 }
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 [Fact] public void TheObserverAndTheHostedThinkWireRule12()
 {
  var o=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeBrainObserver.cs"));
  foreach(var f in new[]{"(EModifierState)54","InFriendlyBase=cl.InFriendlyBase","ZipFromBaseNodeFound=zf.NodeFound","new System.Numerics.Vector3(zbn.Position.X,zbn.Position.Y,cu.Position.Z)"})Assert.Contains(f,o);
  var h=File.ReadAllText(Path.Combine(Root().FullName,"src","Utility","ValveReplica","ValveHostedThink.cs"));
  Assert.Contains("ValveZipFromBase.Decide(obs.InFriendlyBase,hv.Value.FlagF,",h);
 }
}
// Rule 17 (n8 19:41): ONE nearest (player, idol) pair per team, all living team players, 3-D < 4500 strict; persistent map.
public class ValveIdolMapTests
{
 static System.Numerics.Vector3 V(float x,float y,float z=0)=>new(x,y,z);
 static ValveIdol I(uint id,float x)=>new(id,V(x,0),true);
 [Fact] public void OnePairPerTeamOverAllPlayersIn3D()
 {
  ValveIdolPlayer[] p=[new(0,10,2,true,V(1000,0)),new(1,11,2,true,V(500,0)),new(2,12,3,true,V(100,0)),new(3,13,2,false,V(1,0))];
  Assert.Equal((11u,1u),ValveIdolPass.Nearest(2,p,[I(1,0),I(2,4000)]));        // nearest pair only; the dead slot ignored
  Assert.Equal((12u,1u),ValveIdolPass.Nearest(3,p,[I(1,0)]));                    // team-own players only
  Assert.Null(ValveIdolPass.Nearest(2,[new(0,10,2,true,V(0,0,4500))],[I(1,0)])); // 3-D, strict 4500
  Assert.Equal((10u,1u),ValveIdolPass.Nearest(2,[new(1,11,2,true,V(-5,0)),new(0,10,2,true,V(5,0))],[I(1,0)]));   // tie: slot order
  Assert.Null(ValveIdolPass.Nearest(2,p,[]));
 }
 [Fact] public void TheMapIsRebuiltAtTickMod100Eq6AndHeldBetween()
 {
  ValveIdolPlayer[] near=[new(0,10,2,true,V(100,0)),new(1,11,2,true,V(3000,0))];
  ValveIdolPlayer[] moved=[new(0,10,2,true,V(3000,0)),new(1,11,2,true,V(100,0))];
  var m=new ValveIdolAssignmentMap();
  m.Observe(5,100,near,[I(1,0)]);Assert.Null(m.Decide(10));Assert.Equal("BeforeFirstRebuild",m.Reason);   // BNE before the first rebuild
  m.Observe(6,100,near,[I(1,0)]);Assert.Equal(true,m.Decide(10));Assert.Equal(false,m.Decide(11));
  m.Observe(7,100,moved,[I(1,0)]);Assert.Equal(true,m.Decide(10));Assert.Equal(false,m.Decide(11));       // held between rebuilds
  for(int t=8;t<106;t++)m.Observe(t,100,moved,[I(1,0)]);
  m.Observe(106,100,moved,[I(1,0)]);Assert.Equal(false,m.Decide(10));Assert.Equal(true,m.Decide(11));     // CLEARED and rebuilt
  m.Observe(150,100,moved,[]);Assert.Equal(true,m.Decide(11));                                            // gap without a rebuild tick: still held
  m.Observe(210,100,moved,[]);Assert.Null(m.Decide(11));Assert.StartsWith("MissedRebuild",m.Reason);       // 206 missed
  m.Observe(306,100,moved,[]);Assert.Equal(false,m.Decide(11));                                            // no idol: no write
  var u=new ValveIdolAssignmentMap();u.Observe(6,null,near,[I(1,0)]);Assert.Null(u.Decide(10));Assert.Equal("IntervalUnread",u.Reason);
 }
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 [Fact] public void TheObserverKeepsTheMapEveryFrameFromAllControllers()
 {
  var o=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeBrainObserver.cs"));
  foreach(var f in new[]{"IdolMapObserve(tick);","Players.GetAllControllers()","cc.GetHeroPawn()","_idolMap.Observe(tick,iv,players,idols);","int? iv=CV(\"citadel_bot_team_sensing_tick_interval\");","IReadOnlyList<Bot.Utility.ValveReplica.ValveIdolPlayer> players=rebuild?IdolPlayers():NoPlayers;","_idolMap.Decide(self)","if(notLate==false)return false;"})Assert.Contains(f,o);
 }
}
// SafeSpot tests EXACT (n8 19:51 / 19:53).
public class ValveSafeSpotExactTests
{
 static System.Numerics.Vector3 V(float x,float y,float z=0)=>new(x,y,z);
 static ValveThreatUnit U(uint id,int team,float hp,System.Numerics.Vector3 p,ValveSpotKind k)=>new(id,team,hp,p,null,null,k);
 static readonly ValveSafeSpotWorld W0=new(2,1000,[]){Front=V(10000,0),Base=V(-10000,0),NoEnemyLaneStructures=false,OrbTargetResolves=false};
 [Fact] public void RadiiAndMasks()
 {
  Assert.Equal(236.2f+275.6f,ValveSafeSpotScore.Q1Radius(236.2f,275.6f),1);Assert.Equal(236.2f+5*275.6f,ValveSafeSpotScore.Q2Radius(236.2f,275.6f),1);
  var units=new[]{U(1,3,500,V(400,0),ValveSpotKind.Hero),U(2,3,500,V(400,0),ValveSpotKind.Building),U(3,3,500,V(400,0),ValveSpotKind.Boss),
   U(4,0,500,V(400,0),ValveSpotKind.Neutral),U(5,3,500,V(1000,0),ValveSpotKind.Trooper),U(6,3,500,V(1000,0),ValveSpotKind.Building)};
  var g=ValveSafeSpotScore.Gather(units,V(0,0),236.2f,275.6f,float.PositiveInfinity);
  Assert.Equal(new uint[]{1,3,4,2,3,6},g.Select(x=>x.Id).ToArray());   // Q1: hero, boss, neutral; Q2: building, boss AGAIN, far building; far trooper out
 }
 [Fact] public void InvisibleAndDormantNeutralsAreExcludedAndUnreadFlagsAreUnknown()
 {
  var u=new[]{new ValveThreatUnit(1,3,1,V(10,0),null,null,ValveSpotKind.Hero,true,true),new ValveThreatUnit(2,0,1,V(10,0),null,null,ValveSpotKind.Neutral,true,false,true)};
  Assert.Empty(ValveSafeSpotScore.Gather(u,V(0,0),236,275,1e9f,out var k));Assert.True(k);
  ValveSafeSpotScore.Gather([new ValveThreatUnit(1,3,1,V(10,0),null,null,ValveSpotKind.Hero,true,null)],V(0,0),236,275,1e9f,out var k2);Assert.False(k2);
 }
 [Fact] public void ScoreFriendPlusEnemyRemapUnclampedAndTheVeto()
 {
  float r=275.6f;
  Assert.Equal(0.5f,ValveSafeSpotScore.Score(V(0,0),[U(1,2,500,V(100,0),ValveSpotKind.Hero)],W0,r)!.Value,4);
  Assert.Equal(-0.5f*(0.75f+0.25f*(r-100)/r),ValveSafeSpotScore.Score(V(0,0),[U(1,3,500,V(100,0),ValveSpotKind.Hero)],W0,r)!.Value,4);
  Assert.Equal(0f,ValveSafeSpotScore.Score(V(0,0),[U(1,3,500,V(400,0),ValveSpotKind.Hero)],W0,r)!.Value);        // unit beyond r skipped
  Assert.Equal(-0.5f*(0.75f+0.25f*(r-2000)/r),ValveSafeSpotScore.Score(V(0,0),[U(1,3,500,V(2000,0),ValveSpotKind.Building)],W0,r)!.Value,3);   // enemy objective at any d, unclamped
  var box=new ValveThreatUnit(9,2,500,V(0,0),V(-50,-50,-50),V(50,50,50),ValveSpotKind.Building);
  Assert.Equal(-1000f,ValveSafeSpotScore.Score(V(0,0),[box],W0,r));Assert.Equal(0f,ValveSafeSpotScore.Score(V(60,0),[box],W0,r));   // veto inside a friendly structure only
 }
 [Fact] public void PushPastTheFrontCostsKTimesTheDistance()
 {
  var w=W0 with{Front=V(0,0),Base=V(-1000,0),NoEnemyLaneStructures=true,OrbTargetResolves=true};
  Assert.Equal(-1000f,ValveSafeSpotScore.Score(V(100,0),[],w,275.6f));                      // k = 10, d_front = 100
  Assert.Equal(-0.508f*100,ValveSafeSpotScore.Score(V(100,0),[],w with{OrbTargetResolves=false},275.6f)!.Value,3);
  Assert.Equal(0f,ValveSafeSpotScore.Score(V(-100,0),[],w with{OrbTargetResolves=null},275.6f));   // behind the front: no term, orb irrelevant
  Assert.Null(ValveSafeSpotScore.Score(V(100,0),[],w with{OrbTargetResolves=null},275.6f));
  Assert.Equal(0f,ValveSafeSpotScore.Score(V(100,0),[],w with{NoEnemyLaneStructures=false},275.6f));
 }
 sealed class Seq(params float[] f):IValveRandom{int i;public float Float(float lo,float hi)=>f[i++%f.Length];public int Int(int lo,int hi)=>hi;}
 [Fact] public void APickKeepsOnlyStrictlyBetterSamplesWithTheThreatsGatheredAroundSPrime()
 {
  // an enemy hero 200 u east of S'; samples x = +100 then -150 (y 0); the westward one scores better.
  var w=W0 with{Units=[U(1,3,500,V(200,0),ValveSpotKind.Hero)]};
  var t=new ValveExactSpotTests(w,_=>true);
  var r=ValveSafeSpot.Pick(V(0,0),new Seq(100,0,0,-150,0,0),t,236.2f,275.6f);
  Assert.False(r.Unknown);Assert.Equal(V(-150,0),r.Point);
  var none=ValveSafeSpot.Pick(V(0,0),new Seq(0,0,0),new ValveExactSpotTests(W0,_=>true),236.2f,275.6f);
  Assert.Equal(-1,none.Chosen);Assert.Equal(V(0,0),none.Point);                                  // ties keep S'
  var zDiff=new ValveExactSpotTests(W0 with{Units=[U(1,3,500,V(100,0,1000),ValveSpotKind.Building)]},_=>true);   // only the unbounded z band includes it
  Assert.True(ValveSafeSpot.Pick(V(0,0),new Seq(10,0,0),zDiff,236.2f,275.6f).Unknown);                            // the z band decides: Unknown
 }
}
// Director FRONT EXACT (n8 20:13 / 20:19).
public class ValveFrontExactTests
{
 static System.Numerics.Vector3 V(float x,float y,float z=0)=>new(x,y,z);
 static readonly System.Numerics.Vector3[][] P=[[V(0,0),V(0,100),V(0,200),V(0,300)]];   // authored order, index 0 at team 2's end
 [Fact] public void FacingIsNeighbourMinusNodeOppositeOfNext()
 {
  Assert.Equal(V(0,100),ValveFrontExact.Facing(P,0,1,2));        // team 2: index + 1
  Assert.Equal(V(0,-100),ValveFrontExact.Facing(P,0,1,3));       // team 3: index - 1
  Assert.Equal(0,ValveLanePathResampler.Next(1,2));Assert.Equal(2,ValveLanePathResampler.Next(1,3));   // Next = -Facing
  Assert.Null(ValveFrontExact.Facing(P,0,3,2));                  // end node: undecoded
  Assert.Null(ValveFrontExact.Facing(P,0,1,2,ValveFacingReading.Unknown));
 }
 [Fact] public void TheClockIsWholeMinutesSinceGameStartFromState6()
 {
  Assert.Equal(0f,ValveFrontExact.Minutes(5,1000,10));Assert.Equal(3f,ValveFrontExact.Minutes(6,190,10));Assert.Equal(0f,ValveFrontExact.Minutes(7,5,10));Assert.Equal(1f,ValveFrontExact.Minutes(7,129.9f,10));
  Assert.Null(ValveFrontExact.Minutes(7,100,null));Assert.Null(ValveFrontExact.Minutes(null,100,0));
  Assert.Equal(1.5f,ValveFrontExact.R(12));                       // unclamped
 }
 [Fact] public void P0UsesUnclampedRAndTheBlendMinR1()
 {
  System.Numerics.Vector3? toward(System.Numerics.Vector3 _)=>V(0,1);
  var r=ValveFrontExact.Compute(V(0,0),V(0,-5000),V(0,1000),1.5f,toward,null);
  Assert.Equal(V(0,-7.5f),r.P0);                                   // 5 x 1.5
  Assert.Equal(V(0,1000,128),r.Front);                             // r' = 1 -> O, then z + 128
  var nb=ValveFrontExact.Compute(V(0,0),V(0,-5000),V(0,1000),.5f,_=>V(0,-1),null);
  Assert.Equal(V(0,-2.5f,128),nb.Front);Assert.Equal(false,nb.Blended);   // facing away: P0
  Assert.Null(ValveFrontExact.Compute(V(0,0),V(0,-5000),V(0,1000),.5f,_=>null,null).Front);   // undecided facing: BNE
  Assert.Equal(V(0,0,128),ValveFrontExact.Compute(V(0,0),V(0,-5000),V(0,1000),0f,_=>null,null).Front);   // minute 0: cannot matter
  Assert.Equal(V(0,-5000,128),ValveFrontExact.Compute(null,V(0,-5000),V(0,-5000),.5f,_=>null,null).Front);   // S falls back to the base
 }
 [Fact] public void TheFrontPhaseIsTickMod100Eq1()
 {Assert.True(ValveFrontExact.IsFrontTick(101,100));Assert.False(ValveFrontExact.IsFrontTick(100,100));Assert.False(ValveFrontExact.IsFrontTick(6,100));}
 [Fact] public void MembershipIsTheRawByteWhenReadAndTheLaneIsTheSchemaLane()
 {
  var b=V(0,-1000);
  ValveLaneTower[] t=[new(2,1,"barrack",true,V(0,500),Member:true),new(2,1,"guardian",true,V(0,400),Member:null),new(2,4,"walker",true,V(0,900))];
  Assert.Equal(V(0,500),ValveFrontPoints.S(t,2,1,b));               // a base guardian counts when its byte says so
  Assert.Equal(V(0,400),ValveFrontPoints.S([t[1],t[2]],2,1,b));     // the walker is in lane 4 by its schema lane
 }
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 [Fact] public void TheObserverHoldsTheFrontFromThePhaseTickAndReadsTheDecodedInputs()
 {
  var o=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeBrainObserver.cs"));
  foreach(var f in new[]{"FrontPhase(tick);","ValveFrontExact.IsFrontTick(tick,iv)","gr.m_flGameStartTime","Schema.CNPC_TrooperBoss tb=>tb.m_iLane","ValveNativeOffsets.StructureTypeByte","HeldFronts=ExactLanePaths?"})Assert.Contains(f,o);
  Assert.Equal(0x2f1,ValveNativeOffsets.StructureTypeByte);
 }
}
