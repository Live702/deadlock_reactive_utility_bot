using Bot.Contracts;
using Bot.Utility;
using MetaBot.Decision;
using MetaBot.Decision.Selection;
using Xunit;
public class RuneApproachTests
{
 static readonly BotSession Actor=new(new(1),new(2),new(1),new(1));
 static readonly MessageEnvelope Env=new(Actor,new(new(100),new(10),default),new(116),new(1),new(1),new(6875));
 static RuneApproachObservation O(double time=300)=>new(Env,time,0,new(0,0,0),new(600,0,0),100,100,PhaseSafetyState.Safe,0,0,false);
 [Fact]public void FiveMinutesPublicUnseenSiteCanOfferAndWinInLaning()
 {
  var c=RuneApproachPolicy.Choose(true,O());Assert.True(c.Offer);Assert.Equal(0,c.Site);Assert.Contains("OccupancyUnknown",c.Reason);
  ScoredOption[] options=[new(new(ActivityKind.LanePresence,0,0),Estimate.From(1,SourceId.Utility)),new(new(ActivityKind.TakeRune,0,0),Estimate.From(c.Score,SourceId.Utility))];
  Assert.Equal(ActivityKind.TakeRune,new UtilitySelector().Select(options,new OptionAssessment[2]).Key.Kind);
 }
 [Fact]public void OffBeforeTimeAndKnownConsumedWindowDoNotPropose()
 {Assert.False(RuneApproachPolicy.Choose(false,O()).Offer);Assert.False(RuneApproachPolicy.Choose(true,O(299.99)).Offer);Assert.False(RuneApproachPolicy.Choose(true,O() with{KnownConsumedThisWindow=true}).Offer);}
 [Theory][InlineData(300,1)][InlineData(599.99,1)][InlineData(600,2)][InlineData(900,3)]
 public void CadenceIsPublicSpawnWindowNotClaimedAvailability(double time,int expected)=>Assert.Equal(expected,RuneApproachPolicy.Window(time));
 [Fact]public void WaveDangerTravelAndUnknownSafetyRemainRealCosts()
 {
  float score=RuneApproachPolicy.Choose(true,O()).Score;
  Assert.Equal(score-5,RuneApproachPolicy.Choose(true,O() with{WaveOpportunityCost=5}).Score);
  Assert.True(RuneApproachPolicy.Choose(true,O() with{Safety=PhaseSafetyState.Unknown}).Score<score);
  Assert.True(RuneApproachPolicy.Choose(true,O() with{Safety=PhaseSafetyState.Dangerous}).Score<0);
  Assert.True(RuneApproachPolicy.Choose(true,O() with{ExpectedDamage=100}).Score<score);
 }
 [Fact]public void OfferingDoesNotStartTripOrCreateMeleeInput()
 {
  var visit=new RuneVisitState();Assert.True(visit.CanOffer(Actor,1,0));Assert.Equal(RuneVisitStage.Idle,visit.Stage);
  var melee=new RuneMeleeState();var obs=new RuneMeleeObservation(Actor,100,0,default,true,false,null,null,false,false,true,true);
  Assert.Equal(RuneMeleeAction.None,melee.Tick(obs).Action);Assert.Equal(0,melee.Attempts);
 }
 [Fact]public void EmptyOrUnseenArrivalEndsAfterBoundedLookWithoutClearCredit()
 {
  var v=new RuneVisitState();v.Selected(Actor,1,0);v.Observe(Actor,1,1,true,500,false);Assert.Equal(RuneVisitStage.Approaching,v.Stage);
  v.Observe(Actor,1,2,true,100,false);Assert.Equal(RuneVisitStage.Inspecting,v.Stage);
  v.Observe(Actor,1,3.99,true,100,false);Assert.True(v.Active);v.Observe(Actor,1,4,true,100,false);
  Assert.False(v.Active);Assert.Equal(RuneVisitStage.Backoff,v.Stage);Assert.False(v.KnownConsumedThisWindow);Assert.Contains("NoCollectionCredit",v.Reason);
  Assert.False(v.CanOffer(Actor,1,63.9));Assert.True(v.CanOffer(Actor,1,64));
 }
 [Fact]public void CurrentOwnQualifiedPickupPromotesButDoesNotRelaxMeleeGate()
 {
  var v=new RuneVisitState();v.Selected(Actor,1,0);v.Observe(Actor,1,1,true,100,true);Assert.Equal(RuneVisitStage.Engaging,v.Stage);
  Assert.False(v.KnownConsumedThisWindow);
  var target=new EntityRef(new(7),new(1),Actor.Match);var melee=new RuneMeleeState();melee.Selected(Actor,target,1);
  var o=new RuneMeleeObservation(Actor,100,1,target,true,false,true,true,true,true,true,true);
  Assert.Equal(RuneMeleeAction.None,melee.Tick(o).Action); // public/partial proof never becomes own LOS
  Assert.Equal(RuneMeleeAction.HoldHeavy,melee.Tick(o with{FreshOwnSight=true}).Action);
 }
 [Fact]public void RepeatedWinnerCannotRenewFortySecondBudget()
 {var v=new RuneVisitState();v.Selected(Actor,1,0);v.Selected(Actor,1,39);v.Observe(Actor,1,40,true,500,false);Assert.False(v.Active);Assert.Contains("TripBudget",v.Reason);}
 [Fact]public void LosingUtilityOrExhaustedMeleeReturnsToOrdinaryChoices()
 {
  var v=new RuneVisitState();v.Selected(Actor,1,0);v.Observe(Actor,1,1,false,100,false);Assert.False(v.Active);
  v=new();v.Selected(Actor,1,0);v.Refuse(2,"KnownPickupMeleeBudgetExhausted");Assert.False(v.Active);Assert.False(v.CanOffer(Actor,1,3));
 }
 [Fact]public void OwnedEffectMemorySurvivesPawnLifeButNotNextSpawnOrOtherMatch()
 {
  var k=new RuneWindowKnowledge();var seat=new BotId(99);Assert.False(k.Consumed(Actor.Match,seat,0,1));
  k.ObserveOwnedBuffGain(Actor.Match,seat,0,1);Assert.True(k.Consumed(Actor.Match,seat,0,1));
  Assert.False(k.Consumed(Actor.Match,seat,0,2));Assert.False(k.Consumed(new(2),seat,0,1));Assert.False(k.Consumed(Actor.Match,seat,1,1));
 }
 [Fact]public void DifferentLifeOrNewWindowGetsFreshActionBudgetButNoFalseCollection()
 {
  var v=new RuneVisitState();v.Selected(Actor,1,0);v.Observe(Actor,1,40,true,500,false);Assert.False(v.CanOffer(Actor,1,41));
  Assert.True(v.CanOffer(Actor with{Life=new(2)},1,42));Assert.False(v.KnownConsumedThisWindow);
  v.ObserveOwnedBuffGain(Actor,1,43);Assert.False(v.CanOffer(Actor,1,44));Assert.True(v.CanOffer(Actor,2,45));
 }
}
