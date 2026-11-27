using System.Numerics;
using Bot.Utility;
using Xunit;
public class ValveRouteGuardTests
{
 static readonly Vector3 Goal=new(-7537,390,0);
 static readonly Vector3[] Lane=[new(-7600,-2000,0),new(-7600,-1000,0),new(-7600,0,0),new(-7600,1000,0),new(-5000,300,0)];
 // Run 88 bot 3881437919: the return goal distance stayed flat at ~3,100-3,400 u for 16 s.
 [Fact] public void Run88FlatReturnGetsOneLaneDetourAfterFiveSeconds()
 {
  var g=new ValveRouteGuard();var stuck=new Vector3(-4400,400,0);
  RouteGuardResult r=default;
  for(double t=0;t<5;t+=.25){r=g.Route(1,t,stuck+new Vector3((float)(t%1)*40,0,0),Goal,Lane);Assert.False(r.Detour);}
  r=g.Route(1,5,stuck,Goal,Lane);
  Assert.True(r.RouteFailure);Assert.True(r.Detour);Assert.Equal("FlatDistanceDetour",r.Reason);
  Assert.Equal(new Vector3(-5000,300,0),r.Destination);
  Assert.True(g.Route(1,5.25,stuck,Goal,Lane).Detour);
 }
 [Fact] public void ProgressingRouteNeverDetours()
 {
  var g=new ValveRouteGuard();
  for(int i=0;i<40;i++){var self=new Vector3(-4400-i*80,400,0);Assert.False(g.Route(1,i*.25,self,Goal,Lane).RouteFailure);}
 }
 [Fact] public void DetourEndsOnArrivalThenGoalResumes()
 {
  var g=new ValveRouteGuard();var stuck=new Vector3(-4400,400,0);
  g.Route(1,0,stuck,Goal,Lane);var r=g.Route(1,5,stuck,Goal,Lane);Assert.True(r.Detour);
  var back=g.Route(1,6,new Vector3(-5000,320,0),Goal,Lane);
  Assert.False(back.Detour);Assert.Equal(Goal,back.Destination);
 }
 [Fact] public void DetourTimesOutAndOnlyOnePerGoal()
 {
  var g=new ValveRouteGuard();var stuck=new Vector3(-4400,400,0);
  g.Route(1,0,stuck,Goal,Lane);Assert.True(g.Route(1,5,stuck,Goal,Lane).Detour);
  Assert.False(g.Route(1,13.1,stuck,Goal,Lane).Detour);
  var again=g.Route(1,18.2,stuck,Goal,Lane);
  Assert.True(again.RouteFailure);Assert.False(again.Detour);Assert.Equal("FlatDistanceNoDetour",again.Reason);Assert.Equal(2,g.Failures);
 }
 [Fact] public void NewGoalResetsTheWindowAndTheDetourAllowance()
 {
  var g=new ValveRouteGuard();var stuck=new Vector3(-4400,400,0);
  g.Route(1,0,stuck,Goal,Lane);g.Route(1,5,stuck,Goal,Lane);
  var other=new Vector3(-7537,-1500,0);
  Assert.False(g.Route(1,5.5,stuck,other,Lane).Detour);Assert.True(g.Route(1,10.5,stuck,other,Lane).Detour);
 }
 [Fact] public void DetourMustBeARealDetour()
 {
  var g=new ValveRouteGuard();
  Assert.Null(g.Choose(new(0,0,0),new(1000,0,0),[new(100,0,0),new(900,0,0)]));
  Assert.Equal(new Vector3(0,600,0),g.Choose(new(0,0,0),new(1000,0,0),[new(0,600,0),new(0,2000,0)]));
 }
 [Fact] public void TransientNonMoveDoesNotReleaseButPersistentOneDoes()
 {
  var g=new ValveRouteGuard();g.Route(1,0,new(0,0,0),Goal,Lane);
  Assert.False(g.ShouldRelease(1,1));Assert.False(g.ShouldRelease(1,1.3));Assert.True(g.ShouldRelease(1,1.45));
  g.Route(1,1.5,new(0,0,0),Goal,Lane);Assert.False(g.ShouldRelease(1,1.6));
 }
 [Fact] public void LifeChangeResets()
 {
  var g=new ValveRouteGuard();var stuck=new Vector3(-4400,400,0);g.Route(1,0,stuck,Goal,Lane);
  Assert.False(g.Route(2,5,stuck,Goal,Lane).RouteFailure);
 }
 [Fact] public void InvalidProfileRejected()=>Assert.Throws<ArgumentException>(()=>new ValveRouteGuard(new(FlatSeconds:0)));
}
