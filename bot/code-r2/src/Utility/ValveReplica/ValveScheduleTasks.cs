namespace Bot.Utility.ValveReplica;
// Schedule layer (n6): the ordered task list of every schedule, as DATA from n8's 6872 classification
// (binary/schedule-classification-6872-n8/bot-schedule-registration-groups.json; bot loader 0x832360, generic loader
// 0x6e3360). Keyed by n4's ValveSchedule. 6882 confirmation pending n8. No decompiled code copied.
public enum ValveTask
{
    Wait, BotMoveWithoutGoal, BotGetPathToEnemy, WaitForMovement, BotAimAbility, BotUseAbility, BotGetPathToTarget,
    BotStopZiplining, BotGetPathToLocation, BotWaitForMovementToUseZipline, BotExecuteZiplineAbility, BotWaitZipliningAttack,
    BotWaitMovementRetreat, BotPickupIdol, BotTestTask, BotTestEndSchedule, GetPathToLastPosition
}
public static class ValveScheduleTasks
{
    public static readonly IReadOnlyDictionary<ValveSchedule,ValveTask[]> Tasks=new Dictionary<ValveSchedule,ValveTask[]>
    {
        [ValveSchedule.Idle]=[ValveTask.Wait],
        [ValveSchedule.WaitForReevaluate]=[ValveTask.BotMoveWithoutGoal],
        [ValveSchedule.MoveWithoutGoal]=[ValveTask.BotMoveWithoutGoal],
        [ValveSchedule.AttackEnemy]=[ValveTask.BotGetPathToEnemy,ValveTask.WaitForMovement],
        [ValveSchedule.UseAbility]=[ValveTask.BotAimAbility,ValveTask.BotUseAbility],
        [ValveSchedule.DefendObjective]=[ValveTask.BotGetPathToTarget,ValveTask.WaitForMovement],
        [ValveSchedule.DefendBase]=[ValveTask.BotStopZiplining,ValveTask.BotGetPathToTarget,ValveTask.WaitForMovement],
        [ValveSchedule.UseZiplineFromBase]=[ValveTask.BotGetPathToLocation,ValveTask.BotWaitForMovementToUseZipline,ValveTask.BotExecuteZiplineAbility],
        [ValveSchedule.Ziplining]=[ValveTask.BotWaitZipliningAttack],
        [ValveSchedule.RetreatWalk]=[ValveTask.BotGetPathToLocation,ValveTask.BotWaitMovementRetreat],
        [ValveSchedule.RetreatZipline]=[ValveTask.BotGetPathToLocation,ValveTask.BotWaitForMovementToUseZipline,ValveTask.BotExecuteZiplineAbility],
        [ValveSchedule.PushLane]=[ValveTask.BotGetPathToLocation,ValveTask.WaitForMovement],
        [ValveSchedule.RetrieveIdol]=[ValveTask.BotGetPathToTarget,ValveTask.WaitForMovement,ValveTask.BotPickupIdol],
        [ValveSchedule.ReturnIdol]=[ValveTask.BotGetPathToTarget,ValveTask.WaitForMovement],
        [ValveSchedule.TakeoverSupportAlly]=[ValveTask.BotGetPathToTarget,ValveTask.WaitForMovement],
        [ValveSchedule.TestSchedule]=[ValveTask.BotTestTask,ValveTask.WaitForMovement,ValveTask.BotTestEndSchedule],
        [ValveSchedule.TestIdle]=[ValveTask.Wait,ValveTask.BotTestEndSchedule],
        [ValveSchedule.ForcedGo]=[ValveTask.GetPathToLastPosition,ValveTask.WaitForMovement],
        [ValveSchedule.Fail]=[],
    };
}
