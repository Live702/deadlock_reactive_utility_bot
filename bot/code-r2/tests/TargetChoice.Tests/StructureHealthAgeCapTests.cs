using Bot.Contracts;
using Bot.Perception;
using Bot.Utility;
using Xunit;
// n2 22:56 (N5_STRUCTURE_HP_SIGHT): a remembered structure HP older than 5 s is Unknown for the kill projection,
// the dive decision and the finisher. Age 4.9 projects; age 5.1 does not.
public class StructureHealthAgeCapTests
{
    [Theory][InlineData(4.9f,true)][InlineData(5f,true)][InlineData(5.1f,false)]
    public void TradeAndDiveHealthCountsOnlyUpToFiveSeconds(float age,bool counts)
        =>Assert.Equal(counts,StructureHealthSight.CountsForKill(100-age,100));
    [Fact]public void LiveHealthAlwaysCountsAndAFutureStampNever()
    {Assert.True(StructureHealthSight.CountsForKill(null,100));Assert.False(StructureHealthSight.CountsForKill(101,100));Assert.Equal(StructureHealthAge.KillProjectionMaximumAgeSeconds,StructureHealthSight.KillProjectionMaximumAgeSeconds);}

    static readonly BotSession Actor=new(new(1),new(1),new(1),new(1));
    static readonly MessageEnvelope Env=new(Actor,new(new(100),new(10),default),new(116),new(1),new(1),new(6875));
    // 200 HP at 80 DPS = 2.5 s, inside the 3 s kill window; the shrine stands in range and is fired at.
    static EndingTuningObjective Shrine(float? age)=>new(new(new(new(7),new(1),new(1)),3,EndingObjectiveKind.Shrine,new(600,0,0),true,true,true,true,false,true,200,null,age),1,true);
    static EndingCandidate Finish(float? age)=>EndingFinishPolicy.Evaluate(true,new(Env,true,2,new(0,0,0),1000,1000,1200,80,0,1),Shrine(age));
    [Fact]public void FinisherKillAtAgeFourPointNineProjects()=>Assert.Equal("CurrentQualifiedEndingKillWindow",Finish(4.9f).Reason);
    [Fact]public void FinisherKillAtAgeFivePointOneIsUnknown()
    {var c=Finish(5.1f);Assert.True(c.RequestFire);Assert.Equal("CurrentQualifiedEndingFire",c.Reason);Assert.True(c.Score<Finish(4.9f).Score);}
    [Fact]public void LiveObjectiveHealthIsUnchanged()=>Assert.Equal(Finish(0).Score,Finish(null).Score);
}
