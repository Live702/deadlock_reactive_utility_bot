using System.Numerics;
using System.Text.Json;
using Bot.Utility.ValveReplica;
using Xunit;

// n1 18:4x: lane nodes EXACT from the 6883 map copy, resampled per n8 17:49, validated against goalSlot (never fitted).
public class ValveLanePathTableTests
{
 [Fact]public void TwelveAuthoredPathsWithProvenance()
 {
  Assert.Equal(12,ValveLanePathTable.Paths.Length);
  Assert.Equal([1,4,6],ValveLanePathTable.Paths.Select(p=>p.Lane).Distinct().Order());
  foreach(var l in new[]{1,4,6})Assert.Equal([0,1,2,3],ValveLanePathTable.Paths.Where(p=>p.Lane==l).Select(p=>p.PathIndex).Order());
  Assert.Equal("1167004515",ValveLanePathTable.MapCopySize);Assert.StartsWith("2026-11-23T13:45:01",ValveLanePathTable.MapCopyMtime);
  Assert.Contains("byte-identical",ValveLanePathTable.LumpIdentity);
  Assert.All(ValveLanePathTable.Paths,p=>Assert.Equal(Vector3.Zero,p.Nodes[0].Position));   // authored local origin at node 0
 }
 // The C# resampler reproduces the independent Python float32 mirror (n and checkpoints) within 0.05 u.
 [Fact]public void TheCSharpResampleMatchesThePythonMirror()
 {
  using var s=typeof(ValveLanePathTableTests).Assembly.GetManifestResourceStream("Fixture.LaneResampleChecks")!;
  var fx=JsonDocument.Parse(s).RootElement;
  foreach(var p in fx.EnumerateArray())
  {
   var pts=ValveLanePathTable.Resampled(p.GetProperty("lane").GetInt32(),p.GetProperty("path").GetInt32());
   Assert.Equal(p.GetProperty("n").GetInt32(),pts.Length);   // n8 19:28: N = n
   foreach(var kv in p.GetProperty("pts").EnumerateObject())
   {
    var e=kv.Value.EnumerateArray().Select(x=>x.GetSingle()).ToArray();
    Assert.True(Vector3.Distance(pts[int.Parse(kv.Name)],new(e[0],e[1],e[2]))<0.05f,$"{p} {kv.Name}");
   }
  }
 }
 // Validation (n7 19:5x, offline, never fitted): with n8's 19:48 ADAPTIVE segment length, every one of 2,041 on-curve G1 stands
 // on runs 150 / 152 / 153 / 154 quantizes at t x n (+-0.005) on ALL 12 paths; none at n +- 1 or at the skipped index n - 1.
 [Theory]
 [InlineData(1,0,173)][InlineData(1,1,170)][InlineData(1,2,170)][InlineData(1,3,171)][InlineData(4,0,111)][InlineData(4,1,112)][InlineData(4,2,112)][InlineData(4,3,112)]
 [InlineData(6,0,165)][InlineData(6,1,166)][InlineData(6,2,166)][InlineData(6,3,166)]
 public void NodeCountMatchesValveOnAllTwelvePaths(int lane,int path,int n)=>Assert.Equal(n,ValveLanePathTable.Resampled(lane,path).Length);
 // n8 19:28: the front walk uses the path holding the node nearest E; LaneOf searches every path.
 [Fact]public void TheHostChoosesThePathNearestTheEnemyTower()
 {
  var h=ValveReplayHost.FromExactLaneTable();Assert.Equal(ValveLanePathTable.Provenance,h.LaneProvenance);
  var paths=ValveLanePathTable.Paths.Where(p=>p.Lane==4).OrderBy(p=>p.PathIndex).Select(p=>ValveLanePathTable.Resampled(4,p.PathIndex)).ToArray();
  for(int k=0;k<4;k++)Assert.Equal(k,ValveReplayHost.PathNearest(paths,paths[k][paths[k].Length/2]));
  Assert.Equal(4,h.LaneOf(ValveLanePathTable.Resampled(4,2)[40]));Assert.Equal(1,h.LaneOf(ValveLanePathTable.Resampled(1,3)[60]));
  Assert.True(ValveLanePathTable.Resampled(1,0)[0].Y<ValveLanePathTable.Resampled(1,0)[^1].Y);   // index 0 at team 2's end
 }
 [Fact]public void TheLiveHostIsBehindAnOffFlag()
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  var o=File.ReadAllText(Path.Combine(root!.FullName,"FirstBot","NativeBrainObserver.cs"));
  Assert.Contains("Environment.GetEnvironmentVariable(\"N7_VALVE_EXACT_LANE_PATHS\")==\"1\"",o);
  Assert.Contains("if(ExactLanePaths)return _host=Bot.Utility.ValveReplica.ValveReplayHost.FromExactLaneTable();",o);
  Assert.Contains("laneNodesProvenance=reselect?_host?.LaneProvenance:null",o);
 }
 [Fact]public void NodesInLaneSpanAllFourPaths()=>Assert.Equal(4,ValveLanePathTable.NodesInLane(4).Select(n=>n.Path).Distinct().Count());
}
