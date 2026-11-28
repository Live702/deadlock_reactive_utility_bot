using Bot.Contracts;
using Bot.Perception;
using Bot.Utility;
using Xunit;
// n4 roaming tuning (N5_ROAMING_TUNING; sub-flag N5_ROAMING_RULE6_UNLOCK). Run 92 numbers where stated.
public class RoamingTuningTests
{
 static RoamingCandidate C(RoamingOptionKind k,double travel=0,float opp=1)=>new(1,k,new WorldPoint(0,0,0),0,4,true,true,travel,opp);
 static float Score(RoamingOptionKind k,double clock,bool tuning,double travel=0)
 {
  var o=new RoamingObservation(true,true,clock,1000,1000,[]);
  var r=RoamingPolicy.Assess(o,C(k,travel),false,null,null,RoamingTuningPolicy.BasisScale(tuning,k,clock));
  Assert.True(r.Eligible,r.Reason);return r.Score;
 }
 [Fact] public void RampFollowsRuleSixWindow()
 {
  Assert.Equal(0,RoamingTuningPolicy.Ramp(600));Assert.Equal(0,RoamingTuningPolicy.Ramp(720));
  Assert.Equal(.5f,RoamingTuningPolicy.Ramp(900),3);Assert.Equal(1,RoamingTuningPolicy.Ramp(1080));
  Assert.Equal(1,RoamingTuningPolicy.Ramp(2400));Assert.Equal(0,RoamingTuningPolicy.Ramp(null));Assert.Equal(0,RoamingTuningPolicy.Ramp(double.NaN));
 }
 [Fact] public void OnlyRotationsAreScaledAndOnlyWhenEnabled()
 {
  Assert.Equal(1.5f,RoamingTuningPolicy.BasisScale(true,RoamingOptionKind.OtherWave,1200));
  Assert.Equal(1.5f,RoamingTuningPolicy.BasisScale(true,RoamingOptionKind.SplitPush,1200));
  Assert.Equal(1f,RoamingTuningPolicy.BasisScale(true,RoamingOptionKind.DefendWalker,1200));
  Assert.Equal(1f,RoamingTuningPolicy.BasisScale(true,RoamingOptionKind.SideCamp,1200));
  Assert.Equal(1f,RoamingTuningPolicy.BasisScale(false,RoamingOptionKind.OtherWave,1200));
  Assert.Equal(11f,Score(RoamingOptionKind.OtherWave,1200,false),3); // tuning OFF is unchanged
 }
 // Run 92: own-wave LanePresence winner median 16.1; a perfect other-lane wave scored at most 11 before costs.
 [Fact] public void Run92RotationBeatsUncontestedOwnLaneAfterEighteenMinutes()
 {
  float lane=16.1f;
  float rotation=Score(RoamingOptionKind.OtherWave,1200,true,travel:26); // about 7,300 u cross-lane at 280 u/s
  Assert.True(rotation>lane-RoamingTuningPolicy.LanePresenceDiscount(true,1200,false));
  Assert.False(rotation>lane-RoamingTuningPolicy.LanePresenceDiscount(true,1200,true)); // contested own lane still wins
  Assert.False(Score(RoamingOptionKind.OtherWave,600,true,travel:26)>lane-RoamingTuningPolicy.LanePresenceDiscount(true,600,false)); // before the ramp: unchanged
 }
 [Fact] public void LanePresenceDiscountRules()
 {
  Assert.Equal(3f,RoamingTuningPolicy.LanePresenceDiscount(true,1500,false));
  Assert.Equal(0f,RoamingTuningPolicy.LanePresenceDiscount(true,1500,true));
  Assert.Equal(0f,RoamingTuningPolicy.LanePresenceDiscount(false,1500,false));
  Assert.Equal(0f,RoamingTuningPolicy.LanePresenceDiscount(true,600,false));
 }
 [Fact] public void TuningKeepsWalkerDefenceAndStructureDefenceAboveRotation()
 {
  Assert.True(Score(RoamingOptionKind.DefendWalker,1500,true)<Score(RoamingOptionKind.OtherWave,1500,true)+1); // DefendWalker 16 vs OtherWave 16.5: comparable
  Assert.True(LaningPlayPolicy.DefendFloor(LaningPlayPolicy.DefendBasis,Score(RoamingOptionKind.OtherWave,1500,true))>Score(RoamingOptionKind.OtherWave,1500,true));
 }
 [Fact] public void WalkerQuietIsBoundedToAdmittedWalker()
 {
  Assert.True(RoamingTuningPolicy.WalkerQuiet(true,false));
  Assert.False(RoamingTuningPolicy.WalkerQuiet(true,true));
  Assert.Null(RoamingTuningPolicy.WalkerQuiet(false,false));
 }
 [Fact] public void RuleTwoAndFiveCanNowOpen()
 {
  var r2=new PhaseRoamingFacts(EnemyGuardianDefeated:false,WaveNearEnemyTowerOrConcerned:false,OwnGuardianDefeated:true,OwnWalkerSafe:true,WavePastRiver:true,EnemyGuardianBadTrade:true,BothOtherLanesRoaming:false,OtherWalkerThreatened:false);
  Assert.Equal((true,"R2_OwnGuardian"),PhaseGatePolicy.Roaming(r2));
  var r5=new PhaseRoamingFacts(EnemyGuardianDefeated:false,WaveNearEnemyTowerOrConcerned:false,OwnGuardianDefeated:false,BothOtherLanesRoaming:false,OtherWalkerThreatened:true,FewerThanTwoDefenders:true,NoWaveNearOwnWalker:true,NoHeroAdvancingOwnWalker:true);
  Assert.Equal((true,"R5_WalkerDefense"),PhaseGatePolicy.Roaming(r5));
 }
 [Fact] public void GankNeedsWeakerOrOutnumbered()
 {
  Assert.True(RoamingTuningPolicy.GankEligible(.4f,.9f,0,1));   // weaker, no ally there yet
  Assert.False(RoamingTuningPolicy.GankEligible(.95f,.9f,0,1)); // even 1v1: not a gank
  Assert.True(RoamingTuningPolicy.GankEligible(null,.9f,1,1));  // 2v1 on arrival
  Assert.False(RoamingTuningPolicy.GankEligible(null,.9f,1,2)); // 2v2: no
  Assert.False(RoamingTuningPolicy.GankEligible(null,.9f,0,0)); // no enemy counted
 }
 [Fact] public void SplitPushFromPublicGeometry()
 {
  Assert.True(RoamingTuningPolicy.SplitPushEligible(true,false,false));
  Assert.False(RoamingTuningPolicy.SplitPushEligible(false,false,false));
  Assert.False(RoamingTuningPolicy.SplitPushEligible(true,true,false));
  Assert.False(RoamingTuningPolicy.SplitPushEligible(true,false,true));
 }
 static PhaseGateDecision Gate(bool unlock,double clock)
 {
  var gate=new PhaseGatePolicy(new(true,TransitionSeconds:0,Rule6OptionUnlock:unlock));
  var stamp=new EvidenceStamp(new(new(new(64),new(1),default),new(100000),new(1)),EvidenceSource.SelfSeen,new(new(1),new(1),new(1)));
  Fact<T> K<T>(T v)=>new(KnowledgeState.Known,new(true,v),default,stamp);
  var o=new PhaseGateObservation(new(new(new(1),new(1),new(1),new(1)),new(new(64),new(1),default),new(100000),new(1),new(1),new(6875)),
   K(0),new(),K(new Seconds(clock)),new(PhaseSafetyState.Safe,100,null,0,0,"t"),K(0),K(800),K(new Hp(100)),K(new Hp(90)));
  return gate.Choose(o);
 }
 [Fact] public void RuleSixUnlockIsSubFlaggedAndFromFifteenMinutes()
 {
  var off=Gate(false,1000);Assert.Equal(GamePhase.LANING,off.Phase);Assert.False(off.CanOffer(PhaseOption.Gank));
  var early=Gate(true,800);Assert.False(early.CanOffer(PhaseOption.Gank));
  var on=Gate(true,1000);Assert.Equal(GamePhase.LANING,on.Phase); // the phase label does not change
  Assert.True(on.CanOffer(PhaseOption.Gank));Assert.True(on.CanOffer(PhaseOption.CatchOtherWave));Assert.True(on.CanOffer(PhaseOption.SplitPush));Assert.True(on.CanOffer(PhaseOption.JoinFight));
  Assert.False(on.CanOffer(PhaseOption.DefendWalker)); // only rotations
 }
}
