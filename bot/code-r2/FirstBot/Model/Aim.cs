using System.Numerics;
namespace MetaBot.Model;
public readonly record struct AimedInput(float Pitch, float Yaw, float Forward, float Left);
public static class Aim
{
    // Rotate analog input with the view, preserving the requested world movement vector.
    public static AimedInput At(Vector3 eye, Vector3 target, float oldYawDegrees, float forward, float left)
    {
        var delta = target - eye;
        if (!float.IsFinite(delta.LengthSquared()) || delta.LengthSquared() < .001f ||
            !float.IsFinite(oldYawDegrees) || !float.IsFinite(forward) || !float.IsFinite(left))
            throw new ArgumentException("Nonfinite or coincident aim input.");
        float oldYaw = oldYawDegrees * MathF.PI / 180f;
        var world = new Vector2(forward*MathF.Cos(oldYaw)-left*MathF.Sin(oldYaw),
            forward*MathF.Sin(oldYaw)+left*MathF.Cos(oldYaw));
        float yaw = MathF.Atan2(delta.Y,delta.X);
        float pitch = -MathF.Atan2(delta.Z,new Vector2(delta.X,delta.Y).Length());
        return new(pitch*180f/MathF.PI,yaw*180f/MathF.PI,
            Vector2.Dot(world,new(MathF.Cos(yaw),MathF.Sin(yaw))),
            Vector2.Dot(world,new(-MathF.Sin(yaw),MathF.Cos(yaw))));
    }
}
