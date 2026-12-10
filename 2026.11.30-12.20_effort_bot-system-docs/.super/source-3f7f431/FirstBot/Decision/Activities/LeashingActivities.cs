using System.Numerics;
using System.Text.Json;
using MetaBot.Decision.Parameters;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
namespace MetaBot.Decision.Activities;
public enum LeashTargetClass : byte { None, Minion, Tower, Hero, Objective }
public readonly record struct LeashTarget(uint Handle,LeashTargetClass Class,PositionEstimate Position,Estimate Health,int AdmittedTick,bool InPrimaryRange,Estimate FriendlyTankProbability,bool Alive=false,Estimate EngageDamage=default,Estimate RelativeTtk=default);
public readonly record struct TargetWeights(float Minion,float Tower,float Hero,float LastHit,float DistancePenalty);
public readonly record struct LeashTargetChoice(bool HasTarget,LeashTarget Target,float Score,bool UsedPrior,UtilityTerm Top1=default,UtilityTerm Top2=default,UtilityTerm Top3=default,uint RunnerUpTarget=0,float? RunnerUpScore=null,int EligibleTargets=0);
public readonly record struct LeashCommand(uint Actor,int Tick,ulong Epoch,PositionEstimate Stand,PositionEstimate Face,uint Target,LeashTargetClass TargetClass,bool MoveRequested,bool FireRequested,bool HoldOnly);
public sealed class LeashScene(int targetCapacity=64)
{
    private readonly LeashTarget[] targets=new LeashTarget[targetCapacity];private int count;
    public uint Actor;public int Tick;public bool Alive;
    public bool UtilityFocusEnabled,UtilityFireRequested,UtilityAllActivities;public uint UtilityFocus;public long UtilityFocusExpires;public float UtilityFocusValue;
    public PositionEstimate Self;public Estimate Health,MaximumHealth,WeaponDamage,Aggression,Threat;
    public PositionChoice LanePoint,TowerPoint,RetreatPoint;
    public PhaseActivityPlan? PhasePlan;
    public TargetWeights TargetWeights;
    public TargetUtilityProfile? TargetUtility;
    public double Time,HeroFinisherExpiresAt;public bool HeroFinisherOverrideEnabled;public uint HeroFinisherTarget;public float HeroFinisherRank;
    public bool PressureOverrideEnabled;public uint PressureOverrideTarget;public float PressureOverrideRank;
    public ReadOnlySpan<LeashTarget> Targets=>targets.AsSpan(0,count);
    public bool SetTargets(ReadOnlySpan<LeashTarget> admitted)
    {if(admitted.Length>targets.Length){count=0;return false;}admitted.CopyTo(targets);count=admitted.Length;return true;}
}
public sealed record TargetUtilityProfile(float Epsilon,float HealthCurveScale,float OtherOutcomeWeight,float AggressionWeight,float DamageWeight,float RelativeTtkWeight,
    float UnknownOutcome,float UnknownAggression,float UnknownDamage,float UnknownTtk,float TowerExposureWeight,float TowerDps,float EngageHorizon,UncertainPolicy Policy)
{
    public static TargetUtilityProfile Read(JsonElement element)=>JsonSerializer.Deserialize<TargetUtilityProfile>(element.GetRawText(),new JsonSerializerOptions{PropertyNameCaseInsensitive=true})??throw new InvalidDataException("Missing target utility profile");
}
public static class LeashTargetSelection
{
    public static LeashTargetChoice Choose(LeashScene scene,ActivityKind activity)
    {
        if(activity==ActivityKind.RetreatHeal||scene.TargetUtility is not{} profile)return default;
        if(activity==ActivityKind.LanePresence&&scene.HeroFinisherOverrideEnabled)
        {
            if(!double.IsFinite(scene.Time)||scene.Time>scene.HeroFinisherExpiresAt)return default;
            foreach(ref readonly var t in scene.Targets)
                if(t.Handle==scene.HeroFinisherTarget&&t.Class==LeashTargetClass.Hero&&t.Alive&&t.AdmittedTick==scene.Tick&&t.InPrimaryRange&&t.Position.HasValue)
                    return new(true,t,scene.HeroFinisherRank,false,EligibleTargets:1);
            return default;
        }
        if(activity==ActivityKind.PressureStructure&&scene.PressureOverrideEnabled)
        {
            foreach(ref readonly var t in scene.Targets)
                if(t.Handle==scene.PressureOverrideTarget&&t.Class==LeashTargetClass.Tower&&t.Alive&&t.AdmittedTick==scene.Tick&&t.Position.HasValue)
                    return new(true,t,scene.PressureOverrideRank,false,EligibleTargets:1);
            return default;
        }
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
public sealed class LeashExecutionPort(LeashScene scene,ReadOnlySpan<LinearParameterModel> parameterModels)
{
    public LeashScene Scene {get;}=scene;
    public ParameterState Parameters {get;}=new();
    private readonly LinearParameterModel[] models=parameterModels.ToArray();
    private readonly ParameterSeed[] seeds=new ParameterSeed[parameterModels.Length];
    public LeashCommand Command {get;private set;}
    public Estimate OverBudgetCost {get;private set;}
    public LeashTargetChoice TargetChoice {get;private set;}
    private ParameterInputs Inputs()=>new(Scene.Threat,Estimate.Divide(Scene.Health,Scene.MaximumHealth),Scene.Health);
    public void Enter(in ActivityContext context)
    {
        var inputs=Inputs();for(int i=0;i<models.Length;i++)seeds[i]=new(models[i].Spec,models[i].Evaluate(in inputs));
        if(!Parameters.Enter(context.Epoch,context.Actor,context.Time,seeds))throw new InvalidOperationException("Invalid leash parameter profile");
        Command=default;OverBudgetCost=default;
    }
    public ActivityOutcome Tick(ActivityKind activity,in ActivityContext context)
    {
        Command=default;TargetChoice=default; // Per-frame requests never survive a Deferred return.
        if(Scene.Actor!=context.Actor||!Scene.Alive)return new(OutcomeKind.Invalidated);
        if(Scene.Tick!=context.Tick)return new(OutcomeKind.Deferred);
        var inputs=Inputs();foreach(ref readonly var model in models.AsSpan())if(model.Spec.Timing==ParamTiming.Live)Parameters.UpdateLive(model.Spec.Id,model.Evaluate(in inputs),context.Time);
        if(Parameters.TryRead((ushort)LeashParameterId.Aggression,context.Time,out var aggression))Scene.Aggression=aggression.Value;
        if(Parameters.TryRead((ushort)LeashParameterId.DamageBudget,context.Time,out var budget))OverBudgetCost=activity==ActivityKind.PressureStructure?budget.OverrunCost:Estimate.From(0,SourceId.Assessment);
        var phase=Scene.PhasePlan is{} active&&active.Kind==activity?active:null;
        var point=phase?.Point??(activity switch {ActivityKind.PressureStructure=>Scene.TowerPoint,ActivityKind.RetreatHeal=>Scene.RetreatPoint,_=>Scene.LanePoint});
        TargetChoice=phase is not null?PhasePlanDelivery.Choose(Scene,phase):Scene.UtilityFocusEnabled?UtilityTargetDelivery.Choose(Scene,activity):LeashTargetSelection.Choose(Scene,activity);
        var face=TargetChoice.HasTarget?TargetChoice.Target.Position:phase?.FacingPoint.HasValue==true?phase.FacingPoint:point.Point;
        if(activity==ActivityKind.RetreatHeal&&Scene.Self.HasValue)
        {
            float nearest=float.PositiveInfinity;
            foreach(ref readonly var threat in Scene.Targets)if(threat.AdmittedTick==context.Tick&&threat.Position.HasValue&&threat.Class is LeashTargetClass.Hero or LeashTargetClass.Minion)
            {float d=Vector3.DistanceSquared(Scene.Self.Value,threat.Position.Value);if(d<nearest){nearest=d;face=threat.Position;}}
        }
        bool holding=point.HoldOnly||!point.HasChoice;
        Command=new(context.Actor,context.Tick,context.Epoch,holding?Scene.Self:point.Point,face,TargetChoice.HasTarget?TargetChoice.Target.Handle:0,TargetChoice.Target.Class,
            !holding&&point.Point.HasValue&&context.Granted.HasFlag(Channel.Move),TargetChoice.HasTarget&&TargetChoice.Target.InPrimaryRange&&(phase is not null?phase.Fire:!Scene.UtilityFocusEnabled||Scene.UtilityFireRequested)&&context.Granted.HasFlag(Channel.Fire),holding);
        // FireRequested is intent only. Current-frame admission + native LOS/readiness is enforced by composition.
        return new(OutcomeKind.Running);
    }
    public Estimate Viability()=>Scene.Alive?Estimate.Divide(Scene.Health,Scene.MaximumHealth):Estimate.From(0,SourceId.Assessment);
    public void Exit(ulong epoch){if(Command.Epoch==epoch)Command=default;}
}
public abstract class LeashingActivity(LeashExecutionPort port):IActivity
{
    public abstract ActivityKind Kind {get;}
    public Channel Channels=>Kind==ActivityKind.RetreatHeal?Channel.Move|Channel.Look:Channel.Move|Channel.Look|Channel.Fire;
    public void Enter(in ActivityContext context)=>port.Enter(in context);
    public ActivityOutcome Tick(in ActivityContext context)=>port.Tick(Kind,in context);
    public Estimate Viability(in ActivityContext context)=>port.Viability();
    public void Exit(in ActivityContext context,ExitReason reason)=>port.Exit(context.Epoch);
}
public sealed class LanePresence(LeashExecutionPort port):LeashingActivity(port){public override ActivityKind Kind=>ActivityKind.LanePresence;}
public sealed class PressureStructure(LeashExecutionPort port):LeashingActivity(port){public override ActivityKind Kind=>ActivityKind.PressureStructure;}
public sealed class RetreatHeal(LeashExecutionPort port):LeashingActivity(port){public override ActivityKind Kind=>ActivityKind.RetreatHeal;}
public static class LeashingScope
{
    public static bool Generated(ActivityKind kind)=>kind is ActivityKind.LanePresence or ActivityKind.PressureStructure or ActivityKind.RetreatHeal;
    public static string Exclusion(ActivityKind kind)=>Generated(kind)?"enabled":"out of USER-confirmed leashing slice scope";
}
