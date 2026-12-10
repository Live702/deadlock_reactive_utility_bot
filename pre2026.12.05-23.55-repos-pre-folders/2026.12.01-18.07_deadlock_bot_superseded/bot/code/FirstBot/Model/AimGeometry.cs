using System.Numerics;
namespace MetaBot.Model;
// Producer-only body transform. Source angles: X=pitch (positive down), Y=yaw, Z=roll.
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

}
public enum SightHit : byte { None, Target, Other }
public static class SightRules
{
    // Even a wall at fraction .9999 blocks. Missing physics never becomes an empty clear ray.
    public static Visibility Line(float fraction,bool startSolid,SightHit hit)
        =>!float.IsFinite(fraction)||fraction<0||fraction>1?Visibility.Unknown:startSolid?Visibility.Hidden:
          hit==SightHit.Target||hit==SightHit.None&&fraction==1?Visibility.Visible:Visibility.Hidden;
}
