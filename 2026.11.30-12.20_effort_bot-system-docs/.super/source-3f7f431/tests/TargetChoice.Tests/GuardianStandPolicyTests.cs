using Bot.Contracts;
using Bot.Perception;
using Xunit;
// n2 22:13 YES: raised-ground Guardian approach candidate (N5_GUARDIAN_RAISED_STAND). Geometry from run 103:
// Amber approach ground about 120 u below the Guardian; native fire mostly from ~1,600 u.
public class GuardianStandPolicyTests
{
 static readonly WorldPoint G=new(0,0,248);
 static TowerDamageLimit Live(float range=944.882f,float height=20)=>TowerDamageLimits.Resolve("guardian",range,height);
 static float D(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y)+(a.Z-b.Z)*(a.Z-b.Z));

 [Fact]public void FromTheLowApproachTheProposalIsTheCappedStandAtTheGuardiansLevel()
 {
  var own=new WorldPoint(1600,0,128);   // 120 u below, 1,600 u out
  var p=GuardianStandPolicy.Proposal(own,G,1200,Live());Assert.NotNull(p);
  Assert.Equal(G.Z,p!.Value.Z);
  // Same XY as the existing Stand at the capped range (900/0.9 = 1000, target 0.8 x 1000 = 800 u 3-D from the low pose).
  var stand=SustainedFireGeometry.Stand(own,G,SustainedFireGeometry.CappedRange(1200,Live()))!.Value;
  Assert.Equal(stand.X,p.Value.X);Assert.Equal(stand.Y,p.Value.Y);
  Assert.True(GuardianStandPolicy.Admits(Live(),p.Value,G,out var r),$"{D(p.Value,G)}");Assert.Equal(GuardianStandRefusal.None,r);
 }
 [Fact]public void ASnapThatFallsBackToTheLowGroundIsRefused()
 {
  Assert.False(GuardianStandPolicy.Admits(Live(),new(790,0,128),G,out var r));Assert.Equal(GuardianStandRefusal.BelowHeight,r);
  Assert.False(GuardianStandPolicy.Admits(Live(),new(790,0,227.9f),G,out _));   // 20.1 u below
  Assert.True(GuardianStandPolicy.Admits(Live(),new(790,0,228),G,out _));        // exactly 20 u below: native TOO_LOW is a strict >
  Assert.True(GuardianStandPolicy.Admits(Live(),new(790,0,300),G,out _));        // above the Guardian is fine
 }
 [Fact]public void ASnapBeyondTheCapIsRefused()
 {
  Assert.False(GuardianStandPolicy.Admits(Live(),new(900.5f,0,248),G,out var r));Assert.Equal(GuardianStandRefusal.OutsideRange,r);
  Assert.True(GuardianStandPolicy.Admits(Live(),new(900,0,248),G,out _));
  // 3-D: a point 890 u out and 150 u above is 902.6 u away.
  Assert.False(GuardianStandPolicy.Admits(Live(),new(890,0,398),G,out _));
 }
 [Fact]public void TheLiveLimitAndHeightAreUsed()
 {
  var moved=Live(800,35);var own=new WorldPoint(1600,0,128);
  var p=GuardianStandPolicy.Proposal(own,G,1200,moved)!.Value;Assert.True(D(p,G)<=moved.DamageCap+.01f,$"{D(p,G)} vs {moved.DamageCap}");
  Assert.True(GuardianStandPolicy.Admits(moved,new(700,0,214),G,out _));        // 34 u below is allowed at 35
  Assert.False(GuardianStandPolicy.Admits(moved,new(760,0,248),G,out var r));Assert.Equal(GuardianStandRefusal.OutsideRange,r);
 }
 [Fact]public void AlreadyInsideTheBandKeepsOwnXYAtTheGuardiansLevel()
 {
  var own=new WorldPoint(700,0,128);   // 0.65-0.9 band of 1000: Stand returns own
  var p=GuardianStandPolicy.Proposal(own,G,1200,Live())!.Value;Assert.Equal(700,p.X);Assert.Equal(G.Z,p.Z);
 }
 [Theory][InlineData("walker")][InlineData("barrack")][InlineData(null)]
 public void OnlyAGuardianGetsTheCandidate(string? role)
 {
  var l=TowerDamageLimits.Resolve(role,866.142f,null);
  Assert.Null(GuardianStandPolicy.Proposal(new(1600,0,128),G,1200,l));
  Assert.False(GuardianStandPolicy.Admits(l,new(500,0,248),G,out var r));Assert.Equal(GuardianStandRefusal.Invalid,r);
 }
 [Fact]public void InvalidInputsGiveNoCandidate()
 {
  Assert.Null(GuardianStandPolicy.Proposal(new(float.NaN,0,0),G,1200,Live()));
  Assert.Null(GuardianStandPolicy.Proposal(new(1600,0,128),G,float.NaN,Live()));
  Assert.False(GuardianStandPolicy.Admits(Live(),new(float.NaN,0,248),G,out var r));Assert.Equal(GuardianStandRefusal.Invalid,r);
 }

 static string Source(string file)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
 }
 // Flag OFF keeps exactly the 9 existing candidates; the new candidate uses only the existing nav snap.
 [Fact]public void FlagOffKeepsNineCandidatesAndNoFindPathIsAdded()
 {
  string stand=Source("LeashingNativeController.GuardianStand.cs");
  int reset=stand.IndexOf("a.PositionCount=GuardianStandSlot;",StringComparison.Ordinal),gate=stand.IndexOf("if(!GuardianRaisedStandEnabled)return;",StringComparison.Ordinal);
  Assert.True(reset>=0&&gate>reset,"PositionCount is reset to 9 before the flag gate");
  Assert.Contains("Environment.GetEnvironmentVariable(\"N5_GUARDIAN_RAISED_STAND\")==\"1\"",stand);
  Assert.DoesNotContain("FindPath(",stand);Assert.Single(System.Text.RegularExpressions.Regex.Matches(stand,@"Nav\.GetNearestPoint\(proposed,maxDistance:250,hull:0\)"));
  string host=Source("LeashingNativeController.cs");
  Assert.Contains("internal int PositionCount=9;",host);
  Assert.Contains("for(int i=0;i<count;i++)",host);Assert.Contains("a.PositionTrace.AsSpan(0,count)",host);
  Assert.Contains("PrepareGuardianStand(a,pawn);",host);
 }
}
