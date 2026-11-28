namespace Bot.Utility.ValveReplica;
// The CAI scheduling loop as re-described for the replica (public Source CAI semantics, n6):
//  - a schedule is an ordered task list (ValveSchedules.Tasks);
//  - each tick the current task reports Running / Complete / Failed (the host's executors do the work);
//  - Complete advances to the next task; completing the last task ends the schedule (Completed);
//  - Failed ends it (Failed) and the next schedule is SCHED_FAIL, which selects again on its next evaluation;
//  - an interrupt condition from the schedule's interrupt set ends it early (Interrupted);
//  - whenever a schedule ends, SelectSchedule (the ladder) picks the next one.
// Element 2 (n8 13:29): re-selection is EVENT-DRIVEN, never timed. The interrupt sets are ValveSchedules.Interrupts
// (loader 0x832d00), used by default. reevaluateSeconds remains only as a test hook and defaults to 0 (off).
public enum ValveTaskStatus { Running, Complete, Failed }
public enum ValveScheduleEnd { None, Completed, Failed, Interrupted, Reevaluated }
// Element 2 (n8 13:29 spec "re-selection cadence", from the prose): the bot conditions, defined ONCE here.
[Flags] public enum ValveCondition : ulong
{
    None=0, Reevaluate=1, ZiplineUsable=2, Silenced=4, HoldingIdol=8,
    HealthCritical=16, ObjectiveLost=32, OutOfAmmo=64, // no setter found on 6882: never raised for bots (n8)
}
// GatherConditions (0x8256c0, every think): the conditions the bot raises from its own state.
public static class ValveGatherConditions
{
    public const ValveCondition NeverSetOn6882=ValveCondition.HealthCritical|ValveCondition.ObjectiveLost|ValveCondition.OutOfAmmo;
    // ziplineReady: the 0x3bfbc0 read (inference: zipline ability ready); null = Unknown -> not raised (fail closed).
    public static ValveCondition Gather(ValveReevaluateFlag flag,bool groundOrAirDashing,bool? ziplineReady,bool silenced,bool holdingIdol)
    {
        var c=ValveCondition.None;
        if(flag.Apply(groundOrAirDashing))c|=ValveCondition.Reevaluate;
        if(ziplineReady==true)c|=ValveCondition.ZiplineUsable;
        if(silenced)c|=ValveCondition.Silenced;
        if(holdingIdol)c|=ValveCondition.HoldingIdol;
        return c;
    }
}
// Brain +0x1898. Raised by the ability chooser on each pick (and two undecoded writers); applied as COND_BOT_REEVALUATE
// only when the pawn is NOT ground- or air-dashing (states 42 / 47), then cleared. While dashing it stays pending.
public sealed class ValveReevaluateFlag
{
    public bool Pending {get;private set;}
    public void Raise()=>Pending=true;
    public bool Apply(bool dashing){if(!Pending||dashing)return false;Pending=false;return true;}
}
public readonly record struct ValveSchedulerStep(ValveSchedule Schedule,int TaskIndex,ValveTask? Task,ValveScheduleEnd Ended,ValveSchedule Previous,string Rule);

public sealed class ValveScheduler
{
    readonly ValveScheduleLadder ladder;readonly IReadOnlyDictionary<ValveSchedule,ValveCondition> interrupts;readonly double reevaluateSeconds;
    public ValveSchedule Current{get;private set;}=ValveSchedule.None;
    public int TaskIndex{get;private set;}
    public double StartedAt{get;private set;}=double.NaN;
    public string Rule{get;private set;}="";
    public bool RetreatLatch{get;private set;} // brain +0x1720: set by the retreat rule (8), cleared by zipline-from-base (12)
    // reevaluateSeconds: <= 0 disables timed re-selection (only completion / failure / interrupt re-select).
    public ValveScheduler(ValveScheduleLadder ladder,IReadOnlyDictionary<ValveSchedule,ValveCondition>? interrupts=null,double reevaluateSeconds=0)
    {this.ladder=ladder;this.interrupts=interrupts??ValveSchedules.Interrupts;this.reevaluateSeconds=reevaluateSeconds;}
    public ValveTask? CurrentTask=>ValveSchedules.Tasks.TryGetValue(Current,out var t)&&TaskIndex<t.Length?t[TaskIndex]:null;

    // One tick: apply the current task's status and the live conditions, then re-select if the schedule ended.
    public ValveSchedulerStep Tick(double now,ValveTaskStatus status,ValveCondition conditions,ValveBrainFacts facts)
    {
        var previous=Current;var ended=ValveScheduleEnd.None;
        if(Current==ValveSchedule.None)ended=ValveScheduleEnd.Completed; // first tick: select
        else if(Current==ValveSchedule.Fail)ended=ValveScheduleEnd.Completed;
        else if(interrupts.TryGetValue(Current,out var mask)&&(mask&conditions)!=0)ended=ValveScheduleEnd.Interrupted;
        else if(status==ValveTaskStatus.Failed)ended=ValveScheduleEnd.Failed;
        else if(status==ValveTaskStatus.Complete)
        {
            TaskIndex++;
            if(!ValveSchedules.Tasks.TryGetValue(Current,out var t)||TaskIndex>=t.Length)ended=ValveScheduleEnd.Completed;
        }
        if(ended==ValveScheduleEnd.None&&reevaluateSeconds>0&&double.IsFinite(StartedAt)&&now-StartedAt>=reevaluateSeconds)ended=ValveScheduleEnd.Reevaluated;
        if(ended==ValveScheduleEnd.Failed)Begin(ValveSchedule.Fail,now,"TaskFailed");
        else if(ended!=ValveScheduleEnd.None)
        {
            var pick=ladder.Select(facts);Begin(pick.Schedule,now,pick.Rule);
            if(pick.Latch==ValveLatch.Set)RetreatLatch=true;else if(pick.Latch==ValveLatch.Cleared)RetreatLatch=false;
        }
        return new(Current,TaskIndex,CurrentTask,ended,previous,Rule);
    }
    void Begin(ValveSchedule s,double now,string rule){Current=s;TaskIndex=0;StartedAt=now;Rule=rule;}
}
