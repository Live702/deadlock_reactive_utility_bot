using System.Numerics;
using Bot.Utility;
using Xunit;
public class TowerAggroEscapeTests
{
 [Fact] public void ReadableBeamOnUsWithoutTrooperCoverStepsOut()
 {
  Assert.Equal(TowerAggroReason.TargetsUs,TowerAggroEscape.Decide(true,true,false,false,900));
  Assert.Equal(TowerAggroReason.TargetsUs,TowerAggroEscape.Decide(true,true,true,false,900)); // cover does not protect a beam on us
  Assert.Equal(TowerAggroReason.None,TowerAggroEscape.Decide(true,false,false,true,300));  // readable and not us: no prediction
  Assert.Equal(TowerAggroReason.None,TowerAggroEscape.Decide(false,true,false,false,1500)); // outside range
 }
 [Fact] public void UnreadableTargetUsesTheAggroRule()
 {
  Assert.Equal(TowerAggroReason.PredictedHeroDamage,TowerAggroEscape.Decide(true,null,false,true,600));
  Assert.Equal(TowerAggroReason.None,TowerAggroEscape.Decide(true,null,false,true,601));
  Assert.Equal(TowerAggroReason.None,TowerAggroEscape.Decide(true,null,false,false,300));
  Assert.Equal(TowerAggroReason.None,TowerAggroEscape.Decide(true,null,true,true,300));   // prediction respects trooper cover
 }
 [Fact] public void BasePeelAndLowConfirmKeepPriority()
 {
  Assert.True(TowerAggroEscape.Excepted(true,null));
  Assert.True(TowerAggroEscape.Excepted(false,.125f));Assert.False(TowerAggroEscape.Excepted(false,.13f));Assert.False(TowerAggroEscape.Excepted(false,null));
 }
 [Fact] public void ReentryBlockLastsThreeSecondsAndWhileTheBeamIsOnUs()
 {
  Assert.True(TowerAggroEscape.BlockActive(10.5f,10,false));Assert.False(TowerAggroEscape.BlockActive(13,10,false));
  Assert.True(TowerAggroEscape.BlockActive(20,10,true));
  var g=TowerAggroEscape.ClampOutside(new(500,0,5),Vector3.Zero,1300);Assert.Equal(1400,g.X,2);Assert.Equal(5,g.Z,2);
  Assert.Equal(new Vector3(2000,0,0),TowerAggroEscape.ClampOutside(new(2000,0,0),Vector3.Zero,1300));
 }
 [Fact] public void ExitIsRadiallyOutsideRangePlusMargin()
 {
  var e=TowerAggroEscape.ExitPoint(new(500,0,10),Vector3.Zero,1300)!.Value;
  Assert.Equal(1400,e.X,2);Assert.Equal(0,e.Y,2);Assert.Equal(10,e.Z,2);
  Assert.Null(TowerAggroEscape.ExitPoint(Vector3.Zero,Vector3.Zero,1300));
 }
 [Fact] public void HeroDamageNearTheTowerDrawsAggro()
 {
  Assert.True(TowerAggroEscape.DrawsAggro(new(600,0,0),Vector3.Zero));
  Assert.False(TowerAggroEscape.DrawsAggro(new(601,0,0),Vector3.Zero));
 }
}
