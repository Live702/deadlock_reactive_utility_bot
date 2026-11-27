using System.Numerics;
using System.Text.Json;
using MetaBot.Model;
using MetaBot.Model.BoundaryRaw;
using MetaBot.Decision;
using MetaBot.Decision.Parameters;
using MetaBot.Decision.Scheduling;

int checks=0;
void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException(why);}
TypedSnapshotCodec.Prepare(typeof(SnapshotFixture));
ushort root=TypedSnapshotCodec.RegisterName("fixture");
var source=new SnapshotFixture();
source.Parameters.Enter(7,21,1,[new(LeashParameterSpecs.DamageBudget(2),Estimate.From(50,SourceId.Assessment))]);
source.Parameters.Consume(new(100,7,21,Estimate.From(17,SourceId.PublicEvent),DamageAttribution.UniqueCompatible));
source.Scheduler.MarkDirty(21,DirtyReason.Damage|DirtyReason.Admission,42);
source.Map.Add(99,BitConverter.UInt32BitsToSingle(0x7fc00001));
var pool=new RawCapturePool(2,131072,8);
bool Produce(in RawLease lease)=>pool.BeginTyped(in lease,root,RawValue<SnapshotFixture>.TypeId)&&RawValue<SnapshotFixture>.Write(in lease,0,source);
Check(pool.TryRent(out var first),"rent");Check(Produce(in first),"copy failed");Check(pool.Submit(in first)&&pool.TryBeginSerialization(out first),"transfer");
var reader=new TypedSnapshotCodec.Reader(pool.Values(in first));var entry=reader.ReadEntry();var restored=(SnapshotFixture)entry.Value!;
Check(reader.Done&&entry.Name==root&&!entry.Tap,"raw frame boundary");
Check(restored.Handle==source.Handle&&restored.Location==source.Location&&restored.Missing==null&&restored.Present==-0f,"scalar/null fidelity");
Check(BitConverter.SingleToUInt32Bits(restored.Map[99])==0x7fc00001,"NaN payload lost");
Check(BitConverter.SingleToUInt32Bits(restored.Present!.Value)==0x80000000,"negative zero lost");
Check(restored.ParameterValues[1]=="beta"&&restored.ArrayValues[0]=="alpha","interface list/array fidelity");
Check(restored.Parameters.TryRead((ushort)LeashParameterId.DamageBudget,2,out var reading)&&reading.Spent.TryValue(out float spent)&&spent==17,"private ParameterState.Cell/receipts lost");
Check(restored.Scheduler.TryRun(42,true,out var work)&&work.Actor==21&&work.Reasons==(DirtyReason.Admission|DirtyReason.Damage),"private WorkScheduler.Slot lost");
Check(restored.Mode==source.Mode&&restored.Signed==source.Signed,"enum/int fidelity");
Check(pool.CompleteSerialization(in first,true),"complete");
// All generation/JIT warmup lies outside the measured region. No decoder or
// reflection oracle executes inside the producer-cycle measurement.
for(int i=0;i<20000;i++){pool.TryRent(out var l);if(!Produce(in l))throw new Exception("warm copy");pool.Submit(in l);pool.TryBeginSerialization(out l);pool.CompleteSerialization(in l,true);}
_ = GC.GetAllocatedBytesForCurrentThread();GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();
long before=GC.GetAllocatedBytesForCurrentThread();bool success=true;
for(int i=0;i<10000;i++){success&=pool.TryRent(out var l);success&=Produce(in l);success&=pool.Submit(in l);success&=pool.TryBeginSerialization(out l);success&=pool.CompleteSerialization(in l,true);}
long allocated=GC.GetAllocatedBytesForCurrentThread()-before;
Check(success&&allocated==0,"producer cycle allocated "+allocated);
Check(pool.Complete,"pool incomplete");
source.ParameterValues=new[]{"bad\ud800"};
if(!pool.TryRent(out var invalid)||!Produce(in invalid)||!pool.Submit(in invalid)||!pool.TryBeginSerialization(out invalid))throw new InvalidDataException("unicode negative transport");
bool rejected=false;try{var badReader=new TypedSnapshotCodec.Reader(pool.Values(in invalid));_=badReader.ReadEntry();}catch(InvalidDataException error)when(error.Message=="invalid raw UTF16"){rejected=true;}
Check(rejected,"invalid UTF16 silently normalized");pool.CompleteSerialization(in invalid,false);
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,producerCycles=10000,producerAllocatedBytes=allocated,typedLayouts=TypedSnapshotCodec.Layouts.Count-1,
    scope="actual typed field copier, private nested domain fields, generic BCL containers and raw transfer; full host/phase wiring not asserted by this fixture"}));

namespace MetaBot.Model
{
    internal enum SnapshotMode:ulong { Huge=0xf000000000000001 }
    internal sealed class SnapshotFixture
    {
        internal uint Handle=21;internal int Signed=-19;
        internal Vector3 Location=new(1,2,3);
        internal float? Missing=null,Present=BitConverter.UInt32BitsToSingle(0x80000000);
        internal SnapshotMode Mode=SnapshotMode.Huge;
        internal readonly ParameterState Parameters=new();
        internal readonly WorkScheduler Scheduler=new();
        internal readonly Dictionary<uint,float> Map=[];
        internal IReadOnlyList<string> ParameterValues=new List<string>{"alpha","beta"};
        internal IReadOnlyList<string> ArrayValues=new[]{"alpha","beta"};
    }
}
