using System.Diagnostics;
using System.Runtime.InteropServices;
using Bot.Replay;
try
{
    if (args.Length == 1 && args[0] == "self-test")
    {
        Console.WriteLine(TapeJson.Write(SelfTests.Run())); return 0;
    }
    if (args.Length == 4 && args[0] == "replay")
    {
        // Backend is host metadata ONLY. The exact same constructed inputs go to the driver.
        var watch = Stopwatch.StartNew(); var cpu = Process.GetCurrentProcess().TotalProcessorTime;
        var driver = new SliceDriver(); long rows = 0, uncovered = 0;
        using (var output = new StreamWriter(new FileStream(args[2], FileMode.CreateNew, FileAccess.Write)))
        {
            foreach (var frame in TapeJson.Frames(args[1]))
            {
                var row = driver.Step(frame); output.WriteLine(TapeJson.Write(row)); rows++;
                if (row.Verdict == "UNCOVERED") uncovered++;
            }
            output.WriteLine(TapeJson.Write(new { kind = "replay-complete-v1", rows, uncovered,
                runtime = RuntimeInformation.FrameworkDescription, platform = RuntimeInformation.OSDescription,
                architecture = RuntimeInformation.ProcessArchitecture.ToString() }));
        }
        Console.WriteLine(TapeJson.Write(new { verdict = rows == 0 || uncovered > 0 ? "UNCOVERED" : "PASS", backendHostLabel = args[3],
            schema = ReplayFrame.Version, rows, uncovered, elapsedMs = watch.Elapsed.TotalMilliseconds,
            cpuMs = (Process.GetCurrentProcess().TotalProcessorTime - cpu).TotalMilliseconds,
            peakWorkingSetBytes = Process.GetCurrentProcess().PeakWorkingSet64, traceBytes = new FileInfo(args[2]).Length,
            runtime = RuntimeInformation.FrameworkDescription, platform = RuntimeInformation.OSDescription,
            scope = "constructed original pure scorer/activity slice; NOT full native-controller historical certification" }));
        return rows == 0 || uncovered > 0 ? 2 : 0;
    }
    if (args.Length == 3 && args[0] == "compare")
    {
        var result = Comparison.Compare(Comparison.Read(args[1]), Comparison.Read(args[2]));
        Console.WriteLine(TapeJson.Write(result)); return result.Verdict switch { "PASS" => 0, "UNCOVERED" => 2, _ => 1 };
    }
    if (args.Length == 2 && args[0] == "example")
    {
        using var writer = new StreamWriter(new FileStream(args[1], FileMode.CreateNew, FileAccess.Write));
        foreach (var frame in SelfTests.Example()) writer.WriteLine(TapeJson.Write(frame));
        return 0;
    }
    Console.Error.WriteLine("self-test | example <new-tape.jsonl> | replay <tape.jsonl> <new-trace.jsonl> <host-backend-label> | compare <left.jsonl> <right.jsonl>");
    return 64;
}
catch (Exception error)
{
    Console.Error.WriteLine(TapeJson.Write(new { verdict = "ERROR", error = error.GetType().Name, message = error.Message })); return 1;
}
