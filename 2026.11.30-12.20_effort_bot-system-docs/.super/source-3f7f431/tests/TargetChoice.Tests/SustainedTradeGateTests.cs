using Bot.Contracts;
using Bot.Utility;
using Xunit;
public class SustainedTradeGateTests
{
 static TowerTradeDecision D(string reason)=>new(true,default,-5,0,0,0,0,99,212.5f,0,null,false,false,reason);
 [Theory][InlineData("NegativeExchangeWithoutKill")][InlineData("DiveNeedsKillAndSafeExit")][InlineData("ExitHpBelowMinimum")][InlineData("NonPositiveTradeValue")]
 public void ExplicitSharedCostRefusalCannotBecomeScore30Offer(string reason)
 {Assert.False(SustainedTradeGate.Allows(true,D(reason)));Assert.True(SustainedTradeGate.Allows(false,D(reason)));}
 [Theory][InlineData("PositiveSupportedTrade")][InlineData("IncompleteDamageEvidence")][InlineData("OwnResourcesUnknown")][InlineData("IneligibleTarget")]
 public void PositiveOrUnknownKeepsExistingBehavior(string reason)=>Assert.True(SustainedTradeGate.Allows(true,D(reason)));
 [Fact]public void MissingAssessmentIsUnknownNotAnInventedVeto()=>Assert.True(SustainedTradeGate.Allows(true,null));
}
