using Bot.Contracts;
namespace Bot.Perception;
public static class SustainedFireGeometry
{
    public const float TacticalRangePrior=1200;
    // n8 20:37 (6880): the Guardian zeroes player damage beyond m_flInvulRange 944.882 u (3-D) or when it stands more
    // than citadel_t1_boss_attackable_height_diff 20 u above the attacker; the Walker beyond m_flInvulModifierRange
    // 866.142 u. Caps keep margin for origin offsets. Other structures have no position gate.
    public const float GuardianNativeRange=944.882f,WalkerNativeRange=866.142f,GuardianDamageCap=900,WalkerDamageCap=820,GuardianHeightAllowance=20;
    public static float DamageCap(string? role)=>role switch{"guardian"=>GuardianDamageCap,"walker"=>WalkerDamageCap,_=>float.PositiveInfinity};
    public static float NativeRange(string? role)=>role switch{"guardian"=>GuardianNativeRange,"walker"=>WalkerNativeRange,_=>float.PositiveInfinity};
    // The Guardian's TOO_LOW gate: our stand must not be more than 20 u below it.
    public static bool HeightAllowed(string? role,float standZ,float targetZ)=>role!="guardian"||float.IsFinite(standZ)&&float.IsFinite(targetZ)&&standZ>=targetZ-GuardianHeightAllowance;
    // Fire admission (n2 follow-up to the stand cap): a Guardian/Walker is a FIRE target only from where its native
    // gate lets player damage land: 3-D distance within the native range less a 20 u origin margin, and the height rule.
    public const float FireAdmissionMargin=20;
    public static bool FireAdmitted(string? role,WorldPoint attacker,WorldPoint target)
    {
        float range=NativeRange(role);if(float.IsPositiveInfinity(range))return true;
        if(!Finite(attacker)||!Finite(target))return false;
        float dx=attacker.X-target.X,dy=attacker.Y-target.Y,dz=attacker.Z-target.Z;
        return MathF.Sqrt(dx*dx+dy*dy+dz*dz)<=range-FireAdmissionMargin&&HeightAllowed(role,attacker.Z,target.Z);
    }
    // Working range scaled so the whole 0.65-0.9 stand band ends at the damage cap.
    public static float CappedRange(float range,string? role)=>MathF.Min(range,DamageCap(role)/.9f);
    // n1 21:0x live read: the same rules on a limit resolved from the struck structure's own VData (TowerDamageLimits).
    public static float CappedRange(float range,TowerDamageLimit limit)=>MathF.Min(range,limit.DamageCap/.9f);
    public static bool HeightAllowed(TowerDamageLimit limit,float standZ,float targetZ)
        =>!limit.HeightGated||float.IsFinite(standZ)&&float.IsFinite(targetZ)&&standZ>=targetZ-limit.HeightAllowance;
    // n2 21:16 amend 2: fire admission reads the SAME resolved limit as the stand cap (one source).
    public static bool FireAdmitted(TowerDamageLimit limit,WorldPoint attacker,WorldPoint target)
    {
        float range=limit.NativeRange;if(float.IsPositiveInfinity(range))return true;
        if(!Finite(attacker)||!Finite(target))return false;
        float dx=attacker.X-target.X,dy=attacker.Y-target.Y,dz=attacker.Z-target.Z;
        return MathF.Sqrt(dx*dx+dy*dy+dz*dz)<=range-FireAdmissionMargin&&HeightAllowed(limit,attacker.Z,target.Z);
    }
    public static float WorkingRange(float verifiedWeaponRange,bool tactical)
        =>!float.IsFinite(verifiedWeaponRange)||verifiedWeaponRange<=0?float.NaN:tactical?Math.Min(verifiedWeaponRange,TacticalRangePrior):verifiedWeaponRange;
    // Effective range is a declared development fraction of the verified primary range.
    public static WorldPoint? Stand(WorldPoint own,WorldPoint target,float range)
    {
        if(!float.IsFinite(range)||range<=0||!Finite(own)||!Finite(target))return null;
        double dx=own.X-target.X,dy=own.Y-target.Y,dz=own.Z-target.Z;
        double d=Math.Sqrt(dx*dx+dy*dy+dz*dz);
        if(d>=range*.65&&d<=range*.9)return own;
        double flat=Math.Sqrt(dx*dx+dy*dy);if(flat<1)return null;
        // Ground snap is a separate native perception query; never pretend this raw point is traversable.
        double desired=range*.8;if(Math.Abs(dz)>=desired)return null;
        double planar=Math.Sqrt(desired*desired-dz*dz);
        return new((float)(target.X+dx/flat*planar),(float)(target.Y+dy/flat*planar),own.Z);
    }
    private static bool Finite(WorldPoint p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
}
