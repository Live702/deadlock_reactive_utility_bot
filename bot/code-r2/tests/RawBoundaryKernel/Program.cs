using System.Buffers.Binary;
using System.Numerics;
using System.Reflection;
using System.Text.Json;
using MetaBot.Model.BoundaryRaw;

int checks=0;void Check(bool ok,string message){checks++;if(!ok)throw new Exception(message);}
void Reject(Action action,string message){bool rejected=false;try{action();}catch(InvalidDataException){rejected=true;}Check(rejected,message);}

// Independent manifest arithmetic: not a second call to Select.
const ulong seed=0x4c52563100000004;
for(uint actor=1;actor<=16;actor++)for(uint life=1;life<=4;life++)
{
    ulong mixed=unchecked(seed^((ulong)actor<<32)^life);
    mixed=unchecked(mixed+0x9e3779b97f4a7c15UL);
    mixed=unchecked((mixed^(mixed>>30))*0xbf58476d1ce4e5b9UL);
    mixed=unchecked((mixed^(mixed>>27))*0x94d049bb133111ebUL);mixed^=mixed>>31;
    int offset=(int)(mixed%4);
    for(ulong ordinal=0;ordinal<96;ordinal++)
        Check(RawPlanSelector.Select(actor,life,ordinal,4,seed)==(ordinal==0||ordinal%4==(ulong)offset),"manifest schedule mismatch");
}
var ordinals=new RawPlanOrdinal();
Check(ordinals.Enter(11,1)==0&&ordinals.Enter(11,1)==1&&ordinals.Enter(11,2)==0&&ordinals.Enter(11,2)==1,"life ordinal did not reset");
Check(typeof(RawPlanSelector).GetFields(BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic).All(f=>f.IsLiteral),"selector has mutable outcome/global state");
var cursor=new RawSamplingCursor();
Check(!cursor.TryDeltaBase(19,1,10,out _),"pre-Plan callback acquired a base");
var initial=cursor.EnterPlan(19,1,10,1,4,seed);Check(initial.Sampled&&initial.Checkpoint.PlanOrdinal==0,"life first Plan not sampled");
Check(!cursor.TryDeltaBase(19,1,10,out _),"callback inside Plan treated as after-Plan");cursor.PlanReturned();
Check(cursor.TryDeltaBase(19,1,10,out var firstBase)&&firstBase==initial.Checkpoint,"sampled same-tick base missing");
Check(!cursor.TryDeltaBase(19,1,11,out _)&&!cursor.TryDeltaBase(19,2,10,out _)&&!cursor.TryDeltaBase(20,1,10,out _),"stale tick/life/actor base borrowed");
bool unsampledFound=false;
for(int i=0;i<4;i++)
{
    var next=cursor.EnterPlan(19,1,10,2+i,4,seed);cursor.PlanReturned();
    if(!next.Sampled){unsampledFound=true;Check(!cursor.TryDeltaBase(19,1,10,out _),"unsampled Plan borrowed earlier same-tick base");}
}
Check(unsampledFound,"cursor negative schedule not exercised");

var ownership=new RawCapturePool(2,4096,32);
Check(ownership.TryRent(out var a),"pool first lease");Check(ownership.TryRent(out var b),"pool second lease");
Check(!ownership.TryRent(out _)&&ownership.PoolEmpty==1,"pool exhaustion not explicit");
Check(ownership.Float32(in a,1,BitConverter.UInt32BitsToSingle(0x80000000)),"raw negative zero write");
Check(ownership.Float32(in a,2,BitConverter.UInt32BitsToSingle(0x7fc01234)),"raw NaN write");
Check(ownership.Submit(in a),"submit");
Check(!ownership.ReturnProducer(in a),"queued buffer recycled before serialization");
Check(!ownership.UInt32(in a,3,9),"queued buffer still writable");
Check(ownership.TryBeginSerialization(out var reading),"worker take");
var original=ownership.Values(in reading).ToArray();
Check(BinaryPrimitives.ReadUInt32LittleEndian(original.AsSpan(7))==0x80000000,"negative zero lost");
Check(BinaryPrimitives.ReadUInt32LittleEndian(original.AsSpan(18))==0x7fc01234,"NaN payload lost");
Check(!ownership.TryRent(out _),"serializing buffer recycled early");
Check(ownership.CompleteSerialization(in reading,true),"serialization completion");Check(ownership.TryRent(out var fresh),"serialized lease not returned");
Check(fresh.Index==a.Index&&fresh.Generation!=a.Generation,"reuse generation absent");
Check(!ownership.ReturnProducer(in a)&&!ownership.CompleteSerialization(in a,true),"stale generation accepted");
Check(ownership.ReturnProducer(in fresh)&&ownership.ReturnProducer(in b),"producer cleanup");

var orderPool=new RawCapturePool(1,256,16);Check(orderPool.TryRent(out var orderLease),"tap lease");
var gate=new RawTapGate(orderLease);
Check(gate.Add(12,0,RawKind.Float32,0x80000000)&&gate.Add(7,3,RawKind.Boolean,1),"mixed taps");
gate.Pause();Check(gate.Add(99,0,RawKind.UInt32,666),"paused tap");gate.Resume();
Check(gate.Add(8,4,RawKind.Vector3,1,2,3),"resumed tap");gate.Close();Check(gate.Add(100,0,RawKind.UInt32,777),"closed tap");
Check(orderPool.Submit(in orderLease)&&orderPool.TryBeginSerialization(out orderLease),"tap submit");
var taps=orderPool.Taps(in orderLease);
Check(taps.Length==3&&taps[0].Name==12&&taps[1].Name==7&&taps[2].Name==8,"tap stream reordered or excluded span leaked");
for(int i=0;i<taps.Length;i++)Check(taps[i].Sequence==i,"global tap index missing");
Check(orderPool.CompleteSerialization(in orderLease,true)&&orderPool.Complete,"tap lease incomplete");

// 640-frame managed representation exercise. Full mode is independently encoded
// from fields; delta mode operates on the actual pooled typed writer's bytes.
// This is not the not-yet-integrated native host field inventory/proof.
var pool=new RawCapturePool(4,4096,32);var state=new FixtureState();var counter=new RawPlanOrdinal();
long sequence=0;int sampled=0,deltaCount=0;RawCheckpoint checkpoint=default;
byte[]? previous=null;long previousSequence=0;
for(int frame=0;frame<640;frame++)
{
    if(frame%160==0){state.Life++;state.Alive=1;}
    if(frame%160==159)state.Alive=0;
    state.Home=new(frame%7,-0f,1);state.Delegation=(uint)(frame/3);state.Runner=(uint)(frame%5);
    ulong ordinal=counter.Enter(19,state.Life);bool selected=RawPlanSelector.Select(19,state.Life,ordinal,4,seed);
    if(!selected)continue;sampled++;
    checkpoint=new(19,state.Life,ordinal,++sequence,frame);previous=Write(pool,in state);previousSequence=sequence;
    Check(previous.AsSpan().SequenceEqual(IndependentFull(in state)),"sampled full entry differs from independent fields");
    for(int phase=0;phase<2;phase++)
    {
        // Intervening damage, stomp, hot-stove, cross-actor kill and order writes.
        state.LastStructureDamage=frame+.25f+phase;state.SeenStompUntil=frame+phase+3;
        state.NativeChosen+=(uint)(1+phase);state.NativeAdmissionTick=frame+phase;
        state.NativeOrder=new(frame,phase,-0f);state.HotRing=(ulong)(frame%8);
        state.CrossActorKill+=(uint)phase;
        state.RawFloat=BitConverter.UInt32BitsToSingle((frame+phase)%3==0?0x80000000u:(frame+phase)%3==1?0x7fc01234u:0xffc05678u);
        byte[] full=IndependentFull(in state),copied=Write(pool,in state);
        Check(copied.AsSpan().SequenceEqual(full),"typed copy field bits differ from independent full state");
        var delta=RawStateDelta.Create(in checkpoint,previousSequence,previous,copied);
        var restored=RawStateDelta.Apply(in checkpoint,previousSequence,previous,delta);
        Check(restored.AsSpan().SequenceEqual(full),"delta reconstruction differs field by field / raw bits");
        if(deltaCount==0)
        {
            var wrong=checkpoint with{CaptureSequence=checkpoint.CaptureSequence-1};
            Reject(()=>RawStateDelta.Apply(in wrong,previousSequence,previous,delta),"wrong checkpoint identity accepted");
            Reject(()=>RawStateDelta.Apply(in checkpoint,previousSequence-1,previous,delta),"chain gap accepted");
            var corrupt=delta with{Changes=delta.Changes[1..]};
            Reject(()=>RawStateDelta.Apply(in checkpoint,previousSequence,previous,corrupt),"missing changed field accepted");
            var badBase=previous.ToArray();badBase[^1]^=1;
            Reject(()=>RawStateDelta.Apply(in checkpoint,previousSequence,badBase,delta),"wrong prior hash accepted");
        }
        previous=restored;previousSequence=++sequence;deltaCount++;
    }
}
Check(sampled>150&&deltaCount==sampled*2&&pool.Complete,"frame exercise coverage/leases");
// Length changes have explicit truncation/extension, rather than stale tails.
var identity=new RawCheckpoint(1,1,0,1,1);
foreach(var pair in new[]{(new byte[]{1,2,3},new byte[]{1}), (new byte[]{1},new byte[]{1,0,5,0}), (Array.Empty<byte>(),Array.Empty<byte>())})
{
    var delta=RawStateDelta.Create(in identity,1,pair.Item1,pair.Item2);
    Check(RawStateDelta.Apply(in identity,1,pair.Item1,delta).AsSpan().SequenceEqual(pair.Item2),"delta length change stale tail");
}
// All producer operations here are inside the allocation measurement. Worker
// hashing/JSON/delta allocation is measured separately by the eventual journal.
var allocationPool=new RawCapturePool(2,4096,32);GC.GetAllocatedBytesForCurrentThread();for(int i=0;i<20000;i++)Cycle(allocationPool,i);
long allocationBefore=GC.GetAllocatedBytesForCurrentThread();bool cycles=true;
for(int i=0;i<10000;i++)cycles&=Cycle(allocationPool,i);
long allocated=GC.GetAllocatedBytesForCurrentThread()-allocationBefore;
Console.WriteLine(JsonSerializer.Serialize(new{allocationProbe=true,cycles,allocated}));
Check(cycles&&allocated==0,"steady-state typed producer/pool allocated bytes");
var domain=GeneratedDomainChecks.Run(Check);
Console.WriteLine(JsonSerializer.Serialize(new{verdict="PASS",checks,frames=640,sampledPlans=sampled,deltas=deltaCount,
    measuredProducerCycles=10000,steadyStateAllocatedBytes=allocated,domain,gameLoaded=false,
    scope="representation kernel only: no generated host field inventory, source-native tap parity, envelope conformance or runtime frame proof"}));

static bool Cycle(RawCapturePool pool,int tick)
{
    if(!pool.TryRent(out var lease))return false;
    bool ok=pool.UInt32(in lease,1,(uint)tick)&&pool.Float32(in lease,2,-0f);
    var taps=new RawTapGate(lease);ok&=taps.Add(3,1,RawKind.UInt32,(uint)tick);
    taps.Pause();ok&=taps.Add(4,1,RawKind.Boolean,1);taps.Resume();ok&=taps.Add(5,1,RawKind.Float32,0x7fc00001);
    ok&=pool.Submit(in lease);if(!pool.TryBeginSerialization(out lease))return false;
    ok&=pool.Values(in lease).Length==22&&pool.Taps(in lease).Length==2;
    return pool.CompleteSerialization(in lease,true)&&ok;
}
static byte[] Write(RawCapturePool pool,in FixtureState s)
{
    if(!pool.TryRent(out var lease))throw new Exception("test pool empty");
    bool ok=pool.UInt32(in lease,1,s.Life)&&pool.UInt32(in lease,2,s.Alive)&&pool.Float32(in lease,3,s.LastStructureDamage)
        &&pool.Float32(in lease,4,s.SeenStompUntil)&&pool.Vector(in lease,5,in s.Home)&&pool.UInt32(in lease,6,s.Delegation)
        &&pool.UInt32(in lease,7,s.Runner)&&pool.UInt32(in lease,8,s.NativeChosen)&&pool.UInt32(in lease,9,(uint)s.NativeAdmissionTick)
        &&pool.Vector(in lease,10,in s.NativeOrder)&&pool.UInt64(in lease,11,s.HotRing)&&pool.UInt32(in lease,12,s.CrossActorKill)
        &&pool.Float32(in lease,13,s.RawFloat);
    if(!ok||!pool.Submit(in lease)||!pool.TryBeginSerialization(out lease))throw new Exception("test copy failed");
    byte[] result=pool.Values(in lease).ToArray();if(!pool.CompleteSerialization(in lease,true))throw new Exception("test completion failed");return result;
}
static byte[] IndependentFull(in FixtureState s)
{
    using var stream=new MemoryStream();using var writer=new BinaryWriter(stream);
    void U32(ushort id,RawKind kind,uint value){writer.Write(id);writer.Write((byte)kind);writer.Write(4);writer.Write(value);}
    void Vector(ushort id,Vector3 v){writer.Write(id);writer.Write((byte)RawKind.Vector3);writer.Write(12);writer.Write(BitConverter.SingleToUInt32Bits(v.X));writer.Write(BitConverter.SingleToUInt32Bits(v.Y));writer.Write(BitConverter.SingleToUInt32Bits(v.Z));}
    U32(1,RawKind.UInt32,s.Life);U32(2,RawKind.UInt32,s.Alive);U32(3,RawKind.Float32,BitConverter.SingleToUInt32Bits(s.LastStructureDamage));
    U32(4,RawKind.Float32,BitConverter.SingleToUInt32Bits(s.SeenStompUntil));Vector(5,s.Home);U32(6,RawKind.UInt32,s.Delegation);
    U32(7,RawKind.UInt32,s.Runner);U32(8,RawKind.UInt32,s.NativeChosen);U32(9,RawKind.UInt32,(uint)s.NativeAdmissionTick);Vector(10,s.NativeOrder);
    writer.Write((ushort)11);writer.Write((byte)RawKind.UInt64);writer.Write(8);writer.Write(s.HotRing);
    U32(12,RawKind.UInt32,s.CrossActorKill);U32(13,RawKind.Float32,BitConverter.SingleToUInt32Bits(s.RawFloat));return stream.ToArray();
}
struct FixtureState
{
    internal uint Life,Alive,Delegation,Runner,NativeChosen,CrossActorKill;
    internal int NativeAdmissionTick;
    internal float LastStructureDamage,SeenStompUntil,RawFloat;
    internal Vector3 Home,NativeOrder;
    internal ulong HotRing;
}
