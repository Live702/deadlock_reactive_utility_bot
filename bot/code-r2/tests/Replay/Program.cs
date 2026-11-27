using System.Diagnostics;
using System.Runtime.InteropServices;
using Bot.Replay;
using Bot.Replay.Production;
try
{
    if(args.Length==2&&args[0]=="lr-importer-self-test")
    {Console.WriteLine(TapeJson.Write(Bot.Replay.LightRecorder.LrImporterTests.Run(args[1])));return 0;}
    if(args.Length==6&&args[0]=="lr-replay")
    {
        var result=Bot.Replay.LightRecorder.LrRunner.Run(args[1],args[2],args[3],args[4],args[5]);
        Console.WriteLine(TapeJson.Write(result.Report));return result.Exit;
    }
    if(args.Length==2&&args[0]=="lr-primitives-self-test")
    {Console.WriteLine(TapeJson.Write(Bot.Replay.LightRecorder.LrPrimitiveTests.Run(args[1])));return 0;}
    if(args.Length==1&&args[0]=="recorded-fixture-self-test")
    {Console.WriteLine(TapeJson.Write(RecordedFixtureTests.Run()));return 0;}
    if(args.Length==1&&args[0]=="command-replay-self-test")
    {Console.WriteLine(TapeJson.Write(CommandReplayTests.Run()));return 0;}
    if(args.Length==1&&args[0]=="checkpoint-self-test")
    {Console.WriteLine(TapeJson.Write(CheckpointTests.Run()));return 0;}
    if(args.Length==4&&args[0]=="boundary-replay"||args.Length==5&&args[0]=="boundary-phase-replay")
    {
        var importer=new BoundaryImporter();importer.ReadProfiles(args[2]);
        long rows=0,uncovered=0,diverged=0;
        var phases=args.Length==5?args[4].Split(',').ToHashSet():null;
        if(phases is not null&&phases.Any(p=>p is not("Plan.End" or "Apply.End" or "ApplyNativeInput.End")))throw new ArgumentException("unknown phase filter");
        var perPhase=new Dictionary<string,Dictionary<string,long>>();var missing=new Dictionary<string,long>();var excluded=new Dictionary<string,long>();
        using(var output=new StreamWriter(new FileStream(args[3],FileMode.CreateNew,FileAccess.Write)))
        {
            foreach(string line in File.ReadLines(args[1]))
            {
                if(string.IsNullOrWhiteSpace(line))continue;
                using var packet=System.Text.Json.JsonDocument.Parse(line);
                string phase=packet.RootElement.GetProperty("phase").GetString()!;
                if(phases is not null&&!phases.Contains(phase)){excluded[phase]=excluded.GetValueOrDefault(phase)+1;continue;}
                var row=importer.Replay(packet.RootElement,Path.GetFileName(args[1]));
                if(!perPhase.TryGetValue(phase,out var tally))perPhase[phase]=tally=new();tally[row.Verdict]=tally.GetValueOrDefault(row.Verdict)+1;
                foreach(string reason in row.MissingInputs){string key=phase+": "+reason;missing[key]=missing.GetValueOrDefault(key)+1;}
                rows++;if(row.Verdict=="UNCOVERED")uncovered++;if(row.Verdict=="DIVERGED")diverged++;
                output.WriteLine(TapeJson.Write(row));
            }
        }
        Console.WriteLine(TapeJson.Write(new{verdict=diverged>0?"DIVERGED":rows==0||uncovered>0?"UNCOVERED":"PASS",rows,uncovered,diverged,
            goldenVersion=GoldenSuite.Version,readVocabularyVersion=ReadVocabulary.Version,perPhase,missingInputs=missing,excludedPhases=excluded,scope="pointwise recorded utility prefixes only; scheduling, producer admission algorithm and physical actuation excluded; ledger coverage validated separately"}));
        return diverged>0?1:rows==0||uncovered>0?2:0;
    }
    if (args.Length == 1 && args[0] == "golden-check")
    { var report=GoldenSuite.CompareCases(); Console.WriteLine(TapeJson.Write(report)); return report.Verdict=="PASS"?0:report.Verdict=="DIVERGED"?1:2; }
    if (args.Length == 2 && args[0] == "freeze-goldens")
    { GoldenSuite.Freeze(args[1]); return 0; }
    if (args.Length == 1 && args[0] == "coverage-self-test")
    {
        Console.WriteLine(TapeJson.Write(CoverageScenarios.RunChecks())); return 0;
    }
    if (args.Length == 1 && args[0] == "self-test")
    {
        Console.WriteLine(TapeJson.Write(new { controller=ControllerTests.Run(), checkpoint=CheckpointTests.Run(), coverage=CoverageScenarios.RunChecks(), goldens=GoldenSuite.RunChecks(), recorded=RecordedFixtureTests.Run(), command=CommandReplayTests.Run() })); return 0;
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
            schema = ControllerFrame.Version, goldenVersion = GoldenSuite.Version, rows, uncovered, elapsedMs = watch.Elapsed.TotalMilliseconds,
            cpuMs = (Process.GetCurrentProcess().TotalProcessorTime - cpu).TotalMilliseconds,
            peakWorkingSetBytes = Process.GetCurrentProcess().PeakWorkingSet64, traceBytes = new FileInfo(args[2]).Length,
            runtime = RuntimeInformation.FrameworkDescription, platform = RuntimeInformation.OSDescription,
            scope = "exact-source production Plan/Apply utility prefix; historical replay needs complete recorded providers/state" }));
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
