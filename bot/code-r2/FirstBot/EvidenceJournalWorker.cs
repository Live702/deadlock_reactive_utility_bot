using System.Collections.Concurrent;
using MetaBot.Model;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
// Single bounded disk transport. Receives immutable serialized strings; never calls the game API.
internal static class EvidenceJournalWorker
{
    private readonly record struct Record(string Path,string Line,string Marker,Func<(string Line,string Marker)>? Generate=null,Combat028Packet? Packet=null,WorldSnapshotPacket? Snapshot=null);
    private const int Capacity=256;
    private static BlockingCollection<Record>? Queue;
    private static Thread? Worker;
    private static int Owners,Dropped,MaximumDepth;
    private static long Written;
    private static readonly long[] DepthHistogram=new long[Capacity+1];
    private static Exception? Failure;
    private static string CompletionPath="";
    private static long DrainStart,WrittenAtDrain;
    internal static void Invalidate(string reason){Interlocked.Increment(ref Dropped);Console.WriteLine("N5_EVIDENCE_INVALID "+reason);}
    internal static bool Running=>Queue!=null;
    internal static int PendingRecords=>Queue?.Count??0;
    internal static bool Invalid=>Failure!=null || Volatile.Read(ref Dropped)!=0;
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
        CompletionPath=Environment.GetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE")??throw new InvalidOperationException("Evidence completion journal required");
        Queue=new(new FixedRecordQueue<Record>(Capacity),Capacity);Array.Clear(DepthHistogram);Dropped=0;MaximumDepth=0;Written=0;Failure=null;DrainStart=0;WrittenAtDrain=0;
        Worker=new Thread(Run){IsBackground=true,Name="N5 bounded evidence writer"};Worker.Start();
    }
    internal static void Enqueue(string path,string line,string marker)
    {
        if(Queue==null || Failure!=null || !Queue.TryAdd(new(path,line,marker)))
        {Interlocked.Increment(ref Dropped);throw new InvalidOperationException("Evidence worker overflow/failure: run invalid",Failure);}
        int depth=Queue.Count;Interlocked.Increment(ref DepthHistogram[depth]);MaximumDepth=Math.Max(MaximumDepth,depth);
    }
    internal static void EnqueueDeferred(string path,Func<(string Line,string Marker)> generate)
    {
        if(Queue==null || Failure!=null || !Queue.TryAdd(new(path,"","",Generate:generate)))
        {Interlocked.Increment(ref Dropped);throw new InvalidOperationException("Evidence worker overflow/failure: run invalid",Failure);}
        int depth=Queue.Count;Interlocked.Increment(ref DepthHistogram[depth]);MaximumDepth=Math.Max(MaximumDepth,depth);
    }
    internal static void Enqueue028(string path,in Combat028Packet packet)
    {
        if(Queue==null || Failure!=null || !Queue.TryAdd(new(path,"","",Packet:packet)))
        {Interlocked.Increment(ref Dropped);throw new InvalidOperationException("Evidence worker overflow/failure: run invalid",Failure);}
        int depth=Queue.Count;Interlocked.Increment(ref DepthHistogram[depth]);MaximumDepth=Math.Max(MaximumDepth,depth);
    }
    internal static void EnqueueSnapshot(string path,in WorldSnapshotPacket packet)
    {
        if(Queue==null || Failure!=null || !Queue.TryAdd(new(path,"","",Snapshot:packet)))
        {Interlocked.Increment(ref Dropped);throw new InvalidOperationException("Evidence snapshot overflow/failure: run invalid",Failure);}
        int depth=Queue.Count;Interlocked.Increment(ref DepthHistogram[depth]);MaximumDepth=Math.Max(MaximumDepth,depth);
    }
    internal static void Detach()
    {
        if(--Owners!=0 || Queue==null)return;
        DrainForQuit();
    }
    internal static void DrainForQuit()
    {
        if(Queue==null)return;
        WrittenAtDrain=Interlocked.Read(ref Written);DrainStart=Stopwatch.GetTimestamp();Queue!.CompleteAdding();
        if(!Worker!.Join(TimeSpan.FromSeconds(30)))throw new InvalidOperationException("Evidence drain incomplete: run invalid");
        if(Failure!=null || Dropped!=0)throw new InvalidOperationException("Evidence writer lost records: run invalid",Failure);
        Console.WriteLine("N5_EVIDENCE_DRAIN "+JsonSerializer.Serialize(new{drainMs=Stopwatch.GetElapsedTime(DrainStart).TotalMilliseconds,recordsDrained=Written-WrittenAtDrain,written=Written,dropped=Dropped,complete=true,scope="main-thread post-window join, including final completion-marker durability"}));
        Queue.Dispose();Queue=null;Worker=null;
    }
    private static Record Format(Record record)
    {
        if(record.Snapshot is not{} packet)return record;
        var formatted=packet.FormatOnWorker();return new(record.Path,formatted.Line,formatted.Marker);
    }
    private static void Run()
    {
        var streams=new Dictionary<string,StreamWriter>();
        try
        {
            using var completion=new StreamWriter(new FileStream(CompletionPath,FileMode.CreateNew,FileAccess.Write,FileShare.Read),new UTF8Encoding(false));
            long statsAt=Stopwatch.GetTimestamp();var batch=new List<Record>(64);
            while(!Queue!.IsCompleted)
            {
                if(!Queue.TryTake(out var first,100))
                {
                    if(Stopwatch.GetElapsedTime(statsAt).TotalSeconds>=1)
                    {WriteStats(completion,false,0);completion.Flush();((FileStream)completion.BaseStream).Flush(true);statsAt=Stopwatch.GetTimestamp();}
                    continue;
                }
                batch.Add(Format(first));
                long batchStart=Stopwatch.GetTimestamp();
                while(batch.Count<64 && !Queue.IsCompleted)
                {
                    int remaining=100-(int)Stopwatch.GetElapsedTime(batchStart).TotalMilliseconds;if(remaining<=0)break;
                    if(Queue.TryTake(out var more,remaining))batch.Add(Format(more));else break;
                }
                for(int i=0;i<batch.Count;i++)
                {
                    if(batch[i].Packet is {} packet){var generated=packet.FormatOnWorker();batch[i]=batch[i] with {Line=generated.Line,Marker=generated.Marker,Packet=null};}
                    else if(batch[i].Generate is {} generate){var generated=generate();batch[i]=batch[i] with {Line=generated.Line,Marker=generated.Marker,Generate=null};}
                }
                var touched=new HashSet<StreamWriter>();
                foreach(var record in batch)
                {
                    if(!streams.TryGetValue(record.Path,out var stream))streams[record.Path]=stream=new StreamWriter(new FileStream(record.Path,FileMode.CreateNew,FileAccess.Write,FileShare.Read),new UTF8Encoding(false));
                    stream.WriteLine(record.Line);touched.Add(stream);
                }
                // Flush per batch, never per record. Completion markers follow durable data flushes.
                foreach(var stream in touched){stream.Flush();((FileStream)stream.BaseStream).Flush(true);}
                foreach(var record in batch)
                {completion.WriteLine(JsonSerializer.Serialize(new{kind="record",journal=Path.GetFileName(record.Path),marker=record.Marker,completedUTC=DateTime.UtcNow}));Interlocked.Increment(ref Written);}
                batch.Clear();
                if(Stopwatch.GetElapsedTime(statsAt).TotalSeconds>=1)
                {WriteStats(completion,false,0);statsAt=Stopwatch.GetTimestamp();}
                completion.Flush();((FileStream)completion.BaseStream).Flush(true);
            }
            foreach(var stream in streams.Values){stream.Flush();((FileStream)stream.BaseStream).Flush(true);}
            WriteStats(completion,true,DrainStart==0?0:Stopwatch.GetElapsedTime(DrainStart).TotalMilliseconds);
            completion.Flush();((FileStream)completion.BaseStream).Flush(true);
        }
        catch(Exception error){Failure=error;Interlocked.Increment(ref Dropped);}
        finally{foreach(var stream in streams.Values)stream.Dispose();}
    }
    private static void WriteStats(StreamWriter stream,bool final,double drainMs)
    {
        long samples=0;Span<long> counts=stackalloc long[Capacity+1];
        for(int i=0;i<counts.Length;i++){counts[i]=Interlocked.Exchange(ref DepthHistogram[i],0);samples+=counts[i];}
        long threshold=(long)Math.Ceiling(samples*.95),seen=0;int p95=0;
        for(int i=0;i<counts.Length;i++){seen+=counts[i];if(seen>=threshold){p95=i;break;}}
        stream.WriteLine(JsonSerializer.Serialize(new{kind=final?"shutdown":"worker-stats",cpuMs=CpuMs(),cpuScope="worker thread CPU cumulative; Windows GetThreadTimes, Linux CLOCK_THREAD_CPUTIME_ID",queueDepth=Queue!.Count,
            queueMaximum=MaximumDepth,queueP95=p95,queueP95Scope="enqueue-event samples since previous stats record",capacity=Capacity,dropped=Dropped,written=Written,
            drainMs,recordsDrained=final?Written-WrittenAtDrain:0,drainComplete=final && Queue.Count==0 && Dropped==0,completedUTC=DateTime.UtcNow,transport="one bounded worker, immutable serialized payloads, batch durable flush, completion marker after data flush"}));
    }
}
