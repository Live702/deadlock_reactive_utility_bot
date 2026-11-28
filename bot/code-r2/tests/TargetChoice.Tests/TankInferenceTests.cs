using System.Numerics;
using Bot.Utility;
using Xunit;
// N5_TANK_INFERRED_FROM_WAVE (passivity, run 111).
public class TankInferenceTests
{
 static readonly Vector3 Tower=new(0,0,0),Self=new(1600,0,0);
 [Fact] public void TwoOfOurTroopersInRangeAndNearerThanUsTankIt()
 {
  Assert.True(TankInference.Tanked(Tower,1300,Self,[new(900,0,0),new(1000,50,0)]));
  Assert.False(TankInference.Tanked(Tower,1300,Self,[new(900,0,0)]));                    // one trooper is not cover
  Assert.False(TankInference.Tanked(Tower,1300,Self,[new(1400,0,0),new(1500,0,0)]));     // outside its range
  Assert.False(TankInference.Tanked(Tower,1300,new(500,0,0),[new(900,0,0),new(1000,0,0)])); // we are nearer: we are the target
 }
 [Fact] public void BadInputIsNotTanked()
 {
  Assert.False(TankInference.Tanked(Tower,float.NaN,Self,[new(900,0,0),new(1000,0,0)]));
  Assert.False(TankInference.Tanked(Tower,1300,new(float.NaN,0,0),[new(900,0,0),new(1000,0,0)]));
  Assert.False(TankInference.Tanked(Tower,1300,Self,[new(float.NaN,0,0),new(1000,0,0)]));
  Assert.False(TankInference.Tanked(Tower,1300,Self,[]));
 }
}
