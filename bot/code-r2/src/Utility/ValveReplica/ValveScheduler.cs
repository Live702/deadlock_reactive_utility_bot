namespace Bot.Utility.ValveReplica;
// The CAI scheduling loop (public Source CAI semantics; n6), with n8's 13:29 cadence decode (element 2):
//  - a schedule is an ordered task list (ValveSchedules.Tasks);
//  - each tick the current task reports Running / Complete / Failed (the host's executors do the work);
//  - Complete advances to the next task; completing the last task ends the schedule (Completed);
//  - Failed ends it (Failed) and the next schedule is SCHED_FAIL, which selects again on its next evaluation;
//  - a condition in the CURRENT schedule's interrupt set ends it early (Interrupted);
//  - whenever a schedule ends, SelectSchedule (the ladder) picks the next one.
// There is NO timer-driven re-selection, and no re-selection on HP, enemy or danger change mid-schedule (n8 13:29). That
// is Valve's commitment: a leg runs to arrival unless an interrupt in its set fires. Reproduced literally: the
// scheduler has no time-based end at all.
// Two declared host-side deviations, both default OFF and both set by the host (ReplicaControl), neither a Valve behaviour:
//  - CollapseCompletedTasks (N5_REPLICA_ARRIVAL_COMPLETES): when the decoded task inputs show the remaining tasks also complete, they complete in one step;
//  - HostCompleteEndsSchedule (N5_REPLICA_YIELD_ENDS): a host Complete on a Yield ends the whole schedule, not one task of it.
// Both exist because WouldEnd is true only on the LAST task, so a multi-task schedule whose end the host decides would otherwise never end.
public enum ValveTaskStatus { Running, Complete, Failed }
public enum ValveScheduleEnd { None, Completed, Failed, Interrupted }
// Condition bits (n8 13:29; names from their initializers). HealthCritical, ObjectiveLost and OutOfAmmo appear in
// interrupt sets but have NO setter on 6882: ValveConditions.Gather never raises them.
[Flags] public enum ValveCondition : ulong
{
    None=0, Reevaluate=1, ZiplineUsable=2, Silenced=4, HoldingIdol=8, HealthCritical=16, ObjectiveLost=32, OutOfAmmo=64
}
// GatherConditions (0x8256c0, every think), from host facts.
//  REEVALUATE: the brain reevaluate flag is pending and the pawn is NOT ground- (42) or air-dashing (47). While dashing
//  the flag stays pending and fires after the dash. Once raised, the flag is consumed (the host clears it).
//  ZIPLINE_USABLE: 0x3bfbc0(pawn) == 0 (read as the zipline ability ready; host fact). SILENCED: modifier state 17.
//  HOLDING_IDOL: modifier state 155.
// Brain +0x1898 (n4): raised by every ability pick (spec 7) and two undecoded writers; the host passes Pending into
// ValveConditionFacts.ReevaluatePending and calls Consume() when Gather reports reevaluateConsumed.
public sealed class ValveReevaluateFlag
{
    public bool Pending {get;private set;}
    public void Raise()=>Pending=true;
    public void Consume(bool consumed){if(consumed)Pending=false;}
}
public readonly record struct ValveConditionFacts(bool ReevaluatePending,bool GroundDashing,bool AirDashing,bool? ZiplineUsable,bool? Silenced,bool? HoldingIdol);
public static class ValveConditions
{
    // N5_REPLICA_ZIPLINE_CONDITION_ALIGN (n2 09:56:39), OURS, a declared deviation: Valve raises the interrupt from usable alone (n8 09:55:35, level); this raises it only
    // when usable AND node AND reachable. Unknown usable stays unknown; a missing node or reachability does not raise.
    public static bool? GatedZiplineUsable(bool? usable,bool? nodeFound,bool? reachable)=>usable==true?nodeFound==true&&reachable==true:usable;
    public static ValveCondition Gather(in ValveConditionFacts f,out bool reevaluateConsumed)
    {
        var c=ValveCondition.None;
        reevaluateConsumed=f.ReevaluatePending&&!f.GroundDashing&&!f.AirDashing;
        if(reevaluateConsumed)c|=ValveCondition.Reevaluate;
        if(f.ZiplineUsable==true)c|=ValveCondition.ZiplineUsable;
        if(f.Silenced==true)c|=ValveCondition.Silenced;
        if(f.HoldingIdol==true)c|=ValveCondition.HoldingIdol;
        return c; // HealthCritical / ObjectiveLost / OutOfAmmo: no setter on 6882
    }
}
public readonly record struct ValveSchedulerStep(ValveSchedule Schedule,int TaskIndex,ValveTask? Task,ValveScheduleEnd Ended,ValveSchedule Previous,string Rule)
{
    // why this tick re-selected (n2 18:22): FirstSelection / Completed / IdleWait2s / Interrupt:<conditions> / TaskFailed / AfterFail
    public string? Cause{get;init;}
}

// I-10 (n8 18:53): PUSH_LANE's task semantics. GET_PATH_TO_LOCATION (tolerance 100): success with NO path when the pawn is
// already within 100 u (3-D, decoded at task start, 0x809110); otherwise it completes when the path is BUILT (a host fact)
// and fails when the build fails. WAIT_FOR_MOVEMENT: completes on arrival within 100 u (3-D; the navigator's per-tick test is
// n8's I-10, read as the same tolerance). Unknown inputs keep the task Running (never a guessed completion).
public readonly record struct ValveTaskInputs(System.Numerics.Vector3? Goal,System.Numerics.Vector3 Pawn,bool? PathBuilt);
public static class ValveTaskSemantics
{
    public const float PushLaneTolerance=100f;
    public static ValveTaskStatus? Status(ValveSchedule s,ValveTask t,in ValveTaskInputs x)
    {
        if(s!=ValveSchedule.BotPushLane||x.Goal is not{} g)return null;          // not covered here: the host's status stands
        bool within=System.Numerics.Vector3.Distance(x.Pawn,g)<PushLaneTolerance;
        return t switch
        {
            ValveTask.BotGetPathToLocation=>within?ValveTaskStatus.Complete:x.PathBuilt switch{true=>ValveTaskStatus.Complete,false=>ValveTaskStatus.Failed,_=>ValveTaskStatus.Running},
            ValveTask.WaitForMovement=>within?ValveTaskStatus.Complete:ValveTaskStatus.Running,
            _=>null,
        };
    }
}
public sealed class ValveScheduler
{
    readonly ValveScheduleLadder ladder;readonly IReadOnlyDictionary<ValveSchedule,ValveCondition> interrupts;
    public ValveSchedule Current{get;private set;}=ValveSchedule.None;
    public int TaskIndex{get;private set;}
    public double StartedAt{get;private set;}=double.NaN;
    public string Rule{get;private set;}="";
    public bool RetreatLatch{get;private set;} // brain +0x1720: set by the retreat rule (8), cleared by zipline-from-base (12)
    // interrupts: the per-schedule interrupt sets; default = ValveSchedules.Interrupts (loader 0x832d00).
    public ValveScheduler(ValveScheduleLadder ladder,IReadOnlyDictionary<ValveSchedule,ValveCondition>? interrupts=null)
    {this.ladder=ladder;this.interrupts=interrupts??ValveSchedules.Interrupts;}
    public ValveTask? CurrentTask=>ValveSchedules.Tasks.TryGetValue(Current,out var t)&&TaskIndex<t.Length?t[TaskIndex]:null;
    // n8 18:23: SCHED_BOT_IDLE = TASK_WAIT 2.0 s (+ COND_BOT_REEVALUATE). The scheduler runs that decoded TASK_WAIT itself:
    // it completes 2.0 s after the task began. This is a TASK duration, not a timed re-selection: the schedule ends only
    // because its last task completed, exactly as in the CAI.
    public const double IdleWaitSeconds=2.0;
    public double TaskStartedAt{get;private set;}=double.NaN;
    public string LastCause{get;private set;}="";
    // N5_REPLICA_ARRIVAL_COMPLETES (default OFF, n2 08:41:49): without this a two-task schedule (PUSH_LANE = GET_PATH, WAIT_FOR_MOVEMENT) never ends by arrival, because
    // WouldEnd is false on a non-last task and Tick only runs on frames WouldEnd says yes, so TaskIndex never advances. ON: when the decoded task inputs show the
    // remaining tasks also complete (arrival inside the tolerance completes every PUSH_LANE task), they complete in the same step. Declared collapse, not a native timing.
    public bool CollapseCompletedTasks{get;set;}
    // N5_REPLICA_YIELD_ENDS (default OFF, n2 09:14:02): a Yield order's Complete (YieldWait elapsed, or native moved) is the HOST's end of the whole schedule, not one task of a
    // multi-task schedule (SCHED_BOT_USE_ABILITY = AIM, USE). Without it WouldEnd is false on the first task, Tick never runs and the Yield holds until death.
    // The host sets it only while its order is a Yield.
    public bool HostCompleteEndsSchedule{get;set;}
    bool RestComplete(in ValveTaskInputs ti)
    {
        if(!ValveSchedules.Tasks.TryGetValue(Current,out var t))return false;
        for(int i=TaskIndex+1;i<t.Length;i++)if(ValveTaskSemantics.Status(Current,t[i],ti)!=ValveTaskStatus.Complete)return false;
        return true;
    }

    // One tick: apply the current task's status and the live conditions, then re-select if the schedule ended.
    public ValveSchedulerStep Tick(double now,ValveTaskStatus status,ValveCondition conditions,ValveBrainFacts facts,ValveTaskInputs? task=null)
    {
        // I-10: PUSH_LANE's decoded task semantics replace the host's Running or Complete when the task inputs are given; a host Failed stands.
        if(status!=ValveTaskStatus.Failed&&task is{} ti&&CurrentTask is{} ct&&ValveTaskSemantics.Status(Current,ct,ti) is{} decoded)status=decoded;   // a host Failed (the control's timeout, a refusal) is never overwritten by the decode (n2 06:47)
        var previous=Current;var ended=ValveScheduleEnd.None;string cause="";
        // The decoded TASK_WAIT of SCHED_BOT_IDLE: its status comes from its own 2.0 s timer, not from the host.
        if(Current==ValveSchedule.BotIdle&&CurrentTask==ValveTask.Wait)status=now-TaskStartedAt>=IdleWaitSeconds?ValveTaskStatus.Complete:ValveTaskStatus.Running;
        if(Current==ValveSchedule.None){ended=ValveScheduleEnd.Completed;cause="FirstSelection";} // first tick: select
        else if(Current==ValveSchedule.Fail){ended=ValveScheduleEnd.Completed;cause="AfterFail";}
        else if(interrupts.TryGetValue(Current,out var mask)&&(mask&conditions)!=0){ended=ValveScheduleEnd.Interrupted;cause="Interrupt:"+(mask&conditions);}
        else if(status==ValveTaskStatus.Failed){ended=ValveScheduleEnd.Failed;cause="TaskFailed";}
        else if(status==ValveTaskStatus.Complete)
        {
            var finished=CurrentTask;TaskIndex++;TaskStartedAt=now;
            if(HostCompleteEndsSchedule&&ValveSchedules.Tasks.TryGetValue(Current,out var all))TaskIndex=all.Length;
            if(CollapseCompletedTasks&&task is{} cti&&ValveSchedules.Tasks.TryGetValue(Current,out var ct2))
                while(TaskIndex<ct2.Length&&ValveTaskSemantics.Status(Current,ct2[TaskIndex],cti)==ValveTaskStatus.Complete)TaskIndex++;
            if(!ValveSchedules.Tasks.TryGetValue(Current,out var t)||TaskIndex>=t.Length)
            {ended=ValveScheduleEnd.Completed;cause=Current==ValveSchedule.BotIdle&&finished==ValveTask.Wait?"IdleWait2s":"Completed";}
        }
        if(ended==ValveScheduleEnd.Failed)Begin(ValveSchedule.Fail,now,"TaskFailed");
        else if(ended!=ValveScheduleEnd.None)
        {
            var pick=ladder.Select(facts);Begin(pick.Schedule,now,pick.Rule);
            if(pick.Latch==ValveLatch.Set)RetreatLatch=true;else if(pick.Latch==ValveLatch.Cleared)RetreatLatch=false;
        }
        if(ended!=ValveScheduleEnd.None)LastCause=cause;
        return new(Current,TaskIndex,CurrentTask,ended,previous,Rule){Cause=ended==ValveScheduleEnd.None?null:cause};
    }
    // REPLICA_CONTROL (n6): would Tick(now,status,conditions,...) end the schedule this frame? A pure peek with the same ladder
    // of causes as Tick (first selection, after-fail, interrupt, failed task, last task complete), so a host can run the costly
    // think only on the frames that re-select. Failed ends the schedule (the next schedule is SCHED_FAIL, selected again on the
    // frame after), so it counts as an end here too. Changes no state.
    public bool WouldEnd(double now,ValveTaskStatus status,ValveCondition conditions,ValveTaskInputs? task=null)
    {
        if(status!=ValveTaskStatus.Failed&&task is{} ti&&CurrentTask is{} ct&&ValveTaskSemantics.Status(Current,ct,ti) is{} decoded)status=decoded;   // a host Failed (the control's timeout, a refusal) is never overwritten by the decode (n2 06:47)
        if(Current==ValveSchedule.BotIdle&&CurrentTask==ValveTask.Wait)status=now-TaskStartedAt>=IdleWaitSeconds?ValveTaskStatus.Complete:ValveTaskStatus.Running;
        if(Current==ValveSchedule.None||Current==ValveSchedule.Fail)return true;
        if(interrupts.TryGetValue(Current,out var mask)&&(mask&conditions)!=0)return true;
        if(status==ValveTaskStatus.Failed)return true;
        if(status!=ValveTaskStatus.Complete)return false;
        if(!ValveSchedules.Tasks.TryGetValue(Current,out var t)||TaskIndex+1>=t.Length)return true;
        return HostCompleteEndsSchedule||CollapseCompletedTasks&&task is{} wti&&RestComplete(wti);
    }
    void Begin(ValveSchedule s,double now,string rule){Current=s;TaskIndex=0;StartedAt=now;TaskStartedAt=now;Rule=rule;}
}
