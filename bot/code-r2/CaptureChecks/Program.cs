using System.Buffers.Binary;
using System.Text.Json;
using MetaBot.Decision.Trace;

bool expectLoss=args.SequenceEqual(new[]{"--expect-pool-empty"});
if(args.Length!=0&&!expectLoss)throw new ArgumentException("--expect-pool-empty is baseline-only");
string root=Path.Combine(Path.GetTempPath(),"n8-capture-check-"+Guid.NewGuid());Directory.CreateDirectory(root);
var gate=new ControlledWorkerStall();bool attached=false;
try
{
    Environment.SetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE",Path.Combine(root,"completion.jsonl"));
    EvidenceJournalWorker.Attach();attached=true;
    Require(EvidenceJournalWorker.EnqueueDiagnostic("CONTROLLED_STALL",gate),"worker stall fixture admitted");
    Require(gate.Entered.Wait(TimeSpan.FromSeconds(10)),"actual worker reached controlled stall");
    var writer=new DecisionTraceWriter(new JournalSink(Path.Combine(root,"trace.jsonl")));
    const int ticks=80,rowsPerTick=15;
    for(int tick=0;tick<ticks;tick++)
    {
        var header=new TraceHeader() with {Type=TraceRowType.Parameter,Tick=1000+tick,Actor=42,Reason=123,Valid=1};
        for(int row=0;row<rowsPerTick;row++)writer.Append(in header,[tick*rowsPerTick+row]);
        writer.Flush(); // retained producer flushes each frame, not only when64 rows fill.
    }
    var before=writer.Counters;
    Require(before.Attempted==ticks*rowsPerTick,"all producer attempts retained in counters");
    Require(before.QueueRejected==0&&before.SinkFault==0&&before.RowCap==0,"only pool pressure is exercised");
    if(expectLoss)Require(before.PoolEmpty>0&&before.Queued<before.Attempted,"unpatched16-buffer producer reproduces loss behind blocked worker");
    else Require(before.PoolEmpty==0&&before.Queued==before.Attempted,"patched producer retains80-frame backpressure burst without loss");
    gate.Release.Set();EvidenceJournalWorker.Detach();attached=false;
    Require(!EvidenceJournalWorker.Invalid,"actual journal drain remains complete and loss-free");
    int count=0;ulong previous=0;
    foreach(string line in File.ReadLines(Path.Combine(root,"trace.jsonl")))
    {
        var doc=JsonDocument.Parse(line).RootElement;byte[] bytes=Convert.FromBase64String(doc.GetProperty("payload").GetString()!);
        int rows=doc.GetProperty("rows").GetInt32();Require(bytes.Length==rows*256,"unchanged fixed wire size");
        for(int at=0;at<bytes.Length;at+=256)
        {
            ulong sequence=BinaryPrimitives.ReadUInt64LittleEndian(bytes.AsSpan(at+8));
            Require(sequence==previous+1,"accepted fixture rows retain sequence/order");previous=sequence;
            Require(BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(at))==0x354e4454&&BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(at+4))==1,"unchanged codec/schema");
            Require(BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(at+32))==1000+count/rowsPerTick,"exact producer tick");
            Require(BitConverter.ToSingle(bytes,at+128)==count,"exact copied feature value");count++;
        }
    }
    Require((ulong)count==before.Queued,"durably decoded rows reconcile to accepted producer rows");
    var leases=new List<TraceBuffer>();
    try
    {
        while(leases.Count<4096&&TraceBuffer.TryRent() is{} lease)leases.Add(lease);
        Require(leases.Count<4096&&TraceBuffer.TryRent()==null,"pool remains bounded; no fallback allocation");
        Require(leases.Count==(expectLoss?16:128),"all expected leases returned after actual worker formatting/drain");
    }
    finally{foreach(var lease in leases)lease.Release();}
    Console.WriteLine(JsonSerializer.Serialize(new{test="actual-worker-controlled-stall",expectLoss,ticks,rowsPerTick,counters=before,decodedRows=count,complete=true,nativeCalls=0,scope="deterministic offline backpressure fixture, not runtime performance proof"}));
}
finally
{
    gate.Release.Set();if(attached)EvidenceJournalWorker.Detach();Directory.Delete(root,true);
}
static void Require(bool value,string message){if(!value)throw new Exception(message);}
sealed class JournalSink(string path):ITraceBatchSink
{
    public bool TrySend(in DecisionTracePacket packet)=>EvidenceJournalWorker.EnqueueTrace(path,in packet);
}
sealed class ControlledWorkerStall
{
    internal readonly ManualResetEventSlim Entered=new(false),Release=new(false);
    public int Value
    {
        get{Entered.Set();if(!Release.Wait(TimeSpan.FromSeconds(20)))throw new TimeoutException("test stall gate not released");return 42;}
    }
}
