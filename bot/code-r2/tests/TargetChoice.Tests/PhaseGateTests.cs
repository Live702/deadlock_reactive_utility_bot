using Bot.Contracts;
using Bot.Utility;
using Bot.Perception;
using Xunit;
public class PhaseGateTests
{
 static Fact<T> K<T>(T v,double now)=>new(KnowledgeState.Known,new(true,v),default,new(new(new(new((long)(now*64)),new(now),default),new(100000),new(1)),EvidenceSource.SelfSeen,new(new(1),new(1),new(1))));
 static PhaseGateObservation O(double now=1,int fallen=0,PhaseRoamingFacts? rules=null,int wallet=800,int cost=800,uint life=1)=>new(
  new(new(new(1),new(1),new(1),new(life)),new(new((long)(now*64)),new(now),default),new(100000),new(1),new(1),new(6875)),
  K(fallen,now),rules??new(),K(new Seconds(now),now),new(PhaseSafetyState.Safe,500,null,0,0,"test"),K(wallet,now),K(cost,now),K(new Hp(100),now),K(new Hp(90),now));
 static PhaseGatePolicy P()=>new(new(true,TransitionSeconds:0));
 [Fact] public void DefaultOff()=>Assert.False(new PhaseGatePolicy(new()).Choose(O()).Enabled);
 [Theory][InlineData(0,GamePhase.LANING)][InlineData(1,GamePhase.LANING)][InlineData(2,GamePhase.ENDING)]
 public void TwoWalkerDefault(int n,GamePhase expected)=>Assert.Equal(expected,P().Choose(O(fallen:n)).Phase);
 [Fact] public void EachRoamingRuleQualifies()
 {
  foreach(var r in new[]{new PhaseRoamingFacts(EnemyGuardianDefeated:true,WaveNearEnemyTowerOrConcerned:true),
   new(OwnGuardianDefeated:true,OwnWalkerSafe:true,WavePastRiver:true,EnemyGuardianBadTrade:true),
   new(OwnGuardianDefeated:true,EnemyGuardianDefeated:true,WaveNearEnemyTowerOrConcerned:true),
   new(BothOtherLanesRoaming:true),new(OtherWalkerThreatened:true,FewerThanTwoDefenders:true,NoWaveNearOwnWalker:true,NoHeroAdvancingOwnWalker:true)})
    Assert.Equal(GamePhase.ROAMING,P().Choose(O(rules:r)).Phase);
 }
 // n1 16:11: RallyStructure is split out of JoinFight with the identical unlock, so behaviour is unchanged.
 [Fact] public void RallyStructureUnlocksExactlyWhereJoinFightDoes()
 {
  foreach(var (fallen,rules) in new[]{(0,(PhaseRoamingFacts?)null),(0,new PhaseRoamingFacts(BothOtherLanesRoaming:true)),(2,null)})
  {
   var d=P().Choose(O(fallen:fallen,rules:rules));
   Assert.Equal(d.IsUnlocked(PhaseOption.JoinFight),d.IsUnlocked(PhaseOption.RallyStructure));
   Assert.Equal(d.CanOffer(PhaseOption.JoinFight),d.CanOffer(PhaseOption.RallyStructure));
  }
  Assert.False(P().Choose(O()).CanOffer(PhaseOption.RallyStructure));
  Assert.True(P().Choose(O(fallen:2)).CanOffer(PhaseOption.RallyStructure));
 }
 [Fact] public void RallyStructureIsAppendedSoExistingOptionBitsAreUnchanged()
 {
  Assert.Equal(13,(int)PhaseOption.JoinFight);Assert.Equal(17,(int)PhaseOption.DefendOwnStructure);Assert.Equal(18,(int)PhaseOption.RallyStructure);
 }
 // USER 14.45 (FIX G): any T3 base guardian at half health or lower opens ENDING, as well as two Walkers.
 [Fact] public void AnyT3AtHalfHealthOpensEnding()
 {
  var d=P().Choose(O(fallen:0) with{BaseGuardiansAtOrBelowHalf=K(1,1)});Assert.Equal(GamePhase.ENDING,d.Phase);Assert.Equal("AnyT3AtOrBelowHalfHealth",d.Reason);
  Assert.Equal(GamePhase.ENDING,P().Choose(O(fallen:1) with{BaseGuardiansAtOrBelowHalf=K(1,1)}).Phase);
 }
 [Theory][InlineData(.5f,null,null,true)][InlineData(.51f,null,null,false)][InlineData(null,2500,5000,true)][InlineData(null,2600,5000,false)][InlineData(null,null,null,false)][InlineData(float.NaN,100,5000,true)][InlineData(null,100,0,false)]
 public void HalfHealthIsAtOrBelowFiftyPercentAndUnknownIsNot(float? fraction,int? health,int? maximum,bool expected)=>Assert.Equal(expected,PhaseGatePolicy.BaseGuardianAtOrBelowHalf(fraction,health,maximum));
 [Fact] public void NoT3OrUnknownT3KeepsWalkerRule()
 {
  Assert.Equal(GamePhase.LANING,P().Choose(O(fallen:1) with{BaseGuardiansAtOrBelowHalf=K(0,1)}).Phase);
  Assert.Equal(GamePhase.LANING,P().Choose(O(fallen:1)).Phase);
  Assert.Equal(GamePhase.LANING,P().Choose(O(fallen:1) with{BaseGuardiansAtOrBelowHalf=K(1,1) with{State=KnowledgeState.Unknown}}).Phase);
 }
 [Fact] public void T3EndingRespectsTransitionAndStaysSticky()
 {
  var p=new PhaseGatePolicy(new(true));
  Assert.Equal(GamePhase.LANING,p.Choose(O(1) with{BaseGuardiansAtOrBelowHalf=K(1,1)}).Phase);
  Assert.Equal(GamePhase.ENDING,p.Choose(O(4) with{BaseGuardiansAtOrBelowHalf=K(1,4)}).Phase);
  Assert.Equal(GamePhase.ENDING,p.Choose(O(5)).Phase);
 }
 [Fact] public void WalkerDefenseNeedsOwnLaneQualifiers()=>Assert.NotEqual(true,PhaseGatePolicy.Roaming(new(OtherWalkerThreatened:true,FewerThanTwoDefenders:true)).Open);
 [Fact] public void TimeAloneDoesNotRoam()=>Assert.Equal(GamePhase.LANING,P().Choose(O(1000)).Phase);
 [Fact] public void SustainedTransitionThenUnknownKeepsPhase()
 {
  var p=new PhaseGatePolicy(new(true));Assert.Equal(GamePhase.LANING,p.Choose(O(1,2)).Phase);
  Assert.Equal(GamePhase.LANING,p.Choose(O(3,2)).Phase);Assert.Equal(GamePhase.ENDING,p.Choose(O(4,2)).Phase);
  Assert.Equal(GamePhase.ENDING,p.Choose(O(5,life:2)).Phase);
 }
 [Fact] public void UnknownKeepsRoaming()
 {
  var p=P();p.Choose(O(rules:new(BothOtherLanesRoaming:true)));
  Assert.Equal(GamePhase.ROAMING,p.Choose(O(2)).Phase);
 }
 [Theory][InlineData(119,false,false)][InlineData(120,true,false)][InlineData(300,true,true)]
 public void TimedOptionsRemainInEnding(double now,bool camp,bool rune)
 {
  var d=P().Choose(O(now,2));Assert.Equal(camp,d.IsUnlocked(PhaseOption.SideCamp));Assert.Equal(rune,d.IsUnlocked(PhaseOption.Rune));
  Assert.True(d.IsUnlocked(PhaseOption.CatchOtherWave));Assert.True(d.IsUnlocked(PhaseOption.TankSupportedTower));Assert.True(d.IsUnlocked(PhaseOption.BaseAssault));
 }
 [Theory][InlineData(799,800,false)][InlineData(800,800,true)][InlineData(800,1600,false)][InlineData(1600,1600,true)]
 public void ActualNextCost(int wallet,int cost,bool allowed)=>Assert.Equal(allowed,P().Choose(O(wallet:wallet,cost:cost)).CanOffer(PhaseOption.BuyNextItem));
 [Fact] public void UnknownCostRefuses()=>Assert.False(P().Choose(O() with{NextItemCost=K(800,1) with{State=KnowledgeState.Unknown}}).CanOffer(PhaseOption.BuyNextItem));
 [Fact] public void SinnersRequiresConfirmedWholeEncounterAndStrictHp()
 {
  var o=O(fallen:2);Assert.False(P().Choose(o).CanOffer(PhaseOption.Sinners));
  Assert.True(P().Choose(o with{SinnersConfirmed=true}).CanOffer(PhaseOption.Sinners));
  Assert.False(P().Choose(o with{SinnersConfirmed=true,SinnerDamage=K(new Hp(100),1)}).CanOffer(PhaseOption.Sinners));
 }
 [Fact] public void SafeAreaShrinksAndDoesNotInventCover()
 {
  Assert.Equal(PhaseSafetyState.Unknown,PhaseSafeArea.Assess(new(null,null,null,null,null)).State);
  Assert.Equal(PhaseSafetyState.Safe,PhaseSafeArea.Assess(new(200,null,0,false,false)).State);
  Assert.Equal(PhaseSafetyState.Dangerous,PhaseSafeArea.Assess(new(200,null,3,false,false)).State);
  Assert.Equal(PhaseSafetyState.Dangerous,PhaseSafeArea.Assess(new(1000,null,0,false,true)).State);
  Assert.Equal(PhaseSafetyState.Safe,PhaseSafeArea.Assess(new(null,100,0,false,false)).State);
 }
 [Fact] public void UnknownSafetyKeepsEscapeButNotFarm()=>Assert.True(P().Choose(O() with{Safety=new(PhaseSafetyState.Unknown,null,null,0,0,"test")}).CanOffer(PhaseOption.Escape));
 [Fact] public void PushRequiresWaveAheadAndNoAdmittedThreat()
 {
  Assert.True(LanePushPolicy.Eligible(true,1000,500,false));Assert.False(LanePushPolicy.Eligible(false,1000,500,false));
  Assert.False(LanePushPolicy.Eligible(true,null,500,false));Assert.False(LanePushPolicy.Eligible(true,1000,1100,false));Assert.False(LanePushPolicy.Eligible(true,1000,500,true));
 }
 [Fact] public void PushRewardsBehindWaveNotTowerDive()
 {
  Assert.True(LanePushPolicy.PositionBonus(true,900,1000)>LanePushPolicy.PositionBonus(true,400,1000));
  Assert.Equal(0,LanePushPolicy.PositionBonus(true,1001,1000));Assert.Equal(0,LanePushPolicy.PositionBonus(false,900,1000));
  Assert.Equal(0,LanePushPolicy.PressureBonus(true,false,true));Assert.Equal(0,LanePushPolicy.PressureBonus(true,true,false));
  Assert.Equal(8,LanePushPolicy.PressureBonus(true,true,true));
 }
}
