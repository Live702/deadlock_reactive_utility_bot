using System.Numerics;
namespace MetaBot.Model;
// Source angles: X=pitch (positive down), Y=yaw, Z=roll. Positive movement-left is -right.
public static class AimGeometry
{
    public static bool Finite(Vector3 v)=>float.IsFinite(v.X)&&float.IsFinite(v.Y)&&float.IsFinite(v.Z);
    public static bool TryForward(Vector3 angles,out Vector3 direction)
    {
        direction=default;if(!Finite(angles))return false;
        float p=MathF.IEEERemainder(angles.X,360)*MathF.PI/180,y=MathF.IEEERemainder(angles.Y,360)*MathF.PI/180;
        direction=new(MathF.Cos(p)*MathF.Cos(y),MathF.Cos(p)*MathF.Sin(y),-MathF.Sin(p));
        return Finite(direction);
    }
    public static bool TryAngles(Vector3 eye,Vector3 point,out float pitch,out float yaw)
    {
        pitch=yaw=0;if(!Finite(eye)||!Finite(point))return false;
        var d=point-eye;float length=d.LengthSquared();if(!float.IsFinite(length)||length<.001f)return false;
        pitch=-MathF.Atan2(d.Z,new Vector2(d.X,d.Y).Length())*180/MathF.PI;yaw=MathF.Atan2(d.Y,d.X)*180/MathF.PI;
        return float.IsFinite(pitch)&&float.IsFinite(yaw);
    }
    public static bool TryBodyCenter(Vector3 origin,Vector3 angles,float scale,Vector3 mins,Vector3 maxs,out Vector3 center)
    {
        center=default;if(!Finite(origin)||!Finite(angles)||!Finite(mins)||!Finite(maxs)||
            !float.IsFinite(scale)||scale<=0||mins.X>maxs.X||mins.Y>maxs.Y||mins.Z>maxs.Z)return false;
        if(!TryForward(angles,out var forward))return false;
        float y=MathF.IEEERemainder(angles.Y,360)*MathF.PI/180,p=MathF.IEEERemainder(angles.X,360)*MathF.PI/180,roll=MathF.IEEERemainder(angles.Z,360)*MathF.PI/180;
        var left0=new Vector3(-MathF.Sin(y),MathF.Cos(y),0);var up0=new Vector3(MathF.Sin(p)*MathF.Cos(y),MathF.Sin(p)*MathF.Sin(y),MathF.Cos(p));
        var left=left0*MathF.Cos(roll)+up0*MathF.Sin(roll);var up=up0*MathF.Cos(roll)-left0*MathF.Sin(roll);
        var local=(mins*.5f+maxs*.5f)*scale;center=origin+forward*local.X+left*local.Y+up*local.Z;
        return Finite(center);
    }
    public static bool TryRayEnd(Vector3 eye,Vector3 angles,float range,out Vector3 endpoint)
    {
        endpoint=default;if(!Finite(eye)||!float.IsFinite(range)||range<=0||!TryForward(angles,out var forward))return false;
        endpoint=eye+range*forward;return Finite(endpoint);
    }
}
public enum SightHit : byte { None, Target, Other }
public static class SightRules
{
    public static bool IsTargetFamily(uint target,uint hit,uint shape,bool structure,ReadOnlySpan<uint> owners)
    {
        if(target is 0 or uint.MaxValue)return false;
        if(hit==target||shape==target)return true;
        if(structure)foreach(uint owner in owners)if(owner==target)return true;
        return false;
    }
    // Even a wall at fraction .9999 blocks. Missing physics never becomes an empty clear ray.
    public static Visibility Line(float fraction,bool startSolid,SightHit hit)
        =>!float.IsFinite(fraction)||fraction<0||fraction>1?Visibility.Unknown:startSolid?Visibility.Hidden:
          hit==SightHit.Target||hit==SightHit.None&&fraction==1?Visibility.Visible:Visibility.Hidden;
    public static bool Crosshair(float fraction,bool startSolid,SightHit hit)=>Line(fraction,startSolid,hit)==Visibility.Visible&&hit==SightHit.Target;
}
