using Bot.Contracts;
using Bot.Utility;
using Xunit;
// N5_PLINTH_STAGING: run 125's shrine approach stalled 2,600-3,300 u out with the plinth top (z 1010) as its goal.
public class PlinthStagingTests
{
 static readonly WorldPoint Top=new(-2860,-7536,1010);
 static float H(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y));
 [Fact]public void Run125FarOutStagesAtTheFootOnOurSide()
 {
  var self=new WorldPoint(-4700,-5300,550);   // run 125: 2117208799 circling ~2,900 u out
  var q=PlinthStaging.Query(self,Top)!.Value;
  Assert.Equal(PlinthStaging.StageDistance,H(q,Top),1);Assert.Equal(Top.Z-PlinthStaging.FloorDrop,q.Z,1);
  Assert.True(H(q,self)<H(Top,self),"toward us");
  Assert.True(PlinthStaging.Accept(new(q.X,q.Y,625),Top));                  // nav ground at the pit floor
 }
 [Fact]public void InsideTheRouteRadiusTheTopStands()
  =>Assert.Null(PlinthStaging.Query(new(-2860,-6600,625),Top));               // 936 u: inside 1,000
 [Fact]public void ASnapOntoTheTopOrOutsideTheRadiusIsRefused()
 {
  Assert.False(PlinthStaging.Accept(new(-2860,-6836,1000),Top));             // snapped up onto the plinth level
  Assert.False(PlinthStaging.Accept(new(-2860,-6400,625),Top));              // 1,136 u: outside the radius
  Assert.False(PlinthStaging.Accept(new(-2860,-7400,625),Top));              // 136 u: under the plinth itself
  Assert.False(PlinthStaging.Accept(new(float.NaN,0,0),Top));
 }
 static string Source(string file)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
 }
 [Fact]public void FlaggedAndAfterTheRouteCheck()
 {
  string s=Source("LeashingNativeController.BaseAssault.cs");
  Assert.Contains("PlinthStagingEnabled=Environment.GetEnvironmentVariable(\"N5_PLINTH_STAGING\")==\"1\";",s);
  int route=s.IndexOf("ResolvePlinthStand(a,candidate,self,ground)",StringComparison.Ordinal),stage=s.IndexOf("PlinthStaging.Query(World(self),World(ground))",StringComparison.Ordinal);
  Assert.True(route>0&&stage>route,"staging applies after n4's route check");
  Assert.DoesNotContain("FindPath(",s[stage..(stage+600)]);
 }
}
