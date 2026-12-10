using Bot.Contracts;
using MetaBot.Model;
using Xunit;
public class ZiplineNativeRideGuardTests
{
    static readonly BotSession A=new(new(1),new(1),new(1),new(1));
    static readonly BotSession B=new(new(1),new(2),new(1),new(1));
    [Fact]public void RecordedRun72EarlySchemaAttachmentCannotDisableAnotherActorOrLaterDetachedLife()
    {
        // Retained native time4.234s: schema Attached3, modifier false. This IS positive guard evidence.
        var a=new ZiplineNativeRideGuard();var b=new ZiplineNativeRideGuard();
        Assert.True(a.Observe(A,false,3,false,false,default));
        Assert.False(b.Observe(B,false,0,false,false,default));Assert.False(b.Blocking);Assert.True(a.Blocking);
        Assert.False(a.Observe(A,false,0,false,false,default));Assert.False(a.Blocking);
        Assert.False(a.Observe(A with{Life=new(2)},false,0,false,false,A));
        Assert.Equal(2u,a.Owner.Life.Value);
    }
    [Theory][InlineData(1)][InlineData(2)][InlineData(3)]
    public void EachCurrentNativeAttachmentStateBlocksOnlyThisActorEvenWithModifierFalse(int state)
    {var guard=new ZiplineNativeRideGuard();Assert.True(guard.Observe(A,false,state,false,false,default));Assert.False(guard.Observe(A,false,0,false,false,default));}
    [Fact]public void CurrentModifierEvidenceAlsoYieldsAndClearsWithoutHistoricalLatch()
    {var guard=new ZiplineNativeRideGuard();Assert.True(guard.Observe(A,true,0,false,false,default));Assert.False(guard.Observe(A,false,0,false,false,default));}
    [Fact]public void OnlyActiveSameOwnerBoardRequestExemptsOurTrip()
    {
        var guard=new ZiplineNativeRideGuard();Assert.False(guard.Observe(A,true,3,true,true,A));Assert.True(guard.AdapterOwnsRide);
        Assert.True(guard.Observe(A,true,3,false,true,A));Assert.False(guard.AdapterOwnsRide); // completed/failed trip's old BoardRequested
        Assert.True(guard.Observe(A,true,3,true,false,A));
        Assert.True(guard.Observe(A,true,3,true,true,B));
    }
    [Fact]public void OldLifeRequestCannotClaimNewLifeNativeRideAndOldBlockingCannotPoisonRespawn()
    {
        var guard=new ZiplineNativeRideGuard();var next=A with{Life=new(2)};
        Assert.False(guard.Observe(A,true,3,true,true,A));Assert.True(guard.Observe(next,false,3,true,true,A));
        Assert.False(guard.AdapterOwnsRide);Assert.Equal(next,guard.Owner);
        Assert.False(guard.Observe(next,false,0,false,false,default));
    }
    [Fact]public void UnknownSnapshotIsNotAHistoryLatchNorProofOfDetach()
    {
        var guard=new ZiplineNativeRideGuard();guard.Observe(A,false,3,false,false,default);
        Assert.False(guard.Observe(A,null,null,false,false,default)); // host still requires BOTH physical fields known before planning
        Assert.True(guard.Observe(A,null,2,false,false,default));
        Assert.False(guard.Observe(A,false,0,false,false,default));
    }
    [Fact]public void ReusingOneContainerForAnotherSessionCannotCarryObservationOrOwnership()
    {var guard=new ZiplineNativeRideGuard();guard.Observe(A,false,3,false,false,default);Assert.False(guard.Observe(B,false,0,true,true,A));Assert.False(guard.AdapterOwnsRide);Assert.Equal(B,guard.Owner);}
}
