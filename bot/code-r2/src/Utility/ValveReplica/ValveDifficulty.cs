namespace Bot.Utility.ValveReplica;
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
    // Unauthored fields read by the loader; defaults not found (n8 02.50 "Unknown").
    // Spec 2 (n8 12:57): CBotDifficultyDefinition constructor defaults (profile +0xfc / +0x100); no 6882 difficulty authors them.
    public int LowHealth {get;init;}=20;
    public int LowHealthPushed {get;init;}=15;
    public float? EngageDistance {get;init;}
    public float? EngageLastHitThreshold {get;init;}
    public float? EngageDistanceLastHitMult {get;init;}
    public float? AttackMissChance {get;init;}
    public float? AttackEnemiesInaccuracyScale {get;init;}
    public float? AttackEnemiesInaccuracyDistance {get;init;}
    public float? AttackEnemiesInaccuracyDistanceScale {get;init;}
    public float? AttackEnemiesInaccuracyThreatScale {get;init;}

    public static readonly ValveDifficulty Easy=new(ValveDifficultyLevel.Easy,10f,5,true,false,true,75,0,4,20,0,50,null,.5f,.5f,.5f,1,null,60,10,20,20,5,null,null,0,0,0,10f,.02f,0);
    public static readonly ValveDifficulty Medium=new(ValveDifficultyLevel.Medium,3f,5,true,true,false,0,null,3,35,25,100,500,1,1,1,2,.02f,1,80,80,40,2,false,true,.1f,.5f,.1f,1f,.05f,null);
    public static readonly ValveDifficulty Hard=new(ValveDifficultyLevel.Hard,null,1,true,true,false,0,null,2.5f,40,25,100,500,1,1.25f,1.25f,3,.05f,1,80,100,40,0,false,true,.1f,1,.2f,.5f,.2f,10);
    public static ValveDifficulty For(ValveDifficultyLevel l)=>l switch{ValveDifficultyLevel.Easy=>Easy,ValveDifficultyLevel.Medium=>Medium,ValveDifficultyLevel.Hard=>Hard,ValveDifficultyLevel.Guided=>Guided,_=>throw new ArgumentOutOfRangeException(nameof(l))};
    public static readonly ValveDifficulty Guided=new(ValveDifficultyLevel.Guided,20f,5,true,false,true,75,0,2,20,0,50,null,.5f,.5f,.5f,0,null,200,0,0,20,5,null,null,0,0,0,10f,.02f,0);
}
