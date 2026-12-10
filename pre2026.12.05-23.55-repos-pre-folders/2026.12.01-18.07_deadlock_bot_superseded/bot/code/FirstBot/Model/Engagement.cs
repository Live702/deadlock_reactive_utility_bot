using System.Numerics;
namespace MetaBot.Model;
public sealed record Interval(float Minimum,float Maximum)
{
    public float Width=>Maximum-Minimum;
    public static Interval Unknown=>new(0,1);
    public static Interval Known(float x)=>new(x,x);
}
public sealed record ResourceComponent(string Name,float? Fraction,string Source);
public sealed record ReadinessInputs(IReadOnlyList<ResourceComponent> Components,string Source);
public sealed record FarmInputs(int? NetWorth,int? Level,IReadOnlyList<string>? Items,float? BuildCoverage,string Source);
public sealed record HeroKnowledge(uint HeroId,FarmInputs Farm,ReadinessInputs Resources);
public sealed record HeroWeights(uint HeroId,string Label,float Health,float Ammo,float[] Signatures,float ActiveItems,
    float NetWorth,float Level,float Items,float Build,float ResourceFloor,float FarmExponent,float MoveSpeed,float ArrivalHorizon,float AcceptMargin,float DecisionQuantile=.5f);
public sealed record ArrivalEstimate(uint Hero,float? RouteLength,Interval? Seconds,string Source);
public sealed record HeroStrength(uint Handle,int Team,uint HeroId,Interval Readiness,Interval Farm,Interval Power,ArrivalEstimate Arrival,
    IReadOnlyList<string> Missing,string Source);
public sealed record EngagementDecision(string Action,string Reason,Interval Ratio,IReadOnlyList<HeroStrength> Heroes,SensingStatus Sensing,
    Interval StructureBonus,string Authority="developer interval quantile, not calibrated probability; USER +/-30% illustrates farm importance, not an engine threshold")
{
    public float? PostureAdvantage {get;init;}
    public float DecisionQuantile {get;init;}=.5f;
    public float DecisionMargin {get;init;}=.05f;
    public float? AllyQuantilePower {get;init;}
    public float? EnemyQuantilePower {get;init;}
}
public static class EngagementScore
{
    public static Interval Readiness(ReadinessInputs inputs,HeroWeights weights)
    {
        float lo=0,hi=0,total=0;
        foreach(var c in inputs.Components)
        {
            float weight=c.Name switch {"health"=>weights.Health,"ammo"=>weights.Ammo,"active-items"=>weights.ActiveItems,
                "signature1"=>weights.Signatures[0],"signature2"=>weights.Signatures[1],"signature3"=>weights.Signatures[2],"signature4"=>weights.Signatures[3],_=>0};
            if(weight<=0) continue;
            total+=weight;float? value=c.Fraction is {} f && float.IsFinite(f)?Math.Clamp(f,0,1):null;
            lo+=weight*(value??0);hi+=weight*(value??1);
        }
        return total>0?new(lo/total,hi/total):Interval.Unknown;
    }
    public static (Interval Value,IReadOnlyList<string> Missing) RelativeFarm(FarmInputs own,FarmInputs other,HeroWeights weights)
    {
        float sum=0,total=0;bool unbounded=false;var missing=new List<string>();
        void Add(string name,float? a,float? b,float weight)
        {
            if(weight==0){if(a==null || b==null) missing.Add(name+" unknown; explicit zero-weight contextual term, not an invented value");return;}
            if(a is >0 && b is >=0){sum+=weight*b.Value/a.Value;total+=weight;}
            else {missing.Add(name+" unavailable; relative power unbounded, never infer balanced farm");unbounded=true;}
        }
        Add("earned net worth",own.NetWorth,other.NetWorth,weights.NetWorth);
        Add("level/boon proxy",own.Level,other.Level,weights.Level);
        Add("current inventory count",own.Items?.Count,other.Items?.Count,weights.Items);
        Add("native build coverage",own.BuildCoverage,other.BuildCoverage,weights.Build);
        return (total>0 && !unbounded?Interval.Known(MathF.Pow(MathF.Max(0,sum/total),weights.FarmExponent)):new(0,float.MaxValue),missing);
    }
    public static EngagementDecision Evaluate(PolicyFrame frame,uint target,IReadOnlyDictionary<uint,HeroWeights> profiles,
        IReadOnlyDictionary<uint,ArrivalEstimate> arrivals,SensingStatus sensing,Interval? structureBonus=null)
    {
        var bonus=structureBonus??Interval.Known(0);
        var own=frame.Self.Hero;
        var enemy=frame.AdmittedEntities.SingleOrDefault(e=>e.Handle==target && e.Kind=="EnemyHero");
        if(own==null || enemy?.Hero==null || !profiles.TryGetValue(own.HeroId,out var ownWeights))
            return new("hold-unknown","missing admitted hero/farm/resource profile",new(0,1),[],sensing,bonus);
        var values=new List<HeroStrength>();
        foreach(var e in frame.AdmittedEntities.Prepend(frame.Self).Where(e=>(e.Handle==frame.Self.Handle || e.Kind is "EnemyHero" or "AlliedHero") && e.Hero!=null && e.Alive==true))
        {
            var h=e.Hero!;var w=profiles.GetValueOrDefault(h.HeroId,ownWeights);
            var readiness=Readiness(h.Resources,w);var farm=RelativeFarm(own.Farm,h.Farm,w);
            var arrival=arrivals.GetValueOrDefault(e.Handle,new(e.Handle,null,null,"route unavailable; arrival unknown"));
            Interval influence;
            if(e.Handle==target || e.Handle==frame.Self.Handle) influence=Interval.Known(1);
            else if(arrival.Seconds is {} time && arrivals.GetValueOrDefault(frame.Self.Handle)?.Seconds is {} ownTime)
                influence=new(Math.Clamp(1-MathF.Max(0,time.Maximum-ownTime.Minimum)/w.ArrivalHorizon,0,1),Math.Clamp(1-MathF.Max(0,time.Minimum-ownTime.Maximum)/w.ArrivalHorizon,0,1));
            else influence=Interval.Unknown;
            float low=MathF.Min(1e6f,farm.Value.Minimum*(w.ResourceFloor+(1-w.ResourceFloor)*readiness.Minimum)*influence.Minimum);
            float high=MathF.Min(1e6f,farm.Value.Maximum*(w.ResourceFloor+(1-w.ResourceFloor)*readiness.Maximum)*influence.Maximum);
            values.Add(new(e.Handle,e.Team,h.HeroId,readiness,farm.Value,new(low,high),arrival,farm.Missing,h.Resources.Source+"; "+h.Farm.Source));
        }
        float allyLo=values.Where(v=>v.Team==frame.Self.Team).Sum(v=>v.Power.Minimum)*(1+bonus.Minimum);
        float allyHi=values.Where(v=>v.Team==frame.Self.Team).Sum(v=>v.Power.Maximum)*(1+bonus.Maximum);
        float enemyLo=values.Where(v=>v.Team!=frame.Self.Team).Sum(v=>v.Power.Minimum);
        float enemyHi=values.Where(v=>v.Team!=frame.Self.Team).Sum(v=>v.Power.Maximum);
        var ratio=new Interval(MathF.Min(1e6f,allyLo/MathF.Max(.001f,enemyHi)),MathF.Min(1e6f,allyHi/MathF.Max(.001f,enemyLo)));
        float quantile=Math.Clamp(ownWeights.DecisionQuantile,0,1);
        float allyQ=allyLo+quantile*(allyHi-allyLo);
        float enemyQ=enemyLo+quantile*(enemyHi-enemyLo);
        float estimate=MathF.Min(1e6f,allyQ/MathF.Max(.001f,enemyQ));
        bool unboundedFarm=values.Any(v=>v.Farm.Maximum==float.MaxValue);
        string action=sensing!=SensingStatus.Ready || unboundedFarm || arrivals.GetValueOrDefault(frame.Self.Handle)?.Seconds==null?"hold-unknown":estimate>=ownWeights.AcceptMargin?"accept":"decline";
        string reason=sensing!=SensingStatus.Ready?"sensing impaired; no claim of isolated fight":action=="accept"?"side-power quantile estimate clears labelled margin":
            action=="decline"?(ratio.Maximum<1?"disadvantage persists even at optimistic readiness":"side-power quantile estimate below labelled margin; unknown readiness retained"):"uncertainty interval crosses decision threshold";
        return new(action,reason,ratio,values,sensing,bonus){PostureAdvantage=estimate,DecisionQuantile=quantile,DecisionMargin=ownWeights.AcceptMargin-1,AllyQuantilePower=allyQ,EnemyQuantilePower=enemyQ};
    }
}
