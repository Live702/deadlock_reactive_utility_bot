using Bot.Contracts;
using Bot.Utility;
using Xunit;
public sealed partial class TradeTests
{
 [Fact]public void SustainedOfferCannotLaunderRecordedAggregateDeficit()
 {var decision=Policy().ChoosePressure(Frame(damage:[Damage(400,50)]));Assert.Equal("NegativeExchangeWithoutKill",decision.Reason);
  Assert.True(SustainedTradeGate.Allows(false,decision));Assert.False(SustainedTradeGate.Allows(true,decision));}
 [Fact]public void UntankedUnprovenKillCannotBypassTradeViaSustainedOffer()
 {var decision=Policy().ChoosePressure(Frame(Target(wave:0)));Assert.Equal("DiveNeedsKillAndSafeExit",decision.Reason);Assert.False(SustainedTradeGate.Allows(true,decision));}
 [Fact]public void PositiveTankedExchangeRemainsEligibleForSustainedFire()
 {var decision=Policy().ChoosePressure(Frame());Assert.True(decision.Target.HasValue);Assert.True(SustainedTradeGate.Allows(true,decision));}
 [Fact]public void AnotherPositiveStructureCannotAuthorizeRejectedStructure()
 {var good=Target(id:2);var bad=Target(id:3,wave:0);var frame=Frame() with{Targets=new(new[]{good,bad})};var policy=Policy();
  Assert.Equal(good.Entity,policy.ChoosePressure(frame).Target.Value);
  Assert.True(SustainedTradeGate.Allows(true,policy.Assess(frame,good)));Assert.False(SustainedTradeGate.Allows(true,policy.Assess(frame,bad)));}
 [Fact]public void IncompleteTradeFeedRetainsExplicitUnknownCompatibility()
 {var frame=Frame() with{DamageFeedComplete=Known(false)};var decision=Policy().ChoosePressure(frame);Assert.Equal("IncompleteDamageEvidence",decision.Reason);Assert.True(SustainedTradeGate.Allows(true,decision));}
}
