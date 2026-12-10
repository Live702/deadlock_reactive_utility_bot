using Bot.Utility.ValveReplica;
using Xunit;
// n7 / n2 05:36 break-look of 5eaff76: the t-1 store must be fed on EVERY frame, including frames the row sampler coalesces.
public class ValveRetentionPrevTests
{
    [Fact] public void ACoalescedFrameStillFeedsTheNextFramesPrevious()
    {
        var s=new ValveRetentionPrev();
        Assert.Null(s.Step(7,100,1,11u,5.0f,false));            // t=100: emitted row (first frame, no previous)
        Assert.NotNull(s.Step(7,101,1,22u,6.0f,true));          // t=101: the sampler COALESCES it (no row), the store is still fed
        var p=s.Step(7,102,1,33u,7.0f,false);                   // t=102: a re-selection row
        Assert.NotNull(p);
        Assert.Equal(new ValveRetentionPrev.Entry(101,1,22u,6.0f,true),p!.Value);   // t-1's values, not t-2's and not row t's
    }
    [Fact] public void AGapOrANewLifeGivesNoPrevious()
    {
        var s=new ValveRetentionPrev();
        s.Step(7,100,1,11u,5.0f,false);
        Assert.Null(s.Step(7,102,1,11u,5.0f,false));            // tick 101 never seen: a gap, BNE
        Assert.Null(s.Step(7,103,2,11u,5.0f,false));            // same tick sequence, new life: BNE
        Assert.NotNull(s.Step(7,104,2,11u,5.0f,false));
    }
    [Fact] public void ActorsAreIndependent()
    {
        var s=new ValveRetentionPrev();
        s.Step(1,10,1,100u,1f,false);s.Step(2,10,1,200u,2f,true);
        Assert.Equal(100u,s.Step(1,11,1,null,null,null)!.Value.Enemy);
        Assert.Equal(200u,s.Step(2,11,1,null,null,null)!.Value.Enemy);
    }
    [Fact] public void TheObserverFeedsTheStoreAboveTheEmitDecision()
    {
        var d=new DirectoryInfo(AppContext.BaseDirectory);while(d is not null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;
        var o=File.ReadAllText(Path.Combine(d!.FullName,"FirstBot","NativeBrainObserver.cs"));
        int step=o.IndexOf("_retentionPrev.Step(handle,tick,life,enemy,",StringComparison.Ordinal),emit=o.IndexOf("_sampler.ShouldEmit(handle,tick,",StringComparison.Ordinal);
        Assert.True(step>0&&emit>0&&step<emit,"the t-1 store must run on every frame, before ShouldEmit returns");
    }
}
