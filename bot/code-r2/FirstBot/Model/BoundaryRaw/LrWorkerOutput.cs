using System.Buffers;
using System.Text;
using System.Text.Json;
using Bot.Replay.LightRecorder;
using MetaBot.Model;

namespace MetaBot.Model.BoundaryRaw;

// Worker-only lr-v1 envelope writer. The shared canonical/patch implementation
// is byte-identical to n5's reviewed source; diff generation is local.
internal sealed class LrWorkerOutput:IDisposable
{
    private sealed record Pending(uint Actor,uint Life,int Tick,ulong PlanOrdinal,long CaptureSequence,string ProfileId,string Phase,int PhaseOrdinal,int PhaseSequence,JsonElement Logical,string? Activity,string? IntentHash);
    private sealed class Chain
    {
        internal JsonElement Last;internal string Hash="",PlanHash="";internal int PhaseSequence=-1;internal long CaptureSequence;
        internal object? Identity;internal readonly SortedDictionary<int,Pending> Pending=new();
    }
    private readonly LightRecorder owner;
    private readonly FileStream tape,profiles;
    private readonly string path;
    private readonly Dictionary<(uint,uint),Chain> chains=new();
    private readonly HashSet<(uint,uint)> profileWritten=new();
    private readonly ArrayBufferWriter<byte> buffer=new(1024*1024);
    private readonly Utf8JsonWriter writer;
    private bool sealedOutput;private long dataBytes;
    private readonly HashSet<(uint,uint)> invalid=[];
    internal void Invalidate(uint actor,uint life){invalid.Add((actor,life));chains.Remove((actor,life));}
    internal LrWorkerOutput(LightRecorder recorder,string path)
    {
        owner=recorder;this.path=path;
        tape=new(path,FileMode.CreateNew,FileAccess.Write,FileShare.Read,64*1024);
        profiles=new(path+".profiles.jsonl",FileMode.CreateNew,FileAccess.Write,FileShare.Read,16*1024);
        writer=new(buffer,new(){MaxDepth=128});
        // Written and durably flushed by the worker BEFORE the real host's cold
        // constructor releases capture activation. Final counts are sealed later.
        using var declaration=new FileStream(path+".declaration.json",FileMode.CreateNew,FileAccess.Write,FileShare.Read);
        WriteLine(declaration,new{schema="utility-boundary-lr-declaration-v1",run=owner.Run,contractSHA256=LightRecorder.Contract,
            selector=new{algorithm=RawPlanSelector.Algorithm,n=LightRecorder.SamplingN,seedHex=LightRecorder.SamplingSeed.ToString("x16",System.Globalization.CultureInfo.InvariantCulture)},
            seats=owner.Scope.Declaration,poolCapacity=owner.SlotCapacity,rawBytesPerSlot=owner.BytesPerSlot,tapCapacity=UtilityBoundaryCapture.Session.TapLimit,
            scope="same-tick Plan/Apply/Command checkpoints only; unsampled Plans and other callbacks remain UNCOVERED"});declaration.Flush(true);
    }
    private long WriteLine(Stream stream,object payload,JsonSerializerOptions? options=null)
    {
        buffer.Clear();writer.Reset(buffer);JsonSerializer.Serialize(writer,payload,options);writer.Flush();
        if(buffer.WrittenCount>16*1024*1024)throw new InvalidDataException("lr-v1 logical byte bound");
        if(ReferenceEquals(stream,tape)||ReferenceEquals(stream,profiles))
        {if(dataBytes+buffer.WrittenCount+1>4L*1024*1024*1024)throw new IOException("declared4GiB recorder cap");dataBytes+=buffer.WrittenCount+1L;}
        stream.Write(buffer.WrittenSpan);stream.WriteByte(10);return buffer.WrittenCount+1L;
    }
    internal long Write(UtilityBoundaryCapture.Session session)
    {
        var key=(session.Actor,session.Life);if(invalid.Contains(key))throw new InvalidDataException("invalidated actor/life chain");string profile=owner.ProfileId(session);long bytes=0;
        if(profileWritten.Add(key))
        {
            var p=owner.Profiles.First(p=>p.Hash==profile);
            bytes+=WriteLine(profiles,new{schema="utility-boundary-profile-v1",actor=session.Actor,life=session.Life,profileId=p.Hash,profileSHA256=p.Hash,profileRawUtf8=p.Raw,profile=p.Value});
        }
        JsonElement logical=default;string? activity=null,intent=null;
        if(session.Sampled)
        {
            var packet=session.RestoreOnWorker();
            logical=JsonSerializer.SerializeToElement(packet.Payload,UtilityBoundaryCapture.JsonOptions);
            owner.FullObserverOnWorker?.Invoke(session.CaptureSequence,logical);
            if(!logical.GetProperty("complete").GetBoolean())throw new InvalidDataException("logical capture incomplete");
        }
        else
        {
            activity=((MetaBot.Decision.Selection.ActivityKind)session.ChosenActivity).ToString();
            intent=LrCanonical.Hash(JsonSerializer.SerializeToElement(session.SummaryCommand,UtilityBoundaryCapture.JsonOptions));
        }
        var row=new Pending(session.Actor,session.Life,session.Tick,session.PlanOrdinal,session.CaptureSequence,profile,session.Phase,session.Ordinal,session.PhaseSequence,logical,activity,intent);
        if(!chains.TryGetValue(key,out var chain))chains.Add(key,chain=new());
        if(session.Phase=="Plan.End")
        {
            if(chain.Pending.Count!=0)throw new InvalidDataException("new Plan before pending previous phases");
            chain.PhaseSequence=-1;chain.Hash=chain.PlanHash="";chain.Identity=null;
            if(!session.Sampled)
            {
                bytes+=WriteLine(tape,new{schema="utility-boundary-lr-v1",run=owner.Run,kind="summary",actor=row.Actor,life=row.Life,tick=row.Tick,planOrdinal=row.PlanOrdinal,captureSequence=row.CaptureSequence,profileId=row.ProfileId,chosenActivity=row.Activity,intentHash=row.IntentHash});
                return bytes;
            }
            string hash=LrCanonical.Hash(logical);
            chain.Hash=chain.PlanHash=hash;chain.Last=logical;chain.PhaseSequence=0;chain.CaptureSequence=row.CaptureSequence;
            chain.Identity=new{actor=row.Actor,life=row.Life,checkpointTick=row.Tick,planOrdinal=row.PlanOrdinal,checkpointCaptureSequence=row.CaptureSequence,
                checkpointId=string.Create(System.Globalization.CultureInfo.InvariantCulture,$"{row.Actor}/{row.Life}/{row.PlanOrdinal}/{row.CaptureSequence}"),profileId=row.ProfileId};
            bytes+=WriteLine(tape,new{schema="utility-boundary-lr-v1",run=owner.Run,kind="plan",actor=row.Actor,life=row.Life,tick=row.Tick,planOrdinal=row.PlanOrdinal,captureSequence=row.CaptureSequence,profileId=row.ProfileId,
                baseIdentity=chain.Identity,phase=row.Phase,phaseOrdinal=row.PhaseOrdinal,phaseSequence=0,previousPhaseSequence=-1,baseHash=(string?)null,logicalHash=hash,logical,
                baseCheckpointHash=hash,preStateHash=LrCanonical.Hash(logical.GetProperty("inputs").GetProperty("preState")),previousCaptureSequence=-1});
        }
        else
        {
            if(chain.Pending.Count>=64||!chain.Pending.TryAdd(row.PhaseSequence,row))throw new InvalidDataException("pending phase bound/duplicate");
        }
        while(chain.Pending.Remove(chain.PhaseSequence+1,out var next))bytes+=Delta(chain,next);
        return bytes;
    }
    private long Delta(Chain chain,Pending row)
    {
        if(chain.Identity==null)throw new InvalidDataException("delta without retained Plan");
        var operations=Diff(chain.Last,row.Logical);string hash=LrCanonical.Hash(row.Logical);
        // Shared patch reader is an independent offline oracle in tests. Do not
        // reconstruct a second full graph on every worker frame at runtime.
        long bytes=WriteLine(tape,new{schema="utility-boundary-lr-v1",run=owner.Run,kind="delta",actor=row.Actor,life=row.Life,tick=row.Tick,planOrdinal=row.PlanOrdinal,captureSequence=row.CaptureSequence,profileId=row.ProfileId,
            baseIdentity=chain.Identity,phase=row.Phase,phaseOrdinal=row.PhaseOrdinal,phaseSequence=row.PhaseSequence,previousPhaseSequence=chain.PhaseSequence,baseHash=chain.Hash,
            logicalHash=hash,operations,baseCheckpointHash=chain.PlanHash,preStateHash=LrCanonical.Hash(row.Logical.GetProperty("inputs").GetProperty("preState")),previousCaptureSequence=chain.CaptureSequence});
        chain.Hash=hash;chain.Last=row.Logical;chain.PhaseSequence=row.PhaseSequence;chain.CaptureSequence=row.CaptureSequence;return bytes;
    }
    internal static object[] Diff(JsonElement before,JsonElement after)
    {
        var operations=new List<(string Path,object Value)>();
        static string Escape(string s)=>s.Replace("~","~0",StringComparison.Ordinal).Replace("/","~1",StringComparison.Ordinal);
        void Visit(JsonElement old,JsonElement value,string path)
        {
            if(old.GetRawText()==value.GetRawText())return;
            if(old.ValueKind==JsonValueKind.Object&&value.ValueKind==JsonValueKind.Object)
            {
                var prior=old.EnumerateObject().ToDictionary(p=>p.Name,p=>p.Value,StringComparer.Ordinal);
                foreach(var p in value.EnumerateObject())
                {
                    string child=path+"/"+Escape(p.Name);
                    if(prior.Remove(p.Name,out var previous))Visit(previous,p.Value,child);
                    else operations.Add((child,new{op="set",path=child,valueType=LrCanonical.Kind(p.Value),value=p.Value}));
                }
                foreach(string name in prior.Keys){string child=path+"/"+Escape(name);operations.Add((child,new{op="remove",path=child}));}
                return;
            }
            if(path.Length==0)throw new InvalidDataException("patch root replacement");
            operations.Add((path,new{op="set",path,valueType=LrCanonical.Kind(value),value}));
        }
        Visit(before,after,"");
        if(operations.Count>4096)throw new InvalidDataException("lr-v1 patch operation bound");
        operations.Sort((a,b)=>Encoding.UTF8.GetBytes(a.Path).AsSpan().SequenceCompareTo(Encoding.UTF8.GetBytes(b.Path)));
        return operations.Select(x=>x.Value).ToArray();
    }
    internal void Seal()
    {
        if(sealedOutput)return;
        if(chains.Values.Any(c=>c.Pending.Count!=0))throw new InvalidDataException("pending phase at EOF");
        tape.Flush(true);profiles.Flush(true);
        using var manifest=new FileStream(path+".manifest.json",FileMode.CreateNew,FileAccess.Write,FileShare.Read);
        WriteLine(manifest,owner.ManifestOnWorker());manifest.Flush(true);
        using var receipt=new FileStream(path+".worker.json",FileMode.CreateNew,FileAccess.Write,FileShare.Read);
        WriteLine(receipt,owner.ReceiptOnWorker());receipt.Flush(true);sealedOutput=true;
    }
    public void Dispose(){writer.Dispose();tape.Dispose();profiles.Dispose();}
}
