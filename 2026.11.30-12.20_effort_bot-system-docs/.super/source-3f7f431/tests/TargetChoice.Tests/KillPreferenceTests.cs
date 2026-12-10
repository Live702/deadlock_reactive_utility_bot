using Bot.Contracts;
using Bot.Utility;
using Xunit;
public class KillPreferenceTests
{
 static BotSession Actor(uint life=1)=>new(new(1),new(1),new(1),new(life));
 static Fact<T> K<T>(T value,double at=1)=>new(KnowledgeState.Known,new(true,value),default,new(new(new(new((long)(at*64)),new(at),default),new(1000),new(1)),EvidenceSource.SelfSeen,new(new(1),new(1),new(1))));
 static Fact<T> U<T>()=>K(default(T)!) with{State=KnowledgeState.Unknown,Value=default};
 static TargetChoiceCandidate C(ulong id,EntityKind kind=EntityKind.Trooper,float score=-.4f,float? wave=null)=>new(new(new(id),new(1),new(1)),K(kind),K(true),K(true),K(true),K(true),K(score),U<Hp>(),U<HpPerSecond>(),U<Seconds>(),U<Seconds>(),U<HpPerSecond>(),wave is{} w?K(new Fraction(w)):U<Fraction>());
 static TargetChoiceObservation F(params TargetChoiceCandidate[] cs)=>new(new(Actor(),new(new(64),new(1),default),new(1000),new(1),new(1),new(6875)),K(true),K(true),new(cs));
 static ulong Id(TargetChoiceDecision d)=>d.Focus.Target.HasValue?d.Focus.Target.Value.Id.Value:0;
 static TargetChoicePolicy P(float bonus=.6f)=>new(new(Enabled:true,KillInProgressBonus:bonus));
 [Fact] public void TrooperBeingKilledBeatsNearerFreshTrooper()
 {
  var near=C(1,score:-.2f);var hurt=C(2,score:-.6f) with{KillProgress=K(new Fraction(.8f))};
  Assert.Equal(2ul,Id(P().Choose(F(near,hurt))));
  Assert.Equal(1ul,Id(P(0).Choose(F(near,hurt))));
 }
 [Fact] public void KillProgressWorksInsideTheWaveTier()
 {
  var near=C(1,wave:.9f);var hurt=C(2,wave:.5f) with{KillProgress=K(new Fraction(1))};
  Assert.Equal(2ul,Id(P().Choose(F(near,hurt))));
 }
 [Fact] public void HeroDamageKeepsPokeValueWithoutKillStickiness()
 {
  var near=C(1,EntityKind.Hero,-.2f);var poked=C(2,EntityKind.Hero,-.6f) with{KillProgress=K(new Fraction(.8f))};
  Assert.Equal(1ul,Id(P().Choose(F(near,poked))));
 }
 [Fact] public void UnknownOrMissingProgressContributesNothing()
 {
  var near=C(1,score:-.2f);
  Assert.Equal(1ul,Id(P().Choose(F(near,C(2,score:-.6f) with{KillProgress=U<Fraction>()}))));
  Assert.Equal(1ul,Id(P().Choose(F(near,C(2,score:-.6f)))));
 }
 [Fact] public void InvalidBonusRejected()=>Assert.Throws<ArgumentException>(()=>new TargetChoicePolicy(new(Enabled:true,KillInProgressBonus:3)));
 static CampTripObservation O(double now,bool wave=false,bool emergency=false,bool fresh=true,bool committed=false)=>new(Actor(),now,false,wave,emergency,fresh,1000){Committed=committed};
 [Fact] public void CommittedCampResistsWavePull()
 {
  var s=new CampTripState();s.Selected(Actor(),3,0);
  var d=s.Read(O(1,wave:true,committed:true));Assert.Equal(CampTripPhase.Farming,d.Phase);Assert.Equal("ContinueCommittedCamp",d.Reason);
  var u=new CampTripState();u.Selected(Actor(),3,0);Assert.Equal(CampTripPhase.Returning,u.Read(O(1,wave:true)).Phase);
 }
 [Fact] public void CommittedCampStillExitsOnEmergency()
 {var s=new CampTripState();s.Selected(Actor(),3,0);Assert.Equal("EmergencyReturn",s.Read(O(1,emergency:true,committed:true)).Reason);}
 [Fact] public void CommittedCampToleratesLongerSightGapButNotForever()
 {
  var s=new CampTripState();s.Selected(Actor(),3,0);
  Assert.Equal(CampTripPhase.Farming,s.Read(O(3,fresh:false,committed:true)).Phase);
  Assert.Equal(CampTripPhase.Farming,s.Read(O(5.5,fresh:false,committed:true)).Phase);
  Assert.Equal("LostRosterReturn",s.Read(O(6.5,fresh:false,committed:true)).Reason);
 }
 [Fact] public void CommittedCampStillHonoursTripBudget()
 {var s=new CampTripState();s.Selected(Actor(),3,0);Assert.Equal("TripBudgetReturn",s.Read(O(45,committed:true)).Reason);}
 // B2, run 92: committed camps were refused mid-clear by the wave gate, and CatchOwnWave (~19.7) beat camp+4 (~17.8).
 [Fact] public void WaveGateDoesNotDropACommittedCamp()
 {
  Assert.Equal("WaveNotPushedPastCamp",CampPolicy.WaveGateRefusal(false,3,100,0));
  Assert.Equal("NoFriendlyWaveForCampLane",CampPolicy.WaveGateRefusal(false,0,float.NegativeInfinity,0));
  Assert.Null(CampPolicy.WaveGateRefusal(true,0,float.NegativeInfinity,0));Assert.Null(CampPolicy.WaveGateRefusal(true,3,100,0));
  Assert.Null(CampPolicy.WaveGateRefusal(false,3,400,0));
 }
}
