using System.Numerics;
namespace Bot.Utility.ValveReplica;
// n2 R5 (06:47 and 06:51): ValveScheduler replaces the host's task status with the DECODED PUSH_LANE status whenever task inputs are given
// (I-10), and that decode answers Running until the bot is within 100 u. So a host Failed (the declared 120 s MOVE timeout, or the movement
// executor's NativeRefused) was overwritten and the order held for the whole life. A host Failed must survive the decode: while it stands there
// are no task inputs, the scheduler keeps the host status and ends the schedule as TaskFailed.
public static class ReplicaMoveFailure
{
    public static ValveTaskInputs? Inputs(ValveControlOrder? order,ValveTaskStatus host,Vector3 pawn)
        =>host==ValveTaskStatus.Failed?null:order is{Action:ValveControlAction.Move,Goal:{} g}?new ValveTaskInputs(g,pawn,null):null;
}
