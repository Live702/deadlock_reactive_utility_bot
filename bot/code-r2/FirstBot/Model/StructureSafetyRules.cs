using System.Numerics;
namespace MetaBot.Model;
public static class StructureSafetyRules
{
    public const float UnknownRange=1300;
    public static float Range(LaneStructure structure,bool floor=true)
    {
        float entity=structure.Range is >0 && float.IsFinite(structure.Range.Value)?structure.Range.Value:0;
        float runtime=structure.SafetyRange is >0 && float.IsFinite(structure.SafetyRange.Value)?structure.SafetyRange.Value:0;
        return floor?MathF.Max(1300,MathF.Max(entity,runtime)):MathF.Max(entity,runtime)>0?MathF.Max(entity,runtime):1300;
    }
    public static bool MayTraverse(Vector3 from,Vector3 to,float? healthFraction,int team,IReadOnlyList<TrooperObservation> grounded,IReadOnlyList<LaneStructure> structures,bool outsideOnly=false)
    {
        foreach(var structure in structures)
        {
            var delta=to-from;float r=Range(structure,outsideOnly)+(outsideOnly?100:0),start=Vector3.DistanceSquared(from,structure.Position);
            if(start<=r*r && !MayOccupyOne(from,healthFraction,team,grounded,structure,outsideOnly))
            {
                if(Vector3.Dot(from-structure.Position,delta)<0 || Vector3.DistanceSquared(to,structure.Position)<=start)return false;
                continue; // escaping increases distance all along this segment
            }
            float t=delta.LengthSquared()>0?Math.Clamp(Vector3.Dot(structure.Position-from,delta)/delta.LengthSquared(),0,1):0;
            if(!MayOccupyOne(from+t*delta,healthFraction,team,grounded,structure,outsideOnly))return false;
        }
        return true;
    }
    public static Vector3 ClampFromPin(Vector3 pin,Vector3 goal,IReadOnlyList<LaneStructure> structures)
    {
        var delta=goal-pin;float length=delta.Length(),best=1,a=delta.LengthSquared();if(length<.01f)return goal;
        foreach(var structure in structures)
        {
            float radius=Range(structure)+125; // +100 exclusion plus25 follower-arrival goal margin
            var offset=pin-structure.Position;float c=offset.LengthSquared()-radius*radius;
            if(c<=0)return pin;
            float b=Vector3.Dot(offset,delta),discriminant=b*b-a*c;
            if(discriminant<0)continue;
            float entry=(-b-MathF.Sqrt(discriminant))/a;
            if(entry>=0 && entry<=best)best=MathF.Max(0,entry-1/length);
        }
        return pin+delta*best;
    }
    public static bool MayOccupy(Vector3 point,float? healthFraction,int team,IReadOnlyList<TrooperObservation> grounded,IReadOnlyList<LaneStructure> structures,bool outsideOnly=false)
    {
        foreach(var structure in structures)if(!MayOccupyOne(point,healthFraction,team,grounded,structure,outsideOnly))return false;
        return true;
    }
    private static bool MayOccupyOne(Vector3 point,float? healthFraction,int team,IReadOnlyList<TrooperObservation> grounded,LaneStructure structure,bool outsideOnly)
    {
        float range=Range(structure,outsideOnly)+(outsideOnly?100:0),distance=Vector3.DistanceSquared(point,structure.Position);
        if(distance>range*range)return true;
        if(outsideOnly)return false;
        if(healthFraction is not >=.5f || !float.IsFinite(healthFraction.Value))return false;
        int cover=0;
        foreach(var t in grounded)
            if(t.Team==team && t.Alive && !t.Dormant && Vector3.DistanceSquared(t.Position,structure.Position)<distance && Vector3.DistanceSquared(t.Position,structure.Position)<=range*range && ++cover>=3)return true;
        return false;
    }
}
