namespace Bot.Utility;

// FAB ROAMING tuning (n1 assignment 2026.11.27; USER roaming rules root 2026.11.25-00.28, rule 6).
// Run 92: ROAMING was 0.9% of decisions. The own-wave LanePresence winner was about 16 while the roaming bases
// were OtherWave 11, JoinFight 9, Gank 8 and SplitPush 7, so a perfect rotation could never win; Gank and
// SplitPush were almost never generated. All numbers are developer defaults, not USER thresholds.
public static class RoamingTuningPolicy
{
    // USER rule 6: "around the 15m mark, roaming becomes highly more attractive". Linear ramp 12:00 -> 18:00.
    public const double RampStartSeconds=720,RampEndSeconds=1080,Rule6UnlockSeconds=900;
    public const float MaximumBasisScale=1.5f,MaximumLanePresenceDiscount=3f;
    public static float Ramp(double? clock)
        =>clock is{} c&&double.IsFinite(c)?(float)Math.Clamp((c-RampStartSeconds)/(RampEndSeconds-RampStartSeconds),0,1):0;
    // Rotation options only; Walker defence, camps, runes, buying and sinners keep their bases.
    public static bool Rotation(Bot.Contracts.RoamingOptionKind kind)
        =>kind is Bot.Contracts.RoamingOptionKind.OtherWave or Bot.Contracts.RoamingOptionKind.Gank
            or Bot.Contracts.RoamingOptionKind.JoinFight or Bot.Contracts.RoamingOptionKind.SplitPush;
    public static float BasisScale(bool enabled,Bot.Contracts.RoamingOptionKind kind,double? clock)
        =>enabled&&Rotation(kind)?1+(MaximumBasisScale-1)*Ramp(clock):1;
    // Guardians lose value relative to farm (rule 6): an UNCONTESTED own lane is worth less later. A contested
    // own lane (an enemy on our wave or structure) keeps full value; F's defence floor is separate and untouched.
    public static float LanePresenceDiscount(bool enabled,double? clock,bool ownLaneContested)
        =>enabled&&!ownLaneContested?MaximumLanePresenceDiscount*Ramp(clock):0;
    // Proposed for n1/USER ruling (sub-flag): from 15:00 the rotation OPTIONS unlock even while the phase is
    // still LANING. Rule 6 is recorded as a score ramp, not a gate; without this a run like 92 (Guardians alive
    // to 37:00) cannot show a rotation at all.
    public static bool Rule6OptionUnlock(bool enabled,double? clock)=>enabled&&clock is{} c&&double.IsFinite(c)&&c>=Rule6UnlockSeconds;

    // Rules 2 and 5 need positive safety facts the producer never set (only false/null). Within our OWN Walker's
    // admitted frame, no admitted enemy trooper within 30 m and no admitted enemy hero within the advance radius
    // counts as true. Null when the Walker itself is not admitted this frame (no coverage, no claim).
    public static bool? WalkerQuiet(bool walkerAdmitted,bool enemyFound)=>walkerAdmitted?!enemyFound:null;

    // Gank: no ally needs to be there already (that is JoinFight). The enemy must be weaker than us by visible
    // health, or its lane must hold at least as many of our heroes (counting us on arrival) as theirs.
    public static bool GankEligible(float? enemyHealthFraction,float ownHealthFraction,int alliesNearEnemy,int enemiesNearEnemy)
    {
        bool weaker=enemyHealthFraction is{} e&&float.IsFinite(e)&&float.IsFinite(ownHealthFraction)&&e<ownHealthFraction;
        return weaker||alliesNearEnemy+1>enemiesNearEnemy&&enemiesNearEnemy>=1;
    }
    // Split push from public geometry: our wave is inside the enemy tower's range, with no enemy trooper near
    // the wave (it is tanking the tower unopposed) and no enemy hero admitted near it.
    public static bool SplitPushEligible(bool waveInsideTowerRange,bool enemyTrooperNearWave,bool enemyHeroNearWave)
        =>waveInsideTowerRange&&!enemyTrooperNearWave&&!enemyHeroNearWave;
}
