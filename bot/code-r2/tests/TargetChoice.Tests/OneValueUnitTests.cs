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
 [Fact] public void SharingUsesTheNativeShareTable()
 {
  // n8 6880 (checked on run 99): each of n heroes within 2165 u gets [1, .54, .36, .25, .20, .16][n-1].
  Assert.Equal(2165f,OneValueUnitPolicy.Priors.ShareRadiusUnits);
  Assert.Equal(14f*.54f,OneValueUnitPolicy.Wave(0,1),3);            // one ally already on it (own or other wave)
  Assert.Equal(14f*.54f-14f,OneValueUnitPolicy.OwnWaveAdjustment(0,1),3);
  Assert.Equal(14f*.36f,OneValueUnitPolicy.Wave(0,2),3);
  Assert.Equal(14f*.16f,OneValueUnitPolicy.Wave(0,5),3);Assert.Equal(14f*.16f,OneValueUnitPolicy.Wave(0,9),3); // 6+ heroes: last entry
  Assert.Equal(14f,OneValueUnitPolicy.Wave(0,-3),3);                // a negative count is treated as alone
 }
 [Fact] public void A2_CommitmentTimeIsFlooredAtOneSecond()
 {
  Assert.Equal(1.05f*200,OneValueUnitPolicy.Value(200,0,.01f),3);   // not 21,000
  Assert.Equal(1.05f*200,OneValueUnitPolicy.Value(200,.2f,.3f),3);
  Assert.Equal(1.05f*200/2,OneValueUnitPolicy.Value(200,1,1),3);    // above the floor: unchanged
 }
 [Fact] public void A3_StructureSoulsAreSourcedByRole()
 {
  Assert.Equal(1375f,OneValueUnitPolicy.Priors.StructureSoulsFor("guardian"));Assert.Equal(3675f,OneValueUnitPolicy.Priors.StructureSoulsFor("walker"));
  Assert.Equal(1000f,OneValueUnitPolicy.Priors.StructureSoulsFor("barrack"));Assert.Equal(2000f,OneValueUnitPolicy.Priors.StructureSoulsFor("shrine"));
  Assert.Equal(300f,OneValueUnitPolicy.Priors.StructureSoulsFor(null));   // disclosed fallback only
  // 100 dps x 15 s on a 3000 HP Guardian = half of 1375 souls on top of the wave.
  Assert.Equal(1.05f*(200+1375*.5f)/25,OneValueUnitPolicy.SplitPush(10,100,3000,"guardian"),3);
 }
 [Fact] public void TravelCostsTimeNotALogPenalty()
 {
  Assert.Equal(8.4f,OneValueUnitPolicy.Wave(10,0),3);            // 14 x 15 / 25
  Assert.Equal(6f,OneValueUnitPolicy.Wave(20,0),3);              // 14 x 15 / 35
  // Run 101: an unattended other wave 20 s away (6.0) now beats an own wave two allies already farm (5.04),
  // and still loses to an own wave this bot has alone (14): the FAB default holds by value.
  Assert.True(OneValueUnitPolicy.Wave(20,0)>OneValueUnitPolicy.Wave(0,2));
  Assert.True(OneValueUnitPolicy.Wave(0,0)>OneValueUnitPolicy.Wave(20,0));
  // Old basis at the same 20 s: 11 - 0.65 ln 21 = 9.02 could never beat 14, even with the own wave shared.
 }
 [Fact] public void SplitPushAddsStructureDamageInSouls()
 {
  float wave=OneValueUnitPolicy.Wave(10,0);
  float push=OneValueUnitPolicy.SplitPush(10,100,3000);          // unknown role: fallback 300 x half = 150 souls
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
  Assert.True(OneValueUnitPolicy.SplitPush(10,100,3000)-untanked>OneValueUnitPolicy.Wave(0,1)); // 14.7 - 0.35 > a shared own wave (7.56)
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
 [Fact] public void A4_StructureNotInTheFieldStillCostsAtTheDestination()
 {
  Assert.Equal(58f,DangerRealThreatPolicy.StructureDps(false,null,null,"barrack",116));  // untanked prior
  Assert.Equal(116f,DangerRealThreatPolicy.StructureDps(true,false,true,"walker",116));  // targeting us: full DPS
  Assert.Equal(0f,DangerRealThreatPolicy.StructureDps(true,true,false,"guardian",116));  // our wave tanks it
  Assert.Equal(0f,DangerRealThreatPolicy.StructureDps(true,null,true,"shrine",116));     // shrines do not shoot
  Assert.Equal(58f,DangerRealThreatPolicy.StructureDps(false,true,true,"guardian",116)); // unadmitted target facts are not used
  // At 1500 HP over 3 s an untanked base guardian at the stand costs 3 x 58 x 3 / 1500 = 0.348, never 0.
  Assert.Equal(.348f,DangerRealThreatPolicy.Threat(3,DangerRealThreatPolicy.StructureDps(false,null,null,"barrack",116)/1500,3),3);
 }
 // F7 (n2 23:12): own-lane tower pressure while our wave tanks it; same Value() / SplitPush path, clear capped at the tank time.
 [Fact] public void F7_TankedTowerPressureUsesTheSplitPushValueCappedByTheTank()
 {
  // Guardian 1375 souls, 100 landed DPS, 3000 HP, 0 s travel. Tank 15 s: share 0.5 -> 1.05 x (200 + 687.5) / 15 = 62.1.
  Assert.Equal(1.05f*(200+1375*.5f)/15,OneValueUnitPolicy.OwnLaneTowerPressure(0,100,3000,"guardian",15),2);
  // Tank only 6 s: clear 6 s, share 0.2 -> 1.05 x (200 + 275) / 6 = 83.1 (souls per second of a shorter commitment).
  Assert.Equal(1.05f*(200+1375*.2f)/6,OneValueUnitPolicy.OwnLaneTowerPressure(0,100,3000,"guardian",6),2);
  Assert.Equal(0f,OneValueUnitPolicy.OwnLaneTowerPressure(0,100,3000,"guardian",0));     // no tank window: no F7 value
  Assert.Equal(OneValueUnitPolicy.SplitPush(5,100,3000,"walker"),OneValueUnitPolicy.OwnLaneTowerPressure(5,100,3000,"walker",30),3); // one formula
  Assert.True(OneValueUnitPolicy.OwnLaneTowerPressure(0,100,3000,"guardian",15)>OneValueUnitPolicy.Wave(0,0)); // beats sitting behind our wave (14)
 }
 // F7 amend (n2 23:23): same-unit death cost. Tanked tower, no admitted hero: unchanged; two admitted heroes: below the own wave.
 [Fact] public void F7_DeathCostInTheSameUnit()
 {
  float gain=OneValueUnitPolicy.OwnLaneTowerPressure(0,100,3000,"guardian",15);                // ~62
  float none=OneValueEngagements.DeathCost(1200,OneValueEngagements.DeathProbability(0,15,1500),0,15);
  Assert.Equal(0f,none);Assert.True(gain-none>60);                                              // no admitted threat: ~62 kept
  float trooperOnly=OneValueEngagements.DeathProbability(2*25*.1f,15,1500);                     // E's 0.1 trooper scale: 0.05
  Assert.True(gain-OneValueEngagements.DeathCost(1200,trooperOnly,0,15)>50);
  float twoHeroes=OneValueEngagements.DeathProbability(2*OneValueEngagements.Priors.HeroStructureDps,15,1500); // two admitted heroes at the stand
  Assert.Equal(1f,twoHeroes,3);
  Assert.True(gain-OneValueEngagements.DeathCost(1200,twoHeroes,0,15)<OneValueUnitPolicy.Wave(0,0)); // below the own wave (14)
  Assert.Equal(0f,OneValueEngagements.DeathProbability(float.NaN,15,1500));Assert.Equal(0f,OneValueEngagements.DeathProbability(100,15,0));
 }
}
