using Bot.Contracts;
using Bot.Utility;
using Xunit;
public class AbilityLevelUpTests
{
 static AbilityLevelUpPolicy P()=>new(new(Enabled:true));
 static AbilityLevelUpObservation O(int? ap,int tick=100,params (int Slot,int? Up,int? Max)[] s)=>new(tick,ap,s.Select(x=>new AbilitySlotUpgrade(x.Slot,x.Up,x.Max)).ToList());
 static (int,int?,int?)[] Fresh=>[(1,0,3),(2,0,3),(3,0,3),(4,0,3)];
 [Fact] public void DisabledNeverLevels()=>Assert.Null(new AbilityLevelUpPolicy(new()).Choose(O(5,100,Fresh)));
 [Fact] public void AfterburnFirst(){var i=P().Choose(O(1,100,Fresh));Assert.Equal(3,i!.Slot);Assert.Equal(0,i.FromUpgrades);Assert.Equal(1,i.Cost);}
 [Fact] public void AfterburnUntilMaxedThenFixedOrder()
 {
  Assert.Equal(3,P().Choose(O(5,100,(1,0,3),(2,0,3),(3,2,3),(4,0,3)))!.Slot);
  var i=P().Choose(O(5,100,(1,0,3),(2,0,3),(3,3,3),(4,0,3)));Assert.Equal(1,i!.Slot);
  Assert.Equal(2,P().Choose(O(5,100,(1,3,3),(2,0,3),(3,3,3),(4,0,3)))!.Slot);
  Assert.Equal(4,P().Choose(O(5,100,(1,3,3),(2,3,3),(3,3,3),(4,1,3)))!.Slot);
  Assert.Null(P().Choose(O(5,100,(1,3,3),(2,3,3),(3,3,3),(4,3,3))));
 }
 [Fact] public void SavesUpRatherThanSkippingPriority()=>Assert.Null(P().Choose(O(1,100,(1,0,3),(2,0,3),(3,1,3),(4,0,3)))); // Afterburn tier 2 costs 2
 [Fact] public void NoPointsOrUnknownRefuses()
 {
  Assert.Null(P().Choose(O(0,100,Fresh)));Assert.Null(P().Choose(O(null,100,Fresh)));
  Assert.Null(P().Choose(O(5,100,(1,0,3),(2,0,3),(3,null,3),(4,0,3))));
  Assert.Null(P().Choose(O(5,100,(1,0,3),(2,0,3),(4,0,3)))); // slot 3 missing
 }
 [Fact] public void RetrySpacingWaitsForReadback(){var p=P();Assert.NotNull(p.Choose(O(5,100,Fresh)));Assert.Null(p.Choose(O(5,101,Fresh)));Assert.NotNull(p.Choose(O(5,228,Fresh)));}
 [Fact] public void InvalidProfileRejected()=>Assert.Throws<ArgumentException>(()=>new AbilityLevelUpPolicy(new(Enabled:true,Order:[3,3])));
}
public class AbilityLevelUpBindingTests
{
 [Fact] public void UpgradeBitsCountTiers()
 {
  Assert.Equal(0,AbilityLevelUpPolicy.UpgradesFromBits(0));
  Assert.Equal(0,AbilityLevelUpPolicy.UpgradesFromBits(0b0001)); // trained alone, no purchased tier
  Assert.Equal(1,AbilityLevelUpPolicy.UpgradesFromBits(0b0011));
  Assert.Equal(2,AbilityLevelUpPolicy.UpgradesFromBits(0b0111));
  Assert.Equal(3,AbilityLevelUpPolicy.UpgradesFromBits(0b1111));
  Assert.Equal(1,AbilityLevelUpPolicy.UpgradesFromBits(0b1000)); // highest native tier is bit3

 }
 [Fact] public void LockedAfterburnStopsSpendingElsewhere()=>Assert.Null(new AbilityLevelUpPolicy(new(Enabled:true)).Choose(new(1,5,
  [new(1,0,3),new(2,0,3),new(3,null,null),new(4,0,3)])));
 [Fact] public void BindingShapeAfterburnFirstFromRealAp()
 {
  var i=new AbilityLevelUpPolicy(new(Enabled:true)).Choose(new(1,1,[new(1,0,3),new(2,0,3),new(3,AbilityLevelUpPolicy.UpgradesFromBits(1),3),new(4,0,3)]));
  Assert.Equal(3,i!.Slot);Assert.Equal(1,i.Cost); // command: upgrade_ability 2
 }
}

public class AbilityLevelUpSubmissionTests
{
 [Fact] public void OnlyFourLiteralOwnPlayerUpgradeCommands()
 {
  for(int slot=1;slot<=4;slot++)Assert.Equal("upgrade_ability "+(slot-1),AbilityLevelUpCommand.ForSlot(slot));
  Assert.Null(AbilityLevelUpCommand.ForSlot(0));Assert.Null(AbilityLevelUpCommand.ForSlot(5));
  Assert.Null(AbilityLevelUpCommand.Format((AbilityUpgradeIndex)255));
 }
 [Fact] public void ActorRateAndSlotRefusalCooldownAreBounded()
 {
  var b=new AbilityLevelUpSubmissionBudget();Assert.True(b.TryReserve(3,0));Assert.False(b.TryReserve(1,1.99));Assert.True(b.TryReserve(3,2));
  b.Refused(3,2);Assert.True(b.TryReserve(1,4));Assert.False(b.TryReserve(3,11.99));Assert.True(b.TryReserve(3,12));
 }
 [Fact] public void InvalidTimeOrSlotNeverSubmitsAndRewindResets()
 {
  var b=new AbilityLevelUpSubmissionBudget();Assert.False(b.TryReserve(3,double.NaN));Assert.False(b.TryReserve(9,0));
  Assert.True(b.TryReserve(3,10));b.Refused(3,10);Assert.True(b.TryReserve(3,1));
 }
}

public class AbilityLevelUpRefusalTests
{
 [Fact] public void EveryPreSubmitRefusalHasDistinctReason()
 {
  Assert.Equal(AbilityLevelUpRefusal.ControllerUnavailable,AbilityLevelUpPreflight.Check(false,false,1,1,1,"upgrade_ability 2",true));
  Assert.Equal(AbilityLevelUpRefusal.ControllerIdentityMismatch,AbilityLevelUpPreflight.Check(true,false,1,1,1,"upgrade_ability 2",true));
  Assert.Equal(AbilityLevelUpRefusal.AbilityPointsUnknown,AbilityLevelUpPreflight.Check(true,true,null,1,1,"upgrade_ability 2",true));
  Assert.Equal(AbilityLevelUpRefusal.InsufficientAbilityPoints,AbilityLevelUpPreflight.Check(true,true,0,1,1,"upgrade_ability 2",true));
  Assert.Equal(AbilityLevelUpRefusal.SlotBitsUnknown,AbilityLevelUpPreflight.Check(true,true,1,1,null,"upgrade_ability 2",true));
  Assert.Equal(AbilityLevelUpRefusal.InvalidSlot,AbilityLevelUpPreflight.Check(true,true,1,1,1,null,true));
  Assert.Equal(AbilityLevelUpRefusal.NativeCommandUnregistered,AbilityLevelUpPreflight.Check(true,true,1,1,1,"upgrade_ability 2",false));
  Assert.Equal(AbilityLevelUpRefusal.None,AbilityLevelUpPreflight.Check(true,true,1,1,1,"upgrade_ability 2",true));
 }
}
