using System.Text;
using System.Text.Json;
using MetaBot.Model.BoundaryRaw;
namespace Bot.Replay.LightRecorder;

public sealed record LrReconstruction(string Kind,uint Actor,uint Life,ulong PlanOrdinal,string Status,string? Reason,JsonElement? Logical);
public sealed class LrImporter
{
    public const string ContractSHA256="f75179fe903e31fa1ee14998afb3ca6404dc37112d88883b1527bcfac77ee890";
    private const int MaxBytes=16_777_216;
    private sealed class Chain
    {
        internal required JsonElement Identity,Logical;
        internal required string Hash,CheckpointHash;
        internal required ulong Ordinal;
        internal required int Tick,Expected;
        internal int Sequence,Rank;
        internal long Capture;
    }
    private sealed class Lifetime
    {
        internal required uint Actor,Life;
        internal required ulong Count;
        internal required string Profile;
        internal readonly Dictionary<ulong,int> PhaseCounts=[];
        internal readonly SortedDictionary<(ulong Ordinal,int Sequence),JsonElement> Pending=[];
        internal ulong Next,Fulls,Summaries;
        internal long LastCapture=-1;
        internal bool Invalid;
        internal Chain? Active;
    }
    private readonly Dictionary<(uint,uint),Lifetime> lives=[];
    private readonly Action<LrReconstruction> emit;
    private readonly string run;
    private readonly int n;
    private readonly ulong seed;
    private int errors,logicalRows,summaryRows;
    private bool finished;
    private static readonly string[] Common=["schema","run","kind","actor","life","tick","planOrdinal","captureSequence","profileId"];
    private static readonly string[] IdentityKeys=["actor","life","checkpointTick","planOrdinal","checkpointCaptureSequence","checkpointId","profileId"];
    public LrImporter(JsonElement manifest,string contractFile,Action<LrReconstruction> output)
    {
        emit=output;
        if(Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(contractFile)))!=ContractSHA256)throw new InvalidDataException("unreviewed contract hash");
        ValidateJson(manifest);Keys(manifest,["schema","run","contractSHA256","complete","sealed","selector","phaseOrder","lifetimes"]);
        Require(S(manifest,"schema")=="utility-boundary-lr-manifest-v1"&&S(manifest,"contractSHA256")==ContractSHA256,"manifest contract/schema");
        Require(manifest.GetProperty("complete").GetBoolean()&&manifest.GetProperty("sealed").GetBoolean(),"unsealed/incomplete manifest");
        run=S(manifest,"run");Require(run.Length>0,"empty run");
        var selector=manifest.GetProperty("selector");Keys(selector,["algorithm","n","seedHex"]);
        Require(S(selector,"algorithm")==RawPlanSelector.Algorithm,"selector algorithm alias");
        n=selector.GetProperty("n").GetInt32();Require(n>=1&&n<=64,"selector N");string hex=S(selector,"seedHex");
        Require(hex.Length==16&&hex.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f'),"selector seed lexeme");seed=Convert.ToUInt64(hex,16);
        Require(manifest.GetProperty("phaseOrder").EnumerateArray().Select(v=>v.GetString()).SequenceEqual(new[]{"Plan.End","Apply.End","ApplyNativeInput.End"}),"phase schedule");
        var lifetimes=manifest.GetProperty("lifetimes");Require(lifetimes.ValueKind==JsonValueKind.Array&&lifetimes.GetArrayLength() is >0 and <=4096,"lifetime bound");
        foreach(var entry in lifetimes.EnumerateArray())
        {
            Keys(entry,["actor","life","profileId","planCount","sampledPhaseCounts"]);
            uint actor=entry.GetProperty("actor").GetUInt32(),life=entry.GetProperty("life").GetUInt32();Require(actor>0&&life>0,"actor/life zero");
            var state=new Lifetime{Actor=actor,Life=life,Count=entry.GetProperty("planCount").GetUInt64(),Profile=HashText(entry,"profileId")};
            foreach(var counts in entry.GetProperty("sampledPhaseCounts").EnumerateArray())
            {
                Keys(counts,["planOrdinal","phaseCount"]);ulong ordinal=counts.GetProperty("planOrdinal").GetUInt64();int count=counts.GetProperty("phaseCount").GetInt32();
                Require(ordinal<state.Count&&Selected(state,ordinal)&&count>=2&&state.PhaseCounts.TryAdd(ordinal,count),"sealed sampled phase counts");
            }
            ulong offset=(ulong)RawPlanSelector.Offset(actor,life,n,seed);
            ulong expected=state.Count>offset?(state.Count-1-offset)/(uint)n+1:0;
            if(state.Count>0&&offset!=0)expected++;
            Require((ulong)state.PhaseCounts.Count==expected,"missing scheduled ordinal phase count");
            Require(lives.TryAdd((actor,life),state),"duplicate lifetime alias");
        }
    }
    private bool Selected(Lifetime life,ulong ordinal)=>RawPlanSelector.Select(life.Actor,life.Life,ordinal,n,seed);
    private static void Require(bool condition,string why){if(!condition)throw new InvalidDataException(why);}
    private static string S(JsonElement e,string key)=>e.GetProperty(key).GetString()??throw new InvalidDataException(key+" null");
    private static string HashText(JsonElement e,string key)
    {string h=S(e,key);Require(h.Length==64&&h.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f'),key+" hash lexeme");return h;}
    private static void Keys(JsonElement e,IEnumerable<string> names)
    {Require(e.ValueKind==JsonValueKind.Object&&e.EnumerateObject().Select(p=>p.Name).Order(StringComparer.Ordinal).SequenceEqual(names.Order(StringComparer.Ordinal)),"unknown/missing/duplicate envelope fields");}
    private static void ValidateJson(JsonElement e)
    {Require(Encoding.UTF8.GetByteCount(e.GetRawText())<=MaxBytes,"logical/envelope byte bound");_=LrCanonical.Hash(e);}
    private void Reject(Lifetime? state,JsonElement? record,string reason)
    {
        errors++;
        foreach(var rejected in state is null?(IEnumerable<Lifetime>)lives.Values:new[]{state})
        {rejected.Invalid=true;rejected.Active=null;rejected.Pending.Clear();}
        emit(new("invalid",state?.Actor??0,state?.Life??0,0,"UNCOVERED",reason,null));
    }
    public void RejectMalformed(string reason)=>Reject(null,null,"malformed transport: "+reason);
    public void Add(JsonElement record)
    {
        if(finished)throw new InvalidOperationException("lr importer already finalized");Lifetime? state=null;
        try
        {
            ValidateJson(record);Require(S(record,"schema")=="utility-boundary-lr-v1"&&S(record,"run")==run,"foreign run/schema");
            uint actor=record.GetProperty("actor").GetUInt32(),life=record.GetProperty("life").GetUInt32();
            Require(lives.TryGetValue((actor,life),out state),"undeclared lifetime");Require(!state!.Invalid,"lifetime chain already invalid");
            Require(HashText(record,"profileId")==state.Profile,"foreign profile");
            ulong ordinal=record.GetProperty("planOrdinal").GetUInt64();Require(ordinal<state.Count,"ordinal outside sealed ledger");
            Require(record.GetProperty("tick").GetInt32()>=0&&record.GetProperty("captureSequence").GetInt64()>=0,"negative tick/capture");
            string kind=S(record,"kind");int sequence;
            if(kind=="summary")
            {
                Keys(record,Common.Concat(new[]{"chosenActivity","intentHash"}));
                Require(!Selected(state,ordinal),"scheduled ordinal replaced by summary");_=S(record,"chosenActivity");_=HashText(record,"intentHash");sequence=0;
            }
            else
            {
                Require(kind is "plan" or "delta","unknown record kind");
                Keys(record,Common.Concat(new[]{"baseIdentity","phase","phaseOrdinal","phaseSequence","previousPhaseSequence","baseHash","logicalHash","baseCheckpointHash","preStateHash","previousCaptureSequence",kind=="plan"?"logical":"operations"}));
                Require(Selected(state,ordinal),"phase inherits unsampled ordinal");
                sequence=record.GetProperty("phaseSequence").GetInt32();Require(kind=="plan"?sequence==0:sequence>0,"phase sequence/kind alias");
                Require(record.GetProperty("phaseOrdinal").GetInt32()>=0,"negative callback ordinal");
                if(kind=="delta")Require(sequence<=state.PhaseCounts[ordinal],"extra/unsealed phase");
            }
            Require(ordinal>=state.Next||state.Active?.Ordinal==ordinal&&sequence>state.Active.Sequence,"duplicate/backward ordinal or phase");
            Require(state.Pending.Count<64&&state.Pending.TryAdd((ordinal,sequence),record.Clone()),"pending bound/duplicate phase alias");
            Drain(state);
        }
        catch(Exception e) when(e is InvalidDataException or JsonException or InvalidOperationException or ArgumentException or KeyNotFoundException or FormatException or OverflowException)
        {Reject(state,record,e.Message);}
    }
    private void Drain(Lifetime state)
    {
        while(true)
        {
            if(state.Active is {} active&&active.Sequence<active.Expected)
            {
                if(!state.Pending.Remove((active.Ordinal,active.Sequence+1),out var delta))return;
                Delta(state,active,delta);continue;
            }
            if(!state.Pending.Remove((state.Next,0),out var record))return;
            Require(state.Active is null||state.Active.Rank==2,"sampled Plan missing command delta before next Plan or summary");
            state.Active=null; // Every new Plan, sampled OR summary, invalidates the old checkpoint.
            long capture=record.GetProperty("captureSequence").GetInt64();Require(capture>state.LastCapture,"nonmonotonic entry capture ID");
            state.LastCapture=capture;ulong ordinal=state.Next++;
            if(S(record,"kind")=="summary")
            {state.Summaries++;summaryRows++;emit(new("summary",state.Actor,state.Life,ordinal,"UNCOVERED","summary-not-coverage",null));continue;}
            Require(S(record,"kind")=="plan"&&S(record,"phase")=="Plan.End"&&record.GetProperty("previousPhaseSequence").GetInt32()==-1&&record.GetProperty("previousCaptureSequence").GetInt64()==-1&&record.GetProperty("baseHash").ValueKind==JsonValueKind.Null,"full Plan root/phase");
            var identity=record.GetProperty("baseIdentity");Identity(state,record,identity);
            Require(identity.GetProperty("checkpointCaptureSequence").GetInt64()==capture,"Plan checkpoint capture alias");
            JsonElement logical=record.GetProperty("logical");Logical(state,record,logical);
            string hash=LrCanonical.Hash(logical);Require(HashText(record,"logicalHash")==hash&&HashText(record,"baseCheckpointHash")==hash,"full/base checkpoint hash");
            state.Active=new(){Identity=identity.Clone(),Logical=logical.Clone(),Hash=hash,CheckpointHash=hash,Ordinal=ordinal,Tick=record.GetProperty("tick").GetInt32(),Capture=capture,Expected=state.PhaseCounts[ordinal]};
            state.Fulls++;logicalRows++;emit(new("plan",state.Actor,state.Life,ordinal,"RECONSTRUCTED",null,logical.Clone()));
        }
    }
    private static void Identity(Lifetime state,JsonElement record,JsonElement identity)
    {
        Keys(identity,IdentityKeys);
        ulong ordinal=record.GetProperty("planOrdinal").GetUInt64();long sequence=identity.GetProperty("checkpointCaptureSequence").GetInt64();
        Require(sequence>=0&&identity.GetProperty("actor").GetUInt32()==state.Actor&&identity.GetProperty("life").GetUInt32()==state.Life&&identity.GetProperty("planOrdinal").GetUInt64()==ordinal&&identity.GetProperty("checkpointTick").GetInt32()==record.GetProperty("tick").GetInt32()&&HashText(identity,"profileId")==state.Profile,"foreign checkpoint identity/tick");
        Require(S(identity,"checkpointId")==$"{state.Actor}/{state.Life}/{ordinal}/{sequence}","checkpoint ID alias");
    }
    private static void Logical(Lifetime state,JsonElement record,JsonElement logical)
    {
        ValidateJson(logical);
        Require(S(logical,"schema")=="utility-boundary-v1"&&logical.GetProperty("actor").GetUInt32()==state.Actor&&logical.GetProperty("life").GetUInt32()==state.Life&&logical.GetProperty("tick").GetInt32()==record.GetProperty("tick").GetInt32()&&S(logical,"phase")==S(record,"phase")&&logical.GetProperty("ordinal").GetInt32()==record.GetProperty("phaseOrdinal").GetInt32()&&logical.GetProperty("captureSequence").GetInt64()==record.GetProperty("captureSequence").GetInt64(),"logical identity/phase/capture mismatch");
        Require(logical.GetProperty("complete").GetBoolean()&&logical.GetProperty("missingInputs").GetArrayLength()==0,"incomplete logical packet");
        var profile=logical.GetProperty("inputs").GetProperty("profileRef");
        if(profile.TryGetProperty("fields",out var fields))profile=fields;
        Require(profile.GetProperty("actor").GetUInt32()==state.Actor&&profile.GetProperty("life").GetUInt32()==state.Life&&HashText(profile,"profileId")==state.Profile&&HashText(profile,"sha256")==state.Profile,"logical profile join");
        Require(LrCanonical.Hash(logical.GetProperty("inputs").GetProperty("preState"))==HashText(record,"preStateHash"),"reconstructed preState hash");
    }
    private void Delta(Lifetime state,Chain chain,JsonElement record)
    {
        Require(S(record,"kind")=="delta","non-delta sequence");Identity(state,record,record.GetProperty("baseIdentity"));
        Require(LrCanonical.Hash(record.GetProperty("baseIdentity"))==LrCanonical.Hash(chain.Identity),"wrong base checkpoint");
        Require(record.GetProperty("previousPhaseSequence").GetInt32()==chain.Sequence&&record.GetProperty("phaseSequence").GetInt32()==chain.Sequence+1&&record.GetProperty("previousCaptureSequence").GetInt64()==chain.Capture,"broken phase/capture chain");
        Require(HashText(record,"baseHash")==chain.Hash&&HashText(record,"baseCheckpointHash")==chain.CheckpointHash,"wrong prior/base hash");
        string phase=S(record,"phase");int rank=phase=="Apply.End"?1:phase=="ApplyNativeInput.End"?2:-1;
        Require(rank>0&&rank>=chain.Rank&&(chain.Sequence!=0||rank==1)&&record.GetProperty("tick").GetInt32()==chain.Tick,"phase order/later tick");
        long capture=record.GetProperty("captureSequence").GetInt64();Require(capture>chain.Capture&&capture>state.LastCapture,"backward capture/cycle");
        Require(!state.Pending.Any(p=>p.Key.Sequence==0&&p.Key.Ordinal>chain.Ordinal&&p.Value.GetProperty("captureSequence").GetInt64()<=capture),"phase entered after a newer Plan/summary invalidated base");
        var logical=LrPatch.Apply(chain.Logical,record.GetProperty("operations"));Logical(state,record,logical);
        string hash=LrCanonical.Hash(logical);Require(hash==HashText(record,"logicalHash"),"reconstructed logical hash");
        // Publish only after all patch/hash/identity checks. A failed patch cannot mutate the base.
        chain.Logical=logical;chain.Hash=hash;chain.Sequence++;chain.Capture=capture;chain.Rank=rank;state.LastCapture=capture;
        logicalRows++;emit(new("delta",state.Actor,state.Life,chain.Ordinal,"RECONSTRUCTED",null,logical.Clone()));
    }
    public object Finish()
    {
        if(finished)throw new InvalidOperationException("already finalized");finished=true;
        foreach(var life in lives.Values)
        {
            if(life.Invalid)continue;
            if(life.Next!=life.Count||life.Pending.Count!=0||life.Active is {} c&&(c.Sequence!=c.Expected||c.Rank!=2))Reject(life,null,"sealed ledger missing ordinal0/tail/base or phase predecessor");
        }
        return new{Verdict=errors>0||logicalRows==0?"UNCOVERED":"RECONSTRUCTED",wireErrors=errors,logicalRows,summaryRows,summaryCovered=0,contractSHA256=ContractSHA256,
            coverage=lives.Values.Select(l=>new{actor=l.Actor,life=l.Life,declaredPlans=l.Count,fullPlans=l.Fulls,summaries=l.Summaries,invalid=l.Invalid,sampledFraction=l.Count==0?(double?)null:(double)l.Fulls/l.Count}).ToArray(),
            scope="reconstruction/manifest schedule only; v1 replay and external ledger/producer validation remain separate"};
    }
}
