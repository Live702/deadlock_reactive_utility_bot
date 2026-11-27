using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
namespace Bot.Replay.Production;
public static class L5GoldenCapture
{
    public static object Run(string directory)
    {
        if(Directory.Exists(directory))throw new IOException("Use a new output folder; frozen goldens are never rewritten");
        string source=Path.Combine(AppContext.BaseDirectory,"Goldens");var bytes=File.ReadAllBytes(Path.Combine(source,"index.json"));
        string hash=Convert.ToHexStringLower(SHA256.HashData(bytes));
        string wanted=Assembly.GetExecutingAssembly().GetCustomAttributes<AssemblyMetadataAttribute>().Single(x=>x.Key=="GoldenIndexSHA256").Value!;
        if(hash!=wanted)throw new InvalidDataException("Frozen case index drift");
        var index=TapeJson.Read<GoldenIndex>(System.Text.Encoding.UTF8.GetString(bytes));Directory.CreateDirectory(directory);int rows=0;
        foreach(var file in index.Files)
        {
            var data=File.ReadAllBytes(Path.Combine(source,file.Path));
            if(Convert.ToHexStringLower(SHA256.HashData(data))!=file.SHA256)throw new InvalidDataException("Frozen case drift");
            var c=TapeJson.Read<GoldenCase>(System.Text.Encoding.UTF8.GetString(data));var actual=CoverageScenarios.Execute(c.Input);
            using var before=new StreamWriter(new FileStream(Path.Combine(directory,c.Id+".reference.jsonl"),FileMode.CreateNew));
            using var after=new StreamWriter(new FileStream(Path.Combine(directory,c.Id+".candidate.jsonl"),FileMode.CreateNew));
            foreach(var r in c.Expected)before.WriteLine(TapeJson.Write(r));foreach(var r in actual)after.WriteLine(TapeJson.Write(r));rows+=actual.Length;
        }
        return new{status="CANDIDATE_TRACES_ONLY_NOT_NEW_GOLDENS",cases=index.Files.Length,rows,frozenIndexSHA256=hash,scope="requires declared-class comparison before G2 acceptance"};
    }
}
