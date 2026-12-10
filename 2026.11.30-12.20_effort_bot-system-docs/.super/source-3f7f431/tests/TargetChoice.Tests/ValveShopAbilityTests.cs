using Bot.Utility.ValveReplica;
using Xunit;
// n8 spec 6: shop choice (log only) and the ability chooser.
public class ValveShopAbilityTests
{
 sealed class Ints(params int[] v):IValveRandom{int i;public float Float(float lo,float hi)=>lo;public int Int(int lo,int hi)=>Math.Clamp(v[i++%v.Length],lo,hi);}
 [Fact] public void StaggerIsIndexMod32Over32TimesHalf()
 {
  Assert.Equal(0f,ValveShop.Stagger(0));Assert.Equal(.25f,ValveShop.Stagger(16));Assert.Equal(.25f,ValveShop.Stagger(48));Assert.Equal(31/32f*.5f,ValveShop.Stagger(31));
  Assert.False(ValveShop.ShouldThink(10,9,1,16,true));Assert.True(ValveShop.ShouldThink(10.25,9,1,16,true));Assert.False(ValveShop.ShouldThink(99,0,1,0,false));
 }
 static ValveShopItem I(string n,int tier=2,bool dis=false,bool exc=false,bool own=false,bool blk=false,bool elig=true)=>new(n,tier,dis,exc,own,blk,elig);
 [Fact] public void MinimumTierWhenFull()
 {
  Assert.Equal(1,ValveShop.MinimumTier([1,2],9));                     // not full
  Assert.Equal(2,ValveShop.MinimumTier([1,3,2],3));                   // full: lowest 1 -> 2
  Assert.Equal(5,ValveShop.MinimumTier([4,4],2));Assert.Equal(5,ValveShop.MinimumTier([5,6],2)); // capped at 4 -> 5
  Assert.Equal(1,ValveShop.MinimumTier([],0));
 }
 [Fact] public void FilterOrderPer1341()
 {
  var items=new[]{I("a"),I("b",dis:true),I("c",exc:true),I("d",tier:1),I("e",own:true),I("f",blk:true),I("g",elig:false),I("h",tier:3)};
  Assert.Equal(["a","h"],ValveShop.Candidates(items,2).Select(i=>i.Name));
 }
 [Fact] public void ChoiceRandomThenBuyNowLoggedOnly()
 {
  var c=new[]{I("x"),I("y")};
  var yes=ValveShop.Choose(ValveShopPath.RandomUpgrades,c,1,_=>new(true,null,null,null,null),new Ints(1));
  Assert.Equal("y",yes.Item);Assert.True(yes.BuyNow);Assert.Equal("BuyNow(logged only)",yes.Reason);
  var trip=ValveShop.Choose(ValveShopPath.RandomUpgrades,c,1,_=>new(false,false,true,true,false),new Ints(0));Assert.False(trip.BuyNow);Assert.Equal("WaitForShopTrip",trip.Reason);
  var unk=ValveShop.Choose(ValveShopPath.RandomUpgrades,c,1,_=>new(false,null,false,false,false),new Ints(0));Assert.Null(unk.BuyNow);
  Assert.Equal("PathNotDecoded",ValveShop.Choose(ValveShopPath.UpgradesInOrder,c,1,_=>default,new Ints(0)).Reason);
  Assert.Equal("NoCandidates",ValveShop.Choose(ValveShopPath.RandomUpgrades,[],1,_=>default,new Ints(0)).Reason);
  Assert.True(ValveShop.BuyNow(new(false,false,true,true,true)));
  Assert.Equal(ValveShopPath.RandomUpgrades,ValveShop.PathFor(ValveDifficulty.Easy));Assert.Equal(ValveShopPath.UpgradesInOrder,ValveShop.PathFor(ValveDifficulty.Medium));
 }
 [Fact] public void PerceptionRollAndUnknownMovementData()
 {
  var d=ValveDifficulty.Hard;
  Assert.Equal(12,d.SensingTickInterval);Assert.Equal(.75f,d.VisualReactionTime);Assert.Equal(15,d.LosCheckInterval);
  Assert.Equal(2f,d.RollFrequency);Assert.Equal(.4f,d.RollChance);Assert.Equal(1.6f,d.RollChanceLowHealthScale);
  Assert.Null(d.JumpSometimes);Assert.Null(d.BonusRunSpeed);
 }
 [Fact] public void AbilityProfileDefaultsAndTimerConstant()
 {
  var d=ValveDifficulty.Medium;
  Assert.Equal(.5f,d.ProjectileRangeScale);Assert.Equal(800f,d.AbilityMinCastRange);Assert.Equal(70f,d.AbilityFriendlyLifeThreshold);Assert.Equal(.85f,d.AbilityWindowSize);
  Assert.Equal(.5f,ValveBrainData.AbilityTimerConstant);Assert.Equal(.5f,ValveBrainData.MinAbilityAimTime);
  Assert.Equal([10f,3f,1f,20f],new[]{ValveDifficulty.Easy,ValveDifficulty.Medium,ValveDifficulty.Hard,ValveDifficulty.Guided}.Select(x=>x.UseAbilityCooldown!.Value));
 }
 [Fact] public void AbilityChooserGateTimerEnemyAndRandomPick()
 {
  var a=new ValveAbilityChooser();var d=ValveDifficulty.Medium;                        // cooldown 3 (spec 7: no +0.5)
  var opts=new[]{new ValveAbilityOption(1,true,true,true),new ValveAbilityOption(2,false,true,true),new ValveAbilityOption(3,true,true,true),new ValveAbilityOption(4,true,false,true)};
  Assert.Equal("NoLiveEnemy",a.Think(10,d,false,opts,new Ints(0)).Reason);
  var c=a.Think(10,d,true,opts,new Ints(1));Assert.Equal(3,c.Slot);Assert.Equal(2,c.Candidates);Assert.Equal(3,a.Pending);
  Assert.Equal("AbilityPending",a.Think(20,d,true,opts,new Ints(0)).Reason);
  a.Clear();Assert.Equal(ValveAbilityChooser.NoPending,a.Pending);
  Assert.Equal("Cooldown",a.Think(12.9,d,true,opts,new Ints(0)).Reason);
  Assert.Equal(1,a.Think(13.0,d,true,opts,new Ints(0)).Slot);                           // exactly 3 s
  Assert.True(ValveAbilityChooser.TimerReady(1,0,1));Assert.False(ValveAbilityChooser.TimerReady(.99,0,1));Assert.Equal(0f,ValveAbilityChooser.TimerExtraSeconds);
  var b=new ValveAbilityChooser();Assert.Equal("NoCandidates",b.Think(0,d,true,[new ValveAbilityOption(1,false,false,false)],new Ints(0)).Reason);
  Assert.Equal("Cooldown",b.Think(1,d,true,opts,new Ints(0)).Reason);                  // an empty think still starts the timer
 }
}
