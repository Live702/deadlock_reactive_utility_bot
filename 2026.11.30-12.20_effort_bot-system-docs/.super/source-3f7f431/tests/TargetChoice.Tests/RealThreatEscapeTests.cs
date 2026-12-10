using Bot.Utility;
using Xunit;
// N5_DANGER_REAL_THREAT (n2 20:12 condition a): escape credit = ThreatWeight x real threat avoided over N s / HP.
// Persona values: ThreatWeight 3 (aggressive) / 4 (cautious); N = incomingMemorySeconds 3; unknown 0.25 per s.
public class RealThreatEscapeTests
{
 static float C(float? self,float? dest,float hp,float w=3)=>LaningPlayPolicy.RealThreatEscapeCredit(w,self,dest,hp,3,.25f);
 [Fact] public void HealthyBotFacingTroopersOnlyEarnsAboutZero()
 {
  // Two enemy troopers at 25 dps scaled by E's 0.1 above 3% HP = 5 dps; 1500 HP bot: 3 x 5 x 3 / 1500 = 0.03.
  Assert.InRange(C(5,0,1500),0f,.05f);
 }
 [Fact] public void CoveredByOwnTowerOrNoThreatEarnsZero()
 {
  Assert.Equal(0f,C(0,0,1500));
  Assert.Equal(0f,C(10,10,1500)); // leaving does not reduce exposure
  Assert.Equal(0f,C(5,20,1500));  // destination is worse: no credit, never negative
 }
 [Fact] public void UntankedGuardianAtFullHpIsModestNotOneHundredFortyFive()
 {
  // Guardian 116 dps, untanked prior 0.5 = 58 dps; 1500 HP: 3 x 58 x 3 / 1500 = 0.348 (run 98 E credit was about +145).
  Assert.Equal(.348f,C(58,0,1500),3);
  Assert.Equal(.696f,C(116,0,1500),3); // targeting us
 }
 [Fact] public void LowHpUnderFireIsCappedAtTheWholeThreatWeight()
 {
  Assert.Equal(3f,C(116,0,200));   // 116 x 3 / 200 > 1: the whole HP is at stake
  Assert.Equal(4f,C(116,0,200,4)); // cautious persona weight
  Assert.True(C(116,0,200)>C(116,0,1500));
 }
 [Fact] public void UnknownExposureUsesTheSharedPrior()
 {
  Assert.Equal(3*.25f*3,C(null,0,1500),3);   // self unknown, destination known safe
  Assert.Equal(0f,C(null,null,1500));          // both unknown: nothing avoided
 }
 [Fact] public void InvalidInputsGiveZero()
 {
  Assert.Equal(0f,C(58,0,0));Assert.Equal(0f,C(58,0,float.NaN));Assert.Equal(0f,C(58,0,1500,0));
  Assert.Equal(0f,LaningPlayPolicy.RealThreatEscapeCredit(3,58,0,1500,0,.25f));
  Assert.Equal(0f,C(float.NaN,0,1500)-3*.25f*3,3); // non-finite self reads as unknown
 }
}
