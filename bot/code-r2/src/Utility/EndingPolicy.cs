using Bot.Contracts;

namespace Bot.Utility;

public static class EndingPolicy
{
    // Developer score priors, not native mechanics or a compulsory stage ordering.
    public const float MidBossValue=3.5f, BaseValue=7.5f;

    public static EndingCandidate Evaluate(in EndingSituation self, in EndingObjective target)
    {
        if(!self.Unlocked || self.Team is not (2 or 3) || !Finite(self.Self)
            || !target.PositionKnown || !Finite(target.Position) || target.Entity.Id.Value==0 || target.Entity.Match!=self.Envelope.Actor.Match
            || target.Alive==false || target.Team==self.Team
            || target.Kind!=EndingObjectiveKind.MidBoss && target.Team is not (2 or 3)
            || !float.IsFinite(self.Health) || self.Health<=0
            || !float.IsFinite(self.MaximumHealth) || self.MaximumHealth<=0
            || !float.IsFinite(self.WeaponRange) || self.WeaponRange<=0
            || !float.IsFinite(self.Dps) || self.Dps<=0)
            return default;

        float distance=Distance(self.Self,target.Position);
        bool pitReady=target.Kind is not(EndingObjectiveKind.PatronPit or EndingObjectiveKind.MidBoss) || target.OwnPitEligible==true;
        bool windowReady=target.Kind!=EndingObjectiveKind.MidBoss || target.MidBossDamageWindow==true;
        bool attack=target.SeenNow && target.Alive==true && target.Damageable==true
            && !target.Transitioning && pitReady && windowReady && distance<=self.WeaponRange;
        var action=target.Transitioning?EndingAction.ObserveTransition:attack?EndingAction.Attack:EndingAction.Approach;
        bool prior=self.ExpectedIncomingDamage is not {} incoming || !float.IsFinite(incoming) || incoming<0;
        float danger=prior ? .15f : Math.Max(0,self.ExpectedIncomingDamage!.Value)/Math.Max(1,self.Health);
        float healthCost=3*MathF.Pow(1-Math.Clamp(self.Health/self.MaximumHealth,0,1),2);
        float travelCost=distance/6000;
        float support=Math.Clamp(self.NearbyAllies,0,3)*.2f;
        float value=(target.Kind==EndingObjectiveKind.MidBoss?MidBossValue:BaseValue)
            +support-travelCost-danger*4-healthCost;
        if(target.Damageable==false)value-=2; // Known shield keeps other supported objectives competitive.
        if(target.Transitioning)value-=3; // A native transition is not an attack opportunity.
        if(target.Kind is EndingObjectiveKind.PatronPit or EndingObjectiveKind.MidBoss&&!pitReady)value-=.25f;
        if(!windowReady)value-=1; // Approach can wake the native boss; never shoot through its idle shield.
        string reason=target.Transitioning?"native transition: observe/reposition"
            :attack?"admitted damageable objective in primary range"
            :!windowReady?"approach pit; native Mid Boss damage window not open"
            :target.Damageable!=true?"approach; damageability unknown or shielded"
            :!pitReady?"approach pit; own pit eligibility not established"
            :"approach admitted/public objective; current attack not qualified";
        return new(true,target.Kind,action,target.Entity,target.Position,
            attack?new(true,target.Entity):default,attack,value,reason,prior,travelCost,danger*4,healthCost);
    }

    public static EndingCandidate Best(in EndingSituation self, ReadOnlySpan<EndingObjective> targets, bool midBoss)
    {
        EndingCandidate best=default;
        foreach(ref readonly var target in targets)
        {
            if((target.Kind==EndingObjectiveKind.MidBoss)!=midBoss)continue;
            var candidate=Evaluate(self,target);
            if(candidate.Available&&(!best.Available||candidate.Score>best.Score
                ||candidate.Score==best.Score&&candidate.Objective.Id.Value<best.Objective.Id.Value))best=candidate;
        }
        return best;
    }

    private static bool Finite(WorldPoint p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
    private static float Distance(WorldPoint a,WorldPoint b)
        =>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y)+(a.Z-b.Z)*(a.Z-b.Z));
}
