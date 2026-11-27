using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
namespace Bot.Replay.Production;
internal static class CommandReplayTests
{
    internal static object Run()
    {
        string directory=Path.Combine(AppContext.BaseDirectory,"native-command-run51");
        var pins=TapeJson.Read<JsonElement>(File.ReadAllText(Path.Combine(directory,"pins.json")));
        foreach(var file in pins.GetProperty("files").EnumerateObject())
            if(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(Path.Combine(directory,file.Name))))!=file.Value.GetString())throw new InvalidDataException("native command fixture hash drift");
        var packet=TapeJson.Read<JsonElement>(File.ReadAllText(Path.Combine(directory,"packet.jsonl")));
        var importer=new BoundaryImporter();importer.ReadProfiles(Path.Combine(directory,"profiles.jsonl"));int checks=0;
        void Require(JsonElement p,string wanted,string name)
        {
            var row=importer.Replay(p,"native-command-run51");if(row.Verdict!=wanted)throw new InvalidDataException(name+": "+TapeJson.Write(row));checks++;
        }
        JsonElement Change(Action<JsonObject> edit)
        {var node=JsonNode.Parse(packet.GetRawText())!.AsObject();edit(node);return JsonSerializer.SerializeToElement(node,TapeJson.Options);}
        Require(packet,"PASS","actual native command");
        Require(Change(node=>node["inputs"]!["output"]!["fields"]!["NativeAdmissionTick"]=-99),"DIVERGED","command native admission mutation");
        Require(Change(node=>
        {
            var taps=node["taps"]!.AsArray();var tap=taps.First(t=>t!["name"]!.GetValue<string>()=="owned-pawn-resolve")!;
            tap["value"]!["fields"]!["requestedHandle"]=1;
        }),"UNCOVERED","resolver requested handle mismatch");
        Require(Change(node=>
        {
            var taps=node["taps"]!.AsArray();for(int i=taps.Count-1;i>=0;i--)if(taps[i]!["name"]!.GetValue<string>()=="command-pawn.IsAlive")taps.RemoveAt(i);
            for(int i=0;i<taps.Count;i++)taps[i]!["ordinal"]=i;
            node["inputs"]!["utilityTapCount"]=taps.Count;node["tapCapture"]!["count"]=taps.Count;
        }),"UNCOVERED","missing command alive answer");
        Require(Change(node=>
        {
            var taps=node["taps"]!.AsArray();var extra=taps.First(t=>t!["name"]!.GetValue<string>()=="command-pawn.IsAlive")!.DeepClone();extra["ordinal"]=taps.Count;taps.Add(extra);
            node["inputs"]!["utilityTapCount"]=taps.Count;node["tapCapture"]!["count"]=taps.Count;
        }),"UNCOVERED","extra command getter");
        return new{verdict="PASS",checks,scope="actual native command utility prefix; composition/native actions excluded"};
    }
}
