using System.Text.Json;
using MetaBot.Model;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Selection;
using MetaBot.Decision.Trace;
static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
static JsonElement Stats()=>JsonSerializer.SerializeToElement(EvidenceJournalWorker.LossSummary());
static long Loss(string reason)=>Stats().GetProperty("losses").GetProperty(reason).GetInt64();
string root=Path.Combine(Path.GetTempPath(),"n5-worker-check-"+Guid.NewGuid());Directory.CreateDirectory(root);
try
{
    Require(!EvidenceJournalWorker.Enqueue("unused","no-worker",""),"not-running enqueue returns false");
    Require(Loss("NotRunning")==1,"not-running reason counted");
    string completion=Path.Combine(root,"completed.jsonl");Environment.SetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE",completion);
    EvidenceJournalWorker.Attach();EvidenceJournalWorker.Attach();
    for(int i=0;i<150;i++)Require(EvidenceJournalWorker.Enqueue(Path.Combine(root,$"journal{i%3}.jsonl"),JsonSerializer.Serialize(new{sequence=i/3}),$"marker{i}"),"normal admission");
    EvidenceJournalWorker.Detach();Require(EvidenceJournalWorker.Running,"one owner remains");EvidenceJournalWorker.Detach();
    for(int journal=0;journal<3;journal++)
    {
        var values=File.ReadAllLines(Path.Combine(root,$"journal{journal}.jsonl")).Select(line=>JsonDocument.Parse(line).RootElement.GetProperty("sequence").GetInt32());
        Require(values.SequenceEqual(Enumerable.Range(0,50)),"journal order/count lost");
    }
    var rows=File.ReadAllLines(completion).Select(line=>JsonDocument.Parse(line).RootElement.Clone()).ToArray();var end=rows.Last();
    Require(rows.Count(r=>r.GetProperty("kind").GetString()=="record")==150 && end.GetProperty("drainComplete").GetBoolean() && end.GetProperty("dropped").GetInt64()==0 && end.GetProperty("cpuMs").GetDouble()>=0,"durable completion/drain/CPU accounting");
    Require(EvidenceJournalWorker.DrainForQuit(),"repeat drain idempotent");
    Require(!EvidenceJournalWorker.Enqueue("unused","after-drain","" ) && Loss("Closing")==1,"closing rejection counted without throw");

    Environment.SetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE",Path.Combine(root,"overflow-completed.jsonl"));EvidenceJournalWorker.Attach();
    int accepted=0;for(int i=0;i<10000;i++)if(EvidenceJournalWorker.Enqueue(Path.Combine(root,"overflow.jsonl"),i.ToString(),"overflow-marker"))accepted++;
    Require(accepted<10000 && Loss("QueueFull")==10000-accepted,"full queue counted exactly and nonthrowing");
    EvidenceJournalWorker.Detach();Require(EvidenceJournalWorker.Invalid && !EvidenceJournalWorker.DrainForQuit(),"loss disclosed, no throwing drain");
    var summary=Stats();Require(summary.GetProperty("attempted").GetInt64()==10000 && summary.GetProperty("accepted").GetInt64()==accepted && summary.GetProperty("written").GetInt64()==accepted && summary.GetProperty("lostAccepted").GetInt64()==0,"loss accounting reconciles accepted records");
    end=JsonDocument.Parse(File.ReadLines(Path.Combine(root,"overflow-completed.jsonl")).Last()).RootElement;
    Require(!end.GetProperty("drainComplete").GetBoolean() && end.GetProperty("loss").GetProperty("losses").GetProperty("QueueFull").GetInt64()>0,"durable per-reason loss disclosure");

    // Known invalid completion path: existing directory cannot be opened as a file.
    Environment.SetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE",root);EvidenceJournalWorker.Attach();
    Require(SpinWait.SpinUntil(()=>EvidenceJournalWorker.Invalid,5000),"worker I/O failure observed");
    Require(!EvidenceJournalWorker.Enqueue("unused","after-failure","") && Loss("WorkerFailed")==1,"failed-worker rejection reason");
    var buffer=SnapshotBuffer.Rent();var packet=new WorldSnapshotPacket(1,1,"fixture",0,buffer);
    Require(!EvidenceJournalWorker.EnqueueSnapshot("unused",in packet),"snapshot failure nonthrowing");
    var rented=new List<SnapshotBuffer>();try{for(int i=0;i<16;i++)rented.Add(SnapshotBuffer.Rent());}finally{foreach(var b in rented)b.Release();}
    EvidenceJournalWorker.Detach();Require(!EvidenceJournalWorker.DrainForQuit(),"I/O failure cannot claim complete");

    // Accepted records that fail on disk are distinct from rejected enqueue attempts.
    Environment.SetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE",Path.Combine(root,"failed-record-completions.jsonl"));EvidenceJournalWorker.Attach();
    Require(EvidenceJournalWorker.Enqueue(root,"cannot-open-directory-as-journal","bad-journal"),"admit record before I/O failure");
    for(int i=0;i<8;i++){var b=SnapshotBuffer.Rent();var p=new WorldSnapshotPacket(1,i,"fixture",0,b);EvidenceJournalWorker.EnqueueSnapshot(Path.Combine(root,"pending-snapshots.jsonl"),in p);}
    Require(SpinWait.SpinUntil(()=>EvidenceJournalWorker.Invalid,5000),"accepted-record I/O failure observed");EvidenceJournalWorker.Detach();
    summary=Stats();Require(summary.GetProperty("lostAccepted").GetInt64()==summary.GetProperty("accepted").GetInt64()-summary.GetProperty("written").GetInt64() && summary.GetProperty("lostAccepted").GetInt64()>0,"accepted loss is reconciled after worker failure");
    rented.Clear();try{for(int i=0;i<16;i++)rented.Add(SnapshotBuffer.Rent());}finally{foreach(var b in rented)b.Release();}

    Environment.SetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE",null);EvidenceJournalWorker.Attach();
    Require(Loss("StartFailed")==1 && EvidenceJournalWorker.Invalid,"missing configuration counted without callback exception");EvidenceJournalWorker.Detach();
    // A fresh session after a failed session must remain usable.
    Environment.SetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE",Path.Combine(root,"restart-completed.jsonl"));EvidenceJournalWorker.Attach();
    Require(EvidenceJournalWorker.Enqueue(Path.Combine(root,"restart.jsonl"),"fresh","fresh"),"fresh worker restarts after failure");EvidenceJournalWorker.Detach();Require(!EvidenceJournalWorker.Invalid,"session counters reset explicitly");
    Environment.SetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE",Path.Combine(root,"fault-completed.jsonl"));EvidenceJournalWorker.Attach();
    var fault=new ActivityFault(1,2,3,ActivityKind.LanePresence,ActivityCall.Tick,ActivityException.Argument);
    if(!new ActivityFaultJournal(Path.Combine(root,"faults.jsonl")).TryRecord(in fault))throw new Exception("typed fault admission");
    EvidenceJournalWorker.Detach();
    Require(JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"faults.jsonl"))).RootElement.GetProperty("fault").GetProperty("Epoch").GetUInt64()==3,"fault formatted and durably written by worker");
    Environment.SetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE",Path.Combine(root,"trace-completed.jsonl"));EvidenceJournalWorker.Attach();
    var traceBuffer=TraceBuffer.TryRent()??throw new Exception("trace pool");traceBuffer.Count=1;var header=new TraceHeader() with {Actor=7,Type=TraceRowType.Context,Valid=1};DecisionRowCodec.Write(traceBuffer.Bytes,in header,1,[42]);var tracePacket=new DecisionTracePacket(traceBuffer);
    Require(EvidenceJournalWorker.EnqueueTrace(Path.Combine(root,"trace.jsonl"),in tracePacket),"typed trace admission");EvidenceJournalWorker.EnqueueTraceSummary(Path.Combine(root,"trace.jsonl"),new(1,1,0,0,0,0),true);EvidenceJournalWorker.Detach();
    var traceLines=File.ReadAllLines(Path.Combine(root,"trace.jsonl"));Require(JsonDocument.Parse(traceLines[0]).RootElement.GetProperty("rows").GetInt32()==1&&JsonDocument.Parse(traceLines[1]).RootElement.GetProperty("final").GetBoolean(),"trace batch and counters durably formatted off producer");
    Environment.SetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE",Path.Combine(root,"copied-completions.jsonl"));EvidenceJournalWorker.Attach();
    int callbackThread=Environment.CurrentManagedThreadId;
    Require(EvidenceJournalWorker.EnqueueCopiedJson(Path.Combine(root,"copied.jsonl"),new{kind="synthetic-copied",actor=123u,point=new[]{1f,2f,3f},thread=new ThreadProbe()}),"copied diagnostic accepted");
    EvidenceJournalWorker.Detach();Require(EvidenceJournalWorker.DrainForQuit(),"copied diagnostic drain complete");
    using(var copied=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"copied.jsonl"))))
    {
        var d=copied.RootElement;Require(d.GetProperty("actor").GetUInt32()==123&&d.GetProperty("point")[2].GetSingle()==3,"copied diagnostic values preserved");
        Require(d.GetProperty("thread").GetProperty("SerializedOnThread").GetInt32()!=callbackThread,"JSON serialization moved off callback thread");
    }
    Console.WriteLine("PASS bounded worker: durable ordered writes, reference lifecycle, queue-full/closing/not-running/I-O/start loss, exact counters, rejected snapshot lease, restart; synthetic files only.");
}
finally{Directory.Delete(root,true);}

public sealed class ThreadProbe{public int SerializedOnThread=>Environment.CurrentManagedThreadId;}
