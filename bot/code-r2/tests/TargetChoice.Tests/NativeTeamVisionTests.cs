using Bot.Perception;
using Xunit;
// N5_TEAM_VISION_NATIVE (n8 18:57 vision boundary; n1 plan step). Pure rules; the host glue is TeamKnowledge.
public class NativeTeamVisionTests
{
 [Fact] public void LaneTroopersDoNotRevealUnderNativeVision()
 {
  Assert.False(NativeTeamVision.ObserverCounts(isHero:false,isTrooper:true,nativeVision:true));
  Assert.True(NativeTeamVision.ObserverCounts(isHero:false,isTrooper:true,nativeVision:false)); // flag OFF: unchanged
  Assert.True(NativeTeamVision.ObserverCounts(isHero:true,isTrooper:false,nativeVision:true));
 }
 [Fact] public void StructuresSenseAtTheirNativeRadii()
 {
  Assert.True(NativeTeamVision.StructureSenses("guardian",1339));Assert.False(NativeTeamVision.StructureSenses("guardian",1340));
  Assert.True(NativeTeamVision.StructureSenses("walker",944));Assert.False(NativeTeamVision.StructureSenses("walker",1000)); // lower bound of 944-1200
  Assert.True(NativeTeamVision.StructureSenses("patron",2999));Assert.False(NativeTeamVision.StructureSenses("patron",3001));
  Assert.False(NativeTeamVision.StructureSenses("barrack",10));Assert.False(NativeTeamVision.StructureSenses(null,10)); // not decoded
  Assert.False(NativeTeamVision.StructureSenses("guardian",float.NaN));Assert.False(NativeTeamVision.StructureSenses("guardian",-1));
 }
 [Fact] public void DamageRevealsTheAttackerBriefly()
 {
  Assert.True(NativeTeamVision.DamageRevealed(10,10));Assert.True(NativeTeamVision.DamageRevealed(10,11.5f));
  Assert.False(NativeTeamVision.DamageRevealed(10,11.6f));Assert.False(NativeTeamVision.DamageRevealed(null,10));
  Assert.False(NativeTeamVision.DamageRevealed(10,9)); // a hit in the future (clock reset) reveals nothing
 }
 [Fact] public void HeroConeIsTheNativeWidth()=>Assert.Equal(162f,NativeTeamVision.HeroConeDegrees);
}
