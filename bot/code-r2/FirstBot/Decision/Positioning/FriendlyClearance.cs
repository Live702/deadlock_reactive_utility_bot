using System.Numerics;
namespace MetaBot.Decision.Positioning;

public readonly record struct FriendlyBody(float Radius,float MinZ,float MaxZ,bool Known);
public readonly record struct FriendlyFootprint(uint Handle,Vector3 Origin,Vector3 Min,Vector3 Max,Vector3 Rotation,float Scale,bool Known=true);
public readonly record struct FriendlyClearanceTerms(bool Active,float Cost,float? BodyRadius,int KnownStructures,int UnknownStructures,uint Strongest, bool UsedPrior);
public static class FriendlyClearance
{
    // Run31 developer trial, utility points; finite preference, not native collision authority.
    public const float MaximumCost=2;
    public static FriendlyBody Body(Vector3 min,Vector3 max,Vector3 rotation,float scale)
    {
        if(!Valid(min,max,rotation,scale))return default;
        float radius=new Vector2(MathF.Max(MathF.Abs(min.X),MathF.Abs(max.X)),MathF.Max(MathF.Abs(min.Y),MathF.Abs(max.Y))).Length()*MathF.Max(1,scale);
        float lo=MathF.Min(min.Z,min.Z*scale),hi=MathF.Max(max.Z,max.Z*scale);
        return float.IsFinite(radius)&&radius>0&&float.IsFinite(lo)&&float.IsFinite(hi)?new(radius,lo,hi,true):default;
    }
    private static bool Valid(Vector3 min,Vector3 max,Vector3 rotation,float scale)=>PositionEstimate.Finite(min)&&PositionEstimate.Finite(max)&&PositionEstimate.Finite(rotation)&&
        min.X<max.X&&min.Y<max.Y&&min.Z<max.Z&&rotation.X==0&&rotation.Z==0&&float.IsFinite(scale)&&scale>0;
    public static FriendlyClearanceTerms Score(bool knownFront,Vector3 point,FriendlyBody body,ReadOnlySpan<FriendlyFootprint> solids)
    {
        if(!knownFront)return default;
        if(!PositionEstimate.Finite(point)||!body.Known||!float.IsFinite(body.Radius)||body.Radius<=0||!float.IsFinite(body.MinZ)||!float.IsFinite(body.MaxZ)||body.MinZ>body.MaxZ)return new(true,MaximumCost,null,0,solids.Length,0,true);
        float cost=0;int known=0,unknown=0;uint strongest=0;
        foreach(ref readonly var s in solids)
        {
            if(!s.Known||!PositionEstimate.Finite(s.Origin)||!Valid(s.Min,s.Max,s.Rotation,s.Scale))
            {unknown++;continue;}
            var min=Vector3.Min(s.Min,s.Min*s.Scale);var max=Vector3.Max(s.Max,s.Max*s.Scale);
            if(!PositionEstimate.Finite(min)||!PositionEstimate.Finite(max)){unknown++;continue;}
            known++;
            if(point.Z+body.MaxZ<s.Origin.Z+min.Z||point.Z+body.MinZ>s.Origin.Z+max.Z)continue;
            float yaw=s.Rotation.Y*MathF.PI/180,cos=MathF.Cos(yaw),sin=MathF.Sin(yaw);
            var d=point-s.Origin;var local=new Vector2(cos*d.X+sin*d.Y,-sin*d.X+cos*d.Y);
            var center=new Vector2((min.X+max.X)/2,(min.Y+max.Y)/2);var half=new Vector2((max.X-min.X)/2,(max.Y-min.Y)/2);
            var q=Vector2.Abs(local-center)-half;
            float clearance=Vector2.Max(q,Vector2.Zero).Length()+MathF.Min(MathF.Max(q.X,q.Y),0);
            if(!float.IsFinite(clearance)){unknown++;continue;}
            // Full finite cost through body contact; fade to zero over one more measured radius.
            float value=MaximumCost*Math.Clamp((2*body.Radius-clearance)/body.Radius,0,1);
            if(!float.IsFinite(value)){unknown++;continue;}
            if(value>cost){cost=value;strongest=s.Handle;}
        }
        // Explicit uniform prior when geometry is missing, never a fabricated clear zero.
        if(unknown>0)return new(true,MaximumCost,body.Radius,known,unknown,strongest,true);
        return new(true,cost,body.Radius,known,0,strongest,false);
    }
}
