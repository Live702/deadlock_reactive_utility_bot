using System.Numerics;
namespace MetaBot.Model;
public static class StructureSafetyRules
{
    public const float UnknownRange=1100;
    public static float Range(LaneStructure structure)=>structure.Range is >0 && float.IsFinite(structure.Range.Value)?structure.Range.Value:UnknownRange;
    public static bool MayTraverse(Vector3 from,Vector3 to,float? healthFraction,int team,IReadOnlyList<TrooperObservation> grounded,IReadOnlyList<LaneStructure> structures)
    {
        foreach(var structure in structures)
        {
            var delta=to-from;float r=Range(structure),start=Vector3.DistanceSquared(from,structure.Position);
            if(start<=r*r && !MayOccupyOne(from,healthFraction,team,grounded,structure))
            {
                if(Vector3.Dot(from-structure.Position,delta)<0 || Vector3.DistanceSquared(to,structure.Position)<=start)return false;
                continue; // escaping increases distance all along this segment
            }
            float t=delta.LengthSquared()>0?Math.Clamp(Vector3.Dot(structure.Position-from,delta)/delta.LengthSquared(),0,1):0;
            if(!MayOccupyOne(from+t*delta,healthFraction,team,grounded,structure))return false;
        }
        return true;
    }
    public static bool MayOccupy(Vector3 point,float? healthFraction,int team,IReadOnlyList<TrooperObservation> grounded,IReadOnlyList<LaneStructure> structures)
    {
        foreach(var structure in structures)if(!MayOccupyOne(point,healthFraction,team,grounded,structure))return false;
        return true;
    }
    private static bool MayOccupyOne(Vector3 point,float? healthFraction,int team,IReadOnlyList<TrooperObservation> grounded,LaneStructure structure)
    {
        float range=Range(structure),distance=Vector3.DistanceSquared(point,structure.Position);
        if(distance>range*range)return true;
        if(healthFraction is not >=.5f || !float.IsFinite(healthFraction.Value))return false;
        int cover=0;
        foreach(var t in grounded)
            if(t.Team==team && t.Alive && !t.Dormant && Vector3.DistanceSquared(t.Position,structure.Position)<distance && Vector3.DistanceSquared(t.Position,structure.Position)<=range*range && ++cover>=3)return true;
        return false;
    }
}
