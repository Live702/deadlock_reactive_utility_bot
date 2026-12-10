using System.Numerics;
using Bot.Contracts;
using Bot.Utility;
using Xunit;
// A N5_TOWER_EXCHANGE_PRICED and B N5_LANE_EDGE_WAVE_LINE (n2 08:32).
public class ExchangePricedTests
{
 [Fact] public void LightPokeAtATankedGuardianIsWorthIt()
 {
  // 52 DPS for a 3 s window on a 3,000 HP Guardian, losing 60 HP of 1,000 to poke.
  var p=TowerTradePolicy.PricedExchange(EntityKind.Guardian,3000,52,60,1000,0,3,300);
  Assert.True(p.Value>0,$"value {p.Value} gain {p.Gain} death {p.Death}");
  Assert.Equal(.06f,p.DeathProbability,3);
 }
 [Fact] public void HeavyPokeIsNotWorthIt()
 {
  var p=TowerTradePolicy.PricedExchange(EntityKind.Guardian,3000,52,700,1000,0,3,300);
  Assert.True(p.Value<=0,$"value {p.Value}");
 }
 [Fact] public void WalkerIsWorthMoreAndUnknownHpUsesThePrior()
 {
  Assert.True(TowerTradePolicy.PricedExchange(EntityKind.Walker,3000,52,0,1000,0,3,300).Gain>TowerTradePolicy.PricedExchange(EntityKind.Guardian,3000,52,0,1000,0,3,300).Gain);
  Assert.Equal(TowerTradePolicy.PricedExchange(EntityKind.Guardian,OneValueUnitPolicy.Priors.StructureHealth,52,0,1000,0,3,300).Gain,
   TowerTradePolicy.PricedExchange(EntityKind.Guardian,null,52,0,1000,0,3,300).Gain,4);
  Assert.Equal(1,TowerTradePolicy.PricedExchange(EntityKind.Guardian,3000,52,10,float.NaN,0,3,300).DeathProbability); // unknown own HP: worst case
 }
 [Fact] public void EdgeOnTheWaveLine()
 {
  var p=LaneTowerEdge.OnWaveLine(new(0,0,0),new(-900,0,50),false)!.Value;
  Assert.Equal(-(LaneTowerEdge.GuardianPlayerRange+LaneTowerEdge.Margin),p.X,2);Assert.Equal(0,p.Y,2);Assert.Equal(50,p.Z);
  Assert.Null(LaneTowerEdge.OnWaveLine(new(0,0,0),new(-1400,0,0),false)); // wave not near the tower
  Assert.Null(LaneTowerEdge.OnWaveLine(new(0,0,0),new(0,0,0),false));
 }
}
