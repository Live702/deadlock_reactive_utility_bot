using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace MetaBot.Model;

// Independent from EvidenceJournalWorker: no shared queue, failure flag, buffer,
// completion file, or loss counter. CPU, heap and disk remain shared resources.
internal sealed class UtilityBoundaryJournal(string completionPath,int capacity=128,long maximumBytes=4L*1024*1024*1024)
{
    private sealed record Record(string Path,object Payload,string Marker);
    private readonly BlockingCollection<Record> queue=new(new ConcurrentQueue<Record>(),capacity);
    private Thread? worker;
    private Exception? failure;
    private long attempted,accepted,written,auxiliarySkipped,queueFull,closing,failed,bytes;
    private long maximumDepth;
    private int closed,started,drained;
    private double formatMs,flushMs;
    private readonly long dataLimit=maximumBytes>0?maximumBytes:throw new ArgumentOutOfRangeException(nameof(maximumBytes));
    private readonly long startedAt=Stopwatch.GetTimestamp();
    private bool diskCapHit;
    private float? firstPacketTime,capPacketTime;
    private double? capWallSecondsSinceWorkerStart;

    internal void Start()
    {
        if(Interlocked.Exchange(ref started,1)!=0)return;
        try{worker=new Thread(Run){IsBackground=true,Name="N5 scoped boundary writer"};worker.Start();}
        catch(Exception error){failure=error;Interlocked.Increment(ref failed);}
    }
    internal bool TryEnqueue(string path,object payload,string marker)
    {
        Interlocked.Increment(ref attempted);
        if(Volatile.Read(ref closed)!=0){Interlocked.Increment(ref closing);return false;}
        if(failure!=null){Interlocked.Increment(ref failed);return false;}
        try
        {
            if(!queue.TryAdd(new(path,payload,marker))){Interlocked.Increment(ref queueFull);return false;}
            Interlocked.Increment(ref accepted);long depth=queue.Count,old;
            do{old=Interlocked.Read(ref maximumDepth);if(depth<=old)break;}
            while(Interlocked.CompareExchange(ref maximumDepth,depth,old)!=old);
            return true;
        }
        catch(InvalidOperationException){Interlocked.Increment(ref closing);return false;}
    }
    internal object Summary()=>new{
        schema="utility-boundary-worker-v1",attempted=Interlocked.Read(ref attempted),accepted=Interlocked.Read(ref accepted),written=Interlocked.Read(ref written),
        rejected=Interlocked.Read(ref queueFull)+Interlocked.Read(ref closing)+Interlocked.Read(ref failed),auxiliarySkipped=Interlocked.Read(ref auxiliarySkipped),
        queueFull=Interlocked.Read(ref queueFull),closing=Interlocked.Read(ref closing),workerFailed=Interlocked.Read(ref failed),
        lostAccepted=Volatile.Read(ref drained)!=0?Math.Max(0,Interlocked.Read(ref accepted)-Interlocked.Read(ref written)):(long?)null,
        queueDepth=queue.Count,queueMaximum=Interlocked.Read(ref maximumDepth),capacity,bytesWritten=Interlocked.Read(ref bytes),
        formatWallMs=formatMs,flushWallMs=flushMs,error=failure?.GetType().Name,drainComplete=Complete,
        maximumDataBytes=dataLimit,diskCapHit,capPacketTime,firstPacketTime,capWallSecondsSinceWorkerStart,
        capSecondsSinceFirstPacket=capPacketTime.HasValue&&firstPacketTime.HasValue?(float?)(capPacketTime.Value-firstPacketTime.Value):null,
        scope="boundary-only queue/worker; no trace/evidence queue mutation; CPU,GC,disk isolation is NOT claimed"};
    private bool Complete=>Volatile.Read(ref drained)!=0&&failure==null&&queue.Count==0&&accepted==written&&queueFull==0&&closing==0&&failed==0;
    internal bool Drain()
    {
        Start();
        if(Interlocked.Exchange(ref closed,1)==0)queue.CompleteAdding();
        if(worker is{IsAlive:true}&&!worker.Join(TimeSpan.FromSeconds(30))){failure??=new TimeoutException("boundary drain timeout");return false;}
        Volatile.Write(ref drained,1);return Complete;
    }
    private void Run()
    {
        var streams=new Dictionary<string,StreamWriter>(StringComparer.Ordinal);
        try
        {
            using var completion=new StreamWriter(new FileStream(completionPath,FileMode.CreateNew,FileAccess.Write,FileShare.Read),new UTF8Encoding(false));
            var batch=new List<(Record Record,string Json,int Bytes,int? SkippedOriginalBytes)>(8);long statsAt=Stopwatch.GetTimestamp();
            while(!queue.IsCompleted)
            {
                if(!queue.TryTake(out var first,100))
                {
                    if(Stopwatch.GetElapsedTime(statsAt).TotalSeconds>=1){WriteStats(completion,false);statsAt=Stopwatch.GetTimestamp();}
                    continue;
                }
                void Format(Record record)
                {
                    long at=Stopwatch.GetTimestamp();
                    string json=record.Payload is UtilityBoundaryCapture.Packet packet?packet.FormatOnWorker():JsonSerializer.Serialize(record.Payload);
                    if(record.Payload is UtilityBoundaryCapture.Packet observed)firstPacketTime??=observed.Time;
                    int count=Encoding.UTF8.GetByteCount(json);int? skippedOriginalBytes=null;
                    if(count>UtilityBoundaryCapture.MaximumPayloadBytes)
                    {
                        if(record.Payload is UtilityBoundaryCapture.Packet)throw new InvalidDataException("boundary packet exceeds1MiB after fallback");
                        skippedOriginalBytes=count;
                        // Preserve the transport and subsequent records, but do not count a
                        // placeholder as a successfully written input. LostAccepted and
                        // Drain's accepted==written gate keep this capture incomplete.
                        json=JsonSerializer.Serialize(new{schema="utility-boundary-auxiliary-skip-v1",kind="skip",reason="AuxiliaryPayloadTooLarge",
                            journal=BoundedLabel(Path.GetFileName(record.Path)),marker=BoundedLabel(record.Marker),originalUtf8Bytes=count,
                            maximumPayloadBytes=UtilityBoundaryCapture.MaximumPayloadBytes});
                        count=Encoding.UTF8.GetByteCount(json);
                    }
                    formatMs+=Stopwatch.GetElapsedTime(at).TotalMilliseconds;batch.Add((record,json,count+1,skippedOriginalBytes));
                }
                Format(first);
                while(batch.Count<8&&queue.TryTake(out var more))Format(more);
                if(Interlocked.Read(ref bytes)+batch.Sum(x=>(long)x.Bytes)>dataLimit)
                {
                    diskCapHit=true;capPacketTime=batch.Select(x=>x.Record.Payload).OfType<UtilityBoundaryCapture.Packet>().Select(x=>(float?)x.Time).FirstOrDefault();
                    capWallSecondsSinceWorkerStart=Stopwatch.GetElapsedTime(startedAt).TotalSeconds;
                    failure=new IOException("declared boundary data byte cap");Interlocked.Increment(ref failed);
                    Interlocked.Exchange(ref closed,1);queue.CompleteAdding();
                    Volatile.Write(ref drained,1);WriteStats(completion,true);break;
                }
                var touched=new HashSet<StreamWriter>();long flushAt=Stopwatch.GetTimestamp();
                foreach(var(record,json,_,_)in batch)
                {
                    if(!streams.TryGetValue(record.Path,out var stream))streams[record.Path]=stream=new StreamWriter(new FileStream(record.Path,FileMode.CreateNew,FileAccess.Write,FileShare.Read),new UTF8Encoding(false));
                    stream.WriteLine(json);touched.Add(stream);
                }
                foreach(var stream in touched){stream.Flush();((FileStream)stream.BaseStream).Flush(true);}
                foreach(var(record,_,count,skippedOriginalBytes)in batch)
                {
                    if(skippedOriginalBytes.HasValue)
                        completion.WriteLine(JsonSerializer.Serialize(new{schema="utility-boundary-completion-v1",kind="skip",journal=BoundedLabel(Path.GetFileName(record.Path)),marker=BoundedLabel(record.Marker),
                            captureSequence=(long?)null,bytes=count,originalUtf8Bytes=skippedOriginalBytes.Value,reason="AuxiliaryPayloadTooLarge"}));
                    else
                        completion.WriteLine(JsonSerializer.Serialize(new{schema="utility-boundary-completion-v1",kind="record",journal=Path.GetFileName(record.Path),marker=record.Marker,
                            captureSequence=record.Payload is UtilityBoundaryCapture.Packet packet?(long?)packet.CaptureSequence:null,bytes=count}));
                }
                completion.Flush();((FileStream)completion.BaseStream).Flush(true);flushMs+=Stopwatch.GetElapsedTime(flushAt).TotalMilliseconds;
                int skipped=batch.Count(x=>x.SkippedOriginalBytes.HasValue);
                Interlocked.Add(ref written,batch.Count-skipped);Interlocked.Add(ref auxiliarySkipped,skipped);
                Interlocked.Add(ref bytes,batch.Sum(x=>(long)x.Bytes));batch.Clear();
                if(Stopwatch.GetElapsedTime(statsAt).TotalSeconds>=1){WriteStats(completion,false);statsAt=Stopwatch.GetTimestamp();}
            }
            Volatile.Write(ref drained,1);WriteStats(completion,true);
        }
        catch(Exception error){failure=error;Interlocked.Increment(ref failed);}
        finally
        {
            foreach(var stream in streams.Values)try{stream.Dispose();}catch(Exception error){failure??=error;}
            if(failure!=null){Interlocked.Exchange(ref closed,1);queue.CompleteAdding();while(queue.TryTake(out _)){};}
        }
    }
    private static string BoundedLabel(string value)=>value.Length<=256?value:value[..256];
    private void WriteStats(StreamWriter completion,bool final)
    {
        completion.WriteLine(JsonSerializer.Serialize(new{schema="utility-boundary-worker-stats-v1",kind=final?"shutdown":"worker-stats",final,summary=Summary()}));
        completion.Flush();((FileStream)completion.BaseStream).Flush(true);
    }
}
