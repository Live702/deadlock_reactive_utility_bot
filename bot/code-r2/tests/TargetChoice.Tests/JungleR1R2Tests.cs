using System.Numerics;
using Bot.Utility;
using Xunit;
// R1 N5_JUNGLE_ALL_CAMPS and R2 N5_JUNGLE_BOX_ROUTE (n2 04:54).
public class JungleR1R2Tests
{
 [Fact] public void SegmentDistanceOnTheGroundPlane()
 {
  Assert.Equal(50,ChooserPriority.SegmentDistance(new(0,0),new(1000,0),new(500,50)),3);
  Assert.Equal(100,ChooserPriority.SegmentDistance(new(0,0),new(1000,0),new(1100,0)),3); // past the end: to the end point
  Assert.Equal(100,ChooserPriority.SegmentDistance(new(0,0),new(0,0),new(0,100)),3);     // zero-length segment
 }
 [Fact] public void BoxRouteCreditInTheOneUnit()
 {
  Assert.Equal(0,ChooserPriority.BoxRouteCredit(0,5));
  float one=ChooserPriority.BoxRouteCredit(1,5),two=ChooserPriority.BoxRouteCredit(2,5);
  Assert.True(one>0&&two>one);
  Assert.True(ChooserPriority.BoxRouteCredit(1,1)>ChooserPriority.BoxRouteCredit(1,20)); // a long trip dilutes the box
  Assert.True(ChooserPriority.BoxRouteCredit(1,float.NaN)>0);
  Assert.Equal(OneValueUnitPolicy.Value(ChooserPriority.BoxSouls,5,ChooserPriority.BoxBreakSeconds),one,4);
 }
 [Fact] public void CampValueFromAuthoredSouls()
 {
  // The weak-camp path is the authored-souls path with the weak prior.
  Assert.Equal(OneValueUnitPolicy.Camp(3,600,4,null,100),OneValueUnitPolicy.CampFromSouls(OneValueUnitPolicy.CampSouls(3,600),4,null,100),4);
  // A strong camp (3 x 189 authored) is worth more per second than a weak one at the same commitment.
  Assert.True(OneValueUnitPolicy.CampFromSouls(3*189,4,null,100)>OneValueUnitPolicy.CampFromSouls(3*43,4,null,100));
  Assert.Equal(0,OneValueUnitPolicy.CampFromSouls(0,4,null,100));
 }
}
