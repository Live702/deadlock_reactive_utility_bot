using Bot.Contracts;
using Bot.Utility;
using Xunit;
public class PolicyTests
{
 static BotSession Actor(uint life=1)=>new(new(1),new(1),new(1),new(life));
 static Fact<T> K<T>(T value,double at=1)=>new(KnowledgeState.Known,new(true,value),default,new(new(new(new((long)(at*64)),new(at),default),new(1000),new(1)),EvidenceSource.SelfSeen,new(new(1),new(1),new(1))));
 static Fact<T> U<T>()=>K(default(T)!) with{State=KnowledgeState.Unknown,Value=default};
 static TargetChoiceCandidate C(ulong id=1,EntityKind kind=EntityKind.Trooper,float score=-4)=>new(new(new(id),new(1),new(1)),K(kind),K(true),K(true),K(true),K(true),K(score),U<Hp>(),U<HpPerSecond>(),U<Seconds>(),U<Seconds>(),U<HpPerSecond>(),U<Fraction>());
 static TargetChoiceCandidate Hero(ulong id=2)=>C(id,EntityKind.Hero) with{EffectiveHpUpper=K(new Hp(5)),EffectiveDpsLower=K(new HpPerSecond(100)),AttackLatency=K(new Seconds(.1)),OpportunityWindow=K(new Seconds(.25))};
 static TargetChoiceObservation F(double now=1,uint life=1,params TargetChoiceCandidate[] cs)=>new(new(Actor(life),new(new((long)(now*64)),new(now),default),new(1000),new(1),new(1),new(6875)),K(true,now),K(true,now),new(cs));
 static TargetChoicePolicy P()=>new(new(Enabled:true));
 static ulong Id(TargetChoiceDecision d)=>d.Focus.Target.HasValue?d.Focus.Target.Value.Id.Value:0;
 [Fact] public void OffProducesNoReplacement()=>Assert.False(new TargetChoicePolicy(new()).Choose(F(cs:[Hero()])).Enabled);
 [Fact] public void NegativeOrdinaryStillNamesBest()=>Assert.Equal(2ul,Id(P().Choose(F(cs:[C(1,score:-5),C(2,score:-4)]))));
 [Fact] public void NoFinisherPreservesOrdinaryHero()=>Assert.Equal(1ul,Id(P().Choose(F(cs:[C(1,EntityKind.Hero)]))));
 [Fact] public void FinisherThenThreatThenWaveThenOrdinary()
 {
  var wave=C(3) with{WaveValue=K(new Fraction(.8f))};var threat=C(4,EntityKind.Hero) with{DamageToUs=K(new HpPerSecond(20))};
  Assert.Equal(2ul,Id(P().Choose(F(cs:[wave,threat,Hero()]))));Assert.Equal(4ul,Id(P().Choose(F(cs:[wave,threat,C()]))));Assert.Equal(3ul,Id(P().Choose(F(cs:[C(score:100),wave]))));
 }
 [Fact] public void UnknownAndUncertainHpCannotCertifyFinisher()
 {
  var h=Hero() with{EffectiveHpUpper=U<Hp>()};Assert.Equal(TargetChoiceTier.Ordinary,P().Choose(F(cs:[h])).Tier);
  h=Hero() with{EffectiveHpUpper=K(new Hp(5)) with{AbsoluteError=new(true,20)}};Assert.Equal(TargetChoiceTier.Ordinary,P().Choose(F(cs:[h])).Tier);
 }
 [Fact] public void MissingEstimatedBoundCannotCertifyFinisher()=>Assert.Equal(TargetChoiceTier.Ordinary,P().Choose(F(cs:[Hero() with{EffectiveHpUpper=K(new Hp(5)) with{State=KnowledgeState.Estimated}}])).Tier);
 [Fact] public void ReadinessAndLatencyCannotBeInvented()
 {
  Assert.Equal(TargetChoiceTier.Ordinary,P().Choose(F(cs:[Hero() with{AttackLatency=U<Seconds>()}])).Tier);
  Assert.Equal(TargetChoiceTier.Ordinary,P().Choose(F(cs:[Hero() with{AttackLatency=K(new Seconds(.3))}])).Tier);
  var d=P().Choose(F(cs:[Hero()]) with{WeaponReady=U<bool>()});Assert.Equal(FireDisposition.None,d.Fire);Assert.Equal(TargetChoiceTier.Ordinary,d.Tier);
 }
 [Fact] public void RejectUnsupportedLongWindow()=>Assert.Equal(TargetChoiceTier.Ordinary,P().Choose(F(cs:[Hero() with{OpportunityWindow=K(new Seconds(5))}])).Tier);
 [Fact] public void FreshnessRevisionAndAdmissionRequired()
 {
  foreach(var c in new[]{C() with{Admitted=K(false)},C() with{Enemy=K(false)},C() with{Alive=K(false)},C() with{InRange=K(false)},C() with{OrdinaryValue=K(-4f,0)},C() with{OrdinaryValue=K(-4f) with{Evidence=K(0).Evidence with{Evidence=new(new(1),new(1),new(99))}}}})
   Assert.Equal(0ul,Id(P().Choose(F(cs:[c]))));
 }
 [Fact] public void EstimatedOrUnknownAdmissionNeverGrantsFocus()
 {
  foreach(var k in new[]{KnowledgeState.Estimated,KnowledgeState.Unknown})Assert.Equal(0ul,Id(P().Choose(F(cs:[C() with{Admitted=K(true) with{State=k}}]))));
 }
 [Fact] public void UnsupportedKindsNonfiniteValuesAndForeignMatchRefuse()
 {
  foreach(var c in new[]{C(kind:EntityKind.Guardian),C() with{OrdinaryValue=K(float.NaN)},C() with{Entity=new(new(1),new(1),new(99))}})Assert.Equal(0ul,Id(P().Choose(F(cs:[c]))));
 }
 [Fact] public void CombatProhibitionReleasesFocus()=>Assert.Equal(FocusMode.NoTarget,P().Choose(F(cs:[Hero()]) with{CombatAllowed=K(false)}).Focus.Mode);
 [Fact] public void AmbiguousDuplicateIdentityRefuses()=>Assert.Equal(0ul,Id(P().Choose(F(cs:[C(),C()]))));
 [Fact] public void StableTieUsesIdentityNotArrayOrder()=>Assert.Equal(1ul,Id(P().Choose(F(cs:[C(2),C(1)]))));
 [Fact] public void HysteresisRetainsNearTieButLetsLargeGainWin()
 {
  var p=P();Assert.Equal(1ul,Id(p.Choose(F(cs:[C(1,score:-4),C(2,score:-5)]))));
  Assert.Equal(1ul,Id(p.Choose(F(now:1.25,cs:[C(1,score:-4),C(2,score:-3.9f)]))));
  Assert.Equal(2ul,Id(p.Choose(F(now:1.25,cs:[C(1,score:-4),C(2,score:-3)]))));
 }
 [Fact] public void MinimumDwellDoesNotRenewAtEveryPlan()
 {
  var p=P();p.Choose(F(cs:[C(1)]));Assert.Equal(1ul,Id(p.Choose(F(now:1.1,cs:[C(1),C(2,score:-1)]))));
  Assert.Equal(2ul,Id(p.Choose(F(now:1.21,cs:[C(1),C(2,score:-1)]))));
 }
 [Fact] public void PriorityPromotionAndLostAdmissionBypassDwell()
 {
  var p=P();p.Choose(F(cs:[C()]));Assert.Equal(2ul,Id(p.Choose(F(now:1.01,cs:[C(),Hero()]))));
  Assert.Equal(1ul,Id(p.Choose(F(now:1.02,cs:[C(),Hero() with{Alive=K(false)}]))));
 }
 [Fact] public void LifeChangeResetsHysteresis()
 {
  var p=P();p.Choose(F(cs:[C(2,score:-3),C(1)]));Assert.Equal(1ul,Id(p.Choose(F(now:1.01,life:2,cs:[C(2,score:-3),C(1,score:-2.9f)]))));
 }
 [Fact] public void UnknownWaveAndThreatDoNotBecomeFacts()=>Assert.Equal(TargetChoiceTier.Ordinary,P().Choose(F(cs:[C()])).Tier);
 [Fact] public void BackendCannotChangePolicyInputsOrDecision()
 {
  var input=F(cs:[C(),Hero()]);Assert.Equal(P().Choose(input),P().Choose(input));
  Assert.DoesNotContain(typeof(TargetChoiceObservation).GetProperties(),x=>x.Name.Contains("Executor")||x.Name.Contains("Backend"));
 }
 static TargetChoiceCandidate At(TargetChoiceCandidate c,double at)=>c with
 {
  Kind=K(c.Kind.Value.Value,at),Admitted=K(true,at),Enemy=K(true,at),Alive=K(true,at),InRange=K(true,at),
  OrdinaryValue=K(c.OrdinaryValue.Value.Value,at),
  DamageToUs=c.DamageToUs.Value.HasValue?K(c.DamageToUs.Value.Value,at):U<HpPerSecond>(),
  WaveValue=c.WaveValue.Value.HasValue?K(c.WaveValue.Value.Value,at):U<Fraction>()
 };
 [Fact] public void UnboundedEstimatedThreatAndWaveCannotPromote()
 {
  var a=C(1,score:10);var b=C(2,score:5);
  foreach(bool threat in new[]{true,false})
  {
   var c=threat?b with{DamageToUs=K(new HpPerSecond(20)) with{State=KnowledgeState.Estimated}}:
       b with{WaveValue=K(new Fraction(.8f)) with{State=KnowledgeState.Estimated}};
   var d=P().Choose(F(cs:[a,c]));Assert.Equal(1ul,Id(d));Assert.Equal(TargetChoiceTier.Ordinary,d.Tier);
  }
 }
 [Fact] public void BoundedLowerThreatAndWaveCanPromote()
 {
  var a=C(1,score:10);var b=C(2,score:5);
  Assert.Equal(2ul,Id(P().Choose(F(cs:[a,b with{DamageToUs=K(new HpPerSecond(20)) with{State=KnowledgeState.Estimated,AbsoluteError=new(true,5)}}]))));
  Assert.Equal(2ul,Id(P().Choose(F(cs:[a,b with{WaveValue=K(new Fraction(.8f)) with{State=KnowledgeState.Estimated,AbsoluteError=new(true,.2)}}]))));
  Assert.Equal(1ul,Id(P().Choose(F(cs:[a,b with{DamageToUs=K(new HpPerSecond(20)) with{State=KnowledgeState.Estimated,AbsoluteError=new(true,25)}}]))));
 }
 [Theory][InlineData(true)][InlineData(false)] public void IntermittentPromotionDoesNotPingPongAndAbsenceCannotRenewHold(bool threat)
 {
  var p=P();ulong previous=0;int switches=0;
  for(int tick=0;tick<128;tick++)
  {
   double now=1+tick/64d;var a=At(C(1,score:10),now);var b=At(C(2,score:5),now);
   if(tick/8%2==1)b=threat?b with{DamageToUs=K(new HpPerSecond(20),now)}:b with{WaveValue=K(new Fraction(.8f),now)};
   var d=p.Choose(F(now:now,cs:[a,b]));ulong id=Id(d);if(previous!=0&&id!=previous)switches++;previous=id;
   if(tick/8%2==0&&id==2)Assert.Equal(TargetChoiceTier.Ordinary,d.Tier); // no stale promotion claim
  }
  Assert.Equal(1,switches);
  // Last genuine promotion was before3s; repeated absence must not lock the target.
  for(int tick=0;tick<50;tick++)
  {double now=3+tick/64d;var d=p.Choose(F(now:now,cs:[At(C(1,score:10),now),At(C(2,score:5),now)]));if(tick==49)Assert.Equal(1ul,Id(d));}
 }
 [Fact] public void DemotionHoldReleasesOnLostEligibilityAndFreshFinisher()
 {
  foreach(string loss in new[]{"dead","range","admission","stale"})
  {
   var p=P();var b=C(2,score:5) with{DamageToUs=K(new HpPerSecond(20))};p.Choose(F(cs:[C(1,score:10),b]));
   b=C(2,score:5);b=loss switch{"dead"=>b with{Alive=K(false)},"range"=>b with{InRange=K(false)},"admission"=>b with{Admitted=K(false)},_=>b with{OrdinaryValue=K(5f,0)}};
   Assert.Equal(1ul,Id(p.Choose(F(now:1.05,cs:[C(1,score:10),b]))));
  }
  var q=P();q.Choose(F(cs:[C(1) with{DamageToUs=K(new HpPerSecond(20))}]));
  Assert.Equal(2ul,Id(q.Choose(F(now:1.05,cs:[C(1),Hero()]))));
 }
 [Fact] public void DemotionHoldIsPerLifeAndDoesNotLatchFinisherEvidence()
 {
  var p=P();p.Choose(F(cs:[Hero()]));var d=p.Choose(F(now:1.05,cs:[C(1,score:10),C(2,EntityKind.Hero)]));
  Assert.Equal(2ul,Id(d));Assert.Equal(TargetChoiceTier.Ordinary,d.Tier);
  Assert.Equal(1ul,Id(p.Choose(F(now:1.06,life:2,cs:[C(1,score:10),C(2,EntityKind.Hero)]))));
 }

}
