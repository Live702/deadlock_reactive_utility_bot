using Bot.Utility.ValveReplica;
using Xunit;

// n2 09:14:02: 17 of 17 PendingAbility Yields are the last order of their life. SCHED_BOT_USE_ABILITY has two tasks and a Yield's Complete is the host's,
// so WouldEnd (true only on the last task) never lets Tick run: TaskIndex stays 0 and the schedule never ends.
public class YieldEndsScheduleTests
{
    static readonly ValveBrainFacts F=new(){PendingAbility=true};
    const double YieldWait=2;
    static ValveScheduler Using(bool flag)
    {
        var s=new ValveScheduler(ValveScheduleLadder.Decoded()){HostCompleteEndsSchedule=flag};
        s.Tick(0,ValveTaskStatus.Running,ValveCondition.None,F);
        Assert.Equal(ValveSchedule.BotUseAbility,s.Current);
        return s;
    }

    [Fact]
    public void Off_ACompletedYieldNeverEndsATwoTaskSchedule_TheFailingFirstPin()
    {
        var s=Using(false);
        for(int i=1;i<=500;i++)Assert.False(s.WouldEnd(YieldWait+i,ValveTaskStatus.Complete,ValveCondition.None));
        Assert.Equal(0,s.TaskIndex);
    }

    [Fact]
    public void On_TheYieldCompletingEndsItAndTheLadderReselectsInOneThink()
    {
        var s=Using(true);
        Assert.False(s.WouldEnd(1,ValveTaskStatus.Running,ValveCondition.None));        // inside YieldWait nothing ends
        Assert.True(s.WouldEnd(YieldWait,ValveTaskStatus.Complete,ValveCondition.None));
        var r=s.Tick(YieldWait,ValveTaskStatus.Complete,ValveCondition.None,new ValveBrainFacts(),null);
        Assert.Equal(ValveScheduleEnd.Completed,r.Ended);
        Assert.Equal(ValveSchedule.BotUseAbility,r.Previous);
        Assert.NotEqual(ValveSchedule.BotUseAbility,s.Current);                          // PendingAbility cleared: a fresh schedule
    }

    [Fact]
    public void On_PeekAgreesWithTick_AndRunningNeverEnds()
    {
        foreach(var st in new[]{ValveTaskStatus.Running,ValveTaskStatus.Complete})
        {
            var s=Using(true);bool peek=s.WouldEnd(5,st,ValveCondition.None);
            Assert.Equal(peek,s.Tick(5,st,ValveCondition.None,F).Ended!=ValveScheduleEnd.None);
        }
    }
}

public class YieldEndsWiringTests
{
    static string Source(string file)
    {
        var root=new DirectoryInfo(AppContext.BaseDirectory);
        while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
        Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
    }
    [Fact]
    public void BothTheSelectionPeekAndTheTickGoThroughTheYieldOnlySwitch_DefaultOff()
    {
        var r=Source("ReplicaControl.cs");
        Assert.Contains("YieldEnds=Enabled&&Environment.GetEnvironmentVariable(\"N5_REPLICA_YIELD_ENDS\")==\"1\"",r);
        Assert.Contains("HostCompleteEndsSchedule=MetaBot.ReplicaControlFlag.YieldEnds&&s.Order is{Action:ValveControlAction.Yield}",r);
        Assert.Contains("=>YieldEnds(s).Scheduler.WouldEnd(",r);Assert.Contains("var step=YieldEnds(s).Scheduler.Tick(",r);
        Assert.Contains("yieldEnds=MetaBot.ReplicaControlFlag.YieldEnds",Source("ConfigReceipt.cs"));
    }
}
