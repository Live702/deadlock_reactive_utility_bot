using System.Numerics;
using Bot.Contracts;
namespace Bot.Perception;

// Separate hero damage history; reuses slice1's measured speed, complete public-nav
// route, exit margins, incoming cover and Hoeffding calculation verbatim.
public sealed class HeroFinisherPerception
{
    private readonly StaticTowerKillPerception history=new();
    public void Pose(BotSession actor,double at,Vector3 self)=>history.Pose(actor,at,self);
    public void Forget(BotSession actor,EntityRef target,double at)=>history.ObserveTarget(actor,target,at,0,0,0,false);
    public void Shot(BotSession actor,float nominal)=>history.Shot(actor,nominal);
    public void Damage(BotSession actor,EntityRef target,float lost)=>history.AppliedPrimaryDamage(actor,target,lost);
    public void Observe(BotSession actor,EntityRef target,double at,float hp,float max,float nominalDps,int band,bool complete)
        =>history.ObserveTarget(actor,target,at,hp,nominalDps,band,complete&&float.IsFinite(max)&&max>0&&hp<=max);
    public TowerKillForecast Forecast(BotSession actor,EntityRef target,double at,Vector3 self,Vector3 enemy,float nominalDps,
        IReadOnlyList<TowerCover> covers,Func<Vector3,Vector3,EscapeRoute?> query,bool publicCoverageComplete,
        double? contactSeconds,float targetHp,double? attackLatency)
    {
        if(!publicCoverageComplete||contactSeconds is not{} contact||!double.IsFinite(contact)||contact<=0||contact>.25)
            return new(false,0,0,0,0,0,0,"HeroContactOrCoverageUnknown",default);
        if(!float.IsFinite(targetHp)||targetHp<=0||attackLatency is not{} latency||!double.IsFinite(latency)||latency<0||latency>=contact)
            return new(false,0,0,0,0,0,0,"HeroAttackTimingUnknown",default);
        float necessary=targetHp/(float)(contact-latency);
        return history.Forecast(actor,target,at,self,enemy,nominalDps,covers,query,knownEmptyCover:true,necessaryEffectiveDps:necessary);
    }
    public static TradeTargetObservation Apply(TradeTargetObservation t,TowerKillForecast forecast,EvidenceStamp stamp,Fact<Seconds> contact)
    {
        if(!forecast.Complete)return t;
        Fact<T> Known<T>(T v)=>new(KnowledgeState.Known,new(true,v),default,stamp);
        Fact<T> Estimate<T>(T v)=>new(KnowledgeState.Estimated,new(true,v),new(true,0),stamp);
        return t with{EscapeTime=Estimate(new Seconds(forecast.EscapeSeconds)),SafeExit=Known(true),
            EffectiveDpsLower=Estimate(new HpPerSecond(forecast.EffectiveDpsLower)),DamageModelConfidence=Estimate(new Fraction(forecast.NominalConfidence)),
            StructureDps=Estimate(new HpPerSecond(forecast.CoverDps)),FriendlyTankProbability=Known(new Fraction(0)),
            TargetAvailableFor=contact,ApproachTime=Known(new Seconds(0)),KillModelComplete=Known(true)};
    }
}
