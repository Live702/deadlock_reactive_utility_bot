using System.Text.Json;
string root=Path.Combine(Path.GetTempPath(),"n5-worker-check-"+Guid.NewGuid());Directory.CreateDirectory(root);
try
{
    string completion=Path.Combine(root,"completed.jsonl");Environment.SetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE",completion);
    EvidenceJournalWorker.Attach();EvidenceJournalWorker.Attach();
    for(int i=0;i<150;i++)EvidenceJournalWorker.Enqueue(Path.Combine(root,$"journal{i%3}.jsonl"),JsonSerializer.Serialize(new{sequence=i/3}),$"marker{i}");
    EvidenceJournalWorker.Detach();EvidenceJournalWorker.Detach();
    for(int journal=0;journal<3;journal++)
    {
        var values=File.ReadAllLines(Path.Combine(root,$"journal{journal}.jsonl")).Select(line=>JsonDocument.Parse(line).RootElement.GetProperty("sequence").GetInt32());
        if(!values.SequenceEqual(Enumerable.Range(0,50)))throw new Exception("Journal order/count lost");
    }
    var rows=File.ReadAllLines(completion).Select(line=>JsonDocument.Parse(line).RootElement.Clone()).ToArray();
    var end=rows.Last();
    if(rows.Count(r=>r.GetProperty("kind").GetString()=="record")!=150 || !end.GetProperty("drainComplete").GetBoolean() || end.GetProperty("dropped").GetInt32()!=0 || end.GetProperty("cpuMs").GetDouble()<0)throw new Exception("Completion/drain/CPU accounting failed");
    completion=Path.Combine(root,"deferred-completed.jsonl");Environment.SetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE",completion);
    EvidenceJournalWorker.Attach();int callerThread=Environment.CurrentManagedThreadId;int workerThread=0;
    string deferred=Path.Combine(root,"deferred.jsonl");
    for(int i=0;i<5;i++){int sequence=i;EvidenceJournalWorker.EnqueueDeferred(deferred,()=>{workerThread=Environment.CurrentManagedThreadId;return ($"deferred-{sequence}",$"marker-{sequence}");});}
    EvidenceJournalWorker.Detach();
    if(workerThread==callerThread || !File.ReadAllLines(deferred).SequenceEqual(Enumerable.Range(0,5).Select(i=>$"deferred-{i}")))throw new Exception("Deferred serialization must run on worker in order");
    var deferredRows=File.ReadAllLines(completion).Select(line=>JsonDocument.Parse(line).RootElement.Clone()).ToArray();
    if(deferredRows.Count(r=>r.GetProperty("kind").GetString()=="record")!=5 || !deferredRows.Last().GetProperty("drainComplete").GetBoolean())throw new Exception("Deferred completion markers/drain missing");
    completion=Path.Combine(root,"deferred-failed-completed.jsonl");Environment.SetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE",completion);
    EvidenceJournalWorker.Attach();EvidenceJournalWorker.EnqueueDeferred(Path.Combine(root,"failed.jsonl"),()=>throw new InvalidOperationException("synthetic formatter failure"));
    bool formatterFailed=false;try{EvidenceJournalWorker.Detach();}catch(InvalidOperationException){formatterFailed=true;}
    if(!formatterFailed || !EvidenceJournalWorker.Invalid || File.ReadAllLines(completion).Any(l=>l.Contains("\"kind\":\"record\"")))throw new Exception("Failed deferred formatting must invalidate without a completion marker");
    completion=Path.Combine(root,"typed-completed.jsonl");Environment.SetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE",completion);
    EvidenceJournalWorker.Attach();string typed=Path.Combine(root,"typed.jsonl");
    var typedPacket=new MetaBot.Model.Combat028Packet(MetaBot.Model.Combat028PacketKind.Damage,1,1,"subject",new(10,2),new(30,2),"episode","executed",10,"bullet");
    for(int i=0;i<1000;i++){while(EvidenceJournalWorker.PendingRecords>0)Thread.Yield();EvidenceJournalWorker.Enqueue028(typed,in typedPacket);}
    while(EvidenceJournalWorker.PendingRecords>0)Thread.Yield();
    long beforeTyped=GC.GetAllocatedBytesForCurrentThread();
    for(int i=0;i<1000;i++){while(EvidenceJournalWorker.PendingRecords>0)Thread.Yield();var value=typedPacket with {Kind=(MetaBot.Model.Combat028PacketKind)(i%6),Sequence=i+1001};EvidenceJournalWorker.Enqueue028(typed,in value);}
    long typedBytes=GC.GetAllocatedBytesForCurrentThread()-beforeTyped;
    EvidenceJournalWorker.Detach();
    if(typedBytes!=0)throw new Exception($"Typed game-thread enqueue allocated {typedBytes} bytes for1000 events");
    if(File.ReadAllLines(typed).Length!=2000)throw new Exception("Typed worker records lost");
    Console.WriteLine($"ALLOCATION typedWorkerEnqueue N=1000 bytes={typedBytes}; formatting/hash/JSON on worker excluded; fixed256-entry ring preallocated");
    completion=Path.Combine(root,"overflow-completed.jsonl");Environment.SetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE",completion);EvidenceJournalWorker.Attach();
    bool overflow=false;
    try{for(int i=0;i<10000;i++)EvidenceJournalWorker.Enqueue(Path.Combine(root,"overflow.jsonl"),i.ToString(),"overflow-marker");}
    catch(InvalidOperationException){overflow=true;}
    if(!overflow || !EvidenceJournalWorker.Invalid)throw new Exception("Overflow must invalidate transport");
    try{EvidenceJournalWorker.Detach();throw new Exception("Lost records must reject drain");}catch(InvalidOperationException){}
    Console.WriteLine("PASS bounded worker multi-journal order, reference lifecycle, drain, CPU, deferred serialization thread/order and overflow invalidation; synthetic files only.");
}
finally{Directory.Delete(root,true);}
