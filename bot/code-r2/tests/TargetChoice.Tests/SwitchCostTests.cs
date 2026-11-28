using Bot.Utility;
using Xunit;
// P2 N5_SWITCH_COST (run 113 oscillation).
public class SwitchCostTests
{
 [Fact] public void LeavingForfeitsTheIncumbentRateForTheReturnShareOfTheTrip()
 {
  Assert.Equal(2.4f,SwitchCost.Cost(4.8f,2,2),3);          // escape step 2 s out, 2 s back: half the window is returning
  Assert.Equal(4.8f*2/6,SwitchCost.Cost(4.8f,4,2),3);
  Assert.Equal(4.8f*.5f/1,SwitchCost.Cost(4.8f,0,.5f),3);  // 1 s floor
  Assert.Equal(0,SwitchCost.Cost(-3,2,2));                 // a negative incumbent forfeits nothing
  Assert.Equal(0,SwitchCost.Cost(4.8f,2,0));
  Assert.Equal(0,SwitchCost.Cost(float.NaN,2,2));Assert.Equal(0,SwitchCost.Cost(4.8f,float.NaN,2));
 }
 [Fact] public void WaveToEscapeNeedsRealCredit()
 {
  // Run 113 shape: wave 4.8 wins until it dips; Escape at its -1.5 base no longer takes a dip to 1.0.
  float wave=1.0f,escape=-1.5f,cost=SwitchCost.Cost(4.8f,SwitchCost.Seconds(560),SwitchCost.Seconds(560));
  Assert.True(escape-cost<wave);
  Assert.Equal(2,SwitchCost.Seconds(560),3);Assert.Equal(0,SwitchCost.Seconds(float.NaN));
 }
}
