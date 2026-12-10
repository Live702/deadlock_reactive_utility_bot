namespace Bot.Utility;

// N5_ONE_VALUE_UNIT F5 + F6 (n2 rulings 21:14 conditions 6-8, 21:16, 21:19; n4 split 21:21). Fights and Walker defence
// scored in the ONE value unit, OneValueUnitPolicy.Value (one W, no second calibration). Sources: n8 21:17
// 2026.11.27-21.17_research_soul-values-per-source-6880.md; every undecoded value is a disclosed prior in
// OneValueEngagements.Priors. Inputs are admitted facts only (legitimate-sight boundary, n8 18:57) or priors.
public readonly record struct FightValueEstimate(float Value,float Gain,float Loss,float Bounty,float Share,float WinProbability,float ActionSeconds,int Participants,float DeathCost=0,float DeathSouls=0,float RespawnSeconds=0);
public readonly record struct WalkerDefenceEstimate(float Value,float FallProbability,float TimeToFallSeconds,float Health,bool HealthPrior,int Defenders=0);
public static class OneValueEngagements
{
    public static class Priors
    {
        // Hero kill bounty (n8: min 200, max 2200 over 2400 s; the LINEAR ramp shape is read from names, not decoded
        // = disclosed prior). The bounty is not exposed to an observer, so it is a prior, not an admitted fact.
        public const float HeroBountyMinSouls=200,HeroBountyMaxSouls=2200,HeroBountyRampSeconds=2400;
        // Per-participant share by participant count (n8, sourced). Participants = this bot + allies on the target.
        public static readonly float[] HeroKillShares=[1.25f,.575f,.283f,.175f,.11f,.083f];
        // Walker objective souls (n8, sourced generic_data m_ObjectiveParams). Its team/near-player split
        // (m_NearPlayerSplitPct 25) is Unknown, so the whole value is used: it is what the team loses.
        public const float WalkerSouls=3675;
        // Undecoded developer priors.
        public const float WalkerHealthPrior=6000;     // Walker HP when not admitted
        public const float HeroStructureDps=HeroEncounterCost.DpsPerEnemy; // one enemy hero on a structure (the existing hero DPS prior)
        public const float TrooperStructureDps=15;     // one enemy trooper on a structure
        public const float DefendSeconds=OneValueUnitPolicy.Priors.ClearSeconds; // commitment once there (the 15 s clear prior)
        public const float UnknownEnemyHealthFraction=1; // an enemy whose HP is not admitted counts at full strength
        // n2 21:34 same-unit death cost. Respawn time: disclosed prior, linear 10 s -> 60 s over the bounty ramp (not decoded).
        public const float RespawnSecondsMin=10,RespawnSecondsMax=60;
        // The bot's own soul rate while alive: today's own-wave rate, WaveSouls / ClearSeconds (13.3 souls/s; disclosed prior).
        public const float OwnSoulsPerSecond=OneValueUnitPolicy.Priors.WaveSouls/OneValueUnitPolicy.Priors.ClearSeconds;
    }
    // n2 21:16 denominator floor: no engagement shorter than HeroEncounterCost's minimum (1 s).
    public const float MinimumActionSeconds=(float)HeroEncounterCost.MinimumEngagementSeconds;

    // F7 amend (n2 23:23): the tower-pressure loss in the SAME unit as its gain, as F5 does. P(death over the window) =
    // the real-threat expected damage at the stand from admitted enemies over the window / own HP (capped at 1); the cost =
    // Value(P(death) x (our bounty + respawn x own soul rate), travel, window). Tanked tower, no admitted hero: about 0.
    public static float DeathProbability(float expectedDamagePerSecond,float windowSeconds,float ownHealth)
        =>!float.IsFinite(expectedDamagePerSecond)||expectedDamagePerSecond<=0||!float.IsFinite(windowSeconds)||windowSeconds<=0||!float.IsFinite(ownHealth)||ownHealth<=0
            ?0:Math.Clamp(expectedDamagePerSecond*windowSeconds/ownHealth,0,1);
    public static float DeathCost(double? matchSeconds,float deathProbability,float travelSeconds,float windowSeconds)
    {
        if(!float.IsFinite(deathProbability)||deathProbability<=0)return 0;
        float deathSouls=HeroBounty(matchSeconds)+RespawnSeconds(matchSeconds)*Priors.OwnSoulsPerSecond;
        return OneValueUnitPolicy.Value(Math.Clamp(deathProbability,0,1)*deathSouls,MathF.Max(0,float.IsFinite(travelSeconds)?travelSeconds:0),windowSeconds);
    }
    public static float HeroBounty(double? matchSeconds)
    {
        float t=matchSeconds is{} s&&double.IsFinite(s)?(float)Math.Clamp(s,0,Priors.HeroBountyRampSeconds):0;
        return Priors.HeroBountyMinSouls+(Priors.HeroBountyMaxSouls-Priors.HeroBountyMinSouls)*t/Priors.HeroBountyRampSeconds;
    }
    public static float KillShare(int participants)=>Priors.HeroKillShares[Math.Clamp(participants,1,Priors.HeroKillShares.Length)-1];
    public static float RespawnSeconds(double? matchSeconds)
    {
        float t=matchSeconds is{} s&&double.IsFinite(s)?(float)Math.Clamp(s,0,Priors.HeroBountyRampSeconds):0;
        return Priors.RespawnSecondsMin+(Priors.RespawnSecondsMax-Priors.RespawnSecondsMin)*t/Priors.HeroBountyRampSeconds;
    }
    // P(win) from admitted health only: Lanchester square law on each side's summed HP fractions (aimed fire: strength
    // grows with the square of the force), unknown enemy HP = full. Even sides give .5; 2 v 1 at equal HP gives .8.
    public static float WinProbability(float ownHealthFraction,IReadOnlyList<float?> allyHealthFractions,IReadOnlyList<float?> enemyHealthFractions)
    {
        static float F(float? x,float unknown)=>x is{} v&&float.IsFinite(v)?Math.Clamp(v,0,1):unknown;
        float us=F(ownHealthFraction,0);foreach(var x in allyHealthFractions)us+=F(x,0);
        float them=0;foreach(var x in enemyHealthFractions)them+=F(x,Priors.UnknownEnemyHealthFraction);
        return us+them<=0?0:us*us/(us*us+them*them);
    }
    // F5: V = W x bounty x share x P(win) / (travel + engagement) minus the real-threat loss
    // (DangerRealThreatPolicy.Threat on the admitted incoming rate). Destination danger and health cost are applied
    // by the Offer pipeline, not here. Sharing is the native kill-share table, so alliesOnIt is 0 in Value().
    public static FightValueEstimate Fight(double? matchSeconds,int alliesOnTarget,float ownHealthFraction,IReadOnlyList<float?> allyHealthFractions,
        IReadOnlyList<float?> enemyHealthFractions,float travelSeconds,double? engagementSeconds,float incomingLossFractionPerSecond,float threatWeight,float horizonSeconds)
    {
        int participants=1+Math.Max(0,alliesOnTarget);
        float bounty=HeroBounty(matchSeconds),share=KillShare(participants),win=WinProbability(ownHealthFraction,allyHealthFractions,enemyHealthFractions);
        float action=engagementSeconds is{} e&&double.IsFinite(e)&&e>0?MathF.Max(MinimumActionSeconds,(float)e):(float)HeroEncounterCost.DefaultEngagementSeconds;
        float gain=OneValueUnitPolicy.Value(bounty*share*win,MathF.Max(0,float.IsFinite(travelSeconds)?travelSeconds:0),action);
        float loss=DangerRealThreatPolicy.Threat(threatWeight,incomingLossFractionPerSecond,horizonSeconds); // HP lost while fighting
        // n2 21:34: the death, in the same unit and over the same commitment: P(lose) x (our bounty + respawn x own soul rate).
        float respawn=RespawnSeconds(matchSeconds),deathSouls=bounty+respawn*Priors.OwnSoulsPerSecond;
        float death=OneValueUnitPolicy.Value((1-win)*deathSouls,MathF.Max(0,float.IsFinite(travelSeconds)?travelSeconds:0),action);
        return new(gain-loss-death,gain,loss,bounty,share,win,action,participants,death,deathSouls,respawn);
    }
    // Kill conversion (n2 08:37; run 120: 1 kill in 10 min). F5's death term treats LOSING the fight as DYING:
    // (1 - P(win)) x death souls over the (short) action window, so every fight scored negative (a full-HP 2v1 -14, a
    // 75-HP confirm -105) and no fight brought an enemy low. Dying needs both losing AND taking the damage:
    //   P(death) = clamp(expected incoming DPS x action / own HP) x (1 - P(win));
    //   the gain also needs the enemy to stay: x P1's KillProbability(time to kill, hero contact 3 s).
    public static float RealDeathFightValue(FightValueEstimate v,float incomingDps,float ownHealth,float travelSeconds,double? matchSeconds)
    {
        float pDeath=DeathProbability(incomingDps,v.ActionSeconds,ownHealth)*Math.Clamp(1-v.WinProbability,0,1);
        // The kill also needs the enemy to stay: P1's shared kill value (TargetKillValue) uses the same hero contact
        // window (3 s) over the time to kill. A healthy hero disengages long before a 10 s kill.
        float stays=TargetKillValue.KillProbability(v.ActionSeconds,TargetKillValue.Priors.HeroContactSeconds);
        return v.Gain*stays-v.Loss-DeathCost(matchSeconds,pDeath,MathF.Max(0,float.IsFinite(travelSeconds)?travelSeconds:0),v.ActionSeconds);
    }
    // F6: V = W x WalkerSouls x P(it falls without us) / (travel + defend), shared among allies already defending.
    // P(falls) = the share of its time-to-fall that passes before we could arrive and finish defending.
    public static WalkerDefenceEstimate Walker(float? walkerHealth,int enemyHeroesNear,int enemyTroopersNear,float travelSeconds,int alliesDefending)
    {
        bool prior=walkerHealth is not{} h||!float.IsFinite(h)||h<=0;float health=prior?Priors.WalkerHealthPrior:walkerHealth!.Value;
        float dps=Math.Max(0,enemyHeroesNear)*Priors.HeroStructureDps+Math.Max(0,enemyTroopersNear)*Priors.TrooperStructureDps;
        float travel=MathF.Max(0,float.IsFinite(travelSeconds)?travelSeconds:0);
        if(dps<=0)return new(0,0,float.PositiveInfinity,health,prior,alliesDefending);
        float fall=health/dps,p=Math.Clamp((travel+Priors.DefendSeconds)/fall,0,1);
        return new(OneValueUnitPolicy.Value(Priors.WalkerSouls*p,travel,Priors.DefendSeconds,alliesDefending),p,fall,health,prior,alliesDefending);
    }
}
