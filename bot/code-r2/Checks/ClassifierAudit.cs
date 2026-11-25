using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using MetaBot.Model;
internal static class ClassifierAudit
{
    internal static void Run(string prefix,string geometryFile,string referenceFile)
    {
        var geometry=SnapshotClassifier.LoadGeometry(geometryFile);var v3=ActorGroundReference.FromJson(File.ReadAllText(referenceFile));
        var versions=new (string Name,ActorGroundReference? Reference)[]{("legacy",null),("v1",v3.ActorOnlyV1()),("v2",v3.V2()),("v3",v3)};
        var counts=new Dictionary<uint,(int Lane,Dictionary<string,Dictionary<string,int>> Versions)>();
        string journal=prefix+"-snapshots.jsonl",output=prefix+"-classifier-audit";
        using var writer=new StreamWriter(output+"-rows.jsonl",false,new UTF8Encoding(false));
        static string Bucket(string phase,WaveClassification c)=>phase=="roaming"?"roaming":phase!="laning"?"unknown":c.Status=="outside-lane"?"outside":c.Status=="unknown"?"unknown":c.WithOrBehind==true?"with_or_behind":"ahead";
        foreach(var line in File.ReadLines(journal))
        {
            using var envelope=JsonDocument.Parse(line);string payload=envelope.RootElement.GetProperty("payload").GetString()!,sha=envelope.RootElement.GetProperty("sha256").GetString()!;
            if(Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload))).ToLowerInvariant()!=sha)throw new InvalidDataException("Raw snapshot SHA mismatch");
            using var doc=JsonDocument.Parse(payload);var snapshot=doc.RootElement;
            var classified=versions.ToDictionary(v=>v.Name,v=>SnapshotClassifier.Classify(snapshot,geometry,new(),v.Reference).ToDictionary(r=>r.Handle));
            foreach(var actor in classified["v3"].Values)
            {
                var hero=snapshot.GetProperty("heroes").EnumerateArray().Single(h=>h.GetProperty("handle").GetUInt32()==actor.Handle);
                string phase=hero.GetProperty("phase").GetString()??"uninitialized";
                if(!counts.TryGetValue(actor.Handle,out var total))counts[actor.Handle]=total=(actor.Lane??-1,new());
                var perSecond=new Dictionary<string,object>();
                foreach(var v in versions)
                {
                    var c=classified[v.Name][actor.Handle].Classification;string bucket=Bucket(phase,c);
                    if(!total.Versions.TryGetValue(v.Name,out var bins))total.Versions[v.Name]=bins=new();
                    bins[bucket]=bins.GetValueOrDefault(bucket)+1;perSecond[v.Name]=new{bucket,classification=c};
                }
                writer.WriteLine(JsonSerializer.Serialize(new{actor.Time,actor.Handle,actor.Lane,phase,position=hero.GetProperty("position"),versions=perSecond,sourceSnapshotSHA256=sha,counted=false}));
            }
        }
        var result=new{sourceJournal=journal,sourceSHA256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(journal))).ToLowerInvariant(),referenceFile,
            scope="all versions evaluated by same C# classifier; original phase/uninitialized/roaming treatment; v2 run24 failure stands; no retrospective counted passes",
            rowsFile=output+"-rows.jsonl",actors=counts.Select(p=>new{handle=p.Key,lane=p.Value.Lane,versions=p.Value.Versions}).ToArray()};
        string summary=JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(output+"-summary.json",summary+"\n");Console.WriteLine(summary);
    }
}
