namespace Bot.Utility.ValveReplica;
// RVAs (6882, n8 spec 7): ability chooser 0x853a40; ability virtuals state 0x960, targeting 0x950, flags 0xa30, cast range 0x988/0x808, castable 0x55d7b0, other primary 0x553e60, training mode 0xa378d0, enemy distance 0xc6c070, pawn check 0xc5de70.
// n8 spec 7 (2026.11.28-13.12_spec_valve-ability-chooser-infernus.md), from the prose only. The chooser is GENERIC and
// data-driven: the Infernus classes override none of the six virtuals, so use is decided by each ability's VData.
// Unknown pieces (the state query meaning, targeting types 4/5/9, the pawn-side enemy check, whether castable includes
// the resource cost, runtime cast ranges) arrive as host inputs; a null that the rule needs fails closed.
public readonly record struct ValveAbilityData(
    int Slot, string Name, bool PreventBotUsage /*bit 36*/, bool PreventTrainingBotUsage /*bit 42*/, int TargetFlags /*F, vfunc 0xa30*/,
    int TargetingType /*T, vfunc 0x950*/, bool FriendlyBranch);
public readonly record struct ValveAbilityState(int? StateQuery /*vfunc 0x960; 1 = active/channelling (inference)*/, bool? Castable /*0x55d7b0*/,
    float? CastRange /*0x988/0x808; runtime*/, float? PrimaryProjectileRange, float? OtherPrimaryD8);
public readonly record struct ValveAbilityContext(bool TrainingMode, bool EnemyIsPlayer, float EnemyDistance, float OwnHealthPercent, bool? EnemyPassesPawnCheck);
public enum ValveAbilityVerdict { Candidate, PreventBotUsage, Active, PreventTrainingBotUsage, NotCastable, UltimateNeedsPlayer, Flag100NeedsPlayer, FriendlyHealthAbove, NoRange, OutOfWindow, Unknown }
public static class ValveAbilityRule
{
    public const int UltimateSlotIndex=3,UnitTargetBits=0x3f,PlayerOnlyFlag=0x100,AuraTargetingType=9;
    // R per rule 7. Null = no range rule applies (only T == 9 can still pass the window).
    public static float? EffectiveRange(in ValveAbilityData a,in ValveAbilityState s,ValveDifficulty d,float ownHpPercent,out bool friendlyBlocked)
    {
        friendlyBlocked=false;
        if(a.FriendlyBranch){if(ownHpPercent>d.AbilityFriendlyLifeThreshold){friendlyBlocked=true;return null;}return d.AbilityMinCastRangeFriendly;}
        if((a.TargetFlags&UnitTargetBits)==0)
        {
            if(s.CastRange is{} c&&c>0)return c;
            if(s.PrimaryProjectileRange is{} p)return p*d.ProjectileRangeScale;
            if(s.OtherPrimaryD8 is{} o)return d.ProjectileRangeScale*o;
            return d.AbilityMinCastRange;
        }
        if(a.TargetingType is 4 or 5)return s.CastRange is{} c2&&c2>0?c2:d.AbilityMinCastRange;
        return null;
    }
    public static ValveAbilityVerdict Evaluate(in ValveAbilityData a,in ValveAbilityState s,in ValveAbilityContext x,ValveDifficulty d)
    {
        if(a.PreventBotUsage)return ValveAbilityVerdict.PreventBotUsage;
        if(s.StateQuery is not{} q)return ValveAbilityVerdict.Unknown;
        if(q==1)return ValveAbilityVerdict.Active;
        if(x.TrainingMode&&a.PreventTrainingBotUsage)return ValveAbilityVerdict.PreventTrainingBotUsage;
        if(s.Castable is not{} ok)return ValveAbilityVerdict.Unknown;
        if(!ok)return ValveAbilityVerdict.NotCastable;
        if(a.Slot==UltimateSlotIndex&&!x.EnemyIsPlayer)return ValveAbilityVerdict.UltimateNeedsPlayer;
        if(a.TargetFlags==PlayerOnlyFlag&&!x.EnemyIsPlayer)return ValveAbilityVerdict.Flag100NeedsPlayer;
        var r=EffectiveRange(a,s,d,x.OwnHealthPercent,out bool friendly);
        if(friendly)return ValveAbilityVerdict.FriendlyHealthAbove;
        if(r is{} R&&R*d.AbilityWindowSize>x.EnemyDistance)return ValveAbilityVerdict.Candidate;
        if(a.TargetingType==AuraTargetingType)return ValveAbilityVerdict.Candidate;
        return r is null?ValveAbilityVerdict.NoRange:ValveAbilityVerdict.OutOfWindow;
    }
    // The once-per-think gate's enemy part: a live current enemy that passes the pawn-side check (null = Unknown, closed).
    public static bool EnemyGate(bool hasLiveEnemy,bool? passesPawnCheck)=>hasLiveEnemy&&passesPawnCheck==true;
}
// The Infernus kit as VData facts (6882 abilities.vdata, per spec 7). Cast ranges are runtime values (scale functions).
public static class ValveInfernusKit
{
    // Slot indexes 0..3 (ultimate = 3). Target flags: ALL_ENEMY units for Incendiary; Fire Bomb targets heroes/minions/creeps
    // but is NO_TARGET self-centred; spec 7 gives only the classes, so unit-target bits are modelled as present/absent.
    public static readonly ValveAbilityData Incendiary=new(0,"ability_incendiary_projectile",false,false,0,0,false);  // targeting location NONE
    public static readonly ValveAbilityData FlameDash=new(1,"ability_flame_dash",true,false,0,0,false);              // PREVENT_BOT_USAGE
    public static readonly ValveAbilityData Afterburn=new(2,"ability_afterburn",false,false,0,0,false);              // PASSIVE: never castable
    public static readonly ValveAbilityData FireBomb=new(3,"ability_fire_bomb",false,false,0,0,false);               // ultimate, NO_TARGET
    public static readonly ValveAbilityData[] All=[Incendiary,FlameDash,Afterburn,FireBomb];
}
