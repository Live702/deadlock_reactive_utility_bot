using System.Numerics;
namespace MetaBot.Decision.Fixtures;
// Geometry witnesses only: a conservative enclosure can veto a placement; it
// never proves complete native brush/trigger/vent coverage.
public readonly record struct BirthBounds(uint Handle,string Kind,Vector3 Origin,Vector3 Min,Vector3 Max,Vector3 Rotation,float AbsoluteScale,float TriggerBloat=0,int SolidType=0,int SolidFlags=0);
public static class BirthGeometry
{
    // Both names must come from this full-handle entity at runtime, not map coordinates.
    public static bool IsRenderingVolume(string? nativeClass,string? designerName)
        =>nativeClass=="CPostProcessingVolume"&&designerName=="post_processing_volume";
    public static bool SupportedScale(string kind,float scale)=>float.IsFinite(scale)&&scale>0&&(kind=="structure"||scale==1);
    public static bool TryWorldBox(in BirthBounds b,out Vector3 min,out Vector3 max)
    {
        min=max=default;
        if(!PositionFinite(b.Origin)||!PositionFinite(b.Rotation)||!SupportedScale(b.Kind,b.AbsoluteScale)||!BirthSeparation.TryRadius(b.Min,b.Max,out float r)||!float.IsFinite(b.TriggerBloat)||b.TriggerBloat<0)return false;
        // Preserve unit axis-aligned bounds. Non-unit structures use a sphere
        // enclosure covering BOTH raw and uniformly scaled corners under ANY
        // rotation, whether native mins/maxs were already scaled or not.
        if(b.Rotation==Vector3.Zero&&b.AbsoluteScale==1){min=b.Origin+b.Min;max=b.Origin+b.Max;}
        else if(b.Kind=="trigger"&&b.AbsoluteScale==1&&b.Rotation.X==0&&b.Rotation.Z==0&&BirthSeparation.TryOrientedRadius(b.Min,b.Max,b.Rotation,out float planar))
        {
            // Native (pitch,yaw,roll): pure yaw preserves vertical bounds.
            // Enclose XY under ANY yaw without projecting a wide brush below its Z span.
            min=new(b.Origin.X-planar,b.Origin.Y-planar,b.Origin.Z+b.Min.Z);
            max=new(b.Origin.X+planar,b.Origin.Y+planar,b.Origin.Z+b.Max.Z);
        }
        else{r*=MathF.Max(1,b.AbsoluteScale);min=b.Origin-new Vector3(r);max=b.Origin+new Vector3(r);}
        min-=new Vector3(b.TriggerBloat);max+=new Vector3(b.TriggerBloat);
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
