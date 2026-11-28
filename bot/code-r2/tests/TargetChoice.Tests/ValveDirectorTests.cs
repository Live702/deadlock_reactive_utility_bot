using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// One test per element of n8 spec 9 that the replica implements (coverage elements 6 and 7).
public class ValveDirectorTests
{
 static Vector3 Same(Vector3 p)=>p;
 // FRONT.
 [Fact]public void AtGameStartTheFrontIsTheStructure()
 {
  var r=ValveDirectorFront.Compute(new(1000,0,100),default,new(5000,0,0),0,c1:600,c2:500,Same);
  Assert.Equal(0,r.R);Assert.Equal(new Vector3(1000,0,100),r.P0);
 }
 [Fact]public void RGrowsWithGameTimeAndClampsAt1()
 {
  Assert.Equal(.5f,ValveDirectorFront.Compute(new(0,0,0),default,new(5000,0,0),300,600,500,Same).R);
  Assert.Equal(1f,ValveDirectorFront.Compute(new(0,0,0),default,new(5000,0,0),9000,600,500,Same).R);
 }
 [Fact]public void P0IsTheStructureMinusDTimesC2TimesR()
 {
  var r=ValveDirectorFront.Compute(new(1000,0,0),default,new(5000,0,0),300,600,400,Same);
  Assert.Equal(800,r.P0.X,1);             // 1000 - (+x) x 400 x 0.5
 }
 [Fact]public void ANodeBehindP0KeepsP0AtTheStructuresHeight()
 {
  var r=ValveDirectorFront.Compute(new(1000,0,50),default,new(5000,0,0),300,600,400,p=>p-new Vector3(10,0,0));
  Assert.True(r.NodeBehind);Assert.Equal(800,r.Front.X,1);Assert.Equal(0,r.Front.Y,3);Assert.Equal(50,r.Front.Z,3);
 }
 [Fact]public void ANodeAheadBlendsP0TowardTheObjectiveByR()
 {
  var r=ValveDirectorFront.Compute(new(1000,0,0),default,new(5000,0,0),300,600,400,p=>p+new Vector3(10,0,0));
  Assert.False(r.NodeBehind);Assert.Equal(.5f*800+.5f*5000,r.Front.X,2);
 }
 [Fact]public void NoStructureUsesTheBasePoint()
  =>Assert.Equal(new Vector3(-100,0,0),ValveDirectorFront.Compute(null,new(-100,0,0),new(5000,0,0),0,600,400,Same).P0);
 [Fact]public void TheFrontFeedsThePushLaneStand()
 {
  var f=ValveDirectorFront.Compute(new(3000,0,0),new(0,0,0),new(6000,0,0),0,600,400,Same).Front;
  Assert.True(ValveLaneFront.TryGet(new(new(2000,0,0),new(0,0,0),null,null,f,null,null,null),ValveDifficulty.Hard.SafetyDistanceBehindAllyCreeps,out var p,out _));
  Assert.Equal(3000,p.X,1);
 }
 // Objective planner.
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
