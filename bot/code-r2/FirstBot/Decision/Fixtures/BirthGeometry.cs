using System.Numerics;
namespace MetaBot.Decision.Fixtures;
// Geometry witnesses only: a conservative enclosure can veto a placement; it
// never proves complete native brush/trigger/vent coverage.
public readonly record struct BirthBounds(uint Handle,string Kind,Vector3 Origin,Vector3 Min,Vector3 Max,Vector3 Rotation,float AbsoluteScale,float TriggerBloat=0,int SolidType=0,int SolidFlags=0);
public static class BirthGeometry
{
    public const float UprightToleranceDegrees=.0001f;
    // Both names must come from this full-handle entity at runtime, not map coordinates.
    public static bool IsRenderingVolume(string? nativeClass,string? designerName)
        =>nativeClass=="CPostProcessingVolume"&&designerName=="post_processing_volume";
    public static bool IsMapDistrict(string? nativeClass,string? designerName)
        =>designerName=="citadel_trigger_in_map_district"&&(nativeClass==null||nativeClass=="CCitadelMapDistrictTrigger");
    public static bool IsOwnTeamDetector(string? nativeClass,string? designerName,int? detectorTeam,int birthTeam)
        =>birthTeam is 2 or 3&&detectorTeam==birthTeam&&designerName=="trigger_trooper_detector"&&(nativeClass==null||nativeClass=="CTriggerTrooperDetector");
    public static bool SupportedScale(string kind,float scale)=>float.IsFinite(scale)&&scale>0&&(kind=="structure"||scale==1);
    public static bool TryWorldBox(in BirthBounds b,out Vector3 min,out Vector3 max)
    {
        min=max=default;
        if(!PositionFinite(b.Origin)||!PositionFinite(b.Rotation)||!SupportedScale(b.Kind,b.AbsoluteScale)||!BirthSeparation.TryRadius(b.Min,b.Max,out float r)||!float.IsFinite(b.TriggerBloat)||b.TriggerBloat<0)return false;
        // Preserve unit axis-aligned bounds. Non-unit structures use a sphere
        // enclosure covering BOTH raw and uniformly scaled corners under ANY
        // rotation, whether native mins/maxs were already scaled or not.
        if(b.Rotation==Vector3.Zero&&b.AbsoluteScale==1){min=b.Origin+b.Min;max=b.Origin+b.Max;}
        else if(b.Kind=="trigger"&&b.AbsoluteScale==1&&TryUprightTriggerBox(in b,r,out min,out max)){ }
        else{r*=MathF.Max(1,b.AbsoluteScale);min=b.Origin-new Vector3(r);max=b.Origin+new Vector3(r);}
        min-=new Vector3(b.TriggerBloat);max+=new Vector3(b.TriggerBloat);
        return PositionFinite(min)&&PositionFinite(max);
    }
    private static bool TryUprightTriggerBox(in BirthBounds b,float radius,out Vector3 min,out Vector3 max)
    {
        min=max=default;
        if(MathF.Abs(b.Rotation.X)>UprightToleranceDegrees||MathF.Abs(b.Rotation.Z)>UprightToleranceDegrees)return false;
        // Native angles are (pitch,yaw,roll). Bound tolerated tilt by r*(|pitch|+|roll|).
        // Add at least .01u and a float roundoff allowance, then round outwards.
        // If the inflation would exceed .5u, retain the original 3D enclosure.
        double tilt=radius*((double)MathF.Abs(b.Rotation.X)+MathF.Abs(b.Rotation.Z))*Math.PI/180;
        double magnitude=Math.Max(Math.Max(Math.Abs((double)b.Origin.X),Math.Abs((double)b.Origin.Y)),Math.Abs((double)b.Origin.Z))+radius+1;
        double inflate=tilt+Math.Max(.01,32*Math.Pow(2,-23)*magnitude);
        if(!double.IsFinite(inflate)||inflate>.5)return false;
        double yaw=b.Rotation.Y*Math.PI/180,c=Math.Cos(yaw),s=Math.Sin(yaw);
        double lx=double.PositiveInfinity,ly=double.PositiveInfinity,hx=double.NegativeInfinity,hy=double.NegativeInfinity;
        for(int i=0;i<4;i++)
        {
            double x=(i&1)==0?b.Min.X:b.Max.X,y=(i&2)==0?b.Min.Y:b.Max.Y;
            double wx=b.Origin.X+c*x-s*y,wy=b.Origin.Y+s*x+c*y;
            lx=Math.Min(lx,wx);ly=Math.Min(ly,wy);hx=Math.Max(hx,wx);hy=Math.Max(hy,wy);
        }
        static float Lower(double value)=>MathF.BitDecrement((float)value);
        static float Upper(double value)=>MathF.BitIncrement((float)value);
        min=new(Lower(lx-inflate),Lower(ly-inflate),Lower((double)b.Origin.Z+b.Min.Z-inflate));
        max=new(Upper(hx+inflate),Upper(hy+inflate),Upper((double)b.Origin.Z+b.Max.Z+inflate));
        return PositionFinite(min)&&PositionFinite(max);
    }
    public static bool Overlaps(Vector3 origin,float radius,float verticalMin,float verticalMax,Vector3 boxMin,Vector3 boxMax,float margin=16)
    {
        if(!PositionFinite(origin)||!PositionFinite(boxMin)||!PositionFinite(boxMax)||!float.IsFinite(radius)||radius<=0||!float.IsFinite(verticalMin)||!float.IsFinite(verticalMax)||verticalMin>verticalMax)return true;
        if(origin.Z+verticalMax+margin<boxMin.Z||origin.Z+verticalMin-margin>boxMax.Z)return false;
        float x=Math.Clamp(origin.X,boxMin.X,boxMax.X),y=Math.Clamp(origin.Y,boxMin.Y,boxMax.Y);
        return Vector2.DistanceSquared(new(origin.X,origin.Y),new(x,y))<=(radius+margin)*(radius+margin);
    }
    private static bool PositionFinite(Vector3 p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
}
