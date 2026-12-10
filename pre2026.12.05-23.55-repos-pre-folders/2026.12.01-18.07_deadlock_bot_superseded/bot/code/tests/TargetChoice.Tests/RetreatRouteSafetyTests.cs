using System.Numerics;
using Bot.Utility;
using Xunit;
// N5_RETREAT_ROUTE_SAFE (n9 09:32: run 123 Escape face-tank 27 bot-s).
public class RetreatRouteSafetyTests
{
 static readonly Vector3 Tower=new(0,0,0);
 [Fact] public void LegThroughAnUntankedRangeIsDetected()
 {
  float r=RetreatRouteSafety.PlayerRange(false);
  Assert.True(RetreatRouteSafety.LegCrosses(new(-2000,500,0),new(2000,500,0),Tower,r));   // passes 500 u from it
  Assert.False(RetreatRouteSafety.LegCrosses(new(-2000,1500,0),new(2000,1500,0),Tower,r)); // stays outside
  Assert.False(RetreatRouteSafety.LegCrosses(new(-2000,0,0),new(-1500,0,0),Tower,r));      // ends before the range
  Assert.True(RetreatRouteSafety.PlayerRange(true)<r);                                     // Walker 1,200 < Guardian 1,338.58
 }
 [Fact] public void StartInsideExitsStraightAway()
 {
  float r=RetreatRouteSafety.PlayerRange(false);
  Assert.True(RetreatRouteSafety.Inside(new(800,0,50),Tower,r));
  var e=RetreatRouteSafety.ExitStand(new(800,0,50),Tower,r)!.Value;
  Assert.Equal(r+LaneTowerEdge.Margin,e.X,2);Assert.Equal(0,e.Y,2);Assert.Equal(50,e.Z);
  Assert.False(RetreatRouteSafety.Inside(e,Tower,r));
  Assert.Null(RetreatRouteSafety.ExitStand(Tower,Tower,r));
  Assert.Null(RetreatRouteSafety.ExitStand(new(800,0,0),Tower,float.NaN));
 }
}
