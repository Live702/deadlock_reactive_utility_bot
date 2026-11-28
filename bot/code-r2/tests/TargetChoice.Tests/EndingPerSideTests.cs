using Bot.Contracts;
using Bot.Utility;
using Xunit;
// J20 per-side ENDING (N5_ENDING_PER_SIDE; n2 06:49).
public class EndingPerSideTests
{
 static Fact<T> K<T>(T v,double now)=>new(KnowledgeState.Known,new(true,v),default,new(new(new(new((long)(now*64)),new(now),default),new(100000),new(1)),EvidenceSource.SelfSeen,new(new(1),new(1),new(1))));
 static PhaseGateObservation O(double now,int fallen,EndingSideFacts? sides)=>new(
  new(new(new(1),new(1),new(1),new(1)),new(new((long)(now*64)),new(now),default),new(100000),new(1),new(1),new(6875)),
  K(fallen,now),new(),K(new Seconds(now),now),new(PhaseSafetyState.Safe,500,null,0,0,"test"),K(800,now),K(800,now),K(new Hp(100),now),K(new Hp(90),now)){Sides=sides};
 static PhaseGatePolicy P(bool perSide=true)=>new(new(true,TransitionSeconds:0,PerSideEnding:perSide));
 [Fact] public void TriggersAreSplitBySide()
 {
  Assert.Equal((true,false,"Attack(TwoEnemyWalkers)"),PhaseGatePolicy.EndingSides(new(2,0,false,false)));
  Assert.Equal((false,true,"Defence(TwoOwnWalkers)"),PhaseGatePolicy.EndingSides(new(0,2,false,false)));
  Assert.Equal((true,true,"Attack(EnemyT3Half)+Defence(OwnT3Half)"),PhaseGatePolicy.EndingSides(new(0,0,true,true)));
  Assert.Equal((false,false,"NoSideTrigger"),PhaseGatePolicy.EndingSides(new(1,1,false,false))); // run 109: 2 total, 1 each
 }
 [Fact] public void LosingSideIsDefenceOnlyAndGetsNoAttackOptions()
 {
  // Run 109 shape: our two Walkers fell, theirs stand. Per side: ENDING for defence, BaseAssault closed.
  var d=P().Choose(O(1,2,new(0,2,false,false)));
  Assert.Equal(GamePhase.ENDING,d.Phase);Assert.True(d.DefenceOpen);Assert.False(d.AttackOpen);
  Assert.False(d.IsUnlocked(PhaseOption.BaseAssault));
  // The winning side: attack open, BaseAssault unlocked.
  var w=P().Choose(O(1,2,new(2,0,false,false)));
  Assert.True(w.AttackOpen);Assert.True(w.IsUnlocked(PhaseOption.BaseAssault));
  // Two walkers total but one per side: no ENDING per side (global rule would have fired).
  Assert.NotEqual(GamePhase.ENDING,P().Choose(O(1,2,new(1,1,false,false))).Phase);
  Assert.Equal(GamePhase.ENDING,P(false).Choose(O(1,2,null)).Phase); // OFF: the global rule is unchanged
 }
 [Fact] public void ShrineNeedsALaneWithWalkerAndT3Down()
 {
  Assert.False(PhaseGatePolicy.ShrineRouteOpen([]));
  Assert.False(PhaseGatePolicy.ShrineRouteOpen([(1,true,false)]));
  Assert.True(PhaseGatePolicy.ShrineRouteOpen([(1,true,false),(4,true,true)]));
 }
}
