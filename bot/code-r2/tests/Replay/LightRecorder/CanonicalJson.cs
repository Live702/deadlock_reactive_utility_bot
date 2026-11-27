using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace Bot.Replay.LightRecorder;

// Worker/offline only. Numeric tokens are never parsed or reformatted.
public static class LrCanonical
{
    private static readonly UTF8Encoding Utf8=new(false,true);
    public static string Hash(JsonElement value)
    {
        using var stream=new MemoryStream(); stream.Write("lr-v1-json-codec-1\0"u8); Write(value,stream,0);
        return Convert.ToHexStringLower(SHA256.HashData(stream.GetBuffer().AsSpan(0,checked((int)stream.Length))));
    }
    private static void Count(Stream stream,int count)
    {Span<byte> b=stackalloc byte[4];BinaryPrimitives.WriteUInt32BigEndian(b,checked((uint)count));stream.Write(b);}
    private static void Text(Stream stream,string text)
    {byte[] bytes=Utf8.GetBytes(text);Count(stream,bytes.Length);stream.Write(bytes);}
    private static int CompareBytes(string a,string b)=>Utf8.GetBytes(a).AsSpan().SequenceCompareTo(Utf8.GetBytes(b));
    private static void Write(JsonElement value,Stream output,int depth)
    {
        if(depth>128)throw new InvalidDataException("canonical depth");
        switch(value.ValueKind)
        {
            case JsonValueKind.Null:output.WriteByte((byte)'n');break;
            case JsonValueKind.True:output.WriteByte((byte)'t');break;
            case JsonValueKind.False:output.WriteByte((byte)'f');break;
            case JsonValueKind.Number:output.WriteByte((byte)'d');Text(output,value.GetRawText());break;
            case JsonValueKind.String:output.WriteByte((byte)'s');Text(output,value.GetString()!);break;
            case JsonValueKind.Array:
                output.WriteByte((byte)'a');Count(output,value.GetArrayLength());
                foreach(var child in value.EnumerateArray())Write(child,output,depth+1);break;
            case JsonValueKind.Object:
                var properties=value.EnumerateObject().ToArray();
                if(properties.Select(p=>p.Name).Distinct(StringComparer.Ordinal).Count()!=properties.Length)throw new InvalidDataException("duplicate JSON member alias");
                Array.Sort(properties,(a,b)=>CompareBytes(a.Name,b.Name));
                output.WriteByte((byte)'o');Count(output,properties.Length);
                foreach(var property in properties){output.WriteByte((byte)'s');Text(output,property.Name);Write(property.Value,output,depth+1);}break;
            default:throw new InvalidDataException("undefined canonical token");
        }
    }
    public static string Kind(JsonElement value)=>value.ValueKind switch
    {JsonValueKind.Null=>"null",JsonValueKind.True or JsonValueKind.False=>"boolean",JsonValueKind.Number=>"number",JsonValueKind.String=>"string",JsonValueKind.Array=>"array",JsonValueKind.Object=>"object",_=>throw new InvalidDataException("undefined token")};
}

public static class LrPatch
{
    private static string[] Pointer(string path)
    {
        if(!path.StartsWith('/')||path.Length>4096)throw new InvalidDataException("patch root/path");
        var raw=path[1..].Split('/');var result=new string[raw.Length];
        for(int i=0;i<raw.Length;i++)
        {
            var text=new StringBuilder();
            for(int j=0;j<raw[i].Length;j++)
            {
                if(raw[i][j]!='~'){text.Append(raw[i][j]);continue;}
                if(++j>=raw[i].Length||raw[i][j] is not('0' or '1'))throw new InvalidDataException("pointer escape alias");
                text.Append(raw[i][j]=='0'?'~':'/');
            }
            result[i]=text.ToString();
            if(result[i].Replace("~","~0",StringComparison.Ordinal).Replace("/","~1",StringComparison.Ordinal)!=raw[i])throw new InvalidDataException("pointer alias");
        }
        return result;
    }
    private static void Keys(JsonElement obj,string[] required)
    {
        if(obj.ValueKind!=JsonValueKind.Object||!obj.EnumerateObject().Select(p=>p.Name).Order().SequenceEqual(required.Order()))throw new InvalidDataException("patch operation fields");
    }
    public static JsonElement Apply(JsonElement before,JsonElement operations)
    {
        // Also checks duplicates/unicode BEFORE JsonNode could silently coalesce them.
        _=LrCanonical.Hash(before);_=LrCanonical.Hash(operations);
        if(operations.ValueKind!=JsonValueKind.Array||operations.GetArrayLength()>4096)throw new InvalidDataException("patch operation bound");
        var root=JsonNode.Parse(before.GetRawText(),documentOptions:new(){MaxDepth=128})??throw new InvalidDataException("logical packet root");
        var paths=new List<string[]>();
        string? priorPath=null;
        foreach(var operation in operations.EnumerateArray())
        {
            string op=operation.GetProperty("op").GetString()!;
            Keys(operation,op=="set"?["op","path","valueType","value"]:op=="remove"?["op","path"]:throw new InvalidDataException("unknown patch op"));
            string rawPath=operation.GetProperty("path").GetString()!;
            if(priorPath is not null&&Encoding.UTF8.GetBytes(priorPath).AsSpan().SequenceCompareTo(Encoding.UTF8.GetBytes(rawPath))>=0)throw new InvalidDataException("unsorted/duplicate patch path alias");
            priorPath=rawPath;
            string[] path=Pointer(rawPath);
            foreach(var previous in paths)
                if(previous.Take(Math.Min(previous.Length,path.Length)).SequenceEqual(path.Take(Math.Min(previous.Length,path.Length))))throw new InvalidDataException("duplicate/overlapping patch path alias");
            paths.Add(path);JsonNode parent=root;
            for(int i=0;i<path.Length-1;i++)
                parent=parent is JsonObject obj?obj[path[i]]??throw new InvalidDataException("missing/null patch parent"):throw new InvalidDataException("scalar/array patch parent");
            string leaf=path[^1];
            if(op=="set")
            {
                var value=operation.GetProperty("value");string kind=operation.GetProperty("valueType").GetString()!;if(LrCanonical.Kind(value)!=kind)throw new InvalidDataException("typed set mismatch");
                var node=JsonNode.Parse(value.GetRawText(),documentOptions:new(){MaxDepth=128});
                if(parent is JsonObject obj)obj[leaf]=node;
                else throw new InvalidDataException("scalar set parent");
            }
            else
            {
                if(parent is not JsonObject obj||!obj.TryGetPropertyValue(leaf,out var old))throw new InvalidDataException("remove missing member/array removal");
                obj.Remove(leaf);
            }
        }
        using var result=JsonDocument.Parse(root.ToJsonString(new(){MaxDepth=128}),new(){MaxDepth=128});return result.RootElement.Clone();
    }
}
