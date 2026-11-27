using Bot.Contracts;
using Bot.Utility;
using Xunit;
public class HeroEncounterCostTests
{
 static RoamingObservation Self(float hp=1000)=>new(true,true,600,hp,1000,[]);
 static RoamingCandidate Target(RoamingOptionKind kind=RoamingOptionKind.JoinFight,float? damage=null)=>new(1,kind,new(0,0,0),7,4,true,true,0,1,damage);
 [Theory][InlineData(RoamingOptionKind.JoinFight)][InlineData(RoamingOptionKind.Gank)]
 public void UnknownIncomingIsNotFreeAndOffIsExact(RoamingOptionKind kind)
 {var c=Target(kind);var old=RoamingPolicy.Assess(Self(),c);Assert.Equal(old,RoamingPolicy.Assess(Self(),c,false,6,3));
  var revised=RoamingPolicy.Assess(Self(),c,true,1,2);Assert.True(revised.Eligible);Assert.Equal(old.Score-.5f,revised.Score,4);Assert.Contains("HeroIncomingPrior",revised.Reason);}
 [Fact]public void MoreAdmittedEnemiesAndLongerEngagementCostMore()
 {var a=RoamingPolicy.Assess(Self(),Target(),true,1,1);var b=RoamingPolicy.Assess(Self(),Target(),true,3,2);Assert.True(b.Score<a.Score);Assert.Equal(1.25f,a.Score-b.Score,4);}
 [Fact]public void MissingCountAndTimeStillPriceOneEnemyForTwoSeconds()
 {var x=HeroEncounterCost.Assess(1000,1000,null,null,null);Assert.True(x.UsedPrior);Assert.Equal(100,x.Damage);}
 [Fact]public void BoundedPriorAndInvalidDurationRemainFinite()
 {var x=HeroEncounterCost.Assess(1000,1000,99,double.PositiveInfinity,null);Assert.Equal(6,x.PricedEnemies);Assert.Equal(2,x.EngagementSeconds);Assert.Equal(600,x.Damage);}
 [Theory][InlineData(299,1,1)][InlineData(350,1,2)][InlineData(1000,6,3)]
 public void ProjectedHealthBelowExistingThirtyPercentRefuses(float hp,int count,double time)
 {Assert.False(RoamingPolicy.Assess(Self(hp),Target(),true,count,time).Eligible);}
 [Fact]public void AtHealthFloorWithKnownZeroIsDistinctFromUnknownDamage()
 {Assert.True(RoamingPolicy.Assess(Self(300),Target(damage:0),true,1,2).Eligible);Assert.False(RoamingPolicy.Assess(Self(300),Target(),true,1,2).Eligible);}
 [Fact]public void KnownDamageIsNotDoubleChargedWithAPrior()
 {var c=Target(damage:100);Assert.Equal(RoamingPolicy.Assess(Self(),c).Score,RoamingPolicy.Assess(Self(),c,true,6,3).Score);}
 [Fact]public void NonCombatWaveIsUnchangedEvenWithFlagOn()
 {var c=Target(RoamingOptionKind.OtherWave);Assert.Equal(RoamingPolicy.Assess(Self(),c),RoamingPolicy.Assess(Self(),c,true,6,3));}
 [Fact]public void InvalidKnownDamageCannotLowerTheCost()
 {Assert.False(RoamingPolicy.Assess(Self(),Target(damage:float.NaN),true).Eligible);Assert.False(RoamingPolicy.Assess(Self(),Target(damage:-1),true).Eligible);}
}
