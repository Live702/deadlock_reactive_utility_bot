using System.Numerics;
using MetaBot.Decision.Parameters;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
namespace MetaBot.Decision.Activities;
public enum LeashTargetClass : byte { None, Minion, Tower, Hero }
public readonly record struct LeashTarget(uint Handle,LeashTargetClass Class,PositionEstimate Position,Estimate Health,int AdmittedTick,bool InPrimaryRange,Estimate FriendlyTankProbability,bool Alive=false);
public readonly record struct TargetWeights(float Minion,float Tower,float Hero,float LastHit,float DistancePenalty);
public readonly record struct LeashTargetChoice(bool HasTarget,LeashTarget Target,float Score,bool UsedPrior);
public readonly record struct LeashCommand(ulong Epoch,PositionEstimate Stand,PositionEstimate Face,uint Target,LeashTargetClass TargetClass,bool MoveRequested,bool FireRequested,bool HoldOnly);
public sealed class LeashScene(int targetCapacity=64)
{
    private readonly LeashTarget[] targets=new LeashTarget[targetCapacity];private int count;
    public uint Actor;public int Tick;public bool Alive;
    public PositionEstimate Self;public Estimate Health,MaximumHealth,WeaponDamage,Aggression,Threat;
    public PositionChoice LanePoint,TowerPoint,RetreatPoint;
    public TargetWeights TargetWeights;
    public ReadOnlySpan<LeashTarget> Targets=>targets.AsSpan(0,count);
    public bool SetTargets(ReadOnlySpan<LeashTarget> admitted)
    {if(admitted.Length>targets.Length)return false;admitted.CopyTo(targets);count=admitted.Length;return true;}
}
public static class LeashTargetSelection
{
    public static LeashTargetChoice Choose(LeashScene scene,ActivityKind activity)
    {
        if(activity==ActivityKind.RetreatHeal)return default;
        LeashTargetChoice best=default;
        foreach(ref readonly var target in scene.Targets)
        {
            if(!target.Alive||target.Class==LeashTargetClass.None||target.AdmittedTick!=scene.Tick||!target.Position.HasValue)continue;
            if(activity==ActivityKind.PressureStructure&&target.Class!=LeashTargetClass.Tower)continue;
            float value=target.Class switch {LeashTargetClass.Minion=>scene.TargetWeights.Minion,LeashTargetClass.Tower=>scene.TargetWeights.Tower,_=>scene.TargetWeights.Hero};
            bool prior=false;
            if(target.Class==LeashTargetClass.Minion)
            {
                if(target.Health.TryValue(out float hp)&&scene.WeaponDamage.TryValue(out float shot)&&shot>0)
                    value+=scene.TargetWeights.LastHit/(1+MathF.Max(0,hp-shot)/shot);
                else prior=true; // No fabricated last-hit receipt or HP; missing health is labelled.
            }
            if(target.Class==LeashTargetClass.Hero)
            {if(scene.Aggression.TryValue(out float aggression))value*=aggression;else prior=true;}
            if(target.Class==LeashTargetClass.Tower)
            {if(target.FriendlyTankProbability.TryValue(out float tank))value*=.25f+.75f*Math.Clamp(tank,0,1);else prior=true;}
            if(scene.Self.HasValue)value-=Vector3.Distance(scene.Self.Value,target.Position.Value)*scene.TargetWeights.DistancePenalty;
            if(!float.IsFinite(value))continue;
            // MAX over targets within each class and then classes is the same argmax; no count bonus.
            if(!best.HasTarget||value>best.Score||value==best.Score&&target.Handle<best.Target.Handle)best=new(true,target,value,prior);
        }
        return best;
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
        if(Scene.Actor!=context.Actor||!Scene.Alive)return new(OutcomeKind.Invalidated);
        if(Scene.Tick!=context.Tick)return new(OutcomeKind.Deferred);
        var inputs=Inputs();foreach(ref readonly var model in models.AsSpan())if(model.Spec.Timing==ParamTiming.Live)Parameters.UpdateLive(model.Spec.Id,model.Evaluate(in inputs),context.Time);
        if(Parameters.TryRead((ushort)LeashParameterId.Aggression,context.Time,out var aggression))Scene.Aggression=aggression.Value;
        if(Parameters.TryRead((ushort)LeashParameterId.DamageBudget,context.Time,out var budget))OverBudgetCost=activity==ActivityKind.PressureStructure?budget.OverrunCost:Estimate.From(0,SourceId.Assessment);
        var point=activity switch {ActivityKind.PressureStructure=>Scene.TowerPoint,ActivityKind.RetreatHeal=>Scene.RetreatPoint,_=>Scene.LanePoint};
        TargetChoice=LeashTargetSelection.Choose(Scene,activity);
        var face=TargetChoice.HasTarget?TargetChoice.Target.Position:point.Point;
        if(activity==ActivityKind.RetreatHeal&&Scene.Self.HasValue)
        {
            float nearest=float.PositiveInfinity;
            foreach(ref readonly var threat in Scene.Targets)if(threat.AdmittedTick==context.Tick&&threat.Position.HasValue&&threat.Class is LeashTargetClass.Hero or LeashTargetClass.Minion)
            {float d=Vector3.DistanceSquared(Scene.Self.Value,threat.Position.Value);if(d<nearest){nearest=d;face=threat.Position;}}
        }
        bool holding=point.HoldOnly||!point.HasChoice;
        Command=new(context.Epoch,holding?Scene.Self:point.Point,face,TargetChoice.HasTarget?TargetChoice.Target.Handle:0,TargetChoice.Target.Class,
            !holding&&point.Point.HasValue&&context.Granted.HasFlag(Channel.Move),TargetChoice.HasTarget&&TargetChoice.Target.InPrimaryRange&&context.Granted.HasFlag(Channel.Fire),holding);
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
