using Bot.Contracts;
namespace Bot.Utility;

public static class EndingSupportPolicy
{
    // Existing ending support radius; finite developer score prior, not a forced rally.
    public const float Radius=1200,MaximumBonus=6;
    public static EndingSupportAssessment Assess(bool enabled,bool urgentEscape,EndingSituation self,
        EndingCandidate candidate,EndingObjective objective,ReadOnlySpan<EndingSupportAlly> allies)
    {
        if(!enabled)return new(0,0,null,null,"Disabled");
        if(!self.Unlocked||self.Team is not(2 or 3)||!candidate.Available||candidate.Action!=EndingAction.Approach||candidate.RequestFire||candidate.Focus.HasValue
            ||candidate.Kind is not(EndingObjectiveKind.Patron or EndingObjectiveKind.PatronPit or EndingObjectiveKind.Shrine)
            ||candidate.Objective!=objective.Entity||objective.Entity.Match!=self.Envelope.Actor.Match||!objective.PositionKnown
            ||objective.Alive==false||objective.Transitioning||objective.Damageable==false||objective.Team==self.Team
            ||!Finite(self.Self)||!Finite(objective.Position)||!float.IsFinite(candidate.Score))return new(0,0,null,null,"NoEligibleAdmittedApproach");
        if(!float.IsFinite(self.Health)||!float.IsFinite(self.MaximumHealth)||self.Health<=0||self.MaximumHealth<=0)
            return new(0,0,null,null,"HealthUnknown");
        float health=Math.Clamp(self.Health/self.MaximumHealth,0,1),distance=Distance(self.Self,objective.Position);
        if(!float.IsFinite(distance))return new(0,0,null,health,"DistanceUnknown");
        var counted=new HashSet<ulong>();
        foreach(ref readonly var ally in allies)
            if(ally.Entity.Id.Value!=0&&ally.Entity.Id.Value!=self.Envelope.Actor.Bot.Value&&ally.Entity.Generation.Value!=0
                &&ally.Entity.Match==self.Envelope.Actor.Match&&ally.Team==self.Team&&ally.Alive==true&&Finite(ally.Position)
                &&Distance(ally.Position,objective.Position)<=Radius)counted.Add(ally.Entity.Id.Value);
        int count=counted.Count;
        if(urgentEscape)return new(0,count,distance,health,"UrgentEscapeUnchanged");
        if(health<=SustainedRetreatPolicy.HealthFloor)return new(0,count,distance,health,"AtOrBelowRetreatFloor;RankingUnchanged");
        if(distance<=Radius)return new(0,count,distance,health,"AlreadyNearObjective;NoJoinBonus");
        if(count<2)return new(0,count,distance,health,"FewerThanTwoAdmittedAlliesAtObjective");
        float bonus=MaximumBonus*(health-SustainedRetreatPolicy.HealthFloor)/(1-SustainedRetreatPolicy.HealthFloor);
        return new(Math.Clamp(bonus,0,MaximumBonus),count,distance,health,"HealthyJoinToExistingAdmittedPush");
    }
    // The host calls this only after the unchanged staged route/structure/rail
    // checks. Potential rank cannot turn a failed route into a registered offer.
    public static EndingCandidate ApplyToPrepared(EndingCandidate candidate,EndingSupportAssessment support,bool prepared)
        =>prepared&&candidate.Available&&candidate.Action==EndingAction.Approach&&!candidate.RequestFire
            &&!candidate.Focus.HasValue&&float.IsFinite(support.Bonus)&&support.Bonus>0&&support.Bonus<=MaximumBonus
            ?candidate with{Score=candidate.Score+support.Bonus}:candidate;
    private static bool Finite(WorldPoint p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
    private static float Distance(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y)+(a.Z-b.Z)*(a.Z-b.Z));
}
