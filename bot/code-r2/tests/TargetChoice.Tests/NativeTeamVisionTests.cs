using Bot.Perception;
using Xunit;
// N5_TEAM_VISION_NATIVE (n8 21:43 decode; n2 amends 21:47). Pure rules; host glue in TeamKnowledge / CombatController.
public class NativeTeamVisionTests
{
 [Fact] public void LaneTroopersDoNotRevealUnderNativeVision()
 {
  Assert.False(NativeTeamVision.ObserverCounts(isHero:false,isTrooper:true,nativeVision:true));
  Assert.True(NativeTeamVision.ObserverCounts(isHero:false,isTrooper:true,nativeVision:false)); // flag OFF: unchanged
  Assert.True(NativeTeamVision.ObserverCounts(isHero:true,isTrooper:false,nativeVision:true));
 }
 [Fact] public void ObjectivesSenseAtTheirVDataRadii()
 {
  Assert.True(NativeTeamVision.StructureSenses("guardian",1338.5f));Assert.False(NativeTeamVision.StructureSenses("guardian",1339));
  Assert.True(NativeTeamVision.StructureSenses("walker",944));Assert.False(NativeTeamVision.StructureSenses("walker",1000)); // 1200 = initial sight only
  Assert.True(NativeTeamVision.StructureSenses("patron",2999));Assert.False(NativeTeamVision.StructureSenses("patron",3001));
  Assert.True(NativeTeamVision.StructureSenses("patron",600,patronPhase2:true));Assert.False(NativeTeamVision.StructureSenses("patron",601,patronPhase2:true));
  Assert.True(NativeTeamVision.StructureSenses("barrack",1100));Assert.False(NativeTeamVision.StructureSenses("barrack",1101));
  Assert.False(NativeTeamVision.StructureSenses("shrine",10));Assert.False(NativeTeamVision.StructureSenses(null,10));
  Assert.False(NativeTeamVision.StructureSenses("guardian",float.NaN));Assert.False(NativeTeamVision.StructureSenses("guardian",-1));
 }
 [Fact] public void DamageRevealDurationsFollowTheVictim()
 {
  Assert.Equal(1f,NativeTeamVision.RevealSeconds(RevealVictim.Hero));
  Assert.Equal(2f,NativeTeamVision.RevealSeconds(RevealVictim.Npc));      // hitting our troopers reveals for 2 s
  Assert.Equal(1f,NativeTeamVision.RevealSeconds(RevealVictim.Objective));
  Assert.True(NativeTeamVision.DamageRevealed(12,12));Assert.False(NativeTeamVision.DamageRevealed(12,12.01f));
  Assert.False(NativeTeamVision.DamageRevealed(null,10));Assert.False(NativeTeamVision.DamageRevealed(float.NaN,10));
 }
 [Fact] public void HeroSightIsOmnidirectionalCloseThenA162DegreeCone()
 {
  Assert.Equal(162f,NativeTeamVision.HeroConeDegrees);
  Assert.True(NativeTeamVision.AnyDirection(157.5f));Assert.False(NativeTeamVision.AnyDirection(158));Assert.False(NativeTeamVision.AnyDirection(float.NaN));
 }
 [Fact] public void ModifierStatesForceOrHide()
 {
  Assert.True(NativeTeamVision.StateVerdict(true,true,false,false));   // 74 wins
  Assert.False(NativeTeamVision.StateVerdict(false,true,false,false)); // 33
  Assert.False(NativeTeamVision.StateVerdict(false,false,true,false)); // 34
  Assert.False(NativeTeamVision.StateVerdict(false,false,false,true)); // 218
  Assert.Null(NativeTeamVision.StateVerdict(false,false,false,false));
 }
}
