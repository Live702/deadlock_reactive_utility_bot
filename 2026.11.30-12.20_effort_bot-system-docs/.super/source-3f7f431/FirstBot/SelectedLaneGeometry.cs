using System.Numerics;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.Model;

internal static class SelectedLaneGeometry
{
    internal static IReadOnlyDictionary<int,LaneGeometry>? Load()
    {
        using var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("MetaBot.SelectedLaneGeometry");
        if(stream==null)return null;
        using var bytes=new MemoryStream();stream.CopyTo(bytes);var data=bytes.ToArray();
        using var doc=JsonDocument.Parse(data);var root=doc.RootElement;
        if(root.GetProperty("map").GetString()!=Server.MapName || !root.GetProperty("nativeDiagnosisComplete").GetBoolean())
            throw new InvalidOperationException("Selected map geometry lacks a completed matching-map diagnosis");
        var lanes=new Dictionary<int,LaneGeometry>();
        foreach(var lane in root.GetProperty("lanes").EnumerateArray())
        {
            int id=lane.GetProperty("lane").GetInt32();
            if(id is not(1 or 4 or 6) || lane.GetProperty("kind").GetString()!="ground-lane-centerline")throw new InvalidOperationException("Unexpected lane geometry identity");
            var points=lane.GetProperty("points").EnumerateArray().Select(p=>new Vector3(p.GetProperty("x").GetSingle(),p.GetProperty("y").GetSingle(),p.GetProperty("z").GetSingle())).ToArray();
            string provenance=lane.GetProperty("provenance").GetString()??throw new InvalidOperationException("Missing provenance");
            lanes.Add(id,new(id,lane.GetProperty("teamAtStart").GetInt32(),points,provenance));
        }
        if(lanes.Count!=3)throw new InvalidOperationException("All three lane centerlines required atomically");
        string sha=Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant();
        foreach(var lane in root.GetProperty("lanes").EnumerateArray())
        {
            int id=lane.GetProperty("lane").GetInt32();
            Console.WriteLine("N5_LANE_GEOMETRY_SELECTED "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,lane=id,sha256=sha,
                selection=lane.GetProperty("selection"),provenance=lanes[id].Provenance,pointCount=lane.GetProperty("points").GetArrayLength(),
                authority="n2 01.25.11 native alignment or fitted-trajectory fallback; static diagnostic map geometry"}));
            int index=0;
            foreach(var point in lane.GetProperty("points").EnumerateArray())
                Console.WriteLine("N5_LANE_GEOMETRY_POINT "+JsonSerializer.Serialize(new{lane=id,index=index++,point}));
        }
        return lanes;
    }
}
