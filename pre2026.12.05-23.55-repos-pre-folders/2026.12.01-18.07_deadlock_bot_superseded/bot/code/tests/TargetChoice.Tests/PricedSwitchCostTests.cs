using Bot.Utility;
using Xunit;
public class PricedSwitchCostTests
{
 [Fact] public void SwitchTimeIsTurnPlusReplan()
 {
  Assert.Equal(.2f,PricedSwitchCost.SwitchSeconds(0),4);Assert.Equal(1.4f,PricedSwitchCost.SwitchSeconds(180),4);Assert.Equal(1.4f,PricedSwitchCost.SwitchSeconds(-270),4);
 }
 [Fact] public void ChallengerValueIsDilutedByTheSwitchOverItsCommitment()
 {
  Assert.Equal(8f,PricedSwitchCost.Diluted(10,4,1),4);            // 10 x 4 / 5
  Assert.Equal(5f,PricedSwitchCost.Diluted(10,.5f,1),4);          // commitment floored at 1 s
  Assert.Equal(-3f,PricedSwitchCost.Diluted(-3,4,1),4);           // negatives untouched
  Assert.Equal(10f,PricedSwitchCost.Diluted(10,4,0),4);
  // run 127's bounce: a detour winning by +1.6 on a 2-4 s commitment loses after a 0.8 s switch.
  float incumbent=8,challenger=9.6f;Assert.True(PricedSwitchCost.Diluted(challenger,3,.8f)<incumbent);
  // a real call with a large margin still wins.
  Assert.True(PricedSwitchCost.Diluted(20,3,.8f)>incumbent);
 }
}
