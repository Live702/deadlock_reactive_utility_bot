using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// n1 08:0x: the NAV_SNAP diagnostic snaps a goal 100-480 u above the floor to the nearest nav point, and OFF changes nothing.
// The nav query is a fake floor at z=384 (radius 500, like Nav.GetNearestPoint(goal,500,hull 0)); the real query is not testable off-server.
public class ReplicaGoalSnapTests
{
 const float Floor=384f,Radius=500f;
 static Vector3? FakeNav(Vector3 g)=>MathF.Abs(g.Z-Floor)<=Radius?new Vector3(g.X,g.Y,Floor):null;
 [Theory] [InlineData(100)] [InlineData(200)] [InlineData(300)] [InlineData(476)] [InlineData(480)]
 public void OnSnapsAGoalAboveTheFloorToTheNearestNavPoint(float above)
 {
  var goal=new Vector3(-543f,-2881f,Floor+above);
  var r=ReplicaGoalSnap.Resolve(goal,true,FakeNav);
  Assert.True(r.Queried);Assert.False(r.SnapNull);
  Assert.Equal(new Vector3(-543f,-2881f,Floor),r.Sent);   // x,y kept, z on the floor
  Assert.Equal(r.Snapped,r.Sent);
 }
 [Fact] public void OnKeepsThePreSnapGoalWhenTheQueryReturnsNullOrNonFinite()
 {
  var far=new Vector3(1f,2f,Floor+900f);
  var a=ReplicaGoalSnap.Resolve(far,true,FakeNav);
  Assert.True(a.SnapNull);Assert.Equal(far,a.Sent);Assert.Null(a.Snapped);
  var b=ReplicaGoalSnap.Resolve(far,true,_=>new Vector3(float.NaN,0,0));
  Assert.True(b.SnapNull);Assert.Equal(far,b.Sent);
 }
 [Fact] public void OffReturnsTheGoalBitIdenticalAndNeverCallsTheQuery()
 {
  int calls=0;
  foreach(var z in new[]{Floor,Floor+100f,Floor+480f,float.MaxValue,-0f})
  {
   var goal=new Vector3(-26.123457f,-2441.987f,z);
   var r=ReplicaGoalSnap.Resolve(goal,false,g=>{calls++;return FakeNav(g);});
   Assert.Equal(BitConverter.SingleToInt32Bits(goal.X),BitConverter.SingleToInt32Bits(r.Sent.X));
   Assert.Equal(BitConverter.SingleToInt32Bits(goal.Y),BitConverter.SingleToInt32Bits(r.Sent.Y));
   Assert.Equal(BitConverter.SingleToInt32Bits(goal.Z),BitConverter.SingleToInt32Bits(r.Sent.Z));
   Assert.False(r.Queried);Assert.False(r.SnapNull);Assert.Null(r.Snapped);
  }
  Assert.Equal(0,calls);
 }
 [Fact] public void OnlyTheZOfTheRunsFailingGoalsChanges()   // the 168 goals (x,y,z) with pawn z ~380: x,y must be untouched
 {
  foreach(var (x,y,z) in new[]{(-543f,-2881f,860f),(-647f,-2902f,888f),(-26f,-2441f,748f),(683f,-2841f,637f)})
  {
   var r=ReplicaGoalSnap.Resolve(new(x,y,z),true,FakeNav);
   if(r.SnapNull)continue;   // z-Floor > 500: stays pre-snap, logged as snapNull
   Assert.Equal(x,r.Sent.X);Assert.Equal(y,r.Sent.Y);
  }
 }
}
