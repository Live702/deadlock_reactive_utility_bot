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
    private readonly record struct Record(string Path,string Line,string Marker,WorldSnapshotPacket? Snapshot=null,ActivityFault? Fault=null,DecisionTracePacket? Trace=null,TraceCounters? TraceSummary=null,bool TraceFinal=false,object? Payload=null,bool PrefixPayload=false,bool IncludeFields=false,EvidenceClass Class=EvidenceClass.Diagnostic);
    private const int Capacity=1024,PriorityCapacity=8192;
    internal enum EvidenceClass { Critical, Diagnostic, Trace }
    private static readonly bool PriorityEnabled=Environment.GetEnvironmentVariable("N5_EVIDENCE_PRIORITY")=="1";
    private sealed class Session
    {
        internal readonly BlockingCollection<Record> Queue=new(new FixedRecordQueue<Record>(Capacity),Capacity);
        internal readonly BlockingCollection<Record> Priority=new(new FixedRecordQueue<Record>(PriorityCapacity),PriorityCapacity);
        internal readonly long[] ClassAttempts=new long[3],ClassDrops=new long[3],ClassAccepted=new long[3],ClassWritten=new long[3];
        internal long TraceSeen,TraceSampled,CriticalFallback,CriticalFallbackFailed,FallbackSequence,FormatFailures,FormatContextsEmitted,FormatContextsSuppressed,FormatContextKindsOverflow;
        internal readonly HashSet<(string Marker,string Type)> FormatContextKinds=new();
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
        priorityEnabled=PriorityEnabled,priorityDepth=s.Priority.Count,priorityCapacity=PriorityCapacity,classes=Enum.GetValues<EvidenceClass>().ToDictionary(x=>x.ToString(),x=>new{attempted=Interlocked.Read(ref s.ClassAttempts[(int)x]),dropped=Interlocked.Read(ref s.ClassDrops[(int)x]),accepted=Interlocked.Read(ref s.ClassAccepted[(int)x]),written=Interlocked.Read(ref s.ClassWritten[(int)x]),lostAccepted=s.Failure==null&&Volatile.Read(ref s.Drained)==0?0:Math.Max(0,Interlocked.Read(ref s.ClassAccepted[(int)x])-Interlocked.Read(ref s.ClassWritten[(int)x]))}),traceSeen=Interlocked.Read(ref s.TraceSeen),traceSampled=Interlocked.Read(ref s.TraceSampled),criticalFallback=Interlocked.Read(ref s.CriticalFallback),criticalFallbackFailed=Interlocked.Read(ref s.CriticalFallbackFailed),formatFailures=Interlocked.Read(ref s.FormatFailures),formatContextsEmitted=Interlocked.Read(ref s.FormatContextsEmitted),formatContextsSuppressed=Interlocked.Read(ref s.FormatContextsSuppressed),formatContextKindsOverflow=Interlocked.Read(ref s.FormatContextKindsOverflow),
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
    internal static EvidenceClass Classify(string marker,bool snapshot=false)
        =>snapshot||marker.StartsWith("N5_CURSE_WAVE",StringComparison.Ordinal)||marker=="N5_PERCEPTION_CONSUMER_REGISTRY"||marker=="N5_ENDING_FINISH"||marker.Contains("STRUCTURE",StringComparison.Ordinal)||marker.Contains("DEATH",StringComparison.Ordinal)||marker.Contains("KILL",StringComparison.Ordinal)||marker.Contains("CLOCK",StringComparison.Ordinal)||marker.Contains("GUARD",StringComparison.Ordinal)||marker.Contains("PHASE",StringComparison.Ordinal)||marker.Contains("GAME",StringComparison.Ordinal)||marker is "N5_RUNE_PLATFORM" or "N5_RUNE_PLATFORM_INPUT" or "N5_RUNE_MELEE_COMMAND" or "N5_RUNE_WINDOW_CENSORED" or "N5_RUNE_PICKUP_EVENT" or "N5_RUNE_SELECTED" or "N5_RUNE_INPUT" or "N5_RUNE_NATIVE_PICKUP" or "N5_RUNE_NATIVE_PICKUP_ERROR" or "N5_WALKER_STOMP_CAST" or "N5_WALKER_STOMP_TELEGRAPH" or "N5_WALKER_DAMAGE_EVIDENCE" or "N5_WALKER_DAMAGE_EVIDENCE_ERROR" or "N5_WALKER_DAMAGE_COVERAGE" or "N5_RUNE_COLLECTION" or "N5_ZIPLINE_METRIC" or "N5_CAMP_CLEAR_JOIN" or "N5_ENDING_SELECTED" or "N5_ENDING_TUNING" or "N5_ZIPLINE_TRAVEL" or "N5_ZIPLINE_TRIP_HOLD" or "N5_ZIPLINE_BOARD_REQUEST" or "N5_ZIPLINE_DISMOUNT_REQUEST" or "N5_CAMP_NATIVE_CLEAR" or "N5_CAMP_DAMAGE" or "N5_CAMP_ATTACK" or "N5_ZIPLINE_NATIVE" or "N5_WALKER_SLAM_SAFETY" or "N5_MID_BOSS_OPTION" or "N5_MID_BOSS_SHOT" or "N5_STARTUP_FAULT" or "N5_RUNE_OPTION" or "N5_RUNE_MELEE" or "N5_RUNE_OWN_BUFF_GAIN" or "N5_HOT_STOVE_DPS_RELEASE" or "N5_CAMP_TRIP" or "N5_CAMP_TRIP_END" or "N5_BASE_ASSAULT" or "N5_BASE_ASSAULT_SELECTED" or "N5_ROAMING_OPTIONS" or "N5_ABILITY_LEVELUP" or "N5_ABILITY_PORT" or "N5_NATIVE_ABILITY_COUNTS" or "N5_NATIVE_ACTION_OBSERVED" or "N5_ACTIVITY_FAULT" or "N5_ENDING_NATIVE_OBSERVATION" or "N5_ENDING_APPLIED_DAMAGE" or "N5_OWN_NULL_LEG_DELEGATION" or "N5_UTILITY_WINNER" or "N5_TOWER_DAMAGE_LIMIT" or "N5_SHRINE_FIRE_3D" or "N5_PLINTH_STAGING" or "N5_FIRE_STAND" or "N5_HERO_HEALTH_BINDING"?EvidenceClass.Critical:EvidenceClass.Diagnostic;
    private static bool CriticalFallback(Session s,in Record record)
    {
        try
        {
            var formatted=Format(record);string envelope=JsonSerializer.Serialize(new{journal=record.Path,marker=record.Marker,line=formatted.Line,reason="reserved-capacity-or-worker-unavailable"});
            string encoded=Convert.ToBase64String(Encoding.UTF8.GetBytes(envelope));long id=Interlocked.Increment(ref s.FallbackSequence);int parts=(encoded.Length+511)/512;
            Console.WriteLine("N5_PRIORITY_FALLBACK "+JsonSerializer.Serialize(new{id,parts,chunked=true,scope="reassemble N5_PRIORITY_CHUNK base64 parts before reading record"}));
            for(int part=0;part<parts;part++)Console.WriteLine("N5_PRIORITY_CHUNK "+JsonSerializer.Serialize(new{id,part,parts,base64=encoded.Substring(part*512,Math.Min(512,encoded.Length-part*512))}));
            Interlocked.Increment(ref s.CriticalFallback);return true;
        }
        catch{Interlocked.Increment(ref s.CriticalFallbackFailed);return false;}
    }
    private static bool TryEnqueue(in Record incoming)
    {
        var s=State;var record=incoming with {Class=PriorityEnabled?(incoming.Trace!=null?EvidenceClass.Trace:Classify(incoming.Marker,incoming.Snapshot!=null)):EvidenceClass.Diagnostic};Interlocked.Increment(ref s.Attempted);Interlocked.Increment(ref s.ClassAttempts[(int)record.Class]);
        LossReason? loss=s.Failure!=null?LossReason.WorkerFailed:Volatile.Read(ref s.Closing)!=0?LossReason.Closing:s.Worker==null?LossReason.NotRunning:null;
        if(loss==null)
        {
            try
            {
                var queue=PriorityEnabled&&record.Class==EvidenceClass.Critical?s.Priority:s.Queue;
                if(queue.TryAdd(record))
                {
                    Interlocked.Increment(ref s.Accepted);Interlocked.Increment(ref s.ClassAccepted[(int)record.Class]);int depth=Math.Min(Capacity,s.Queue.Count);
                    Interlocked.Increment(ref s.Depths[depth]);
                    long previous;do{previous=Interlocked.Read(ref s.MaximumDepth);if(previous>=depth)break;}while(Interlocked.CompareExchange(ref s.MaximumDepth,depth,previous)!=previous);
                    return true;
                }
                loss=LossReason.QueueFull;
            }
            catch(InvalidOperationException){loss=LossReason.Closing;}
        }
        if(PriorityEnabled&&record.Class==EvidenceClass.Critical&&CriticalFallback(s,record))return true;
        Interlocked.Increment(ref s.ClassDrops[(int)record.Class]);Lose(s,loss.Value);return false;
    }
    internal static bool EnqueueTraceSummary(string path,TraceCounters counters,bool final)=>TryEnqueue(new(path,"","N5_DECISION_TRACE_SUMMARY",TraceSummary:counters,TraceFinal:final));
    internal static bool EnqueueTrace(string path,in DecisionTracePacket packet)
    {if(PriorityEnabled){var s=State;long ordinal=Interlocked.Increment(ref s.TraceSeen);if((ordinal&15)!=1){Interlocked.Increment(ref s.TraceSampled);packet.Buffer.Release();return true;}}
        if(TryEnqueue(new(path,"","",Trace:packet)))return true;packet.Buffer.Release();return false;}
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
        if(Interlocked.Exchange(ref s.Closing,1)==0){s.WrittenAtDrain=Interlocked.Read(ref s.Written);s.DrainStart=Stopwatch.GetTimestamp();s.Queue.CompleteAdding();s.Priority.CompleteAdding();}
        if(s.Worker is {IsAlive:true} && !s.Worker.Join(TimeSpan.FromSeconds(30)))
        {Lose(s,LossReason.DrainTimeout);Disclose("N5_EVIDENCE_DRAIN",new{complete=false,loss=Summary(s)});return false;}
        // Failed workers cannot serialize outstanding packets, but must return their pool leases.
        while(s.Queue.TryTake(out var pending)){pending.Snapshot?.Buffer.Release();pending.Trace?.Buffer.Release();}
        while(s.Priority.TryTake(out var critical)){critical.Snapshot?.Buffer.Release();critical.Trace?.Buffer.Release();}
        s.LostAccepted=Interlocked.Read(ref s.Accepted)-Interlocked.Read(ref s.Written);
        Volatile.Write(ref s.Drained,1);
        Disclose("N5_EVIDENCE_DRAIN",new{drainMs=s.DrainStart==0?0:Stopwatch.GetElapsedTime(s.DrainStart).TotalMilliseconds,
            recordsDrained=s.Written-s.WrittenAtDrain,written=s.Written,dropped=Dropped(s),complete=Dropped(s)==0 && s.Failure==null,loss=Summary(s)});
        return Dropped(s)==0 && s.Failure==null;
    }
    private static bool TryFormat(Session s,Record record,out Record formatted)
    {
        try{formatted=Format(record);return true;}
        catch(Exception error)
        {
            Interlocked.Increment(ref s.FormatFailures);Interlocked.Increment(ref s.ClassDrops[(int)record.Class]);Lose(s,LossReason.Invalidated);
            static string Short(string value,int length)=>value.Length<=length?value:value[..length];
            var key=(record.Marker,record.Payload?.GetType().FullName??record.Snapshot?.GetType().FullName??record.Trace?.GetType().FullName??"record");
            bool seen=s.FormatContextKinds.Contains(key);
            if(!seen&&s.FormatContextKinds.Count<256)
            {
                s.FormatContextKinds.Add(key);Interlocked.Increment(ref s.FormatContextsEmitted);
                Disclose("N5_EVIDENCE_FORMAT_ERROR",new{marker=Short(record.Marker,60),payloadType=Short(key.Item2,60),error=Short(error.GetType().Name,40),message=Short(error.Message,80),evidenceClass=record.Class.ToString(),scope="first occurrence for marker/type; repeats counted; this record lost, worker continues"});
                CriticalFallback(s,new Record(s.DiagnosticPath,"","N5_EVIDENCE_FORMAT_CONTEXT",Payload:new{originalMarker=record.Marker,payloadType=key.Item2,error=error.ToString(),scope="first exact context per marker/type; original record lost, worker continues"},PrefixPayload:true));
            }
            else
            {
                Interlocked.Increment(ref s.FormatContextsSuppressed);
                if(!seen)Interlocked.Increment(ref s.FormatContextKindsOverflow);
            }
            formatted=default;return false;
        }
    }
    private static Record Format(Record record)=>FormatCore(record) with {Class=record.Class};
    private static Record FormatCore(Record record)
    {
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
    }
    private static bool Take(Session s,out Record record,int timeout)
    {
        if(s.Priority.TryTake(out record))return true;
        return s.Queue.TryTake(out record,Math.Min(timeout,10))||s.Priority.TryTake(out record);
    }
    private static void Run(Session s)
    {
        var streams=new Dictionary<string,StreamWriter>();
        try
        {
            using var completion=new StreamWriter(new FileStream(s.CompletionPath,FileMode.CreateNew,FileAccess.Write,FileShare.Read),new UTF8Encoding(false));
            long statsAt=Stopwatch.GetTimestamp();var batch=new List<Record>(64);
            while(!s.Queue.IsCompleted || !s.Priority.IsCompleted)
            {
                if(!Take(s,out var first,100))
                {
                    if(Stopwatch.GetElapsedTime(statsAt).TotalSeconds>=1)
                    {WriteStats(s,completion,false,0);completion.Flush();((FileStream)completion.BaseStream).Flush(true);statsAt=Stopwatch.GetTimestamp();}
                    continue;
                }
                if(TryFormat(s,first,out var formattedFirst))batch.Add(formattedFirst);long batchStart=Stopwatch.GetTimestamp();
                while(batch.Count<64 && (!s.Queue.IsCompleted || !s.Priority.IsCompleted))
                {
                    int remaining=100-(int)Stopwatch.GetElapsedTime(batchStart).TotalMilliseconds;if(remaining<=0)break;
                    if(Take(s,out var more,remaining)){if(TryFormat(s,more,out var formattedMore))batch.Add(formattedMore);}else break;
                }
                var touched=new HashSet<StreamWriter>();
                foreach(var record in batch)
                {
                    if(!streams.TryGetValue(record.Path,out var stream))streams[record.Path]=stream=new StreamWriter(new FileStream(record.Path,FileMode.CreateNew,FileAccess.Write,FileShare.Read),new UTF8Encoding(false));
                    stream.WriteLine(record.Line);touched.Add(stream);
                }
                foreach(var stream in touched){stream.Flush();((FileStream)stream.BaseStream).Flush(true);}
                foreach(var record in batch)completion.WriteLine(JsonSerializer.Serialize(new{kind="record",journal=Path.GetFileName(record.Path),marker=record.Marker,completedUTC=DateTime.UtcNow}));
                completion.Flush();((FileStream)completion.BaseStream).Flush(true);
                foreach(var completed in batch)Interlocked.Increment(ref s.ClassWritten[(int)completed.Class]);Interlocked.Add(ref s.Written,batch.Count);batch.Clear();
                if(Stopwatch.GetElapsedTime(statsAt).TotalSeconds>=1){WriteStats(s,completion,false,0);statsAt=Stopwatch.GetTimestamp();}
            }
            foreach(var stream in streams.Values){stream.Flush();((FileStream)stream.BaseStream).Flush(true);}
            WriteStats(s,completion,true,s.DrainStart==0?0:Stopwatch.GetElapsedTime(s.DrainStart).TotalMilliseconds);
            completion.Flush();((FileStream)completion.BaseStream).Flush(true);
        }
        catch(Exception error){s.Failure=error;Disclose("N5_EVIDENCE_WORKER_FAILED",new{error=error.GetType().Name,loss=Summary(s)});CriticalFallback(s,new Record(s.DiagnosticPath,"","N5_EVIDENCE_WORKER_CONTEXT",Payload:new{error=error.ToString()},PrefixPayload:true));}
        finally
        {
            foreach(var stream in streams.Values)try{stream.Dispose();}catch(Exception error){s.Failure??=error;}
            if(s.Failure!=null){s.Queue.CompleteAdding();s.Priority.CompleteAdding();while(s.Queue.TryTake(out var pending)){pending.Snapshot?.Buffer.Release();pending.Trace?.Buffer.Release();}while(s.Priority.TryTake(out var critical))CriticalFallback(s,critical);s.LostAccepted=Interlocked.Read(ref s.Accepted)-Interlocked.Read(ref s.Written);Disclose("N5_EVIDENCE_INVALID",Summary(s));}
        }
    }
    private static void WriteStats(Session s,StreamWriter stream,bool final,double drainMs)
    {
        long samples=0;Span<long> counts=stackalloc long[Capacity+1];
        for(int i=0;i<counts.Length;i++){counts[i]=Interlocked.Exchange(ref s.Depths[i],0);samples+=counts[i];}
        long threshold=(long)Math.Ceiling(samples*.95),seen=0;int p95=0;
        for(int i=0;i<counts.Length;i++){seen+=counts[i];if(seen>=threshold){p95=i;break;}}
        stream.WriteLine(JsonSerializer.Serialize(new{kind=final?"shutdown":"worker-stats",cpuMs=CpuMs(),cpuScope="worker thread CPU cumulative; Windows GetThreadTimes, Linux CLOCK_THREAD_CPUTIME_ID",queueDepth=s.Queue.Count,priorityDepth=s.Priority.Count,
            queueMaximum=s.MaximumDepth,queueP95=p95,queueP95Scope="enqueue-event samples since previous stats record",capacity=Capacity,dropped=Dropped(s),written=s.Written,loss=Summary(s),
            drainMs,recordsDrained=final?s.Written-s.WrittenAtDrain:0,drainComplete=final && s.Queue.Count==0 && s.Priority.Count==0 && Dropped(s)==0 && s.Failure==null,completedUTC=DateTime.UtcNow,
            transport="bounded worker; nonthrowing counted enqueue; batch durable flush; completion marker after data flush; missing evidence never changes control"}));
    }
}
