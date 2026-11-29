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
// The curve, DECODED (n8 17:49): segment i is a cubic Bezier with P0 = pos_i, P1 = pos_i + outTangent_i, P2 = pos_(i+1) +
// inTangent_(i+1), P3 = pos_(i+1) (tangents are OFFSETS); its length is a 100-step chord sum; the knot table T[i] = cumulative
// length / L; Sample(t) finds T[i] <= t < T[i+1] and evaluates the segment at the RAW parameter u = (t - T[i]) / (T[i+1] - T[i])
// (arc-length proportional across segments, NOT within one).
public readonly record struct ValvePathNode(Vector3 Position,Vector3 InTangent,Vector3 OutTangent);
public static class ValveLanePathResampler
{
    public const float MaxSpacing=150;   // citadel_trooper_lane_node_max_spacing (default)
    // n8 19:48 (0x2608740): the segment length is ADAPTIVE (replaces the fixed 100-step chord sum): power-basis cubic in float32,
    // k = 2, 4, 8 ... 128 points, stop at the first pass within 1% (relative) of the previous one; else the 128-point value.
    public const int MaxLengthPoints=128;public const float LengthTolerance=0.01f;
    static Vector3 Bez(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float t){float u=1-t;return u*u*u*a+3*u*u*t*b+3*u*t*t*c+t*t*t*d;}
    static (Vector3 A,Vector3 B,Vector3 C,Vector3 D) Seg(IReadOnlyList<ValvePathNode> n,int i)=>(n[i].Position,n[i].Position+n[i].OutTangent,n[i+1].Position+n[i+1].InTangent,n[i+1].Position);
    public static float SegmentLength(IReadOnlyList<ValvePathNode> n,int i)
    {
        var s=Seg(n,i);
        Vector3 a=s.A,b=3*(s.B-s.A),c=3*(s.A-2*s.B+s.C),d=-s.A+3*s.B-3*s.C+s.D;
        Vector3 Ev(float t)=>a+t*(b+t*(c+t*d));
        float prev=0,len=0;
        for(int k=2;k<=MaxLengthPoints;k*=2)
        {
            float dt=1f/(k-1);len=0;var q=Ev(0);
            for(int j=1;j<k;j++){var r=Ev(j*dt);len+=Vector3.Distance(q,r);q=r;}
            if(len>0&&MathF.Abs(len-prev)/len<LengthTolerance)return len;
            prev=len;
        }
        return len;
    }
    // Sample(t) in LOCAL space, t clamped to [0, 1].
    public static Vector3 Sample(IReadOnlyList<ValvePathNode> n,float[] knots,float t)
    {
        t=Math.Clamp(t,0,1);int i=0;while(i+1<knots.Length-1&&!(t<knots[i+1]))i++;
        float span=knots[i+1]-knots[i];float u=span>0?Math.Clamp((t-knots[i])/span,0,1):0;
        var s=Seg(n,i);return Bez(s.A,s.B,s.C,s.D,u);
    }
    public static float[] Knots(IReadOnlyList<ValvePathNode> n,out float total)
    {
        var lens=new float[n.Count-1];total=0;for(int i=0;i<lens.Length;i++){lens[i]=SegmentLength(n,i);total+=lens[i];}
        var k=new float[n.Count];float c=0;for(int i=0;i<lens.Length;i++){k[i]=total>0?c/total:0;c+=lens[i];}k[^1]=1;return k;
    }
    // Local -> world: origin + scale x rotate(angles) (pitch, yaw, roll in degrees, Source order).
    public static Vector3 ToWorld(Vector3 local,Vector3 origin,Vector3 anglesPyr,float scale)
    {
        var m=Matrix4x4.CreateRotationX(anglesPyr.Z*MathF.PI/180)*Matrix4x4.CreateRotationY(anglesPyr.X*MathF.PI/180)*Matrix4x4.CreateRotationZ(anglesPyr.Y*MathF.PI/180);
        return origin+Vector3.Transform(local*scale,m);
    }
    // n8 19:28 (EXACT): n = ceilf(L / spacing) with L summed in float32; the points are node 0, then t = i / n for
    // i = 1 .. n - 2, then the last node: N = n points (corrects the earlier n + 1). n < 2 keeps both endpoints.
    public static Vector3[] Resample(IReadOnlyList<ValvePathNode> nodes,Vector3 origin,Vector3 anglesPyr,float scale=1,float spacing=MaxSpacing)
    {
        if(nodes.Count<=1)return [];   // k <= 1: dropped
        var knots=Knots(nodes,out float L);if(!(L>0))return [];
        int n=(int)MathF.Ceiling(L/spacing);
        if(n<2)return [ToWorld(nodes[0].Position,origin,anglesPyr,scale),ToWorld(nodes[^1].Position,origin,anglesPyr,scale)];
        var outp=new Vector3[n];
        outp[0]=ToWorld(nodes[0].Position,origin,anglesPyr,scale);
        for(int i=1;i<=n-2;i++)outp[i]=ToWorld(Sample(nodes,knots,i/(float)n),origin,anglesPyr,scale);
        outp[n-1]=ToWorld(nodes[^1].Position,origin,anglesPyr,scale);
        return outp;
    }
    // Team step (0x8a89b0, decoded): team 2 walks index - 1, any other team index + 1.
    public static int Next(int index,int team)=>team==2?index-1:index+1;
}
