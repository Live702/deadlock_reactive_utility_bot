using Bot.Contracts;
using Bot.Perception;
using Bot.Utility;
using Xunit;
// N5_LANE_TANKED_PUSH (run 123: bots present for 24% of the seconds our wave tanked a Guardian).
public class LaneTankedPushTests
{
 [Fact] public void OnlyATankedTowerOnOurLaneNearbyAndNeverUnderTowerAggro()
 {
  Assert.True(LaneTankedPush.Applies(true,true,false,false,1500));
  Assert.False(LaneTankedPush.Applies(false,true,false,false,1500)); // untanked: the lane edge holds outside instead
  Assert.False(LaneTankedPush.Applies(true,false,false,false,1500)); // another lane's tower
  Assert.False(LaneTankedPush.Applies(true,true,true,false,1500));   // the tower is hitting us: escape wins
  Assert.False(LaneTankedPush.Applies(true,true,false,true,1500));   // Walker wind-up
  Assert.False(LaneTankedPush.Applies(true,true,false,false,2600));  // too far from our lane stand
  Assert.False(LaneTankedPush.Applies(true,true,false,false,float.NaN));
 }
 [Fact] public void StandIsInsideTheNativeDamageCap()
 {
  var limit=TowerDamageLimits.Resolve("guardian",null,null);
  float range=SustainedFireGeometry.CappedRange(MidBossFireRules.WorkingRange,limit);
  var s=SustainedFireGeometry.Stand(new WorldPoint(2000,0,0),new WorldPoint(0,0,0),range)!.Value;
  Assert.True(System.MathF.Sqrt(s.X*s.X+s.Y*s.Y)<=limit.DamageCap+1);
 }
}
