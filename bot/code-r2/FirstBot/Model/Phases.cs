namespace MetaBot.Model;
public sealed record GuardianDeath(uint Handle,int Team,int Lane,float Time,string Evidence);
public sealed class HeroPhase
{
    public string Phase {get;private set;}="laning";
    public string NextAction {get;private set;}="hold assigned wave";
    public GuardianDeath? Cause {get;private set;}
    public bool Observe(GuardianDeath death,int team,int assignedLane)
    {
        if(Phase!="laning" || death.Team is not (2 or 3) || death.Lane!=assignedLane || string.IsNullOrWhiteSpace(death.Evidence)) return false;
        Phase="roaming";Cause=death;
        NextAction=death.Team==team?"rotate to admitted farm inside front":"push with wave toward walker; stop at unsafe pressure";
        return true;
    }
}
