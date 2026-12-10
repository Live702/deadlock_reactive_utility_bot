using Bot.Contracts;
using MetaBot.Decision.Activities;
public static class HeroFinisherCompatibility
{
    public static bool Apply(LeashScene scene,bool enabled,TowerTradeDecision decision,uint packedTarget,double now,double contactSeconds,MetaBot.Decision.Estimate currentPoseScore)
    {
        if(!enabled)return false;
        bool allowed=currentPoseScore.TryValue(out _)&&double.IsFinite(now)&&double.IsFinite(contactSeconds)&&contactSeconds>0&&contactSeconds<=.25&&decision.Target.HasValue&&decision.KillProjected&&decision.DiveAuthorized&&packedTarget!=0&&scene.Self.HasValue;
        scene.HeroFinisherOverrideEnabled=allowed;scene.HeroFinisherTarget=allowed?packedTarget:0;scene.HeroFinisherRank=allowed?decision.Score:0;
        scene.Time=now;scene.HeroFinisherExpiresAt=allowed?now+contactSeconds:now;
        if(allowed)scene.LanePoint=scene.LanePoint with{HasChoice=true,Point=scene.Self,Score=currentPoseScore,HoldOnly=true};
        return allowed;
    }
    // Compose the already-qualified hero policy result into the shared focus
    // decision. Ordinary target ranking remains the fallback for every refusal.
    public static TargetChoiceDecision PromoteCommonFocus(LeashScene scene,TargetChoiceObservation observation,
        TargetChoiceDecision fallback,TowerTradeDecision finisher)
    {
        double now=observation.Envelope.Issued.Simulation.Value;
        if(!scene.HeroFinisherOverrideEnabled||!double.IsFinite(now)||scene.Time!=now||now>scene.HeroFinisherExpiresAt||
            !finisher.Target.HasValue||!finisher.KillProjected||!finisher.DiveAuthorized||
            finisher.TimeToKill is not{} ttk||!float.IsFinite(ttk)||ttk<0||ttk>=scene.HeroFinisherExpiresAt-now)return fallback;
        bool Current<T>(Fact<T> fact,out T value)
        {
            value=default!;var valid=fact.Evidence.Validity;
            if(fact.State!=KnowledgeState.Known||!fact.Value.HasValue||valid.Captured.Tick!=observation.Envelope.Issued.Tick||
                valid.Captured.Simulation!=observation.Envelope.Issued.Simulation||valid.ExpiresAfterTick.Value<observation.Envelope.Issued.Tick.Value||
                fact.Evidence.Evidence.Observation!=observation.Envelope.Observation)return false;
            value=fact.Value.Value;return true;
        }
        if(!Current(observation.CombatAllowed,out bool combat)||!combat||!Current(observation.WeaponReady,out bool ready)||!ready)return fallback;
        foreach(var candidate in observation.Candidates.AsSpan())
        {
            if(candidate.Entity.Id.Value!=scene.HeroFinisherTarget||candidate.Entity.Match!=observation.Envelope.Actor.Match||
                !Current(candidate.Kind,out var kind)||kind!=EntityKind.Hero||!Current(candidate.Admitted,out bool admitted)||!admitted||
                !Current(candidate.Enemy,out bool enemy)||!enemy||!Current(candidate.Alive,out bool alive)||!alive||
                !Current(candidate.InRange,out bool range)||!range)continue;
            return new(true,new(FocusMode.ExplicitTarget,new(true,candidate.Entity),observation.Envelope.Observation,OwnedValues<EntityRef>.Empty),
                FireDisposition.Request,TargetChoiceTier.ProjectedHeroFinisher,1/(1+ttk),"QualifiedHeroFinisherPolicy_NotShotOrKillProof");
        }
        return fallback;
    }
    public static uint Expire(LeashScene scene,double now)
    {
        scene.Time=now;
        if(!scene.HeroFinisherOverrideEnabled||double.IsFinite(now)&&now<=scene.HeroFinisherExpiresAt)return 0;
        uint previous=scene.HeroFinisherTarget;scene.HeroFinisherOverrideEnabled=false;scene.HeroFinisherTarget=0;scene.HeroFinisherRank=0;
        return previous;
    }
}
