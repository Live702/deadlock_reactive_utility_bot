using System.Numerics;
using System.Text.Json;
using System.Text.Json.Nodes;
using MetaBot.Decision.Fixtures;
using MetaBot.Model;
internal static class RetainedGeometryReplay
{
    internal static void RunProfile(string input,string profile,string output)
    {
        var root=JsonNode.Parse(File.ReadAllText(input))!.AsObject();
        using var config=JsonDocument.Parse(File.ReadAllText(profile));
        if(config.RootElement.GetProperty("map").GetString()!="dl_midtown")throw new Exception("profile map mismatch");
        string folder=Path.GetDirectoryName(Path.GetFullPath(profile))!;
        using var laneFile=JsonDocument.Parse(File.ReadAllText(Path.Combine(folder,"lane-selected.json")));
        var lanes=laneFile.RootElement.GetProperty("lanes").EnumerateArray().ToDictionary(l=>l.GetProperty("lane").GetInt32(),
            l=>new LaneGeometry(l.GetProperty("lane").GetInt32(),l.GetProperty("teamAtStart").GetInt32(),l.GetProperty("points").EnumerateArray().Select(P),"existing public lane for preflight"));
        var ground=ActorGroundReference.FromJson(File.ReadAllText(Path.Combine(folder,"classifier-ground-reference-v3.json")));
        var snapshots=new JsonArray();var unique=new HashSet<(int,int,int)>();
        foreach(var entry in config.RootElement.GetProperty("seats").EnumerateArray())
        {
            int team=entry.GetProperty("team").GetInt32(),lane=entry.GetProperty("lane").GetInt32(),ordinal=entry.GetProperty("ordinal").GetInt32();
            if(!unique.Add((team,lane,ordinal)))throw new Exception("duplicate proposal seat");
            var xyz=entry.GetProperty("xyz");
            var point=new Vector3(xyz[0].GetSingle(),xyz[1].GetSingle(),xyz[2].GetSingle());
            var guardian=ground.Guardian(lane,team)??throw new Exception("missing public Guardian");
            if(!GroundHoldPolicy.Valid(lanes[lane].ProjectXY(point,team).Progress,lanes[lane].ProjectXY(guardian,team).Progress)||ground.RailDistance(lane,point)<=100||MathF.Abs(point.Z-guardian.Z)>150)
                throw new Exception($"existing own-side/ground/rail guard rejects proposal {team}/{lane}/{ordinal}");
            snapshots.Add(new JsonObject{["seat"]=new JsonObject{["Team"]=team,["Lane"]=lane,["Ordinal"]=ordinal},
                ["proposed"]=new JsonObject{["x"]=xyz[0].GetSingle(),["y"]=xyz[1].GetSingle(),["z"]=xyz[2].GetSingle()},
                ["proposalSource"]=entry.GetProperty("source").GetString()});
        }
        if(unique.Count!=12)throw new Exception("exactly12 proposals required");
        root["snaps"]=snapshots;root["proposalProfile"]=profile;
        root["proposalScope"]="fixed profile seeds, NOT native snaps; captured team fields never invented; runtime nav and actual bodies still required";
        string generated=output+".input.json";File.WriteAllText(generated,root.ToJsonString(new JsonSerializerOptions{WriteIndented=true}));
        Run(generated,output);
    }
    internal static void Run(string input,string output)
    {
        using var doc=JsonDocument.Parse(File.ReadAllText(input));var root=doc.RootElement;
        var allBounds=root.GetProperty("geometry").GetProperty("bounds").EnumerateArray().Select(e=>(Raw:e,Bounds:Read(e))).ToArray();
        bool Excluded(JsonElement e)=>BirthGeometry.IsRenderingVolume(e.GetProperty("nativeClass").GetString(),e.GetProperty("designerName").GetString())||BirthGeometry.IsMapDistrict(e.GetProperty("nativeClass").GetString(),e.GetProperty("designerName").GetString());
        var bounds=allBounds.Where(e=>!Excluded(e.Raw)).ToArray();
        var rows=new List<object>();
        foreach(var snap in root.GetProperty("snaps").EnumerateArray())
        foreach(float radius in new[]{16f,24f,32f,64f,128f})
        {
            bool proposed=snap.TryGetProperty("proposed",out var proposal);
            var point=P(proposed?proposal:snap.GetProperty("snapped"));var hits=new List<object>();
            int birthTeam=snap.GetProperty("seat").GetProperty("Team").GetInt32();
            foreach(var (raw,b) in bounds)
            {
                int? team=raw.TryGetProperty("team",out var nativeTeam)&&nativeTeam.ValueKind==JsonValueKind.Number?nativeTeam.GetInt32():null;
                if(BirthGeometry.IsOwnTeamDetector(raw.GetProperty("nativeClass").GetString(),raw.GetProperty("designerName").GetString(),team,birthTeam))continue;
                if(!BirthGeometry.TryWorldBox(b,out var lo,out var hi))throw new Exception("retained supported geometry became unavailable");
                if(!BirthGeometry.Overlaps(point,radius,0,100,lo,hi))continue;
                double dx=point.X-b.Origin.X,dy=point.Y-b.Origin.Y,yaw=b.Rotation.Y*Math.PI/180;
                double x=Math.Cos(yaw)*dx+Math.Sin(yaw)*dy,y=-Math.Sin(yaw)*dx+Math.Cos(yaw)*dy;
                bool? localInside=b.Rotation.X==0&&b.Rotation.Z==0&&b.AbsoluteScale==1
                    ?x>=b.Min.X&&x<=b.Max.X&&y>=b.Min.Y&&y<=b.Max.Y&&point.Z-b.Origin.Z>=b.Min.Z&&point.Z-b.Origin.Z<=b.Max.Z:null;
                hits.Add(new{handle=b.Handle,b.Kind,team,nativeClass=raw.GetProperty("nativeClass").Clone(),designerName=raw.GetProperty("designerName").Clone(),
                    origin=V(b.Origin),min=V(b.Min),max=V(b.Max),rotation=V(b.Rotation),b.AbsoluteScale,b.TriggerBloat,b.SolidType,b.SolidFlags,
                    enclosureMin=V(lo),enclosureMax=V(hi),pointCenterInsideLocalUprightBox=localInside});
            }
            rows.Add(new{seat=snap.GetProperty("seat").Clone(),point=V(point),pointSource=proposed?"new fixed seed proposal; native snap unverified":"retained native snap",syntheticRadius=radius,syntheticMinZ=0,syntheticMaxZ=100,hits});
        }
        var blocker=allBounds.Single(e=>e.Bounds.Handle==2365589515).Bounds;var pose=P(root.GetProperty("firstReadyPose").GetProperty("detail").GetProperty("actualReadyPose"));
        if(!BirthGeometry.TryWorldBox(blocker,out var min,out var max))throw new Exception("district unsupported");
        var result=new{source=root.GetProperty("source").Clone(),sourceSha256=root.GetProperty("sourceSha256").Clone(),method="actual BirthGeometry.TryWorldBox/Overlaps compiled from this candidate; native-free",
            firstBlocker=new{handle=blocker.Handle,bodyPose=V(pose),enclosureMin=V(min),enclosureMax=V(max),southFaceGap=min.Y-pose.Y,
                conditionalMaximumRadiusBefore16Margin=min.Y-pose.Y-16,overlapWithSyntheticRadius30=BirthGeometry.Overlaps(pose,30,0,100,min,max)},
            excluded=allBounds.Where(e=>Excluded(e.Raw)).Select(e=>new{handle=e.Bounds.Handle,nativeClass=e.Raw.GetProperty("nativeClass").Clone(),designerName=e.Raw.GetProperty("designerName").Clone()}).ToArray(),
            rows,scope="capture snaps or explicitly labelled new proposals, with synthetic body radii/heights; no native nav/contact/whole-volume proof; no live APIs"};
        File.WriteAllText(output,JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");
        Console.WriteLine($"PASS actual-helper replay: {bounds.Length} bounds x12snap points x5labelled radii; first blocker gap={min.Y-pose.Y:F3}u; output={output}");
    }
    private static Vector3 P(JsonElement e)=>new(e.GetProperty("x").GetSingle(),e.GetProperty("y").GetSingle(),e.GetProperty("z").GetSingle());
    private static object V(Vector3 p)=>new{x=p.X,y=p.Y,z=p.Z};
    private static BirthBounds Read(JsonElement e)=>new(e.GetProperty("handle").GetUInt32(),e.GetProperty("Kind").GetString()!,P(e.GetProperty("origin")),P(e.GetProperty("min")),P(e.GetProperty("max")),P(e.GetProperty("rotation")),e.GetProperty("AbsoluteScale").GetSingle(),e.GetProperty("TriggerBloat").GetSingle(),e.GetProperty("SolidType").GetInt32(),e.GetProperty("SolidFlags").GetInt32());
}
