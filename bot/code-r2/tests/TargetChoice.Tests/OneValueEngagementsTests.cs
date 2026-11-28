using Xunit;
using Bot.Utility;
public class OneValueEngagementsTests
{
 static readonly float?[] None=[];
 [Fact] public void BountyRampsLinearlyFrom200To2200Over2400s()
 {Assert.Equal(200,OneValueEngagements.HeroBounty(0));Assert.Equal(1200,OneValueEngagements.HeroBounty(1200),3);Assert.Equal(2200,OneValueEngagements.HeroBounty(9999));Assert.Equal(200,OneValueEngagements.HeroBounty(null));}
 [Fact] public void KillShareIsTheNativeParticipantTable()
 {Assert.Equal(1.25f,OneValueEngagements.KillShare(1));Assert.Equal(.575f,OneValueEngagements.KillShare(2));Assert.Equal(.083f,OneValueEngagements.KillShare(9));}
 [Fact] public void WinProbabilityFromAdmittedHealthUnknownEnemyIsFull()
 {
  Assert.Equal(.5f,OneValueEngagements.WinProbability(1,None,[1f]),4);
  Assert.Equal(.5f,OneValueEngagements.WinProbability(1,None,[null]),4);
  Assert.Equal(4f/4.25f,OneValueEngagements.WinProbability(1,[1f],[.5f]),4); // Lanchester square: 2^2/(2^2+.5^2)
  Assert.Equal(.8f,OneValueEngagements.WinProbability(1,[1f],[1f]),4);
 }
 [Fact] public void FightUsesTheOneUnitAndRealThreatLoss()
 {
  // 20 min, solo, even fight, 5 s away, 3 s engagement, no incoming loss: W x 1200 x 1.25 x .5 / 8.
  var f=OneValueEngagements.Fight(1200,0,1,None,[1f],5,3,0,10,3);
  Assert.Equal(OneValueUnitPolicy.W*1200*1.25f*.5f/8,f.Gain,2);Assert.Equal(0,f.Loss);
  Assert.Equal(OneValueUnitPolicy.W*.5f*(1200+35*200f/15)/8,f.DeathCost,2);Assert.Equal(35,f.RespawnSeconds,3);Assert.Equal(f.Gain-f.DeathCost,f.Value,3);
  var hurt=OneValueEngagements.Fight(1200,0,1,None,[1f],5,3,.2f,10,3);
  Assert.Equal(DangerRealThreatPolicy.Threat(10,.2f,3),hurt.Loss,4);Assert.Equal(f.Value-hurt.Loss,hurt.Value,3);
 }
 [Fact] public void FightDenominatorIsFlooredAtOneSecond()
 {
  var f=OneValueEngagements.Fight(0,0,1,None,[.01f],0,.01,0,10,3);
  Assert.Equal(1,f.ActionSeconds);Assert.True(float.IsFinite(f.Value));Assert.True(f.Gain<=OneValueUnitPolicy.W*200*1.25f);Assert.True(f.DeathCost<=OneValueUnitPolicy.W*(200+10*200f/15));
 }
 // n2 21:34 required cases.
 [Fact] public void EvenSoloFightAtTwentyMinutesNetsNearZero()
 {var f=OneValueEngagements.Fight(1200,0,1,None,[1f],5,3,0,3,3);Assert.InRange(f.Value,-OneValueUnitPolicy.Wave(0,0),OneValueUnitPolicy.Wave(0,0));Assert.True(f.Gain>90);}
 [Fact] public void TwoVersusOneAdmittedAdvantageClearlyBeatsTheOwnWave()
 {var f=OneValueEngagements.Fight(1200,1,1,[1f],[1f],5,3,.05f,3,3);Assert.True(f.Value>OneValueUnitPolicy.Wave(0,0)*1.5f,$"{f.Value}");}
 [Fact] public void UnwinnableFightGoesNegative()
 {var f=OneValueEngagements.Fight(1200,0,.5f,None,[1f,1f,1f],8,3,.3f,3,3);Assert.True(f.Value<0,$"{f.Value}");}
 [Fact] public void WalkerDefenceIsZeroWithNoThreatAndRisesWithThreatAndLowHealth()
 {
  Assert.Equal(0,OneValueEngagements.Walker(6000,0,0,10,0).Value);
  var one=OneValueEngagements.Walker(6000,0,4,10,0);var many=OneValueEngagements.Walker(6000,3,6,10,0);var low=OneValueEngagements.Walker(800,0,4,10,0);
  Assert.True(many.Value>one.Value);Assert.True(low.Value>one.Value);Assert.Equal(1,low.FallProbability);
  // A Walker that falls inside our window is worth its whole objective value per second of commitment.
  Assert.Equal(OneValueUnitPolicy.W*3675/25,low.Value,2);
 }
 [Fact] public void WalkerDefenceSharedWithDefendersAndHealthPriorDisclosed()
 {
  var alone=OneValueEngagements.Walker(800,0,4,10,0);var shared=OneValueEngagements.Walker(800,0,4,10,1);
  Assert.Equal(alone.Value*OneValueUnitPolicy.Share(1),shared.Value,3); // n2 21:34: n4's native share tableAssert.True(OneValueEngagements.Walker(null,1,0,10,0).HealthPrior);
 }
}
