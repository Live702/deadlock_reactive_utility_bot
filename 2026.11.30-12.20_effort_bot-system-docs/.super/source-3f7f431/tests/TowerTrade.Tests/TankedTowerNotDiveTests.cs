using Bot.Contracts;
using Bot.Utility;
using Xunit;
// N5_TANKED_TOWER_NOT_DIVE (n2 22:13): an observed friendly-trooper tank that outlasts arrival + horizon is not a dive.
public sealed partial class TradeTests
{
 static TowerTradePolicy Tanked(bool on=true)=>new(new(Enabled:true,TankedTowerNotDive:on));
 static TradeTargetObservation Window(double seconds,int wave=0)=>Target(wave:wave) with{TankWindow=Known(new Seconds(seconds))};
 [Fact]public void OffKeepsTheDiveRefusalEvenWithATankWindow()
 =>Assert.Equal("DiveNeedsKillAndSafeExit",Tanked(false).ChoosePressure(Frame(Window(20))).Reason);
 [Fact]public void OnWithoutATankWindowIsStillADive()
 =>Assert.Equal("DiveNeedsKillAndSafeExit",Tanked().ChoosePressure(Frame(Target(wave:0))).Reason);
 [Fact]public void OnWithALongEnoughTankWindowIsNotADiveAndPassesTheGate()
 {var d=Tanked().ChoosePressure(Frame(Window(20)));Assert.NotEqual("DiveNeedsKillAndSafeExit",d.Reason);Assert.True(SustainedTradeGate.Allows(true,d),d.Reason);}
 [Fact]public void ATankThatEndsBeforeArrivalPlusHorizonIsADive()
 {
  var shortTank=Window(.9);Assert.Equal("DiveNeedsKillAndSafeExit",Tanked().ChoosePressure(Frame(shortTank)).Reason); // horizon 1 s, in range
  var late=Window(3) with{InWeaponRange=Known(false),ApproachTime=Known(new Seconds(2.5))};
  Assert.Equal("DiveNeedsKillAndSafeExit",Tanked().ChoosePressure(Frame(late)).Reason);
 }
 [Fact]public void TheExitAndExchangeChecksStillApplyWhenNotADive()
 {var d=Tanked().ChoosePressure(Frame(Window(20),damage:[Damage(400,50)]));Assert.Equal("NegativeExchangeWithoutKill",d.Reason);}
 [Fact]public void AnOwnWaveTowerIsUnchangedByTheFlag()
 {var off=Tanked(false).ChoosePressure(Frame());var on=Tanked().ChoosePressure(Frame());Assert.Equal(off.Reason,on.Reason);Assert.Equal(off.Score,on.Score);}
}
