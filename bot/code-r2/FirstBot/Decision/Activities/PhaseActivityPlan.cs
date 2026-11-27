using Bot.Contracts;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
namespace MetaBot.Decision.Activities;
public sealed record PhaseActivityPlan(PhaseOption Option,ActivityKind Kind,PositionChoice Point,uint Focus,bool Fire,float Score,string Reason,int CandidateId=0)
{ public PositionEstimate FacingPoint {get;init;}
  // Stable decision subject (camp index + 1) for anti-oscillation identity; 0 = option-level identity.
  public long StableSubject {get;init;} }
public sealed class PhaseContentActivity(ActivityKind kind,LeashExecutionPort port):LeashingActivity(port)
{public override ActivityKind Kind=>kind;}
public static class PhasePlanDelivery
{
    public static LeashTargetChoice Choose(LeashScene scene,PhaseActivityPlan plan)
    {
        if(plan.Focus==0)return default;
        foreach(ref readonly var t in scene.Targets)
            if(t.Handle==plan.Focus&&t.Alive&&t.AdmittedTick==scene.Tick&&t.Position.HasValue)
                return new(true,t,plan.Score,false,EligibleTargets:1);
        return default;
    }
}
