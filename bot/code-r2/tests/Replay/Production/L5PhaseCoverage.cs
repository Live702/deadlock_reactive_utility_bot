using System.Text.Json;
namespace Bot.Replay.Production;

[Flags]
public enum L5PhaseCoverageReason {None=0,MidLifeStart=1,PlanGap=2,UnobservedStateChangingCallback=4}
public sealed record L5PhaseEntry(ulong CaptureSequence,uint Actor,uint Life,string Phase,int Ordinal,int Tick,double CurTime,double FrameTime,ulong DecisionBefore);
public sealed record L5CapturedLifeStart(uint Actor,uint Life,ulong FirstCaptureSequence);
public sealed record L5PhaseCoverageStamp(bool Covered,bool FreshLifeStart,L5PhaseCoverageReason Reasons,string[] Details);
public sealed class L5PhaseObservation
{
    private readonly L5PhaseCoverage owner;
    internal L5PhaseObservation(L5PhaseCoverage owner,L5PhaseEntry entry,JsonElement? packet,bool fresh){this.owner=owner;Entry=entry;Packet=packet;FreshLifeStart=fresh;}
    public L5PhaseEntry Entry {get;}
    // Valid until the enumerator advances. Clone explicitly if retaining it.
    public JsonElement? Packet {get;}
    public bool FreshLifeStart {get;}
    public L5PhaseCoverageStamp Coverage=>owner.Coverage(this);
    internal bool Reported;
}

// Offline join only. Does not execute policy, restore state or manufacture inputs.
// A prior full tape/schema/worker validation remains a separate prerequisite.
public sealed class L5PhaseCoverage
{
    private sealed class LifeState
    {
        public bool Seen,CounterKnown;
        public ulong ExpectedDecision;
        public L5PhaseCoverageReason Reasons;
        public readonly List<string> Details=[];
    }
    private sealed record PacketIndex(long Offset,int Bytes,uint Actor,uint Life,string Phase,int Ordinal,int Tick,double Time,double Dt,ulong Before,ulong After,bool Complete);
    private readonly SortedDictionary<ulong,L5PhaseEntry> ledger=[];
    private readonly Dictionary<(uint,uint),LifeState> lives=[];
    private readonly Dictionary<(uint,uint),ulong> first=[];
    private readonly HashSet<(uint,uint,ulong)> starts=[];
    private readonly Func<L5PhaseEntry,bool>? externalCallbacksCovered;
    private L5PhaseObservation? pending;
    private bool opened;
    private ulong currentSequence;
    private readonly Dictionary<(uint,uint),List<(ulong Sequence,string Detail)>> unobserved=[];
    public L5PhaseCoverage(IEnumerable<L5PhaseEntry> entries,IEnumerable<L5CapturedLifeStart> capturedStarts,
        Func<L5PhaseEntry,bool>? externalCallbacksCovered=null)
    {
        this.externalCallbacksCovered=externalCallbacksCovered;
        foreach(var e in entries)
        {
            if(e.CaptureSequence==0||e.Actor==0||e.Life==0||e.Ordinal<0||e.Tick<0||!double.IsFinite(e.CurTime)||!double.IsFinite(e.FrameTime)||e.FrameTime<0||!ledger.TryAdd(e.CaptureSequence,e))
                throw new InvalidDataException("invalid/duplicate independent callback entry");
        }
        ulong expected=1;
        var ordinals=new Dictionary<(uint,uint,string,int),int>();
        foreach(var e in ledger.Values)
        {
            if(e.CaptureSequence!=expected++)throw new InvalidDataException("independent ledger sequence gap");
            var key=(e.Actor,e.Life);first.TryAdd(key,e.CaptureSequence);
            var ordinalKey=(e.Actor,e.Life,e.Phase,e.Tick);int ordinal=ordinals.GetValueOrDefault(ordinalKey);
            if(e.Ordinal!=ordinal)throw new InvalidDataException("independent callback ordinal gap/order");
            ordinals[ordinalKey]=ordinal+1;
        }
        if(ledger.Count==0)throw new InvalidDataException("empty independent callback ledger");
        foreach(var s in capturedStarts)
        {
            if(!first.TryGetValue((s.Actor,s.Life),out var seq)||seq!=s.FirstCaptureSequence||!starts.Add((s.Actor,s.Life,seq)))
                throw new InvalidDataException("life-start witness does not join the first independent entry");
        }
    }
    public static IReadOnlyList<L5PhaseEntry> LoadLedger(string path)
    {
        var result=new List<L5PhaseEntry>();
        foreach(string line in File.ReadLines(path))
        {
            if(string.IsNullOrWhiteSpace(line))continue;
            using var d=JsonDocument.Parse(line);var r=d.RootElement;
            if(r.GetProperty("schema").GetString()!="utility-boundary-ledger-v1")throw new InvalidDataException("ledger schema");
            foreach(var e in r.GetProperty("entries").EnumerateArray())result.Add(new(
                e.GetProperty("captureSequence").GetUInt64(),e.GetProperty("actor").GetUInt32(),e.GetProperty("life").GetUInt32(),e.GetProperty("phase").GetString()!,
                e.GetProperty("ordinal").GetInt32(),e.GetProperty("nativeTickCount").GetInt32(),e.GetProperty("curTime").GetDouble(),e.GetProperty("frameTime").GetDouble(),e.GetProperty("decisionBefore").GetUInt64()));
        }
        return result;
    }
    private LifeState State(uint actor,uint life)
    {
        if(!lives.TryGetValue((actor,life),out var s))lives[(actor,life)]=s=new();return s;
    }
    private void Taint(uint actor,uint life,L5PhaseCoverageReason reason,string detail)
    {
        var s=State(actor,life);s.Reasons|=reason;if(!s.Details.Contains(detail))s.Details.Add(detail);
    }
    public void MarkUnobservedCallback(uint actor,uint life,ulong sequence,string detail)
    {
        if(!first.ContainsKey((actor,life)))throw new InvalidDataException("unobserved callback outside declared life");
        if(sequence<currentSequence)throw new InvalidOperationException("external gaps must be scheduled before their first affected callback");
        if(!unobserved.TryGetValue((actor,life),out var marks))unobserved[(actor,life)]=marks=[];
        marks.Add((sequence,detail));
        if(sequence==currentSequence)ApplyUnobserved(actor,life);
    }
    private void ApplyUnobserved(uint actor,uint life)
    {
        if(!unobserved.TryGetValue((actor,life),out var marks))return;
        foreach(var mark in marks.Where(m=>m.Sequence<=currentSequence))
            Taint(actor,life,L5PhaseCoverageReason.UnobservedStateChangingCallback,$"unobserved state-changing callback at/before {mark.Sequence}: {mark.Detail}");
        marks.RemoveAll(m=>m.Sequence<=currentSequence);
    }
    public L5PhaseCoverageStamp Coverage(L5PhaseObservation observation)
    {
        var s=State(observation.Entry.Actor,observation.Entry.Life);
        return new(s.Reasons==L5PhaseCoverageReason.None,observation.FreshLifeStart,s.Reasons,s.Details.ToArray());
    }
    public L5PhaseCoverageStamp ReportExecution(L5PhaseObservation observation,bool supported,string? detail=null)
    {
        if(!ReferenceEquals(pending,observation)||observation.Reported)throw new InvalidOperationException("execution acknowledgement is not the current unique callback");
        observation.Reported=true;
        if(!supported)MarkUnobservedCallback(observation.Entry.Actor,observation.Entry.Life,observation.Entry.CaptureSequence,detail??"importer/execution unsupported");
        return Coverage(observation);
    }
    private static JsonElement Fields(JsonElement e)=>e.ValueKind==JsonValueKind.Object&&e.TryGetProperty("fields",out var fields)?fields:e;
    private static PacketIndex Metadata(JsonElement r,long offset,int bytes)
    {
        if(r.GetProperty("schema").GetString()!="utility-boundary-v1")throw new InvalidDataException("packet schema");
        var inputs=Fields(r.GetProperty("inputs"));var clocks=Fields(inputs.GetProperty("clocks"));var pre=Fields(inputs.GetProperty("preState"));
        uint actor=r.GetProperty("actor").GetUInt32(),life=r.GetProperty("life").GetUInt32();int tick=r.GetProperty("tick").GetInt32();
        if(pre.GetProperty("Handle").GetUInt32()!=actor||pre.GetProperty("Life").GetUInt32()!=life||clocks.GetProperty("nativeTickCount").GetInt32()!=tick)
            throw new InvalidDataException("packet/checkpoint identity or clock mismatch");
        return new(offset,bytes,actor,life,r.GetProperty("phase").GetString()!,r.GetProperty("ordinal").GetInt32(),tick,
            clocks.GetProperty("curTime").GetDouble(),clocks.GetProperty("frameTime").GetDouble(),pre.GetProperty("Decision").GetUInt64(),r.GetProperty("decision").GetUInt64(),
            r.GetProperty("complete").GetBoolean()&&r.GetProperty("missingInputs").GetArrayLength()==0);
    }
    private static IEnumerable<(long Offset,byte[] Bytes)> RawLines(string path)
    {
        using var f=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read,65536,FileOptions.SequentialScan);
        using var line=new MemoryStream();byte[] buffer=new byte[65536];long position=0,start=0;int read;
        while((read=f.Read(buffer,0,buffer.Length))>0)
        {
            int at=0;
            while(at<read)
            {
                int end=Array.IndexOf(buffer,(byte)10,at,read-at);int count=end<0?read-at:end-at+1;
                if(line.Length+count>int.MaxValue)throw new InvalidDataException("packet exceeds addressable single-record size");
                line.Write(buffer,at,count);at+=count;position+=count;
                if(end>=0){yield return(start,line.ToArray());line.SetLength(0);start=position;}
            }
        }
        if(line.Length>0)yield return(start,line.ToArray());
    }
    public IEnumerable<L5PhaseObservation> OpenOrdered(string packetPath)
    {
        if(opened)throw new InvalidOperationException("phase stream can be opened only once");opened=true;
        var info=new FileInfo(packetPath);long originalLength=info.Length;var originalWrite=info.LastWriteTimeUtc;
        var index=new Dictionary<ulong,PacketIndex>();
        foreach(var raw in RawLines(packetPath))
        {
            if(raw.Bytes.All(b=>b is 10 or 13 or 32 or 9))continue;
            using var d=JsonDocument.Parse(raw.Bytes,new JsonDocumentOptions{MaxDepth=256});var r=d.RootElement;
            ulong seq=r.GetProperty("captureSequence").GetUInt64();var p=Metadata(r,raw.Offset,raw.Bytes.Length);
            if(!ledger.TryGetValue(seq,out var e)||!index.TryAdd(seq,p))throw new InvalidDataException("packet without unique independent callback entry");
            if((p.Actor,p.Life,p.Phase,p.Ordinal,p.Tick,p.Time,p.Dt,p.Before)!=(e.Actor,e.Life,e.Phase,e.Ordinal,e.Tick,e.CurTime,e.FrameTime,e.DecisionBefore))
                throw new InvalidDataException("packet/ledger identity, ordinal, clock or decision mismatch");
        }
        if(new FileInfo(packetPath).Length!=originalLength||File.GetLastWriteTimeUtc(packetPath)!=originalWrite)throw new InvalidDataException("packet file changed while indexing");
        using var stream=new FileStream(packetPath,FileMode.Open,FileAccess.Read,FileShare.Read,65536,FileOptions.RandomAccess);
        foreach(var e in ledger.Values)
        {
            currentSequence=e.CaptureSequence;ApplyUnobserved(e.Actor,e.Life);
            var s=State(e.Actor,e.Life);bool fresh=!s.Seen&&e.DecisionBefore==0&&starts.Contains((e.Actor,e.Life,e.CaptureSequence));
            if(!s.Seen&&!fresh)Taint(e.Actor,e.Life,L5PhaseCoverageReason.MidLifeStart,$"mid-life start at {e.CaptureSequence}");
            s.Seen=true;
            if(externalCallbacksCovered is null||!externalCallbacksCovered(e))MarkUnobservedCallback(e.Actor,e.Life,e.CaptureSequence,"external callback coverage not positively established");
            if(s.CounterKnown&&s.ExpectedDecision!=e.DecisionBefore)Taint(e.Actor,e.Life,L5PhaseCoverageReason.PlanGap,$"Plan gap before {e.CaptureSequence}: expected decision {s.ExpectedDecision}, saw {e.DecisionBefore}");
            if(!index.TryGetValue(e.CaptureSequence,out var p))
            {
                s.CounterKnown=false;MarkUnobservedCallback(e.Actor,e.Life,e.CaptureSequence,$"missing captured {e.Phase} observation");
                pending=new(this,e,null,fresh);yield return pending;
                if(!pending.Reported)ReportExecution(pending,false,"missing packet cannot execute");
                continue;
            }
            stream.Position=p.Offset;var bytes=new byte[p.Bytes];stream.ReadExactly(bytes);
            using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=256});
            if(doc.RootElement.GetProperty("captureSequence").GetUInt64()!=e.CaptureSequence||Metadata(doc.RootElement,p.Offset,p.Bytes)!=p)
                throw new InvalidDataException("indexed packet changed before replay");
            pending=new(this,e,doc.RootElement,fresh);
            if(!p.Complete)MarkUnobservedCallback(e.Actor,e.Life,e.CaptureSequence,"producer incomplete callback observation");
            if(e.Phase is not("Plan.End" or "Apply.End" or "ApplyNativeInput.End"))MarkUnobservedCallback(e.Actor,e.Life,e.CaptureSequence,"unsupported callback phase");
            bool knownPhase=e.Phase is "Plan.End" or "Apply.End" or "ApplyNativeInput.End";
            bool validCounter=e.Phase=="Plan.End" ? p.Before<ulong.MaxValue&&p.After==p.Before+1 : p.After==p.Before;
            if(p.Complete&&knownPhase&&!validCounter)MarkUnobservedCallback(e.Actor,e.Life,e.CaptureSequence,"callback decision transition inconsistent with phase");
            s.ExpectedDecision=p.After;s.CounterKnown=p.Complete&&knownPhase&&validCounter;
            yield return pending;
            if(!pending.Reported)ReportExecution(pending,false,"state-changing callback execution not acknowledged");
        }
        pending=null;
        if(new FileInfo(packetPath).Length!=originalLength||File.GetLastWriteTimeUtc(packetPath)!=originalWrite)throw new InvalidDataException("packet file changed during replay");
    }
}
