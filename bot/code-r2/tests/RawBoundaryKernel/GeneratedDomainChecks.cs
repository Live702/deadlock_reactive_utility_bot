using System.Numerics;
using System.Reflection;
using System.Text.Json;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Positioning;
using MetaBot.Model.BoundaryRaw;

internal static class GeneratedDomainChecks
{
    internal static object Run(Action<bool,string> check)
    {
        using var layoutJson=JsonDocument.Parse(File.ReadAllText("replay/capture-cost-run50-51/domain-layout.json"));
        var types=layoutJson.RootElement.GetProperty("types").EnumerateArray().ToDictionary(x=>x.GetProperty("name").GetString()!,x=>x.GetProperty("id").GetUInt32());
        var fields=layoutJson.RootElement.GetProperty("fields").EnumerateArray().ToDictionary(x=>(x.GetProperty("type").GetUInt32(),x.GetProperty("name").GetString()!),x=>x.GetProperty("id").GetUInt16());
        using var config=JsonDocument.Parse(File.ReadAllText("config/personas/leash-cautious.json"));
        var hot=new HotStoveState(HotStoveProfile.Read(config.RootElement.GetProperty("hotStove")));
        var hold=new HoldPositionHistory(PositionNetProfile.Read(config.RootElement.GetProperty("positionNet")));
        var order=new NativeMovementOrder();var pool=new RawCapturePool(2,32768,16);
        var checkpoint=new RawCheckpoint(7,1,0,1,0);byte[] previous=[];long sequence=1;
        for(int frame=0;frame<640;frame++)
        {
            float now=frame/64f;var position=new Vector3(frame%80,frame%31,-0f);
            if(frame%160==0){hot.Clear();order.Clear();}
            if(frame%11==0)hot.Record(now,170,1000,position);
            hot.Read(now,1000,admittedSafe:frame%17==0);hold.Observe((uint)(frame/160+1),position,now);
            order.Update((uint)(frame/160+1),11,position,new(200,300,0),now);
            check(pool.TryRent(out var lease),"generated domain pool lease");
            check(Write(in lease,in order,hot,hold),"generated domain copy incomplete");
            check(pool.Submit(in lease)&&pool.TryBeginSerialization(out lease),"generated domain transfer");
            byte[] copied=pool.Values(in lease).ToArray();check(pool.CompleteSerialization(in lease,true),"domain serialization completion");
            byte[] expected=FullByReflection(in order,hot,hold,types,fields);
            check(copied.AsSpan().SequenceEqual(expected),"generated private-field writer differs from independent full reflection");
            var delta=RawStateDelta.Create(in checkpoint,sequence,previous,copied);
            check(RawStateDelta.Apply(in checkpoint,sequence,previous,delta).AsSpan().SequenceEqual(expected),"generated domain full/delta bit mismatch");
            previous=copied;sequence++;
        }
        // A generation-checked queue and actual generated domain field readers
        // are both inside this allocation window; only mutation/oracles are out.
        GC.GetAllocatedBytesForCurrentThread();
        for(int i=0;i<20000;i++)Cycle(pool,in order,hot,hold);
        long before=GC.GetAllocatedBytesForCurrentThread();bool ok=true;
        for(int i=0;i<10000;i++)ok&=Cycle(pool,in order,hot,hold);
        long allocated=GC.GetAllocatedBytesForCurrentThread()-before;
        check(ok&&allocated==0&&pool.Complete,"generated domain producer allocated or lost state");
        return new{frames=640,roots=3,fields=53,steadyStateAllocatedBytes=allocated,
            scope="actual HotStoveState/HoldPositionHistory/NativeMovementOrder private fields; NOT full host Actor inventory"};
    }
    private static bool Write(in RawLease lease,in NativeMovementOrder order,HotStoveState hot,HoldPositionHistory hold)
        =>RawDomainWriters.Capture(in lease,1,order)&RawDomainWriters.Capture(in lease,2,hot)&RawDomainWriters.Capture(in lease,3,hold);
    private static bool Cycle(RawCapturePool pool,in NativeMovementOrder order,HotStoveState hot,HoldPositionHistory hold)
    {
        if(!pool.TryRent(out var lease))return false;
        bool ok=Write(in lease,in order,hot,hold)&&pool.Submit(in lease);
        return pool.TryBeginSerialization(out lease)&&pool.CompleteSerialization(in lease,true)&&ok;
    }
    private static byte[] FullByReflection(in NativeMovementOrder order,HotStoveState hot,HoldPositionHistory hold,
        Dictionary<string,uint> types,Dictionary<(uint,string),ushort> fields)
    {
        using var stream=new MemoryStream();using var writer=new BinaryWriter(stream);
        void Header(ushort field,RawKind kind,int length){writer.Write(field);writer.Write((byte)kind);writer.Write(length);}
        void Visit(Type type,object? value,ushort field)
        {
            if(value==null){Header(field,RawKind.Null,0);return;}
            if(type==typeof(bool)){Header(field,RawKind.Boolean,1);writer.Write((bool)value);return;}
            if(type==typeof(float)){Header(field,RawKind.Float32,4);writer.Write(BitConverter.SingleToUInt32Bits((float)value));return;}
            if(type==typeof(uint)||type==typeof(int)){Header(field,RawKind.UInt32,4);writer.Write(type==typeof(uint)?(uint)value:unchecked((uint)(int)value));return;}
            if(type==typeof(Vector3))
            {
                Header(field,RawKind.Vector3,12);var v=(Vector3)value;writer.Write(BitConverter.SingleToUInt32Bits(v.X));
                writer.Write(BitConverter.SingleToUInt32Bits(v.Y));writer.Write(BitConverter.SingleToUInt32Bits(v.Z));return;
            }
            if(type.IsArray)
            {
                var array=(Array)value;Header(field,RawKind.ArrayStart,4);writer.Write(array.Length);
                foreach(object? item in array)Visit(type.GetElementType()!,item,0);
                Header(0,RawKind.ArrayEnd,0);return;
            }
            uint id=types[type.FullName!];Header(field,RawKind.ObjectStart,4);writer.Write(id);
            var members=new List<FieldInfo>();
            for(Type? current=type;current!=null&&current!=typeof(object);current=current.BaseType)
                members.AddRange(current.GetFields(BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly));
            foreach(var member in members.OrderBy(x=>x.DeclaringType!.FullName,StringComparer.Ordinal).ThenBy(x=>x.Name,StringComparer.Ordinal))
                Visit(member.FieldType,member.GetValue(value),fields[(id,member.Name)]);
            Header(0,RawKind.ObjectEnd,0);
        }
        Visit(typeof(NativeMovementOrder),order,1);Visit(typeof(HotStoveState),hot,2);Visit(typeof(HoldPositionHistory),hold,3);
        return stream.ToArray();
    }
}
