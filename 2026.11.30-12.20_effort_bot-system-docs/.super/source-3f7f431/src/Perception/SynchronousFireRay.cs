using Bot.Contracts;
namespace Bot.Perception;

// Dedicated Solid|Hitbox query only. The binding must not reuse a visibility ray.
public sealed class SynchronousFireRay(ISynchronousFireRayBudget budget, IFireRayBinding binding)
    : ISynchronousFireRay
{
    private readonly Dictionary<FireRayQuery, FireRayResult> cache = new();
    private EngineTick? cacheTick;
    public FireRayResult Check(in FireRayQuery query, EngineTick currentTick,
        float observedAt, float fov)
    {
        if(query.Tick != currentTick)
            return new(KnowledgeState.Unknown, false, false, currentTick, observedAt, fov);
        if(cacheTick != currentTick) { cache.Clear(); cacheTick=currentTick; }
        if(cache.TryGetValue(query,out var existing))return existing;
        if(!budget.TrySpend(query.Observer,currentTick))
            return new(KnowledgeState.Unknown,false,true,currentTick,observedAt,fov);
        var sample=binding.Trace(query);
        bool valid=float.IsFinite(sample.Fraction)&&sample.Fraction>=0&&sample.Fraction<=1;
        bool clear=valid&&!sample.StartInSolid&&(sample.Fraction>=.999f||sample.HitTarget);
        var result=new FireRayResult(valid?KnowledgeState.Known:KnowledgeState.Unknown,
            clear,false,currentTick,observedAt,fov);
        cache.Add(query,result);
        return result;
    }
}
