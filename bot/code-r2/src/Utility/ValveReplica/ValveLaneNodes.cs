using System.Numerics;
namespace Bot.Utility.ValveReplica;
// The replica's lane-path nodes from the map's own CLaneMarkerPath entities (captured by N5_NATIVE_LANE_MARKERS), replacing
// the recorded lane-selected.json centerlines (the laneNodes SUBSTITUTE). Per lane, the markers are ordered by m_iPath (the
// marker's path index; INTERPRETED as the order along the lane, pending n8), then oriented so the first node is nearest to
// team 2's base. Lanes with fewer than 2 markers are dropped.
public readonly record struct ValveLaneMarker(int Index,int Lane,int Path,Vector3 Position);
public static class ValveLaneNodes
{
    public const string Provenance="NativeRead:CLaneMarkerPath";
    public static IReadOnlyDictionary<int,Vector3[]> FromMarkers(IEnumerable<ValveLaneMarker> markers,Vector3 team2Base)
    {
        var lanes=new Dictionary<int,Vector3[]>();
        foreach(var g in markers.GroupBy(m=>m.Lane))
        {
            var nodes=g.OrderBy(m=>m.Path).ThenBy(m=>m.Index).Select(m=>m.Position).ToArray();
            if(nodes.Length<2)continue;
            if(Vector3.DistanceSquared(nodes[^1],team2Base)<Vector3.DistanceSquared(nodes[0],team2Base))Array.Reverse(nodes);
            lanes[g.Key]=nodes;
        }
        return lanes;
    }
}
