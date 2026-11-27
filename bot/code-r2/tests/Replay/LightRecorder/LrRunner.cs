using System.Text;
using System.Text.Json;
using Bot.Replay.Production;
namespace Bot.Replay.LightRecorder;
public static class LrRunner
{
    internal static readonly JsonDocumentOptions JsonOptions=new(){MaxDepth=128};
    internal static IEnumerable<string> StrictLines(string path)
    {
        using var reader=new StreamReader(path,new UTF8Encoding(false,true),false);
        while(reader.ReadLine() is {} line){if(string.IsNullOrWhiteSpace(line))continue;yield return line;}
    }
    public static (object Report,int Exit) Run(string manifestPath,string tapePath,string profilesPath,string outputPath,string contractPath)
    {
        long passed=0,uncovered=0,diverged=0;int summaries=0;object? reconstruction=null;
        using var writer=new StreamWriter(new FileStream(outputPath,FileMode.CreateNew,FileAccess.Write),new UTF8Encoding(false,true));
        try
        {
            using var manifest=JsonDocument.Parse(File.ReadAllText(manifestPath,new UTF8Encoding(false,true)),JsonOptions);
            foreach(string profileLine in StrictLines(profilesPath))
            {using var profile=JsonDocument.Parse(profileLine,JsonOptions);_=LrCanonical.Hash(profile.RootElement);}
            var replay=new BoundaryImporter();replay.ReadProfiles(profilesPath);
            var reader=new LrImporter(manifest.RootElement,contractPath,row=>
            {
                if(row.Logical is {} logical)
                {
                    var result=replay.Replay(logical,Path.GetFileName(tapePath));
                    if(result.Verdict=="PASS")passed++;else if(result.Verdict=="DIVERGED")diverged++;else uncovered++;
                    writer.WriteLine(TapeJson.Write(new{kind=row.Kind,actor=row.Actor,life=row.Life,planOrdinal=row.PlanOrdinal,wireStatus=row.Status,coveragePendingSealedLedger=true,result}));
                }
                else
                {
                    if(row.Kind=="summary")summaries++;
                    writer.WriteLine(TapeJson.Write(new{kind=row.Kind,actor=row.Actor,life=row.Life,planOrdinal=row.PlanOrdinal,Verdict="UNCOVERED",reason=row.Reason,covered=0}));
                }
            });
            try
            {
                foreach(string line in StrictLines(tapePath))
                {
                    try{using var doc=JsonDocument.Parse(line,JsonOptions);reader.Add(doc.RootElement);}
                    catch(Exception e) when(e is JsonException or InvalidDataException){reader.RejectMalformed(e.Message);}
                }
            }
            catch(DecoderFallbackException e){reader.RejectMalformed(e.Message);}
            reconstruction=reader.Finish();var details=JsonSerializer.SerializeToElement(reconstruction);
            string verdict=details.GetProperty("Verdict").GetString()=="UNCOVERED"||uncovered>0?"UNCOVERED":diverged>0?"DIVERGED":passed==0?"UNCOVERED":"PASS";
            return(new{Verdict=verdict,passed,certifiedPassed=verdict=="PASS"?passed:0,uncovered,diverged,summaries,summaryCovered=0,reconstruction,contractSHA256=LrImporter.ContractSHA256,
                scope="selected logical-v1 phases only; summaries never covered; external ledger, producer equivalence and runtime not certified"},verdict=="PASS"?0:verdict=="DIVERGED"?1:2);
        }
        catch(Exception e) when(e is InvalidDataException or JsonException or InvalidOperationException or ArgumentException or KeyNotFoundException or FormatException or OverflowException or IOException)
        {
            writer.WriteLine(TapeJson.Write(new{Verdict="UNCOVERED",reason=e.Message,covered=0}));
            return(new{Verdict="UNCOVERED",passed,uncovered,diverged,summaries,summaryCovered=0,reconstruction,reason=e.Message,contractSHA256=LrImporter.ContractSHA256},2);
        }
    }
}
