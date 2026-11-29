using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// laneNodes from the map's CLaneMarkerPath entities (n1 17:3x: no SUBSTITUTE provenance).
public class ValveLaneNodesTests
{
 [Fact]public void MarkersAreGroupedByLaneOrderedByPathAndOrientedFromTeam2()
 {
  ValveLaneMarker[] m=[new(10,4,2,new(0,0,0)),new(11,4,0,new(0,8000,0)),new(12,4,1,new(0,4000,0)),new(13,6,0,new(5000,-8000,0)),new(14,6,1,new(5000,0,0)),new(15,1,0,new(-5000,0,0))];
  var l=ValveLaneNodes.FromMarkers(m,new(0,-9500,0));
  Assert.Equal([new(0,0,0),new(0,4000,0),new(0,8000,0)],l[4]);     // path 0..2 runs from team 3, so reversed
  Assert.Equal([new(5000,-8000,0),new(5000,0,0)],l[6]);
  Assert.False(l.ContainsKey(1));                                   // a single marker is not a lane
 }
 [Fact]public void TheCaptureIsObserveOnlyAndUsesTheSchemaClass()
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  var s=File.ReadAllText(Path.Combine(root!.FullName,"FirstBot","NativeObserveExtras.cs"));
  Assert.Contains("e.Schema is Schema.CLaneMarkerPath m",s);Assert.Contains("m.m_iLane,m.m_iPath",s);Assert.Contains("\"N5_NATIVE_LANE_MARKERS\"",s);
  Assert.Equal("NativeRead:CLaneMarkerPath",ValveLaneNodes.Provenance);
 }
}
// n8 17:38: lane nodes = resampled path points (n + 1, endpoints exact, spacing <= 150).
public class ValveLanePathResamplerTests
{
 static ValvePathNode N(float x,float y)=>new(new(x,y,0),Vector3.Zero,Vector3.Zero);
 [Fact]public void AStraightPathGivesCeilLOver150PlusOnePointsWithExactEndpoints()
 {
  var p=ValveLanePathResampler.Resample([N(0,0),N(1000,0)],Vector3.Zero,Vector3.Zero);
  Assert.Equal(8,p.Length);                                   // L = 1000 -> n = ceil(6.67) = 7 -> 8 points
  Assert.Equal(Vector3.Zero,p[0]);Assert.Equal(new Vector3(1000,0,0),p[^1]);
  for(int i=1;i<p.Length;i++)Assert.True(Vector3.Distance(p[i-1],p[i])<=150.01f);
  Assert.Equal(1000/7f,p[1].X,1);                             // uniform arc-length spacing
 }
 [Fact]public void ShortOrSinglePathsAreDropped()
 {Assert.Empty(ValveLanePathResampler.Resample([N(0,0)],Vector3.Zero,Vector3.Zero));Assert.Empty(ValveLanePathResampler.Resample([N(5,5),N(5,5)],Vector3.Zero,Vector3.Zero));}
 [Fact]public void PointsAreTransformedToWorldByTheEntityOrigin()
 {var p=ValveLanePathResampler.Resample([N(0,0),N(100,0)],new(500,-200,30),Vector3.Zero);Assert.Equal(new Vector3(500,-200,30),p[0]);Assert.Equal(new Vector3(600,-200,30),p[^1]);}
 [Fact]public void YawRotatesLocalPoints()
 {var p=ValveLanePathResampler.Resample([N(0,0),N(100,0)],Vector3.Zero,new(0,90,0));Assert.Equal(0,p[^1].X,2);Assert.Equal(100,MathF.Abs(p[^1].Y),2);}
 [Fact]public void TeamTwoStepsDownTheIndexTeamThreeUp()
 {Assert.Equal(4,ValveLanePathResampler.Next(5,2));Assert.Equal(6,ValveLanePathResampler.Next(5,3));}
}
