namespace MetaBot.Decision.Engagements;
public readonly record struct TradeView(long Episode,float Dealt,float Taken,float TowerDamage,int HeroKills,int TowerKills,float Value,float? LastEventAt,bool Strategic);
public sealed class EngagementTrade
{
    public const float QuietSeconds=5,HeroKillBonus=1000,TowerKillBonus=2000,TowerDamageBonus=1;
    private bool strategic;private float lastStrategic=float.NegativeInfinity;
    private uint life;private float lastTime,lastEvent=float.NegativeInfinity,dealt,taken,tower;private int heroes,towers;private long episode;
    private readonly HashSet<uint> secured=new();
    public TradeView Read(uint currentLife,float now)
    {
        if(currentLife!=life||now<lastTime||now-(strategic?lastStrategic:lastEvent)>QuietSeconds&&dealt+taken+heroes+towers>0)
        {life=currentLife;dealt=taken=tower=0;heroes=towers=0;secured.Clear();lastEvent=lastStrategic=float.NegativeInfinity;strategic=false;episode++;}
        lastTime=now;return new(episode,dealt,taken,tower,heroes,towers,dealt-taken+tower*TowerDamageBonus+heroes*HeroKillBonus+towers*TowerKillBonus,float.IsFinite(lastEvent)?lastEvent:null,strategic);
    }
    public void Damage(uint currentLife,float now,float amount,bool incoming,bool towerTarget=false,bool strategicEvent=false)
    {
        if(!float.IsFinite(now)||!float.IsFinite(amount)||amount<=0)return;
        Read(currentLife,now);strategicEvent|=towerTarget;
        if(strategicEvent&&!strategic){dealt=taken=tower=0;heroes=towers=0;secured.Clear();strategic=true;episode++;}
        if(strategicEvent)lastStrategic=now;
        if(incoming)taken+=amount;else {dealt+=amount;if(towerTarget)tower+=amount;}lastEvent=now;
    }
    public static float ActivityTerm(TradeView view,int activity,int incumbent,float weight)
    {
        float deficit=MathF.Max(0,-view.Value)*weight;
        float continuation=activity!=2&&activity==incumbent?MathF.Min(HeroKillBonus,MathF.Max(0,view.Value))*weight:0;
        return (activity==2?deficit:-deficit)+continuation;
    }
    public bool Secure(uint currentLife,float now,uint target,bool towerTarget)
    {
        Read(currentLife,now);if(target==0||!secured.Add(target))return false;
        if(towerTarget)towers++;else heroes++;lastEvent=now;if(strategic)lastStrategic=now;return true;
    }
}
public readonly record struct DiveInput(uint Target,bool Known,float TargetEffectiveHp,float OwnHp,float MaxHp,float EffectiveDps,float IncomingDps,float EntrySeconds,float EscapeSeconds,float OpportunitySeconds,bool SafeExit,bool HotStove,bool TowerTarget);
public readonly record struct DiveProjection(DiveInput Input,bool Allowed,string Reason,float? TimeToKill,float? OwnSurvivalSeconds,float? DamageTaken,float? HpAtExit,float? ExitFraction,float? TradeValue);
public static class DiveModel
{
    public const float ExitMinimum=.10f,ExitMargin=.02f,RequiredExitFraction=.12f,AimLatencySeconds=.25f,TargetSpeedPrior=600;
    public static DiveProjection Evaluate(DiveInput p)
    {
        DiveProjection Reject(string why)=>new(p,false,why,null,null,null,null,null,null);
        if(!p.Known||p.Target==0)return Reject("unknown essential input/current own-shot admission");
        float[] values=[p.TargetEffectiveHp,p.OwnHp,p.MaxHp,p.EffectiveDps,p.IncomingDps,p.EntrySeconds,p.EscapeSeconds,p.OpportunitySeconds];
        if(values.Any(x=>!float.IsFinite(x))||p.TargetEffectiveHp<=0||p.OwnHp<=0||p.MaxHp<=0||p.EffectiveDps<=0||p.IncomingDps<0||p.EntrySeconds<0||p.EscapeSeconds<0||p.OpportunitySeconds<=0)return Reject("invalid projection input");
        float ttk=p.TargetEffectiveHp/p.EffectiveDps;
        float survival=p.IncomingDps>0?MathF.Min(120,p.OwnHp/p.IncomingDps):120; // censored lower-bound cap, not target lifetime
        float taken=p.IncomingDps*(p.EntrySeconds+ttk+AimLatencySeconds+p.EscapeSeconds),hp=p.OwnHp-taken,fraction=hp/p.MaxHp;
        float objective=p.TowerTarget?EngagementTrade.TowerKillBonus:EngagementTrade.HeroKillBonus;
        float value=p.TargetEffectiveHp-taken+objective+(p.TowerTarget?p.TargetEffectiveHp*EngagementTrade.TowerDamageBonus:0);
        string reason=p.HotStove?"hot stove overrides":!p.SafeExit?"no assessed safe pre-snapped exit":p.EntrySeconds+ttk+AimLatencySeconds>=p.OpportunitySeconds?"kill exceeds declared opportunity window":p.EntrySeconds+ttk+AimLatencySeconds>=survival?"cannot kill before own survival bound":fraction<RequiredExitFraction?"exit HP below 10 percent plus 2 percent margin":value<=0?"negative projected trade":"kill and escape projected";
        return new(p,reason=="kill and escape projected",reason,ttk,survival,taken,hp,fraction,value);
    }
}
