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

// N5_REPLICA_GOAL_FLOOR_RETRY: a goal far above the floor is out of the 500 u snap range; retry once at the pawn's floor z.
public class ReplicaGoalFloorRetryTests
{
    static readonly System.Numerics.Vector3 Goal=new(100,200,1138);
    // a nav mesh whose only area is the floor at z 380: a query finds it only within 500 u of that z
    static System.Numerics.Vector3? Mesh(System.Numerics.Vector3 q)=>System.Math.Abs(q.Z-380)<=500?new System.Numerics.Vector3(q.X,q.Y,380):null;
    [Fact] public void OffMeshGoalRetriesAtTheFloorZ_TheFailingFirstPin()
    {
        Assert.Null(Mesh(Goal));
        Assert.Equal(new System.Numerics.Vector3(100,200,380),Bot.Utility.ValveReplica.ReplicaGoalSnap.Query(Goal,400f,Mesh));
    }
    [Fact] public void ARetryOnlyHappensWhenTheFirstQueryFailed()
    {
        int calls=0;var r=Bot.Utility.ValveReplica.ReplicaGoalSnap.Query(new(100,200,380),400f,q=>{calls++;return Mesh(q);});
        Assert.Equal(1,calls);Assert.Equal(380f,r!.Value.Z);
    }
    [Fact] public void NoFloorZMeansNoRetry()
    {
        int calls=0;Assert.Null(Bot.Utility.ValveReplica.ReplicaGoalSnap.Query(Goal,null,q=>{calls++;return Mesh(q);}));
        Assert.Equal(1,calls);
    }
    [Fact] public void RetryKeepsXyAndStillNullWhenTheFloorHasNoMesh()
    {
        var seen=new System.Collections.Generic.List<System.Numerics.Vector3>();
        Assert.Null(Bot.Utility.ValveReplica.ReplicaGoalSnap.Query(Goal,5000f,q=>{seen.Add(q);return null;}));
        Assert.Equal(2,seen.Count);Assert.Equal(new System.Numerics.Vector3(100,200,5000),seen[1]);
    }
    [Fact] public void NonFiniteFloorZIsNotRetried()
    {
        int calls=0;Bot.Utility.ValveReplica.ReplicaGoalSnap.Query(Goal,float.NaN,q=>{calls++;return null;});
        Assert.Equal(1,calls);
    }
}

// Wiring pins (source-guard, like the other FirstBot guards): the flag, the adapter's retry and the host's floor z are all present, and the flag needs the snap.
public class ReplicaGoalFloorRetryWiringTests
{
    static string Src(string rel){var d=new System.IO.DirectoryInfo(System.AppContext.BaseDirectory);while(d!=null&&!System.IO.Directory.Exists(System.IO.Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return System.IO.File.ReadAllText(System.IO.Path.Combine(d!.FullName,rel));}
    [Fact] public void FlagNeedsControlAndTheNavSnap()
    {var r=Src("FirstBot/ReplicaControl.cs");Assert.Contains("GoalFloorRetry=Enabled&&Environment.GetEnvironmentVariable(\"N5_REPLICA_GOAL_FLOOR_RETRY\")==\"1\"&&Environment.GetEnvironmentVariable(\"N5_REPLICA_GOAL_NAV_SNAP\")==\"1\"",r);}
    [Fact] public void AdapterAndHostUseTheRetry()
    {
        Assert.Contains("GoalSnap(point)??(FloorZ is{} fz&&float.IsFinite(fz)?GoalSnap(new Vector3(point.X,point.Y,fz)):null)",Src("FirstBot/Decision/Motor/GoalDelegationAdapter.cs"));
        var h=Src("FirstBot/LeashingNativeController.Delegation.cs");
        Assert.Contains("a.Delegation.FloorZ=MetaBot.ReplicaControlFlag.GoalFloorRetry&&valid?self.Value.Z:null;",h);
        Assert.Contains("ReplicaGoalSnap.Query(g,a.Delegation.FloorZ,",h);
    }
}
