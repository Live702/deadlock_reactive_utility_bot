using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace Bot.Replay.Production;
public sealed record GoldenCase(string Schema,string Version,string BaselineProductionCommit,string Id,string Scope,
    string InputSHA256,CoverageScenario Input,ReplayRow[] Expected);
public sealed record GoldenFile(string Path,string SHA256);
public sealed record GoldenIndex(string Schema,string Version,GoldenFile[] Files);
public sealed record GoldenCaseResult(string Id,string Verdict,string? Difference,long Rows);
public sealed record GoldenReport(string Verdict,int Checks,int Rows,string GoldenVersion,GoldenCaseResult[] Cases);
public static class GoldenSuite
{
    public static string Version=>Assembly.GetExecutingAssembly().GetCustomAttributes<AssemblyMetadataAttribute>().Single(a=>a.Key=="GoldenCaseVersion").Value!;
    private static string Hash(byte[] value)=>Convert.ToHexStringLower(SHA256.HashData(value));
    public static CoverageScenario[] Cases()=>[new("S-REAL-BASE","original exact-source six callback prefix",
        ControllerTests.ExampleFrames().Select(f=>new CoverageStep(f)).ToArray()),..CoverageScenarios.All(),ContentionScenario.Make(),..AdditionalScenarios.All()];
    // Explicit one-time tooling action into a NEW directory, never part of build or self-test.
    public static void Freeze(string directory)
    {
        if(Directory.Exists(directory))throw new IOException("Golden output directory already exists");
        var scenarios=Cases();
        var duplicate=scenarios.GroupBy(s=>s.Id,StringComparer.Ordinal).FirstOrDefault(g=>g.Count()>1);
        if(duplicate is not null)throw new InvalidDataException("Duplicate golden case id: "+duplicate.Key);
        if(scenarios.Any(s=>Path.GetFileName(s.Id)!=s.Id))throw new InvalidDataException("Unsafe golden case id");
        Directory.CreateDirectory(directory);var index=new List<GoldenFile>();
        foreach(var scenario in scenarios)
        {
            var rows=CoverageScenarios.Execute(scenario);
            var record=new GoldenCase("legacy-controller-golden-case-v1",Version,"60e202b4b50530f11f8c5b5b2752ce10ac657417",scenario.Id,scenario.Scope,
                Hash(Encoding.UTF8.GetBytes(TapeJson.Write(scenario))),scenario,rows);
            string name=scenario.Id+".json";byte[] bytes=Encoding.UTF8.GetBytes(TapeJson.Write(record)+"\n");
            using(var output=new FileStream(Path.Combine(directory,name),FileMode.CreateNew,FileAccess.Write))output.Write(bytes);
            index.Add(new(name,Hash(bytes)));
        }
        File.WriteAllText(Path.Combine(directory,"index.json"),TapeJson.Write(new GoldenIndex("legacy-controller-golden-index-v1",Version,index.ToArray()))+"\n");
    }
    private static IEnumerable<ReplayRow> BehaviorRows(IEnumerable<ReplayRow> rows)
    {
        foreach(var row in rows)
        {
            if(row.Controller is not{} controller){yield return row;continue;}
            var node=System.Text.Json.Nodes.JsonNode.Parse(controller.GetRawText())!.AsObject();
            foreach(string key in new[]{"coverageWitness","positionEvaluations","holdAtSelf","commitmentCosts","netEnabled","SnapCalls","PlanCaptures","AimCaptures"})node.Remove(key);
            yield return row with{Controller=JsonSerializer.SerializeToElement(node,TapeJson.Options)};
        }
    }
    public static object RunChecks()
    {
        var report=CompareCases(false);
        if(report.Verdict!="PASS")throw new InvalidOperationException("Frozen production Plan/Tick golden differs: "+report.Cases.First(c=>c.Verdict!="PASS").Id+" "+report.Cases.First(c=>c.Verdict!="PASS").Difference);
        return report;
    }
    public static GoldenReport CompareCases(bool behavioral=true)
    {
        string directory=Path.Combine(AppContext.BaseDirectory,"Goldens");
        var indexBytes=File.ReadAllBytes(Path.Combine(directory,"index.json"));
        var pin=Assembly.GetExecutingAssembly().GetCustomAttributes<AssemblyMetadataAttribute>().Single(a=>a.Key=="GoldenIndexSHA256").Value;
        if(Hash(indexBytes)!=pin)throw new InvalidDataException("Golden case-set index hash drift");
        var index=TapeJson.Read<GoldenIndex>(Encoding.UTF8.GetString(indexBytes));
        if(index.Schema!="legacy-controller-golden-index-v1"||index.Version!=Version||index.Files.Length<9)throw new InvalidDataException("Golden index/version/coverage mismatch");
        if(index.Files.Select(f=>f.Path).Distinct(StringComparer.Ordinal).Count()!=index.Files.Length)
            throw new InvalidDataException("Duplicate golden index path");
        int checks=0,rows=0;var cases=new List<GoldenCaseResult>();
        foreach(var file in index.Files)
        {
            if(Path.GetFileName(file.Path)!=file.Path)throw new InvalidDataException("Golden path outside case directory");
            byte[] bytes=File.ReadAllBytes(Path.Combine(directory,file.Path));
            if(Hash(bytes)!=file.SHA256)throw new InvalidDataException("Golden hash drift: "+file.Path);
            var c=TapeJson.Read<GoldenCase>(Encoding.UTF8.GetString(bytes));
            if(c.Version!=Version||c.Schema!="legacy-controller-golden-case-v1"||c.InputSHA256!=Hash(Encoding.UTF8.GetBytes(TapeJson.Write(c.Input))))
                throw new InvalidDataException("Golden input/schema drift: "+file.Path);
            var actual=CoverageScenarios.Execute(c.Input);
            var result=Comparison.Compare(behavioral?BehaviorRows(c.Expected):c.Expected,behavioral?BehaviorRows(actual):actual);
            cases.Add(new(c.Id,result.Verdict,result.Difference,result.ComparedRows));
            checks++;rows+=actual.Length;
        }
        return new(cases.Any(c=>c.Verdict=="DIVERGED")?"DIVERGED":cases.Any(c=>c.Verdict!="PASS")?"UNCOVERED":"PASS",checks,rows,Version,cases.ToArray());
    }
}
