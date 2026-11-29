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
 // n8 19:28: N = n = ceilf(L / 150) points: node 0, t = i / n for i = 1 .. n - 2, then the last node (t = (n-1)/n is skipped).
 [Fact]public void AStraightPathGivesCeilLOver150PointsWithExactEndpoints()
 {
  var p=ValveLanePathResampler.Resample([N(0,0),N(1000,0)],Vector3.Zero,Vector3.Zero);
  Assert.Equal(7,p.Length);                                   // L = 1000 -> n = ceil(6.67) = 7 -> 7 points
  var knots=ValveLanePathResampler.Knots([N(0,0),N(1000,0)],out _);
  Assert.Equal(ValveLanePathResampler.Sample([N(0,0),N(1000,0)],knots,5/7f),p[5]);   // the last interior point is t = (n-2)/n
  Assert.Equal(Vector3.Zero,p[0]);Assert.Equal(new Vector3(1000,0,0),p[^1]);
  // Zero tangents: the Bezier eases in and out, and with RAW u inside the segment (n8 17:49) the spacing is uneven.
  Assert.True(p[1].X<1000/7f-5,$"raw u puts the first interior point at {p[1].X}, short of the arc-length 142.9");
 }
 [Fact]public void ShortOrSinglePathsAreDropped()
 {
  Assert.Empty(ValveLanePathResampler.Resample([N(0,0)],Vector3.Zero,Vector3.Zero));
  // Identical nodes: the float chord sum is ~1e-6, not exactly 0 (as in Valve's own float maths); every point is the node.
  Assert.All(ValveLanePathResampler.Resample([N(5,5),N(5,5)],Vector3.Zero,Vector3.Zero),q=>Assert.Equal(5,q.X,3));
 }
 [Fact]public void PointsAreTransformedToWorldByTheEntityOrigin()
 {var p=ValveLanePathResampler.Resample([N(0,0),N(100,0)],new(500,-200,30),Vector3.Zero);Assert.Equal(new Vector3(500,-200,30),p[0]);Assert.Equal(new Vector3(600,-200,30),p[^1]);}
 [Fact]public void YawRotatesLocalPoints()
 {var p=ValveLanePathResampler.Resample([N(0,0),N(100,0)],Vector3.Zero,new(0,90,0));Assert.Equal(0,p[^1].X,2);Assert.Equal(100,MathF.Abs(p[^1].Y),2);}
 // n8 17:49: knots by arc length across segments, RAW u inside one: a segment with uneven Bezier speed samples unevenly.
 [Fact]public void KnotsAreArcLengthAcrossSegmentsAndURawWithin()
 {
  ValvePathNode[] two=[N(0,0),N(100,0),N(400,0)];   // segment lengths 100 and 300
  var k=ValveLanePathResampler.Knots(two,out float L);Assert.Equal(400,L,1);Assert.Equal(0,k[0]);Assert.Equal(.25f,k[1],3);Assert.Equal(1,k[2]);
  Assert.Equal(100,ValveLanePathResampler.Sample(two,k,.25f).X,1);
  // One segment with handles pulled toward the start: u = 0.5 is NOT the arc-length midpoint.
  ValvePathNode[] bent=[new(new(0,0,0),Vector3.Zero,new(0,0,0)),new(new(300,0,0),new(-290,0,0),Vector3.Zero)];
  var kb=ValveLanePathResampler.Knots(bent,out _);var mid=ValveLanePathResampler.Sample(bent,kb,.5f);
  Assert.True(MathF.Abs(mid.X-150)>5,$"raw u gives {mid.X}, not the arc-length midpoint 150");
 }
 [Fact]public void SegmentLengthIsA100StepChordSum()
  =>Assert.Equal(100,ValveLanePathResampler.SegmentLength([N(0,0),N(100,0)],0),3);
 [Fact]public void TeamTwoStepsDownTheIndexTeamThreeUp()
 {Assert.Equal(4,ValveLanePathResampler.Next(5,2));Assert.Equal(6,ValveLanePathResampler.Next(5,3));}
}
