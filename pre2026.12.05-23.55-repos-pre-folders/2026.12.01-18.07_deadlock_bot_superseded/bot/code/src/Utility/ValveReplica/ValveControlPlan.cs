using System.Numerics;
namespace Bot.Utility.ValveReplica;
// REPLICA_CONTROL (n6; design 2026.11.30-05.33_plan_replica-control-design.md). PURE: maps the replica's chosen schedule
// and the HOSTED goal points to one order for the host to apply. It reads no game state and holds no state of its own.
// Valve behaviour mirrored: SCHED_BOT_PUSH_LANE and SCHED_BOT_RETREAT_WALK travel to a goal point; SCHED_BOT_IDLE / WAIT_FOR_REEVALUATE / SCHED_FAIL ask for no travel.
//  MOVE  - the replica's goal point drives the bot (the host hands it to the movement delegation).
//  HOLD  - the replica's schedule asks for no travel (idle / wait / fail); the host releases its move request.
//  YIELD - the replica does not host what this schedule needs (a goal point, an ability, a zipline or idol execution, or Valve's own
//          MOVE_WITHOUT_GOAL walk), so the host releases its request and leaves Valve's native brain in control, logged with the cause.
public enum ValveControlAction : byte { Move, Hold, Yield }
public readonly record struct ValveControlGoals(Vector3? PushGoal,Vector3? RetreatHome);
public readonly record struct ValveControlOrder(ValveControlAction Action,ValveSchedule Schedule,string Rule,Vector3? Goal,uint? Enemy,string Cause);
public static class ValveControlPlan
{
    // The schedules that ask for no travel. A schedule with a hosted goal is handled in Plan's switch; every other schedule yields (the default arm).
    static readonly HashSet<ValveSchedule> HoldSchedules=[ValveSchedule.None,ValveSchedule.BotIdle,ValveSchedule.WaitForReevaluate,ValveSchedule.Fail];
    // schedule/rule: the replica's current schedule and the ladder rule that chose it. goals: the hosted goal points (null or unusable = not hosted).
    // enemy: the replica's own enemy pick, carried on the order for the aim path. The Cause string names why the action was chosen.
    public static ValveControlOrder Plan(ValveSchedule schedule,string rule,in ValveControlGoals goals,uint? enemy)
    {
        ValveControlOrder Make(ValveControlAction a,Vector3? g,string c)=>new(a,schedule,rule,g,enemy,c);
        if(HoldSchedules.Contains(schedule))return Make(ValveControlAction.Hold,null,"NoTravel");
        switch(schedule)
        {
            // MOVE_WITHOUT_GOAL travels (Valve walks with no goal point); the replica hosts no such goal, so it yields, never holds (n2 05:38).
            case ValveSchedule.MoveWithoutGoal:
                return Make(ValveControlAction.Yield,null,"MoveWithoutGoalTravels");
            case ValveSchedule.BotPushLane:
                return goals.PushGoal is{} p&&Usable(p)?Make(ValveControlAction.Move,p,"PushGoalHosted"):Make(ValveControlAction.Yield,null,"PushGoalUnhosted");
            case ValveSchedule.BotRetreatWalk:
                return goals.RetreatHome is{} h&&Usable(h)?Make(ValveControlAction.Move,h,"RetreatHomeHosted"):Make(ValveControlAction.Yield,null,"RetreatHomeUnhosted");
            default:
                return Make(ValveControlAction.Yield,null,"NotHosted:"+schedule);
        }
    }
    // A goal is usable when finite and not the zero or default vector, which is what an unhosted or failed read looks like (n2 05:38).
    static bool Usable(Vector3 v)=>float.IsFinite(v.X)&&float.IsFinite(v.Y)&&float.IsFinite(v.Z)&&v!=Vector3.Zero;
}
