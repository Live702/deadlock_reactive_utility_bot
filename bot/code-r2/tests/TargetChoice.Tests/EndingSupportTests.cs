using Bot.Contracts;
using Bot.Utility;
using Xunit;

public class EndingSupportTests
{
    static readonly MessageEnvelope Env=new(new(new(1),new(2),new(1),new(1)),new(new(100),new(10),default),new(116),new(1),new(1),new(6877));
    static EndingSituation Self(float hp=1000)=>new(Env,true,2,new(0,0,0),hp,1000,1200,80,0,0);
    static EndingObjective Target(EndingObjectiveKind kind=EndingObjectiveKind.Patron)=>new(new(new(7),new(1),new(1)),3,kind,new(8000,0,0),true,true,false,null,false,null,4000,true);
    static EndingSupportAlly Ally(ulong id,float x=8000,int team=2,bool? alive=true)=>new(new(new(id),new(1),new(1)),team,new(x,0,0),alive);
    static EndingSupportAssessment Assess(EndingSituation self,EndingObjective objective,EndingSupportAlly[] allies,bool enabled=true,bool urgent=false)
    {
        var candidate=EndingFinishPolicy.Evaluate(true,self,new(objective,1,null));
        return EndingSupportPolicy.Assess(enabled,urgent,self,candidate,objective,allies);
    }
    [Theory][InlineData(EndingObjectiveKind.Patron)][InlineData(EndingObjectiveKind.PatronPit)][InlineData(EndingObjectiveKind.Shrine)]
    public void TwoDistinctAdmittedAlliesAtObjectiveSupportHealthyDistantApproach(EndingObjectiveKind kind)
    {
        var support=Assess(Self(),Target(kind),[Ally(11),Ally(12,8100)]);
        Assert.Equal(6,support.Bonus);Assert.Equal(2,support.AllyCount);Assert.Equal(8000,support.Distance);
        Assert.Equal(support.Bonus,Assess(Self(),Target(kind),[Ally(11),Ally(12),Ally(13),Ally(14)]).Bonus);
    }
    [Fact]public void FlagOffLeavesPreparedCandidateExactlyEqual()
    {
        var self=Self();var objective=Target();var candidate=EndingFinishPolicy.Evaluate(true,self,new(objective,1,null));
        var off=EndingSupportPolicy.Assess(false,false,self,candidate,objective,[Ally(11),Ally(12)]);
        Assert.Equal(0,off.Bonus);Assert.Equal(candidate,EndingSupportPolicy.ApplyToPrepared(candidate,off,true));
    }
    [Theory][InlineData(0)][InlineData(100)][InlineData(299)][InlineData(300)]
    public void AtOrBelowRetreatFloorCannotChangeExistingEscapeRanking(float hp)
    {
        var self=Self(hp);var objective=Target();var candidate=EndingFinishPolicy.Evaluate(true,self,new(objective,1,null));
        var support=EndingSupportPolicy.Assess(true,false,self,candidate,objective,[Ally(11),Ally(12)]);
        Assert.Equal(0,support.Bonus);Assert.Equal(candidate,EndingSupportPolicy.ApplyToPrepared(candidate,support,true));
    }
    [Fact]public void HealthScalingIsFiniteAndUrgentEscapeCannotGainSupport()
    {
        Assert.Equal(3,Assess(Self(650),Target(),[Ally(11),Ally(12)]).Bonus,4);
        Assert.Equal(0,Assess(Self(),Target(),[Ally(11),Ally(12)],urgent:true).Bonus);
        Assert.Equal(0,Assess(Self(float.NaN),Target(),[Ally(11),Ally(12)]).Bonus);
    }
    [Fact]public void NearbySelfAlliesAndOneAllyOrDuplicatesDoNotInventExistingPush()
    {
        Assert.Equal(0,Assess(Self(),Target(),[Ally(11,0),Ally(12,10)]).Bonus);
        Assert.Equal(0,Assess(Self(),Target(),[Ally(11)]).Bonus);
        var duplicate=Assess(Self(),Target(),[Ally(11),Ally(11)]);Assert.Equal(0,duplicate.Bonus);Assert.Equal(1,duplicate.AllyCount);
        Assert.Equal(0,Assess(Self() with{Self=new(7500,0,0)},Target(),[Ally(11),Ally(12)]).Bonus);
    }
    [Fact]public void DeadUnknownHostileSelfAndWrongMatchAlliesCannotCreateSupport()
    {
        var input=new[]{Ally(11,alive:false),Ally(12,alive:null),Ally(13,team:3),Ally(2),Ally(14) with{Entity=new(new(14),new(1),new(99))},Ally(15) with{Entity=new(new(15),new(0),new(1))}};
        Assert.Equal(0,Assess(Self(),Target(),input).AllyCount);
        Assert.Equal(0,Assess(Self(),Target(),[Ally(16) with{Position=new(float.NaN,0,0)},Ally(17)]).Bonus);
    }
    [Fact]public void RadiusBoundaryUsesExistingThreeDimensionalSupportDistance()
    {
        Assert.Equal(2,Assess(Self(),Target(),[Ally(11,9200),Ally(12,6800)]).AllyCount);
        Assert.Equal(0,Assess(Self(),Target(),[Ally(11,9201),Ally(12) with{Position=new(8000,0,1201)}]).AllyCount);
    }
    [Theory][InlineData(EndingObjectiveKind.BaseGuardian)][InlineData(EndingObjectiveKind.MidBoss)]
    public void OtherObjectivesAreUnchanged(EndingObjectiveKind kind)=>Assert.Equal(0,Assess(Self(),Target(kind),[Ally(11),Ally(12)]).Bonus);
    [Fact]public void KnownShieldTransitionDeathOrLockedEndingCannotGetJoinBonus()
    {
        foreach(var target in new[]{Target() with{Damageable=false},Target() with{Transitioning=true},Target() with{Alive=false},Target() with{PositionKnown=false}})
            Assert.Equal(0,Assess(Self(),target,[Ally(11),Ally(12)]).Bonus);
        Assert.Equal(0,Assess(Self() with{Unlocked=false},Target(),[Ally(11),Ally(12)]).Bonus);
    }
    [Fact]public void ReadyFireIsNotBoostedAndUnknownPitDoesNotBecomeFire()
    {
        var ready=Target() with{Position=new(600,0,0),SeenNow=true,Damageable=true};
        Assert.Equal(0,Assess(Self(),ready,[Ally(11,600),Ally(12,600)]).Bonus);
        var self=Self();var target=Target(EndingObjectiveKind.PatronPit);var candidate=EndingFinishPolicy.Evaluate(true,self,new(target,1,null));
        var supported=EndingSupportPolicy.ApplyToPrepared(candidate,Assess(self,target,[Ally(11),Ally(12)]),true);
        Assert.False(supported.RequestFire);Assert.False(supported.Focus.HasValue);Assert.Equal(candidate with{Score=supported.Score},supported);
    }
    [Fact]public void FailedStageCannotRegisterBoostAndAbsoluteHazardsStillDominate()
    {
        var self=Self();var target=Target();var candidate=EndingFinishPolicy.Evaluate(true,self,new(target,1,null));
        var support=Assess(self,target,[Ally(11),Ally(12)]);
        Assert.False(EndingTuningPolicy.Stage(new(candidate,self.Self,true,default,null)).Offer);
        Assert.Equal(candidate,EndingSupportPolicy.ApplyToPrepared(candidate,support,false));
        var supported=EndingSupportPolicy.ApplyToPrepared(candidate,support,true);
        Assert.True(EndingTuningPolicy.FinalScore(supported,.6f,10000,0)<0);
        Assert.Equal(EndingTuningPolicy.FinalScore(candidate,.6f,10000,10000)!.Value+support.Bonus,EndingTuningPolicy.FinalScore(supported,.6f,10000,10000)!.Value,2);
    }
    [Fact]public void SafePreparedSupportCanCompeteWithFarmingAndDisappearsWithAllies()
    {
        var self=Self();var target=Target();var candidate=EndingFinishPolicy.Evaluate(true,self,new(target,1,null));
        const float farm=7;Assert.True(candidate.Score<farm);
        var stage=EndingTuningPolicy.Stage(new(candidate,self.Self,true,new(true,new(4000,0,0)),true));Assert.True(stage.Offer);
        var boosted=EndingSupportPolicy.ApplyToPrepared(candidate,Assess(self,target,[Ally(11),Ally(12)]),stage.Offer);
        Assert.True(EndingTuningPolicy.FinalScore(boosted,.6f,0,0)>farm);
        Assert.Equal(candidate,EndingSupportPolicy.ApplyToPrepared(candidate,Assess(self,target,[Ally(11)]),true));
    }
}
