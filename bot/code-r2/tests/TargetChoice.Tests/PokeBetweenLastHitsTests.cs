using Bot.Contracts;
using Bot.Utility;
using Xunit;
// N5_POKE_BETWEEN_LASTHITS (n1 05:47).
public class PokeBetweenLastHitsTests
{
 static ChooserFacts T(bool? lastHit)=>new(ChooserClass.Trooper,null,OwnStructureTier.None,false,false,LastHittable:lastHit);
 static ChooserFacts H(float? seen=.9f,bool blocked=false)=>new(ChooserClass.Hero,seen,OwnStructureTier.None,false,false,PokeBlocked:blocked);
 [Fact] public void LastHitReachIsSeenHpWithinTheShortWindow()
 {
  Assert.True(ChooserPriority.LastHittable(40,100));   // 40 <= 100 x 0.5
  Assert.False(ChooserPriority.LastHittable(60,100));
  Assert.Null(ChooserPriority.LastHittable(null,100)); // unseen HP: not decided
  Assert.Null(ChooserPriority.LastHittable(40,0));
  Assert.Null(ChooserPriority.LastHittable(float.NaN,100));
 }
 [Fact] public void OrderIsConfirmThenLastHitThenPokeThenIdleTrooper()
 {
  var confirm=ChooserPriority.Band(H(.2f),.8f);var lastHit=ChooserPriority.Band(T(true),.8f);
  var poke=ChooserPriority.Band(H(),.8f);var idle=ChooserPriority.Band(T(false),.8f);
  Assert.Equal(PriorityBand.Confirm,confirm);Assert.Equal(PriorityBand.Farm,lastHit);
  Assert.Equal(PriorityBand.HeroDamage,poke);Assert.Equal(PriorityBand.WaveIdle,idle);
  Assert.True(confirm>lastHit&&lastHit>poke&&poke>idle&&idle>PriorityBand.None);
  Assert.Equal(PriorityBand.Farm,ChooserPriority.Band(T(null),.8f)); // flag OFF / unknown: unchanged
  Assert.True(ChooserPriority.Open(ActivityScope.Wave,ChooserClass.Trooper,PriorityBand.WaveIdle,false));
 }
 [Fact] public void PokeOnlyUnderTheExistingSafetyRules()
 {
  Assert.False(ChooserPriority.PokeBlocked(true,false,.8f,.3f));
  Assert.True(ChooserPriority.PokeBlocked(false,false,.8f,.3f)); // no own line of fire
  Assert.True(ChooserPriority.PokeBlocked(true,true,.8f,.3f));   // inside an untanked enemy tower
  Assert.True(ChooserPriority.PokeBlocked(true,false,.3f,.3f));  // at the retreat floor
  Assert.True(ChooserPriority.PokeBlocked(true,false,float.NaN,.3f));
  // A blocked poke is not a candidate; a blocked hero that is confirmable is still a confirm.
  Assert.Equal(PriorityBand.None,ChooserPriority.Band(H(blocked:true),.8f));
  Assert.Equal(PriorityBand.Confirm,ChooserPriority.Band(H(.2f,blocked:true),.8f));
 }
}
