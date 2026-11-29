using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// One test per element of n8 spec 9 that the replica implements (coverage elements 6 and 7).
public class ValveDirectorTests
{
 static Vector3 Same(Vector3 p)=>p;
 // FRONT (spec 12): r = floor(live minutes)/8; C2 = 5 raw units; blend when the lane flow at P0 points along d.
 static Vector3 Along(Vector3 _)=>new(1,0,0);static Vector3 Against(Vector3 _)=>new(-1,0,0);
 [Theory][InlineData(8f,0f)][InlineData(240f,.5f)][InlineData(480f,1f)][InlineData(720f,1f)]
 public void RAt0_08_4_00_8_00_12_00(float seconds,float r)
 {
  Assert.Equal(r,ValveDirectorFront.R(seconds));
  var f=ValveDirectorFront.Compute(new(1000,0,0),default,new(5000,0,0),seconds,Along).Front.X;
  Assert.Equal((1-r)*(1000-5*r)+r*5000,f,1);
  if(seconds==8)Assert.Equal(1000,f,1);
 }
 [Fact]public void C1AndC2AreNamed()
 {
  Assert.Equal("citadel_trooper_laning_gold_rules_end_time",ValveDirectorFront.C1Name);Assert.Equal(8,ValveDirectorFront.C1LaningEndMinutes);
  Assert.Equal("citadel_bot_safety_distance_behind_ally_creeps",ValveDirectorFront.C2Name);Assert.Equal(5,ValveDirectorFront.C2PullbackUnits);
 }
 [Fact]public void RStepsByWholeMinutes()
 {Assert.Equal(0,ValveDirectorFront.R(59));Assert.Equal(1/8f,ValveDirectorFront.R(60));Assert.Equal(1/8f,ValveDirectorFront.R(119));Assert.Equal(0,ValveDirectorFront.R(-5));}
 [Fact]public void FlowAgainstDKeepsP0()
 {var r=ValveDirectorFront.Compute(new(1000,0,50),default,new(5000,0,0),240,Against);Assert.False(r.Blended);Assert.Equal(997.5f,r.Front.X,2);Assert.Equal(r.P0+new Vector3(0,0,128),r.Front);}   // I-5: z + 128 (no ground trace hosted)
 [Fact]public void FlowAlongDBlends()
 {var r=ValveDirectorFront.Compute(new(1000,0,0),default,new(5000,0,0),240,Along);Assert.True(r.Blended);Assert.Equal(.5f*997.5f+.5f*5000,r.Front.X,1);}
 [Fact]public void TheFrontIsRaised128ThenDroppedToGround_I5Corrected()
 {
  var r=ValveDirectorFront.Compute(new(1000,0,50),default,new(5000,0,0),240,Along,p=>new(p.X,p.Y,10));   // a ground trace to z = 10
  Assert.Equal(10,r.Front.Z);
  Vector3? seen=null;ValveDirectorFront.Compute(new(1000,0,50),default,new(5000,0,0),0,Along,p=>{seen=p;return p;});
  Assert.Equal(50+128,seen!.Value.Z,3);                                                                  // the trace starts 128 u above
 }
 [Fact]public void SNeverPicksADistanceZeroTowerAndTiesKeepTheEarlier_N21()
 {
  List<ValveLaneTower> t=[new(2,1,"guardian",true,new(0,0,0)),new(2,1,"walker",true,new(0,1000,0)),new(2,1,"guardian",true,new(1000,0,0))];
  Assert.Equal(new Vector3(0,1000,0),ValveFrontPoints.S(t,2,1,Vector3.Zero));                           // tie at 1000: the earlier
  Assert.Null(ValveFrontPoints.S([new(2,1,"guardian",true,new(0,0,0))],2,1,Vector3.Zero));            // distance 0: never chosen
 }
 [Fact]public void NoSUsesTheBasePoint()=>Assert.Equal(new Vector3(-100,0,0),ValveDirectorFront.Compute(null,new(-100,0,0),new(5000,0,0),0,Along).P0);
 // S and O (spec 12).
 static readonly Vector3[] Path=Enumerable.Range(0,21).Select(i=>new Vector3(0,-10000+i*1000,0)).ToArray();   // team 2's lane, own base to enemy
 static List<ValveLaneTower> T(bool g2=true,bool w3=true)=>[new(2,1,"guardian",g2,new(0,-3000,0)),new(2,1,"walker",true,new(0,-6000,0)),new(2,1,"barrack",true,new(0,-8000,0)),
  new(3,1,"guardian",true,new(0,3000,0)),new(3,1,"walker",w3,new(0,6000,0))];
 static readonly Vector3 B2=new(0,-9500,0),B3=new(0,9500,0);
 [Fact]public void SIsOurOutermostStandingTowerAndBarracksDoNotCount()
 {Assert.Equal(-3000,ValveFrontPoints.S(T(),2,1,B2)!.Value.Y);Assert.Equal(-6000,ValveFrontPoints.S(T(g2:false),2,1,B2)!.Value.Y);}
 [Fact]public void OIsTheFirstNodeAtTheGuardiansSightRangeOnOurSide()
 {var o=ValveFrontPoints.O(T(),2,1,B2,B3,Path);Assert.Equal(1000,o.Y);Assert.True(Vector3.Distance(o,new(0,3000,0))>=1338.58f);}   // 3000-1000=2000 >= 1338.58; 2000 (1000 u) is not
 [Fact]public void OUsesTheWalkersRangeWhenTheGuardianIsDown()
 {
  var towers=T().Select(x=>x.Team==3&&x.Role=="guardian"?x with{Alive=false}:x).ToList();
  Assert.Equal(5000,ValveFrontPoints.O(towers,2,1,B2,B3,Path).Y);   // walker at 6000, range 944: node 5000 is 1000 away
 }
 [Fact]public void NoEnemyTowerMeansOurOwnBasePoint()
 {var towers=T().Where(x=>x.Team!=3).ToList();Assert.Equal(B2,ValveFrontPoints.O(towers,2,1,B2,B3,Path));}
 [Fact]public void AtEightMinutesTheFrontIsAtO()
 {
  var s=ValveFrontPoints.S(T(),2,1,B2);var o=ValveFrontPoints.O(T(),2,1,B2,B3,Path);
  Assert.Equal(1000,ValveDirectorFront.Compute(s,B2,o,480,p=>ValveFrontPoints.Flow(Path,p)).Front.Y,1);
 }
 [Fact]public void TheFrontFeedsThePushLaneStand()
 {
  var f=ValveDirectorFront.Compute(new(3000,0,0),new(0,0,0),new(6000,0,0),0,Along).Front;
  Assert.True(ValveLaneFront.TryGet(new(new(2000,0,0),new(0,0,0),null,null,f,null,null,null),ValveDifficulty.Hard.SafetyDistanceBehindAllyCreeps,out var p,out _));
  Assert.Equal(3000,p.X,1);
 }
 // Objective planner.
 // n8 13:48: confirmed literal 360 (late = 6480 s, never in practice); the faithful replica keeps it.
 [Fact]public void LateGameIsMinutesTimes360AsObserved()
 {Assert.False(ValveObjectivePlanner.LateGame(6480));Assert.True(ValveObjectivePlanner.LateGame(6481));}
 [Fact]public void FlagFBeforeLateGameIsDefendLane()
 {
  Assert.Equal(ValveLaneObjective.DefendLane,ValveObjectivePlanner.Plan(100,true,3,3,1,false));
  Assert.NotEqual(ValveLaneObjective.DefendLane,ValveObjectivePlanner.Plan(7000,true,3,3,1,false));
 }
 [Fact]public void NoOwnLaneStructuresIsAttackT1()=>Assert.Equal(ValveLaneObjective.AttackT1,ValveObjectivePlanner.Plan(100,false,0,3,1,false));
 [Fact]public void NoEnemyStructuresWithAnUnstableZiplineIsDefendZipline()
 {
  Assert.Equal(ValveLaneObjective.DefendZipline,ValveObjectivePlanner.Plan(100,false,2,0,.39f,true));
  Assert.Null(ValveObjectivePlanner.Plan(100,false,2,0,.4f,true));
  Assert.Null(ValveObjectivePlanner.Plan(100,false,2,0,.1f,false));
 }
 [Fact]public void TheRestIsLeftToTheLaneManager()=>Assert.Null(ValveObjectivePlanner.Plan(100,false,2,2,1,true));
 // Lane assignment.
 static ValveLaneAssigner.Manager Keep(int l)=>new(l,ValveLaneObjective.None);
 [Fact]public void AForcedLaneWinsWithObjectiveNone()
 {var a=new ValveLaneAssigner();a.PrePass(0,6,false,1,[1,4,6],()=>1,l=>new(4,ValveLaneObjective.AttackT2));Assert.Equal(6,a.Lane);Assert.Equal(ValveLaneObjective.None,a.Objective);}
 [Fact]public void TrainingUsesTheMatchLane()
 {var a=new ValveLaneAssigner();a.PrePass(0,0,true,4,[1,4,6],()=>1,Keep);Assert.Equal(4,a.Lane);}
 [Fact]public void TheAssignedLaneIsTakenFirstThenTheManagerDecides()
 {
  var a=new ValveLaneAssigner();a.PrePass(0,0,false,4,[1,4,6],()=>1,l=>new(l,ValveLaneObjective.DefendLane));
  Assert.Equal(4,a.Lane);Assert.Equal(ValveLaneObjective.DefendLane,a.Objective);
 }
 [Fact]public void AnInactiveLaneIsReplaced()
 {var a=new ValveLaneAssigner();a.PrePass(0,0,false,2,[1,4,6],()=>6,Keep);Assert.Equal(6,a.Lane);}
 [Fact]public void ChangeLaneKeepsTheLaneForLessThan40sAfterAChange()
 {
  var a=new ValveLaneAssigner();a.PrePass(0,0,false,4,[1,4,6],()=>1,Keep);
  a.PrePass(39.9,0,false,4,[1,4,6],()=>1,_=>new(6,ValveLaneObjective.AttackLane));Assert.Equal(4,a.Lane);
  a.PrePass(40,0,false,4,[1,4,6],()=>1,_=>new(6,ValveLaneObjective.AttackLane));Assert.Equal(6,a.Lane);Assert.Equal(40,a.LastChangeAt);
 }
 [Fact]public void AnObjectiveRaisesANotificationEvery20s()
 {
  var a=new ValveLaneAssigner();Func<int,ValveLaneAssigner.Manager> m=l=>new(l,ValveLaneObjective.DefendLane);
  for(double t=0;t<=45;t+=.5)a.PrePass(t,0,false,4,[4],()=>4,m);
  Assert.Equal(2,a.Notifications);   // at 20 and 40
 }
 // Helpers.
 // Flag F and the defend-lane test D (n8 14:56).
 [Fact]public void FIsOurUnitWithin787uOfTheEnemyFront()
 {
  Assert.Equal(787.4f,ValveLaneFlags.TeamsensePushedRange,1);
  Assert.True(ValveLaneFlags.F(new(0,0,0),[new(780,0,0)]));Assert.False(ValveLaneFlags.F(new(0,0,0),[new(800,0,0)]));
  Assert.Null(ValveLaneFlags.F(null,[new(0,0,0)]));                                  // no enemy front: not written
  Assert.False(ValveLaneFlags.F(new(0,-9000,0),[new(0,-5000,0)]));                   // the near-base branch is dead: proximity to our base alone never sets F
 }
 [Fact]public void DIsFAndOutnumbered()
 {
  Assert.False(ValveLaneFlags.DefendLane(false,1,3,null));Assert.Null(ValveLaneFlags.DefendLane(null,1,3,null));
  Assert.True(ValveLaneFlags.DefendLane(true,1,2,null));Assert.False(ValveLaneFlags.DefendLane(true,2,2,null));   // a>0: e>a
  Assert.True(ValveLaneFlags.DefendLane(true,0,0,6));Assert.False(ValveLaneFlags.DefendLane(true,0,0,5));        // a=0: map>5 and >2a
  Assert.Null(ValveLaneFlags.DefendLane(true,0,3,null));
 }
 [Fact]public void FSetsTheRetreatThreshold()
 {
  Assert.Equal(20f,ValveRetreat.Threshold(ValveDifficulty.Medium,ValveLaneFlags.RetreatFlag(true)));
  Assert.Equal(15f,ValveRetreat.Threshold(ValveDifficulty.Medium,ValveLaneFlags.RetreatFlag(false)));
 }
 [Fact]public void Rule16IsLiveConditionalOnD()
 {
  Assert.Equal(ValveLaneObjective.DefendLane,ValveObjectivePlanner.Plan(100,true,3,3,1,false));
  Assert.Null(ValveObjectivePlanner.Plan(100,false,3,3,1,false));
  var l=ValveScheduleLadder.Decoded();
  Assert.Equal(ValveSchedule.BotDefendObjective,l.Select(new ValveBrainFacts{LaneMode=(int)ValveLaneObjective.DefendLane,LaneGoal=true}).Schedule);
  Assert.Equal(ValveSchedule.BotPushLane,l.Select(new ValveBrainFacts{LaneMode=0,LaneGoal=true}).Schedule);
 }
 [Fact]public void BaseThreatIsDeadStrictAnd2D_I7Corrected()
 {
  Assert.False(ValveDirectorHelpers.BaseThreat(new(0,0,0),default));                               // radius +0x48 = 0: always false
  Assert.True(ValveDirectorHelpers.BaseThreat(new(2999,0,999),default,3000));Assert.False(ValveDirectorHelpers.BaseThreat(new(3000,0,0),default,3000));   // strict, 2-D
 }
 [Fact]public void BotsPerLaneExcludeSelfAndCountHeroesRespawningWithin10s()
 {
  ValveDirectorHelpers.TeamBot[] b=[new(1,4,true,null),new(2,4,true,null),new(3,4,false,9),new(4,4,false,11),new(5,6,true,null)];
  Assert.Equal(2,ValveDirectorHelpers.BotsInLane(4,1,b));
 }
 [Fact]public void ConstantsMatchSpec9()
 {
  Assert.Equal(3000,ValveDirectorData.BaseThreatDistance);Assert.Equal(40,ValveDirectorData.ChangeLaneKeepSeconds);Assert.Equal(.4f,ValveDirectorData.ZiplineStable);
  Assert.Equal(2,(int)ValveLaneObjective.DefendLane);Assert.Equal(8,(int)ValveLaneObjective.AttackLane);
 }
}
