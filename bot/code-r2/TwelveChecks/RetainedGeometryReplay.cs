using System.Numerics;
using System.Text.Json;
using MetaBot.Decision.Fixtures;
internal static class RetainedGeometryReplay
{
    internal static void Run(string input,string output)
    {
        using var doc=JsonDocument.Parse(File.ReadAllText(input));var root=doc.RootElement;
        var bounds=root.GetProperty("geometry").GetProperty("bounds").EnumerateArray().Select(e=>(Raw:e,Bounds:Read(e))).ToArray();
        var rows=new List<object>();
        foreach(var snap in root.GetProperty("snaps").EnumerateArray())
        foreach(float radius in new[]{16f,24f,32f,64f,128f})
        {
            var point=P(snap.GetProperty("snapped"));var hits=new List<object>();
            foreach(var (raw,b) in bounds)
            {
                if(!BirthGeometry.TryWorldBox(b,out var lo,out var hi))throw new Exception("retained supported geometry became unavailable");
                if(!BirthGeometry.Overlaps(point,radius,0,100,lo,hi))continue;
                double dx=point.X-b.Origin.X,dy=point.Y-b.Origin.Y,yaw=b.Rotation.Y*Math.PI/180;
                double x=Math.Cos(yaw)*dx+Math.Sin(yaw)*dy,y=-Math.Sin(yaw)*dx+Math.Cos(yaw)*dy;
                bool? localInside=b.Rotation.X==0&&b.Rotation.Z==0&&b.AbsoluteScale==1
                    ?x>=b.Min.X&&x<=b.Max.X&&y>=b.Min.Y&&y<=b.Max.Y&&point.Z-b.Origin.Z>=b.Min.Z&&point.Z-b.Origin.Z<=b.Max.Z:null;
                hits.Add(new{handle=b.Handle,b.Kind,nativeClass=raw.GetProperty("nativeClass").Clone(),designerName=raw.GetProperty("designerName").Clone(),
                    origin=V(b.Origin),min=V(b.Min),max=V(b.Max),rotation=V(b.Rotation),b.AbsoluteScale,b.TriggerBloat,b.SolidType,b.SolidFlags,
                    enclosureMin=V(lo),enclosureMax=V(hi),pointCenterInsideLocalUprightBox=localInside});
            }
            rows.Add(new{seat=snap.GetProperty("seat").Clone(),point=V(point),syntheticRadius=radius,syntheticMinZ=0,syntheticMaxZ=100,hits});
        }
        var blocker=bounds.Single(e=>e.Bounds.Handle==2365589515).Bounds;var pose=P(root.GetProperty("firstReadyPose").GetProperty("detail").GetProperty("actualReadyPose"));
        if(!BirthGeometry.TryWorldBox(blocker,out var min,out var max))throw new Exception("district unsupported");
        var result=new{source=root.GetProperty("source").Clone(),sourceSha256=root.GetProperty("sourceSha256").Clone(),method="actual BirthGeometry.TryWorldBox/Overlaps compiled from this candidate; native-free",
            firstBlocker=new{handle=blocker.Handle,bodyPose=V(pose),enclosureMin=V(min),enclosureMax=V(max),southFaceGap=min.Y-pose.Y,
                conditionalMaximumRadiusBefore16Margin=min.Y-pose.Y-16,overlapWithSyntheticRadius30=BirthGeometry.Overlaps(pose,30,0,100,min,max)},
            rows,scope="snap poses and synthetic body radii/heights; remaining enclosure vetoes are not mesh-contact or complete-trigger-coverage proof; no live APIs"};
        File.WriteAllText(output,JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");
        Console.WriteLine($"PASS actual-helper replay: {bounds.Length} bounds x12snap points x5labelled radii; first blocker gap={min.Y-pose.Y:F3}u; output={output}");
    }
    private static Vector3 P(JsonElement e)=>new(e.GetProperty("x").GetSingle(),e.GetProperty("y").GetSingle(),e.GetProperty("z").GetSingle());
    private static object V(Vector3 p)=>new{x=p.X,y=p.Y,z=p.Z};
    private static BirthBounds Read(JsonElement e)=>new(e.GetProperty("handle").GetUInt32(),e.GetProperty("Kind").GetString()!,P(e.GetProperty("origin")),P(e.GetProperty("min")),P(e.GetProperty("max")),P(e.GetProperty("rotation")),e.GetProperty("AbsoluteScale").GetSingle(),e.GetProperty("TriggerBloat").GetSingle(),e.GetProperty("SolidType").GetInt32(),e.GetProperty("SolidFlags").GetInt32());
}
