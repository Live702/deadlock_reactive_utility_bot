using System.Numerics;
using System.Text.Json;
namespace MetaBot.Decision.Positioning;
// L5 developer priors in score units/native distance units; never candidate eligibility.
public sealed record StructureDangerProfile(float HullMargin,float PositionMargin,float EscapeSpeed,float EscapeLatency,
    float GuardianMargin,float Falloff,float GuardianWeight,float GuardianTankedScale,float StompWeight,float MeleeWeight,
    float LaserWeight,float BarrageWeight,float PathWeight,float WindupMultiplier,float IncomingRetreatWeight,
    float WindupRetreatWeight,float IncomingMemorySeconds,float EscapeStep,float RouteMatchDistance)
{
    public static StructureDangerProfile Read(JsonElement json)
    {
        var p=JsonSerializer.Deserialize<StructureDangerProfile>(json.GetRawText(),new JsonSerializerOptions{PropertyNameCaseInsensitive=true})??throw new InvalidDataException("Missing structure danger priors");
        foreach(var property in typeof(StructureDangerProfile).GetProperties())
            if(property.GetValue(p) is float value&&(!float.IsFinite(value)||value<0))throw new InvalidDataException("Invalid structure danger prior: "+property.Name);
        if(p.Falloff<=0||p.IncomingMemorySeconds<=0||p.EscapeStep<=0||p.GuardianTankedScale>1||p.WindupMultiplier<1)throw new InvalidDataException("Invalid structure danger scale");
        return p;
    }
}
public readonly record struct StructureHazard(uint Handle,Vector3 Position,bool Walker,bool Tanked,bool Windup,float GuardianRange=1300);
public readonly record struct StructureDangerTerms(float Guardian,float GuardianMargin,float Stomp,float HullMargin,float PositionMargin,float EscapeLatency,
    float Windup,float Melee,float Laser,float Barrage,float GuardianPath,float StompPath,float MeleePath,float RangedPath,float NativeRoute=0,float GuardianHullMargin=0,float GuardianPositionMargin=0,float GuardianEscapeLatency=0)
{
    public float Total=>Guardian+GuardianMargin+Stomp+HullMargin+PositionMargin+EscapeLatency+Windup+Melee+Laser+Barrage+GuardianPath+StompPath+MeleePath+RangedPath+NativeRoute+GuardianHullMargin+GuardianPositionMargin+GuardianEscapeLatency;
    public static StructureDangerTerms operator +(StructureDangerTerms a,StructureDangerTerms b)=>new(a.Guardian+b.Guardian,a.GuardianMargin+b.GuardianMargin,a.Stomp+b.Stomp,a.HullMargin+b.HullMargin,a.PositionMargin+b.PositionMargin,a.EscapeLatency+b.EscapeLatency,a.Windup+b.Windup,a.Melee+b.Melee,a.Laser+b.Laser,a.Barrage+b.Barrage,a.GuardianPath+b.GuardianPath,a.StompPath+b.StompPath,a.MeleePath+b.MeleePath,a.RangedPath+b.RangedPath,a.NativeRoute+b.NativeRoute,a.GuardianHullMargin+b.GuardianHullMargin,a.GuardianPositionMargin+b.GuardianPositionMargin,a.GuardianEscapeLatency+b.GuardianEscapeLatency);
}
public static class StructureDanger
{
    public const float StompRadius=570.8661f,MeleeRadius=600,LaserRadius=1375,BarrageRadius=1400,NominalWindup=1.43f;
    // Conservative horizontal envelope: never infer vertical immunity from unverified hit-cylinder semantics.
    private static float Distance(Vector3 a,Vector3 b)=>Vector2.Distance(new(a.X,a.Y),new(b.X,b.Y));
    private static float Kernel(float distance,float radius,float falloff)=>MathF.Exp(Math.Clamp((radius-distance)/falloff,-40,4));
    private static float Path(Vector3 start,Vector3 end,Vector3 hazard,float radius,float falloff)
    {
        var a=new Vector2(start.X,start.Y);var b=new Vector2(end.X,end.Y);var h=new Vector2(hazard.X,hazard.Y);var delta=b-a;
        float t=delta.LengthSquared()>0?Math.Clamp(Vector2.Dot(h-a,delta)/delta.LengthSquared(),0,1):0;
        // Exact closest approach prevents a thin crossing between samples being treated as safe.
        return .1f*Kernel(Vector2.Distance(a+t*delta,h),radius,falloff)+.3f*(Kernel(Distance(start,hazard),radius,falloff)+Kernel(Distance((start+end)*.5f,hazard),radius,falloff)+Kernel(Distance(end,hazard),radius,falloff));
    }
    public static StructureDangerTerms Score(Vector3 start,Vector3 end,StructureHazard hazard,StructureDangerProfile p)
    {
        float d=Distance(end,hazard.Position),margin=p.HullMargin+p.PositionMargin+p.EscapeSpeed*p.EscapeLatency;
        if(!hazard.Walker)
        {
            float weight=p.GuardianWeight*(hazard.Tanked?p.GuardianTankedScale:1),r=MathF.Max(1300,hazard.GuardianRange);
            float g0=weight*Kernel(d,r,p.Falloff),g1=weight*Kernel(d,r+p.GuardianMargin,p.Falloff),g2=weight*Kernel(d,r+p.GuardianMargin+p.HullMargin,p.Falloff),g3=weight*Kernel(d,r+p.GuardianMargin+p.HullMargin+p.PositionMargin,p.Falloff),g4=weight*Kernel(d,r+p.GuardianMargin+margin,p.Falloff);
            return new(g0,MathF.Max(0,g1-g0),0,0,0,0,0,0,0,0,p.PathWeight*weight*Path(start,end,hazard.Position,r+p.GuardianMargin+margin,p.Falloff),0,0,0,0,MathF.Max(0,g2-g1),MathF.Max(0,g3-g2),MathF.Max(0,g4-g3));
        }
        float c0=p.StompWeight*Kernel(d,StompRadius,p.Falloff),c1=p.StompWeight*Kernel(d,StompRadius+p.HullMargin,p.Falloff),c2=p.StompWeight*Kernel(d,StompRadius+p.HullMargin+p.PositionMargin,p.Falloff),c3=p.StompWeight*Kernel(d,StompRadius+margin,p.Falloff);
        float scale=hazard.Windup?p.WindupMultiplier:1;
        return new(0,0,c0,MathF.Max(0,c1-c0),MathF.Max(0,c2-c1),MathF.Max(0,c3-c2),c3*(scale-1),
            p.MeleeWeight*Kernel(d,MeleeRadius+margin,p.Falloff),p.LaserWeight*Kernel(d,LaserRadius+margin,p.Falloff),p.BarrageWeight*Kernel(d,BarrageRadius+margin,p.Falloff),0,
            p.PathWeight*p.StompWeight*scale*Path(start,end,hazard.Position,StompRadius+margin,p.Falloff),
            p.PathWeight*p.MeleeWeight*Path(start,end,hazard.Position,MeleeRadius+margin,p.Falloff),
            p.PathWeight*(p.LaserWeight*Path(start,end,hazard.Position,LaserRadius+margin,p.Falloff)+p.BarrageWeight*Path(start,end,hazard.Position,BarrageRadius+margin,p.Falloff)));
    }
    public static float WindupStrength(Vector3 self,StructureHazard hazard,StructureDangerProfile p)
        =>hazard.Windup?MathF.Min(1,Kernel(Distance(self,hazard.Position),StompRadius+p.HullMargin+p.PositionMargin+p.EscapeSpeed*p.EscapeLatency,p.Falloff)):0;
    public static float RetreatBonus(float now,float lastIncoming,float windupStrength,StructureDangerProfile p)
        =>(float.IsFinite(lastIncoming)&&now>=lastIncoming?p.IncomingRetreatWeight*MathF.Exp(-(now-lastIncoming)/p.IncomingMemorySeconds):0)+Math.Clamp(windupStrength,0,1)*p.WindupRetreatWeight;
}
