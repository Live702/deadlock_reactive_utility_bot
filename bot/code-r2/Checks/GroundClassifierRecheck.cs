using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using MetaBot.Model;
internal static class GroundClassifierRecheck
{
    internal static void Run(string prefix,string geometryPath,string referencePath)
    {
        var geometry=SnapshotClassifier.LoadGeometry(geometryPath);var reference=ActorGroundReference.FromJson(File.ReadAllText(referencePath));
        var buckets=new Dictionary<uint,(int Lane,Dictionary<string,int> Before,Dictionary<string,int> V1,Dictionary<string,int> After)>();
        string tag=reference.ApprovedGroundLevelOverride?"-ground-v3-recheck":reference.TransitAware?"-ground-v2-recheck":"-ground-recheck";
        string journal=prefix+"-snapshots.jsonl";using var output=new StreamWriter(prefix+tag+"-rows.jsonl",false,new UTF8Encoding(false));int rows=0;
        static void Count(Dictionary<string,int> counts,string key)=>counts[key]=counts.GetValueOrDefault(key)+1;
        static string Bucket(string phase,WaveClassification value)=>phase=="roaming"?"roaming":phase!="laning"?"unknown":
            value.Status=="outside-lane"?"outside":value.Status=="unknown"?"unknown":value.WithOrBehind==true?"with_or_behind":"ahead";
        foreach(string line in File.ReadLines(journal))
        {
            using var envelope=JsonDocument.Parse(line);string payload=envelope.RootElement.GetProperty("payload").GetString()!;
            if(Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload))).ToLowerInvariant()!=envelope.RootElement.GetProperty("sha256").GetString())throw new InvalidDataException("Snapshot hash mismatch");
            using var document=JsonDocument.Parse(payload);var snapshot=document.RootElement;
            var before=SnapshotClassifier.Classify(snapshot,geometry,new(),reference.ApprovedGroundLevelOverride?reference.V2():null).ToDictionary(h=>h.Handle);
            var v1=SnapshotClassifier.Classify(snapshot,geometry,new(),reference.ActorOnlyV1()).ToDictionary(h=>h.Handle);
            foreach(var after in SnapshotClassifier.Classify(snapshot,geometry,new(),reference))
            {
                var hero=snapshot.GetProperty("heroes").EnumerateArray().Single(h=>h.GetProperty("handle").GetUInt32()==after.Handle);
                string phase=hero.GetProperty("phase").GetString()??"uninitialized";
                var old=before[after.Handle];string a=Bucket(phase,old.Classification),b=Bucket(phase,after.Classification);
                if(!buckets.TryGetValue(after.Handle,out var totals))buckets[after.Handle]=totals=(after.Lane??-1,new(),new(),new());
                Count(totals.Before,a);Count(totals.V1,Bucket(phase,v1[after.Handle].Classification));Count(totals.After,b);
                output.WriteLine(JsonSerializer.Serialize(new{time=after.Time,handle=after.Handle,lane=after.Lane,phase,position=hero.GetProperty("position"),beforeBucket=a,afterBucket=b,
                    before=old.Classification,actorOnlyV1=v1[after.Handle].Classification,after=after.Classification,originalSnapshotSHA256=envelope.RootElement.GetProperty("sha256").GetString(),counted=false}));rows++;
            }
        }
        object Summary(Dictionary<string,int> c)
        {int total=c.Where(p=>p.Key!="roaming").Sum(p=>p.Value);return new{total,buckets=c,withOrBehindFraction=total==0?0:(double)c.GetValueOrDefault("with_or_behind")/total,unknownFraction=total==0?1:(double)c.GetValueOrDefault("unknown")/total};}
        var result=new{authority=reference.ApprovedGroundLevelOverride?"n2 2026.11.25-06.07.37 disclosed v3 freeze exception; run24 v2 failure stands":"n2 2026.11.25-05.24.42 and05.26.54 preregistered classifier v2",counted=false,rows,sourceJournal=journal,sourceSHA256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(journal))).ToLowerInvariant(),
            classifierReferenceSHA256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(referencePath))).ToLowerInvariant(),
            actors=buckets.Select(p=>new{handle=p.Key,lane=p.Value.Lane,before=Summary(p.Value.Before),actorOnlyV1=Summary(p.Value.V1),after=Summary(p.Value.After)}).ToArray(),
            scope="same C# WaveClassifier as live; phase/uninitialized/roaming handling matches lane checker; trooper projection unchanged"};
        string json=JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(prefix+tag+"-summary.json",json+"\n");Console.WriteLine(json);
    }
}
