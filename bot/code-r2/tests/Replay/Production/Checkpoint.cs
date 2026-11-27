using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using MetaBot.Decision;
namespace Bot.Replay.Production;
// Decode only explicitly typed pure managed checkpoint fields. Never resolve arbitrary assemblies/types.
internal static class Checkpoint
{
    private const BindingFlags Flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
    internal static JsonElement Fields(JsonElement e)=>e.ValueKind==JsonValueKind.Object&&e.TryGetProperty("fields",out var fields)?fields:e;
    private static string Name(FieldInfo f)
    {
        string n=f.Name;return n.StartsWith('<')&&n.Contains('>')?n[1..n.IndexOf('>')]:n;
    }
    private static IEnumerable<FieldInfo> Members(Type type)
    {
        for(Type? t=type;t!=null&&t!=typeof(object);t=t.BaseType)
            foreach(var field in t.GetFields(Flags|BindingFlags.DeclaredOnly))yield return field;
    }
    internal static void Fill(object target,JsonElement graph)
    {
        var data=Fields(graph);
        if(data.ValueKind!=JsonValueKind.Object)throw new MissingAnswer("checkpoint object expected: "+target.GetType().FullName);
        var members=Members(target.GetType()).ToArray();
        foreach(var member in members)
        {
            if(member.Name.Contains("ReadSink",StringComparison.Ordinal)||member.FieldType.FullName is
                "MetaBot.Decision.Activities.IActivity" or "MetaBot.Decision.Activities.IActivityFaultSink")continue;
            if(TowerReplayScope.IsHistoricalOffField(target,Name(member))&&!data.TryGetProperty(Name(member),out _))continue;
            if(!data.TryGetProperty(Name(member),out _)&&!data.TryGetProperty(member.DeclaringType!.FullName+"."+member.Name,out _))
                throw new MissingAnswer("missing checkpoint field "+target.GetType().FullName+"."+Name(member));
        }
        foreach(var property in data.EnumerateObject())
        {
            var field=members.SingleOrDefault(f=>Name(f)==property.Name||f.DeclaringType!.FullName+"."+f.Name==property.Name)
                ??throw new MissingAnswer("unsupported checkpoint field "+target.GetType().FullName+"."+property.Name);
            field.SetValue(target,Read(field.FieldType,property.Value));
        }
    }
    internal static T Read<T>(JsonElement value)=>(T)Read(typeof(T),value)!;
    internal static object? Read(Type type,JsonElement e)
    {
        if(e.ValueKind==JsonValueKind.Null)
        {
            if(type.IsValueType&&Nullable.GetUnderlyingType(type)==null)throw new MissingAnswer("null value checkpoint "+type.Name);
            return null;
        }
        var nullable=Nullable.GetUnderlyingType(type);if(nullable!=null)return Read(nullable,e);
        if(type==typeof(JsonElement))return e.Clone();
        if(type==typeof(float)&&e.ValueKind==JsonValueKind.Object&&e.TryGetProperty("nonFiniteFloat32Bits",out var bits))
            return BitConverter.UInt32BitsToSingle(Convert.ToUInt32(bits.GetString(),16));
        if(type==typeof(double)&&e.ValueKind==JsonValueKind.Object&&e.TryGetProperty("nonFiniteFloat64Bits",out bits))
            return BitConverter.UInt64BitsToDouble(Convert.ToUInt64(bits.GetString(),16));
        if(type.IsArray)
        {
            int capacity;JsonElement values;
            if(e.ValueKind==JsonValueKind.Object&&e.TryGetProperty("activePrefix",out values))
            {
                capacity=e.GetProperty("capacity").GetInt32();int active=e.GetProperty("activeCount").GetInt32();
                if(active!=values.GetArrayLength()||active<0||active>capacity)throw new MissingAnswer("invalid active checkpoint prefix");
                if(!e.GetProperty("tail").GetString()!.StartsWith("outside active read range",StringComparison.Ordinal))throw new MissingAnswer("unknown checkpoint tail");
            }
            else {values=e;capacity=e.GetArrayLength();}
            if(capacity<0||capacity>32768)throw new MissingAnswer("checkpoint array bound");
            var result=Array.CreateInstance(type.GetElementType()!,capacity);int index=0;
            foreach(var value in values.EnumerateArray())result.SetValue(Read(type.GetElementType()!,value),index++);
            return result;
        }
        if(type.IsGenericType&&type.GetGenericTypeDefinition()==typeof(Dictionary<,>)&&e.ValueKind==JsonValueKind.Array)
        {
            var result=(IDictionary)Activator.CreateInstance(type)!;var args=type.GetGenericArguments();
            foreach(var item in e.EnumerateArray())result.Add(Read(args[0],item.GetProperty("key"))!,Read(args[1],item.GetProperty("value")));
            return result;
        }
        if(type.IsGenericType&&(type.GetGenericTypeDefinition()==typeof(List<>)||type.GetGenericTypeDefinition()==typeof(IReadOnlyList<>)))
        {
            var item=type.GetGenericArguments()[0];var result=(IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(item))!;
            foreach(var value in e.EnumerateArray())result.Add(Read(item,value));return result;
        }
        if(e.ValueKind==JsonValueKind.Object&&e.TryGetProperty("fields",out _))
        {
            if(type.IsInterface||type.IsAbstract||type.Namespace?.StartsWith("MetaBot.",StringComparison.Ordinal)!=true)
                throw new MissingAnswer("unsupported checkpoint type "+type.FullName);
            if(e.TryGetProperty("type",out var declared)&&declared.GetString()!=type.FullName)
                throw new MissingAnswer("checkpoint type mismatch: "+declared.GetString()+" vs "+type.FullName);
            var instance=type.IsValueType?Activator.CreateInstance(type)!:RuntimeHelpers.GetUninitializedObject(type);
            Fill(instance,e);return instance;
        }
        try{return JsonSerializer.Deserialize(e.GetRawText(),type,TapeJson.Options);}
        catch(Exception error) when(error is JsonException or NotSupportedException)
        {throw new MissingAnswer("checkpoint decode "+type.FullName+": "+error.Message);}
    }
    internal static void AutoProperty(object target,string property,JsonElement value)
    {
        var field=target.GetType().GetField("<"+property+">k__BackingField",Flags)
            ??throw new MissingAnswer("checkpoint auto-property "+property);
        field.SetValue(target,Read(field.FieldType,value));
    }
    internal static void SetField(object target,string name,object? value)
    {
        var field=target.GetType().GetField(name,Flags)??throw new MissingAnswer("checkpoint private field "+name);
        field.SetValue(target,value);
    }
}
