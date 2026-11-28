namespace Bot.Utility;

// N5_DANGER_REAL_THREAT (n2 GO 20:21; n4 audit 20:20). One rule for every danger term: danger = the shared
// activity ThreatWeight x the fraction of current HP expected to be lost over the next N seconds, from admitted
// facts (capped at the whole HP). N = the profile's incomingMemorySeconds (3 s); unknown exposure = the shared
// UnknownThreatFraction per second. Safety rails (n2): RetreatHeal stays strong at or below the 30% retreat floor;
// true emergencies (OscillationGuard.EmergencyExempt: Walker windup, or hot-stove at <= 30% HP or time-to-death
// under 2 s) keep their override; a structure that is hitting us keeps its full DPS in the threat.
public static class DangerRealThreatPolicy
{
    public static float Threat(float weight,float lossFractionPerSecond,float horizonSeconds)
        =>!float.IsFinite(weight)||weight<=0||!float.IsFinite(lossFractionPerSecond)||lossFractionPerSecond<=0||!float.IsFinite(horizonSeconds)||horizonSeconds<=0
            ?0:weight*MathF.Min(1,lossFractionPerSecond*horizonSeconds);
    public static float Rate(float? damagePerSecond,float health,float unknownFraction)
        =>!float.IsFinite(health)||health<=0?0:damagePerSecond is{} d&&float.IsFinite(d)&&d>=0?d/health:float.IsFinite(unknownFraction)&&unknownFraction>0?unknownFraction:0;

    // (i) The safe-area test no longer deletes the lane candidate. When it is not Safe, the lane stand pays the
    // shared danger term: its admitted exposure, and at least the unknown-exposure prior, because "not Safe" means
    // strong or unseen enemies the damage field may not contain.
    public static float LaneStandDanger(bool safe,float weight,float? laneDamagePerSecond,float health,float horizonSeconds,float unknownFraction)
    {
        if(safe)return 0;
        float known=laneDamagePerSecond is{} d&&float.IsFinite(d)&&d>=0&&float.IsFinite(health)&&health>0?d/health:0;
        return Threat(weight,MathF.Max(known,float.IsFinite(unknownFraction)&&unknownFraction>0?unknownFraction:0),horizonSeconds);
    }

    // (iii) Escape's value = health bonus + threat avoided; the stand's position utility is NOT credited, except at
    // or below the retreat floor (rail 1), where RetreatHeal keeps its full reviewed score.
    public static bool KeepsRetreatPositionUtility(float? healthFraction)
        =>healthFraction is not{} hp||!float.IsFinite(hp)||hp<=SustainedRetreatPolicy.HealthFloor;

    // StructureIncomingBonus (was incomingRetreatWeight 2000 x decay): the structure's DPS on us over N s / HP,
    // with the same memory decay. A structure that hit us counts at its full DPS (targeting us: rail 3).
    public static float StructureIncoming(float rawBonus,float incomingRetreatWeight,float structureDps,float weight,float health,float horizonSeconds)
    {
        if(!float.IsFinite(rawBonus)||rawBonus<=0||!float.IsFinite(incomingRetreatWeight)||incomingRetreatWeight<=0)return 0;
        float decay=Math.Clamp(rawBonus/incomingRetreatWeight,0,1);
        return decay*Threat(weight,float.IsFinite(health)&&health>0?structureDps/health:0,horizonSeconds);
    }

    // A4 (n2 21:23): expected DPS of an admitted enemy structure at a stand inside its range, by the plan's own rule:
    // DPS prior (shrines 0) x 0 when our wave tanks it, x 1 when it targets us, else the 0.5 untanked prior.
    public static float StructureDps(bool targetAdmitted,bool? tankedByFriendly,bool? targetsSelf,string? role,float dpsPrior)
    {
        if(role=="shrine"||!float.IsFinite(dpsPrior)||dpsPrior<=0)return 0;
        float p=targetAdmitted&&tankedByFriendly==true?0:targetAdmitted&&targetsSelf==true?1:.5f;
        return dpsPrior*p;
    }
    // Hot-stove retreat term (was a flat 100000 while active): kept inside a true emergency (rail 2); outside it,
    // the measured damage fraction per second over N s.
    public static float HotStove(bool active,bool emergency,float overrideWeight,float damageFractionPerSecond,float weight,float horizonSeconds)
        =>!active?0:emergency?overrideWeight:Threat(weight,damageFractionPerSecond,horizonSeconds);
}
