using Bot.Contracts;
using Bot.Utility;
using Xunit;
// P1 N5_TARGET_KILL_VALUE, P2 N5_TARGET_SIGHT_HOLD, N5_KILL_CONFIRM_CHASE (n2 02:01).
public class TargetKillValueTests
{
 static BotSession Actor(uint life=1)=>new(new(1),new(1),new(1),new(life));
 static Fact<T> K<T>(T value,double at=1)=>new(KnowledgeState.Known,new(true,value),default,new(new(new(new((long)(at*64)),new(at),default),new(100000),new(1)),EvidenceSource.SelfSeen,new(new(1),new(1),new(1))));
 static Fact<T> U<T>(double at=1)=>K(default(T)!,at) with{State=KnowledgeState.Unknown,Value=default};
 static TargetChoiceCandidate C(ulong id,EntityKind kind,float? killValue,double at=1,float? wave=null,bool alive=true)
  =>new(new(new(id),new(1),new(1)),K(kind,at),K(true,at),K(true,at),K(alive,at),K(true,at),K(-.5f,at),U<Hp>(at),U<HpPerSecond>(at),U<Seconds>(at),U<Seconds>(at),U<HpPerSecond>(at),
     wave is{} w?K(new Fraction(w),at):U<Fraction>(at)){KillValue=killValue is{} v?K(v,at):U<float>(at)};
 static TargetChoiceObservation F(double at,params TargetChoiceCandidate[] cs)=>new(new(Actor(),new(new((long)(at*64)),new(at),default),new(100000),new(1),new(1),new(6875)),K(true,at),K(true,at),new(cs));
 static ulong Id(TargetChoiceDecision d)=>d.Focus.Target.HasValue?d.Focus.Target.Value.Id.Value:0;
 static TargetChoicePolicy P(bool shared=true,double hold=0)=>new(new(Enabled:true,SharedKillValue:shared,SightGapHoldSeconds:hold));
 const float Dps=100;
 static float V(bool hero,float? hp,float? max=null,float incoming=0,float own=1000,double clock=600)=>TargetKillValue.Assess(hero,hp,max,Dps,clock,incoming,own).Value;

 // n2's required check (1): a SEEN low-HP hero in range outranks a full-HP trooper.
 [Fact] public void SeenLowHeroOutranksFullTrooper()
 {
  float hero=V(true,100,1000),trooper=V(false,200,200);
  Assert.True(hero>trooper);
  var d=P().Choose(F(1,C(1,EntityKind.Trooper,trooper,wave:.9f),C(2,EntityKind.Hero,hero)));
  Assert.Equal(2ul,Id(d));Assert.Equal(TargetChoiceTier.Ordinary,d.Tier);
 }
 // n2's required check (2): an unseen hero never contributes HP; it is valued at full health.
 [Fact] public void UnseenHeroNeverContributesHealth()
 {
  var unseen=TargetKillValue.Assess(true,null,null,Dps,600,0,1000);
  Assert.False(unseen.HealthSeen);Assert.Equal(TargetKillValue.Priors.HeroHealth,unseen.Health);
  Assert.Equal(V(true,TargetKillValue.Priors.HeroHealth),unseen.Value,4);
  Assert.True(unseen.Value<V(true,100,1000));
  // A seen maximum without a seen HP is still full, never lower.
  Assert.Equal(1500,TargetKillValue.Assess(true,null,1500,Dps,600,0,1000).Health);
  // In the policy an Unknown kill value is not eligible (it is never a remembered HP).
  Assert.Equal(1ul,Id(P().Choose(F(1,C(1,EntityKind.Trooper,V(false,200,200)),C(2,EntityKind.Hero,null)))));
 }
 [Fact] public void FullHealthHeroDoesNotBeatTheNearWaveEarly()
 {
  // Early game (bounty 200): a full 1000 HP hero is worth less than a full trooper; farming wins over poking.
  Assert.True(V(true,1000,1000,clock:0)<V(false,200,200,clock:0));
 }
 [Fact] public void LexicographicWaveTierIsReplacedOnlyUnderTheFlag()
 {
  var trooper=C(1,EntityKind.Trooper,V(false,200,200),wave:.9f);var hero=C(2,EntityKind.Hero,V(true,100,1000));
  Assert.Equal(1ul,Id(P(shared:false).Choose(F(1,trooper,hero)))); // OFF: Wave tier beats any non-threatening hero
  Assert.Equal(2ul,Id(P().Choose(F(1,trooper,hero))));
 }
 [Fact] public void ThreatIsATermInTheSameUnit()
 {
  Assert.True(V(true,600,1000,incoming:80)>V(true,600,1000));
  var e=TargetKillValue.Assess(true,600,1000,Dps,600,80,500);
  Assert.Equal(TargetKillValue.OwnDeathCost(600)*MathF.Min(1,80*e.ContactSeconds/500),e.ThreatSouls,3);
 }
 [Fact] public void KillProbabilityIsContactOverTimeToKill()
 {
  Assert.Equal(1,TargetKillValue.KillProbability(2,3));Assert.Equal(.5f,TargetKillValue.KillProbability(6,3),4);
  Assert.Equal(0,TargetKillValue.KillProbability(float.NaN,3));
  var dpsUnknown=TargetKillValue.Assess(false,200,200,float.NaN,600,0,1000);Assert.True(dpsUnknown.DpsPrior);
 }
 [Fact] public void TravelEntersTheDenominator()
 {
  var e=TargetKillValue.Assess(true,100,1000,Dps,600,0,1000);
  Assert.Equal(e.Value,TargetKillValue.WithTravel(e,0),3);Assert.True(TargetKillValue.WithTravel(e,4)<e.Value);
  Assert.Equal(0,TargetKillValue.WithTravel(e,-1));
 }

 // P2: hold through a sight gap.
 [Fact] public void HoldsIncumbentThroughShortSightGapOnly()
 {
  var p=P(hold:.25);
  Assert.Equal(2ul,Id(p.Choose(F(1,C(2,EntityKind.Hero,50,1)))));
  var held=p.Choose(F(1.1,C(3,EntityKind.Trooper,10,1.1)));
  Assert.Equal(2ul,Id(held));Assert.Equal("HeldThroughSightGap_LastSeenInRange",held.Reason);Assert.Equal(FireDisposition.None,held.Fire);
  Assert.Equal(2ul,Id(p.Choose(F(1.2))));
  // A hold never refreshes the last-seen time: 0.3 s after the last in-range sighting it ends.
  Assert.Equal(3ul,Id(p.Choose(F(1.3,C(3,EntityKind.Trooper,10,1.3)))));
 }
 [Fact] public void NoHoldWhenOffDeadOrOutvalued()
 {
  var off=P();off.Choose(F(1,C(2,EntityKind.Hero,50,1)));Assert.Equal("NoEligibleInRangeHeroOrTrooper",off.Choose(F(1.1)).Reason);
  var dead=P(hold:.25);dead.Choose(F(1,C(2,EntityKind.Hero,50,1)));
  Assert.Equal(0ul,Id(dead.Choose(F(1.1,C(2,EntityKind.Hero,50,1.1,alive:false)))));
  var better=P(hold:.25);better.Choose(F(1,C(2,EntityKind.Hero,5,1)));
  Assert.Equal(3ul,Id(better.Choose(F(1.1,C(3,EntityKind.Trooper,40,1.1)))));
 }
 [Fact] public void HoldAboveRevealDurationRejected()
  =>Assert.Throws<ArgumentException>(()=>new TargetChoicePolicy(new(Enabled:true,SightGapHoldSeconds:.3)));
}
