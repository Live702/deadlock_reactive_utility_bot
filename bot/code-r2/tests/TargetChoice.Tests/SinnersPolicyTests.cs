using Bot.Contracts;
using Bot.Utility;
using Xunit;
// n8 16:20 numbers on 6880: Sinner 500 HP; Infernus light 50, heavy 116, max HP 760; retaliation 80 + 1% max HP.
public class SinnersPolicyTests
{
 [Fact]public void HeavyAtBaseIsFivePunchesAndAbout438RetaliationBeforeMargin()
 {
  var b=SinnersPolicy.Assess(500,116,760);
  Assert.True(b.Known);Assert.Equal(5,b.Punches);Assert.Equal(87.6f,b.Retaliation,3);
  Assert.Equal(438f*SinnersPolicy.Margin,b.EncounterDamageUpper,2);
 }
 [Fact]public void LightAtBaseIsTenPunchesAndExceedsTheWholePool()
 {
  var b=SinnersPolicy.Assess(500,50,760);
  Assert.Equal(10,b.Punches);Assert.True(b.EncounterDamageUpper>760);
 }
 [Fact]public void DeliveredTypeIsHeavyOnlyWithATrueHold()
 {
  Assert.Equal(50f,SinnersPolicy.DeliveredDamage(false,50,116));Assert.Equal(116f,SinnersPolicy.DeliveredDamage(true,50,116));
  Assert.Null(SinnersPolicy.DeliveredDamage(true,50,null));
 }
 [Fact]public void DamagedSinnerNeedsFewerPunches()=>Assert.Equal(2,SinnersPolicy.Assess(200,116,760).Punches);
 [Theory][InlineData(null,116f,760f,"SinnerHealthUnknown")][InlineData(500f,null,760f,"DeliveredMeleeDamageUnknown")]
 [InlineData(500f,0f,760f,"DeliveredMeleeDamageUnknown")][InlineData(500f,116f,null,"OwnMaximumHealthUnknown")]
 [InlineData(0f,116f,760f,"SinnerHealthUnknown")][InlineData(500f,1f,760f,"TooManyPunches")]
 public void UnknownOrNonsenseInputsAreNeverAGuess(float? hp,float? dmg,float? max,string reason)
 {
  var b=SinnersPolicy.Assess(hp,dmg,max);Assert.False(b.Known);Assert.Equal(reason,b.Reason);Assert.Equal(0,b.EncounterDamageUpper);
 }
 [Fact]public void HealthyInfernusWithHeavyPassesTheExistingRoamingSurvivalCheckOnlyAboveTheBudget()
 {
  // RoamingPolicy refuses Sinners when OwnHealth <= EncounterDamageUpper ("CannotFinishAlive").
  var upper=SinnersPolicy.Assess(500,116,760).EncounterDamageUpper; // about 525.6
  Assert.True(760>upper);Assert.False(500>upper);
 }
}
