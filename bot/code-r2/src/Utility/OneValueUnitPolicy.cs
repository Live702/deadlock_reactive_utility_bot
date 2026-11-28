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
        public const float WaveSouls=200f;          // one lane trooper wave (developer prior)
        public const float ClearSeconds=15f;        // = Roaming catchableEstimateSeconds (existing prior)
        public const float StructureSouls=300f;     // soul-equivalent of a lane structure's objective value (prior)
        public const float StructureHealth=3000f;   // lane structure HP when not admitted (prior)
        public const float OwnWaveValueToday=14f;   // run 101 CatchOwnWave median winner score (n4 21:13 audit)
        public const float SpeedUnitsPerSecond=280f; // = RoamingSpeedPrior (existing travel prior)
    }
    public const float W=Priors.OwnWaveValueToday*Priors.ClearSeconds/Priors.WaveSouls; // 1.05 score units per soul-second

    public static float Value(float souls,float travelSeconds,float actionSeconds,int alliesOnIt=0)
    {
        if(!float.IsFinite(souls)||souls<=0||!float.IsFinite(travelSeconds)||travelSeconds<0||!float.IsFinite(actionSeconds)||actionSeconds<=0)return 0;
        return W*souls/(1+Math.Max(0,alliesOnIt))/(travelSeconds+actionSeconds);
    }
    public static float Wave(float travelSeconds,int alliesOnIt)=>Value(Priors.WaveSouls,travelSeconds,Priors.ClearSeconds,alliesOnIt);
    // F1/F3 for the legacy own-wave (LanePresence) option: its score embeds today's ~14 own-wave value, so the
    // shared unit enters as the difference from that anchor (0 when alone, at the wave).
    public static float OwnWaveAdjustment(float travelSeconds,int alliesOnIt)=>Wave(travelSeconds,alliesOnIt)-Priors.OwnWaveValueToday;
    // Split push: the enemy wave it clears plus the soul-equivalent of the structure damage done in the clear time.
    public static float SplitPush(float travelSeconds,float ourDpsOnStructure,float? structureHealth)
    {
        float hp=structureHealth is{} h&&float.IsFinite(h)&&h>0?h:Priors.StructureHealth;
        float damageShare=float.IsFinite(ourDpsOnStructure)&&ourDpsOnStructure>0?Math.Clamp(ourDpsOnStructure*Priors.ClearSeconds/hp,0,1):0;
        return Value(Priors.WaveSouls+Priors.StructureSouls*damageShare,travelSeconds,Priors.ClearSeconds);
    }
}
