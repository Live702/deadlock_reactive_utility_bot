using Bot.Contracts;
using Bot.Utility;
using Xunit;
public class AntiOscillationTests
{
 static readonly ChoiceIdentity Lane=new(0,-1,0),Retreat=new(4,-1,0),Camp=new(20,5,4),Fight=new(30,7,0);
 static BotSession A(uint life=1)=>new(new(1),new(1),new(1),new(life));
 // Reactive argmax with the guard's additive terms, as the production pass applies them.
 static ChoiceIdentity Decide(OscillationGuard g,double now,params (ChoiceIdentity Id,float Score,bool Legacy)[] options)
 {
  var best=options[0].Id;float top=float.NegativeInfinity;
  foreach(var o in options){float s=o.Score+g.Adjust(1,now,o.Id,o.Legacy,o.Id==Retreat).Delta;if(s>top){top=s;best=o.Id;}}
  g.Observe(1,now,best,options.Select(o=>o.Id).ToArray());return best;
 }
 static int Flips(IEnumerable<ChoiceIdentity> picks){int n=0;ChoiceIdentity? last=null;foreach(var p in picks){if(last is{} l&&l!=p)n++;last=p;}return n;}
 // Run 88 shape: camp ~13.3 (phase option, no switching cost) against a LanePresence score that
 // crosses it each 0.2 s decision as the wave front moves. 2:04 to 2:15 is 11 s, 55 decisions.
 static float WaveScore(int k)=>k%2==0?13.9f:12.9f;
 [Fact] public void Run88NearTieWithoutGuardFlipsEveryDecision()
 {
  var picks=new List<ChoiceIdentity>();ChoiceIdentity? incumbent=null;
  for(int k=0;k<55;k++)
  {
   // Existing behaviour: legacy LanePresence pays 0.5 when the camp is held; the camp pays nothing.
   float lane=WaveScore(k)-(incumbent==Camp?.5f:0);var pick=lane>=13.3f?Lane:Camp;picks.Add(pick);incumbent=pick;
  }
  Assert.True(Flips(picks)>=10);
 }
 [Fact] public void Run88NearTieWithGuardChangesMindAtMostTwice()
 {
  var g=new OscillationGuard();var picks=new List<ChoiceIdentity>();ChoiceIdentity? incumbent=null;
  for(int k=0;k<55;k++)
  {
   float lane=WaveScore(k)-(incumbent==Camp?.5f:0);
   var pick=Decide(g,k*.2,(Lane,lane,true),(Camp,13.3f,false));picks.Add(pick);incumbent=pick;
  }
  Assert.True(Flips(picks)<=2,$"flips={Flips(picks)}");
 }
 [Fact] public void ClearlyBetterChoiceStillWinsDuringDwell()
 {
  var g=new OscillationGuard();
  Assert.Equal(Lane,Decide(g,0,(Lane,10,true),(Camp,9,false)));
  Assert.Equal(Camp,Decide(g,.2,(Lane,10,true),(Camp,13,false)));
 }
 [Fact] public void ReturnPenaltyGrowsWithEachAbandonment()
 {
  var g=new OscillationGuard();
  g.Observe(1,0,Camp,[Camp,Lane]);g.Observe(1,2,Lane,[Camp,Lane]);
  float first=g.Adjust(1,2.2,Camp,false,false).ReturnPenalty;
  g.Observe(1,3,Camp,[Camp,Lane]);g.Observe(1,5,Lane,[Camp,Lane]);
  float second=g.Adjust(1,5.2,Camp,false,false).ReturnPenalty;
  Assert.True(first>0);Assert.True(second>first*1.5f);Assert.Equal(2,g.Abandonments(Camp));
 }
 [Fact] public void PenaltyIsShortLived()
 {
  var g=new OscillationGuard();g.Observe(1,0,Camp,[Camp,Lane]);g.Observe(1,1,Lane,[Camp,Lane]);
  Assert.True(g.Adjust(1,5,Camp,false,false).ReturnPenalty>0);
  g.Observe(1,13.5,Lane,[Camp,Lane]);
  Assert.Equal(0,g.Adjust(1,13.6,Camp,false,false).ReturnPenalty);
 }
 [Fact] public void PenaltyLiftsWhenExitCauseResolvesSoCleanUpReturnIsOrdinaryUtility()
 {
  // Left the camp for a fight; the fight option disappears (pressure gone); the farm is still there.
  var g=new OscillationGuard();
  g.Observe(1,0,Camp,[Camp,Lane]);g.Observe(1,2,Fight,[Camp,Lane,Fight]);
  Assert.True(g.Adjust(1,2.2,Camp,false,false).ReturnPenalty>0);
  g.Observe(1,4,Fight,[Camp,Lane]);
  var after=g.Adjust(1,4.2,Camp,false,false);
  Assert.Equal(0,after.ReturnPenalty);Assert.True(after.Lifted);
  Assert.Equal(Camp,Decide(g,4.4,(Lane,10,true),(Camp,12,false),(Fight,5,false)));
 }
 // A2, run 92 shape: Escape's score crosses CatchOwnWave's every 0.2 s decision (danger jitter).
 static ChoiceIdentity DecideEscape(OscillationGuard g,double now,float lane,float escape,bool emergency=false)
 {
  float l=lane+g.Adjust(1,now,Lane,true,emergency).Delta,e=escape+g.Adjust(1,now,Retreat,true,emergency,escape:true).Delta;
  var pick=e>l?Retreat:Lane;g.Observe(1,now,pick,[Lane,Retreat]);return pick;
 }
 [Fact] public void Run92EscapeJitterChangesMindAtMostTwiceAMinute()
 {
  var g=new OscillationGuard();var picks=new List<ChoiceIdentity>();
  for(int k=0;k<300;k++)picks.Add(DecideEscape(g,k*.2,10f,k%2==0?10.4f:9.6f));
  Assert.True(Flips(picks)<=2,$"flips={Flips(picks)}");
 }
 [Fact] public void ClearDangerStillEscapesAndStaysForTheDwell()
 {
  var g=new OscillationGuard();DecideEscape(g,0,10,5);
  Assert.Equal(Retreat,DecideEscape(g,.2,10,13));
  Assert.Equal(Retreat,DecideEscape(g,1.0,10,9));
  Assert.Equal(Lane,DecideEscape(g,3.0,10,5));
 }
 [Theory][InlineData(true,.30f,true)][InlineData(true,.10f,true)][InlineData(true,.31f,false)][InlineData(false,.10f,false)][InlineData(true,null,false)][InlineData(true,float.NaN,false)]
 public void LowHealthRetreatKeepsExemption(bool retreat,float? hp,bool expected)=>Assert.Equal(expected,OscillationGuard.LowHealthRetreatExempt(retreat,hp));
 [Fact] public void LowHealthRetreatEscapesWithoutTheEnterMargin()
 {var g=new OscillationGuard();DecideEscape(g,0,10,5);float e=10.6f+g.Adjust(1,.2,Retreat,true,OscillationGuard.LowHealthRetreatExempt(true,.25f),escape:true).Delta;Assert.Equal(10.6f,e,3);}
 [Fact] public void TrueEmergencyEscapesInstantly()
 {var g=new OscillationGuard();DecideEscape(g,0,10,5);Assert.Equal(Retreat,DecideEscape(g,.2,10,10.1f,emergency:true));}
 [Fact] public void ReturningToWaveAfterEscapePaysTheReturnPenalty()
 {
  var g=new OscillationGuard();DecideEscape(g,0,10,5);Assert.Equal(Retreat,DecideEscape(g,.2,10,13));
  Assert.True(g.Adjust(1,3,Lane,true,false).ReturnPenalty>0);
 }
 [Fact] public void SafetyIsNeverHeldBackOrPenalised()
 {
  var g=new OscillationGuard();g.Observe(1,0,Retreat,[Retreat,Lane]);g.Observe(1,1,Lane,[Retreat,Lane]);
  Assert.Equal(0,g.Adjust(1,1.2,Retreat,true,exempt:true).Delta);
  Assert.Equal(0,g.Adjust(1,1.2,Lane,true,exempt:true).Delta);
 }
 [Fact] public void PhaseOptionsPaySwitchingCostLegacyOptionsDoNotPayTwice()
 {
  var g=new OscillationGuard();g.Observe(1,0,Lane,[Lane,Camp]);
  Assert.Equal(1f,g.Adjust(1,.5,Lane,true,false).Delta,3);
  Assert.Equal(0,g.Adjust(1,5,Lane,true,false).Delta);
  Assert.Equal(-.5f,g.Adjust(1,5,Camp,false,false).Delta,3);
  Assert.Equal(0,g.Adjust(1,5,Retreat,true,false).Delta);
 }
 [Fact] public void LifeChangeOrClockRewindResets()
 {
  var g=new OscillationGuard();g.Observe(1,0,Camp,[Camp]);g.Observe(1,1,Lane,[Camp,Lane]);
  Assert.True(g.Adjust(2,1.2,Camp,false,false).ReturnPenalty==0);Assert.Null(g.Current);
  g.Observe(1,5,Camp,[Camp]);g.Observe(1,6,Lane,[Camp,Lane]);
  Assert.Equal(0,g.Adjust(1,2,Camp,false,false).ReturnPenalty);
 }
 [Fact] public void FlipRecordNamesBothSidesAndHeldTime()
 {
  var g=new OscillationGuard();Assert.Null(g.Observe(1,0,Lane,[Lane]));
  var f=g.Observe(1,1.5,Camp,[Lane,Camp]);
  Assert.NotNull(f);Assert.Equal(Lane,f!.Value.From);Assert.Equal(Camp,f.Value.To);Assert.Equal(1.5,f.Value.HeldSeconds,3);Assert.Null(g.Observe(1,1.7,Camp,[Lane,Camp]));
 }
 [Fact] public void InvalidProfileRejected()=>Assert.Throws<ArgumentException>(()=>new OscillationGuard(new(ReturnPenaltyGrowth:.5f)));
 [Fact] public void TripThatKeepsLosingSelectionReturnsAfterGrace()
 {
  var s=new CampTripState();s.SelectedApproach(A(),3,0);
  s.NotSelected(A(),.2);Assert.Equal(CampTripPhase.Approaching,s.Phase);
  s.NotSelected(A(),.8);Assert.Equal(CampTripPhase.Approaching,s.Phase);
  s.NotSelected(A(),1.3);Assert.Equal(CampTripPhase.Returning,s.Phase);
  Assert.Equal("SelectorAbandonedReturn",s.Read(new(A(),1.4,false,false,false,true,1000)).Reason);
 }
 [Fact] public void RewinningResetsLostSelectionGrace()
 {
  var s=new CampTripState();s.Selected(A(),3,0);
  s.NotSelected(A(),.2);s.Selected(A(),3,.4);s.NotSelected(A(),1.3);
  Assert.Equal(CampTripPhase.Farming,s.Phase);
  s.NotSelected(A(),2.4);Assert.Equal(CampTripPhase.Returning,s.Phase);
 }
 [Fact] public void IdleTripIgnoresSelectorFeedback()
 {var s=new CampTripState();s.NotSelected(A(),0);s.NotSelected(A(),5);Assert.Equal(CampTripPhase.Idle,s.Phase);}
}
public class DestinationThreatTests
{
 static readonly ChoiceIdentity Lane=new(0,-1,0),Retreat=new(4,-1,0);
 // Run 93 loop: the lane stand is under fire (danger 4). The bot is either at the stand or retreated out of range.
 static int Simulate(bool destinationKeyed)
 {
  var g=new OscillationGuard();bool atLane=true;int flips=0;ChoiceIdentity? last=null;
  for(int k=0;k<300;k++) // 60 s of 0.2 s decisions
  {
   double now=k*.2;float standDanger=4,current=atLane?4:0;
   float? threat=DestinationThreat.Select(destinationKeyed,true,0,standDanger,current);
   float lane=12-(threat??0)*1.5f+g.Adjust(1,now,Lane,true,false).Delta;
   float retreat=9+g.Adjust(1,now,Retreat,true,false,escape:true).Delta;
   var pick=retreat>lane?Retreat:Lane;g.Observe(1,now,pick,[Lane,Retreat]);
   if(last is{} l&&l!=pick)flips++;last=pick;
   atLane=pick==Lane; // the bot moves to where the winner puts it
  }
  return flips;
 }
 [Fact] public void CurrentPositionThreatLoopsEvenWithTheGuard()=>Assert.True(Simulate(false)>=8,$"flips={Simulate(false)}");
 [Fact] public void StandKeyedThreatHoldsTheRetreat()=>Assert.True(Simulate(true)<=1,$"flips={Simulate(true)}");
 [Fact] public void FallsBackToCurrentWhenTheStandIsUnknownOrOff()
 {
  Assert.Equal(2f,DestinationThreat.Select(false,true,0,5,2));
  Assert.Equal(2f,DestinationThreat.Select(true,false,0,5,2));
  Assert.Equal(2f,DestinationThreat.Select(true,true,1,5,2));
  Assert.Equal(2f,DestinationThreat.Select(true,true,0,float.NaN,2));
  Assert.Equal(5f,DestinationThreat.Select(true,true,0,5,2));
 }
}
public class EmergencyExemptTests
{
 [Theory][InlineData(true,false,.30f,true)][InlineData(true,false,.29f,true)][InlineData(true,false,.31f,false)][InlineData(true,false,.9f,false)]
 [InlineData(false,true,.9f,true)][InlineData(false,false,.1f,false)][InlineData(true,false,null,false)]
 public void HotStoveExemptsOnlyOnARealHpEmergency(bool hot,bool windup,float? hp,bool expected)=>Assert.Equal(expected,OscillationGuard.EmergencyExempt(hot,windup,hp));
}
public class EmergencyTimeToDeathTests
{
 [Theory][InlineData(.8f,.5f,true)][InlineData(.8f,.39f,false)][InlineData(.6f,.31f,true)][InlineData(.6f,0f,false)][InlineData(.6f,null,false)][InlineData(.6f,float.NaN,false)]
 public void HotStoveExemptsWhenTimeToDeathIsUnderTwoSeconds(float hp,float? rate,bool expected)=>Assert.Equal(expected,OscillationGuard.EmergencyExempt(true,false,hp,rate));
 [Fact] public void TimeToDeathNeedsHotStove()=>Assert.False(OscillationGuard.EmergencyExempt(false,false,.5f,2f));
}
