using System.Numerics;
using MetaBot.Model;

// Invoked by BOTH the established Checks executable and Combat028Checks.
public static class Combat028AllocationProof
{
    public static void Run()
    {
        var actor=new Combat028Identity(10,2);var target=new Combat028Identity(30,2);
        static void Check(bool value,string name){if(!value)throw new Exception(name);Console.WriteLine("PASS "+name);}
long beforePool=GC.GetAllocatedBytesForCurrentThread();
var sizedArchive=new Combat028IdentityArchive();var sizedRing=new FixedRecordQueue<Combat028Packet>(256);
long poolBytes=GC.GetAllocatedBytesForCurrentThread()-beforePool;
Console.WriteLine($"INITIALIZATION identityArchive16384+typedRing256 allocatedBytes={poolBytes}; fixed capacity, no growth; registration/native/audit excluded");
GC.KeepAlive(sizedArchive);GC.KeepAlive(sizedRing);
const int N=10000;
var allocatedTargets=new OpponentCandidate[]{new(1,2,new(50,0,0),true,true),new(2,2,new(100,0,0),true,false)};
var allocatedStructures=new OpponentStructure[]{new(new(5000,0,0),1300,true,true)};
var ownArchive=new Combat028IdentityArchive();var identity=new Combat028Identity(12,5);
var ring=new FixedRecordQueue<Combat028Packet>(256);
var packet=new Combat028Packet(Combat028PacketKind.Damage,1,1,"subject",actor,target,"episode","executed",10,"bullet");
OpponentDecision result=default;
for(int i=0;i<2*N;i++){result=OpponentFixtureModel.Decide(3,false,true,i,Vector3.Zero,Vector3.Zero,allocatedTargets,allocatedStructures,true);ownArchive.Observe(identity);ownArchive.Deleted(identity);ring.TryAdd(packet);ring.TryTake(out _);}
long firstDecisionBytes=0,decisionBytes=0;
for(int pass=0;pass<2;pass++)
{
    long before=GC.GetAllocatedBytesForCurrentThread();
    for(int i=0;i<N;i++)result=OpponentFixtureModel.Decide(3,false,true,i,Vector3.Zero,Vector3.Zero,allocatedTargets,allocatedStructures,true);
    long bytes=GC.GetAllocatedBytesForCurrentThread()-before;if(pass==0)firstDecisionBytes=bytes;else decisionBytes=bytes;
}
var scalar=OpponentScalarInput.Compose(Vector3.Zero,new(0,0,50),new(80,0,0),new(100,0,50));
for(int i=0;i<2*N;i++)scalar=OpponentScalarInput.Compose(Vector3.Zero,new(0,0,50),new(80,0,0),new(100,0,50));
long firstScalarBytes=0,scalarBytes=0;
for(int pass=0;pass<2;pass++)
{
    long before=GC.GetAllocatedBytesForCurrentThread();
    for(int i=0;i<N;i++)scalar=OpponentScalarInput.Compose(Vector3.Zero,new(0,0,50),new(80,0,0),new(100,0,50));
    long bytes=GC.GetAllocatedBytesForCurrentThread()-before;if(pass==0)firstScalarBytes=bytes;else scalarBytes=bytes;
}
long firstEventBytes=0,eventBytes=0;
for(int i=0;i<2*N;i++){ownArchive.Observe(identity);ownArchive.Deleted(identity);_=ownArchive.Resolve(identity.index);ring.TryAdd(packet);ring.TryTake(out _);}
for(int pass=0;pass<2;pass++)
{
    long before=GC.GetAllocatedBytesForCurrentThread();
    for(int i=0;i<N;i++){ownArchive.Observe(identity);ownArchive.Deleted(identity);_=ownArchive.Resolve(identity.index);if(!ring.TryAdd(packet with {Kind=(Combat028PacketKind)(i%6),Sequence=i})||!ring.TryTake(out _))throw new Exception("ring lost packet");}
    long bytes=GC.GetAllocatedBytesForCurrentThread()-before;if(pass==0)firstEventBytes=bytes;else eventBytes=bytes;
}
Console.WriteLine($"ALLOCATION TWO-PASS authority=n2-19.54.32 warmup={2*N} N={N} decisions=[{firstDecisionBytes},{decisionBytes}] scalars=[{firstScalarBytes},{scalarBytes}] events=[{firstEventBytes},{eventBytes}]; SECOND pass must be0; first pass disclosed; native GC/frame gates unchanged");
Check(decisionBytes==0,$"10000 steady opponent decisions allocate zero bytes (observed={decisionBytes})");
Check(scalarBytes==0,$"10000 steady scalar command intents allocate zero bytes (observed={scalarBytes})");
Check(eventBytes==0,$"10000 steady identity+typed adapter queue events allocate zero bytes (observed={eventBytes})");
Console.WriteLine($"ALLOCATION N={N} decisionBytes={decisionBytes} scalarBytes={scalarBytes} identityPacketEventBytes={eventBytes}; preallocated arrays/ring/archive, no growth measured; SDK/Capture/audit excluded");
GC.KeepAlive(result);GC.KeepAlive(scalar);
    }
}
