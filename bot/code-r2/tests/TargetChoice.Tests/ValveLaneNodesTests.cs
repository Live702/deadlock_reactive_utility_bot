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
