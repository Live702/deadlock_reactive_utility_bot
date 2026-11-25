namespace MetaBot.Model;
public sealed record GuardianStatus(uint Handle,int Team,int Lane,bool Alive,string Source);
public sealed record ProactiveOpportunity(uint Target,string Kind,float Utility,float ArrivalSeconds,string Source);
public sealed record ProactiveExitDecision(bool Exit,string Reason,int Standing,int KnownLanes,ProactiveOpportunity? Opportunity,
    float Threshold=.65f,int LastStanding=1,float MaximumArrival=12,string Authority="developer defaults; last-standing1 is n2 reading pending USER; attractiveness .65 and ETA12 pending USER/SME");
public static class ProactiveExit
{
    public const float Threshold=.65f,MaximumArrival=12;
    public const int LastStanding=1;
    public static ProactiveExitDecision Evaluate(int team,int lane,IReadOnlyList<GuardianStatus> guardians,ProactiveOpportunity? opportunity,int lastStanding=LastStanding)
    {
        var own=guardians.Where(g=>g.Team==team).ToArray();
        int known=own.Select(g=>g.Lane).Where(l=>l is 1 or 4 or 6).Distinct().Count();
        int standing=own.Where(g=>g.Alive).Select(g=>g.Lane).Distinct().Count();
        bool both=own.Any(g=>g.Lane==lane && g.Alive) && guardians.Any(g=>g.Team!=team && g.Lane==lane && g.Alive);
        string reason=known!=3?"own guardian catalogue incomplete":!both?"both local guardians must survive for proactive-exit case":
            standing>lastStanding?"own guardian not among last standing":opportunity==null?"no admitted attractive opportunity elsewhere":
            !float.IsFinite(opportunity.Utility) || opportunity.Utility<Threshold?"opportunity below developer attractiveness threshold":
            !float.IsFinite(opportunity.ArrivalSeconds) || opportunity.ArrivalSeconds>MaximumArrival?"opportunity too far by developer estimate":"last-standing guardian plus admitted attractive opportunity elsewhere";
        bool exit=lastStanding is >=1 and <=3 && known==3 && both && standing<=lastStanding && opportunity!=null && !string.IsNullOrWhiteSpace(opportunity.Source) && opportunity.Kind is "NeutralUnit" or "EnemyHero" && float.IsFinite(opportunity.Utility) && opportunity.Utility>=Threshold &&
            float.IsFinite(opportunity.ArrivalSeconds) && opportunity.ArrivalSeconds>=0 && opportunity.ArrivalSeconds<=MaximumArrival;
        return new(exit,reason,standing,known,opportunity,LastStanding:lastStanding);
    }
}
