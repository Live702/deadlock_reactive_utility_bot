using System.Numerics;
using System.Security.Cryptography;
using System.Text.Json;
using MetaBot.Decision.Fixtures;
using MetaBot.Model;

// Native-free acceptance of one previously recorded point, not a new nav query.
internal static class RecordedBirthReplay
{
    internal static void Run(string captureFile,string profileFile,string output)
    {
        using var capture=JsonDocument.Parse(File.ReadAllText(captureFile));
        using var profile=JsonDocument.Parse(File.ReadAllText(profileFile));
        string folder=Path.GetDirectoryName(Path.GetFullPath(profileFile))!;
        using var laneFile=JsonDocument.Parse(File.ReadAllText(Path.Combine(folder,"lane-selected.json")));
        using var pins=JsonDocument.Parse(File.ReadAllText(Path.Combine(folder,"approved-ground-fixture.json")));
        var ground=ActorGroundReference.FromJson(File.ReadAllText(Path.Combine(folder,"classifier-ground-reference-v3.json")));
        var lanes=laneFile.RootElement.GetProperty("lanes").EnumerateArray().ToDictionary(l=>l.GetProperty("lane").GetInt32(),
            l=>new LaneGeometry(l.GetProperty("lane").GetInt32(),l.GetProperty("teamAtStart").GetInt32(),l.GetProperty("points").EnumerateArray().Select(P),"frozen profile lane"));
        var seats=profile.RootElement.GetProperty("seats").EnumerateArray().ToArray();
        var first=seats.Single(e=>e.GetProperty("team").GetInt32()==2&&e.GetProperty("lane").GetInt32()==1&&e.GetProperty("ordinal").GetInt32()==0);
        var seed=A(first.GetProperty("xyz"));
        var pin=pins.RootElement.GetProperty("pins").EnumerateArray().Single(e=>e.GetProperty("lane").GetInt32()==1&&e.GetProperty("snapId").GetInt32()==21&&e.GetProperty("areaId").GetInt32()==31514);
        var snapped=P(pin.GetProperty("point"));
        float displacement=Vector3.Distance(seed,snapped);
        if(displacement>50)throw new Exception("recorded snap exceeds existing50u displacement veto");
        var guardian=ground.Guardian(1,2)??throw new Exception("missing Guardian reference");
        float progress=lanes[1].ProjectXY(snapped,2).Progress,guardianProgress=lanes[1].ProjectXY(guardian,2).Progress;
        float rail=ground.RailDistance(1,snapped),height=MathF.Abs(snapped.Z-guardian.Z);
        if(!GroundHoldPolicy.Valid(progress,guardianProgress)||rail<=100||height>150)throw new Exception("recorded snap fails existing own-side/rail/height veto");
        var records=capture.RootElement.GetProperty("records");
        var geometry=records.GetProperty("N5_TWELVE_GEOMETRY").GetProperty("data");
        var rows=new List<object>();int count=geometry.GetProperty("bounds").GetArrayLength();
        foreach(var body in new[]{(R:16f,Min:0f,Max:100f),(R:24f,Min:0f,Max:100f),(R:32f,Min:0f,Max:100f),(R:64f,Min:0f,Max:100f),(R:128f,Min:0f,Max:100f),(R:128f,Min:-50f,Max:150f)})
        {
            int ownExcluded=0,otherExcluded=0,checkedBounds=0;
            foreach(var e in geometry.GetProperty("bounds").EnumerateArray())
            {
                string? cls=e.GetProperty("nativeClass").GetString(),designer=e.GetProperty("designerName").GetString();
                int? team=e.TryGetProperty("team",out var t)&&t.ValueKind==JsonValueKind.Number?t.GetInt32():null;
                if(BirthGeometry.IsRenderingVolume(cls,designer)||BirthGeometry.IsMapDistrict(cls,designer)){otherExcluded++;continue;}
                if(BirthGeometry.IsOwnTeamDetector(cls,designer,team,2)){ownExcluded++;continue;}
                var b=new BirthBounds(e.GetProperty("handle").GetUInt32(),e.GetProperty("Kind").GetString()!,P(e.GetProperty("origin")),P(e.GetProperty("min")),P(e.GetProperty("max")),P(e.GetProperty("rotation")),e.GetProperty("AbsoluteScale").GetSingle(),e.GetProperty("TriggerBloat").GetSingle(),e.GetProperty("SolidType").GetInt32(),e.GetProperty("SolidFlags").GetInt32());
                if(!BirthGeometry.TryWorldBox(b,out var lo,out var hi))throw new Exception($"unsupported retained geometry {b.Handle}");
                if(BirthGeometry.Overlaps(snapped,body.R,body.Min,body.Max,lo,hi))throw new Exception($"retained geometry overlap {b.Handle}");
                checkedBounds++;
            }
            rows.Add(new{syntheticRadius=body.R,syntheticMinimumZ=body.Min,syntheticMaximumZ=body.Max,checkedBounds,ownExcluded,otherExcluded,overlaps=0});
        }
        foreach(var seat in seats.Where(e=>!(e.GetProperty("team").GetInt32()==2&&e.GetProperty("lane").GetInt32()==1&&e.GetProperty("ordinal").GetInt32()==0)))
            if(!BirthSeparation.Clear(snapped,128,A(seat.GetProperty("xyz")),128))throw new Exception("synthetic128u pair clearance failed");
        string Hash(string path)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
        var result=new{capture=capture.RootElement.GetProperty("source").GetString(),captureSha256=Hash(captureFile),profileSha256=Hash(profileFile),
            recordedNav=new{probe=pins.RootElement.GetProperty("probeRun").GetString(),probeSha256=pins.RootElement.GetProperty("rawProbeSHA256").GetString(),snapId=21,areaId=31514},
            seat="leash-2-1",seed=V(seed),recordedSnap=V(snapped),displacement,maximumDisplacement=50,progress,guardianProgress,ownSideMargin=guardianProgress-150-progress,railDistance=rail,heightDifference=height,
            capturedBounds=count,unknownRecords=geometry.GetProperty("unknown").GetArrayLength(),rows,pairClearAtSynthetic128=true,
            scope="recorded native point and actual candidate model helpers; synthetic body envelopes; no new nav query, native hull, touch or full twelve-seat birth proof"};
        File.WriteAllText(output,JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");
        Console.WriteLine($"PASS leash-2-1 recorded snap/own-side/ground-height/rail; {count} captured bounds x6 synthetic envelopes; eleven synthetic pairs; native-free");
    }
    private static Vector3 P(JsonElement e)=>new(e.GetProperty("x").GetSingle(),e.GetProperty("y").GetSingle(),e.GetProperty("z").GetSingle());
    private static Vector3 A(JsonElement e)=>new(e[0].GetSingle(),e[1].GetSingle(),e[2].GetSingle());
    private static object V(Vector3 p)=>new{x=p.X,y=p.Y,z=p.Z};
}
