using Bot.Contracts;
namespace Bot.Perception;

// n2 22:13 YES: the raised-ground Guardian approach candidate (N5_GUARDIAN_RAISED_STAND). Pure geometry only:
// the proposal is the existing SustainedFireGeometry.Stand point at the capped range, lifted to the Guardian's own
// level for the nav snap; a snapped point is admitted only inside BOTH live native limits. No score lives here.
public enum GuardianStandRefusal : byte { None, Invalid, OutsideRange, BelowHeight }

public static class GuardianStandPolicy
{
    public static WorldPoint? Proposal(WorldPoint own,WorldPoint guardian,float workingRange,TowerDamageLimit limit)
    {
        if(limit.Role!="guardian")return null;
        var raw=SustainedFireGeometry.Stand(own,guardian,SustainedFireGeometry.CappedRange(workingRange,limit));
        return raw is{} p?new WorldPoint(p.X,p.Y,guardian.Z):null;
    }

    public static bool Admits(TowerDamageLimit limit,WorldPoint stand,WorldPoint guardian,out GuardianStandRefusal reason)
    {
        if(limit.Role!="guardian"||!Finite(stand)||!Finite(guardian)){reason=GuardianStandRefusal.Invalid;return false;}
        float dx=stand.X-guardian.X,dy=stand.Y-guardian.Y,dz=stand.Z-guardian.Z;
        if(MathF.Sqrt(dx*dx+dy*dy+dz*dz)>limit.DamageCap){reason=GuardianStandRefusal.OutsideRange;return false;}
        if(!SustainedFireGeometry.HeightAllowed(limit,stand.Z,guardian.Z)){reason=GuardianStandRefusal.BelowHeight;return false;}
        reason=GuardianStandRefusal.None;return true;
    }

    static bool Finite(WorldPoint p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
}
