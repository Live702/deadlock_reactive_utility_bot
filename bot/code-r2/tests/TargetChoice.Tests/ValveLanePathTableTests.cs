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
   Assert.Equal(p.GetProperty("n").GetInt32()+1,pts.Length);
   foreach(var kv in p.GetProperty("pts").EnumerateObject())
   {
    var e=kv.Value.EnumerateArray().Select(x=>x.GetSingle()).ToArray();
    Assert.True(Vector3.Distance(pts[int.Parse(kv.Name)],new(e[0],e[1],e[2]))<0.05f,$"{p} {kv.Name}");
   }
  }
 }
 // Validation on runs 150 / 152 / 153 (n7 18:5x, offline): node counts match Valve's quantized stands on 10 of 12 paths; lane 1
 // paths 1 and 3 quantize at n - 1 (open, n8 to decode AddLanePath's count). Pinned so a change is visible.
 [Theory]
 [InlineData(1,0,173)][InlineData(1,2,170)][InlineData(4,0,111)][InlineData(4,1,112)][InlineData(4,2,112)][InlineData(4,3,112)]
 [InlineData(6,0,165)][InlineData(6,1,166)][InlineData(6,2,166)][InlineData(6,3,166)]
 public void NodeCountMatchesValveOnTheValidatedPaths(int lane,int path,int n)=>Assert.Equal(n+1,ValveLanePathTable.Resampled(lane,path).Length);
 [Theory][InlineData(1,1,171,170)][InlineData(1,3,172,171)]
 public void TwoLaneOnePathsAreOffByOneAgainstValve(int lane,int path,int ours,int valve)
 {Assert.Equal(ours+1,ValveLanePathTable.Resampled(lane,path).Length);Assert.Equal(1,ours-valve);}
 [Fact]public void NodesInLaneSpanAllFourPaths()=>Assert.Equal(4,ValveLanePathTable.NodesInLane(4).Select(n=>n.Path).Distinct().Count());
}
