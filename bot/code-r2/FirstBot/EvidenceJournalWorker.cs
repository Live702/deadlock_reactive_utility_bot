using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
// Single bounded disk transport. Receives immutable serialized strings; never calls the game API.
internal static class EvidenceJournalWorker
{
    private sealed record Record(string Path,string Line,string Marker,Func<(string Line,string Marker)>? Generate=null);
    private const int Capacity=256;
    private static BlockingCollection<Record>? Queue;
    private static Thread? Worker;
    private static int Owners,Dropped,MaximumDepth;
    private static long Written;
    private static readonly ConcurrentQueue<int> Depths=new();
    private static Exception? Failure;
    private static string CompletionPath="";
    private static long DrainStart,WrittenAtDrain;
    internal static void Invalidate(string reason){Interlocked.Increment(ref Dropped);Console.WriteLine("N5_EVIDENCE_INVALID "+reason);}
    internal static bool Running=>Queue!=null;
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
        Queue=new(Capacity);Dropped=0;MaximumDepth=0;Written=0;Failure=null;DrainStart=0;WrittenAtDrain=0;
        Worker=new Thread(Run){IsBackground=true,Name="N5 bounded evidence writer"};Worker.Start();
    }
    internal static void Enqueue(string path,string line,string marker)
    {
        if(Queue==null || Failure!=null || !Queue.TryAdd(new(path,line,marker)))
        {Interlocked.Increment(ref Dropped);throw new InvalidOperationException("Evidence worker overflow/failure: run invalid",Failure);}
        int depth=Queue.Count;Depths.Enqueue(depth);MaximumDepth=Math.Max(MaximumDepth,depth);
    }
    // Capture native values before calling this; factory runs only on disk worker.
    internal static void EnqueueDeferred(string path,Func<(string Line,string Marker)> generate)
    {
        if(Queue==null || Failure!=null || !Queue.TryAdd(new(path,"","",generate)))
        {Interlocked.Increment(ref Dropped);throw new InvalidOperationException("Evidence worker overflow/failure: run invalid",Failure);}
        int depth=Queue.Count;Depths.Enqueue(depth);MaximumDepth=Math.Max(MaximumDepth,depth);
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
                batch.Add(first);
                long batchStart=Stopwatch.GetTimestamp();
                while(batch.Count<64 && !Queue.IsCompleted)
                {
                    int remaining=100-(int)Stopwatch.GetElapsedTime(batchStart).TotalMilliseconds;if(remaining<=0)break;
                    if(Queue.TryTake(out var more,remaining))batch.Add(more);else break;
                }
                for(int i=0;i<batch.Count;i++)if(batch[i].Generate is {} generate)
                {var generated=generate();batch[i]=batch[i] with {Line=generated.Line,Marker=generated.Marker,Generate=null};}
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
        var depths=new List<int>();while(Depths.TryDequeue(out int depth))depths.Add(depth);depths.Sort();
        stream.WriteLine(JsonSerializer.Serialize(new{kind=final?"shutdown":"worker-stats",cpuMs=CpuMs(),cpuScope="worker thread CPU cumulative; Windows GetThreadTimes, Linux CLOCK_THREAD_CPUTIME_ID",queueDepth=Queue!.Count,
            queueMaximum=MaximumDepth,queueP95=depths.Count==0?0:depths[(int)Math.Ceiling(.95*depths.Count)-1],queueP95Scope="enqueue-event samples since previous stats record",capacity=Capacity,dropped=Dropped,written=Written,
            drainMs,recordsDrained=final?Written-WrittenAtDrain:0,drainComplete=final && Queue.Count==0 && Dropped==0,completedUTC=DateTime.UtcNow,transport="one bounded worker, immutable serialized payloads, batch durable flush, completion marker after data flush"}));
    }
}
