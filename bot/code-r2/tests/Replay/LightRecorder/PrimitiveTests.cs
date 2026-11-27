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
        using var operations=JsonDocument.Parse("[{\"op\":\"set\",\"path\":\"/arr\",\"valueType\":\"array\",\"value\":[1.00e+01,-0]},{\"op\":\"set\",\"path\":\"/obj/a~1b\",\"valueType\":\"boolean\",\"value\":false},{\"op\":\"remove\",\"path\":\"/obj/gone\"}]");
        var after=LrPatch.Apply(before.RootElement,operations.RootElement);
        Check(after.GetProperty("x").GetRawText()=="-0"&&after.GetProperty("arr")[0].GetRawText()=="1.00e+01"&&after.GetProperty("arr")[1].GetRawText()=="-0","patch preserves untouched and changed numeric lexemes");
        Check(LrCanonical.Hash(before.RootElement)==beforeHash,"no mutable alias to base");
        foreach(string patch in new[]{
            "[{\"op\":\"set\",\"path\":\"/arr/01\",\"valueType\":\"null\",\"value\":null}]",
            "[{\"op\":\"set\",\"path\":\"/obj/a~2b\",\"valueType\":\"null\",\"value\":null}]",
            "[{\"op\":\"remove\",\"path\":\"/arr/0\",\"valueType\":\"number\"}]",
            "[{\"op\":\"remove\",\"path\":\"/obj/missing\"}]",
            "[{\"op\":\"set\",\"path\":\"\",\"valueType\":\"null\",\"value\":null}]",
            "[{\"op\":\"set\",\"path\":\"/x\",\"valueType\":\"string\",\"value\":1}]",
            "[{\"op\":\"set\",\"path\":\"/obj\",\"valueType\":\"object\",\"value\":{}},{\"op\":\"remove\",\"path\":\"/obj/gone\"}]",
            "[{\"op\":\"set\",\"path\":\"/x\",\"valueType\":\"null\",\"value\":null},{\"op\":\"set\",\"path\":\"/x\",\"valueType\":\"null\",\"value\":null}]"})
            Reject(()=>{using var doc=JsonDocument.Parse(patch);_=LrPatch.Apply(before.RootElement,doc.RootElement);},"patch path/type alias refusal");
        foreach(var vector in contract.RootElement.GetProperty("ieeeRoundtripVectors").EnumerateArray())
        {
            int width=vector.GetProperty("width").GetInt32();string raw=vector.GetProperty("json").GetString()!,bits=vector.GetProperty("bits").GetString()!;
            if(width==32)
            {
                uint expected=Convert.ToUInt32(bits,16);float value=BitConverter.UInt32BitsToSingle(expected);
                Check(JsonSerializer.Serialize(value)==raw,"float32 shortest roundtrip worker lexeme");
                Check(BitConverter.SingleToUInt32Bits(float.Parse(raw,System.Globalization.CultureInfo.InvariantCulture))==expected,"float32 original bits");
            }
            else
            {
                ulong expected=Convert.ToUInt64(bits,16);double value=BitConverter.UInt64BitsToDouble(expected);
                Check(JsonSerializer.Serialize(value)==raw,"float64 shortest roundtrip worker lexeme");
                Check(BitConverter.DoubleToUInt64Bits(double.Parse(raw,System.Globalization.CultureInfo.InvariantCulture))==expected,"float64 original bits");
            }
        }
        var frameInfo=contract.RootElement.GetProperty("sharedFrameVectors");string root=Path.GetDirectoryName(Path.GetDirectoryName(Path.GetFullPath(contractPath)))!;
        string framesPath=Path.Combine(root,frameInfo.GetProperty("file").GetString()!);
        Check(Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(framesPath)))==frameInfo.GetProperty("sha256").GetString(),"shared frame vector pin");
        JsonElement? previous=null;int frames=0;
        foreach(string line in File.ReadLines(framesPath))
        {
            using var vector=JsonDocument.Parse(line);using var full=JsonDocument.Parse(vector.RootElement.GetProperty("fullRaw").GetString()!);
            Check(LrCanonical.Hash(full.RootElement)==vector.RootElement.GetProperty("logicalHash").GetString(),"independent full frame hash");
            if(previous is {} prior)
            {
                string priorHash=LrCanonical.Hash(prior);using var ops=JsonDocument.Parse(vector.RootElement.GetProperty("operationsRaw").GetString()!);
                var reconstructed=LrPatch.Apply(prior,ops.RootElement);
                Check(LrCanonical.Hash(reconstructed)==LrCanonical.Hash(full.RootElement),"640 frame full/delta bit/token equivalence");
                Check(LrCanonical.Hash(prior)==priorHash,"640 frame base alias isolation");
            }
            previous=full.RootElement.Clone();frames++;
        }
        Check(frames==640,"shared vector frame count");
        return new{Verdict="PASS",checks,frames,scope="constructed canonical/IEEE/selector/atomic-patch equivalence; no wire or native producer certificate"};
    }
}
