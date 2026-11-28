using Bot.Utility;
using Xunit;
public class StructureReentryGateTests
{
 [Fact] public void HitMakesStandsInRangeCostlyAndOutsideFree()
 {
  var g=new StructureReentryGate();g.Hit(7,0,0,1300,10);
  Assert.Equal(StructureReentryGate.Cost,g.CostAt(1000,0));Assert.Equal(StructureReentryGate.Cost,g.CostAt(1399,0));Assert.Equal(0,g.CostAt(1500,0));
 }
 [Fact] public void DecayingMemoryDoesNotClearTheGateOnlyTankingDoes()
 {
  var g=new StructureReentryGate();g.Hit(7,0,0,1300,10);
  for(double t=10;t<40;t+=.2)g.Observe(7,1,true,t); // run 95: the 3 s retreat memory is long gone, still no tank
  Assert.Equal(StructureReentryGate.Cost,g.CostAt(500,0));
  g.Observe(7,3,true,40);Assert.False(g.Observe(7,3,true,41.5));Assert.True(g.Observe(7,4,true,42.1));
  Assert.Equal(0,g.CostAt(500,0));
 }
 [Fact] public void TankingMustBeContinuous()
 {
  var g=new StructureReentryGate();g.Hit(7,0,0,1300,0);
  g.Observe(7,3,true,1);g.Observe(7,2,true,2);Assert.False(g.Observe(7,3,true,3.5));Assert.Equal(1,g.Count);
 }
 [Fact] public void NewHitRestartsTheTankingProof()
 {
  var g=new StructureReentryGate();g.Hit(7,0,0,1300,0);g.Observe(7,3,true,1);g.Hit(7,0,0,1300,2.5);Assert.False(g.Observe(7,3,true,3.2));Assert.Equal(1,g.Count);
 }
 [Fact] public void DeadStructureOrCapClears()
 {
  var g=new StructureReentryGate();g.Hit(7,0,0,1300,0);Assert.True(g.Observe(7,0,false,1));
  g.Hit(8,0,0,1300,0);Assert.True(g.Observe(8,0,true,60));
 }
 [Fact] public void ClockRewindClears(){var g=new StructureReentryGate();g.Hit(7,0,0,1300,10);g.Observe(7,0,true,5);Assert.Equal(0,g.Count);}
 // Run 95 loop, with the guard: retreat memory decays in 3 s, the untanked stand keeps its danger through the gate.
 [Fact] public void Run95TowerLoopHoldsOutsideUntilTheWaveTanks()
 {
  var guard=new OscillationGuard();var gate=new StructureReentryGate();var lane=new ChoiceIdentity(0,-1,0);var retreat=new ChoiceIdentity(4,-1,0);
  bool atStand=true;double lastHit=double.NegativeInfinity;int flips=0;ChoiceIdentity? last=null;
  for(int k=0;k<300;k++)
  {
   double now=k*.2;
   if(atStand&&now<40&&now-lastHit>=1){lastHit=now;gate.Hit(9,0,0,1300,now);} // the untanked tower shoots us at the stand (tanked from 40 s)
   gate.Observe(9,now<40?1:4,true,now); // our wave only starts tanking at 40 s
   float memory=2000*(float)System.Math.Exp(-(now-lastHit)/3);
   float l=12-gate.CostAt(500,0)+guard.Adjust(1,now,lane,true,false).Delta;
   float r=9+memory*.01f+guard.Adjust(1,now,retreat,true,false,escape:true).Delta;
   var pick=r>l?retreat:lane;guard.Observe(1,now,pick,[lane,retreat]);
   if(last is{} p&&p!=pick)flips++;last=pick;atStand=pick==lane;
  }
  Assert.True(flips<=2,$"flips={flips}");
 }
}
public class StructureReentryWithoutGateTests
{
 // Same loop without the gate: the bot walks back in as the 3 s memory decays.
 [Fact] public void WithoutTheGateTheTowerLoopFlips()
 {
  var guard=new OscillationGuard();var lane=new ChoiceIdentity(0,-1,0);var retreat=new ChoiceIdentity(4,-1,0);
  bool atStand=true;double lastHit=double.NegativeInfinity;int flips=0;ChoiceIdentity? last=null;
  for(int k=0;k<200;k++)
  {
   double now=k*.2;if(atStand&&now-lastHit>=1)lastHit=now;
   float memory=2000*(float)System.Math.Exp(-(now-lastHit)/3);
   float l=12+guard.Adjust(1,now,lane,true,false).Delta,r=9+memory*.01f+guard.Adjust(1,now,retreat,true,false,escape:true).Delta;
   var pick=r>l?retreat:lane;guard.Observe(1,now,pick,[lane,retreat]);if(last is{} p&&p!=pick)flips++;last=pick;atStand=pick==lane;
  }
  Assert.True(flips>=6,$"flips={flips}");
 }
}
