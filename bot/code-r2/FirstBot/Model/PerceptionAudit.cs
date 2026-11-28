using System.Security.Cryptography;
using System.Text;
using System.Buffers;
namespace MetaBot.Model;
public sealed record PolicyFieldRead(uint Handle,string Field,string? Source,int Count,bool Allowed);
public sealed record PerceptionAuditRow(long Id,float Time,uint Actor,string Consumer,uint[] Admitted,uint[] Used,uint[] Rejected,IReadOnlyDictionary<uint,string?> Sources,IReadOnlyList<PolicyFieldRead> FieldReads,IReadOnlyList<object> Evidence,PerceptionDiagnostics? RawDiagnostics,int Tick=0);
public sealed class PerceptionAudit
{
    private sealed record Lease(PolicyFrame Frame,string Consumer,HashSet<uint> Used,HashSet<uint> Rejected,Dictionary<(uint Handle,PolicyField Field),int> Reads,int Tick,Dictionary<uint,ObservedEntity> Entities,PerceptionDiagnostics? Diagnostics);
    private readonly Dictionary<long,Lease> _leases=new();
    private long _next;
    private readonly Action<object>? _violation;
    private readonly Dictionary<(string Consumer,string Field,string Source),long> _counts=new();
    private readonly Dictionary<string,long> _rejections=new();
    private readonly List<PerceptionAuditRow> _samples=new();
    private readonly List<int> _sampledTicks=new();
    private byte[] _chain=new byte[32];private int _completedTicks,_lastCompletedTick=-1;
    public PerceptionAudit(Action<object>? violation=null)=>_violation=violation;
    // Perf S3 (n2 22:33; flag N5_PERCEPTION_VIOLATION_COALESCE, set by the host): FIELD-READ violations
    // (unadmitted-field, read-after-completed-lease) are counted per (reason, consumer, field); only the FIRST
    // example row per key per run is emitted. Counts drain through TakeViolationCounts(). Rejection counters and
    // every other violation kind are unchanged.
    public bool CoalesceFieldReads {get;init;}
    private readonly Dictionary<(string Reason,string Consumer,string Field),long> _coalesced=new();
    private readonly HashSet<(string Reason,string Consumer,string Field)> _exampled=new();
    private bool Coalesced(string reason,string consumer,string field)
    {
        if(!CoalesceFieldReads)return false;
        var key=(reason,consumer,field);_coalesced[key]=_coalesced.GetValueOrDefault(key)+1;
        if(_exampled.Add(key))return false; // the first example row per key per run is still emitted
        _rejections[reason]=_rejections.GetValueOrDefault(reason)+1;return true;
    }
    public IReadOnlyList<object> TakeViolationCounts()
    {
        var rows=_coalesced.Select(p=>(object)new{reason=p.Key.Reason,consumer=p.Key.Consumer,field=p.Key.Field,count=p.Value}).ToArray();
        _coalesced.Clear();return rows;
    }
    private void Reject(string reason,object detail)
    {_rejections[reason]=_rejections.GetValueOrDefault(reason)+1;_violation?.Invoke(new{reason,detail});}

    public PolicyFrame Issue(PolicyFrame frame,string consumer,int tick=0,PerceptionDiagnostics? diagnostics=null)
    {
        if(string.IsNullOrWhiteSpace(consumer)) throw new ArgumentException("Consumer required.");
        long id=++_next;
        var issued=frame with {AuditId=id,
            AdmittedEntities=frame.AdmittedEntities.Select(e=>e with {ReadSink=f=>Read(id,e.Handle,f,consumer,frame.Time,tick)}).ToArray(),
            Self=frame.Self with {ReadSink=f=>Read(id,frame.Self.Handle,f,consumer,frame.Time,tick)}};
        _leases.Add(id,new(issued,consumer,new(),new(),new(),tick,issued.AdmittedEntities.Append(issued.Self).ToDictionary(e=>e.Handle),diagnostics));return issued;
    }
    public bool Use(PolicyFrame frame,string consumer,IEnumerable<uint> handles,float now,float maxAge=0)
    {
        var used=handles.Distinct().ToArray();
        if(!_leases.TryGetValue(frame.AuditId,out var lease)){Reject("unknown-or-drained-lease",new{frame.AuditId,consumer,now,handles=used});return false;}
        bool valid=ReferenceEquals(frame,lease.Frame) && consumer==lease.Consumer &&
            float.IsFinite(now) && float.IsFinite(maxAge) && maxAge>=0 && now>=frame.Time && now-frame.Time<=maxAge;
        var allowed=frame.AdmittedEntities.Select(e=>e.Handle).Append(frame.Self.Handle).ToHashSet();
        foreach(uint h in used)
            if(valid && allowed.Contains(h)) lease.Used.Add(h);else lease.Rejected.Add(h);
        bool accepted=valid && used.All(allowed.Contains);
        if(!accepted)Reject(!ReferenceEquals(frame,lease.Frame)?"forged-frame":consumer!=lease.Consumer?"wrong-consumer":!valid?"stale-or-invalid-clock":"unadmitted-handle",
            new{frame.AuditId,consumer,now,frame.Time,handles=used,admitted=allowed.ToArray()});
        return accepted;
    }
    private void Read(long id,uint handle,PolicyField field,string consumer,float time,int tick)
    {
        if(!_leases.TryGetValue(id,out var lease)){if(!Coalesced("read-after-completed-lease",consumer,field.ToString()))Reject("read-after-completed-lease",new{id,handle,field=field.ToString(),consumer,time,tick});return;}
        var key=(handle,field);lease.Reads[key]=lease.Reads.GetValueOrDefault(key)+1;
        lease.Entities.TryGetValue(handle,out var entity);
        if((entity==null || !entity.Fields.HasFlag(field))&&!Coalesced("unadmitted-field",lease.Consumer,field.ToString()))
            Reject("unadmitted-field",new{id,lease.Tick,lease.Consumer,handle,field=field.ToString(),lease.Frame.Time,source=entity?.KnowledgeSource});
    }
    public IReadOnlyList<PerceptionAuditRow> Drain(int maximumRows=int.MaxValue)
    {
        if(maximumRows<1)throw new ArgumentOutOfRangeException(nameof(maximumRows));
        var selected=_leases.Take(maximumRows).ToArray();
        var rows=BuildRows(selected);
        foreach(var entry in selected)_leases.Remove(entry.Key);
        return rows;
    }
    private static PerceptionAuditRow[] BuildRows(KeyValuePair<long,Lease>[] selected)=>selected.Select(p=>{
            var entities=p.Value.Frame.AdmittedEntities.Append(p.Value.Frame.Self).ToDictionary(e=>e.Handle);
            return new PerceptionAuditRow(p.Key,p.Value.Frame.Time,p.Value.Frame.Self.Handle,p.Value.Consumer,
                p.Value.Frame.AdmittedEntities.Select(e=>e.Handle).Append(p.Value.Frame.Self.Handle).ToArray(),
                p.Value.Used.ToArray(),p.Value.Rejected.ToArray(),p.Value.Frame.AdmittedEntities.ToDictionary(e=>e.Handle,e=>e.KnowledgeSource),
                p.Value.Reads.Select(r=>{
                    var entity=entities[r.Key.Handle];
                    return new PolicyFieldRead(r.Key.Handle,r.Key.Field.ToString(),entity.FieldSources?.GetValueOrDefault(r.Key.Field)??entity.KnowledgeSource??"self",r.Value,entity.Fields.HasFlag(r.Key.Field));
                }).ToArray(),p.Value.Frame.AdmittedEntities.Select(e=>(object)new{handle=e.Handle,e.Observer,e.EvidenceAt,e.VisionRange,e.VisionFov,
                    fields=e.Fields.ToString(),e.KnowledgeSource,packedHandleContainsGeneration=true}).ToArray(),p.Value.Diagnostics,p.Value.Tick);
        }).ToArray();
    // Perf S5 (n2 22:33; behaviour-neutral): the per-tick audit chain hashed every read's consumer, field name and
    // knowledge-source string anew. A bounded cache of each string's exact length-prefixed UTF-8 bytes appends the
    // SAME bytes, so the chain hash is unchanged (tested against the uncached path).
    public static bool UseEncodingCache=true;
    private static readonly Dictionary<string,byte[]> Encoded=new(StringComparer.Ordinal);
    private static readonly Dictionary<PolicyField,string> FieldNames=new();
    private static string FieldName(PolicyField f){if(!FieldNames.TryGetValue(f,out var s))FieldNames[f]=s=f.ToString();return s;}
    private static void HashString(IncrementalHash hash,string value)
    {
        if(UseEncodingCache)
        {
            if(!Encoded.TryGetValue(value,out var bytes))
            {
                int n=Encoding.UTF8.GetByteCount(value);bytes=new byte[n+4];BitConverter.TryWriteBytes(bytes.AsSpan(0,4),n);Encoding.UTF8.GetBytes(value,bytes.AsSpan(4));
                if(Encoded.Count>=4096)Encoded.Clear(); // bounded: sources are a small set; clearing only costs a re-encode
                Encoded[value]=bytes;
            }
            hash.AppendData(bytes);return;
        }
        int size=Encoding.UTF8.GetByteCount(value);byte[] buffer=ArrayPool<byte>.Shared.Rent(size+4);
        try{BitConverter.TryWriteBytes(buffer.AsSpan(0,4),size);Encoding.UTF8.GetBytes(value,buffer.AsSpan(4));hash.AppendData(buffer.AsSpan(0,size+4));}
        finally{ArrayPool<byte>.Shared.Return(buffer);}
    }
    public void CompleteBeforeTick(int tick)
    {
        var completed=_leases.Where(p=>p.Value.Tick<tick).OrderBy(p=>p.Value.Tick).ThenBy(p=>p.Key).ToArray();
        var groups=completed.GroupBy(p=>p.Value.Tick).ToDictionary(g=>g.Key,g=>g.ToArray());
        Span<byte> number=stackalloc byte[8];
        for(int completedTick=_lastCompletedTick+1;completedTick<tick;completedTick++)
        {
            var group=groups.GetValueOrDefault(completedTick)??Array.Empty<KeyValuePair<long,Lease>>();
            using var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);hash.AppendData(_chain);
            BitConverter.TryWriteBytes(number,completedTick);hash.AppendData(number[..4]);
            foreach(var item in group)
            {
                var lease=item.Value;HashString(hash,lease.Consumer);BitConverter.TryWriteBytes(number,item.Key);hash.AppendData(number);
                var entities=lease.Entities;
                foreach(var read in lease.Reads.OrderBy(r=>r.Key.Handle).ThenBy(r=>r.Key.Field))
                {
                    var entity=entities[read.Key.Handle];string field=UseEncodingCache?FieldName(read.Key.Field):read.Key.Field.ToString(),source=entity.FieldSources?.GetValueOrDefault(read.Key.Field)??entity.KnowledgeSource??"self";
                    var key=(lease.Consumer,field,source);_counts[key]=_counts.GetValueOrDefault(key)+read.Value;
                    BitConverter.TryWriteBytes(number,read.Key.Handle);hash.AppendData(number[..4]);HashString(hash,field);HashString(hash,source);
                    BitConverter.TryWriteBytes(number,read.Value);hash.AppendData(number[..4]);
                    number[0]=entity.Fields.HasFlag(read.Key.Field)?(byte)1:(byte)0;hash.AppendData(number[..1]);
                }
            }
            _chain=hash.GetHashAndReset();_completedTicks++;
            if(completedTick%64==0){_sampledTicks.Add(completedTick);_samples.AddRange(BuildRows(group));}
        }
        _lastCompletedTick=Math.Max(_lastCompletedTick,tick-1);
        foreach(var item in completed)_leases.Remove(item.Key);
    }
    public object TakeSummary()
    {
        var result=new{protocol="counters-chain-sampled64-v1",completedTicks=_completedTicks,chainHash=Convert.ToHexString(_chain).ToLowerInvariant(),
            counts=_counts.Select(p=>new{consumer=p.Key.Consumer,field=p.Key.Field,source=p.Key.Source,count=p.Value}).ToArray(),rejections=new Dictionary<string,long>(_rejections),
            sampledTicks=_sampledTicks.ToArray(),samplePeriod=64,records=_samples.ToArray(),scope="completed admission ticks only; full tick sampled at tick modulo64=0; violations emitted immediately"};
        _counts.Clear();_rejections.Clear();_samples.Clear();_sampledTicks.Clear();_completedTicks=0;return result;
    }
}
