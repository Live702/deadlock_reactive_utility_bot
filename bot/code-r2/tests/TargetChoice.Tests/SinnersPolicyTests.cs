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
public class SinnersMeleeStateTests
{
 static readonly BotSession Actor=new(new(1),new(2),new(1),new(1));
 static readonly EntityRef Sinner=new(new(9),new(1),new(1));
 static SinnersMeleeObservation O(double t,float own=760,int? hp=500,bool selected=true,bool fresh=true,bool inRange=true,bool? alive=true,float? dmg=116,float? required=.5f,bool threat=false)
  =>new(Actor,Sinner,t,selected,fresh,alive,inRange,own,760,hp,dmg,required,threat);
 static SinnersMeleeState Started(){var s=new SinnersMeleeState();s.Selected(Actor,Sinner,0);return s;}
 [Fact]public void OnePunchIsHoldForPointEightThenReleaseThenRecovery()
 {
  var s=Started();
  Assert.Equal(SinnersMeleeAction.HoldHeavy,s.Tick(O(0)).Action);
  Assert.Equal(SinnersMeleeAction.HoldHeavy,s.Tick(O(.5)).Action);
  var r=s.Tick(O(.81));Assert.Equal(SinnersMeleeAction.Release,r.Action);Assert.Equal(1,r.Attempts);
  Assert.Equal(SinnersMeleeAction.None,s.Tick(O(1.0)).Action); // recovery .6 s
  Assert.Equal(SinnersMeleeAction.HoldHeavy,s.Tick(O(1.45,own:672,hp:384)).Action);
 }
 [Fact]public void LosingSightOrRangeReleasesAnOwnedHoldWithoutExhausting()
 {
  var s=Started();s.Tick(O(0));
  var r=s.Tick(O(.3,inRange:false));Assert.Equal(SinnersMeleeAction.Release,r.Action);Assert.False(r.Exhausted);
  Assert.Equal(SinnersMeleeAction.None,s.Tick(O(.4,fresh:false)).Action);
 }
 [Fact]public void BudgetIsRecheckedBeforeEveryPunch()
 {
  var s=Started();
  // n2: own HP - remaining windows x 87.6 must stay above 30% of 760 (228). 300 - 3 x 87.6 = 37: refused.
  var r=s.Tick(O(0,own:300,hp:300));Assert.Equal("RemainingRetaliationBreachesRetreatFloor",r.Reason);Assert.True(r.Exhausted);
  Assert.False(s.CanOffer(Actor,Sinner));
 }
 [Fact]public void RetreatFloorAndUnknownDamageStop()
 {
  Assert.Equal("AtOrBelowRetreatFloor",Started().Tick(O(0,own:228)).Reason);
  Assert.StartsWith("BudgetUnknown",Started().Tick(O(0,dmg:null)).Reason);
  Assert.StartsWith("BudgetUnknown",Started().Tick(O(0,hp:null)).Reason);
 }
 [Fact]public void LightOnlyDamageIsRefusedAtBase()=>Assert.Equal("RemainingRetaliationBreachesRetreatFloor",Started().Tick(O(0,dmg:50)).Reason);
 [Fact]public void TripBudgetEndsTheVisit()
 {
  var s=Started();s.Tick(O(0));var r=s.Tick(O(SinnersMeleeState.TripSeconds+.1));Assert.True(r.Exhausted);Assert.Equal("TripBudget",r.Reason);
 }
 [Fact]public void ANewSinnerResetsTheState()
 {
  var s=Started();s.Tick(O(0,own:300,hp:300));Assert.False(s.CanOffer(Actor,Sinner));
  var other=new EntityRef(new(10),new(1),new(1));Assert.True(s.CanOffer(Actor,other));
 }
 // n2 16:49: hold = native required + 0.1 s, capped at 1.0 s; a required time above 0.9 s (or Unknown) = no window.
 [Theory][InlineData(.5f,.6)][InlineData(.85f,.95)][InlineData(.9f,1.0)]
 public void HoldIsRequiredPlusATenthCappedAtOneSecond(float required,double expected)=>Assert.Equal(expected,SinnersMeleeState.HoldFor(required)!.Value,6);
 [Theory][InlineData(.95f)][InlineData(0f)][InlineData(float.NaN)]
 public void RequiredHoldAboveNineTenthsOrInvalidMeansNoWindow(float required)
 {
  Assert.Null(SinnersMeleeState.HoldFor(required));
  var r=Started().Tick(O(0,required:required));Assert.Equal("RequiredHoldUnknownOrAboveCap",r.Reason);Assert.Equal(SinnersMeleeAction.None,r.Action);
 }
 [Fact]public void UnknownRequiredHoldMeansNoWindow()=>Assert.Equal("RequiredHoldUnknownOrAboveCap",Started().Tick(O(0,required:null)).Reason);
 [Fact]public void HoldLastsTheNativeRequirementPlusMargin()
 {
  var s=Started();s.Tick(O(0,required:.3f));
  Assert.Equal(SinnersMeleeAction.HoldHeavy,s.Tick(O(.35,required:.3f)).Action);
  Assert.Equal(SinnersMeleeAction.Release,s.Tick(O(.41,required:.3f)).Action);
 }
 [Fact]public void AtMostNPlusOneWindowsAndNeverMoreThanEight()
 {
  // Sinner never loses HP (a failing heavy): N = 5 at the first window, so 6 windows, then WindowCap.
  var s=Started();double t=0;int windows=0;SinnersMeleeDecision last=default;
  for(int i=0;i<200&&!last.Exhausted;i++){last=s.Tick(O(t));if(last.Reason=="BeginHeavy")windows++;t+=.1;}
  Assert.Equal(6,windows);Assert.Equal("WindowCap",last.Reason);
  Assert.Equal(8,SinnersMeleeState.MaximumWindows);
  // A weak hit (N = 20 at 25 damage, cap 21) is still capped at 8: big-HP owner so the floor never binds.
  var w=new SinnersMeleeState();w.Selected(Actor,Sinner,0);t=0;windows=0;last=default;
  for(int i=0;i<400&&!last.Exhausted;i++){last=w.Tick(new(Actor,Sinner,t,true,true,true,true,100000,100000,500,25,.5f,false));if(last.Reason=="BeginHeavy")windows++;t+=.1;}
  Assert.Equal(8,windows);
 }
 [Fact]public void ThreatCancelsAndReleasesImmediately()
 {
  var s=Started();s.Tick(O(0));
  var r=s.Tick(O(.2,threat:true));Assert.Equal(SinnersMeleeAction.Release,r.Action);Assert.Equal("ThreatCancel",r.Reason);
  Assert.Equal(SinnersMeleeAction.None,s.Tick(O(.3,threat:true)).Action);
 }
}
