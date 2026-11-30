using System.Numerics;
namespace Bot.Utility.ValveReplica;
// A running PUSH_LANE MOVE re-reads the replica's own lane goal this often (DECLARED, not decoded). Without it the goal stays the point chosen
// at the first selection (about 6 s in, creeps not out, spawn-side); the executor arrives, holds, and Valve's native schedule walks the lane.
public static class ReplicaGoalRefresh
{
    public const double Seconds=1.0;
    public const float LogMinimum=50f;
    // Only a PUSH_LANE MOVE refreshes (the retreat goal is a fixed home point); the schedule is never re-selected.
    public static bool Due(ValveControlOrder? order,double goalAt,double now)
        =>order is{Action:ValveControlAction.Move,Schedule:ValveSchedule.BotPushLane}&&now-goalAt>=Seconds;
    // The refreshed order, or null when the new plan is not a MOVE with a finite goal (the old goal then stays).
    public static ValveControlOrder? Accept(ValveControlOrder plan)
        =>plan.Action==ValveControlAction.Move&&plan.Goal is{} g&&float.IsFinite(g.X+g.Y+g.Z)?plan:null;
    // The change-only row payload: null when the goal moved less than LogMinimum.
    public static object? Row(uint actor,uint life,int tick,double now,Vector3 from,Vector3 to,int refreshes,int goalMoves,string schedule)
    {
        float moved=Vector3.Distance(from,to);
        return moved<LogMinimum?null:new{actor,life,tick,time=ReplicaRowJson.Fin(now),from=ReplicaRowJson.Fin3(from.X,from.Y,from.Z),to=ReplicaRowJson.Fin3(to.X,to.Y,to.Z),moved=ReplicaRowJson.Fin(moved),
            refreshes,goalMoves,schedule,assumption="GoalRefresh=1.0s(declared)"};
    }
}
