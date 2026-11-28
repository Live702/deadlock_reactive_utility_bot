using Bot.Utility;
using Xunit;
// N5_ENDING_STRUCTURE_VALUE: base structures are priced in the one unit (ChooserPriority.StructureValue), not flat.
public class EndingStructureValueTests
{
 [Fact] public void BaseStructuresArePricedInTheOneUnitAndScaleWithDamageShare()
 {
  float shrine=ChooserPriority.StructureValue("shrine",80,8000),patron=ChooserPriority.StructureValue("patron",80,20000),barrack=ChooserPriority.StructureValue("barrack",80,3000);
  Assert.True(shrine>0&&patron>0&&barrack>0);
  Assert.True(ChooserPriority.StructureValue("shrine",80,2000)>shrine);       // lower HP = larger share per second = more value
  Assert.True(ChooserPriority.StructureValue("shrine",160,8000)>shrine);      // more of our DPS = more value
  Assert.Equal(ChooserPriority.StructureValue("walker",80,20000),patron,3);    // the Patron is valued as a Walker's souls
 }
}
