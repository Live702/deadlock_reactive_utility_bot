// Exact selector from507f842; header/name adapted only.
using System.Numerics;
using MetaBot.Decision.Parameters;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
namespace MetaBot.Decision.Activities;
public static class PinnedLegacyTargetSelection
{
    public static LeashTargetChoice Choose(LeashScene scene,ActivityKind activity)
    {
        if(activity==ActivityKind.RetreatHeal||scene.TargetUtility is not{} profile)return default;
        Span<Consideration> terms=stackalloc Consideration[2];Span<PhysicalCost> costs=stackalloc PhysicalCost[4];Span<UtilityTerm> trace=stackalloc UtilityTerm[7];
        LeashTargetChoice best=default;float? runner=null;uint runnerTarget=0;int eligible=0;
        foreach(ref readonly var target in scene.Targets)
        {
            if(!target.Alive||target.Class==LeashTargetClass.None||target.AdmittedTick!=scene.Tick||!target.Position.HasValue)continue;
            if(activity==ActivityKind.PressureStructure&&target.Class!=LeashTargetClass.Tower)continue;
            float bias=target.Class switch {LeashTargetClass.Minion=>scene.TargetWeights.Minion,LeashTargetClass.Tower=>scene.TargetWeights.Tower,_=>scene.TargetWeights.Hero};
            Estimate outcome=default;
            if(target.Health.TryValue(out float hp)&&scene.WeaponDamage.TryValue(out float shot)&&shot>0)
                outcome=Estimate.From(1/(1+MathF.Max(0,hp/shot-1)*profile.HealthCurveScale),SourceId.Assessment,age:MathF.Max(target.Health.Age,scene.WeaponDamage.Age),estimated:true);
            terms[0]=new(outcome,target.Class==LeashTargetClass.Minion?scene.TargetWeights.LastHit:profile.OtherOutcomeWeight,profile.Epsilon,profile.Policy,profile.UnknownOutcome,profile.UnknownOutcome,profile.UnknownOutcome);
            terms[1]=new(target.Class==LeashTargetClass.Hero?scene.Aggression:Estimate.From(1,SourceId.Assessment),profile.AggressionWeight,profile.Epsilon,profile.Policy,profile.UnknownAggression,profile.UnknownAggression,profile.UnknownAggression);
            Estimate damage=target.EngageDamage.HasValue?target.EngageDamage:scene.Threat;
            Estimate towerExposure=Estimate.From(0,SourceId.Assessment);
            if(target.Class==LeashTargetClass.Tower)
                towerExposure=target.FriendlyTankProbability.TryValue(out float tank)?Estimate.From(profile.TowerDps*profile.EngageHorizon*(1-Math.Clamp(tank,0,1)),SourceId.DeveloperPrior,estimated:true):default;
            costs[0]=new(damage,profile.DamageWeight,profile.Policy,profile.UnknownDamage,profile.UnknownDamage,profile.UnknownDamage);
            costs[1]=new(towerExposure,profile.TowerExposureWeight,profile.Policy,profile.UnknownDamage,profile.UnknownDamage,profile.UnknownDamage);
            costs[2]=new(target.Class==LeashTargetClass.Hero?target.RelativeTtk:Estimate.From(0,SourceId.Assessment),profile.RelativeTtkWeight,profile.Policy,profile.UnknownTtk,profile.UnknownTtk,profile.UnknownTtk);
            var distance=scene.Self.HasValue?Estimate.From(Vector3.Distance(scene.Self.Value,target.Position.Value),SourceId.Assessment,age:MathF.Max(scene.Self.Age,target.Position.Age)):default;
            costs[3]=new(distance,scene.TargetWeights.DistancePenalty,profile.Policy,0,0,0);
            var score=UtilityScoring.Score(terms,costs,bias,new(activity,target.Handle,0),null,default,trace:trace);
            if(!score.TryValue(out float value))continue;
            UtilityTerm first=default,second=default,third=default;bool usedPrior=false;
            foreach(ref readonly var t in trace){usedPrior|=t.UsedPrior;if(MathF.Abs(t.Contribution)>=MathF.Abs(first.Contribution)){third=second;second=first;first=t;}else if(MathF.Abs(t.Contribution)>=MathF.Abs(second.Contribution)){third=second;second=t;}else if(MathF.Abs(t.Contribution)>=MathF.Abs(third.Contribution))third=t;}
            // MAX over targets within each class and then classes is the same S0 argmax; no count bonus.
            eligible++;
            // NoOverride has utility0 and wins ties. Null means leave Valve's enemy free.
            if(value>best.Score||best.HasTarget&&value==best.Score&&target.Handle<best.Target.Handle)
            {runner=best.Score;runnerTarget=best.HasTarget?best.Target.Handle:0;best=new(true,target,value,usedPrior,first,second,third);}
            else if(!runner.HasValue||value>runner||value==runner&&target.Handle<runnerTarget){runner=value;runnerTarget=target.Handle;}
        }
        return best with {RunnerUpTarget=runnerTarget,RunnerUpScore=runner,EligibleTargets=eligible};
    }
}
