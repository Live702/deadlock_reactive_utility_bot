using Bot.Contracts;
using Bot.Utility;
using Xunit;
public class HeroEncounterHalfPriorTests
{
 static RoamingObservation Self(float hp=1000)=>new(true,true,600,hp,1000,[]);
 static RoamingCandidate C(RoamingOptionKind k=RoamingOptionKind.JoinFight,float? damage=null)=>new(1,k,new(0,0,0),7,4,true,true,0,1,damage);
 [Fact]public void AbsentFlagIsExactOldPrior()
 {Assert.Equal(50,HeroEncounterCost.PriorDps(false));Assert.Equal(RoamingPolicy.Assess(Self(),C(),true,2,2),RoamingPolicy.Assess(Self(),C(),true,2,2,false));}
 [Theory][InlineData(RoamingOptionKind.JoinFight)][InlineData(RoamingOptionKind.Gank)]
 public void OnHalvesOnlyUnknownCostAndNeverMakesItZero(RoamingOptionKind k)
 {var full=HeroEncounterCost.Assess(1000,1000,2,2,null);var half=HeroEncounterCost.Assess(1000,1000,2,2,null,true);Assert.Equal(full.Damage/2,half.Damage);Assert.True(half.Damage>0);
  float old=RoamingPolicy.Assess(Self(),C(k),true,2,2).Score;float revised=RoamingPolicy.Assess(Self(),C(k),true,2,2,true).Score;Assert.Equal(.5f,revised-old,4);}
 [Fact]public void KnownEncounterDamageIsUnchanged()
 {Assert.Equal(RoamingPolicy.Assess(Self(),C(damage:100),true,2,2),RoamingPolicy.Assess(Self(),C(damage:100),true,2,2,true));}
 [Fact]public void ParentFeatureOffIgnoresHalfFlag()
 {Assert.Equal(RoamingPolicy.Assess(Self(),C(),false),RoamingPolicy.Assess(Self(),C(),false,6,3,true));}
 [Fact]public void ExistingProjectedThirtyPercentFloorRemains()
 {Assert.False(RoamingPolicy.Assess(Self(299),C(),true,1,2,true).Eligible);Assert.False(RoamingPolicy.Assess(Self(350),C(),true,1,2).Eligible);Assert.True(RoamingPolicy.Assess(Self(350),C(),true,1,2,true).Eligible);Assert.False(RoamingPolicy.Assess(Self(349),C(),true,1,2,true).Eligible);}
 [Fact]public void UnrelatedWaveAndKnownZeroAreUnchanged()
 {Assert.Equal(RoamingPolicy.Assess(Self(),C(RoamingOptionKind.OtherWave),true),RoamingPolicy.Assess(Self(),C(RoamingOptionKind.OtherWave),true,6,3,true));Assert.Equal(RoamingPolicy.Assess(Self(300),C(damage:0),true),RoamingPolicy.Assess(Self(300),C(damage:0),true,6,3,true));}
 [Fact]public void UnknownCountAndTimeStillReceivePositivePrior()
 {var result=HeroEncounterCost.Assess(1000,1000,null,null,null,true);Assert.Equal(50,result.Damage);Assert.Equal(1,result.PricedEnemies);Assert.Equal(2,result.EngagementSeconds);}
}
