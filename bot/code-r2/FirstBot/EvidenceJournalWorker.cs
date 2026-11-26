using System.Collections.Concurrent;
using MetaBot.Model;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Trace;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
// Native callers only try to transfer copied records. Disk failures/loss never throw into callbacks.
internal static class EvidenceJournalWorker
{
    internal enum LossReason { NotRunning, QueueFull, Closing, WorkerFailed, Invalidated, StartFailed, DrainTimeout }
    private readonly record struct Record(string Path,string Line,string Marker,WorldSnapshotPacket? Snapshot=null,ActivityFault? Fault=null,DecisionTracePacket? Trace=null,TraceCounters? TraceSummary=null,bool TraceFinal=false,object? Payload=null,bool PrefixPayload=false,bool IncludeFields=false);
    private const int Capacity=1024;
#if REPLAY_PROFILING
    internal static readonly List<double> ReplayFormatMs=new(),ReplayDurabilityMs=new();
#endif
    private sealed class Session
    {
        internal readonly BlockingCollection<Record> Queue=new(new FixedRecordQueue<Record>(Capacity),Capacity);
        internal readonly long[] Losses=new long[Enum.GetValues<LossReason>().Length],Depths=new long[Capacity+1];
        internal Thread? Worker;
        internal string CompletionPath="",DiagnosticPath="";
        internal volatile Exception? Failure;
        internal long Attempted,Accepted,Written,LostAccepted,MaximumDepth,DrainStart,WrittenAtDrain;
        internal int Closing,Drained;
    }
    private static Session State=new();
    private static int Owners;
    internal static bool Running=>State.Worker is {IsAlive:true} && Volatile.Read(ref State.Closing)==0;
    internal static bool Invalid=>State.Failure!=null || Enumerable.Range(0,State.Losses.Length).Any(i=>Interlocked.Read(ref State.Losses[i])!=0) || Interlocked.Read(ref State.LostAccepted)!=0;
    internal static object LossSummary()=>Summary(State);
    private static long Dropped(Session s)=>Enumerable.Range(0,s.Losses.Length).Sum(i=>Interlocked.Read(ref s.Losses[i]))+Interlocked.Read(ref s.LostAccepted);
    private static void Lose(Session s,LossReason reason)=>Interlocked.Increment(ref s.Losses[(int)reason]);
    private static object Summary(Session s)=>new{attempted=Interlocked.Read(ref s.Attempted),accepted=Interlocked.Read(ref s.Accepted),written=Interlocked.Read(ref s.Written),
        lostAccepted=Interlocked.Read(ref s.LostAccepted),dropped=Dropped(s),losses=Enum.GetValues<LossReason>().ToDictionary(x=>x.ToString(),x=>Interlocked.Read(ref s.Losses[(int)x])),
        drainJoined=Volatile.Read(ref s.Drained)!=0,error=s.Failure?.GetType().Name,
        lossScope="rejected enqueue attempts by reason; Invalidated/StartFailed/DrainTimeout are incidents; lostAccepted counts accepted records lacking durable completion after worker failure"};
    private static void Disclose(string marker,object detail)
    {try{Console.WriteLine(marker+" "+JsonSerializer.Serialize(detail));}catch{ /* logging cannot fail a native callback */ }}
    internal static void Invalidate(string reason){Lose(State,LossReason.Invalidated);Disclose("N5_EVIDENCE_INVALID",new{reason,loss=Summary(State)});}
    [DllImport("kernel32.dll")] private static extern IntPtr GetCurrentThread();
    [DllImport("kernel32.dll",SetLastError=true)] private static extern bool GetThreadTimes(IntPtr thread,out long creation,out long exit,out long kernel,out long user);
    [StructLayout(LayoutKind.Sequential)] private struct Timespec {internal long Seconds,Nanoseconds;}
    [DllImport("libc",SetLastError=true)] private static extern int clock_gettime(int clock,out Timespec value);
    private static double CpuMs()
    {
        if(OperatingSystem.IsWindows())return GetThreadTimes(GetCurrentThread(),out _,out _,out long kernel,out long user)?(kernel+user)/10000d:double.NaN;
        return clock_gettime(3,out var value)==0?value.Seconds*1000d+value.Nanoseconds/1e6:double.NaN;
    }
    internal static void Attach()
    {
        if(Owners++!=0)return;
        if(State.Worker is {IsAlive:true}){Owners=0;Lose(State,LossReason.StartFailed);Disclose("N5_EVIDENCE_INVALID",Summary(State));return;}
        var s=new Session();State=s;
        try
        {
            s.CompletionPath=Environment.GetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE")??throw new InvalidOperationException("Evidence completion journal required");
            s.DiagnosticPath=s.CompletionPath+".diagnostics.log";
            s.Worker=new Thread(()=>Run(s)){IsBackground=true,Name="N5 bounded evidence writer"};s.Worker.Start();
        }
        catch(Exception error){s.Failure=error;Lose(s,LossReason.StartFailed);Disclose("N5_EVIDENCE_INVALID",Summary(s));}
    }
    private static bool TryEnqueue(in Record record)
    {
        var s=State;Interlocked.Increment(ref s.Attempted);
        LossReason? loss=s.Failure!=null?LossReason.WorkerFailed:Volatile.Read(ref s.Closing)!=0?LossReason.Closing:s.Worker==null?LossReason.NotRunning:null;
        if(loss==null)
        {
            try
            {
                if(s.Queue.TryAdd(record))
                {
                    Interlocked.Increment(ref s.Accepted);int depth=s.Queue.Count;
                    Interlocked.Increment(ref s.Depths[depth]);
                    long previous;do{previous=Interlocked.Read(ref s.MaximumDepth);if(previous>=depth)break;}while(Interlocked.CompareExchange(ref s.MaximumDepth,depth,previous)!=previous);
                    return true;
                }
                loss=LossReason.QueueFull;
            }
            catch(InvalidOperationException){loss=LossReason.Closing;}
        }
        Lose(s,loss.Value);return false;
    }
    internal static bool EnqueueTraceSummary(string path,TraceCounters counters,bool final)=>TryEnqueue(new(path,"","N5_DECISION_TRACE_SUMMARY",TraceSummary:counters,TraceFinal:final));
    internal static bool EnqueueTrace(string path,in DecisionTracePacket packet)
    {if(TryEnqueue(new(path,"","",Trace:packet)))return true;packet.Buffer.Release();return false;}
    internal static bool EnqueueFault(string path,in ActivityFault fault)=>TryEnqueue(new(path,"","N5_ACTIVITY_FAULT",Fault:fault));
    internal static bool Enqueue(string path,string line,string marker)=>TryEnqueue(new(path,line,marker));
    // Transfer only immutable, copied managed values. No entities, schema wrappers,
    // deferred native getters or references to buffers that the producer reuses.
    internal static bool EnqueueJson(string path,object snapshot,string marker)=>TryEnqueue(new(path,"",marker,Payload:snapshot));
    internal static bool EnqueueDiagnostic(string marker,object snapshot,bool includeFields=false)
        =>TryEnqueue(new(State.DiagnosticPath,"",marker,Payload:snapshot,PrefixPayload:true,IncludeFields:includeFields));
    private static readonly JsonSerializerOptions DiagnosticJson=new(){IncludeFields=true};
    // Always consumes packet ownership: accepted -> worker, rejected -> release here.
    internal static bool EnqueueSnapshot(string path,in WorldSnapshotPacket packet)
    {
        if(TryEnqueue(new(path,"","",packet)))return true;
        packet.Buffer.Release();return false;
    }
    internal static void Detach(){if(Owners>0 && --Owners==0)DrainForQuit();}
    internal static bool DrainForQuit()
    {
        var s=State;
        if(Volatile.Read(ref s.Drained)!=0)return Dropped(s)==0 && s.Failure==null;
        if(Interlocked.Exchange(ref s.Closing,1)==0){s.WrittenAtDrain=Interlocked.Read(ref s.Written);s.DrainStart=Stopwatch.GetTimestamp();s.Queue.CompleteAdding();}
        if(s.Worker is {IsAlive:true} && !s.Worker.Join(TimeSpan.FromSeconds(30)))
        {Lose(s,LossReason.DrainTimeout);Disclose("N5_EVIDENCE_DRAIN",new{complete=false,loss=Summary(s)});return false;}
        // Failed workers cannot serialize outstanding packets, but must return their pool leases.
        while(s.Queue.TryTake(out var pending)){pending.Snapshot?.Buffer.Release();pending.Trace?.Buffer.Release();}
        s.LostAccepted=Interlocked.Read(ref s.Accepted)-Interlocked.Read(ref s.Written);
        Volatile.Write(ref s.Drained,1);
        Disclose("N5_EVIDENCE_DRAIN",new{drainMs=s.DrainStart==0?0:Stopwatch.GetElapsedTime(s.DrainStart).TotalMilliseconds,
            recordsDrained=s.Written-s.WrittenAtDrain,written=s.Written,dropped=Dropped(s),complete=Dropped(s)==0 && s.Failure==null,loss=Summary(s)});
        return Dropped(s)==0 && s.Failure==null;
    }
    private static Record Format(Record record)
    {
#if REPLAY_PROFILING
        long formatAt=Stopwatch.GetTimestamp();try
        {
#endif

        if(record.Payload is{} payload)
        {
            string json=JsonSerializer.Serialize(payload,record.IncludeFields?DiagnosticJson:null);
            string line=record.PrefixPayload?record.Marker+" "+json:json;
            // Existing readers append durable completion markers to the console stream.
            return new(record.Path,line,record.PrefixPayload?line:record.Marker);
        }
        if(record.TraceSummary is{} counters)return new(record.Path,JsonSerializer.Serialize(new{kind="trace-stats",counters,final=record.TraceFinal}),record.Marker);
        if(record.Trace is{} trace){var traceFormatted=trace.FormatOnWorker();return new(record.Path,traceFormatted.Line,traceFormatted.Marker);}
        if(record.Fault is{} fault)return new(record.Path,JsonSerializer.Serialize(new{kind="activity-fault",fault,scope="runtime failure, not a tactical veto"}),record.Marker);
        if(record.Snapshot is not{} packet)return record;
        var formatted=packet.FormatOnWorker();return new(record.Path,formatted.Line,formatted.Marker);

#if REPLAY_PROFILING
        }finally{ReplayFormatMs.Add(Stopwatch.GetElapsedTime(formatAt).TotalMilliseconds);}
#endif
    }
    private static void Run(Session s)
    {
        var streams=new Dictionary<string,StreamWriter>();
        try
        {
            using var completion=new StreamWriter(new FileStream(s.CompletionPath,FileMode.CreateNew,FileAccess.Write,FileShare.Read),new UTF8Encoding(false));
            long statsAt=Stopwatch.GetTimestamp();var batch=new List<Record>(64);
            while(!s.Queue.IsCompleted)
            {
                if(!s.Queue.TryTake(out var first,100))
                {
                    if(Stopwatch.GetElapsedTime(statsAt).TotalSeconds>=1)
                    {WriteStats(s,completion,false,0);completion.Flush();((FileStream)completion.BaseStream).Flush(true);statsAt=Stopwatch.GetTimestamp();}
                    continue;
                }
                batch.Add(Format(first));long batchStart=Stopwatch.GetTimestamp();
                while(batch.Count<64 && !s.Queue.IsCompleted)
                {
                    int remaining=100-(int)Stopwatch.GetElapsedTime(batchStart).TotalMilliseconds;if(remaining<=0)break;
                    if(s.Queue.TryTake(out var more,remaining))batch.Add(Format(more));else break;
                }
                var touched=new HashSet<StreamWriter>();
                foreach(var record in batch)
                {
                    if(!streams.TryGetValue(record.Path,out var stream))streams[record.Path]=stream=new StreamWriter(new FileStream(record.Path,FileMode.CreateNew,FileAccess.Write,FileShare.Read),new UTF8Encoding(false));
                    stream.WriteLine(record.Line);touched.Add(stream);
                }
#if REPLAY_PROFILING
                long durabilityAt=Stopwatch.GetTimestamp();
#endif
                foreach(var stream in touched){stream.Flush();((FileStream)stream.BaseStream).Flush(true);}
                foreach(var record in batch)completion.WriteLine(JsonSerializer.Serialize(new{kind="record",journal=Path.GetFileName(record.Path),marker=record.Marker,completedUTC=DateTime.UtcNow}));
                completion.Flush();((FileStream)completion.BaseStream).Flush(true);
#if REPLAY_PROFILING
                ReplayDurabilityMs.Add(Stopwatch.GetElapsedTime(durabilityAt).TotalMilliseconds);
#endif
                Interlocked.Add(ref s.Written,batch.Count);batch.Clear();
                if(Stopwatch.GetElapsedTime(statsAt).TotalSeconds>=1){WriteStats(s,completion,false,0);statsAt=Stopwatch.GetTimestamp();}
            }
            foreach(var stream in streams.Values){stream.Flush();((FileStream)stream.BaseStream).Flush(true);}
            WriteStats(s,completion,true,s.DrainStart==0?0:Stopwatch.GetElapsedTime(s.DrainStart).TotalMilliseconds);
            completion.Flush();((FileStream)completion.BaseStream).Flush(true);
        }
        catch(Exception error){s.Failure=error;Disclose("N5_EVIDENCE_WORKER_FAILED",new{error=error.GetType().Name,loss=Summary(s)});}
        finally
        {
            foreach(var stream in streams.Values)try{stream.Dispose();}catch(Exception error){s.Failure??=error;}
            if(s.Failure!=null){s.Queue.CompleteAdding();while(s.Queue.TryTake(out var pending)){pending.Snapshot?.Buffer.Release();pending.Trace?.Buffer.Release();}s.LostAccepted=Interlocked.Read(ref s.Accepted)-Interlocked.Read(ref s.Written);Disclose("N5_EVIDENCE_INVALID",Summary(s));}
        }
    }
    private static void WriteStats(Session s,StreamWriter stream,bool final,double drainMs)
    {
        long samples=0;Span<long> counts=stackalloc long[Capacity+1];
        for(int i=0;i<counts.Length;i++){counts[i]=Interlocked.Exchange(ref s.Depths[i],0);samples+=counts[i];}
        long threshold=(long)Math.Ceiling(samples*.95),seen=0;int p95=0;
        for(int i=0;i<counts.Length;i++){seen+=counts[i];if(seen>=threshold){p95=i;break;}}
        stream.WriteLine(JsonSerializer.Serialize(new{kind=final?"shutdown":"worker-stats",cpuMs=CpuMs(),cpuScope="worker thread CPU cumulative; Windows GetThreadTimes, Linux CLOCK_THREAD_CPUTIME_ID",queueDepth=s.Queue.Count,
            queueMaximum=s.MaximumDepth,queueP95=p95,queueP95Scope="enqueue-event samples since previous stats record",capacity=Capacity,dropped=Dropped(s),written=s.Written,loss=Summary(s),
            drainMs,recordsDrained=final?s.Written-s.WrittenAtDrain:0,drainComplete=final && s.Queue.Count==0 && Dropped(s)==0 && s.Failure==null,completedUTC=DateTime.UtcNow,
            transport="bounded worker; nonthrowing counted enqueue; batch durable flush; completion marker after data flush; missing evidence never changes control"}));
    }
}
