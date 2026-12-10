using Bot.Contracts;
using MetaBot.Model;
using Xunit;
public class ZiplineTripMetricsTests
{
    static ZiplineRoute Route()=>new(true,"fixture",1,0,10,1,new(0,0,100),new(10000,0,100),40,15,25,"prior");
    static ZiplineTripMetrics Begin(){var x=new ZiplineTripMetrics();x.Begin(Route(),new(0,0,0),new(11200,0,0),new(10000,0,0),0);return x;}
    static ZiplineMetricObservation O(int tick,double time,bool? riding=false,int? state=0,float x=0,bool? ground=true,int? lane=1,float z=0)
        =>new(tick,time,riding,state,lane,new(x,0,z),ground,x,(int)(x/1000),0,"Riding");
    [Fact]public void ScheduleAcceptanceIsNotPhysicalMount()
    {var x=Begin();x.Board(true);Assert.Equal(1,x.BoardAttempts);Assert.Equal(1,x.ScheduleAccepted);Assert.False(x.Mounted);x.Observe(O(1,1));Assert.False(x.Mounted);}
    [Fact]public void OnlyOwnedCorrectLaneAttachedStateConfirmsOneMount()
    {var x=Begin();x.Board(true);Assert.Equal("WrongLaneObserved",x.Observe(O(1,1,true,3,lane:6)));Assert.False(x.Mounted);Assert.Equal("MountConfirmed",x.Observe(O(2,1.1,true,3)));x.Observe(O(3,1.2,true,3));Assert.True(x.Mounted);Assert.Equal(1.1,x.MountedAt);}
    [Fact]public void PhysicalRideWithoutOurRequestIsNotOurMount()
    {var x=Begin();x.Observe(O(1,1,true,3));Assert.False(x.Mounted);}
    [Fact]public void LandingAtIntendedExitMeasuresElapsedAgainstLabelledWalkModel()
    {
        var x=Begin();x.Board(true);x.Observe(O(1,1,true,3,x:100));x.Dismount();x.Observe(O(2,10,true,3,x:9800));
        Assert.Equal("GroundedIntendedExit",x.Observe(O(3,12,x:10000)));Assert.False(x.Active);Assert.Equal(1,x.DismountRequests);
        Assert.Equal(10,x.DetachNearestNode);Assert.True(x.DetachGrounded);Assert.Equal(10000d/280-12,x.SavingToExitModel(12)!.Value,4);
        Assert.Equal(40-12-1200d/280,x.ProjectedTotalSavingModel(12,new(10000,0,0))!.Value,4);
    }
    [Fact]public void AirborneDetachDoesNotGetArrivalOrSavingCreditThenTracksWrongLandingAndDrop()
    {
        var x=Begin();x.Board(true);x.Observe(O(1,1,true,3,x:100,z:600));Assert.Equal("DetachObserved",x.Observe(O(2,2,x:8000,ground:false,z:600)));
        Assert.True(x.Active);Assert.Null(x.SavingToExitModel(2));Assert.Equal("GroundedWrongExit",x.Observe(O(3,3,x:8000,z:0)));Assert.Equal(600,x.MaximumDropAfterDetach);
    }
    [Fact]public void StuckRequiresFiveSecondsOfObservedAttachedNoProgressAndResetsOnGap()
    {
        var x=Begin();x.Board(true);x.Observe(O(0,0,true,3,x:100));for(int i=1;i<320;i++)x.Observe(O(i,i/64d,true,3,x:100));Assert.False(x.NoProgressObserved);
        Assert.Equal("AttachedNoProgress5s",x.Observe(O(320,5,true,3,x:100)));Assert.True(x.NoProgressObserved);
        var y=Begin();y.Board(true);y.Observe(O(0,0,true,3,x:100));y.Observe(O(640,10,true,3,x:100));Assert.False(y.NoProgressObserved);Assert.Equal(639,y.GapTicks);
    }
    [Fact]public void RealProgressPreventsStuckAndUnknownSamplesRemainExplicit()
    {var x=Begin();x.Board(true);for(int i=0;i<8;i++)x.Observe(O(i,i,true,3,x:i*100));Assert.False(x.NoProgressObserved);x.Observe(O(8,8,null,null));Assert.Equal(1,x.UnknownSamples);}
    [Fact]public void DuplicateAndBackwardTicksDoNotInflateCounts()
    {var x=Begin();x.Observe(O(10,1));x.Observe(O(10,1));x.Observe(O(9,1));Assert.Equal(1,x.Samples);}
    [Fact]public void EndOfWindowAndLifeCensorDoNotClaimSuccess()
    {var x=Begin();x.Board(true);Assert.Equal("ObservationCensoredAt60s",x.Observe(O(1,60)));Assert.Null(x.SavingToExitModel(60));var y=Begin();y.Censor("LifeOrDeathCensored");Assert.False(y.Active);Assert.False(y.Mounted);}
    [Fact]public void EachBeginGetsNewTripIdentityAndResetsCounters()
    {var x=Begin();x.Board(true);x.Dismount();x.Begin(Route(),new(0,0,0),new(11200,0,0),new(10000,0,0),20);Assert.Equal(2,x.Trip);Assert.Equal(0,x.BoardAttempts);Assert.Equal(0,x.DismountRequests);Assert.False(x.Mounted);}
}
