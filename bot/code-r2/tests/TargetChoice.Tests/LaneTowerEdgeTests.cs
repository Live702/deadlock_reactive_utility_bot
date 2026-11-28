using System.Numerics;
using Bot.Utility;
using Xunit;
// N5_LANE_TOWER_EDGE (run 117 flip root: lane stand inside an untanked tower's range).
public class LaneTowerEdgeTests
{
 static Vector3 At(float p)=>new(p,0,0); // a straight lane along x, the enemy tower ahead at x = 5000
 [Fact] public void StandMovesBackToTheEdgeOfAnUntankedTower()
 {
  var c=LaneTowerEdge.Clamp(4200,At,[(new(5000,0,0),false,false)]);
  Assert.True(5000-c>=LaneTowerEdge.GuardianPlayerRange+LaneTowerEdge.Margin);
  Assert.True(5000-c<LaneTowerEdge.GuardianPlayerRange+LaneTowerEdge.Margin+LaneTowerEdge.Step);
 }
 [Fact] public void TankedTowerDoesNotMoveTheStand()
  =>Assert.Equal(4200,LaneTowerEdge.Clamp(4200,At,[(new(5000,0,0),false,true)]));
 [Fact] public void OutsideRangeIsUnchangedAndWalkerUsesItsRange()
 {
  Assert.Equal(3000,LaneTowerEdge.Clamp(3000,At,[(new(5000,0,0),false,false)]));
  var w=LaneTowerEdge.Clamp(4200,At,[(new(5000,0,0),true,false)]);
  Assert.True(5000-w>=LaneTowerEdge.WalkerPlayerRange+LaneTowerEdge.Margin&&5000-w<LaneTowerEdge.GuardianPlayerRange);
  Assert.Equal(0,LaneTowerEdge.Clamp(100,At,[(new(0,0,0),false,false)]));   // never past our own start
  Assert.True(float.IsNaN(LaneTowerEdge.Clamp(float.NaN,At,[(new(0,0,0),false,false)])));
 }
}
