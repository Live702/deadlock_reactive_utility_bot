using Bot.Contracts;
namespace Bot.Perception;
public static class SustainedFireGeometry
{
    public const float TacticalRangePrior=1200;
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
