using Bot.Contracts;
using Bot.Utility;
using Xunit;
public class AbilityPortTests
{
 static AbilityCastPolicy P()=>new(new(Enabled:true));
 static AbilityCastObservation O(int tick=100,uint target=7,bool? alive=true,float? d=500,float? r=1000,bool? ready=true)=>new(tick,target,alive,d,r,ready);
 [Fact] public void DisabledNeverIntends()=>Assert.Null(new AbilityCastPolicy(new()).Choose(O()));
 [Fact] public void CastsSlot1OnInRangeReadyTarget()
 {
  var i=P().Choose(O());Assert.NotNull(i);Assert.Equal(1,i!.Slot);Assert.Equal(7u,i.Target);Assert.Equal(100,i.IssuedTick);Assert.Equal(101,i.ExpiresAfterTick);
 }
 [Fact] public void UnknownOrFalseFactsRefuse()
 {
  foreach(var o in new[]{O(target:0),O(alive:null),O(alive:false),O(d:null),O(r:null),O(ready:null),O(ready:false),O(d:1001),O(d:float.NaN),O(r:0)})
   Assert.Null(P().Choose(o));
 }
 [Fact] public void RetrySpacingPreventsSpam()
 {
  var p=P();Assert.NotNull(p.Choose(O(tick:100)));Assert.Null(p.Choose(O(tick:101)));Assert.Null(p.Choose(O(tick:227)));Assert.NotNull(p.Choose(O(tick:228)));
 }
 [Fact] public void ClockRewindResetsRetry(){var p=P();Assert.NotNull(p.Choose(O(tick:500)));Assert.NotNull(p.Choose(O(tick:10)));}
 [Fact] public void AdapterOffTouchesNothing()=>Assert.Equal((0UL,0UL),AbilityButtonAdapter.Compose(false,new(1,7,100,101),7,100));
 [Fact] public void AdapterBlocksValveAbilitiesWithoutIntent()
 {
  var (block,force)=AbilityButtonAdapter.Compose(true,null,7,100);Assert.Equal(AbilityButtonAdapter.AllAbilities,block);Assert.Equal(0UL,force);
 }
 [Fact] public void AdapterForcesOnlyOurSlotInsideWindowForSameTarget()
 {
  var i=new AbilityIntent(1,7,100,101);
  var (block,force)=AbilityButtonAdapter.Compose(true,i,7,100);Assert.Equal(AbilityButtonAdapter.Ability1,force);Assert.Equal(AbilityButtonAdapter.AllAbilities&~AbilityButtonAdapter.Ability1,block);
  Assert.Equal(0UL,AbilityButtonAdapter.Compose(true,i,7,102).Force);   // expired
  Assert.Equal(0UL,AbilityButtonAdapter.Compose(true,i,7,99).Force);    // not yet issued
  Assert.Equal(0UL,AbilityButtonAdapter.Compose(true,i,8,100).Force);   // focus changed
 }
 [Fact] public void ButtonValuesMatchDeadworksInputButton()
 {
  Assert.Equal(8589934592UL,AbilityButtonAdapter.Ability1);Assert.Equal(68719476736UL,AbilityButtonAdapter.Ability4);Assert.Equal(128849018880UL,AbilityButtonAdapter.AllAbilities);
 }
}
