using Bot.Utility.ValveReplica;
using Xunit;

// n9: WorkingLane != AssignedLane on 1,151 rows; the replica fed only AssignedLane (NativeBrainObserver) while native reads +0x4990.
public class ValveLaneInputTests
{
    [Fact]
    public void ControlWithFlag_FeedsTheWorkingLane_TheFailingFirstPin()
        => Assert.Equal(4,ValveLaneInput.Choose(true,true,working:4,brain:6,assigned:1));

    [Fact]
    public void ControlWithoutFlag_StaysAssignedOnly_AndNeverTheBrainLane()
    {
        Assert.Equal(1,ValveLaneInput.Choose(true,false,working:4,brain:6,assigned:1));
        Assert.Null(ValveLaneInput.Choose(true,false,working:4,brain:6,assigned:null));
    }

    [Fact]
    public void ControlWithFlag_UnreadWorkingLaneFallsBackToAssigned_NeverToTheBrainLane()
    {
        Assert.Equal(1,ValveLaneInput.Choose(true,true,working:null,brain:6,assigned:1));
        Assert.Null(ValveLaneInput.Choose(true,true,working:null,brain:6,assigned:null));
    }

    [Fact]
    public void ShadowOrderIsUnchanged_AndTheFlagIsInertThere()
    {
        Assert.Equal(4,ValveLaneInput.Choose(false,false,4,6,1));
        Assert.Equal(4,ValveLaneInput.Choose(false,true,4,6,1));
        Assert.Equal(6,ValveLaneInput.Choose(false,false,null,6,1));
        Assert.Equal(1,ValveLaneInput.Choose(false,false,null,null,1));
    }
}

// FirstBot is not compiled into this project; the wiring is pinned by source (the repo's pattern for host code).
public class ValveLaneInputWiringTests
{
    static string Source(string file)
    {
        var root=new DirectoryInfo(AppContext.BaseDirectory);
        while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
        Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
    }

    [Fact]
    public void TheHostedThinkTakesItsLaneFromTheHelper_AndTheFlagIsDefaultOffUnderControl()
    {
        var obs=Source("NativeBrainObserver.cs");
        Assert.Contains("ValveLaneInput.Choose(ctlLane,MetaBot.ReplicaControlFlag.NativeLaneInput",obs);
        var flag=Source("ReplicaControl.cs");
        Assert.Contains("NativeLaneInput=Enabled&&Environment.GetEnvironmentVariable(\"N5_REPLICA_WORKING_LANE\")==\"1\"",flag);
        Assert.Contains("nativeLaneInput=MetaBot.ReplicaControlFlag.NativeLaneInput",Source("ConfigReceipt.cs"));
    }
}
