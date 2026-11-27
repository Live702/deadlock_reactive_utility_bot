using MetaBot.Model;
using Xunit;
public class ZiplineWitnessTests
{
 [Fact]public void UnknownIsNotNegativeAndNativeRideIsCounted()
 {var s=new ZiplineWitnessCounts();s.Add(10,null,true);s.Add(11,false,true);s.Add(12,true,true);Assert.Equal(3,s.Samples);Assert.Equal(1,s.Unknown);Assert.Equal(1,s.Using);Assert.Equal(1,s.LongGoalUsing);}
 [Fact]public void DuplicatedTickCannotInflateEvidence()
 {var s=new ZiplineWitnessCounts();Assert.True(s.Add(10,true,true));Assert.False(s.Add(10,true,true));Assert.Equal(1,s.Samples);}
 [Fact]public void GapsAreExplicitAndOldSamplesAreRejected()
 {var s=new ZiplineWitnessCounts();s.Add(10,false,false);s.Add(15,false,false);Assert.Equal(4,s.UnobservedTicks);Assert.False(s.Add(14,true,true));Assert.Equal(0,s.Using);}
 [Fact]public void NewLifeStartsNewCounters()
 {var old=new ZiplineWitnessCounts();old.Add(100,true,true);var next=new ZiplineWitnessCounts();next.Add(500,false,true);Assert.Equal(0,next.Using);Assert.Equal(0,next.UnobservedTicks);}
}
