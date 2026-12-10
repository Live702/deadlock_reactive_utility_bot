using System.Text.Json;
using MetaBot.Model;
internal static class Replay
{
    internal static void Run(string input,string output)
    {
        var sampler=new NativeTargetReceiptSampler();long targets=0,commands=0,lifeUnavailable=0;
        using var writer=new StreamWriter(new FileStream(output,FileMode.CreateNew,FileAccess.Write));
        foreach(string line in File.ReadLines(input))
        {
            const string marker="N5_NATIVE_TARGET_RECEIPT ";
            if(!line.StartsWith(marker,StringComparison.Ordinal)){writer.WriteLine(line);if(line.StartsWith("N5_NATIVE_COMMAND_RECEIPT ",StringComparison.Ordinal))commands++;continue;}
            targets++;using var document=JsonDocument.Parse(line[marker.Length..]);var r=document.RootElement;
            uint actor=r.GetProperty("actor").GetUInt32();int tick=r.GetProperty("tick").GetInt32();string phase=r.GetProperty("phase").GetString()!;
            uint life=0;if(r.TryGetProperty("life",out var generation))life=generation.GetUInt32();else lifeUnavailable++;
            uint? chosen,before,after;string status;bool exceptional;
            if(r.TryGetProperty("receipt",out var receipt))
            {chosen=Number(receipt,"Chosen");before=Number(receipt,"EnemyBefore");after=Number(receipt,"EnemyAfter");status=receipt.GetProperty("Status").GetString()!;exceptional=Yes(receipt,"DisagreesBefore")||Yes(receipt,"DisagreesAfter")||Yes(receipt,"EnemyChangedBetweenSamples");}
            else {chosen=null;before=after=Number(r,"enemy");status=r.GetProperty("status").GetString()!;exceptional=false;}
            if(sampler.ShouldEmit(actor,phase,tick,new(life,chosen,before,after,status),exceptional,out _))writer.WriteLine(line);
        }
        writer.Flush();File.WriteAllText(output+".summary.json",JsonSerializer.Serialize(new{targets,commands,lifeUnavailable,summary=sampler.TakeSummary(),scope="offline replay; absent legacy life uses explicit UNKNOWN0 for load estimate only; no control data changed"}));
    }
    private static uint? Number(JsonElement r,string key)=>r.TryGetProperty(key,out var value)&&value.ValueKind==JsonValueKind.Number?value.GetUInt32():null;
    private static bool Yes(JsonElement r,string key)=>r.TryGetProperty(key,out var value)&&value.ValueKind==JsonValueKind.True;
}
