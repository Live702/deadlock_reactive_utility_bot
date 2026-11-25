namespace MetaBot.Model;
public sealed record GuardianDeath(uint Handle,int Team,int Lane,float Time,string Evidence);
public sealed class HeroPhase
{
    public string Phase {get;private set;}="laning";
    public string NextAction {get;private set;}="hold assigned wave";
    public string ExitKind {get;private set;}="none";
    public uint? OpportunityTarget {get;private set;}
    public string? OpportunityKind {get;private set;}
    public GuardianDeath? Cause {get;private set;}
    public bool ObserveProactive(ProactiveExitDecision decision)
    {
        if(Phase!="laning" || !decision.Exit || decision.Opportunity==null) return false;
        Phase="roaming";ExitKind="proactive last-standing guardian";OpportunityTarget=decision.Opportunity.Target;OpportunityKind=decision.Opportunity.Kind;
        NextAction="rotate to admitted opportunity elsewhere";return true;
    }
    public bool Observe(GuardianDeath death,int team,int assignedLane)
    {
        if(Phase!="laning" || death.Team is not (2 or 3) || death.Lane!=assignedLane || string.IsNullOrWhiteSpace(death.Evidence)) return false;
        Phase="roaming";ExitKind=death.Team==team?"own guardian loss":"enemy guardian loss";Cause=death;
        NextAction=death.Team==team?"rotate to admitted farm inside front":"hold with wave; push implied by wave advance";
        return true;
    }
}
