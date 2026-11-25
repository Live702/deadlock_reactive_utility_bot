using System.Numerics;
namespace MetaBot.Model;
public static class VisibilityRules
{
    public static bool InFieldOfView(Vector3 eye,Vector3 target,Vector3 angles,float fullDegrees)
    {
        if(!float.IsFinite(fullDegrees) || fullDegrees<=0 || fullDegrees>360) throw new ArgumentException("Invalid FOV.");
        var delta=target-eye;
        if(!float.IsFinite(delta.LengthSquared()) || delta.LengthSquared()<.001f || !float.IsFinite(angles.X) || !float.IsFinite(angles.Y)) return false;
        float pitch=angles.X*MathF.PI/180,yaw=angles.Y*MathF.PI/180;
        var forward=new Vector3(MathF.Cos(pitch)*MathF.Cos(yaw),MathF.Cos(pitch)*MathF.Sin(yaw),-MathF.Sin(pitch));
        return Vector3.Dot(Vector3.Normalize(delta),forward)>=MathF.Cos(fullDegrees*MathF.PI/360);
    }
}
