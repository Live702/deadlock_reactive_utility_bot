using System.Numerics;
using Bot.Contracts;
using Bot.Utility.ValveReplica;
using Xunit;
// Numeric audit (n1 rule A): float32 game time, float trig, the per-site metre conversion, comparison strictness and the
// x360 literal, pinned where the decode states them.
public class ValveNumericAuditTests
{
 [Fact]public void StuckTimersAreFloat32GameTime()
 {
  // At a large game time a float32 clock cannot represent 1.5 s steps exactly; the replica must see what Valve sees.
  var s=new ReplicaStuck();float t0=3000.1f;s.Evaluate(t0,default,false,false,false,false,false,false);
  Assert.IsType<float>(s.ShortTimer);Assert.Equal(t0,s.ShortTimer);
  float justOver=t0+1.5f;   // float32 sum
  var v=s.Evaluate(justOver,default,false,false,false,false,false,false);
  Assert.Equal(justOver-t0>1.5f?ReplicaStuck.Verdict.Recover:ReplicaStuck.Verdict.Waiting,v);   // the float32 comparison decides
 }
 [Fact]public void TheHoldGateComparesFloat32ElapsedAgainst0Point175f()
 {
  var g=new ValveZiplineHoldGate();g.Tick(100f,true,true,true);
  float edge=100f+.175f;bool expected=!((edge-100f)<=.175f);
  Assert.Equal(expected,g.Tick(edge,true,false,false));
 }
 [Fact]public void SteeringUsesFloatTrig()
 {
  var c=ReplicaCommand.Fresh;ReplicaSteering.Apply(ref c,new WorldPoint(1,0,0),33.3f,false,false,false,true);
  float y=33.3f*(MathF.PI/180);Assert.Equal(MathF.Cos(y),c.Forward);Assert.Equal(-MathF.Sin(y),c.Left);
 }
 [Fact]public void SafeSpotDividesByPoint0254AndThePullbackMultipliesBy39Point3701()
 {
  Assert.Equal(6/.0254f,ValveLaneData.SafeSpotTargetRadius);Assert.NotEqual(6*39.3701f,ValveLaneData.SafeSpotTargetRadius);
  Assert.True(ValveLaneFront.TryGet(new(new(4000,0,0),new(0,0,0),null,null,new(5000,0,0),null,null,null),2,out var p,out _));
  Assert.Equal(5000-2*39.3701f,p.X);
 }
 [Fact]public void StrictnessAsDecoded()
 {
  // LaneGoal: d > 1300 leg, d >= 250 push (spec 3). Late game: > 18 x 360 (spec 9). ChangeLane: < 40 s keeps. Flow: dot > 0 blends.
  Assert.False(ValveObjectivePlanner.LateGame(18*360f));Assert.True(ValveObjectivePlanner.LateGame(18*360f+.5f));
  var a=new ValveLaneAssigner();a.PrePass(0,0,false,4,[4,6],()=>4,l=>new(l,ValveLaneObjective.None));
  Assert.Equal(4,a.ChangeLane(39.99,6));Assert.Equal(6,a.ChangeLane(40,6));
  Assert.False(ValveDirectorFront.Compute(new(0,0,0),default,new(1000,0,0),240,_=>new(0,1,0)).Blended);   // dot == 0: no blend
 }
}
