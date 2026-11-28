using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// One test per element of n8 spec 9 that the replica implements (coverage elements 6 and 7).
public class ValveDirectorTests
{
 static Vector3 Same(Vector3 p)=>p;
 // FRONT (decoded: C1 = 8 minutes, r = floor(minutes)/8; C2 = 5 u).
 [Fact]public void RStepsByWholeMinutesOverTheEightMinuteLaningPhase()
 {
  Assert.Equal(0,ValveDirectorFront.R(59));Assert.Equal(1/8f,ValveDirectorFront.R(60));Assert.Equal(1/8f,ValveDirectorFront.R(119));
  Assert.Equal(.5f,ValveDirectorFront.R(240));Assert.Equal(1,ValveDirectorFront.R(480));Assert.Equal(1,ValveDirectorFront.R(3000));Assert.Equal(0,ValveDirectorFront.R(-5));
 }
 // n2 13:51: r is floor(game MINUTES) / 8, not seconds / 8 (which would reach the objective by 0:08).
 [Theory][InlineData(8f,0f)][InlineData(240f,.5f)][InlineData(480f,1f)][InlineData(720f,1f)]
 public void RAt0_08_4_00_8_00_12_00(float seconds,float r)
 {
  Assert.Equal(r,ValveDirectorFront.R(seconds));
  var f=ValveDirectorFront.Compute(new(1000,0,0),default,new(5000,0,0),seconds,p=>p+new Vector3(10,0,0)).Front.X;   // node ahead: blend
  Assert.Equal((1-r)*(1000-5*r)+r*5000,f,1);
  if(seconds==8)Assert.Equal(1000,f,1);            // at 0:08 the front is still at our structure
 }
 [Fact]public void C1AndC2AreNamed()
 {
  Assert.Equal("citadel_trooper_laning_gold_rules_end_time",ValveDirectorFront.C1Name);Assert.Equal(8,ValveDirectorFront.C1LaningEndMinutes);
  Assert.Equal("citadel_bot_safety_distance_behind_ally_creeps",ValveDirectorFront.C2Name);Assert.Equal(5,ValveDirectorFront.C2PullbackUnits);
 }
 [Fact]public void AtGameStartTheFrontIsTheStructure()
 {
  var r=ValveDirectorFront.Compute(new(1000,0,100),default,new(5000,0,0),30,Same);
  Assert.Equal(0,r.R);Assert.Equal(new Vector3(1000,0,100),r.P0);
 }
 [Fact]public void P0IsTheStructureMinusDTimesC2TimesRWithoutTheMetreFactor()
 {
  var r=ValveDirectorFront.Compute(new(1000,0,0),default,new(5000,0,0),240,Same);   // r = 0.5
  Assert.Equal(1000-5*.5f,r.P0.X,3);
 }
 [Fact]public void ANodeBehindP0KeepsP0AtTheStructuresHeight()
 {
  var r=ValveDirectorFront.Compute(new(1000,0,50),default,new(5000,0,0),240,p=>p-new Vector3(10,0,0));
  Assert.True(r.NodeBehind);Assert.Equal(997.5f,r.Front.X,2);Assert.Equal(50,r.Front.Z,3);
 }
 [Fact]public void ANodeAheadBlendsP0TowardTheObjectiveByR()
 {
  var r=ValveDirectorFront.Compute(new(1000,0,0),default,new(5000,0,0),240,p=>p+new Vector3(10,0,0));
  Assert.False(r.NodeBehind);Assert.Equal(.5f*997.5f+.5f*5000,r.Front.X,1);
 }
 [Fact]public void AfterLaningTheFrontReachesTheLaneObjectiveWhenTheNodeIsAhead()
  =>Assert.Equal(5000,ValveDirectorFront.Compute(new(1000,0,0),default,new(5000,0,0),600,p=>p+new Vector3(10,0,0)).Front.X,1);
 [Fact]public void NoStructureUsesTheBasePoint()
  =>Assert.Equal(new Vector3(-100,0,0),ValveDirectorFront.Compute(null,new(-100,0,0),new(5000,0,0),0,Same).P0);
 [Fact]public void TheFrontFeedsThePushLaneStand()
 {
  var f=ValveDirectorFront.Compute(new(3000,0,0),new(0,0,0),new(6000,0,0),0,Same).Front;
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
 [Fact]public void BaseThreatIsWithin3000OfOurBase()
 {Assert.True(ValveDirectorHelpers.BaseThreat(new(3000,0,0),default));Assert.False(ValveDirectorHelpers.BaseThreat(new(3001,0,0),default));}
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
