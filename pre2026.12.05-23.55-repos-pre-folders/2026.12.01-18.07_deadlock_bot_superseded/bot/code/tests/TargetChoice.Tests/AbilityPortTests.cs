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
 [Fact] public void AdapterOffTouchesNothing()=>Assert.Equal((0UL,0UL,0UL),AbilityButtonAdapter.Compose(false,new(1,7,100,101),null,7,100,AbilityButtonAdapter.AllAbilities));
 [Fact] public void AdapterBlocksValveAbilitiesWithoutIntent()
 {
  var (block,force,passed)=AbilityButtonAdapter.Compose(true,null,null,7,100,AbilityButtonAdapter.Ability2);Assert.Equal(AbilityButtonAdapter.AllAbilities,block);Assert.Equal(0UL,force);Assert.Equal(0UL,passed);
 }
 [Fact] public void AdapterForcesOnlyOurSlotInsideWindowForSameTarget()
 {
  var i=new AbilityIntent(1,7,100,101);
  var (block,force,_)=AbilityButtonAdapter.Compose(true,i,new(100,0b11110),7,100,AbilityButtonAdapter.Ability3);Assert.Equal(AbilityButtonAdapter.Ability1,force);Assert.Equal(AbilityButtonAdapter.AllAbilities&~AbilityButtonAdapter.Ability1,block);
  Assert.Equal(0UL,AbilityButtonAdapter.Compose(true,i,null,7,102,0).Force);   // expired
  Assert.Equal(0UL,AbilityButtonAdapter.Compose(true,i,null,7,99,0).Force);    // not yet issued
  Assert.Equal(0UL,AbilityButtonAdapter.Compose(true,i,null,8,100,0).Force);   // focus changed
 }
 [Fact] public void ButtonValuesMatchDeadworksInputButton()
 {
  Assert.Equal(8589934592UL,AbilityButtonAdapter.Ability1);Assert.Equal(68719476736UL,AbilityButtonAdapter.Ability4);Assert.Equal(128849018880UL,AbilityButtonAdapter.AllAbilities);
 }
 [Fact] public void ApprovedNativePressesPassUnapprovedBlocked()
 {
  var approval=new AbilityApproval(100,(1<<2)|(1<<3));
  var (block,force,passed)=AbilityButtonAdapter.Compose(true,null,approval,7,100,AbilityButtonAdapter.Ability2|AbilityButtonAdapter.Ability4);
  Assert.Equal(0UL,force);Assert.Equal(AbilityButtonAdapter.Ability2,passed);
  Assert.Equal(AbilityButtonAdapter.Ability1|AbilityButtonAdapter.Ability4,block);
 }
 [Fact] public void StaleApprovalPassesNothing()=>Assert.Equal(AbilityButtonAdapter.AllAbilities,AbilityButtonAdapter.Compose(true,null,new(90,0b11110),7,100,AbilityButtonAdapter.Ability1).Block);
 [Fact] public void PolicyApprovesOnlyWhenCombatPermitted()
 {
  Assert.Equal(0b11110,P().Approve(5,true).ApprovedSlots);Assert.Equal(0,P().Approve(5,false).ApprovedSlots);Assert.Equal(0,new AbilityCastPolicy(new()).Approve(5,true).ApprovedSlots);
 }
 [Fact] public void CastObservationRequiresCurrentAdmittedFocus()
 {
  var at=MetaBot.Decision.PositionEstimate.From(new(100,0,0),MetaBot.Decision.SourceId.Admission);
  MetaBot.Decision.Activities.LeashTarget target=new(7,MetaBot.Decision.Activities.LeashTargetClass.Tower,at,default,100,true,default,true);
  var current=MetaBot.Decision.Activities.AbilityObservationCapture.Capture(100,7,new(0,0,0),[target],1000,true);
  Assert.NotNull(P().Choose(current));
  foreach(var facts in new[]{Array.Empty<MetaBot.Decision.Activities.LeashTarget>(),new[]{target with{AdmittedTick=99}},new[]{target with{Alive=false}},new[]{target with{Handle=8}},new[]{target with{Position=default}}})
   Assert.Null(P().Choose(MetaBot.Decision.Activities.AbilityObservationCapture.Capture(100,7,new(0,0,0),facts,1000,true)));
 }
}
