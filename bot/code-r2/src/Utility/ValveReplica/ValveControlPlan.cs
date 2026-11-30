using System.Numerics;
namespace Bot.Utility.ValveReplica;
// REPLICA_CONTROL, step 1 (n6; design 2026.11.30-05.33_plan_replica-control-design.md). PURE: maps the replica's chosen schedule
// and the HOSTED goal points to one order for the host to apply. It reads no game state and holds no state of its own.
//  MOVE  - the replica's goal point drives the bot (the host hands it to the movement delegation).
//  HOLD  - the replica's schedule asks for no travel (idle / wait / arrived); the host releases its move request.
//  YIELD - the replica does not yet host what this schedule needs (a goal point, an ability, a zipline or idol execution),
//          so the host releases its request and leaves Valve's native brain in control, logged with the cause. Never a literal.
public enum ValveControlAction : byte { Move, Hold, Yield }
public readonly record struct ValveControlGoals(Vector3? PushGoal,Vector3? RetreatHome);
public readonly record struct ValveControlOrder(ValveControlAction Action,ValveSchedule Schedule,string Rule,Vector3? Goal,uint? Enemy,string Cause);
public static class ValveControlPlan
{
    // The schedules the first demo controls with a hosted goal. Everything else is named here, once, so a reader sees it.
    static readonly HashSet<ValveSchedule> HoldSchedules=[ValveSchedule.None,ValveSchedule.BotIdle,ValveSchedule.WaitForReevaluate,ValveSchedule.Fail];
    // N5_REPLICA_ARRIVAL_COMPLETES (n1 08:55): after an arrival completed the Move, a fresh Move to the SAME stand (within Tolerance of the goal just arrived at) would make
    // the delegation walk back whenever native carries the pawn out of the release radius (the 250 u Resume). The replica has nothing to do there: it holds, releasing to native.
    // Declared rule, not a native timing. Any other order, or a different stand, passes through unchanged.
    public const float SameStandTolerance=100f;   // the replica's own PUSH_LANE tolerance (ValveTaskSemantics)
    public static ValveControlOrder AfterArrival(in ValveControlOrder next,Vector3 arrivedGoal)
        =>next.Action==ValveControlAction.Move&&next.Goal is{} g&&Vector3.Distance(g,arrivedGoal)<SameStandTolerance
            ?next with{Action=ValveControlAction.Hold,Goal=null,Cause="SameStandAfterArrival"}:next;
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
