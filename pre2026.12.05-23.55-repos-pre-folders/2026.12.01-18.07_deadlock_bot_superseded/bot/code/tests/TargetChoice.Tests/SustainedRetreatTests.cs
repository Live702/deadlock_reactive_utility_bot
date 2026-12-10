using Bot.Utility;
using Xunit;

public class SustainedRetreatTests
{
    [Fact] public void LowHealthKeepsRetreatAvailable()
        =>Assert.False(SustainedRetreatPolicy.MaySuppressHealthRetreat(.29f,false));
    [Fact] public void AdmittedHeroDamageKeepsRetreatAvailable()
        =>Assert.False(SustainedRetreatPolicy.MaySuppressHealthRetreat(.9f,true));
    [Fact] public void FloorBoundaryWithoutHeroDamageMaySuppress()
        =>Assert.True(SustainedRetreatPolicy.MaySuppressHealthRetreat(.30f,false));
    [Fact] public void UnknownAndInvalidFactsNeverSuppressRetreat()
    {
        Assert.False(SustainedRetreatPolicy.MaySuppressHealthRetreat(null,false));
        Assert.False(SustainedRetreatPolicy.MaySuppressHealthRetreat(.8f,null));
        Assert.False(SustainedRetreatPolicy.MaySuppressHealthRetreat(float.NaN,false));
        Assert.False(SustainedRetreatPolicy.MaySuppressHealthRetreat(-1,false));
        Assert.False(SustainedRetreatPolicy.MaySuppressHealthRetreat(2,false));
    }
    [Fact] public void RallyUsesScopedExactStructureHealthWhenFractionIsNotProduced()
    {
        var seen=new MetaBot.Model.ObservedEntity(7,3,new(0,0,0),"Structure")
            {VisibleHealth=500,VisibleMaximumHealth=1000,VisibleHealthFraction=null,Fields=MetaBot.Model.PolicyField.VisibleResources};
        Assert.Equal(.5f,MetaBot.Model.SustainedFireFacts.StructureHealthFraction(seen));
        Assert.True(SustainedPressurePolicy.CanRally(true,1,MetaBot.Model.SustainedFireFacts.StructureHealthFraction(seen)));
        Assert.Null(MetaBot.Model.SustainedFireFacts.StructureHealthFraction(seen with{Fields=MetaBot.Model.PolicyField.None}));
        Assert.False(SustainedPressurePolicy.CanRally(true,1,MetaBot.Model.SustainedFireFacts.StructureHealthFraction(seen with{VisibleHealth=1000})));
    }
}
