using Bot.Contracts;
namespace Bot.Utility;
public static class EndingFinishPolicy
{
    // Developer utility values, never native shield/phase/kill facts.
    public const float ShrineReadyBonus=10,PatronReadyBonus=8,ShrineApproachBonus=3,PatronApproachBonus=1,KillConfirmationBonus=4,KillWindowSeconds=3;
    public static EndingCandidate Evaluate(bool enabled,EndingSituation self,EndingTuningObjective target)
    {
        var c=EndingTuningPolicy.Evaluate(true,self,target);
        if(!enabled||!c.Available||c.Kind==EndingObjectiveKind.MidBoss)return c;
        float bonus=c.RequestFire?c.Kind switch
        {EndingObjectiveKind.Shrine=>ShrineReadyBonus,EndingObjectiveKind.Patron or EndingObjectiveKind.PatronPit=>PatronReadyBonus,_=>0}
        :!target.Objective.Transitioning&&target.Objective.Damageable!=false?c.Kind switch
        {EndingObjectiveKind.Shrine=>ShrineApproachBonus,EndingObjectiveKind.Patron or EndingObjectiveKind.PatronPit=>PatronApproachBonus,_=>0}:0;
        bool kill=c.RequestFire&&target.Objective.Health is{} hp&&float.IsFinite(hp)&&hp>0&&float.IsFinite(self.Dps)&&self.Dps>0&&hp/self.Dps<=KillWindowSeconds;
        return c with{Score=c.Score+bonus+(kill?KillConfirmationBonus:0),Reason=c.RequestFire
            ?kill?"CurrentQualifiedEndingKillWindow":"CurrentQualifiedEndingFire"
            :"EndingApproach;"+ReadinessBlocker(self,target)};
    }
    public static string ReadinessBlocker(EndingSituation self,EndingTuningObjective target)
    {
        var o=target.Objective;
        if(o.Alive!=true)return "TargetNotKnownAlive";
        if(!o.SeenNow)return "OwnSightMissing";
        if(o.Damageable!=true)return o.Damageable==false?"KnownShieldOrInactive":"DamageabilityUnknown";
        if(o.Transitioning)return "NativeTransition";
        float x=o.Position.X-self.Self.X,y=o.Position.Y-self.Self.Y,z=o.Position.Z-self.Self.Z;
        if(!float.IsFinite(x+y+z)||MathF.Sqrt(x*x+y*y+z*z)>self.WeaponRange)return "OutsidePrimaryRange";
        if(o.Kind is EndingObjectiveKind.PatronPit or EndingObjectiveKind.MidBoss&&o.OwnPitEligible!=true)return "OwnPitNotQualified";
        if(o.Kind==EndingObjectiveKind.MidBoss&&o.MidBossDamageWindow!=true)return "MidBossWindowNotOpen";
        if(o.Kind==EndingObjectiveKind.BaseGuardian&&target.GroundedFriendlyWaveTanking!=true)return "FriendlyGroundedWaveTankNotObserved";
        return "Qualified";
    }
}
