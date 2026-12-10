using System.Numerics;
namespace MetaBot.Model;
public sealed record CachedRouteEstimate(float? Length,Vector3 Origin,Vector3 Target,float RecordedAt,bool Capped,string Reason);
public sealed record RouteCacheStats(float Pass,int Queries,int CacheHits,int Capped,IReadOnlyDictionary<uint,int> ActorQuotas,IReadOnlyDictionary<uint,int> ActorQueries);
public sealed class RouteEstimateCache
{
    public const int GlobalLimit=64;
    private float _pass=float.NaN;private int _serial;
    private readonly Dictionary<(int Team,uint Origin,uint Target),CachedRouteEstimate> Cache=new();
    private readonly Dictionary<uint,int> Quotas=new(),Used=new();
    private readonly Dictionary<(uint Actor,string Consumer),int> ConsumerUsed=new();
    private int _queries,_hits,_capped;
    public float Pass=>_pass;
    public void Begin(float now,IEnumerable<uint> actors)
    {
        float pass=MathF.Floor(now);if(pass==_pass) return;
        _pass=pass;_serial++;Cache.Clear();Quotas.Clear();Used.Clear();ConsumerUsed.Clear();_queries=0;_hits=0;_capped=0;
        var roster=actors.Distinct().Order().ToArray();
        for(int i=0;i<roster.Length;i++) Quotas[roster[(i+_serial)%roster.Length]]=GlobalLimit/roster.Length+(i<GlobalLimit%roster.Length?1:0);
    }
    public CachedRouteEstimate Get(uint actor,int team,uint originHandle,uint targetHandle,Vector3 origin,Vector3 target,float now,Func<Vector3,Vector3,float?> query,string consumer="engagement-score")
    {
        if(MathF.Floor(now)!=_pass) throw new InvalidOperationException("Begin route-estimation pass before querying.");
        var key=(team,originHandle,targetHandle);
        if(Cache.TryGetValue(key,out var cached)){_hits++;return cached;}
        int actorQuota=Quotas.GetValueOrDefault(actor);
        int consumerQuota=consumer=="proactive-exit"?Math.Min(1,actorQuota):consumer=="engagement-score"?Math.Max(0,actorQuota-1):0;
        if(_queries>=GlobalLimit || Used.GetValueOrDefault(actor)>=actorQuota || ConsumerUsed.GetValueOrDefault((actor,consumer))>=consumerQuota)
        {_capped++;return new(null,origin,target,now,true,"route estimate budget exhausted; traversal/arrival unknown");}
        _queries++;Used[actor]=Used.GetValueOrDefault(actor)+1;ConsumerUsed[(actor,consumer)]=ConsumerUsed.GetValueOrDefault((actor,consumer))+1;
        float? length=query(origin,target);
        if(length is {} l && (!float.IsFinite(l)||l<0)) length=null;
        var result=new CachedRouteEstimate(length,origin,target,now,false,length==null?"no complete native route":"cached per-team entity-pair route estimate; endpoint anchors may be up to one second old; never a movement route");
        Cache[key]=result;return result;
    }
    public RouteCacheStats Statistics()=>new(_pass,_queries,_hits,_capped,new Dictionary<uint,int>(Quotas),new Dictionary<uint,int>(Used));
}
