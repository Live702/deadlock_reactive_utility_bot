using System.Buffers.Binary;
using System.Collections;
using System.Numerics;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace MetaBot.Model.BoundaryRaw;

internal delegate bool RawCopy<T>(in RawLease lease,ushort field,T value);
internal static class RawValue<T>
{
    // Assigned only by cold metadata preparation. Unprepared types FAIL CLOSED;
    // no reflection, delegate construction or lazy compilation on the tick path.
    internal static RawCopy<T>? Copy=null;
    internal static uint TypeId=0;
    internal static bool Write(in RawLease lease,ushort field,T value)
    {
        if(Copy is not{} copy)return TypedSnapshotCodec.Unprepared(in lease);
        if(++TypedSnapshotCodec.Depth>48){TypedSnapshotCodec.Depth--;return lease.Pool.MarkIncomplete(in lease);}
        try{return copy(in lease,field,value);}finally{TypedSnapshotCodec.Depth--;}
    }
}

// Worker-only logical capture.fields.v1 shape, never constructed by producers.
internal sealed record RestoredCaptureFields(Dictionary<string,object?> Fields);

internal static class TypedSnapshotCodec
{
    internal sealed class Layout(Type type,uint id)
    {
        internal readonly Type Type=type;internal readonly uint Id=id;
        internal FieldInfo[] Fields=[];internal string[] Names=[];
        internal bool Shape;internal string Kind="object";
    }
    [ThreadStatic] internal static int Depth;
    internal static long UnpreparedTypes;
    private static readonly Dictionary<Type,Layout> layouts=new();
    private static readonly List<Layout?> byId=[null];
    private static readonly Dictionary<string,ushort> names=new(StringComparer.Ordinal);
    private static readonly List<string> byName=[""];
    internal static bool Sealed {get;private set;}
    internal static ushort Name(string name)=>names.TryGetValue(name,out ushort id)?id:(ushort)0;
    internal static string Name(ushort id)=>id>0&&id<byName.Count?byName[id]:throw new InvalidDataException("unknown raw name");
    internal static ushort RegisterName(string name)
    {
        if(names.TryGetValue(name,out ushort id))return id;
        if(Sealed||byName.Count>=ushort.MaxValue)throw new InvalidOperationException("raw names sealed/full");
        id=(ushort)byName.Count;names.Add(name,id);byName.Add(name);return id;
    }
    internal static bool Unprepared(in RawLease lease)
    {Interlocked.Increment(ref UnpreparedTypes);return lease.Pool.MarkIncomplete(in lease);}
    internal static Layout Spec(Type type)=>layouts[type]; // cold/worker only
    internal static IReadOnlyList<Layout?> Layouts=>byId;
    internal static void Seal()=>Sealed=true;
    private static bool Skip(FieldInfo f)=>f.Name.Contains("ReadSink",StringComparison.Ordinal)
        ||f.FieldType.FullName is "MetaBot.Decision.Activities.IActivity" or "MetaBot.Decision.Activities.IActivityFaultSink";
    internal static FieldInfo[] Fields(Type type)
    {
        var fields=new List<FieldInfo>();
        for(Type? current=type;current!=null&&current!=typeof(object);current=current.BaseType)
            fields.AddRange(current.GetFields(BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly).Where(f=>!Skip(f)));
        return fields.OrderBy(f=>f.DeclaringType!.FullName,StringComparer.Ordinal).ThenBy(f=>f.Name,StringComparer.Ordinal).ToArray();
    }
    internal static void Prepare(Type type)
    {
        if(layouts.ContainsKey(type))return;
        if(Sealed)throw new InvalidOperationException("cold raw layout preparation after seal");
        if(type.IsByRefLike||type.IsPointer||type==typeof(nint)||type==typeof(nuint)||typeof(Delegate).IsAssignableFrom(type))
            throw new InvalidDataException("foreign raw type "+type.FullName);
        uint id=(uint)byId.Count;var layout=new Layout(type,id);layouts.Add(type,layout);byId.Add(layout);
        Type slot=typeof(RawValue<>).MakeGenericType(type);slot.GetField("TypeId",BindingFlags.Static|BindingFlags.NonPublic)!.SetValue(null,id);
        var nullable=Nullable.GetUnderlyingType(type);Type[] generic=type.IsGenericType?type.GetGenericArguments():[];
        MethodInfo? helper=null;
        if(nullable!=null){layout.Kind="nullable";Prepare(nullable);helper=Method(nameof(WriteNullable)).MakeGenericMethod(nullable);}
        else if(type.IsArray)
        {if(type.GetArrayRank()!=1)throw new InvalidDataException("multidimensional raw array");layout.Kind="array";Prepare(type.GetElementType()!);helper=Method(nameof(WriteArray)).MakeGenericMethod(type.GetElementType()!);}
        else if(type.IsGenericType&&(type.GetGenericTypeDefinition()==typeof(List<>)||type.GetGenericTypeDefinition()==typeof(IReadOnlyList<>)))
        {layout.Kind="list";Prepare(generic[0]);if(type.GetGenericTypeDefinition()==typeof(IReadOnlyList<>)){Prepare(generic[0].MakeArrayType());Prepare(typeof(List<>).MakeGenericType(generic));}helper=Method(nameof(WriteList)).MakeGenericMethod(generic[0]);}
        else if(type.IsGenericType&&(type.GetGenericTypeDefinition()==typeof(Dictionary<,>)||type.GetGenericTypeDefinition()==typeof(IReadOnlyDictionary<,>)))
        {layout.Kind="dictionary";Prepare(generic[0]);Prepare(generic[1]);if(type.GetGenericTypeDefinition()==typeof(IReadOnlyDictionary<,>))Prepare(typeof(Dictionary<,>).MakeGenericType(generic));helper=Method(nameof(WriteDictionary)).MakeGenericMethod(generic);}
        else if(type.IsPrimitive||type.IsEnum||type==typeof(string)||type==typeof(Vector3))
        {layout.Kind="scalar";helper=Method(nameof(WriteScalar)).MakeGenericMethod(type);}
        else
        {
            if(type.Namespace?.StartsWith("MetaBot.",StringComparison.Ordinal)!=true
                &&type.Namespace!="System.Numerics"&&type.Namespace!="Bot.Contracts"&&type.FullName is not "DeadworksManaged.Api.NavPath" and not "DeadworksManaged.Api.NavWaypoint"&&type.FullName is not "ValveAimResearchAdapter+TargetReceipt" and not "ValveAimResearchAdapter+CommandReceipt" and not "LeashingNativeController+DelegationNativeState")
                throw new InvalidDataException("unreviewed raw layout "+type.FullName);
            layout.Shape=type.IsDefined(typeof(RawCaptureShapeAttribute),false);
            layout.Fields=Fields(type);
            layout.Names=layout.Fields.Select(f=>f.Name.StartsWith('<')?f.Name[1..f.Name.IndexOf('>')]:f.Name).ToArray();
            foreach(string name in layout.Names)RegisterName(name);
            foreach(var field in layout.Fields)Prepare(field.FieldType);
        }
        var dynamic=new DynamicMethod("RawCopy_"+id,typeof(bool),[typeof(RawLease).MakeByRefType(),typeof(ushort),type],typeof(TypedSnapshotCodec).Module,true);
        var il=dynamic.GetILGenerator();
        if(helper!=null)
        {il.Emit(OpCodes.Ldarg_0);il.Emit(OpCodes.Ldarg_1);il.Emit(OpCodes.Ldarg_2);il.Emit(OpCodes.Call,helper);il.Emit(OpCodes.Ret);}
        else EmitObject(il,layout);
        var compiled=dynamic.CreateDelegate(typeof(RawCopy<>).MakeGenericType(type));
        slot.GetField("Copy",BindingFlags.Static|BindingFlags.NonPublic)!.SetValue(null,compiled);
    }
    private static MethodInfo Method(string name)=>typeof(TypedSnapshotCodec).GetMethod(name,BindingFlags.Static|BindingFlags.NonPublic)!;
    private static void EmitObject(ILGenerator il,Layout layout)
    {
        var ok=il.DeclareLocal(typeof(bool));
        if(!layout.Type.IsValueType)
        {
            var present=il.DefineLabel();il.Emit(OpCodes.Ldarg_2);il.Emit(OpCodes.Brtrue,present);
            il.Emit(OpCodes.Ldarg_0);il.Emit(OpCodes.Ldarg_1);il.Emit(OpCodes.Call,Method(nameof(WriteNull)));il.Emit(OpCodes.Ret);il.MarkLabel(present);
        }
        il.Emit(OpCodes.Ldarg_0);il.Emit(OpCodes.Ldarg_1);il.Emit(OpCodes.Ldc_I4,layout.Shape?0:unchecked((int)layout.Id));il.Emit(OpCodes.Call,Method(nameof(StartObject)));il.Emit(OpCodes.Stloc,ok);
        for(int i=0;i<layout.Fields.Length;i++)
        {
            var field=layout.Fields[i];ushort fieldId=layout.Shape?Name(layout.Names[i]):checked((ushort)(i+1));
            if(layout.Shape)
            {
                il.Emit(OpCodes.Ldloc,ok);il.Emit(OpCodes.Ldarg_0);il.Emit(OpCodes.Ldc_I4,(int)fieldId);il.Emit(OpCodes.Ldc_I4,unchecked((int)Spec(field.FieldType).Id));il.Emit(OpCodes.Call,Method(nameof(StartTyped)));il.Emit(OpCodes.And);il.Emit(OpCodes.Stloc,ok);
            }
            il.Emit(OpCodes.Ldloc,ok);il.Emit(OpCodes.Ldarg_0);il.Emit(OpCodes.Ldc_I4,layout.Shape?0:(int)fieldId);
            il.Emit(layout.Type.IsValueType?OpCodes.Ldarga_S:OpCodes.Ldarg_S,(byte)2);il.Emit(OpCodes.Ldfld,field);
            string? countName=layout.Type.FullName switch
            {"MetaBot.Model.Belief" when field.Name=="entities"=>"count","MetaBot.Decision.Activities.LeashScene" when field.Name=="targets"=>"count",
             "MetaBot.Decision.Parameters.ParameterState" when field.Name=="cells"=>"count","MetaBot.Decision.Parameters.ParameterState" when field.Name=="receipts"=>"receiptCount",_=>null};
            if(countName!=null)
            {
                var count=layout.Type.GetField(countName,BindingFlags.Instance|BindingFlags.NonPublic)!;
                il.Emit(layout.Type.IsValueType?OpCodes.Ldarga_S:OpCodes.Ldarg_S,(byte)2);il.Emit(OpCodes.Ldfld,count);
                il.Emit(OpCodes.Call,Method(nameof(WriteArrayPrefix)).MakeGenericMethod(field.FieldType.GetElementType()!));
            }
            else il.Emit(OpCodes.Call,typeof(RawValue<>).MakeGenericType(field.FieldType).GetMethod("Write",BindingFlags.Static|BindingFlags.NonPublic)!);
            il.Emit(OpCodes.And);il.Emit(OpCodes.Stloc,ok);
        }
        il.Emit(OpCodes.Ldloc,ok);il.Emit(OpCodes.Ldarg_0);il.Emit(OpCodes.Call,Method(nameof(EndObject)));il.Emit(OpCodes.And);il.Emit(OpCodes.Ret);
    }
    private static bool StartObject(in RawLease l,ushort f,uint id)=>l.Pool.BeginObject(in l,f,id);
    private static bool EndObject(in RawLease l)=>l.Pool.EmptyToken(in l,0,RawKind.ObjectEnd);
    private static bool StartTyped(in RawLease l,ushort f,uint id)=>l.Pool.BeginTyped(in l,f,id);
    private static bool WriteNull(in RawLease l,ushort f)=>l.Pool.EmptyToken(in l,f,RawKind.Null);
    private static bool WriteNullable<T>(in RawLease l,ushort f,T? value) where T:struct
        =>value.HasValue?RawValue<T>.Write(in l,f,value.GetValueOrDefault()):WriteNull(in l,f);
    private static bool WriteArray<T>(in RawLease l,ushort f,T[]? value)=>value==null?WriteNull(in l,f):WriteArrayPrefix(in l,f,value,value.Length);
    internal static bool WriteArrayPrefix<T>(in RawLease l,ushort f,T[] value,int count)
    {
        if(count<0||count>value.Length||count>32768)return l.Pool.MarkIncomplete(in l);
        bool ok=StartObject(in l,f,RawValue<T[]>.TypeId)&&l.Pool.UInt32(in l,0,(uint)value.Length)&&l.Pool.BeginArray(in l,0,count);
        for(int i=0;i<count;i++)ok&=RawValue<T>.Write(in l,0,value[i]);
        return l.Pool.EmptyToken(in l,0,RawKind.ArrayEnd)&&EndObject(in l)&&ok;
    }
    internal static bool WriteSpan<T>(in RawLease l,ushort f,ReadOnlySpan<T> value)
    {
        if(value.Length>32768)return l.Pool.MarkIncomplete(in l);
        bool ok=StartObject(in l,f,RawValue<T[]>.TypeId)&&l.Pool.UInt32(in l,0,(uint)value.Length)&&l.Pool.BeginArray(in l,0,value.Length);
        for(int i=0;i<value.Length;i++)ok&=RawValue<T>.Write(in l,0,value[i]);
        return l.Pool.EmptyToken(in l,0,RawKind.ArrayEnd)&&EndObject(in l)&&ok;
    }
    private static bool WriteList<T>(in RawLease l,ushort f,IReadOnlyList<T>? value)
    {
        if(value==null)return WriteNull(in l,f);
        if(value is T[] array)return WriteArray(in l,f,array);
        if(value is not List<T> list||list.Count>32768)return l.Pool.MarkIncomplete(in l);
        bool ok=StartObject(in l,f,RawValue<List<T>>.TypeId)&&l.Pool.BeginArray(in l,0,list.Count);
        for(int i=0;i<list.Count;i++)ok&=RawValue<T>.Write(in l,0,list[i]);
        return l.Pool.EmptyToken(in l,0,RawKind.ArrayEnd)&&EndObject(in l)&&ok;
    }
    private static bool WriteDictionary<K,V>(in RawLease l,ushort f,IReadOnlyDictionary<K,V>? value) where K:notnull
    {
        if(value==null)return WriteNull(in l,f);
        if(value is not Dictionary<K,V> dictionary||dictionary.Count>32768)return l.Pool.MarkIncomplete(in l);
        bool ok=StartObject(in l,f,RawValue<Dictionary<K,V>>.TypeId)&&l.Pool.BeginArray(in l,0,dictionary.Count);
        foreach(var pair in dictionary){ok&=RawValue<K>.Write(in l,0,pair.Key);ok&=RawValue<V>.Write(in l,1,pair.Value);}
        return l.Pool.EmptyToken(in l,0,RawKind.ArrayEnd)&&EndObject(in l)&&ok;
    }
    private static bool WriteScalar<T>(in RawLease l,ushort f,T value)
    {
        if(typeof(T)==typeof(string)){string? s=Unsafe.As<T,string?>(ref value);return s==null?WriteNull(in l,f):l.Pool.Text(in l,f,s);}
        if(typeof(T)==typeof(bool))return l.Pool.Boolean(in l,f,Unsafe.As<T,bool>(ref value));
        if(typeof(T)==typeof(float))return l.Pool.Float32(in l,f,Unsafe.As<T,float>(ref value));
        if(typeof(T)==typeof(double))return l.Pool.Float64(in l,f,Unsafe.As<T,double>(ref value));
        if(typeof(T)==typeof(Vector3))return l.Pool.Vector(in l,f,Unsafe.As<T,Vector3>(ref value));
        if(Unsafe.SizeOf<T>()==1)return l.Pool.UInt32(in l,f,Unsafe.As<T,byte>(ref value));
        if(Unsafe.SizeOf<T>()==2)return l.Pool.UInt32(in l,f,Unsafe.As<T,ushort>(ref value));
        if(Unsafe.SizeOf<T>()==4)return l.Pool.UInt32(in l,f,Unsafe.As<T,uint>(ref value));
        if(Unsafe.SizeOf<T>()==8)return l.Pool.UInt64(in l,f,Unsafe.As<T,ulong>(ref value));
        return l.Pool.MarkIncomplete(in l);
    }

    // Worker-only decoding. All allocations/reflection in this section run
    // after dequeue and before the lease is returned to the producer pool.
    internal ref struct Reader(ReadOnlySpan<byte> data)
    {
        private readonly ReadOnlySpan<byte> data=data;internal int Offset;
        internal bool Done=>Offset==data.Length;
        internal (ushort Field,RawKind Kind,int Length) Header()
        {
            if(Offset>data.Length-7)throw new InvalidDataException("raw header bound");
            ushort field=BinaryPrimitives.ReadUInt16LittleEndian(data[Offset..]);var kind=(RawKind)data[Offset+2];int length=BinaryPrimitives.ReadInt32LittleEndian(data[(Offset+3)..]);Offset+=7;
            if(length<0||length>data.Length-Offset)throw new InvalidDataException("raw payload bound");return(field,kind,length);
        }
        private uint U32(){uint v=BinaryPrimitives.ReadUInt32LittleEndian(data[Offset..]);Offset+=4;return v;}
        private ulong U64(){ulong v=BinaryPrimitives.ReadUInt64LittleEndian(data[Offset..]);Offset+=8;return v;}
        internal (ushort Name,bool Tap,object? Value) ReadEntry()
        {var h=Header();if(h.Kind is not(RawKind.TypedValue or RawKind.TypedTap)||h.Length!=4)throw new InvalidDataException("raw typed entry");uint type=U32();return(h.Field,h.Kind==RawKind.TypedTap,Read(type==0?null:byId[checked((int)type)]!.Type));}
        internal object? Read(Type? expected)
        {
            var h=Header();expected=expected==null?null:Nullable.GetUnderlyingType(expected)??expected;
            switch(h.Kind)
            {
                case RawKind.Null:return null;
                case RawKind.Boolean:if(h.Length!=1)throw new InvalidDataException("bool width");return data[Offset++]!=0;
                case RawKind.Float32:return BitConverter.UInt32BitsToSingle(U32());
                case RawKind.Float64:return BitConverter.UInt64BitsToDouble(U64());
                case RawKind.Vector3:return new Vector3(BitConverter.UInt32BitsToSingle(U32()),BitConverter.UInt32BitsToSingle(U32()),BitConverter.UInt32BitsToSingle(U32()));
                case RawKind.UInt32:
                    uint u=U32();if(expected?.IsEnum==true)return Enum.ToObject(expected,u);
                    if(expected==typeof(int))return unchecked((int)u);if(expected==typeof(byte))return (byte)u;if(expected==typeof(sbyte))return unchecked((sbyte)u);if(expected==typeof(short))return unchecked((short)u);if(expected==typeof(ushort))return (ushort)u;if(expected==typeof(char))return (char)u;return u;
                case RawKind.UInt64:ulong n=U64();if(expected?.IsEnum==true)return Enum.ToObject(expected,n);return expected==typeof(long)?(object)unchecked((long)n):n;
                case RawKind.Text:
                    if(h.Length%2!=0)throw new InvalidDataException("UTF16 width");
                    char[] chars=new char[h.Length/2];for(int i=0;i<chars.Length;i++)chars[i]=(char)BinaryPrimitives.ReadUInt16LittleEndian(data[(Offset+2*i)..]);Offset+=h.Length;
                    for(int i=0;i<chars.Length;i++)
                    {if(char.IsHighSurrogate(chars[i])){if(++i>=chars.Length||!char.IsLowSurrogate(chars[i]))throw new InvalidDataException("invalid raw UTF16");}
                     else if(char.IsLowSurrogate(chars[i]))throw new InvalidDataException("invalid raw UTF16");}
                    return new string(chars);
                case RawKind.ArrayStart:
                    int items=checked((int)U32());if(items>32768)throw new InvalidDataException("shape array bound");
                    var values=new object?[items];for(int i=0;i<items;i++)values[i]=Read(null);
                    if(Header().Kind!=RawKind.ArrayEnd)throw new InvalidDataException("shape array tail");return values;
                case RawKind.ObjectStart:break;
                default:throw new InvalidDataException("unexpected raw value kind "+h.Kind);
            }
            uint typeId=U32();
            if(typeId==0)
            {
                var fields=new Dictionary<string,object?>(StringComparer.Ordinal);
                while(true)
                {
                    int saved=Offset;var next=Header();if(next.Kind==RawKind.ObjectEnd)return new RestoredCaptureFields(fields);
                    Offset=saved;var entry=ReadEntry();if(entry.Tap||!fields.TryAdd(Name(entry.Name),entry.Value))throw new InvalidDataException("raw shape field");
                }
            }
            var layout=byId[checked((int)typeId)]??throw new InvalidDataException("raw layout");var type=layout.Type;
            if(layout.Kind is "array" or "list" or "dictionary")
            {
                int capacity=0;if(layout.Kind=="array"){var cap=Header();if(cap.Kind!=RawKind.UInt32)throw new InvalidDataException("raw capacity");capacity=checked((int)U32());}
                var countToken=Header();if(countToken.Kind!=RawKind.ArrayStart)throw new InvalidDataException("raw collection count");int count=checked((int)U32());
                if(count>32768||capacity>1_000_000)throw new InvalidDataException("raw collection bound");
                object result;
                if(layout.Kind=="array")
                {if(count>capacity)throw new InvalidDataException("raw active prefix");Type item=type.GetElementType()!;var array=Array.CreateInstance(item,capacity);for(int i=0;i<count;i++)array.SetValue(Read(item),i);result=array;}
                else if(layout.Kind=="list")
                {var list=(IList)Activator.CreateInstance(type)!;Type item=type.GetGenericArguments()[0];for(int i=0;i<count;i++)list.Add(Read(item));result=list;}
                else
                {var map=(IDictionary)Activator.CreateInstance(type)!;var args=type.GetGenericArguments();for(int i=0;i<count;i++)map.Add(Read(args[0])!,Read(args[1]));result=map;}
                if(Header().Kind!=RawKind.ArrayEnd||Header().Kind!=RawKind.ObjectEnd)throw new InvalidDataException("raw collection tail");return result;
            }
            object instance=type.IsValueType?Activator.CreateInstance(type)!:RuntimeHelpers.GetUninitializedObject(type);
            foreach(var field in layout.Fields)field.SetValue(instance,Read(field.FieldType));
            if(Header().Kind!=RawKind.ObjectEnd)throw new InvalidDataException("raw object tail");return instance;
        }
    }
}
