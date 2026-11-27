using Bot.Contracts;
using Bot.Utility;
using MetaBot.Model;
using System.Numerics;
using Xunit;
public class RuneTests
{
 static readonly BotSession Actor=new(new(1),new(2),new(1),new(1));
 static readonly EntityRef Target=new(new(7),new(1),new(1));
 static RunePickupObservation Pickup(int site=0)=>new(Target,site,new(0,0,0),true,true,true);
 static RuneObservation O(double now=300,float wave=0,PhaseSafetyState safety=PhaseSafetyState.Safe)=>new(
  new(Actor,new(new(100),new(10),default),new(116),new(1),new(1),new(6875)),true,now,new(0,0,0),100,100,safety,wave,0,new([Pickup()]));
 static RuneMeleeObservation M(double now,bool selected=true,bool? ready=true)=>new(Actor,100,now,Target,selected,true,true,true,true,true,true,ready);
 [Fact] public void DefaultOffAndBeforeFiveMinutesNeverOffer()
 {Assert.False(RunePolicy.Choose(false,O()).Offer);Assert.False(RunePolicy.Choose(true,O(299.999)).Offer);Assert.True(RunePolicy.Choose(true,O()).Offer);}
 [Theory][InlineData(0)][InlineData(1)]public void BothSitesUseCurrentActualPickup(int site)
 {var c=RunePolicy.Choose(true,O() with{Pickups=new([Pickup(site)])});Assert.True(c.Offer);Assert.Equal(site,c.Site);}
 [Fact] public void ClockAndMapDoNotManufactureAvailability()
 {
  Assert.False(RunePolicy.Choose(true,O(900) with{Pickups=OwnedValues<RunePickupObservation>.Empty}).Offer);
  foreach(var p in new[]{Pickup() with{OwnSight=false},Pickup() with{Active=null},Pickup() with{Active=false},Pickup() with{Interactive=null},Pickup() with{Interactive=false},Pickup(2),Pickup() with{Entity=Target with{Match=new(2)}}})
   Assert.False(RunePolicy.Choose(true,O() with{Pickups=new([p])}).Offer);
 }
 [Fact] public void WaveDangerAndSafeAreaChangeComparableUtilityValue()
 {
  float score=RunePolicy.Choose(true,O()).Score;
  Assert.Equal(score-5,RunePolicy.Choose(true,O(wave:5)).Score);
  Assert.True(RunePolicy.Choose(true,O(safety:PhaseSafetyState.Unknown)).Score<score);
  Assert.True(RunePolicy.Choose(true,O(safety:PhaseSafetyState.Dangerous)).Score<0);
  Assert.True(RunePolicy.Choose(true,O() with{ExpectedDamage=100}).Score<score);
  Assert.True(RunePolicy.Choose(true,O() with{Health=10}).Score<score);
  Assert.True(RunePolicy.Choose(true,O() with{Self=new(2800,0,0)}).Score<score);
 }
 [Fact]public void InvalidHealthOrTimeRefuses()
 {foreach(var o in new[]{O(double.NaN),O() with{Health=0},O() with{MaximumHealth=float.NaN},O() with{Unlocked=false}})Assert.False(RunePolicy.Choose(true,o).Offer);}
 [Fact]public void OfferedButNotSelectedNeverStartsMelee()
 {var p=new RuneMeleeState();Assert.Equal(RuneMeleeAction.None,p.Tick(M(0)).Action);Assert.Equal(0,p.Attempts);}
 [Fact]public void HeavyHoldReleaseAndRecoveryAreBounded()
 {
  var p=new RuneMeleeState();p.Selected(Actor,Target,0);
  Assert.Equal(RuneMeleeAction.HoldHeavy,p.Tick(M(0)).Action);
  Assert.Equal(RuneMeleeAction.HoldHeavy,p.Tick(M(.79,ready:false)).Action); // charging is not ready-to-start
  Assert.Equal(RuneMeleeAction.Release,p.Tick(M(.81)).Action);
  Assert.Equal(RuneMeleeAction.None,p.Tick(M(1.5)).Action);
  Assert.Equal(RuneMeleeAction.HoldHeavy,p.Tick(M(2.02)).Action);
 }
 [Fact]public void ThreeAttemptsThenNoOfferForThatGeneration()
 {
  var p=new RuneMeleeState();p.Selected(Actor,Target,0);
  for(int i=0;i<3;i++){p.Tick(M(i*3));p.Tick(M(i*3+.81));}
  Assert.Equal(3,p.Attempts);Assert.True(p.Exhausted);Assert.False(p.CanOffer(Actor,Target,10));
  Assert.Equal(RuneMeleeAction.None,p.Tick(M(10)).Action);
  Assert.True(p.CanOffer(Actor,Target with{Id=new(8)},10));
 }
 [Fact]public void ReselectingSameTripDoesNotRenewTwentySecondBudget()
 {
  var p=new RuneMeleeState();p.Selected(Actor,Target,0);p.Selected(Actor,Target,19);
  Assert.False(p.CanOffer(Actor,Target,20));Assert.True(p.Tick(M(20)).Exhausted);
 }
 [Fact]public void LosingSightOrActivityReleasesOnlyOurCharge()
 {
  foreach(bool loseSight in new[]{true,false})
  {
   var p=new RuneMeleeState();p.Selected(Actor,Target,0);p.Tick(M(0));
   var o=M(.2) with{Selected=loseSight,FreshOwnSight=!loseSight};
   Assert.Equal(RuneMeleeAction.Release,p.Tick(o).Action);
   Assert.Equal(RuneMeleeAction.None,p.Tick(o).Action);
  }
 }
 [Fact]public void EachRequiredMeleeFactCanRefuseStart()
 {
  foreach(var o in new[]{M(0) with{FreshOwnSight=false},M(0) with{Active=null},M(0) with{Interactive=false},M(0) with{InRadius=false},M(0) with{Facing=false},M(0) with{BindingKnown=false},M(0) with{Ready=null}})
  {var p=new RuneMeleeState();p.Selected(Actor,Target,0);Assert.Equal(RuneMeleeAction.None,p.Tick(o).Action);}
 }
 [Fact]public void RespawnGetsFreshBudgetButOldLifeCannotPressOrRelease()
 {
  var next=Actor with{Life=new(2)};var p=new RuneMeleeState();p.Selected(Actor,Target,0);p.Tick(M(0));
  Assert.Equal((0UL,0UL),RuneButtonDelivery.Compose(Actor,next,100,101,true,RuneMeleeAction.HoldHeavy,true));
  p.Selected(next,Target,1);Assert.Equal(0,p.Attempts);Assert.True(p.CanOffer(next,Target,1));
 }
 [Fact]public void LivePreviousFrameCurrentCommandPatternProducesHeavyThenRelease()
 {
  Assert.Equal((0UL,RuneButtonDelivery.Weapon1),RuneButtonDelivery.Compose(Actor,Actor,100,101,true,RuneMeleeAction.HoldHeavy,false));
  Assert.Equal((RuneButtonDelivery.Weapon1,0UL),RuneButtonDelivery.Compose(Actor,Actor,151,152,true,RuneMeleeAction.Release,true));
  Assert.Equal((RuneButtonDelivery.Weapon1,0UL),RuneButtonDelivery.Compose(Actor,Actor,100,102,true,RuneMeleeAction.HoldHeavy,true));
  Assert.Equal((0UL,0UL),RuneButtonDelivery.Compose(Actor,Actor,100,102,true,RuneMeleeAction.HoldHeavy,false));
  Assert.Equal(4294967296UL,RuneButtonDelivery.Weapon1);
 }
 [Fact]public void RuneFieldsAreStrippedWithoutExplicitOwnSightGrant()
 {
  var raw=new ObservedEntity(7,0,Vector3.Zero,"RunePickup"){Rune=new(true,true)};
  Assert.Null(PolicyFields.Scope(raw,new(Visibility.Visible,0,"team sight",PolicyFields.Seen)).Rune);
  Assert.Null(PolicyFields.Scope(raw,new(Visibility.Visible,0,"team sight",PolicyFields.Seen|PolicyField.RuneAvailability)).Rune);
  Assert.NotNull(PolicyFields.Scope(raw,new(Visibility.Visible,0,"own",PolicyFields.Seen|PolicyField.RuneAvailability|PolicyField.SelfLineOfFire,2,true)).Rune);
 }
 [Theory][InlineData(0,false,GamePhase.LANING)][InlineData(0,true,GamePhase.ROAMING)][InlineData(2,false,GamePhase.ENDING)]
 public void RuneRemainsAlwaysAfterFiveMinutesInEveryPhase(int walkers,bool roaming,GamePhase expected)
 {
  var envelope=O().Envelope;
  Fact<T> K<T>(T value)=>new(KnowledgeState.Known,new(true,value),default,new(new(envelope.Issued,envelope.ExpiresAfterTick,envelope.Observation),EvidenceSource.OwnObservable,new(new(1),new(1),envelope.Observation)));
  var gate=new PhaseGatePolicy(new(true,TransitionSeconds:0)).Choose(new(envelope,K(walkers),new(BothOtherLanesRoaming:roaming),K(new Seconds(300)),
   new(PhaseSafetyState.Safe,500,null,0,0,"test"),K(0),K(0),K(new Hp(100)),K(new Hp(0))));
  Assert.Equal(expected,gate.Phase);Assert.True(gate.CanOffer(PhaseOption.Rune));
  Assert.True(RunePolicy.Choose(true,O() with{Unlocked=gate.CanOffer(PhaseOption.Rune)}).Offer);
 }
 [Fact]public void DisappearanceDoesNotProduceAnyCollectionOutcome()
 {var p=new RuneMeleeState();p.Selected(Actor,Target,0);p.Tick(M(0));var result=p.Tick(M(1) with{Active=false});Assert.Equal("NoCurrentQualifiedRune",result.Reason);}
}
