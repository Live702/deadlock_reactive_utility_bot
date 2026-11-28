using Bot.Contracts;
using Bot.Utility;
using Bot.Perception;
using Xunit;
// N5_ONE_VALUE_UNIT F1+F3 (n2 21:14). W = 14 x 15 / 200 = 1.05; priors in OneValueUnitPolicy.Priors.
public class OneValueUnitTests
{
 [Fact] public void CalibrationKeepsTodaysOwnWaveValue()
 {
  Assert.Equal(1.05f,OneValueUnitPolicy.W,3);
  Assert.Equal(14f,OneValueUnitPolicy.Wave(0,0),3);              // before 14 (run 101 median) -> after 14
  Assert.Equal(0f,OneValueUnitPolicy.OwnWaveAdjustment(0,0),3);  // the legacy own-wave score is unchanged alone at the wave
 }
 [Fact] public void SharingIsSymmetricAndExcludesSelf()
 {
  Assert.Equal(7f,OneValueUnitPolicy.Wave(0,1),3);               // one ally already on it halves it, own or other
  Assert.Equal(-7f,OneValueUnitPolicy.OwnWaveAdjustment(0,1),3);
  Assert.Equal(OneValueUnitPolicy.Wave(5,2),OneValueUnitPolicy.Value(OneValueUnitPolicy.Priors.WaveSouls,5,15,2),3);
  Assert.Equal(14f,OneValueUnitPolicy.Wave(0,-3),3);             // a negative count is treated as alone
 }
 [Fact] public void TravelCostsTimeNotALogPenalty()
 {
  Assert.Equal(8.4f,OneValueUnitPolicy.Wave(10,0),3);            // 14 x 15 / 25
  Assert.Equal(6f,OneValueUnitPolicy.Wave(20,0),3);              // 14 x 15 / 35
  // Run 101: an unattended other wave 20 s away (6.0) now beats an own wave two allies already farm (4.67),
  // and still loses to an own wave this bot has alone (14): the FAB default holds by value.
  Assert.True(OneValueUnitPolicy.Wave(20,0)>OneValueUnitPolicy.Wave(0,2));
  Assert.True(OneValueUnitPolicy.Wave(0,0)>OneValueUnitPolicy.Wave(20,0));
  // Old basis at the same 20 s: 11 - 0.65 ln 21 = 9.02 could never beat 14, even with the own wave shared.
 }
 [Fact] public void SplitPushAddsStructureDamageInSouls()
 {
  float wave=OneValueUnitPolicy.Wave(10,0);
  float push=OneValueUnitPolicy.SplitPush(10,100,3000);          // 100 dps x 15 s / 3000 = half a structure = 150 souls
  Assert.Equal(1.05f*350/25,push,3);Assert.True(push>wave);
  Assert.Equal(1.05f*500/25,OneValueUnitPolicy.SplitPush(10,1000,3000),3); // capped at the whole structure
  Assert.Equal(wave,OneValueUnitPolicy.SplitPush(10,float.NaN,null),3);
 }
 [Fact] public void SharedValueReplacesBasisInRoamingPolicy()
 {
  var o=new RoamingObservation(true,true,1200,1000,1000,[]);
  var c=new RoamingCandidate(1,RoamingOptionKind.OtherWave,new WorldPoint(0,0,0),0,4,true,true,20,1);
  Assert.Equal(6f,RoamingPolicy.Assess(o,c,sharedValue:OneValueUnitPolicy.Wave(20,0)).Score,3);
  Assert.Equal(11-MathF.Log(21)*.65f,RoamingPolicy.Assess(o,c).Score,3); // flag OFF path unchanged
 }
 [Fact] public void BadInputsGiveZero()
 {
  Assert.Equal(0f,OneValueUnitPolicy.Value(0,0,15));Assert.Equal(0f,OneValueUnitPolicy.Value(200,-1,15));
  Assert.Equal(0f,OneValueUnitPolicy.Value(200,0,0));Assert.Equal(0f,OneValueUnitPolicy.Value(float.NaN,0,15));
 }
 // F2: destination danger by the real-threat rule (ThreatWeight 3, N 3 s), not the chord in prior units.
 [Fact] public void F2_SplitPushIntoTowerRangeIsCostedByRealThreat()
 {
  float untanked=DangerRealThreatPolicy.Threat(3,116*.5f/1500,3);   // 0.348; run 101 chord charge was about -9,824
  float tanked=DangerRealThreatPolicy.Threat(3,0,3);                // our wave tanks it: 0
  float unknown=DangerRealThreatPolicy.Threat(3,.25f,3);            // unseen threats at the stand: 2.25
  Assert.Equal(.348f,untanked,3);Assert.Equal(0f,tanked);Assert.Equal(2.25f,unknown,3);
  Assert.True(OneValueUnitPolicy.SplitPush(10,100,3000)-untanked>OneValueUnitPolicy.Wave(0,1)); // 14.7 - 0.35 > a shared own wave (7)
 }
 // F4: in ROAMING, a not-Safe reading leaves the rotation UNLOCKED but not eligible; the flag keeps it as a candidate
 // that pays at least the unknown-prior stand danger (2.25 at ThreatWeight 3), instead of refusing it.
 [Fact] public void F4_SafetyRemovalIsDistinguishableFromLocking()
 {
  var stamp=new EvidenceStamp(new(new(new(64),new(1),default),new(100000),new(1)),EvidenceSource.SelfSeen,new(new(1),new(1),new(1)));
  Fact<T> K<T>(T v)=>new(KnowledgeState.Known,new(true,v),default,stamp);
  var o=new PhaseGateObservation(new(new(new(1),new(1),new(1),new(1)),new(new(64),new(1),default),new(100000),new(1),new(1),new(6875)),
   K(0),new(),K(new Seconds(1200)),new(PhaseSafetyState.Dangerous,null,null,0,0,"t"),K(0),K(800),K(new Hp(100)),K(new Hp(90))){ProgressionRoaming=true,BaseGuardiansAtOrBelowHalf=K(0)};
  var d=new PhaseGatePolicy(new(true,TransitionSeconds:0)).Choose(o);
  Assert.Equal(GamePhase.ROAMING,d.Phase);
  Assert.True(d.IsUnlocked(PhaseOption.CatchOtherWave));Assert.False(d.CanOffer(PhaseOption.CatchOtherWave)); // removed by safety only
  Assert.True(d.CanOffer(PhaseOption.Gank)); // not a safety-removed option
  Assert.False(new PhaseGatePolicy(new(true,TransitionSeconds:0)).Choose(o with{ProgressionRoaming=false}).IsUnlocked(PhaseOption.CatchOtherWave)); // LANING: locked, stays refused
  Assert.Equal(2.25f,DangerRealThreatPolicy.Threat(3,.25f,3),3);
 }
}
