using System.Diagnostics;
using System.Text.Json;
using MetaBot.Decision.Trace;
using MetaBot.Model;
static class TwelveReplay
{
    internal static void Run(string input,string output)
    {
        using var doc=JsonDocument.Parse(File.ReadAllText(input));var frames=doc.RootElement.GetProperty("frames").EnumerateArray().ToArray();
        string directory=Path.Combine(Path.GetTempPath(),"n6-twelve-load-"+Guid.NewGuid());Directory.CreateDirectory(directory);
        Environment.SetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE",Path.Combine(directory,"completed.jsonl"));
        EvidenceJournalWorker.Attach();long rejected=0,poolEmpty=0,attempted=0;var producer=new List<double>();var clock=Stopwatch.StartNew();long allocation=GC.GetAllocatedBytesForCurrentThread();
        for(int tick=0;tick<frames.Length;tick++)
        {
            while(clock.Elapsed.TotalSeconds<tick/64d)Thread.Sleep(1);
            long at=Stopwatch.GetTimestamp();
            foreach(var r in frames[tick].EnumerateArray())
            {
                attempted++;string kind=r.GetProperty("kind").GetString()!;bool ok;
                if(kind=="trace")
                {
                    byte[] data=Convert.FromBase64String(r.GetProperty("data").GetString()!);
                    if(data.Length%256!=0||data.Length>64*256)throw new Exception("invalid projected batch");
                    var buffer=TraceBuffer.TryRent();if(buffer==null){poolEmpty++;continue;}
                    data.CopyTo(buffer.Bytes,0);buffer.Count=data.Length/256;ok=EvidenceJournalWorker.EnqueueTrace(Path.Combine(directory,"trace.jsonl"),new(buffer));
                }
                else if(kind=="raw")ok=EvidenceJournalWorker.Enqueue(Path.Combine(directory,r.GetProperty("journal").GetString()!),r.GetProperty("line").GetString()!,r.GetProperty("marker").GetString()!);
                else ok=EvidenceJournalWorker.EnqueueDiagnostic(r.GetProperty("marker").GetString()!,r.GetProperty("payload").Clone());
                if(!ok)rejected++;
            }
            producer.Add(Stopwatch.GetElapsedTime(at).TotalMilliseconds);
        }
        long bytesAllocated=GC.GetAllocatedBytesForCurrentThread()-allocation;long draining=Stopwatch.GetTimestamp();bool complete=EvidenceJournalWorker.DrainForQuit();double drainMs=Stopwatch.GetElapsedTime(draining).TotalMilliseconds;
        object Distribution(IEnumerable<double> values)
        {var a=values.Order().ToArray();return new{count=a.Length,p50=a.Length==0?0:a[(int)Math.Ceiling(a.Length*.5)-1],p95=a.Length==0?0:a[(int)Math.Ceiling(a.Length*.95)-1],max=a.LastOrDefault()};}
        long bytes=Directory.GetFiles(directory).Sum(p=>new FileInfo(p).Length);var result=new{scope="native-free projected12-seat evidence LOAD, not a match simulation/native-frame/Windows-disk acceptance forecast; diagnostic JsonElement payloads and preformatted frame envelopes differ from producer allocation/types",input,outputDirectory=directory,ticks=frames.Length,attempted,rejected,poolEmpty,complete,loss=EvidenceJournalWorker.LossSummary(),bytes,elapsedSeconds=clock.Elapsed.TotalSeconds,producerAllocatedBytes=bytesAllocated,producerMs=Distribution(producer),workerFormatMs=Distribution(EvidenceJournalWorker.ReplayFormatMs),workerDurabilityPhaseMs=Distribution(EvidenceJournalWorker.ReplayDurabilityMs),durabilityScope="data fsync + completion serialization/fsync per batch, instrumented test build ONLY; not isolated OS flush latency",drainMs,runtime=System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,os=System.Runtime.InteropServices.RuntimeInformation.OSDescription};
        File.WriteAllText(output,JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");Console.WriteLine(JsonSerializer.Serialize(result));
        if(rejected!=0||poolEmpty!=0||!complete)throw new Exception("twelve projected evidence replay lost records");
    }
}
