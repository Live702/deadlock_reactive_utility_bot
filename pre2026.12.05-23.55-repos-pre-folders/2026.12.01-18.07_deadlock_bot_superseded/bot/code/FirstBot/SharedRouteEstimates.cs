using System.Diagnostics;
using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.Model;
internal static class SharedRouteEstimates
{
    private static RouteEstimateCache Cache=new();private static readonly List<double> Costs=new();
    internal static void Clear(){Cache=new();Costs.Clear();}
    internal static void Flush()
    {
        if(float.IsNaN(Cache.Pass)) return;
        Console.WriteLine("N5_ROUTE_ESTIMATE_PASS "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,stats=Cache.Statistics(),
            cost=CostStatistics.Summarize(Costs),RouteEstimateCache.GlobalLimit,
            scope="shared once-per-second entity-pair ETA estimates, per-team knowledge isolation; one route slot per actor reserved for proactive exit, remaining for scorecard; movement followers use their own fresh route; tune cap on first allowed runtime"}));
    }
    internal static CachedRouteEstimate Get(uint actor,int team,uint origin,uint target,Vector3 from,Vector3 to,string consumer="engagement-score")
    {
        float now=GlobalVars.CurTime;
        if(MathF.Floor(now)!=Cache.Pass){Flush();Costs.Clear();Cache.Begin(now,BotOwnership.Snapshot().Where(BotOwnership.IsInitialized));}
        return Cache.Get(actor,team,origin,target,from,to,now,(a,b)=>{
            var cost=Stopwatch.StartNew();
            try
            {
                var start=Nav.GetNearestPoint(a);var end=Nav.GetNearestPoint(b);
                var path=start==null || end==null?null:GlobalNav.FindPath(start.Value,end.Value,hull:0,allowPartial:false);
                return path!=null && Vector3.Distance(path.End,end!.Value)<=40?path.Length:(float?)null;
            }
            finally{Costs.Add(cost.Elapsed.TotalMilliseconds);}
        },consumer);
    }
}
