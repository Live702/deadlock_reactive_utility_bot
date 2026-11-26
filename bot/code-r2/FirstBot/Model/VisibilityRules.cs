using System.Numerics;
namespace MetaBot.Model;
public static class VisibilityRules
{
    public static bool InFieldOfView(Vector3 eye,Vector3 target,Vector3 angles,float fullDegrees)
    {
        if(!float.IsFinite(fullDegrees) || fullDegrees<=0 || fullDegrees>360) throw new ArgumentException("Invalid FOV.");
        var delta=target-eye;
        if(!float.IsFinite(delta.LengthSquared()) || delta.LengthSquared()<.001f || !float.IsFinite(angles.X) || !float.IsFinite(angles.Y)) return false;
        if(!AimGeometry.Finite(eye)||!AimGeometry.Finite(target)||!AimGeometry.TryForward(angles,out var forward))return false;
        if(fullDegrees==360)return true;
        float dot=Math.Clamp(Vector3.Dot(Vector3.Normalize(delta),forward),-1,1);
        return dot>=MathF.Cos(fullDegrees*MathF.PI/360);
    }
}
