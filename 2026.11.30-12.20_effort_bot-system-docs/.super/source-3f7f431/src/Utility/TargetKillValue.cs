namespace Bot.Utility;

// P1 N5_TARGET_KILL_VALUE (n2 02:01 YES; USER one-formula rule). Hero and trooper target candidates are scored in
// the SAME value unit as every other option, which replaces the lexicographic Ordinary/Wave/Threat tiers:
//   V = W x P(kill within contact) x (souls + avoided-loss souls) / max(1, time-to-kill)
// souls:        hero = its kill bounty (OneValueEngagements.HeroBounty, the native 200->2200 ramp); trooper = the
//               wave prior split over its troopers.
// P(kill):      min(1, contact window / time-to-kill). A hero stays in contact for the existing engagement maximum
//               (3 s) at most; a trooper for the 15 s clear prior.
// time-to-kill: seen HP / our weapon DPS. An UNSEEN (or not admitted) HP never contributes: it counts as FULL health
//               (the F5 rule: unknown enemy HP = full), so a hero can only become cheaper to kill by being SEEN low.
// threat:       killing the unit that is damaging us removes that loss. avoided = our death cost (own bounty +
//               respawn x own soul income, the F5 death cost) x min(1, incoming DPS x contact / own HP). Same unit.
// None of the priors below is a measured game constant.
public readonly record struct TargetKillValueEstimate(float Value,float Souls,float ThreatSouls,float Health,bool HealthSeen,
    float TimeToKill,float KillProbability,float ContactSeconds,bool DpsPrior);

public static class TargetKillValue
{
    public static class Priors
    {
        public const float TroopersPerWave=4;                                             // developer prior
        public const float TrooperSouls=OneValueUnitPolicy.Priors.WaveSouls/TroopersPerWave; // 50
        public const float HeroHealth=LaningPlayPolicy.HeroHealthPrior;                  // 1000, when no maximum is seen
        public const float TrooperHealth=LaningPlayPolicy.TrooperHealthPrior;            // 200
        public const float HeroContactSeconds=(float)HeroEncounterCost.MaximumEngagementSeconds; // 3
        public const float TrooperContactSeconds=OneValueUnitPolicy.Priors.ClearSeconds;  // 15
        public const float OurDps=HeroEncounterCost.DpsPerEnemy;                          // 50, when our weapon DPS is unread
    }

    public static float KillProbability(float timeToKill,float contactSeconds)
    {
        if(!float.IsFinite(timeToKill)||!float.IsFinite(contactSeconds)||contactSeconds<=0)return 0;
        return timeToKill<=0?1:Math.Clamp(contactSeconds/timeToKill,0,1);
    }

    public static float OwnDeathCost(double? matchSeconds)
        =>OneValueEngagements.HeroBounty(matchSeconds)+OneValueEngagements.RespawnSeconds(matchSeconds)*OneValueEngagements.Priors.OwnSoulsPerSecond;

    // seenHealth: absolute HP from a CURRENT admitted sighting only (null = unseen/unknown -> full).
    // seenMaximum: the admitted maximum, else the prior.
    public static TargetKillValueEstimate Assess(bool hero,float? seenHealth,float? seenMaximum,float ourDps,double? matchSeconds,
        float incomingDps,float ownHealth)
    {
        float maximum=seenMaximum is{} m&&float.IsFinite(m)&&m>0?m:hero?Priors.HeroHealth:Priors.TrooperHealth;
        bool seen=seenHealth is{} h&&float.IsFinite(h)&&h>0;
        float health=seen?seenHealth!.Value:maximum;
        bool dpsPrior=!(float.IsFinite(ourDps)&&ourDps>0);
        float dps=dpsPrior?Priors.OurDps:ourDps;
        float ttk=health/dps;
        float contact=hero?Priors.HeroContactSeconds:Priors.TrooperContactSeconds;
        float p=KillProbability(ttk,contact);
        float souls=hero?OneValueEngagements.HeroBounty(matchSeconds):Priors.TrooperSouls;
        float threat=0;
        if(float.IsFinite(incomingDps)&&incomingDps>0&&float.IsFinite(ownHealth)&&ownHealth>0)
            threat=OwnDeathCost(matchSeconds)*MathF.Min(1,incomingDps*contact/ownHealth);
        float value=OneValueUnitPolicy.W*p*(souls+threat)/MathF.Max(1,ttk);
        return new(float.IsFinite(value)?value:0,souls,threat,health,seen,ttk,p,contact,dpsPrior);
    }
    // The same expression with travel in the denominator (the chase candidate): W x P x (souls + avoided) / max(1, travel + ttk).
    public static float WithTravel(in TargetKillValueEstimate e,float travelSeconds)
    {
        if(!float.IsFinite(travelSeconds)||travelSeconds<0)return 0;
        float v=OneValueUnitPolicy.W*e.KillProbability*(e.Souls+e.ThreatSouls)/MathF.Max(1,travelSeconds+e.TimeToKill);
        return float.IsFinite(v)?v:0;
    }
}
