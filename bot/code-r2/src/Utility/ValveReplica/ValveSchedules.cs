namespace Bot.Utility.ValveReplica;
// N5_VALVE_REPLICA schedule VOCABULARY (owner n4 per n2 13:02; first authored by n6). DATA re-described from n8's 6872 schedule classification
// (2026.11.25-23.37_effort_native-bot-reuse/binary/schedule-classification-6872-n8/bot-schedule-registration-groups.json,
// bot loader RVA 0x832360; generic loader 0x6e3360 adds FAIL / FORCED_GO). No decompiled code is copied: these are the
// schedule names and their ordered task names, as data. 6882 confirmation of every list is pending n8.
public enum ValveTask
{
    Wait, BotMoveWithoutGoal, BotGetPathToEnemy, WaitForMovement, BotAimAbility, BotUseAbility, BotGetPathToTarget,
    BotStopZiplining, BotGetPathToLocation, BotWaitForMovementToUseZipline, BotExecuteZiplineAbility, BotWaitZipliningAttack,
    BotWaitMovementRetreat, BotPickupIdol, BotTestTask, BotTestEndSchedule, GetPathToLastPosition
}
public enum ValveSchedule
{
    None, BotIdle, WaitForReevaluate, MoveWithoutGoal, BotAttackEnemy, BotUseAbility, BotDefendObjective, BotDefendBase,
    BotUseZiplineFromBase, BotZiplining, BotRetreatWalk, BotRetreatZipline, BotPushLane, BotRetrieveIdol, BotReturnIdol,
    BotTakeoverSupportAlly, BotTestSchedule, BotTestIdle, Fail, ForcedGo,
    // In the 6872 SCHED_BOT_* classification, task lists not decoded (n4): no entry in Tasks.
    BotMoveToLocation, BotFutureIdle
}
public static class ValveSchedules
{
    // Ordered task lists per schedule (n8 6872 decode). FAIL's tasks are not listed in the decode; it is the terminal
    // failure schedule here and selects a new schedule on its next evaluation.
    public static readonly IReadOnlyDictionary<ValveSchedule,ValveTask[]> Tasks=new Dictionary<ValveSchedule,ValveTask[]>
    {
        [ValveSchedule.BotIdle]=[ValveTask.Wait],
        [ValveSchedule.WaitForReevaluate]=[ValveTask.BotMoveWithoutGoal],
        [ValveSchedule.MoveWithoutGoal]=[ValveTask.BotMoveWithoutGoal],
        [ValveSchedule.BotAttackEnemy]=[ValveTask.BotGetPathToEnemy,ValveTask.WaitForMovement],
        [ValveSchedule.BotUseAbility]=[ValveTask.BotAimAbility,ValveTask.BotUseAbility],
        [ValveSchedule.BotDefendObjective]=[ValveTask.BotGetPathToTarget,ValveTask.WaitForMovement],
        [ValveSchedule.BotDefendBase]=[ValveTask.BotStopZiplining,ValveTask.BotGetPathToTarget,ValveTask.WaitForMovement],
        [ValveSchedule.BotUseZiplineFromBase]=[ValveTask.BotGetPathToLocation,ValveTask.BotWaitForMovementToUseZipline,ValveTask.BotExecuteZiplineAbility],
        [ValveSchedule.BotZiplining]=[ValveTask.BotWaitZipliningAttack],
        [ValveSchedule.BotRetreatWalk]=[ValveTask.BotGetPathToLocation,ValveTask.BotWaitMovementRetreat],
        [ValveSchedule.BotRetreatZipline]=[ValveTask.BotGetPathToLocation,ValveTask.BotWaitForMovementToUseZipline,ValveTask.BotExecuteZiplineAbility],
        [ValveSchedule.BotPushLane]=[ValveTask.BotGetPathToLocation,ValveTask.WaitForMovement],
        [ValveSchedule.BotRetrieveIdol]=[ValveTask.BotGetPathToTarget,ValveTask.WaitForMovement,ValveTask.BotPickupIdol],
        [ValveSchedule.BotReturnIdol]=[ValveTask.BotGetPathToTarget,ValveTask.WaitForMovement],
        [ValveSchedule.BotTakeoverSupportAlly]=[ValveTask.BotGetPathToTarget,ValveTask.WaitForMovement],
        [ValveSchedule.BotTestSchedule]=[ValveTask.BotTestTask,ValveTask.WaitForMovement,ValveTask.BotTestEndSchedule],
        [ValveSchedule.BotTestIdle]=[ValveTask.Wait,ValveTask.BotTestEndSchedule],
        [ValveSchedule.ForcedGo]=[ValveTask.GetPathToLastPosition,ValveTask.WaitForMovement],
        [ValveSchedule.Fail]=[],
    };
    // Native names, for receipts and for SetSchedule-name parity.
    public static string NativeName(ValveSchedule s)=>s switch
    {
        ValveSchedule.WaitForReevaluate=>"SCHED_WAIT_FOR_REEVALUATE",ValveSchedule.MoveWithoutGoal=>"SCHED_MOVE_WITHOUT_GOAL",
        ValveSchedule.Fail=>"SCHED_FAIL",ValveSchedule.ForcedGo=>"SCHED_FORCED_GO",ValveSchedule.None=>"",
        _=>"SCHED_BOT_"+System.Text.RegularExpressions.Regex.Replace(s.ToString()[3..],"(?<=[a-z])(?=[A-Z])","_").ToUpperInvariant()
    };
    public static ValveSchedule FromNative(string? name)
    {
        if(string.IsNullOrEmpty(name))return ValveSchedule.None;
        foreach(var s in Enum.GetValues<ValveSchedule>())
            if(s!=ValveSchedule.None&&(NativeName(s)==name||NativeName(s)=="SCHED_BOT_"+name||NativeName(s)=="SCHED_"+name))return s;
        return ValveSchedule.None;
    }
    // Run 106 native schedule tally (evidence/n7-brain-off-checklist/run106-native-schedule-tally.txt, via n8 12:50).
    public static readonly IReadOnlyDictionary<ValveSchedule,int> Run106Tally=new Dictionary<ValveSchedule,int>
    {
        [ValveSchedule.ForcedGo]=20598,[ValveSchedule.BotPushLane]=6335,[ValveSchedule.MoveWithoutGoal]=4079,[ValveSchedule.BotRetrieveIdol]=270,
        [ValveSchedule.BotReturnIdol]=212,[ValveSchedule.BotUseAbility]=199,[ValveSchedule.BotDefendBase]=102,[ValveSchedule.BotZiplining]=98,
        [ValveSchedule.BotRetreatZipline]=89,[ValveSchedule.BotIdle]=38,[ValveSchedule.BotUseZiplineFromBase]=33,[ValveSchedule.BotRetreatWalk]=24,
    };
    // Interrupt set per schedule (loader 0x832d00; n8 13:29), owner n4; equal to n6's ValveReselectionTests.Spec. FORCED_GO
    // and FAIL: none. HEALTH_CRITICAL, OBJECTIVE_LOST and OUT_OF_AMMO are listed but never set for bots on 6882.
    public static readonly IReadOnlyDictionary<ValveSchedule,ValveCondition> Interrupts=new Dictionary<ValveSchedule,ValveCondition>
    {
        [ValveSchedule.BotIdle]=ValveCondition.Reevaluate,[ValveSchedule.BotAttackEnemy]=ValveCondition.Reevaluate,
        [ValveSchedule.BotUseAbility]=ValveCondition.Reevaluate,[ValveSchedule.BotUseZiplineFromBase]=ValveCondition.Reevaluate,
        [ValveSchedule.BotZiplining]=ValveCondition.Reevaluate,[ValveSchedule.BotRetreatZipline]=ValveCondition.Reevaluate,
        [ValveSchedule.BotPushLane]=ValveCondition.Reevaluate,[ValveSchedule.BotTakeoverSupportAlly]=ValveCondition.Reevaluate,
        [ValveSchedule.BotDefendBase]=ValveCondition.Reevaluate|ValveCondition.ObjectiveLost,
        [ValveSchedule.BotDefendObjective]=ValveCondition.Reevaluate|ValveCondition.ObjectiveLost,
        [ValveSchedule.BotRetreatWalk]=ValveCondition.Reevaluate|ValveCondition.ZiplineUsable,
        [ValveSchedule.BotRetrieveIdol]=ValveCondition.Reevaluate|ValveCondition.ObjectiveLost|ValveCondition.HoldingIdol,
        [ValveSchedule.BotReturnIdol]=ValveCondition.Reevaluate|ValveCondition.HealthCritical,
        [ValveSchedule.WaitForReevaluate]=ValveCondition.None,[ValveSchedule.MoveWithoutGoal]=ValveCondition.None,
        [ValveSchedule.BotTestSchedule]=ValveCondition.Reevaluate|ValveCondition.OutOfAmmo,
        [ValveSchedule.BotTestIdle]=ValveCondition.Reevaluate|ValveCondition.ObjectiveLost,
    };
}
