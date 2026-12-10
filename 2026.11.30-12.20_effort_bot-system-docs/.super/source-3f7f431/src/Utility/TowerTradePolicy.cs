using Bot.Contracts;
namespace Bot.Utility;

// All numeric values are explicit policy priors, not claimed measurements.
public sealed record TowerTradeProfile(bool Enabled=false, float Horizon=1, float ScorePerHp=.035f,
    float TowerProgressWeight=.2f, float KillBonus=1000, float UnknownHpOutcome=.5f,
    float UnknownTankDps=60, float UnknownDefenderDps=50, float OrdinaryHitPrior=.65f,
    float UnknownApproachSeconds=2, float UnknownEscapeSeconds=2,
    float MinimumExitFraction=.10f, float MinimumKillConfidence=.80f,
    float HealthCurveScale=1, float TowerBias=.7f, float DistancePenalty=.0003f,
    float TowerExposureWeight=.04f, float RejectedPressureScore=-5, bool TankedTowerNotDive=false, bool ExchangePriced=false);
// Utility-only state, scoped to an owned session/life. Never reads a backend or game object.
public sealed class TowerTradePolicy
{
    private readonly TowerTradeProfile p;
    private BotSession actor;private bool begun,reliable=true;
    private double now,lastEvent=double.NegativeInfinity,faultAt=double.NegativeInfinity;
    private float incoming,outgoing,towerOutgoing;private int kills;
    private readonly Dictionary<ulong,double> seen=new();
    private readonly List<ulong> expired=[];
    private readonly List<(double At,float Incoming)> window=[];
    public TowerTradePolicy(TowerTradeProfile profile)
    {
        foreach(var property in typeof(TowerTradeProfile).GetProperties())
            if(property.GetValue(profile) is float value&&!float.IsFinite(value))throw new ArgumentException("Nonfinite trade policy");
        if(profile.OrdinaryHitPrior<0||profile.OrdinaryHitPrior>1)throw new ArgumentException("Invalid ordinary hit prior");
        if(profile.Horizon<=0||profile.ScorePerHp<=0||profile.MinimumExitFraction<.10f||profile.MinimumExitFraction>=1||
            profile.UnknownHpOutcome<=0||profile.UnknownHpOutcome>=1||profile.UnknownTankDps<=0||
            profile.UnknownDefenderDps<0||profile.MinimumKillConfidence<=0||profile.MinimumKillConfidence>1)
            throw new ArgumentException("Invalid trade policy");
        p=profile;
    }
    public void Observe(TowerTradeObservation observation)
    {
        if(!p.Enabled)return;
        double time=observation.Envelope.Issued.Simulation.Value;
        if(!double.IsFinite(time))throw new ArgumentException("Invalid observation time");
        if(!begun||actor!=observation.Envelope.Actor||time<now)Clear(observation.Envelope.Actor);
        now=time;
        if(now-Math.Max(lastEvent,faultAt)>=5){incoming=outgoing=towerOutgoing=0;kills=0;reliable=true;}
        expired.Clear();foreach(var item in seen)if(now-item.Value>2)expired.Add(item.Key);
        foreach(ulong id in expired)seen.Remove(id);
        int kept=0;for(int i=0;i<window.Count;i++)if(now-window[i].At<.4)window[kept++]=window[i];
        if(kept<window.Count)window.RemoveRange(kept,window.Count-kept);
        if(!Fresh(observation.DamageFeedComplete,observation,out bool complete)||!complete){reliable=false;faultAt=now;}
        foreach(var e in observation.Damage.AsSpan())
        {
            if(e.Actor!=actor||e.Event.Value==0||e.At.Simulation.Value>now||now-e.At.Simulation.Value>2||seen.ContainsKey(e.Event.Value))continue;
            if(seen.Count>=1024){reliable=false;faultAt=now;continue;}
            if(!float.IsFinite(e.Incoming.Value)||!float.IsFinite(e.Outgoing.Value)||e.Incoming.Value<0||e.Outgoing.Value<0||!float.IsFinite(e.TowerOutgoing.Value)||e.TowerOutgoing.Value<0||e.TowerOutgoing.Value>e.Outgoing.Value)
            {reliable=false;faultAt=now;continue;}
            seen.Add(e.Event.Value,e.At.Simulation.Value);lastEvent=Math.Max(lastEvent,e.At.Simulation.Value);
            incoming+=e.Incoming.Value;outgoing+=e.Outgoing.Value;towerOutgoing+=e.TowerOutgoing.Value;
            if(e.ConfirmedOwnKill)kills++;
            if(now-e.At.Simulation.Value<.4)window.Add((e.At.Simulation.Value,e.Incoming.Value));
        }
    }
    private void Clear(BotSession session)
    {actor=session;begun=true;reliable=true;incoming=outgoing=towerOutgoing=0;kills=0;lastEvent=faultAt=double.NegativeInfinity;seen.Clear();window.Clear();}
    private bool Fresh<T>(Fact<T> fact,TowerTradeObservation frame,out T value)
    {
        value=default!;
        if(fact is null||fact.State is not (KnowledgeState.Known or KnowledgeState.Estimated)||!fact.Value.HasValue)return false;
        var stamp=fact.Evidence.Validity;
        double age=frame.Envelope.Issued.Simulation.Value-stamp.Captured.Simulation.Value;
        if(fact.AbsoluteError.HasValue&&(!double.IsFinite(fact.AbsoluteError.Value)||fact.AbsoluteError.Value<0))return false;
        if(age<0||age>.25||stamp.Captured.Tick.Value>frame.Envelope.Issued.Tick.Value||stamp.ExpiresAfterTick.Value<frame.Envelope.Issued.Tick.Value)return false;
        value=fact.Value.Value;return true;
    }
    private float CurrentDps(){float loss=0;foreach(var item in window)loss+=item.Incoming;return loss/.4f;}
    private TowerTradeDecision Reject(string why,float rank=0)
        =>new(p.Enabled,default,p.RejectedPressureScore,rank,0,0,outgoing,incoming,CurrentDps(),0,null,false,false,why);
    public TowerTradeDecision ChoosePressure(TowerTradeObservation frame)
    {
        if(!p.Enabled)return Reject("Disabled");
        Observe(frame);if(!reliable)return Reject("IncompleteDamageEvidence");var best=Reject("NoSupportedTowerTrade");
        foreach(var target in frame.Targets.AsSpan())
        {
            if(!Fresh(target.Kind,frame,out var kind)||kind is not (EntityKind.Guardian or EntityKind.Walker or EntityKind.OtherStructure))continue;
            var value=Assess(frame,target);
            if(!value.Target.HasValue){if(!best.Target.HasValue)best=value;continue;}
            if(value.Target.HasValue&&(!best.Target.HasValue||value.Score>best.Score||value.Score==best.Score&&value.Rank>best.Rank||value.Score==best.Score&&value.Rank==best.Rank&&value.Target.Value.Id.Value<best.Target.Value.Id.Value))best=value;
        }
        return best;
    }
    // A caller may assess a hero finisher, but ChoosePressure never changes Lane/hero focus.
    public TowerTradeDecision Assess(TowerTradeObservation f,TradeTargetObservation t)
    {
        if(!p.Enabled)return Reject("Disabled");
        if(!begun||actor!=f.Envelope.Actor||now!=f.Envelope.Issued.Simulation.Value)Observe(f);
        if(!reliable||!Fresh(f.DamageFeedComplete,f,out bool complete)||!complete)return Reject("IncompleteDamageEvidence");
        if(t.Entity.Match!=actor.Match||t.Entity.Id.Value==0||!Fresh(t.Enemy,f,out bool enemy)||!enemy||!Fresh(t.Alive,f,out bool alive)||!alive)return Reject("IneligibleTarget");
        if(!Fresh(f.OwnHealth,f,out var hp)||!Fresh(f.MaximumHealth,f,out var maximum)||!Fresh(f.WeaponDps,f,out var dps)||hp.Value<=0||maximum.Value<=0||dps.Value<=0)return Reject("OwnResourcesUnknown");
        if(!Fresh(t.Kind,f,out var kind))return Reject("KindUnknown");
        bool tower=kind is EntityKind.Guardian or EntityKind.Walker or EntityKind.OtherStructure;
        if(!tower&&kind!=EntityKind.Hero)return Reject("NotStrategicTarget");
        bool healthKnown=Fresh(t.Health,f,out var health)&&health.Value>0;
        bool tankKnown=Fresh(t.FriendlyTankProbability,f,out var tank);
        float Error<T>(Fact<T> fact)=>fact.AbsoluteError.HasValue&&double.IsFinite(fact.AbsoluteError.Value)?(float)Math.Abs(fact.AbsoluteError.Value):0;
        float ownHp=Math.Max(0,hp.Value-Error(f.OwnHealth)),maxHp=maximum.Value+Error(f.MaximumHealth);
        float structureDps=Fresh(t.StructureDps,f,out var sd)&&sd.Value>=0?sd.Value+Error(t.StructureDps):116;
        float exposure=tankKnown?structureDps*(1-Math.Clamp(tank.Value-Error(t.FriendlyTankProbability),0,1)):p.UnknownTankDps;
        float defenders=Fresh(t.DefenderDps,f,out var dd)&&dd.Value>=0?dd.Value+Error(t.DefenderDps):p.UnknownDefenderDps;
        float projectedDps=Math.Max(exposure+defenders,CurrentDps()); // one incoming forecast, not additive duplicate costs
        float hit=Fresh(t.HitProbability,f,out var chance)?Math.Clamp(chance.Value-Error(t.HitProbability),0,1):p.OrdinaryHitPrior;
        bool forecastProvided=t.EffectiveDpsLower is not null;
        bool empirical=t.EffectiveDpsLower is{} effective&&Fresh(effective,f,out var _);
        float effectiveDps=forecastProvided?(empirical?Math.Max(0,t.EffectiveDpsLower!.Value.Value.Value-Error(t.EffectiveDpsLower)):0):Math.Max(0,dps.Value-Error(f.WeaponDps))*hit;
        float outcome=p.UnknownHpOutcome;
        if(healthKnown&&Fresh(f.ShotDamage,f,out var shot)&&shot.Value>0)
            outcome=1/(1+Math.Max(0,health.Value/shot.Value-1)*p.HealthCurveScale);
        float distance=Fresh(t.Distance,f,out var dist)?Math.Max(0,dist.Value):2500;
        float rank=p.TowerBias+MathF.Log(Math.Max(.02f,outcome))-exposure*p.TowerExposureWeight-distance*p.DistancePenalty;
        bool inRange=Fresh(t.InWeaponRange,f,out bool range)&&range;
        float entry=inRange?0:Fresh(t.ApproachTime,f,out var approach)&&approach.Value>=0?(float)approach.Value+Error(t.ApproachTime):p.UnknownApproachSeconds;
        bool exitTimeKnown=Fresh(t.EscapeTime,f,out var escape)&&escape.Value>=0;
        float exit=exitTimeKnown?(float)escape.Value+Error(t.EscapeTime):p.UnknownEscapeSeconds;
        float hpUncertainty=t.Health.AbsoluteError.HasValue?(float)t.Health.AbsoluteError.Value:0;
        float targetHp=healthKnown?health.Value+Math.Max(0,hpUncertainty):float.PositiveInfinity;
        float latency=t.AttackLatency is{} delay
            ?Fresh(delay,f,out var wait)&&wait.Value>=0?(float)wait.Value+Error(delay):float.PositiveInfinity:0;
        float ttk=latency+(effectiveDps>0?targetHp/effectiveDps:float.PositiveInfinity);
        bool safeExit=Fresh(t.SafeExit,f,out bool safe)&&safe&&t.SafeExit.State==KnowledgeState.Known;
        bool confidence=forecastProvided
            ?empirical&&t.DamageModelConfidence is{} modelConfidence&&Fresh(modelConfidence,f,out var modelLevel)&&modelLevel.Value-Error(modelConfidence)>=p.MinimumKillConfidence
            :Fresh(t.HitProbability,f,out var probability)&&probability.Value-(t.HitProbability.AbsoluteError.HasValue?(float)t.HitProbability.AbsoluteError.Value:0)>=p.MinimumKillConfidence;
        bool survivalKnown=Fresh(t.TargetAvailableFor,f,out var available)&&available.Value>0;
        bool modelComplete=Fresh(t.KillModelComplete,f,out bool completeKill)&&completeKill&&t.KillModelComplete.State==KnowledgeState.Known;
        bool projectedKill=healthKnown&&confidence&&survivalKnown&&modelComplete&&entry+ttk<available.Value-Error(t.TargetAvailableFor);
        bool wave=Fresh(t.FriendlyWaveCount,f,out int friends)&&friends>0;
        // n2 22:13: an observed friendly-trooper tank that outlasts our arrival plus the trade horizon is not a dive,
        // even when the grounded-wave count is 0. Aggro on us or the tank ending removes TankWindow upstream (re-classify).
        bool tankHolds=p.TankedTowerNotDive&&tower&&t.TankWindow is{} tankWindow&&Fresh(tankWindow,f,out var tankFor)&&tankFor.Value>entry+p.Horizon;
        bool dive=!tower||!wave&&!tankHolds;
        float duration=projectedKill?entry+ttk+exit:entry+p.Horizon+exit;
        float projectedIncoming=projectedDps*duration;
        float exitHp=ownHp-projectedIncoming;
        bool exitMargin=exitHp>=maxHp*p.MinimumExitFraction;
        bool killSafe=projectedKill&&exitTimeKnown&&safeExit&&exitMargin;
        if(dive&&!killSafe)return Reject("DiveNeedsKillAndSafeExit",rank);
        if(!exitMargin)return Reject("ExitHpBelowMinimum",rank);
        float projectedOut=effectiveDps*p.Horizon*(healthKnown?1:p.UnknownHpOutcome);
        if(healthKnown)projectedOut=Math.Min(projectedOut,targetHp);
        float rawNet=outgoing+projectedOut-incoming-projectedIncoming;
        // Objective bonuses cannot launder a losing poke. A projected safe kill is a distinct secured objective.
        if(rawNet<0&&!killSafe&&kills==0)
        {
            // N5_TOWER_EXCHANGE_PRICED (n2 08:01 / 08:32): for a NON-dive tower (our wave tanks it) the losing HP exchange is
            // PRICED in the one unit instead of refused: the tower damage value minus the death cost of the expected HP lost
            // (observed hero poke + projected incoming) over the window. Every other refusal above stays as it is.
            if(!(p.ExchangePriced&&tower&&!dive))return Reject("NegativeExchangeWithoutKill",rank);
            var priced=PricedExchange(kind,healthKnown?targetHp:(float?)null,effectiveDps,incoming+projectedIncoming,ownHp,entry,duration,f.MatchSeconds);
            if(priced.Value<=0)return Reject("NegativePricedExchange",rank);
            return new(true,new(true,t.Entity),priced.Value,rank,projectedOut,projectedIncoming,outgoing,incoming,CurrentDps(),exitHp,float.IsFinite(ttk)?ttk:null,killSafe,false,"PricedExchangeTankedTower");
        }
        float value=rawNet+(tower?(towerOutgoing+projectedOut)*p.TowerProgressWeight:0)+(kills+(killSafe?1:0))*p.KillBonus;
        float score=value*p.ScorePerHp;
        if(!float.IsFinite(score)||score<=0)return Reject("NonPositiveTradeValue",rank);
        return new(true,new(true,t.Entity),score,rank,projectedOut,projectedIncoming,outgoing,incoming,CurrentDps(),exitHp,float.IsFinite(ttk)?ttk:null,killSafe,dive&&killSafe,"PositiveSupportedTrade");
    }
    public readonly record struct PricedExchangeTerms(float Value,float Gain,float Death,float DeathProbability,float DamageShare,float StructureSouls);
    // One unit (OneValueUnitPolicy): gain = W x structure souls x the health share we remove in the window / (entry + window);
    // death = the same-unit death cost of P(death) = expected HP lost / our HP (OneValueEngagements, n2 21:34 rule).
    public static PricedExchangeTerms PricedExchange(EntityKind kind,float? towerHealth,float effectiveDps,float expectedLostHp,float ownHp,float entrySeconds,float windowSeconds,double? matchSeconds)
    {
        float souls=kind==EntityKind.Walker?OneValueUnitPolicy.Priors.StructureSoulsFor("walker"):kind==EntityKind.Guardian?OneValueUnitPolicy.Priors.StructureSoulsFor("guardian"):OneValueUnitPolicy.Priors.StructureSouls;
        float hp=towerHealth is{} h&&float.IsFinite(h)&&h>0?h:OneValueUnitPolicy.Priors.StructureHealth;
        float window=float.IsFinite(windowSeconds)&&windowSeconds>0?windowSeconds:1;float entry=float.IsFinite(entrySeconds)&&entrySeconds>0?entrySeconds:0;
        float share=float.IsFinite(effectiveDps)&&effectiveDps>0?Math.Clamp(effectiveDps*window/hp,0,1):0;
        float gain=OneValueUnitPolicy.Value(souls*share,entry,window);
        float pDeath=float.IsFinite(ownHp)&&ownHp>0&&float.IsFinite(expectedLostHp)?Math.Clamp(Math.Max(0,expectedLostHp)/ownHp,0,1):1;
        float death=OneValueEngagements.DeathCost(matchSeconds,pDeath,entry,window);
        return new(gain-death,gain,death,pDeath,share,souls);
    }
}
