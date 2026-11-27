using System.Numerics;
using System.Security.Cryptography;
using System.Text.Json;
using MetaBot.Decision.Fixtures;
using MetaBot.Model;

internal static class RecordedRosterReplay
{
    internal static void Run(string captureFile,string profileFile,string provenanceFile,string contextRoot,string output)
    {
        using var capture=JsonDocument.Parse(File.ReadAllText(captureFile));
        using var profile=JsonDocument.Parse(File.ReadAllText(profileFile));
        using var provenance=JsonDocument.Parse(File.ReadAllText(provenanceFile));
        string folder=Path.GetDirectoryName(Path.GetFullPath(profileFile))!;
        using var laneFile=JsonDocument.Parse(File.ReadAllText(Path.Combine(folder,"lane-selected.json")));
        var ground=ActorGroundReference.FromJson(File.ReadAllText(Path.Combine(folder,"classifier-ground-reference-v3.json")));
        var lanes=laneFile.RootElement.GetProperty("lanes").EnumerateArray().ToDictionary(l=>l.GetProperty("lane").GetInt32(),l=>new LaneGeometry(l.GetProperty("lane").GetInt32(),l.GetProperty("teamAtStart").GetInt32(),l.GetProperty("points").EnumerateArray().Select(P),"frozen selected lane"));
        var seats=profile.RootElement.GetProperty("seats").EnumerateArray().ToArray();
        var recorded=provenance.RootElement.GetProperty("rows").EnumerateArray().ToDictionary(Key);
        if(seats.Length!=12||recorded.Count!=12||seats.Select(Key).Distinct().Count()!=12||seats.Any(s=>!recorded.ContainsKey(Key(s))))throw new Exception("twelve unique recorded seat identities required");
        var sourceLines=new Dictionary<(string,int),string>();
        foreach(var group in recorded.Values.GroupBy(r=>r.GetProperty("evidence").GetProperty("source").GetString()!))
        {
            string path=Path.Combine(contextRoot,group.Key);var wanted=group.Select(r=>r.GetProperty("evidence").GetProperty("line").GetInt32()).ToHashSet();
            string hash=Hash(path);if(group.Any(r=>r.GetProperty("evidence").GetProperty("sourceSha256").GetString()!=hash))throw new Exception("raw source hash mismatch");
            int line=0;foreach(string text in File.ReadLines(path)){line++;if(wanted.Contains(line))sourceLines.Add((group.Key,line),text);}
        }
        var geometry=capture.RootElement.GetProperty("records").GetProperty("N5_TWELVE_GEOMETRY").GetProperty("data");
        var bounds=geometry.GetProperty("bounds").EnumerateArray().ToArray();var rows=new List<object>();var poses=new List<Vector3>();
        foreach(var seat in seats)
        {
            var key=Key(seat);var row=recorded[key];var evidence=row.GetProperty("evidence");var seed=A(seat.GetProperty("xyz"));
            string raw=sourceLines[(evidence.GetProperty("source").GetString()!,evidence.GetProperty("line").GetInt32())];string kind=evidence.GetProperty("kind").GetString()!;
            if(!raw.StartsWith(kind+" ",StringComparison.Ordinal)||evidence.GetProperty("nativeHull").GetInt32()!=0)throw new Exception("unexpected raw record/native hull");
            using var rawDoc=JsonDocument.Parse(raw[(kind.Length+1)..]);var original=rawDoc.RootElement;Vector3 point;
            if(kind=="N5_TWELVE_BIRTH_SNAP")
            {
                var identity=original.GetProperty("seat");if((identity.GetProperty("Team").GetInt32(),identity.GetProperty("Lane").GetInt32(),identity.GetProperty("Ordinal").GetInt32())!=key||original.GetProperty("hull").GetInt32()!=0)throw new Exception("birth receipt identity mismatch");
                point=P(original.GetProperty("snapped"));
            }
            else if(kind=="N5_POSITION_VALUE")
            {
                var identity=original.GetProperty("personaMetric");if(identity.GetProperty("team").GetInt32()!=key.Team||identity.GetProperty("lane").GetInt32()!=key.Lane||original.GetProperty("actor").GetUInt32()!=evidence.GetProperty("actor").GetUInt32()||original.GetProperty("tick").GetInt32()!=evidence.GetProperty("tick").GetInt32())throw new Exception("position receipt identity mismatch");
                point=P(original.GetProperty("candidates").EnumerateArray().Single(c=>c.GetProperty("candidate").GetInt32()==evidence.GetProperty("candidate").GetInt32()).GetProperty("point"));
            }
            else throw new Exception("unreviewed native-result source");
            if(point!=P(row.GetProperty("point"))||!float.IsFinite(point.LengthSquared()))throw new Exception("recorded point mismatch");
            var guardian=ground.Guardian(key.Lane,key.Team)??throw new Exception("Guardian absent");
            string? failure=FixedBirthSnapChecks.Failure(seed,point,lanes[key.Lane],key.Team,guardian,ground,key.Lane);
            if(failure!=null)throw new Exception($"{key}: {failure}");
            // Exercise the same guard's absence/displacement branches before geometry.
            if(FixedBirthSnapChecks.Failure(seed,null,lanes[key.Lane],key.Team,guardian,ground,key.Lane)!="snap-unavailable"||FixedBirthSnapChecks.Failure(point+new Vector3(51,0,0),point,lanes[key.Lane],key.Team,guardian,ground,key.Lane)!="snap-displacement-exceeds-50")throw new Exception("negative snap guards failed");
            int envelopes=0;
            foreach(var body in new[]{(R:16f,Min:0f,Max:100f),(R:24f,Min:0f,Max:100f),(R:32f,Min:0f,Max:100f),(R:64f,Min:0f,Max:100f),(R:128f,Min:0f,Max:100f),(R:128f,Min:-50f,Max:150f)})
            {
                foreach(var e in bounds)
                {
                    string? cls=e.GetProperty("nativeClass").GetString(),designer=e.GetProperty("designerName").GetString();int? team=e.TryGetProperty("team",out var t)&&t.ValueKind==JsonValueKind.Number?t.GetInt32():null;
                    if(BirthGeometry.IsRenderingVolume(cls,designer)||BirthGeometry.IsMapDistrict(cls,designer)||BirthGeometry.IsOwnTeamDetector(cls,designer,team,key.Team))continue;
                    var b=new BirthBounds(e.GetProperty("handle").GetUInt32(),e.GetProperty("Kind").GetString()!,P(e.GetProperty("origin")),P(e.GetProperty("min")),P(e.GetProperty("max")),P(e.GetProperty("rotation")),e.GetProperty("AbsoluteScale").GetSingle(),e.GetProperty("TriggerBloat").GetSingle(),e.GetProperty("SolidType").GetInt32(),e.GetProperty("SolidFlags").GetInt32());
                    if(!BirthGeometry.TryWorldBox(b,out var lo,out var hi)||BirthGeometry.Overlaps(point,body.R,body.Min,body.Max,lo,hi))throw new Exception($"{key}: geometry veto {b.Handle}");
                }
                envelopes++;
            }
            poses.Add(point);rows.Add(new{team=key.Team,lane=key.Lane,ordinal=key.Ordinal,seed=V(seed),recordedSnap=V(point),allFivePassed=true,displacement=Vector3.Distance(seed,point),ownSideMargin=lanes[key.Lane].ProjectXY(guardian,key.Team).Progress-150-lanes[key.Lane].ProjectXY(point,key.Team).Progress,railDistance=ground.RailDistance(key.Lane,point),heightDifference=MathF.Abs(point.Z-guardian.Z),syntheticEnvelopes=envelopes,overlaps=0,evidence=evidence.Clone()});
        }
        int pairs=0;for(int i=0;i<poses.Count;i++)for(int j=i+1;j<poses.Count;j++){pairs++;if(!BirthSeparation.Clear(poses[i],128,poses[j],128))throw new Exception("synthetic128 pair overlap");}
        File.WriteAllText(output,JsonSerializer.Serialize(new{result="PASS",profileSha256=Hash(profileFile),provenanceSha256=Hash(provenanceFile),captureSha256=Hash(captureFile),capturedBounds=bounds.Length,unknownRecords=geometry.GetProperty("unknown").GetArrayLength(),pairs,rows,scope="all twelve recorded native query results, actual shared guard and geometry helpers; synthetic envelopes only; fresh native queries, actual hull/touch/common pose remain unproved"},new JsonSerializerOptions{WriteIndented=true})+"\n");
        Console.WriteLine($"PASS all12 x5 shared guards;24 negative guards; {bounds.Length} bounds x12 x6 envelopes; {pairs} synthetic128 pairs; raw source hashes and point identities verified; no native calls");
    }
    private static (int Team,int Lane,int Ordinal) Key(JsonElement e)=>(e.GetProperty("team").GetInt32(),e.GetProperty("lane").GetInt32(),e.GetProperty("ordinal").GetInt32());
    private static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))).ToLowerInvariant();
    private static Vector3 P(JsonElement e)=>new(e.GetProperty("x").GetSingle(),e.GetProperty("y").GetSingle(),e.GetProperty("z").GetSingle());
    private static Vector3 A(JsonElement e)=>new(e[0].GetSingle(),e[1].GetSingle(),e[2].GetSingle());
    private static object V(Vector3 p)=>new{x=p.X,y=p.Y,z=p.Z};
}
