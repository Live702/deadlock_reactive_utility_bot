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
 [Fact] public void CandidateFilterOrderAndDedupe()
 {
  var items=new[]{new ValveShopItem("a",1,false,false,true),new ValveShopItem("b",2,true,false,true),new ValveShopItem("c",2,false,true,true),
   new ValveShopItem("d",0,false,false,true),new ValveShopItem("a",3,false,false,true),new ValveShopItem("e",2,false,false,false),new ValveShopItem("f",2,false,false,true)};
  Assert.Equal(["a","f"],ValveShop.Candidates(items,1).Select(i=>i.Name));
 }
 [Fact] public void ChoiceRandomPathOnlyAndNeverBuys()
 {
  var c=new[]{new ValveShopItem("x",1,false,false,true),new ValveShopItem("y",1,false,false,true)};
  Assert.Equal("y",ValveShop.Choose(ValveShopPath.RandomUpgrades,c,new Ints(1)).Item);
  var inOrder=ValveShop.Choose(ValveShopPath.UpgradesInOrder,c,new Ints(0));Assert.Null(inOrder.Item);Assert.Equal("PathNotDecoded",inOrder.Reason);
  Assert.Equal("NoCandidates",ValveShop.Choose(ValveShopPath.RandomUpgrades,[],new Ints(0)).Reason);
  Assert.Equal(ValveShopPath.RandomUpgrades,ValveShop.PathFor(ValveDifficulty.Easy));Assert.Equal(ValveShopPath.UpgradesInOrder,ValveShop.PathFor(ValveDifficulty.Medium));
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
