using System.Diagnostics;
using System.Runtime.InteropServices;
using Bot.Replay;
using Bot.Replay.Production;
try
{
    if (args.Length == 1 && args[0] == "self-test")
    {
        Console.WriteLine(TapeJson.Write(ControllerTests.Run())); return 0;
    }
    if(args.Length==2&&args[0] is "coverage-traces" or "coverage-traces-executor")
    {
        if(args[0]=="coverage-traces-executor")Environment.SetEnvironmentVariable("N6_REPLAY_OWN_EXECUTOR","1");
        Directory.CreateDirectory(args[1]);
        foreach(var scenario in CoverageScenarios.All())
        {
            var rows=CoverageScenarios.Execute(scenario);
            using var writer=new StreamWriter(new FileStream(Path.Combine(args[1],scenario.Id+".jsonl"),FileMode.CreateNew));
            foreach(var row in rows)writer.WriteLine(TapeJson.Write(row));
            writer.WriteLine(TapeJson.Write(new{kind="replay-complete-v1",rows=rows.Length,uncovered=rows.Count(r=>r.Verdict=="UNCOVERED"),runtime=RuntimeInformation.FrameworkDescription,platform=RuntimeInformation.OSDescription,architecture=RuntimeInformation.ProcessArchitecture.ToString()}));
        }
        if(args[0]=="coverage-traces-executor")
        {
            using var evidence=new StreamWriter(new FileStream(Path.Combine(args[1],"executor-evidence.json"),FileMode.CreateNew));
            evidence.Write(TapeJson.Write(OwnArrivalActuatorEvidence.Rows));
        }
        Console.WriteLine(TapeJson.Write(new{verdict="PASS",scope="constructed coverage traces; no golden approval implied",scenarios=CoverageScenarios.All().Length}));return 0;
    }
    if (args.Length == 4 && args[0] == "replay")
    {
        // Backend is host metadata ONLY. The exact same constructed inputs go to the driver.
        var watch = Stopwatch.StartNew(); var cpu = Process.GetCurrentProcess().TotalProcessorTime;
        var driver = new ControllerDriver(); long rows = 0, uncovered = 0;
        using (var output = new StreamWriter(new FileStream(args[2], FileMode.CreateNew, FileAccess.Write)))
        {
            foreach (var row in driver.Read(args[1]))
            {
                output.WriteLine(TapeJson.Write(row)); rows++;
                if (row.Verdict == "UNCOVERED") uncovered++;
            }
            output.WriteLine(TapeJson.Write(new { kind = "replay-complete-v1", rows, uncovered,
                runtime = RuntimeInformation.FrameworkDescription, platform = RuntimeInformation.OSDescription,
                architecture = RuntimeInformation.ProcessArchitecture.ToString() }));
        }
        Console.WriteLine(TapeJson.Write(new { verdict = rows == 0 || uncovered > 0 ? "UNCOVERED" : "PASS", backendHostLabel = args[3],
            schema = ControllerFrame.Version, rows, uncovered, elapsedMs = watch.Elapsed.TotalMilliseconds,
            cpuMs = (Process.GetCurrentProcess().TotalProcessorTime - cpu).TotalMilliseconds,
            peakWorkingSetBytes = Process.GetCurrentProcess().PeakWorkingSet64, traceBytes = new FileInfo(args[2]).Length,
            runtime = RuntimeInformation.FrameworkDescription, platform = RuntimeInformation.OSDescription,
            scope = "exact-source production Plan/Apply utility prefix; historical replay needs complete recorded providers/state" }));
        return rows == 0 || uncovered > 0 ? 2 : 0;
    }
    if (args.Length == 3 && args[0] is "compare" or "compare-semantic")
    {
        var left=Comparison.Read(args[1]);var right=Comparison.Read(args[2]);
        if(args[0]=="compare-semantic"){left=WithoutCoverageWitness(left);right=WithoutCoverageWitness(right);}
        var result = Comparison.Compare(left,right);
        Console.WriteLine(TapeJson.Write(result)); return result.Verdict switch { "PASS" => 0, "UNCOVERED" => 2, _ => 1 };
    }
    if (args.Length == 2 && args[0] == "example")
    {
        using var writer = new StreamWriter(new FileStream(args[1], FileMode.CreateNew, FileAccess.Write));
        foreach (var line in ControllerTests.Example()) writer.WriteLine(line);
        return 0;
    }
    Console.Error.WriteLine("self-test | example <new-tape.jsonl> | replay <tape.jsonl> <new-trace.jsonl> <host-backend-label> | compare <left.jsonl> <right.jsonl>");
    return 64;
}
catch (Exception error)
{
    Console.Error.WriteLine(TapeJson.Write(new { verdict = "ERROR", error = error.GetType().Name, message = error.Message })); return 1;
}

static IEnumerable<ReplayRow> WithoutCoverageWitness(IEnumerable<ReplayRow> rows)
{
    foreach(var row in rows)
    {
        if(row.Controller is not{} state){yield return row;continue;}
        var copy=System.Text.Json.Nodes.JsonNode.Parse(state.GetRawText())!.AsObject();
        copy.Remove("coverageWitness");
        yield return row with{Controller=System.Text.Json.JsonSerializer.SerializeToElement(copy,TapeJson.Options)};
    }
}
