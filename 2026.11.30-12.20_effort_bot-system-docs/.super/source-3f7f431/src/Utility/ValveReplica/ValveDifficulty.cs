namespace Bot.Utility.ValveReplica;
// RVAs (6882, n8): CBotDifficultyDefinition constructor 0x73c1c0, serializer 0x751ef0; difficulty record at bot +0x4b98.
// N5_VALVE_REPLICA (USER 12:52 ruling). Re-implemented from n8's written descriptions only; no decompiled code copied.
// Source: bot_difficulty.vdata (6882, _scratch/n8-6882-vdata) and n8 2026.11.28-02.50 (loader offsets, consumers).
// A null field is UNKNOWN: not authored and its constructor default was not found. Never substitute a guess.
public enum ValveDifficultyLevel { Easy=1, Medium=2, Hard=3, Guided=5 }
public sealed record ValveDifficulty(
    ValveDifficultyLevel Level,
    float? UseAbilityCooldown, int SpendRandomAp, bool AllowPurchasingAnywhere, bool PurchaseUpgradesInOrder, bool PurchaseRandomUpgrades,
    float ReloadPct, float? MaxAttackerMemory, float AttackEnemiesInaccuracy, float FreeGoldPerMinute, float FreeGoldPerMinuteScaled,
    // The VData authors the SHORT keys; the 6882 loader reads the LONG names (engage_last_hit_threshold,
    // engage_distance_last_hit_mult), so the short values are probably ignored (n8, unresolved). Kept separately.
    float AuthoredShortLastHitThreshold, float? AuthoredShortLastHitDistance,
    float EngagePriorityHeroMult, float EngagePriorityHumanMult, float EngageDistanceHeroMult,
    float BonusRegen, float? BonusRegenOutOfSight,
    float AttemptOrbStartTime, float AttemptDenyOrbPct, float AttemptSecureOrbPct, float AttemptOrbRange,
    float SafetyDistanceBehindAllyCreeps, bool? FightMidboss, bool? FightForIdol,
    float HeavyMeleeChance, float? HeavyMeleeChanceInReload, float ParryChance, float ParryNoLosPenalty, float ParryChanceEscalation, float? ParryMeleeChargeDetectionPct)
{
    // Unauthored fields with their CBotDifficultyDefinition constructor defaults (n8 spec 3, 13:00, constructor 0x73c1c0).
    public float? EngageDistance {get;init;}=1000;
    public float? EngageDistanceLastHitMult {get;init;}=1;   // n8: "engage_*_mult 1"
    // n8 13:18 (coverage index, answer 2): the constructor's QWORD at +0x18 zeroes +0x1c, so engage_last_hit_threshold
    // defaults to 0. n8 14:04 (element 31 DECODED): lastHit = threshold >= target HEALTH; the authored short keys
    // last_hit_threshold / last_hit_distance are NOT schema fields (no such string in the 6882 dll; the KV3 serializer
    // names only the long keys), so they are IGNORED. Valve's bots have no working last hit on 6882.
    public float? EngageLastHitThreshold {get;init;}=0;
    public float EngageLaneSideDist {get;init;}=200;
    public float EngagePlayerSideDist {get;init;}=200;
    public float SafetyDistanceAwayFromTowerRange {get;init;}=1; // metres; consumer Unknown (n8 spec 3 note 1)
    public float LaneChangeDuration {get;init;}=10;
    public float ChooseLaneOnInterval {get;init;}=3;
    public bool ChooseBalancedLanes {get;init;}=true;
    public float MaxMeleeAttackMemory {get;init;}=20;
    public float RollChance {get;init;}=.4f;
    public float RollChanceLowHealthScale {get;init;}=1.6f;
    public float LowHealth {get;init;}=20;                    // retreat spec (12:57), profile +0xfc
    public float LowHealthPushed {get;init;}=15;              // retreat spec (12:57), profile +0x100 (n6)
    public float SafeSpotTargetRadius {get;init;}=6; // metres
    public float SafeSpotSafetyRadius {get;init;}=7; // metres
    public int SafeSpotSamplesMin {get;init;}=1;
    public int SafeSpotSamplesMax {get;init;}=3;
    // Ability chooser profile fields (spec 6; constructor 0x73c1c0).
    public float ProjectileRangeScale {get;init;}=.5f;
    public float AbilityMinCastRange {get;init;}=800;
    public float AbilityFriendlyLifeThreshold {get;init;}=70;
    public float AbilityWindowSize {get;init;}=.85f;
    public float AbilityMinCastRangeFriendly {get;init;}=800; // spec 7
    // Coverage element 29 (n8 13:18 index, constructor): perception timing. DATA only; consumers not decoded.
    public int SensingTickInterval {get;init;}=12;
    public float VisualReactionTime {get;init;}=.75f;
    public int LosCheckInterval {get;init;}=15;
    // Element 32: roll frequency (roll chance 0.4 and the low-HP x1.6 are above). DATA only; the roll consumer is not decoded.
    public float RollFrequency {get;init;}=2;
    // Element 33: named in the constructor, VALUES NOT GIVEN in n8's specs: Unknown until n8 states them.
    public float? JumpSometimes {get;init;}
    public float? BonusRunSpeed {get;init;}
    public const float MetresToUnits=39.3701f;
    public float SafetyDistanceBehindAllyCreepsUnits=>SafetyDistanceBehindAllyCreeps*MetresToUnits;
    // Still UNKNOWN (no authored value, no constructor default found).
    public float? AttackMissChance {get;init;}
    public float? AttackEnemiesInaccuracyScale {get;init;}
    public float? AttackEnemiesInaccuracyDistance {get;init;}
    public float? AttackEnemiesInaccuracyDistanceScale {get;init;}
    public float? AttackEnemiesInaccuracyThreatScale {get;init;}
    public const float DefaultUseAbilityCooldown=1,DefaultMaxAttackerMemory=6;

    public static readonly ValveDifficulty Easy=new(ValveDifficultyLevel.Easy,10f,5,true,false,true,75,0,4,20,0,50,null,.5f,.5f,.5f,1,null,60,10,20,20,5,null,null,0,0,0,10f,.02f,0);
    public static readonly ValveDifficulty Medium=new(ValveDifficultyLevel.Medium,3f,5,true,true,false,0,DefaultMaxAttackerMemory,3,35,25,100,500,1,1,1,2,.02f,1,80,80,40,2,false,true,.1f,.5f,.1f,1f,.05f,null);
    public static readonly ValveDifficulty Hard=new(ValveDifficultyLevel.Hard,DefaultUseAbilityCooldown,1,true,true,false,0,DefaultMaxAttackerMemory,2.5f,40,25,100,500,1,1.25f,1.25f,3,.05f,1,80,100,40,0,false,true,.1f,1,.2f,.5f,.2f,10);
    // n1/n2 14:55: the shadow uses the bot's ACTUAL difficulty. The host maps Deadworks' BotDifficulty name (Easy / Medium /
    // Hard; null when the hero is not a bot's) to the profile; unknown or null -> Easy, the observe fixture's seat difficulty.
    public static ValveDifficulty ForNativeName(string? name)=>name switch{"Medium"=>Medium,"Hard"=>Hard,"Guided"=>Guided,_=>Easy};
    // n2 17:46: an UNKNOWN difficulty name is Unknown, not Easy (the profile-dependent inputs - creep safety distance, side
    // offsets, SafeSpot radii - are then Unknown). ForNativeName is kept for the callers that state Easy explicitly.
    public static ValveDifficulty? ForNativeNameOrNull(string? name)=>name switch{"Easy"=>Easy,"Medium"=>Medium,"Hard"=>Hard,"Guided"=>Guided,_=>null};
    public static ValveDifficulty For(ValveDifficultyLevel l)=>l switch{ValveDifficultyLevel.Easy=>Easy,ValveDifficultyLevel.Medium=>Medium,ValveDifficultyLevel.Hard=>Hard,ValveDifficultyLevel.Guided=>Guided,_=>throw new ArgumentOutOfRangeException(nameof(l))};
    public static readonly ValveDifficulty Guided=new(ValveDifficultyLevel.Guided,20f,5,true,false,true,75,0,2,20,0,50,null,.5f,.5f,.5f,0,null,200,0,0,20,5,null,null,0,0,0,10f,.02f,0);
}
