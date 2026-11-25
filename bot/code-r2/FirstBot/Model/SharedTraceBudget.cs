namespace MetaBot.Model;
public sealed record TraceShareStats(uint Actor,string Consumer,int Share,int UsedThisSlice,long NativeTraces,long CacheHits,long Capped);
public sealed class SharedTraceBudget
{
    public const int ActorLimit=192;
    private float _slice=float.NaN;
    private readonly Dictionary<(uint Actor,string Consumer),int> Used=new();
    private readonly Dictionary<uint,int> ActorUsed=new();
    private readonly Dictionary<(uint Actor,string Consumer),(long Traces,long Hits,long Caps)> Totals=new();
    private readonly Dictionary<(uint Observer,uint Target),VisibilityEvidence> Cache=new();
    public static int Share(string consumer)=>consumer switch {
        "lane-command"=>48,"soul-select"=>32,"combat-select" or "front-farm-choice" or "rune-plan"=>24,
        "combat-command" or "soul-command"=>8,"phase-state"=>0,_=>8};
    private void Slice(float now)
    {
        if(now==_slice) return;
        _slice=now;Used.Clear();ActorUsed.Clear();Cache.Clear();
    }
    public bool TryCached(uint actor,string consumer,uint observer,uint target,float now,out VisibilityEvidence result)
    {
        Slice(now);
        if(!Cache.TryGetValue((observer,target),out result!)) return false;
        var key=(actor,consumer);var t=Totals.GetValueOrDefault(key);Totals[key]=(t.Traces,t.Hits+1,t.Caps);return true;
    }
    public bool Spend(uint actor,string consumer,float now)
    {
        Slice(now);var key=(actor,consumer);var t=Totals.GetValueOrDefault(key);
        if(Used.GetValueOrDefault(key)>=Share(consumer) || ActorUsed.GetValueOrDefault(actor)>=ActorLimit)
        {Totals[key]=(t.Traces,t.Hits,t.Caps+1);return false;}
        Used[key]=Used.GetValueOrDefault(key)+1;ActorUsed[actor]=ActorUsed.GetValueOrDefault(actor)+1;
        Totals[key]=(t.Traces+1,t.Hits,t.Caps);return true;
    }
    public void Store(uint observer,uint target,float now,VisibilityEvidence result)
    {Slice(now);Cache[(observer,target)]=result;}
    public IReadOnlyList<TraceShareStats> Statistics()=>Totals.Select(p=>new TraceShareStats(p.Key.Actor,p.Key.Consumer,
        Share(p.Key.Consumer),Used.GetValueOrDefault(p.Key),p.Value.Traces,p.Value.Hits,p.Value.Caps)).ToArray();
}
