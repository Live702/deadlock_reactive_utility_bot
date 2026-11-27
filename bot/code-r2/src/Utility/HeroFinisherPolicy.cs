using Bot.Contracts;
namespace Bot.Utility;

public sealed record HeroFinisherProfile(bool Enabled=false,float MaximumHealthFraction=.25f,double MaximumContactSeconds=.25);
// Shares the actual aggregate/current-DPS/kill/10%-exit rules. No Perception/SDK dependency.
public sealed class HeroFinisherPolicy
{
    private readonly HeroFinisherProfile p;private readonly TowerTradePolicy trade;
    public HeroFinisherPolicy(HeroFinisherProfile profile,TowerTradeProfile? tradeProfile=null)
    {
        if(!float.IsFinite(profile.MaximumHealthFraction)||profile.MaximumHealthFraction<=0||profile.MaximumHealthFraction>1||
            !double.IsFinite(profile.MaximumContactSeconds)||profile.MaximumContactSeconds<=0||profile.MaximumContactSeconds>.25)throw new ArgumentException("Invalid finisher profile");
        p=profile;trade=new((tradeProfile??new()) with{Enabled=profile.Enabled});
    }
    private static bool Fresh<T>(Fact<T>? fact,TowerTradeObservation f,out T value,bool exact=false)
    {
        value=default!;if(fact is null||fact.State is not(KnowledgeState.Known or KnowledgeState.Estimated)||!fact.Value.HasValue||exact&&fact.State!=KnowledgeState.Known)return false;
        var v=fact.Evidence.Validity;double age=f.Envelope.Issued.Simulation.Value-v.Captured.Simulation.Value;
        if(!double.IsFinite(age)||age<0||age>.25||v.Captured.Tick.Value>f.Envelope.Issued.Tick.Value||v.ExpiresAfterTick.Value<f.Envelope.Issued.Tick.Value)return false;
        if(fact.AbsoluteError.HasValue&&(!double.IsFinite(fact.AbsoluteError.Value)||fact.AbsoluteError.Value<0||exact&&fact.AbsoluteError.Value!=0))return false;
        value=fact.Value.Value;return true;
    }
    public TowerTradeDecision Choose(TowerTradeObservation frame)
    {
        TowerTradeDecision No(string why)=>new(p.Enabled,default,0,0,0,0,0,0,0,0,null,false,false,why);
        if(!p.Enabled)return No("HeroFinisherDisabled");
        trade.Observe(frame);var best=No("NoSupportedHeroFinisher");
        foreach(var t in frame.Targets.AsSpan())
        {
            if(!Fresh(t.Kind,frame,out var kind)||kind!=EntityKind.Hero||!Fresh(t.Health,frame,out var hp,true)||!Fresh(t.TargetMaximumHealth,frame,out var max,true)||
                !float.IsFinite(hp.Value)||!float.IsFinite(max.Value)||hp.Value<=0||max.Value<=0||hp.Value>max.Value||hp.Value/max.Value>p.MaximumHealthFraction)continue;
            if(!Fresh(t.InWeaponRange,frame,out bool inside,true)||!inside||!Fresh(t.ApproachTime,frame,out var approach,true)||approach.Value!=0||
                !Fresh(t.TargetAvailableFor,frame,out var contact)||!double.IsFinite(contact.Value)||contact.Value<=0||contact.Value>p.MaximumContactSeconds)continue;
            if(!Fresh(t.DefenderDps,frame,out var defender)||!float.IsFinite(defender.Value)||defender.Value<0)continue;
            if(!Fresh(t.AttackLatency,frame,out var delay)||!double.IsFinite(delay.Value)||delay.Value<0)continue;
            // Unknown damage efficiency never falls back to an optimistic shot prior.
            if(t.EffectiveDpsLower is null||t.DamageModelConfidence is null)continue;
            var d=trade.Assess(frame,t);
            if(!d.Target.HasValue||!d.KillProjected||!d.DiveAuthorized)continue;
            if(!best.Target.HasValue||d.Score>best.Score||d.Score==best.Score&&d.Target.Value.Id.Value<best.Target.Value.Id.Value)best=d;
        }
        return best;
    }
}
