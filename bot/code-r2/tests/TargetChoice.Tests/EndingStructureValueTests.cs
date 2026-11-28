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
// Run 130: the shrine/Patron plans sat at about 5.3 against SplitPush 25 and camps 23. With the one-unit price and the
// allies' DPS (focus fire), a full-HP shrine (8,775 HP) with 2 allies and the Patron (20,000 HP) with 1 ally beat both.
public class EndingStructureValueRun130Tests
{
 [Fact] public void Run130ShrineAndPatronOutpriceSplitPushAndCamps()
 {
  const float splitPush=25,camp=23,ourDps=80;
  float shrineAlone=ChooserPriority.StructureValue("shrine",ourDps,8775);
  Assert.True(shrineAlone<splitPush);                                           // alone it still loses (19.1): why allies count
  Assert.True(ChooserPriority.StructureValue("shrine",ourDps*3,8775)>splitPush); // 2 allies
  Assert.True(ChooserPriority.StructureValue("patron",ourDps*2,20000)>splitPush); // 1 ally
  Assert.True(ChooserPriority.StructureValue("shrine",ourDps,null)>camp);         // HP unknown: the prior, not a sighting
 }
}
