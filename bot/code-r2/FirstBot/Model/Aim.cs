using System.Numerics;
namespace MetaBot.Model;
public readonly record struct AimedInput(float Pitch, float Yaw, float Forward, float Left);
public static class Aim
{
    // Rotate analog input with the view, preserving the requested world movement vector.
    public static AimedInput At(Vector3 eye, Vector3 target, float oldYawDegrees, float forward, float left)
    {
        if (!AimGeometry.TryAngles(eye,target,out float pitchDegrees,out float yawDegrees) ||
            !float.IsFinite(oldYawDegrees) || !float.IsFinite(forward) || !float.IsFinite(left))
            throw new ArgumentException("Nonfinite or coincident aim input.");
        float oldYaw = MathF.IEEERemainder(oldYawDegrees,360) * MathF.PI / 180f;
        var world = new Vector2(forward*MathF.Cos(oldYaw)-left*MathF.Sin(oldYaw),
            forward*MathF.Sin(oldYaw)+left*MathF.Cos(oldYaw));
        float yaw = yawDegrees*MathF.PI/180;
        return new(pitchDegrees,yawDegrees,
            Vector2.Dot(world,new(MathF.Cos(yaw),MathF.Sin(yaw))),
            Vector2.Dot(world,new(-MathF.Sin(yaw),MathF.Cos(yaw))));
    }
}
