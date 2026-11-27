using System.Text.Json;
using System.Text.Json.Nodes;
using MetaBot.Model.BoundaryRaw;
using Bot.Replay.Production;
namespace Bot.Replay.LightRecorder;
public static class LrImporterTests
{
    private const string Profile="aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
    private static JsonElement Element(JsonNode node)=>JsonSerializer.SerializeToElement(node);
    private static JsonNode Copy(JsonNode node)=>node.DeepClone();
    private static JsonObject Logical(uint actor,uint life,int tick,long capture,string phase,int value)=>new()
    {
        ["schema"]="utility-boundary-v1",["actor"]=actor,["life"]=life,["tick"]=tick,["phase"]=phase,["ordinal"]=0,["captureSequence"]=capture,["complete"]=true,["missingInputs"]=new JsonArray(),
        ["inputs"]=new JsonObject{["profileRef"]=new JsonObject{["type"]="capture.fields.v1",["fields"]=new JsonObject{["actor"]=actor,["life"]=life,["profileId"]=Profile,["sha256"]=Profile}},["preState"]=new JsonObject{["NativeChosen"]=value,["route"]=null,["arr"]=new JsonArray(0,1)}}
    };
    private static JsonObject Identity(uint actor,uint life,int tick,ulong ordinal,long capture)=>new()
    { ["actor"]=actor,["life"]=life,["checkpointTick"]=tick,["planOrdinal"]=ordinal,["checkpointCaptureSequence"]=capture,["checkpointId"]=$"{actor}/{life}/{ordinal}/{capture}",["profileId"]=Profile };
    private static JsonArray Patch(JsonObject before,JsonObject after)
    {
        var ops=new JsonArray();
        foreach(var key in before.Select(p=>p.Key).Union(after.Select(p=>p.Key)).Order(StringComparer.Ordinal))
        {
            bool exists=after.TryGetPropertyValue(key,out var value);
            if(before.TryGetPropertyValue(key,out var prior)&&exists&&LrCanonical.Hash(JsonSerializer.SerializeToElement(prior))==LrCanonical.Hash(JsonSerializer.SerializeToElement(value)))continue;
            var op=new JsonObject{["op"]=exists?"set":"remove",["path"]="/"+key.Replace("~","~0",StringComparison.Ordinal).Replace("/","~1",StringComparison.Ordinal)};
            if(exists){var e=JsonSerializer.SerializeToElement(value);op["valueType"]=LrCanonical.Kind(e);op["value"]=value?.DeepClone();}ops.Add(op);
        }
        return ops;
    }
    private static JsonObject Envelope(JsonObject logical,ulong ordinal,JsonObject identity,int sequence,JsonObject? previous,string checkpointHash)
    {
        var packet=Element(logical);string hash=LrCanonical.Hash(packet);
        var row=new JsonObject
        {
            ["schema"]="utility-boundary-lr-v1",["run"]="constructed-lr",["kind"]=sequence==0?"plan":"delta",["actor"]=logical["actor"]!.DeepClone(),["life"]=logical["life"]!.DeepClone(),["tick"]=logical["tick"]!.DeepClone(),["planOrdinal"]=ordinal,["captureSequence"]=logical["captureSequence"]!.DeepClone(),["profileId"]=Profile,
            ["baseIdentity"]=identity.DeepClone(),["phase"]=logical["phase"]!.DeepClone(),["phaseOrdinal"]=0,["phaseSequence"]=sequence,["previousPhaseSequence"]=sequence-1,["previousCaptureSequence"]=previous?["captureSequence"]?.DeepClone()??JsonValue.Create(-1),["baseHash"]=previous is null?null:LrCanonical.Hash(Element(previous)),["logicalHash"]=hash,["baseCheckpointHash"]=sequence==0?hash:checkpointHash,["preStateHash"]=LrCanonical.Hash(packet.GetProperty("inputs").GetProperty("preState"))
        };
        if(sequence==0)row["logical"]=logical.DeepClone();else row["operations"]=Patch(previous!,logical);return row;
    }
    private static (JsonObject Manifest,List<JsonObject> Rows) Tape(int count=12,uint actor=1,uint life=1,int interval=4)
    {
        var rows=new List<JsonObject>();var phases=new JsonArray();
        for(int i=0;i<count;i++)
        {
            int tick=100+i;long sequence=i*10+1;
            if(!RawPlanSelector.Select(actor,life,(ulong)i,interval,23))
            {
                rows.Add(new(){["schema"]="utility-boundary-lr-v1",["run"]="constructed-lr",["kind"]="summary",["actor"]=actor,["life"]=life,["tick"]=tick,["planOrdinal"]=i,["captureSequence"]=sequence,["profileId"]=Profile,["chosenActivity"]="LanePresence",["intentHash"]=Profile});continue;
            }
            phases.Add(new JsonObject{["planOrdinal"]=i,["phaseCount"]=2});
            var plan=Logical(actor,life,tick,sequence,"Plan.End",1);var identity=Identity(actor,life,tick,(ulong)i,sequence);
            var p=Envelope(plan,(ulong)i,identity,0,null,"");rows.Add(p);string hash=p["logicalHash"]!.GetValue<string>();
            var apply=Logical(actor,life,tick,sequence+1,"Apply.End",2);rows.Add(Envelope(apply,(ulong)i,identity,1,plan,hash));
            var command=Logical(actor,life,tick,sequence+2,"ApplyNativeInput.End",3);rows.Add(Envelope(command,(ulong)i,identity,2,apply,hash));
        }
        var manifest=new JsonObject{["schema"]="utility-boundary-lr-manifest-v1",["run"]="constructed-lr",["contractSHA256"]=LrImporter.ContractSHA256,["complete"]=true,["sealed"]=true,["selector"]=new JsonObject{["algorithm"]=RawPlanSelector.Algorithm,["n"]=interval,["seedHex"]="0000000000000017"},["phaseOrder"]=new JsonArray("Plan.End","Apply.End","ApplyNativeInput.End"),["lifetimes"]=new JsonArray(new JsonObject{["actor"]=actor,["life"]=life,["profileId"]=Profile,["planCount"]=count,["sampledPhaseCounts"]=phases})};
        return(manifest,rows);
    }
    public static object Run(string contractPath)
    {
        int checks=0;var names=new List<string>();
        void Check(bool value,string name){checks++;if(!value)throw new InvalidDataException(name);names.Add(name);}
        (JsonElement Report,List<LrReconstruction> Output) Read(JsonObject manifest,List<JsonObject> rows)
        {
            var output=new List<LrReconstruction>();var reader=new LrImporter(Element(manifest),contractPath,output.Add);
            foreach(var row in rows)reader.Add(Element(row));return(JsonSerializer.SerializeToElement(reader.Finish()),output);
        }
        var original=Tape();var control=Read(original.Manifest,original.Rows);
        Check(control.Report.GetProperty("Verdict").GetString()=="RECONSTRUCTED","full plus atomic deltas reconstruct");
        Check(control.Output.Where(r=>r.Kind=="summary").All(r=>r.Status=="UNCOVERED"&&r.Logical is null)&&control.Report.GetProperty("summaryCovered").GetInt32()==0,"summaries never coverage");
        Check(Read(original.Manifest,original.Rows.AsEnumerable().Reverse().ToList()).Report.GetProperty("Verdict").GetString()=="RECONSTRUCTED","bounded emission reorder uses entry/phase order");
        var ExpectedReasons=new Dictionary<string,string>
        {
            ["broken chain UNCOVERED"]="broken phase/capture chain",
            ["wrong base hash UNCOVERED"]="wrong prior/base hash",
            ["wrong checkpoint hash UNCOVERED"]="wrong prior/base hash",
            ["wrong result hash UNCOVERED"]="reconstructed logical hash",
            ["wrong preState hash UNCOVERED"]="reconstructed preState hash",
            ["missing ordinal zero UNCOVERED"]="sealed ledger missing ordinal0/tail/base or phase predecessor",
            ["missing sealed tail UNCOVERED"]="sealed ledger missing ordinal0/tail/base or phase predecessor",
            ["checkpoint alias UNCOVERED"]="checkpoint ID alias",
            ["array path alias UNCOVERED"]="scalar set parent",
            ["foreign life UNCOVERED"]="undeclared lifetime",
            ["foreign actor UNCOVERED"]="undeclared lifetime",
            ["foreign run UNCOVERED"]="foreign run/schema",
            ["foreign profile UNCOVERED"]="foreign profile",
            ["later tick UNCOVERED"]="foreign checkpoint identity/tick",
            ["wrong phase order UNCOVERED"]="phase order/later tick",
            ["previous capture gap UNCOVERED"]="broken phase/capture chain",
            ["pre-Plan phase UNCOVERED"]="sealed ledger missing ordinal0/tail/base or phase predecessor",
            ["duplicate callback UNCOVERED"]="duplicate/backward ordinal or phase",
            ["summary used as full UNCOVERED"]="scheduled ordinal replaced by summary",
            ["unsampled Plan inheritance UNCOVERED"]="phase inherits unsampled ordinal",
            ["missing terminal phase count UNCOVERED"]="missing scheduled ordinal phase count",
            ["missing final sampled delta UNCOVERED"]="sealed ledger missing ordinal0/tail/base or phase predecessor",
            ["intermediate sampled Plan missing command before next Plan UNCOVERED"]="sampled Plan missing command delta before next Plan or summary",
            ["missing command before next sampled Plan UNCOVERED"]="sampled Plan missing command delta before next Plan or summary",
            ["rejected patch poisons later correct delta UNCOVERED"]="lifetime chain already invalid",
            ["pending window overflow UNCOVERED"]="pending bound/duplicate phase alias"
        };
        void Negative(string name,Action<JsonObject,List<JsonObject>> mutate)
        {
            var manifest=(JsonObject)Copy(original.Manifest);var rows=original.Rows.Select(r=>(JsonObject)Copy(r)).ToList();mutate(manifest,rows);
            bool rejected;string[] reasons;
            try{var result=Read(manifest,rows);rejected=result.Report.GetProperty("Verdict").GetString()=="UNCOVERED";reasons=result.Output.Where(x=>x.Kind=="invalid").Select(x=>x.Reason??"").ToArray();}
            catch(InvalidDataException e){rejected=true;reasons=[e.Message];}
            string wanted=ExpectedReasons[name];
            if(!rejected||!reasons.Any(reason=>reason.Contains(wanted,StringComparison.Ordinal)))throw new InvalidDataException(name+"; expected rejection: "+wanted+"; actual: "+string.Join(" | ",reasons));
            Check(true,name);
        }
        JsonObject Delta(List<JsonObject> rows)=>rows.First(r=>r["kind"]!.GetValue<string>()=="delta");
        Negative("broken chain UNCOVERED",(_,r)=>Delta(r)["previousPhaseSequence"]=7);
        Negative("wrong base hash UNCOVERED",(_,r)=>Delta(r)["baseHash"]=new string('0',64));
        Negative("wrong checkpoint hash UNCOVERED",(_,r)=>Delta(r)["baseCheckpointHash"]=new string('0',64));
        Negative("wrong result hash UNCOVERED",(_,r)=>Delta(r)["logicalHash"]=new string('0',64));
        Negative("wrong preState hash UNCOVERED",(_,r)=>Delta(r)["preStateHash"]=new string('0',64));
        Negative("missing ordinal zero UNCOVERED",(_,r)=>r.RemoveAll(x=>Element(x).GetProperty("planOrdinal").GetUInt64()==0));
        Negative("missing sealed tail UNCOVERED",(_,r)=>r.RemoveAt(r.Count-1));
        Negative("checkpoint alias UNCOVERED",(_,r)=>Delta(r)["baseIdentity"]!["checkpointId"]="1/1/999/1");
        Negative("array path alias UNCOVERED",(_,r)=>Delta(r)["operations"]=JsonNode.Parse("[{\"op\":\"set\",\"path\":\"/inputs/preState/arr/00\",\"valueType\":\"number\",\"value\":7}]"));
        Negative("foreign life UNCOVERED",(_,r)=>Delta(r)["life"]=2);
        Negative("foreign actor UNCOVERED",(_,r)=>Delta(r)["actor"]=2);
        Negative("foreign run UNCOVERED",(_,r)=>Delta(r)["run"]="alias");
        Negative("foreign profile UNCOVERED",(_,r)=>Delta(r)["profileId"]=new string('0',64));
        Negative("later tick UNCOVERED",(_,r)=>Delta(r)["tick"]=999);
        Negative("wrong phase order UNCOVERED",(_,r)=>Delta(r)["phase"]="ApplyNativeInput.End");
        Negative("previous capture gap UNCOVERED",(_,r)=>Delta(r)["previousCaptureSequence"]=999);
        Negative("pre-Plan phase UNCOVERED",(_,r)=>r.RemoveAt(0));
        Negative("duplicate callback UNCOVERED",(_,r)=>r.Insert(2,(JsonObject)Copy(Delta(r))));
        Negative("summary used as full UNCOVERED",(_,r)=>
        {
            var row=new JsonObject();foreach(var key in new[]{"schema","run","actor","life","tick","planOrdinal","captureSequence","profileId"})row[key]=r[0][key]!.DeepClone();
            row["kind"]="summary";row["chosenActivity"]="LanePresence";row["intentHash"]=Profile;r[0]=row;
        });
        Negative("unsampled Plan inheritance UNCOVERED",(_,r)=>{var summary=r.First(x=>x["kind"]!.GetValue<string>()=="summary");var wrong=(JsonObject)Copy(Delta(r));wrong["planOrdinal"]=summary["planOrdinal"]!.DeepClone();r.Add(wrong);});
        Negative("missing terminal phase count UNCOVERED",(m,_)=>((JsonArray)m["lifetimes"]![0]!["sampledPhaseCounts"]!).RemoveAt(0));
        Negative("missing final sampled delta UNCOVERED",(_,r)=>r.Remove(r.Last(x=>x["kind"]!.GetValue<string>()=="delta")));
        void ReplaceFirstCommandWithApply(List<JsonObject> r)
        {
            var root=r.First(x=>x["kind"]!.GetValue<string>()=="plan");
            var first=Delta(r);var firstLogical=LrPatch.Apply(Element((JsonObject)root["logical"]!),Element(first["operations"]!));
            var before=(JsonObject)JsonNode.Parse(firstLogical.GetRawText())!;
            var second=(JsonObject)Copy(before);second["phase"]="Apply.End";second["captureSequence"]=3;second["inputs"]!["preState"]!["NativeChosen"]=3;
            r[2]=Envelope(second,0,(JsonObject)root["baseIdentity"]!,2,before,root["logicalHash"]!.GetValue<string>());
        }
        Negative("intermediate sampled Plan missing command before next Plan UNCOVERED",(_,r)=>ReplaceFirstCommandWithApply(r));
        Negative("missing command before next sampled Plan UNCOVERED",(m,r)=>
        {
            var full=Tape(interval:1);foreach(var property in full.Manifest)m[property.Key]=property.Value?.DeepClone();
            r.Clear();r.AddRange(full.Rows);ReplaceFirstCommandWithApply(r);
        });
        Negative("rejected patch poisons later correct delta UNCOVERED",(_,r)=>{var bad=(JsonObject)Copy(Delta(r));bad["baseHash"]=new string('0',64);r.Insert(1,bad);});
        Negative("pending window overflow UNCOVERED",(m,r)=>{var large=Tape(100);m["lifetimes"]=Copy(large.Manifest["lifetimes"]!);r.Clear();r.AddRange(large.Rows.AsEnumerable().Reverse());});
        // Ordinals reset and zero is sampled independently for every declared life.
        var second=Tape(12,1,2);var bothManifest=(JsonObject)Copy(original.Manifest);((JsonArray)bothManifest["lifetimes"]!).Add(Copy(second.Manifest["lifetimes"]![0]!));
        Check(Read(bothManifest,original.Rows.Concat(second.Rows).ToList()).Report.GetProperty("Verdict").GetString()=="RECONSTRUCTED","life reset includes ordinal zero");
        // Pin real native-command fixture through the CLI: incomplete tape must never become PASS.
        string dir=Path.Combine(Path.GetTempPath(),"n5-lr-cli-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir,"manifest.json"),original.Manifest.ToJsonString());File.WriteAllText(Path.Combine(dir,"tape.jsonl"),string.Join('\n',original.Rows.Select(r=>r.ToJsonString()))+"\n");
        File.WriteAllText(Path.Combine(dir,"profiles.jsonl"),"");
        var cli=LrRunner.Run(Path.Combine(dir,"manifest.json"),Path.Combine(dir,"tape.jsonl"),Path.Combine(dir,"profiles.jsonl"),Path.Combine(dir,"result.jsonl"),contractPath);
        Check(cli.Exit==2&&JsonSerializer.SerializeToElement(cli.Report).GetProperty("Verdict").GetString()=="UNCOVERED","transport reconstruction cannot certify absent v1 inputs/profiles");
        // Actual recorder-hook Plan packet: only add mandatory envelope profile
        // identity metadata; taps/state/output remain the frozen producer fixture.
        var fixture=ProductionSubject.RecordConstructedPlan(actualHooks:true);
        var plan=(JsonObject)JsonNode.Parse(fixture.Packet.GetRawText())!;
        using var profileDoc=JsonDocument.Parse(fixture.ProfileLine);string profileId=profileDoc.RootElement.GetProperty("profileId").GetString()!;
        uint actor=fixture.Packet.GetProperty("actor").GetUInt32(),life=fixture.Packet.GetProperty("life").GetUInt32();int tick=fixture.Packet.GetProperty("tick").GetInt32();long capture=fixture.Packet.GetProperty("captureSequence").GetInt64();
        var reference=plan["inputs"]!["profileRef"]!["fields"]!;reference["actor"]=actor;reference["life"]=life;reference["sha256"]=profileId;
        var identity=Identity(actor,life,tick,0,capture);identity["profileId"]=profileId;
        var planEnvelope=Envelope(plan,0,identity,0,null,"");planEnvelope["profileId"]=profileId;string checkpointHash=planEnvelope["logicalHash"]!.GetValue<string>();
        var a=(JsonObject)Copy(plan);a["phase"]="Apply.End";a["captureSequence"]=capture+1;
        var applyEnvelope=Envelope(a,0,identity,1,plan,checkpointHash);applyEnvelope["profileId"]=profileId;
        var c=(JsonObject)Copy(a);c["phase"]="ApplyNativeInput.End";c["captureSequence"]=capture+2;
        var commandEnvelope=Envelope(c,0,identity,2,a,checkpointHash);commandEnvelope["profileId"]=profileId;
        var actualManifest=Tape(1,actor,life).Manifest;actualManifest["lifetimes"]![0]!["profileId"]=profileId;
        File.WriteAllText(Path.Combine(dir,"actual-manifest.json"),actualManifest.ToJsonString());File.WriteAllText(Path.Combine(dir,"actual-profiles.jsonl"),fixture.ProfileLine+"\n");
        File.WriteAllText(Path.Combine(dir,"actual-tape.jsonl"),string.Join('\n',new[]{planEnvelope,applyEnvelope,commandEnvelope}.Select(r=>r.ToJsonString()))+"\n");
        var real=LrRunner.Run(Path.Combine(dir,"actual-manifest.json"),Path.Combine(dir,"actual-tape.jsonl"),Path.Combine(dir,"actual-profiles.jsonl"),Path.Combine(dir,"actual-results.jsonl"),contractPath);
        var realReport=JsonSerializer.SerializeToElement(real.Report);
        Check(realReport.GetProperty("passed").GetInt64()==1,"real hook Plan PASS through lr reconstruction and original v1 importer");
        Check(real.Exit==2&&realReport.GetProperty("Verdict").GetString()=="UNCOVERED","synthetic Apply/command retain missing-input rejection, never borrowed Plan coverage");
        return new{Verdict="PASS",checks,cases=names,evidence=dir,scope="constructed transport chain/schedule/hash negatives; real v1 dispatch refuses incomplete inputs; native lighter tape still required"};
    }
}
