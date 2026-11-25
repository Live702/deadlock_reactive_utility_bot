namespace MetaBot.Model;
public sealed record PolicyFieldRead(uint Handle,string Field,string? Source,int Count,bool Allowed);
public sealed record PerceptionAuditRow(long Id,float Time,uint Actor,string Consumer,uint[] Admitted,uint[] Used,uint[] Rejected,IReadOnlyDictionary<uint,string?> Sources,IReadOnlyList<PolicyFieldRead> FieldReads,IReadOnlyList<object> Evidence,IReadOnlyDictionary<int,int>? UnknownEnemyLaneCandidates,int UnknownEnemyHeroCandidates);
public sealed class PerceptionAudit
{
    private sealed record Lease(PolicyFrame Frame,string Consumer,HashSet<uint> Used,HashSet<uint> Rejected,Dictionary<(uint Handle,PolicyField Field),int> Reads);
    private readonly Dictionary<long,Lease> _leases=new();
    private long _next;
    public PolicyFrame Issue(PolicyFrame frame,string consumer)
    {
        if(string.IsNullOrWhiteSpace(consumer)) throw new ArgumentException("Consumer required.");
        long id=++_next;
        var issued=frame with {AuditId=id,
            AdmittedEntities=frame.AdmittedEntities.Select(e=>e with {ReadSink=f=>Read(id,e.Handle,f)}).ToArray(),
            Self=frame.Self with {ReadSink=f=>Read(id,frame.Self.Handle,f)}};
        _leases.Add(id,new(issued,consumer,new(),new(),new()));return issued;
    }
    public bool Use(PolicyFrame frame,string consumer,IEnumerable<uint> handles,float now,float maxAge=0)
    {
        var used=handles.Distinct().ToArray();
        if(!_leases.TryGetValue(frame.AuditId,out var lease)) return false;
        bool valid=ReferenceEquals(frame,lease.Frame) && consumer==lease.Consumer &&
            float.IsFinite(now) && float.IsFinite(maxAge) && maxAge>=0 && now>=frame.Time && now-frame.Time<=maxAge;
        var allowed=frame.AdmittedEntities.Select(e=>e.Handle).Append(frame.Self.Handle).ToHashSet();
        foreach(uint h in used)
            if(valid && allowed.Contains(h)) lease.Used.Add(h);else lease.Rejected.Add(h);
        return valid && used.All(allowed.Contains);
    }
    private void Read(long id,uint handle,PolicyField field)
    {
        if(!_leases.TryGetValue(id,out var lease)) return;
        var key=(handle,field);lease.Reads[key]=lease.Reads.GetValueOrDefault(key)+1;
    }
    public IReadOnlyList<PerceptionAuditRow> Drain(int maximumRows=int.MaxValue)
    {
        if(maximumRows<1)throw new ArgumentOutOfRangeException(nameof(maximumRows));
        var selected=_leases.Take(maximumRows).ToArray();
        var rows=selected.Select(p=>{
            var entities=p.Value.Frame.AdmittedEntities.Append(p.Value.Frame.Self).ToDictionary(e=>e.Handle);
            return new PerceptionAuditRow(p.Key,p.Value.Frame.Time,p.Value.Frame.Self.Handle,p.Value.Consumer,
                p.Value.Frame.AdmittedEntities.Select(e=>e.Handle).Append(p.Value.Frame.Self.Handle).ToArray(),
                p.Value.Used.ToArray(),p.Value.Rejected.ToArray(),p.Value.Frame.AdmittedEntities.ToDictionary(e=>e.Handle,e=>e.KnowledgeSource),
                p.Value.Reads.Select(r=>{
                    var entity=entities[r.Key.Handle];
                    return new PolicyFieldRead(r.Key.Handle,r.Key.Field.ToString(),entity.FieldSources?.GetValueOrDefault(r.Key.Field)??entity.KnowledgeSource??"self",r.Value,entity.Fields.HasFlag(r.Key.Field));
                }).ToArray(),p.Value.Frame.AdmittedEntities.Select(e=>(object)new{handle=e.Handle,e.Observer,e.EvidenceAt,e.VisionRange,e.VisionFov,
                    fields=e.Fields.ToString(),e.KnowledgeSource,packedHandleContainsGeneration=true}).ToArray(),p.Value.Frame.UnknownEnemyLaneCandidates,p.Value.Frame.UnknownEnemyHeroCandidates);
        }).ToArray();
        foreach(var entry in selected)_leases.Remove(entry.Key);
        return rows;
    }
}
