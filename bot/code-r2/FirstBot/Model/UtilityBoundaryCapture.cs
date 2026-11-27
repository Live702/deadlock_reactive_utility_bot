using System.Collections;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text;
using MetaBot.Decision;

namespace MetaBot.Model;

// Capture-only value detachment. Producers execute cold-compiled typed field
// copiers, never foreign getters, iterators or delegates. Workers own the copies.
internal static partial class UtilityBoundaryCapture
{
    internal const string Schema="utility-boundary-v1";
    internal static readonly bool Enabled=Environment.GetEnvironmentVariable("N5_BOUNDARY_CAPTURE")=="1";
    [ThreadStatic] internal static Session? Current=null;
    internal const int MaximumPayloadBytes=16_777_216;
    internal sealed record Packet(object Payload,uint Actor,uint Life,ulong Decision,int Tick,float Time,string Phase="Plan.End",long CaptureSequence=0,int Ordinal=0)
    {
        internal string FormatOnWorker()
        {
            string line=JsonSerializer.Serialize(Payload,JsonOptions);
            int bytes=Encoding.UTF8.GetByteCount(line);
            return bytes<=MaximumPayloadBytes?line:JsonSerializer.Serialize(new{
                schema=Schema,actor=Actor,life=Life,decision=Decision,tick=Tick,time=Time,phase=Phase,ordinal=Ordinal,captureSequence=CaptureSequence,
                complete=false,missingInputs=new[]{"serialized payload byte limit"},inputs=new{},taps=Array.Empty<object>(),
                inputCapture=new{},tapCapture=new{status="Skipped",reason="serialized payload byte limit"},
                measuredPayloadBytes=bytes,MaximumPayloadBytes},JsonOptions);
        }
    }
    internal static JsonSerializerOptions JsonOptions=>WorkerJson.Options;
    private static class WorkerJson { internal static readonly JsonSerializerOptions Options=CreateJsonOptions(); }
    internal sealed class FrozenValue(object snapshot,int nodes,int elements)
    {
        internal readonly int Nodes=nodes,Elements=elements;
        private string? json;
        internal string Json()=>json??=JsonSerializer.Serialize(snapshot,JsonOptions);
    }
    private sealed class FrozenJson:JsonConverter<FrozenValue>
    {
        public override FrozenValue Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options)=>throw new NotSupportedException();
        public override void Write(Utf8JsonWriter writer,FrozenValue value,JsonSerializerOptions options)=>writer.WriteRawValue(value.Json(),skipInputValidation:true);
    }
    internal static int WorkerJsonInitializations;
    private static JsonSerializerOptions CreateJsonOptions()
    {
        Interlocked.Increment(ref WorkerJsonInitializations);
        var options=new JsonSerializerOptions{IncludeFields=true};
        options.Converters.Add(new JsonStringEnumConverter());options.Converters.Add(new EstimateJson());
        options.Converters.Add(new FloatJson());options.Converters.Add(new DoubleJson());options.Converters.Add(new FrozenJson());return options;
    }
    private sealed class FloatJson:JsonConverter<float>
    {
        public override float Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options)=>throw new NotSupportedException();
        public override void Write(Utf8JsonWriter writer,float value,JsonSerializerOptions options)
        {
            if(float.IsFinite(value)){writer.WriteNumberValue(value);return;}
            writer.WriteStartObject();writer.WriteString("nonFiniteFloat32Bits",BitConverter.SingleToUInt32Bits(value).ToString("x8"));writer.WriteEndObject();
        }
    }
    private sealed class DoubleJson:JsonConverter<double>
    {
        public override double Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options)=>throw new NotSupportedException();
        public override void Write(Utf8JsonWriter writer,double value,JsonSerializerOptions options)
        {
            if(double.IsFinite(value)){writer.WriteNumberValue(value);return;}
            writer.WriteStartObject();writer.WriteString("nonFiniteFloat64Bits",BitConverter.DoubleToUInt64Bits(value).ToString("x16"));writer.WriteEndObject();
        }
    }
    private sealed class EstimateJson:JsonConverter<Estimate>
    {
        public override Estimate Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options)=>throw new NotSupportedException();
        public override void Write(Utf8JsonWriter writer,Estimate value,JsonSerializerOptions options)
        {
            writer.WriteStartObject();writer.WriteString("status",value.Status.ToString());writer.WriteString("source",value.Source.ToString());
            if(value.TryValue(out float number))writer.WriteNumber("value",number);else writer.WriteNull("value");
            writer.WriteNumber("spread",value.Spread);writer.WriteNumber("age",value.Age);writer.WriteNumber("precision",value.Precision);writer.WriteEndObject();
        }
    }
    [ThreadStatic] internal static uint ApplyHandle;
    internal static uint TapApplyHandle(uint value){if(Enabled)ApplyHandle=value;return value;}
    internal static T Tap<T>(string name,T value)
    {
        if(Current is{TapsActive:true} session)
        {
            session.AddTap(name,value);
            if(name=="own-primary-valid"&&typeof(T)==typeof(bool))session.WeaponStep("PrimaryValid",Unsafe.As<T,bool>(ref value));
            if(name=="own-map-entry"&&typeof(T)==typeof(bool)&&Unsafe.As<T,bool>(ref value))session.WeaponStep("MapEntryFound",true);
            if(name=="nav-snap"&&typeof(T)==typeof(System.Numerics.Vector3?))session.EndNavQuery(Unsafe.As<T,System.Numerics.Vector3?>(ref value));
        }
        return value; // Exact original value, including nullable/status/float bits.
    }
    internal static System.Numerics.Vector3 TapNavQuery(float maxDistance,int hull,System.Numerics.Vector3 query)
    {
        if(Current is{TapsActive:true} session){session.AddTap("nav-query",query);session.StartNavQuery(maxDistance,hull,query);}
        return query;
    }
    internal static T? TapReference<T>(string name,T? value) where T:class
    {
        if(Current is{TapsActive:true} session)
        {
            session.AddTap(name,global::MetaBot.Model.BoundaryShapes.Make1cab319228e6(value!=null,BoundaryRaw.ColdMetadata.TypeName(typeof(T)),(value==null?null:BoundaryRaw.ColdMetadata.TypeName(value.GetType())),value==null?(int?)null:session.ReferenceId(value)));
            if(name=="own-ability-component")session.WeaponStep("AbilityComponent",value!=null);
            if(name=="own-primary")session.WeaponStep("Primary",value!=null);
            if(name=="own-vdata")session.WeaponStep("VData",value!=null);
        }
        return value;
    }
    internal static T TapEntity<T>(string name,object entity,T value)
    {
        if(Current is{TapsActive:true} session)session.AddEntityTap(name,session.ReferenceId(entity),value);
        return value;
    }
    internal static IReadOnlyList<T> TapInventory<T>(int category,IReadOnlyList<T> values) where T:class
    {
        if(Current is{TapsActive:true} session)
        {
            session.Inventory(category,values);
        }
        return values;
    }
    internal static T? TapResolved<T>(string name,uint requestedHandle,T? value) where T:class
    {
        if(Current is{TapsActive:true} session)session.AddTap(name,global::MetaBot.Model.BoundaryShapes.Make83f31c500f1e(requestedHandle,true,value!=null,value==null?"Null":"Resolved",value==null?(int?)null:session.ReferenceId(value),value==null?null:BoundaryRaw.ColdMetadata.TypeName(value.GetType())));
        return value;
    }
    internal sealed class WorkerSession
    {
        internal const int NodeLimit=100_000,ElementLimit=32_768,DepthLimit=24,TapLimit=16_384;
        private static readonly ConcurrentDictionary<Type,FieldInfo[]> Fields=new();
        private static readonly ConcurrentDictionary<Type,bool> Unmanaged=new();
        private static readonly ConcurrentDictionary<Type,bool> SerializableValues=new();
        private readonly HashSet<object> active=new(ReferenceEqualityComparer.Instance);
        private readonly List<string> missing=new();
        private readonly Dictionary<string,object?> inputs=new(StringComparer.Ordinal);
        private readonly Dictionary<string,Dictionary<string,int>> collectionCounts=new(StringComparer.Ordinal);
        private readonly List<object> taps=new();
        private readonly Dictionary<object,int> nativeReferences=new(ReferenceEqualityComparer.Instance);
        private readonly Dictionary<string,bool> weaponSteps=new(StringComparer.Ordinal);
        private bool weaponBoundBefore;
        private readonly List<object> navSnaps=new();
        private (float Maximum,int Hull,System.Numerics.Vector3 Query)? pendingNav;
        private int nodes,elements;
        private long copyTicks;
        internal readonly string Phase;
        internal readonly long CaptureSequence;
        internal readonly int Ordinal;
        internal WorkerSession? Parent=null;
        internal bool Emitted=false;
        internal bool IsRecording=true;
        internal bool TapsClosed=false;
        internal int TapPause=0;
        internal bool TapsActive=>IsRecording&&!TapsClosed&&TapPause==0;
        internal bool Complete=>missing.Count==0;
        internal bool Contains(string name)=>inputs.ContainsKey(name);
        internal int TapCount=>taps.Count;
        internal void StartNavQuery(float maximum,int hull,System.Numerics.Vector3 query)
        {if(pendingNav!=null)Missing("unpaired nav query");pendingNav=(maximum,hull,query);}
        internal void EndNavQuery(System.Numerics.Vector3? result)
        {
            if(pendingNav is not{} pending){Missing("nav result without query");return;}
            pendingNav=null;navSnaps.Add(new{ordinal=navSnaps.Count,query=pending.Query,maxDistance=pending.Maximum,hull=pending.Hull,result});
        }
        internal void BeginWeaponBinding(bool bound){weaponBoundBefore=bound;weaponSteps.Clear();}
        internal void WeaponStep(string step,bool value)=>weaponSteps[step]=value;
        internal void EndWeaponBinding(bool bound)
        {
            string status=weaponBoundBefore?"AlreadyBound":bound?"Bound":
                weaponSteps.GetValueOrDefault("AbilityComponent")==false?"AbilityComponentUnavailable":
                weaponSteps.GetValueOrDefault("Primary")==false?"PrimaryUnavailable":
                weaponSteps.GetValueOrDefault("PrimaryValid")==false?"PrimaryInvalid":
                weaponSteps.GetValueOrDefault("PrimarySchema")==false?"PrimarySchemaMismatch":
                weaponSteps.GetValueOrDefault("VData")==false?"VDataUnavailable":"MapEntryMissing";
            Add("ownWeaponBind",new{status,weaponBoundBefore,weaponBoundAfter=bound,executedSteps=new Dictionary<string,bool>(weaponSteps)});
        }
        internal int ReferenceId(object value)
        {
            if(nativeReferences.TryGetValue(value,out int id))return id;
            if(nativeReferences.Count>=ElementLimit){Missing("native reference bound");return -1;}
            id=nativeReferences.Count+1;nativeReferences.Add(value,id);return id;
        }
        internal WorkerSession(string phase="Plan.End",long captureSequence=0,int ordinal=0){Phase=phase;CaptureSequence=captureSequence;Ordinal=ordinal;}
        internal void Add(string name,object? value)
        {
            long started=Stopwatch.GetTimestamp();
            try
            {
                if(inputs.ContainsKey(name))throw new InvalidDataException("duplicate input "+name);
                inputs.Add(name,Copy(value,0));
                if(value is PolicyFrame frame)collectionCounts[name]=new(){{"AdmittedEntities",frame.AdmittedEntities.Count}};
                if(value is Belief belief)collectionCounts[name]=new(){{"entities",(int)typeof(Belief).GetField("count",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(belief)!}};
            }
            catch(Exception error){Missing(name+": "+error.Message);}
            finally{copyTicks+=Stopwatch.GetTimestamp()-started;}
        }
        internal FrozenValue? FreezeDetached(object value)
        {
            long started=Stopwatch.GetTimestamp();int beforeNodes=nodes,beforeElements=elements;
            try{return new(Copy(value,0)!,nodes-beforeNodes,elements-beforeElements);}
            catch(Exception error){Missing("frozen checkpoint: "+error.Message);return null;}
            finally{copyTicks+=Stopwatch.GetTimestamp()-started;}
        }
        internal void AddFrozen(string name,FrozenValue value,bool alreadyCounted=false)
        {
            if(!alreadyCounted){nodes+=value.Nodes;elements+=value.Elements;}
            if(nodes>NodeLimit||elements>ElementLimit){Missing("frozen checkpoint aggregate bound");return;}
            if(!inputs.TryAdd(name,value))Missing("duplicate input "+name);
        }
        internal void AddTap(string name,object? value)
        {
            long started=Stopwatch.GetTimestamp();
            try
            {
                if(taps.Count>=TapLimit)throw new InvalidDataException("tap limit");
                taps.Add(new{name,ordinal=taps.Count,value=Copy(value,0)});
            }
            catch(Exception error){Missing("tap "+name+": "+error.Message);}
            finally{copyTicks+=Stopwatch.GetTimestamp()-started;}
        }
        internal void AddEntityTap(string name,int reference,object? value)
        {
            long started=Stopwatch.GetTimestamp();
            try
            {
                if(taps.Count>=TapLimit)throw new InvalidDataException("tap limit");
                taps.Add(new{name,ordinal=taps.Count,value=new Dictionary<string,object?>{
                    ["reference"]=reference,["value"]=Copy(value,0),["producerOnly"]=true,["policyInput"]=false}});
            }
            catch(Exception error){Missing("entity tap "+name+": "+error.Message);}
            finally{copyTicks+=Stopwatch.GetTimestamp()-started;}
        }
        internal void Missing(string reason){if(missing.Count<32)missing.Add(reason);}
        internal void Require(params string[] names)
        {foreach(string name in names)if(!inputs.ContainsKey(name))Missing("missing required input "+name);}
        internal Packet Finish(uint actor,uint life,ulong decision,int tick,float time,bool workerSnapshot=false)
        {
            if(pendingNav!=null)Missing("native nav query had no answer");
            inputs.TryAdd("navSnaps",navSnaps.ToArray());
            return new(new{schema=Schema,actor,life,decision,tick,time,phase=Phase,ordinal=Ordinal,captureSequence=CaptureSequence,
                complete=Complete,missingInputs=missing.ToArray(),inputs,taps=taps.ToArray(),
                inputCapture=CaptureStatuses(),tapCapture=new{status="Captured",count=taps.Count},
                bounds=new{nodes,elements,NodeLimit,ElementLimit,DepthLimit,TapLimit},
                producerCopyMs=workerSnapshot?(double?)null:copyTicks*1000d/Stopwatch.Frequency,
                workerCopyMs=workerSnapshot?(double?)(copyTicks*1000d/Stopwatch.Frequency):null,
                copyMeasurementScope=workerSnapshot?"worker reconstruction/copy; producer timing not measured":"legacy reflective-copy fixture",
                scope="detached exact managed inputs/checkpoints and existing native-getter answers; no imputation; legacy backend-dependent policy retained"},actor,life,decision,tick,time,Phase,CaptureSequence,Ordinal);
        }
        private Dictionary<string,object> CaptureStatuses()
        {
            var result=new Dictionary<string,object>(StringComparer.Ordinal);
            foreach(var(name,value)in inputs)
            {
                var status=new Dictionary<string,object>{{"status","Captured"}};
                if(value is Array array)status["count"]=array.Length;
                result.Add(name,status);
                if(collectionCounts.TryGetValue(name,out var counts))foreach(var(field,count)in counts)
                    result.Add(name+"."+field,new{status="Captured",count});
            }
            return result;
        }

        private object? Copy(object? value,int depth)
        {
            if(++nodes>NodeLimit||depth>DepthLimit)throw new InvalidDataException("node/depth limit");
            if(value==null)return null;
            Type type=value.GetType();
            if(value is string text)
            {if(text.Length>16384)throw new InvalidDataException("string limit");return text;}
            if(value is float f)return float.IsFinite(f)?value:new Dictionary<string,object?>{{"nonFiniteFloat32Bits",BitConverter.SingleToUInt32Bits(f).ToString("x8")}};
            if(value is double d)return double.IsFinite(d)?value:new Dictionary<string,object?>{{"nonFiniteFloat64Bits",BitConverter.DoubleToUInt64Bits(d).ToString("x16")}};
            if(value is bool or byte or sbyte or short or ushort or int or uint or long or ulong or decimal)return value;
            if(type.IsEnum)return value.ToString();
            if(value is JsonElement json)return json.Clone();
            if(value is BoundaryRaw.RestoredCaptureFields restored)
                return new{type="capture.fields.v1",fields=restored.Fields.ToDictionary(p=>p.Key,p=>Copy(p.Value,depth+1),StringComparer.Ordinal)};
            if(value is ObservedEntity observation)
            {
                // Record cloning copies fields directly. Clear the audit callback before
                // reading the copy; capture must not add policy read-set observations.
                var detached=observation with{ReadSink=null};
                if(detached.FieldSources is{} sources)
                {Count(sources.Count);detached=detached with{FieldSources=sources.ToDictionary(p=>p.Key,p=>p.Value)};}
                if(detached.Hero is{} hero)
                {
                    Count(hero.Resources.Components.Count+(hero.Farm.Items?.Count??0));
                    detached=detached with{Hero=hero with{
                        Farm=hero.Farm with{Items=hero.Farm.Items?.ToArray()},
                        Resources=hero.Resources with{Components=hero.Resources.Components.ToArray()}}};
                }
                return detached;
            }
            if(value is Estimate estimate)
                return new{status=estimate.Status.ToString(),source=estimate.Source.ToString(),
                    value=estimate.TryValue(out float v)?(float?)v:null,spread=estimate.Spread,age=estimate.Age,precision=estimate.Precision};
            if(value is Delegate||value is IntPtr||value is UIntPtr||type.IsPointer)
                throw new InvalidDataException("foreign/delegate/pointer "+type.FullName);
            bool track=!type.IsValueType;
            if(track&&!active.Add(value))throw new InvalidDataException("cyclic managed input "+type.FullName);
            try
            {
                if(value is Array array)
                {
                    if(array.Rank!=1)throw new InvalidDataException("multidimensional array");
                    Count(array.Length);
                    Type? element=type.GetElementType();
                    if(element is{} et&&((et.IsPublic||et.IsNestedPublic)&&SerializableValues.GetOrAdd(et,CanSerializeValue)
                        &&(et.Namespace?.StartsWith("MetaBot.",StringComparison.Ordinal)==true||et.Namespace=="System.Numerics")
                        ||et==typeof(ulong)||et==typeof(uint)||et==typeof(int)||et==typeof(byte)||et==typeof(bool)))return array.Clone();
                    var result=new object?[array.Length];
                    for(int i=0;i<array.Length;i++)result[i]=Copy(array.GetValue(i),depth+1);
                    return result;
                }
                // Only BCL collections: an arbitrary IEnumerable could perform native reads.
                if(type.Namespace?.StartsWith("System.Collections",StringComparison.Ordinal)==true&&value is IDictionary map)
                {
                    Count(map.Count);var result=new List<object>(map.Count);
                    foreach(DictionaryEntry item in map)result.Add(new{key=Copy(item.Key,depth+1),value=Copy(item.Value,depth+1)});
                    return result.ToArray();
                }
                if(type.Namespace?.StartsWith("System.Collections",StringComparison.Ordinal)==true&&value is IList list)
                {
                    Count(list.Count);var result=new object?[list.Count];
                    for(int i=0;i<list.Count;i++)result[i]=Copy(list[i],depth+1);
                    return result;
                }
                bool pure=type.Namespace?.StartsWith("MetaBot.",StringComparison.Ordinal)==true
                    ||type.Namespace=="System.Numerics"||type.Namespace=="Bot.Contracts"
                    ||type.FullName is "DeadworksManaged.Api.NavPath" or "DeadworksManaged.Api.NavWaypoint"
                    ||type.FullName is "ValveAimResearchAdapter+TargetReceipt" or "ValveAimResearchAdapter+CommandReceipt" or "LeashingNativeController+DelegationNativeState"
                    ||type.IsDefined(typeof(CompilerGeneratedAttribute),false)&&type.Name.Contains("AnonymousType",StringComparison.Ordinal);
                if(!pure)throw new InvalidDataException("foreign type "+type.FullName);
                // Public reference-free values are already detached by boxing/array clone.
                // The worker's Estimate converter preserves private numeric value/status.
                if(type.IsValueType&&(type.IsPublic||type.IsNestedPublic)&&SerializableValues.GetOrAdd(type,CanSerializeValue))return value;
                var fields=new Dictionary<string,object?>(StringComparer.Ordinal);
                foreach(var field in Fields.GetOrAdd(type,ReadFields))
                {
                    // Audit callbacks and runner object identity are not utility inputs.
                    // Runner activity kind/running are captured explicitly by the host.
                    if(field.Name.Contains("ReadSink",StringComparison.Ordinal)
                        ||field.FieldType.FullName is "MetaBot.Decision.Activities.IActivity" or "MetaBot.Decision.Activities.IActivityFaultSink")continue;
                    string name=field.Name;
                    if(name.StartsWith('<')&&name.Contains('>'))name=name[1..name.IndexOf('>')];
                    if(fields.ContainsKey(name))name=field.DeclaringType!.FullName+"."+name;
                    object? member=field.GetValue(value);
                    string? lengthField=(type==typeof(Belief)&&field.Name=="entities"||type.FullName=="MetaBot.Decision.Activities.LeashScene"&&field.Name=="targets"
                        ||type.FullName=="MetaBot.Decision.Parameters.ParameterState"&&field.Name=="cells")?"count"
                        :type.FullName=="MetaBot.Decision.Parameters.ParameterState"&&field.Name=="receipts"?"receiptCount":null;
                    if(lengthField!=null&&member is Array storage)
                    {
                        int used=(int)type.GetField(lengthField,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(value)!;
                        if(used<0||used>storage.Length)throw new InvalidDataException("invalid active storage count");
                        Array prefix=Array.CreateInstance(storage.GetType().GetElementType()!,used);Array.Copy(storage,prefix,used);
                        fields.Add(name,new{capacity=storage.Length,activeCount=used,activePrefix=Copy(prefix,depth+1),
                            tail="outside active read range; overwritten before use, not an input"});
                    }
                    else fields.Add(name,Copy(member,depth+1));
                }
                string label=type.IsDefined(typeof(CompilerGeneratedAttribute),false)&&type.Name.Contains("AnonymousType",StringComparison.Ordinal)?"capture.fields.v1":type.FullName!;
                return new{type=label,fields};
            }
            finally{if(track)active.Remove(value);}
        }
        private void Count(int count)
        {elements+=count;if(elements>ElementLimit)throw new InvalidDataException("collection element limit");}
        private static FieldInfo[] ReadFields(Type type)
        {
            var result=new List<FieldInfo>();
            for(Type? t=type;t!=null&&t!=typeof(object);t=t.BaseType)
                result.AddRange(t.GetFields(BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly));
            return result.OrderBy(f=>f.DeclaringType!.FullName,StringComparer.Ordinal).ThenBy(f=>f.Name,StringComparer.Ordinal).ToArray();
        }
        private static bool NoReferences(Type type)
            =>type.IsPrimitive||type.IsEnum||type==typeof(decimal)||type.IsValueType&&ReadFields(type).All(f=>Unmanaged.GetOrAdd(f.FieldType,NoReferences));
        private static bool CanSerializeValue(Type type)
        {
            if(type==typeof(Estimate)||type.IsPrimitive||type.IsEnum||type==typeof(decimal))return true;
            if(!Unmanaged.GetOrAdd(type,NoReferences))return false;
            return ReadFields(type).All(field=>
                (field.IsPublic||field.IsDefined(typeof(CompilerGeneratedAttribute),false)&&field.Name.StartsWith('<')&&field.Name.Contains('>')
                    &&field.DeclaringType!.GetProperty(field.Name[1..field.Name.IndexOf('>')],BindingFlags.Instance|BindingFlags.Public)?.GetMethod?.IsPublic==true)
                &&SerializableValues.GetOrAdd(field.FieldType,CanSerializeValue));
        }
    }
}
