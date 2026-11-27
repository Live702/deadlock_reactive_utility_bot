using System.Text.Json;
using System.Text.Json.Nodes;
using MetaBot.Model.BoundaryRaw;
namespace Bot.Replay.LightRecorder;
public static class LrPrimitiveTests
{
    public static object Run(string contractPath)
    {
        int checks=0;void Check(bool value,string name){checks++;if(!value)throw new Exception(name);}
        void Reject(Action action,string name){bool refused=false;try{action();}catch(Exception e) when(e is InvalidDataException or JsonException or InvalidOperationException or ArgumentException){refused=true;}Check(refused,name);}
        using var contract=JsonDocument.Parse(File.ReadAllText(contractPath));
        foreach(var vector in contract.RootElement.GetProperty("vectors").EnumerateArray())
        {using var doc=JsonDocument.Parse(vector.GetProperty("json").GetString()!);Check(LrCanonical.Hash(doc.RootElement)==vector.GetProperty("sha256").GetString(),"canonical vector");}
        foreach(var vector in contract.RootElement.GetProperty("patchVectors").EnumerateArray())
        {
            using var beforeVector=JsonDocument.Parse(vector.GetProperty("before").GetString()!);
            var afterVector=LrPatch.Apply(beforeVector.RootElement,vector.GetProperty("operations"));
            Check(LrCanonical.Hash(afterVector)==vector.GetProperty("afterHash").GetString(),"shared typed patch vector");
        }
        foreach(var vector in contract.RootElement.GetProperty("selectorVectors").EnumerateArray())
        {
            var actual=Enumerable.Range(0,vector.GetProperty("count").GetInt32()).Where(o=>RawPlanSelector.Select(vector.GetProperty("actor").GetUInt32(),vector.GetProperty("life").GetUInt32(),(ulong)o,vector.GetProperty("n").GetInt32(),Convert.ToUInt64(vector.GetProperty("seedHex").GetString(),16))).ToArray();
            Check(actual.SequenceEqual(vector.GetProperty("selected").EnumerateArray().Select(e=>e.GetInt32())),"independent selector oracle");
        }
        foreach(string json in new[]{"{\"a\":1,\"a\":2}","{\"a\":1,\"\\u0061\":2}","\"\\ud800\"","{\"\\ud800\":1}"})
            Reject(()=>{using var doc=JsonDocument.Parse(json);_=LrCanonical.Hash(doc.RootElement);},"duplicate/unicode refusal");
        using var before=JsonDocument.Parse("{\"x\":-0,\"arr\":[1.00e+01,null],\"obj\":{\"a/b\":true,\"gone\":null}}");string beforeHash=LrCanonical.Hash(before.RootElement);
        using var operations=JsonDocument.Parse("[{\"op\":\"set\",\"path\":\"/arr/1\",\"valueType\":\"number\",\"value\":-0},{\"op\":\"set\",\"path\":\"/obj/a~1b\",\"valueType\":\"boolean\",\"value\":false},{\"op\":\"remove\",\"path\":\"/obj/gone\",\"valueType\":\"null\"}]");
        var after=LrPatch.Apply(before.RootElement,operations.RootElement);
        Check(after.GetProperty("x").GetRawText()=="-0"&&after.GetProperty("arr")[0].GetRawText()=="1.00e+01"&&after.GetProperty("arr")[1].GetRawText()=="-0","patch preserves untouched and changed numeric lexemes");
        Check(LrCanonical.Hash(before.RootElement)==beforeHash,"no mutable alias to base");
        foreach(string patch in new[]{
            "[{\"op\":\"set\",\"path\":\"/arr/01\",\"valueType\":\"null\",\"value\":null}]",
            "[{\"op\":\"set\",\"path\":\"/obj/a~2b\",\"valueType\":\"null\",\"value\":null}]",
            "[{\"op\":\"remove\",\"path\":\"/arr/0\",\"valueType\":\"number\"}]",
            "[{\"op\":\"remove\",\"path\":\"/obj/missing\",\"valueType\":\"null\"}]",
            "[{\"op\":\"set\",\"path\":\"\",\"valueType\":\"null\",\"value\":null}]",
            "[{\"op\":\"set\",\"path\":\"/x\",\"valueType\":\"string\",\"value\":1}]",
            "[{\"op\":\"set\",\"path\":\"/obj\",\"valueType\":\"object\",\"value\":{}},{\"op\":\"remove\",\"path\":\"/obj/gone\",\"valueType\":\"null\"}]",
            "[{\"op\":\"set\",\"path\":\"/x\",\"valueType\":\"null\",\"value\":null},{\"op\":\"set\",\"path\":\"/x\",\"valueType\":\"null\",\"value\":null}]"})
            Reject(()=>{using var doc=JsonDocument.Parse(patch);_=LrPatch.Apply(before.RootElement,doc.RootElement);},"patch path/type alias refusal");
        return new{Verdict="PASS",checks,scope="independent canonical vectors, exact pinned selector, typed lossless path primitives; no wire"};
    }
}
