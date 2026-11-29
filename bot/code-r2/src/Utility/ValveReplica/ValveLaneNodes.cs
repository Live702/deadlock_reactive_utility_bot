using System.Numerics;
namespace Bot.Utility.ValveReplica;
// SUPERSEDED for identity (n2 / n1 17:4x): lane nodes are the RESAMPLED PATH POINTS of each lane_marker_path, not the marker
// entities' positions. FromMarkers stays only as a coarse fallback; ValveLanePathResampler (below) is the n8 17:38 recipe.
// The replica's lane-path nodes from the map's own CLaneMarkerPath entities (captured by N5_NATIVE_LANE_MARKERS).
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

// n8 spec 2026.11.28-17.38 (lane-node resampling): each lane_marker_path's spawn keyvalue pathNodes gives k nodes (local
// position, in-tangent, out-tangent). AddLanePath builds a curve through them, n = ceil(L / spacing) with spacing =
// citadel_trooper_lane_node_max_spacing (150), and stores n + 1 points: node 0 exactly, curve(i / n) for i = 1 .. n - 1, and
// the last node exactly; local -> world by the entity's origin, uniform scale and rotation. Stored once per (lane, path), no
// per-team copy; team 2 steps index - 1, team 3 index + 1.
// INTERPRETED until the engine curve (0x18260af20 / 0x1826090a0) is decoded: a cubic Bezier per segment with control points
// p_i, p_i + out_i, p_(i+1) + in_(i+1) (the Hammer path tangents), t taken as the ARC-LENGTH fraction (sampled numerically).
public readonly record struct ValvePathNode(Vector3 Position,Vector3 InTangent,Vector3 OutTangent);
public static class ValveLanePathResampler
{
    public const float MaxSpacing=150;   // citadel_trooper_lane_node_max_spacing (default)
    const int SegmentSteps=64;
    static Vector3 Bez(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float t){float u=1-t;return u*u*u*a+3*u*u*t*b+3*u*t*t*c+t*t*t*d;}
    // Local -> world: origin + scale x rotate(angles) (pitch, yaw, roll in degrees, Source order).
    public static Vector3 ToWorld(Vector3 local,Vector3 origin,Vector3 anglesPyr,float scale)
    {
        var m=Matrix4x4.CreateRotationX(anglesPyr.Z*MathF.PI/180)*Matrix4x4.CreateRotationY(anglesPyr.X*MathF.PI/180)*Matrix4x4.CreateRotationZ(anglesPyr.Y*MathF.PI/180);
        return origin+Vector3.Transform(local*scale,m);
    }
    public static Vector3[] Resample(IReadOnlyList<ValvePathNode> nodes,Vector3 origin,Vector3 anglesPyr,float scale=1,float spacing=MaxSpacing)
    {
        if(nodes.Count<=1)return [];   // k <= 1: dropped
        // Dense polyline along the curve, with cumulative arc length.
        var pts=new List<Vector3>{nodes[0].Position};
        for(int s=0;s+1<nodes.Count;s++)
        {
            Vector3 a=nodes[s].Position,b=a+nodes[s].OutTangent,d=nodes[s+1].Position,c=d+nodes[s+1].InTangent;
            for(int k=1;k<=SegmentSteps;k++)pts.Add(Bez(a,b,c,d,k/(float)SegmentSteps));
        }
        var cum=new float[pts.Count];for(int i=1;i<pts.Count;i++)cum[i]=cum[i-1]+Vector3.Distance(pts[i-1],pts[i]);
        float L=cum[^1];if(!(L>0))return [];
        int n=(int)MathF.Ceiling(L/spacing);
        var outp=new Vector3[n+1];
        outp[0]=ToWorld(nodes[0].Position,origin,anglesPyr,scale);
        int j=1;
        for(int i=1;i<n;i++)
        {
            float target=L*i/n;while(j<cum.Length-1&&cum[j]<target)j++;
            float seg=cum[j]-cum[j-1];float f=seg>0?(target-cum[j-1])/seg:0;
            outp[i]=ToWorld(Vector3.Lerp(pts[j-1],pts[j],f),origin,anglesPyr,scale);
        }
        outp[n]=ToWorld(nodes[^1].Position,origin,anglesPyr,scale);
        return outp;
    }
    // Team step (0x8a89b0, decoded): team 2 walks index - 1, any other team index + 1.
    public static int Next(int index,int team)=>team==2?index-1:index+1;
}
