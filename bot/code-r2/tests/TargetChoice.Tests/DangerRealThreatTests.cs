using Bot.Utility;
using Xunit;
// N5_DANGER_REAL_THREAT package (n2 GO 20:21): (i) lane kept with a danger term, (iii) Escape = health bonus +
// threat avoided, and the three safety rails. Persona priors: aggressive ThreatWeight 3, retreatWeight 16,
// retreatExponent 4; N = 3 s; unknown 0.25/s; hot-stove override 100000; incomingRetreatWeight 2000.
public class DangerRealThreatTests
{
 const float W=3,N=3,U=.25f,RetreatWeight=16,Exponent=4,HotOverride=100000;
 static float HealthBonus(float hp)=>RetreatWeight*MathF.Pow(1-hp,Exponent);
 // Run 99 medians (n4 20:20 audit): lane position 4.56 + baseline 1 - switching 0.5; retreat stand utility 3.79.
 const float LaneScore=4.56f+1-.5f,RetreatStand=3.79f;
 static float Escape(float hp,float? selfDps,float? destDps,float health)
  =>HealthBonus(hp)+LaningPlayPolicy.RealThreatEscapeCredit(W,selfDps,destDps,health,N,U)
   +(DangerRealThreatPolicy.KeepsRetreatPositionUtility(hp)?RetreatStand:0);

 [Fact] public void FullHpUnderNoThreatEscapeIsAboutZeroAndLaneWins()
 {
  float esc=Escape(1,0,0,1500);
  Assert.InRange(esc,0f,.01f);
  Assert.True(LaneScore>esc);
  Assert.InRange(Escape(.95f,0,0,1425),0f,.01f);
 }
 [Fact] public void Rail1_LowHpUnderZeroThreatStillPrefersRetreat()
 {
  Assert.True(DangerRealThreatPolicy.KeepsRetreatPositionUtility(.25f));
  Assert.True(DangerRealThreatPolicy.KeepsRetreatPositionUtility(.30f));
  Assert.False(DangerRealThreatPolicy.KeepsRetreatPositionUtility(.31f));
  Assert.True(DangerRealThreatPolicy.KeepsRetreatPositionUtility(null)); // unknown HP keeps the reviewed score
  Assert.True(Escape(.25f,0,0,375)>LaneScore); // 16 x .75^4 = 5.06 + 3.79 = 8.85 > 5.06
 }
 [Fact] public void LaneIsKeptAndChargedWhenNotSafe()
 {
  Assert.Equal(0f,DangerRealThreatPolicy.LaneStandDanger(true,W,500,1500,N,U)); // Safe: its 1 s threat cost already applies
  Assert.Equal(W*.75f,DangerRealThreatPolicy.LaneStandDanger(false,W,0,1500,N,U),3); // not Safe, nothing admitted: unknown prior
  Assert.Equal(W,DangerRealThreatPolicy.LaneStandDanger(false,W,600,1500,N,U),3);    // 0.4/s x 3 s > 1: whole weight
  Assert.True(LaneScore-DangerRealThreatPolicy.LaneStandDanger(false,W,0,1500,N,U)>Escape(1,0,0,1500)); // lane still beats a free escape
 }
 [Fact] public void Rail2_TrueEmergencyKeepsHotStoveOverride()
 {
  Assert.Equal(HotOverride,DangerRealThreatPolicy.HotStove(true,true,HotOverride,.5f,W,N));
  Assert.True(OscillationGuard.EmergencyExempt(true,false,.25f,.1f));   // <= 30% HP under hot-stove
  Assert.True(OscillationGuard.EmergencyExempt(true,false,.9f,.6f));    // time to death 1.5 s < 2 s
  Assert.True(OscillationGuard.EmergencyExempt(false,true,1f,0));       // Walker windup
  // Outside an emergency: 0.3 maxHP/s (the trigger) over 3 s = 0.9 of HP -> 2.7, not 100000.
  Assert.False(OscillationGuard.EmergencyExempt(true,false,.9f,.3f));
  Assert.Equal(2.7f,DangerRealThreatPolicy.HotStove(true,false,HotOverride,.3f,W,N),3);
  Assert.Equal(0f,DangerRealThreatPolicy.HotStove(false,true,HotOverride,.3f,W,N));
 }
 [Fact] public void Rail3_StructureHittingUsStillReadsAsThreat()
 {
  // Just hit (decay 1): Guardian 116 dps over 3 s at 1500 HP = 0.232 of HP -> 0.696; at 300 HP the whole weight.
  Assert.Equal(.696f,DangerRealThreatPolicy.StructureIncoming(2000,2000,116,W,1500,N),3);
  Assert.Equal(W,DangerRealThreatPolicy.StructureIncoming(2000,2000,116,W,300,N),3);
  Assert.Equal(.348f,DangerRealThreatPolicy.StructureIncoming(1000,2000,116,W,1500,N),3); // memory half-decayed
  Assert.Equal(0f,DangerRealThreatPolicy.StructureIncoming(0,2000,116,W,1500,N));          // not hit: no term
  // The hit still outweighs the escape credit of an untanked, not-targeting Guardian (0.348).
  Assert.True(DangerRealThreatPolicy.StructureIncoming(2000,2000,116,W,1500,N)>LaningPlayPolicy.RealThreatEscapeCredit(W,58,0,1500,N,U));
 }
 [Fact] public void BadInputsAreZeroNotNaN()
 {
  Assert.Equal(0f,DangerRealThreatPolicy.Threat(W,float.NaN,N));Assert.Equal(0f,DangerRealThreatPolicy.Threat(0,1,N));
  Assert.Equal(0f,DangerRealThreatPolicy.StructureIncoming(float.NaN,2000,116,W,1500,N));
  Assert.Equal(0f,DangerRealThreatPolicy.StructureIncoming(2000,2000,116,W,float.NaN,N));
  Assert.Equal(W*.75f,DangerRealThreatPolicy.LaneStandDanger(false,W,null,float.NaN,N,U),3);
 }
}
