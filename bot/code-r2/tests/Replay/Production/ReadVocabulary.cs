using System.Text.Json;
using System.Text.Json.Nodes;
using System.Reflection;
namespace Bot.Replay.Production;
internal static class ReadVocabulary
{
    private static readonly JsonElement Table=Load();
    private static JsonElement Load()
    {
        var file=Assembly.GetExecutingAssembly().GetCustomAttributes<AssemblyMetadataAttribute>().Single(a=>a.Key=="ReadVocabularyFile").Value!;
        var bytes=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,file));
        var expected=System.Reflection.Assembly.GetExecutingAssembly().GetCustomAttributes<System.Reflection.AssemblyMetadataAttribute>().Single(a=>a.Key=="ReadVocabularySHA256").Value;
        if(Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(bytes))!=expected)throw new InvalidDataException("read vocabulary hash drift");
        return JsonDocument.Parse(bytes).RootElement.Clone();
    }
    internal static string Version=>Table.GetProperty("version").GetString()!;
    internal static JsonElement[] Canonical(JsonElement[] taps,JsonElement clocks)
    {
        var allowed=Table.GetProperty("allowedNames").EnumerateArray().Select(x=>x.GetString()!).ToHashSet(StringComparer.Ordinal);
        var result=new List<JsonElement>();
        foreach(var tap in taps)
        {
            string name=tap.GetProperty("name").GetString()!;
            if(!allowed.Contains(name))throw new MissingAnswer("unknown utility tap name "+name);
            var value=tap.GetProperty("value");
            if(Table.GetProperty("certifiedEntryClocks").TryGetProperty(name,out var clock))
            {
                var expected=Checkpoint.Fields(clocks).GetProperty(clock.GetString()!);
                if(name=="GlobalVars.TickCount"?Checkpoint.Read<int>(value)!=Checkpoint.Read<int>(expected):
                    BitConverter.SingleToUInt32Bits(Checkpoint.Read<float>(value))!=BitConverter.SingleToUInt32Bits(Checkpoint.Read<float>(expected)))
                    throw new MissingAnswer("utility clock read disagrees with certified entry "+name);
                continue; // Every clock answer is consumed/validated, then supplied by the certified entry.
            }
            if(Table.GetProperty("aliases").TryGetProperty(name,out var alias))name=alias.GetString()!;
            JsonNode? canonical=JsonNode.Parse(value.GetRawText());
            if(Table.GetProperty("opaqueReferences").TryGetProperty(name,out var tag))
            {
                var fields=canonical!.AsObject();
                if(fields.ContainsKey("fields"))fields=fields["fields"]!.AsObject();
                fields.Remove("type");fields.Remove("runtimeType");fields["providerType"]=tag.GetString();canonical=fields;
            }
            result.Add(JsonSerializer.SerializeToElement(new{name,ordinal=result.Count,value=canonical},TapeJson.Options));
        }
        return result.ToArray();
    }
}
