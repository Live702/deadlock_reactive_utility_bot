namespace Bot.Utility;

// N5_ONE_VALUE_UNIT (n2 ruling 21:14 on n4 F1-F6; USER one-formula rule 18:45). One value unit for farm, push and
// rotation candidates: souls (or soul-equivalent structure damage) per second of commitment,
//   V = W x souls / (1 + allied heroes already on it, excluding this bot) / (T_travel + T_clear).
// W is CALIBRATED so that today's own-wave value is unchanged: about 14 at T_travel 0, T_clear 15 s, no ally
// (condition 1). W cancels between waves; it matters only against other units (fights, Walker defence).
public static class OneValueUnitPolicy
{
    // ONE table of soul priors (condition 2). All are DISCLOSED developer priors until n8's 6880 VData decode
    // lands; none is a measured game constant.
    public static class Priors
    {
        // Disclosed prior with derivation (n2 A3): troopers per wave (prior 4) x trooper value (n8 6880: 100 + 2 per
        // minute; ~100 early) x expected pickup share (prior 0.5: half paid instantly, half as an orb we may not
        // secure). Spawn cadence is not decoded.
        public const float WaveSouls=200f;
        public const float ClearSeconds=15f;        // = Roaming catchableEstimateSeconds (existing prior)
        public const float StructureSouls=300f;     // FALLBACK only, for an unknown structure role (disclosed prior)
        // n8 21:18, 6880 generic_data m_ObjectiveParams (sourced): Guardian 1375, Walker 3675, base guardian 1000,
        // shrine 2000. Paid instantly; the near-player / team split (m_NearPlayerSplitPct 25) is Unknown.
        public static float StructureSoulsFor(string? role)=>role switch{"guardian"=>1375f,"walker"=>3675f,"barrack"=>1000f,"shrine"=>2000f,_=>StructureSouls};
        // n8 21:18 (CHECKED against run 99): each of n heroes within 2165 u of a dying trooper gets this share.
        public const float ShareRadiusUnits=2165f;
        public static readonly float[] HeroShare=[1f,.54f,.36f,.25f,.20f,.16f];
        // A2: the commitment time (travel + action) is floored at 1 s so a near-zero engagement cannot blow up V.
        public const float MinimumCommitSeconds=1f;
        public const float StructureHealth=3000f;   // lane structure HP when not admitted (prior)
        public const float OwnWaveValueToday=14f;   // run 101 CatchOwnWave median winner score (n4 21:13 audit)
        public const float SpeedUnitsPerSecond=280f; // = RoamingSpeedPrior (existing travel prior)
        // F-b (J14, n2 04:35). n8 2026.11.27-21.17 (6880 npc_units m_flGoldReward, sourced): weak neutral 43 souls,
        // +1.08% per minute (m_flGoldRewardBonusPercentPerMinute), instant payout. Our catalogue camps are weak.
        public const float WeakNeutralSouls=43f,NeutralGrowthPerMinute=.0108f;
        // DISCLOSED developer prior: seconds to clear a weak camp when its members are not yet seen (approach).
        public const float CampClearSecondsPrior=6f;
    }
    public const float W=Priors.OwnWaveValueToday*Priors.ClearSeconds/Priors.WaveSouls; // 1.05 score units per soul-second

    public static float Value(float souls,float travelSeconds,float actionSeconds,int alliesOnIt=0)
    {
        if(!float.IsFinite(souls)||souls<=0||!float.IsFinite(travelSeconds)||travelSeconds<0||!float.IsFinite(actionSeconds)||actionSeconds<=0)return 0;
        return W*souls*Share(alliesOnIt)/MathF.Max(Priors.MinimumCommitSeconds,travelSeconds+actionSeconds);
    }
    // A1: native share for n = allies already on it + this bot; 6+ heroes get the last entry.
    public static float Share(int alliesOnIt)=>Priors.HeroShare[Math.Clamp(Math.Max(0,alliesOnIt),0,Priors.HeroShare.Length-1)];
    public static float Wave(float travelSeconds,int alliesOnIt)=>Value(Priors.WaveSouls,travelSeconds,Priors.ClearSeconds,alliesOnIt);
    // F-b: a weak camp in the same unit. Souls = live members x 43 x growth; clear = seen member HP / our DPS, else the prior.
    public static float CampSouls(int members,double? clockSeconds)
        =>members<=0?0:members*Priors.WeakNeutralSouls*(1+Priors.NeutralGrowthPerMinute*(float)Math.Max(0,(clockSeconds is{} c&&double.IsFinite(c)?c:0)/60));
    public static float Camp(int members,double? clockSeconds,float travelSeconds,float? seenHealth,float ourDps,int alliesOnIt=0)
        =>CampFromSouls(CampSouls(members,clockSeconds),travelSeconds,seenHealth,ourDps,alliesOnIt);
    // R1: the same value from a camp's souls (authored per-slot m_flGoldReward x growth for jungle camps).
    public static float CampFromSouls(float souls,float travelSeconds,float? seenHealth,float ourDps,int alliesOnIt=0)
    {
        float clear=seenHealth is{} h&&float.IsFinite(h)&&h>0&&float.IsFinite(ourDps)&&ourDps>0?h/ourDps:Priors.CampClearSecondsPrior;
        return Value(souls,travelSeconds,clear,alliesOnIt);
    }
    // F1/F3 for the legacy own-wave (LanePresence) option: its score embeds today's ~14 own-wave value, so the
    // shared unit enters as the difference from that anchor (0 when alone, at the wave).
    public static float OwnWaveAdjustment(float travelSeconds,int alliesOnIt)=>Wave(travelSeconds,alliesOnIt)-Priors.OwnWaveValueToday;
    // Split push: the enemy wave it clears plus the soul-equivalent of the structure damage done in the clear time.
    public static float SplitPush(float travelSeconds,float ourDpsOnStructure,float? structureHealth,string? role=null,float? clearSeconds=null)
    {
        float clear=clearSeconds is{} cs&&float.IsFinite(cs)&&cs>0?MathF.Min(cs,Priors.ClearSeconds):Priors.ClearSeconds;
        float hp=structureHealth is{} h&&float.IsFinite(h)&&h>0?h:Priors.StructureHealth;
        float damageShare=float.IsFinite(ourDpsOnStructure)&&ourDpsOnStructure>0?Math.Clamp(ourDpsOnStructure*clear/hp,0,1):0;
        return Value(Priors.WaveSouls+Priors.StructureSoulsFor(role)*damageShare,travelSeconds,clear);
    }
    // F7 (n2 23:12): own-lane tower pressure while OUR wave tanks the tower = the same split-push value, the clear time
    // capped at the tank time (n6's TankWindow), DPS counted only when it can land (the stand inside FireAdmitted).
    public static float OwnLaneTowerPressure(float travelSeconds,float landedDps,float? towerHealth,string? role,float tankSeconds)
        =>float.IsFinite(tankSeconds)&&tankSeconds>0?SplitPush(travelSeconds,landedDps,towerHealth,role,tankSeconds):0;
}
