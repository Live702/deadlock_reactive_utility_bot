using System.Diagnostics;
using System.Text.Json;

// Native-free throughput check. This measures ONLY copied-payload enqueue work,
// not policy, native aim, OS/native-console logging, or whole-frame gate results.
static class DiagnosticReplay
{
    public static void Run(string input,string output)
    {
        using var document=JsonDocument.Parse(File.ReadAllText(input));
        var frames=document.RootElement.GetProperty("frames").EnumerateArray()
            .Select(f=>(Tick:f.GetProperty("tick").GetInt32(),Rows:f.GetProperty("rows").EnumerateArray()
                .Select(r=>(Marker:r.GetProperty("marker").GetString()!,Payload:r.GetProperty("payload").Clone())).ToArray())).ToArray();
        string directory=Path.Combine(Path.GetTempPath(),"n6-diagnostic-replay-"+Guid.NewGuid());Directory.CreateDirectory(directory);
        Environment.SetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE",Path.Combine(directory,"completed.jsonl"));
        EvidenceJournalWorker.Attach();
        var samples=new List<double>();long records=0,rejected=0;var clock=Stopwatch.StartNew();
        // Actual64Hz arrival rate; a busy-spin or immediate replay would fabricate overload.
        foreach(var frame in frames)
        {
            double deadline=samples.Count/64d;
            while(clock.Elapsed.TotalSeconds<deadline)Thread.Sleep(1);
            long began=Stopwatch.GetTimestamp();
            foreach(var row in frame.Rows)
            {if(!EvidenceJournalWorker.EnqueueDiagnostic(row.Marker,row.Payload))rejected++;records++;}
            samples.Add(Stopwatch.GetElapsedTime(began).TotalMilliseconds);
        }
        bool drained=EvidenceJournalWorker.DrainForQuit();
        var sorted=samples.Skip(32).Order().ToArray();
        double Quantile(double p)=>sorted[(int)Math.Ceiling(sorted.Length*p)-1];
        var result=new{scope="native-free copied receipt replay; producer enqueue wall time per64Hz batch ONLY; NOT complete policy/native frame time or a forecast gate pass",input,
            tickBatches=frames.Length,records,warmupBatchesExcluded=32,producerMs=new{p50=Quantile(.5),p95=Quantile(.95),p99=Quantile(.99),max=sorted[^1],over15_6=sorted.Count(x=>x>15.6)},
            rejected,drained,loss=EvidenceJournalWorker.LossSummary(),outputDirectory=directory,
            runtime=System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,os=System.Runtime.InteropServices.RuntimeInformation.OSDescription};
        File.WriteAllText(output,JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");
        Console.WriteLine(JsonSerializer.Serialize(result));
        if(rejected!=0||!drained)throw new Exception("offline receipt replay lost evidence");
    }
}
