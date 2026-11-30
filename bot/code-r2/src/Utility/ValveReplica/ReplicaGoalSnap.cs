using System.Numerics;
namespace Bot.Utility.ValveReplica;
// N5_REPLICA_GOAL_NAV_SNAP (n2 07:43:44), the pure decision. DIAGNOSTIC, not Valve's snap: OFF returns the goal untouched and never calls the query;
// ON asks the nav query once and sends its point when it is finite, else keeps the pre-snap goal (snapNull).
public static class ReplicaGoalSnap
{
    public readonly record struct Result(Vector3 Sent,Vector3? Snapped,bool SnapNull,bool Queried);
    public static Result Resolve(Vector3 goal,bool enabled,Func<Vector3,Vector3?> nearest)
    {
        if(!enabled)return new(goal,null,false,false);
        var snapped=nearest(goal);
        bool usable=snapped is{} p&&float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
        return new(usable?snapped!.Value:goal,usable?snapped:null,!usable,true);
    }
}
