using Bot.Utility;
using Xunit;
// N5_BASE_PEEL_LOW_HP (n1 05:21): middle ground pending USER; default OFF.
public class BasePeelLowHpTests
{
 static bool H(bool on=true,float hp=.1f,float d=1000,int intruders=1,bool offered=true)=>ChooserPriority.BasePeelHoldsAtLowHealth(on,hp,d,intruders,offered);
 [Fact] public void InsideOwnBaseBelowAnEighthKeepsDefending()=>Assert.True(H());
 [Fact] public void NeverWalksInFromOutside()
 {
  Assert.False(H(d:OwnBaseThreat.BaseRadius+1));
  Assert.True(H(d:OwnBaseThreat.BaseRadius));
  Assert.False(H(d:float.NaN));
 }
 [Fact] public void OnlyBelowAnEighthWithASeenIntruderAndAnOffer()
 {
  Assert.False(H(hp:.2f));          // above 1/8: ordinary rules (retreat rail etc.) unchanged
  Assert.True(H(hp:.125f));
  Assert.False(H(hp:0));            // dead / unknown
  Assert.False(H(hp:float.NaN));
  Assert.False(H(intruders:0));
  Assert.False(H(offered:false));
  Assert.False(H(on:false));        // OFF
 }
}
