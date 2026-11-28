namespace Bot.Utility.ValveReplica;
// The CAI scheduling loop as re-described for the replica (public Source CAI semantics, n6):
//  - a schedule is an ordered task list (ValveScheduleTasks.Tasks);
//  - each tick the current task reports Running / Complete / Failed (the host's executors do the work);
//  - Complete advances to the next task; completing the last task ends the schedule (Completed);
//  - Failed ends it (Failed) and the next schedule is SCHED_FAIL, which selects again on its next evaluation;
//  - an interrupt condition from the schedule's interrupt set ends it early (Interrupted);
//  - whenever a schedule ends, SelectSchedule (the ladder) picks the next one.
// Per-schedule interrupt sets and the re-evaluate cadence are Unknown until n8 reads them; they are DATA inputs here,
// never guessed (empty set = no interrupt; cadence = a parameter).
public enum ValveTaskStatus { Running, Complete, Failed }
public enum ValveScheduleEnd { None, Completed, Failed, Interrupted, Reevaluated }
[Flags] public enum ValveCondition : ulong { None=0 } // condition bits are filled from n8's decode (names as data)
public readonly record struct ValveSchedulerStep(ValveSchedule Schedule,int TaskIndex,ValveTask? Task,ValveScheduleEnd Ended,ValveSchedule Previous,string Rule);

public sealed class ValveScheduler
{
    readonly ValveScheduleLadder ladder;readonly IReadOnlyDictionary<ValveSchedule,ValveCondition> interrupts;readonly double reevaluateSeconds;
    public ValveSchedule Current{get;private set;}=ValveSchedule.Unknown;
    public int TaskIndex{get;private set;}
    public double StartedAt{get;private set;}=double.NaN;
    public string Rule{get;private set;}="";
    public bool RetreatLatch{get;private set;} // brain +0x1720: set by the retreat rule (8), cleared by zipline-from-base (12)
    // reevaluateSeconds: <= 0 disables timed re-selection (only completion / failure / interrupt re-select).
    public ValveScheduler(ValveScheduleLadder ladder,IReadOnlyDictionary<ValveSchedule,ValveCondition>? interrupts=null,double reevaluateSeconds=0)
    {this.ladder=ladder;this.interrupts=interrupts??new Dictionary<ValveSchedule,ValveCondition>();this.reevaluateSeconds=reevaluateSeconds;}
    public ValveTask? CurrentTask=>ValveScheduleTasks.Tasks.TryGetValue(Current,out var t)&&TaskIndex<t.Length?t[TaskIndex]:null;

    // One tick: apply the current task's status and the live conditions, then re-select if the schedule ended.
    public ValveSchedulerStep Tick(double now,ValveTaskStatus status,ValveCondition conditions,ValveBrainFacts facts)
    {
        var previous=Current;var ended=ValveScheduleEnd.None;
        if(Current==ValveSchedule.Unknown)ended=ValveScheduleEnd.Completed; // first tick: select
        else if(Current==ValveSchedule.Fail)ended=ValveScheduleEnd.Completed;
        else if(interrupts.TryGetValue(Current,out var mask)&&(mask&conditions)!=0)ended=ValveScheduleEnd.Interrupted;
        else if(status==ValveTaskStatus.Failed)ended=ValveScheduleEnd.Failed;
        else if(status==ValveTaskStatus.Complete)
        {
            TaskIndex++;
            if(!ValveScheduleTasks.Tasks.TryGetValue(Current,out var t)||TaskIndex>=t.Length)ended=ValveScheduleEnd.Completed;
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
