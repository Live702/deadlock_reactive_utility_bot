using System.Numerics;
namespace Bot.Utility.ValveReplica;
// RVAs (6882, n8 02.50): CombatDecision 0x854260, GunAttack 0x8558b0, Reload 0x855cd0, LOS trace 0xc5e490, weapon range 0x272d10, not-shot helper 0x808180.
public enum ValveGunRefusal { None, AttacksDisabled, Disarmed, NoWeaponOrReloading, NoTarget, ReactionTime, LosGrace, AimAngle }
public readonly record struct ValveGunInput(
    float DisableGunAttacks, bool DisableAttacks, bool Disarmed, bool PawnSpecialState, bool HasPrimaryWeapon, bool WeaponInReload,
    bool TargetValid, bool TargetIsPlayerPawn, bool TargetIsCurrentEnemy, double Now, double TimeEnemyChanged,
    bool LosClearNow, Vector3 ViewForward, Vector3 Eye, Vector3 AimPoint, float WeaponRange);
public readonly record struct ValveGunDecision(bool Attack,bool Attack2,ValveGunRefusal Refusal,double LastClearLos);
// GunAttack (0x8558b0) as described: uses the PREVIOUS update's view angles (fire runs before aim).
public static class ValveGun
{
    public static bool GunDisabled(float disableGunAttacks,bool disableAttacks)=>disableGunAttacks>=0&&(disableAttacks||disableGunAttacks>0);
    public static ValveGunDecision Decide(in ValveGunInput x,double lastClearLos,
        float reaction=ValveConVars.EnemyReactionTime,float losGrace=ValveConVars.StopShootingLosTime,float minDot=ValveConVars.AimAngleAttack)
    {
        if(GunDisabled(x.DisableGunAttacks,x.DisableAttacks))return new(false,false,ValveGunRefusal.AttacksDisabled,lastClearLos);
        if(x.Disarmed||x.PawnSpecialState)return new(false,false,ValveGunRefusal.Disarmed,lastClearLos);
        if(!x.HasPrimaryWeapon||x.WeaponInReload)return new(false,false,ValveGunRefusal.NoWeaponOrReloading,lastClearLos);
        if(!x.TargetValid)return new(false,false,ValveGunRefusal.NoTarget,lastClearLos);
        if(x.TargetIsPlayerPawn&&x.TargetIsCurrentEnemy&&x.Now-x.TimeEnemyChanged<reaction)return new(false,false,ValveGunRefusal.ReactionTime,lastClearLos);
        if(x.LosClearNow)lastClearLos=x.Now;                    // written before the later gates
        if(x.Now>lastClearLos+losGrace)return new(false,false,ValveGunRefusal.LosGrace,lastClearLos); // equality passes
        var to=x.AimPoint-x.Eye;float len=to.Length();
        var dir=len>0?to/len:Vector3.Zero;
        if(Vector3.Dot(Vector3.Normalize(x.ViewForward),dir)<minDot)return new(false,false,ValveGunRefusal.AimAngle,lastClearLos);
        return new(true,len>.5f*x.WeaponRange,ValveGunRefusal.None,lastClearLos);
    }
    public static Vector3 Forward(float pitchDeg,float yawDeg)
    {
        float p=pitchDeg*MathF.PI/180,y=yawDeg*MathF.PI/180;
        return new(MathF.Cos(p)*MathF.Cos(y),MathF.Cos(p)*MathF.Sin(y),-MathF.Sin(p));
    }
}
public enum ValveReloadReason { None, Empty, TopOffIdle, EnemyFar, EnemyGone, NotShooting }
public readonly record struct ValveReloadInput(bool DisableAttacks,bool Disarmed,bool HasActiveWeapon,bool WeaponInReload,
    int Clip,int MaxClip,bool HasEnemy,float EnemyDistance2D,bool EnemyHandleResolves,double Now,double TimeEnemyChanged,bool NotShotForMinTime);
// Reload (0x855cd0). reload_pct (difficulty +0x60) is NOT read here; its consumer is Unknown.
public static class ValveReload
{
    public static ValveReloadReason Decide(in ValveReloadInput x)
    {
        if(x.DisableAttacks||x.Disarmed||!x.HasActiveWeapon||x.WeaponInReload||x.MaxClip<=0)return ValveReloadReason.None;
        float f=(float)x.Clip/x.MaxClip;
        if(f<.01f)return ValveReloadReason.Empty;
        if(!x.HasEnemy)return f<1f?ValveReloadReason.TopOffIdle:ValveReloadReason.None;
        if(f<ValveBrainData.ReloadEnemyFarPct&&x.EnemyDistance2D>ValveBrainData.EnemyDistanceForReload)return ValveReloadReason.EnemyFar;
        double gone=x.EnemyHandleResolves?0:x.Now-x.TimeEnemyChanged;
        if(f<ValveBrainData.ReloadEnemyLoSPct&&gone>ValveBrainData.ReloadEnemyLosTime)return ValveReloadReason.EnemyGone;
        if(x.NotShotForMinTime)return ValveReloadReason.NotShooting; // 0x808180 with MinShootTimeToReload 0.75: read, not decoded
        return ValveReloadReason.None;
    }
}
