using System.Numerics;
using Bot.Utility;
using Xunit;
public class TowerAggroEscapeTests
{
 [Fact] public void ReadableBeamOnUsWithoutTrooperCoverStepsOut()
 {
  Assert.Equal(TowerAggroReason.TargetsUs,TowerAggroEscape.Decide(true,true,false,false,900));
  Assert.Equal(TowerAggroReason.None,TowerAggroEscape.Decide(true,true,true,false,900));   // friendly trooper in range
  Assert.Equal(TowerAggroReason.None,TowerAggroEscape.Decide(true,false,false,true,300));  // readable and not us: no prediction
  Assert.Equal(TowerAggroReason.None,TowerAggroEscape.Decide(false,true,false,false,1500)); // outside range
 }
 [Fact] public void UnreadableTargetUsesTheAggroRule()
 {
  Assert.Equal(TowerAggroReason.PredictedHeroDamage,TowerAggroEscape.Decide(true,null,true,true,600));
  Assert.Equal(TowerAggroReason.None,TowerAggroEscape.Decide(true,null,false,true,601));
  Assert.Equal(TowerAggroReason.None,TowerAggroEscape.Decide(true,null,false,false,300));
 }
 [Fact] public void ExitIsRadiallyOutsideRangePlusMargin()
 {
  var e=TowerAggroEscape.ExitPoint(new(500,0,10),Vector3.Zero,1300)!.Value;
  Assert.Equal(1400,e.X,2);Assert.Equal(0,e.Y,2);Assert.Equal(10,e.Z,2);
  Assert.Null(TowerAggroEscape.ExitPoint(Vector3.Zero,Vector3.Zero,1300));
 }
}
