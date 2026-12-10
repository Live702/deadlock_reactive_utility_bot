using Bot.Contracts;
namespace Bot.Utility;

public sealed record TargetChoiceProfile(bool Enabled=false, double MaximumAge=.25,
    double DwellSeconds=.20, float SwitchMargin=.15f, double FinisherHorizon=.25, double PromotionHoldSeconds=.5,
    float KillInProgressBonus=0f,bool SharedKillValue=false,double SightGapHoldSeconds=0,bool PriorityOrder=false);

// No backend, native enemy, movement or aim implementation participates in the decision.
public sealed class TargetChoicePolicy
{
    private readonly TargetChoiceProfile p;
    private BotSession owner;private bool begun;private EntityRef? incumbent;
    private double adopted,last=double.NegativeInfinity,promotionUntil,incumbentSeen=double.NegativeInfinity;
    private float incumbentValue;private TargetChoiceTier incumbentTier;private int incumbentRank,protectedRank,lastRank,incumbentBand;
    // P2 N5_TARGET_SIGHT_HOLD: at most the native reveal duration (0.25 s), the team-sight-memory age cap.
    public const double MaximumSightGapHoldSeconds=.25;
    public TargetChoicePolicy(TargetChoiceProfile profile)
    {
        if(!double.IsFinite(profile.PromotionHoldSeconds)||profile.PromotionHoldSeconds<.5||profile.PromotionHoldSeconds>1||
            !double.IsFinite(profile.MaximumAge)||profile.MaximumAge<=0||profile.MaximumAge>.25||
            !double.IsFinite(profile.DwellSeconds)||profile.DwellSeconds<0||profile.DwellSeconds>.5||
            !float.IsFinite(profile.SwitchMargin)||profile.SwitchMargin<0||
            !double.IsFinite(profile.FinisherHorizon)||profile.FinisherHorizon<=0||profile.FinisherHorizon>.25||
            !float.IsFinite(profile.KillInProgressBonus)||profile.KillInProgressBonus<0||profile.KillInProgressBonus>2||
            !double.IsFinite(profile.SightGapHoldSeconds)||profile.SightGapHoldSeconds<0||profile.SightGapHoldSeconds>MaximumSightGapHoldSeconds)
            throw new ArgumentException("Invalid target-choice profile");
        p=profile;
    }
    private bool Fresh<T>(Fact<T> fact,TargetChoiceObservation f,out T value,bool exact=false)
    {
        value=default!;
        if(fact.State is not(KnowledgeState.Known or KnowledgeState.Estimated)||!fact.Value.HasValue||exact&&fact.State!=KnowledgeState.Known)return false;
        var v=fact.Evidence.Validity;double age=f.Envelope.Issued.Simulation.Value-v.Captured.Simulation.Value;
        if(!double.IsFinite(age)||age<0||age>p.MaximumAge||v.Captured.Tick.Value>f.Envelope.Issued.Tick.Value||v.ExpiresAfterTick.Value<f.Envelope.Issued.Tick.Value||fact.Evidence.Evidence.Observation!=f.Envelope.Observation)return false;
        if(fact.AbsoluteError.HasValue&&(!double.IsFinite(fact.AbsoluteError.Value)||fact.AbsoluteError.Value<0||exact&&fact.AbsoluteError.Value!=0))return false;
        value=fact.Value.Value;return true;
    }
    private static bool Bounded<T>(Fact<T> fact)=>fact.State==KnowledgeState.Known||fact.State==KnowledgeState.Estimated&&fact.AbsoluteError.HasValue;
    private static double Error<T>(Fact<T> fact)=>fact.AbsoluteError.HasValue?fact.AbsoluteError.Value:0;
    public TargetChoiceDecision Choose(TargetChoiceObservation f)
    {
        TargetChoiceDecision None(string reason)=>new(p.Enabled,new(FocusMode.NoTarget,default,f.Envelope.Observation,OwnedValues<EntityRef>.Empty),FireDisposition.None,default,0,reason);
        if(!p.Enabled)return None("Disabled_NoReplacement");
        double now=f.Envelope.Issued.Simulation.Value;
        if(!begun||owner!=f.Envelope.Actor||now<last){owner=f.Envelope.Actor;begun=true;incumbent=null;}
        last=now;
        if(!double.IsFinite(now)||f.Envelope.ExpiresAfterTick.Value<f.Envelope.Issued.Tick.Value||!Fresh(f.CombatAllowed,f,out bool combat,true)||!combat)
        {incumbent=null;incumbentSeen=double.NegativeInfinity;return None("CombatNotPermitted");}
        bool ready=Fresh(f.WeaponReady,f,out bool canFire,true)&&canFire;
        var ranked=new List<(EntityRef Id,TargetChoiceTier Tier,float Value,int Rank,int Band)>();var ids=new HashSet<EntityRef>();bool incumbentGone=false;
        foreach(var c in f.Candidates.AsSpan())
        {
            if(!ids.Add(c.Entity)){incumbent=null;return None("AmbiguousDuplicateIdentity");}
            // P2: a hold is only for a sight gap. A current fact that the incumbent is dead or not an enemy ends it.
            if(c.Entity==incumbent&&(Fresh(c.Alive,f,out bool liveNow,true)&&!liveNow||Fresh(c.Enemy,f,out bool enemyNow,true)&&!enemyNow))incumbentGone=true;
            if(c.Entity.Match!=owner.Match||c.Entity.Id.Value==0||!Fresh(c.Admitted,f,out bool admitted,true)||!admitted||
                !Fresh(c.Enemy,f,out bool enemy,true)||!enemy||!Fresh(c.Alive,f,out bool alive,true)||!alive||
                !Fresh(c.InRange,f,out bool range,true)||!range||!Fresh(c.Kind,f,out var kind,true)||
                !(kind is EntityKind.Hero or EntityKind.Trooper||p.PriorityOrder&&kind is EntityKind.Neutral or EntityKind.SoulOrb or EntityKind.Guardian or EntityKind.Walker or EntityKind.OtherStructure or EntityKind.OtherObjective)||
                p.PriorityOrder&&c.PriorityBand is not(>0)||
                !Fresh(c.OrdinaryValue,f,out float value)||!float.IsFinite(value))continue;
            var tier=TargetChoiceTier.Ordinary;
            if(p.SharedKillValue&&kind is EntityKind.Hero or EntityKind.Trooper||p.SharedKillValue&&p.PriorityOrder&&kind==EntityKind.Neutral)
            {
                // P1: one number for heroes and troopers; the Wave/Threat tiers and the kill-progress bonus are replaced
                // (threat and seen health are terms inside the value). The Finisher tier below is unchanged.
                if(c.KillValue is not{} kv||!Fresh(kv,f,out float shared)||!float.IsFinite(shared)||shared<0)continue;
                value=shared;
            }
            else if(kind==EntityKind.Trooper&&Bounded(c.WaveValue)&&Fresh(c.WaveValue,f,out var wave)&&float.IsFinite(wave.Value)&&wave.Value-Error(c.WaveValue)>0)
            {tier=TargetChoiceTier.Wave;value=Math.Clamp(wave.Value-(float)Error(c.WaveValue),0,1);}
            if(!p.SharedKillValue&&Bounded(c.DamageToUs)&&Fresh(c.DamageToUs,f,out var threat)&&float.IsFinite(threat.Value)&&threat.Value-Error(c.DamageToUs)>0)
            {tier=TargetChoiceTier.Threat;value=(float)Math.Clamp((threat.Value-Error(c.DamageToUs))/100,0,1);}
            if(kind==EntityKind.Hero&&ready&&Bounded(c.EffectiveHpUpper)&&Bounded(c.EffectiveDpsLower)&&Bounded(c.AttackLatency)&&Bounded(c.OpportunityWindow)&&Fresh(c.EffectiveHpUpper,f,out var hp)&&Fresh(c.EffectiveDpsLower,f,out var dps)&&
                Fresh(c.AttackLatency,f,out var delay)&&Fresh(c.OpportunityWindow,f,out var window))
            {
                double upper=hp.Value+Error(c.EffectiveHpUpper),lower=dps.Value-Error(c.EffectiveDpsLower),latency=delay.Value+Error(c.AttackLatency),contact=window.Value-Error(c.OpportunityWindow);
                double ttk=latency+upper/lower;
                if(double.IsFinite(upper)&&upper>0&&double.IsFinite(lower)&&lower>0&&double.IsFinite(latency)&&latency>=0&&
                    double.IsFinite(contact)&&contact>0&&contact<=p.FinisherHorizon&&double.IsFinite(ttk)&&ttk<contact)
                {tier=TargetChoiceTier.ProjectedHeroFinisher;value=(float)(1/(1+ttk));}
            }
            // Elimination preference: finish the trooper we are already damaging (within its tier).
            if(!p.SharedKillValue&&p.KillInProgressBonus>0&&kind==EntityKind.Trooper&&c.KillProgress is{} killProgress&&Fresh(killProgress,f,out var progress)&&float.IsFinite(progress.Value)&&progress.Value>0)
                value+=p.KillInProgressBonus*Math.Clamp(progress.Value,0,1);
            int band=p.PriorityOrder?c.PriorityBand!.Value:0;
            ranked.Add((c.Entity,tier,value,ChooserPriority.Rank((PriorityBand)band,tier),band));
        }
        // P2: the incumbent dropped out of this revision (not admitted / not in range) without a current fact that it is
        // gone. Keep it for at most SightGapHoldSeconds from when it was LAST ranked (seen, in range); a hold never
        // refreshes that time. A fresh candidate worth more than the held value plus the switch margin still wins.
        if(p.SightGapHoldSeconds>0&&incumbent is{} held&&!incumbentGone&&ranked.FindIndex(x=>x.Id==held)<0&&now-incumbentSeen<=p.SightGapHoldSeconds)
        {
            var challenger=ranked.Count==0?((EntityRef Id,TargetChoiceTier Tier,float Value,int Rank,int Band)?)null:ranked.OrderByDescending(x=>x.Rank).ThenByDescending(x=>x.Value).First();
            if(challenger is not{} ch||ch.Rank<incumbentRank||ch.Rank==incumbentRank&&ch.Value-incumbentValue<=p.SwitchMargin)
            {
                lastRank=incumbentRank;
                return new(true,new(FocusMode.ExplicitTarget,new(true,held),f.Envelope.Observation,OwnedValues<EntityRef>.Empty),
                    FireDisposition.None,incumbentTier,incumbentValue,"HeldThroughSightGap_LastSeenInRange"){PriorityBand=incumbentBand};
            }
        }
        if(ranked.Count==0){incumbent=null;incumbentSeen=double.NegativeInfinity;return None(p.PriorityOrder?"NoEligibleInRangeCandidate":"NoEligibleInRangeHeroOrTrooper");}
        var best=ranked.OrderByDescending(x=>x.Rank).ThenByDescending(x=>x.Value).ThenBy(x=>x.Id.Id.Value).ThenBy(x=>x.Id.Generation.Value).First();
        var old=ranked.FindIndex(x=>x.Id==incumbent);
        if(old>=0&&ranked[old].Id!=best.Id&&ranked[old].Rank==best.Rank&&
            (now-adopted<p.DwellSeconds||best.Value-ranked[old].Value<=p.SwitchMargin))best=ranked[old];
        // Protect only focus continuity; return CURRENT tier/value, never retained evidence.
        // A fresh finisher can supersede this memory; eligibility was checked above.
        if(old>=0&&ranked[old].Rank<protectedRank&&now<promotionUntil&&best.Rank<=protectedRank&&best.Tier!=TargetChoiceTier.ProjectedHeroFinisher&&best.Band==ranked[old].Band)
            best=ranked[old];
        if(incumbent!=best.Id)
        {incumbent=best.Id;adopted=now;protectedRank=best.Rank;promotionUntil=now+p.PromotionHoldSeconds;}
        else if(best.Rank>lastRank)
        {protectedRank=best.Rank;promotionUntil=now+p.PromotionHoldSeconds;}
        lastRank=best.Rank;incumbentSeen=now;incumbentValue=best.Value;incumbentTier=best.Tier;incumbentRank=best.Rank;incumbentBand=best.Band;
        return new(true,new(FocusMode.ExplicitTarget,new(true,best.Id),f.Envelope.Observation,OwnedValues<EntityRef>.Empty),
            ready?FireDisposition.Request:FireDisposition.None,best.Tier,best.Value,"UtilityNamedFocus_NotKillOrFireProof"){PriorityBand=best.Band};
    }
}
