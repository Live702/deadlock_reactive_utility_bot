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
}
