using System.Numerics;
namespace MetaBot.Model;

// Shared by native setup and the retained-result replay. No native query here.
public static class FixedBirthSnapChecks
{
    public static string? Failure(Vector3 seed,Vector3? snap,LaneGeometry lane,int team,Vector3 guardian,ActorGroundReference ground,int laneId)
    {
        if(snap is not{} point)return "snap-unavailable";
        if(Vector3.Distance(point,seed)>50)return "snap-displacement-exceeds-50";
        if(!GroundHoldPolicy.Valid(lane.ProjectXY(point,team).Progress,lane.ProjectXY(guardian,team).Progress))return "own-side";
        if(ground.RailDistance(laneId,point)<=100)return "rail-clearance";
        if(MathF.Abs(point.Z-guardian.Z)>150)return "guardian-height";
        return null;
    }
}
