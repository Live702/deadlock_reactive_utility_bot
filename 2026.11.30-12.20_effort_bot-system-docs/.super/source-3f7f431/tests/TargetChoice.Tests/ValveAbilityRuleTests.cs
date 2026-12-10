using Bot.Utility.ValveReplica;
using Xunit;
// n8 spec 7: the generic data-driven ability rule and the Infernus kit.
public class ValveAbilityRuleTests
{
 sealed class Ints(params int[] v):IValveRandom{int i;public float Float(float lo,float hi)=>lo;public int Int(int lo,int hi)=>Math.Clamp(v[i++%v.Length],lo,hi);}
 static readonly ValveDifficulty D=ValveDifficulty.Medium;
 static ValveAbilityState Ready(float? cast=null,float? proj=null,float? other=null)=>new(0,true,cast,proj,other);
 static ValveAbilityContext Ctx(float dist,bool player=true,float hp=100,bool training=false)=>new(training,player,dist,hp,true);
 static ValveAbilityData A(int slot=0,int flags=0,int type=0,bool friendly=false,bool prevent=false,bool preventTraining=false)=>new(slot,"x",prevent,preventTraining,flags,type,friendly);
 [Fact] public void RuleOrderBlocks()
 {
  Assert.Equal(ValveAbilityVerdict.PreventBotUsage,ValveAbilityRule.Evaluate(A(prevent:true),Ready(),Ctx(0),D));
  Assert.Equal(ValveAbilityVerdict.Active,ValveAbilityRule.Evaluate(A(),new(1,true,null,null,null),Ctx(0),D));
  Assert.Equal(ValveAbilityVerdict.Unknown,ValveAbilityRule.Evaluate(A(),new(null,true,null,null,null),Ctx(0),D));
  Assert.Equal(ValveAbilityVerdict.PreventTrainingBotUsage,ValveAbilityRule.Evaluate(A(preventTraining:true),Ready(),Ctx(0,training:true),D));
  Assert.Equal(ValveAbilityVerdict.Candidate,ValveAbilityRule.Evaluate(A(preventTraining:true),Ready(),Ctx(0),D));
  Assert.Equal(ValveAbilityVerdict.NotCastable,ValveAbilityRule.Evaluate(A(),new(0,false,null,null,null),Ctx(0),D));
  Assert.Equal(ValveAbilityVerdict.Unknown,ValveAbilityRule.Evaluate(A(),new(0,null,null,null,null),Ctx(0),D));
  Assert.Equal(ValveAbilityVerdict.UltimateNeedsPlayer,ValveAbilityRule.Evaluate(A(slot:3),Ready(),Ctx(0,player:false),D));
  Assert.Equal(ValveAbilityVerdict.Flag100NeedsPlayer,ValveAbilityRule.Evaluate(A(flags:0x100),Ready(),Ctx(0,player:false),D));
 }
 [Fact] public void EffectiveRangeLadderForNonUnitAbilities()
 {
  Assert.Equal(1000f,ValveAbilityRule.EffectiveRange(A(),Ready(cast:1000,proj:5000),D,100,out _));        // cast range first
  Assert.Equal(2500f,ValveAbilityRule.EffectiveRange(A(),Ready(cast:0,proj:5000),D,100,out _));           // 0.5 x projectile
  Assert.Equal(300f,ValveAbilityRule.EffectiveRange(A(),Ready(other:600),D,100,out _));                    // 0.5 x the other +0xd8
  Assert.Equal(800f,ValveAbilityRule.EffectiveRange(A(),Ready(),D,100,out _));                             // ability_min_cast_range
 }
 [Fact] public void UnitTargetFriendlyAndAuraRules()
 {
  Assert.Equal(700f,ValveAbilityRule.EffectiveRange(A(flags:1,type:4),Ready(cast:700),D,100,out _));
  Assert.Equal(800f,ValveAbilityRule.EffectiveRange(A(flags:1,type:5),Ready(),D,100,out _));
  Assert.Null(ValveAbilityRule.EffectiveRange(A(flags:1,type:2),Ready(cast:700),D,100,out _));            // no range rule
  Assert.Equal(ValveAbilityVerdict.NoRange,ValveAbilityRule.Evaluate(A(flags:1,type:2),Ready(),Ctx(0),D));
  Assert.Equal(ValveAbilityVerdict.Candidate,ValveAbilityRule.Evaluate(A(flags:1,type:9),Ready(),Ctx(99999),D)); // T 9 passes the window anyway
  Assert.Equal(ValveAbilityVerdict.FriendlyHealthAbove,ValveAbilityRule.Evaluate(A(friendly:true),Ready(),Ctx(0,hp:71),D));
  Assert.Equal(800f,ValveAbilityRule.EffectiveRange(A(friendly:true),Ready(),D,70,out var blocked));Assert.False(blocked); // 70 is not > 70
 }
 [Fact] public void WindowIsStrictRTimes085()
 {
  Assert.Equal(ValveAbilityVerdict.Candidate,ValveAbilityRule.Evaluate(A(),Ready(),Ctx(679.9f),D));       // 800 x 0.85 = 680
  Assert.Equal(ValveAbilityVerdict.OutOfWindow,ValveAbilityRule.Evaluate(A(),Ready(),Ctx(680),D));
  Assert.Equal(800f,D.AbilityMinCastRangeFriendly);
 }
 [Fact] public void EnemyGateFailsClosed()
 {
  Assert.True(ValveAbilityRule.EnemyGate(true,true));Assert.False(ValveAbilityRule.EnemyGate(true,null));Assert.False(ValveAbilityRule.EnemyGate(false,true));
 }
 [Fact] public void InfernusKitUnderTheRule()
 {
  Assert.True(ValveInfernusKit.FlameDash.PreventBotUsage);                                                 // never used by Valve's bots
  Assert.Equal(3,ValveInfernusKit.FireBomb.Slot);
  var kit=new[]{(ValveInfernusKit.Incendiary,Ready()),(ValveInfernusKit.FlameDash,Ready()),(ValveInfernusKit.Afterburn,new ValveAbilityState(0,false,null,null,null)),(ValveInfernusKit.FireBomb,Ready())};
  var vsTrooper=kit.Select(k=>ValveAbilityRule.Evaluate(k.Item1,k.Item2,Ctx(500,player:false),D)).ToArray();
  Assert.Equal([ValveAbilityVerdict.Candidate,ValveAbilityVerdict.PreventBotUsage,ValveAbilityVerdict.NotCastable,ValveAbilityVerdict.UltimateNeedsPlayer],vsTrooper);
  var c=new ValveAbilityChooser();
  var pick=c.ThinkKit(10,D,true,Ctx(500),kit,new Ints(1));                                                 // vs a player at 500: Incendiary and Fire Bomb
  Assert.Equal(3,pick.Slot);Assert.Equal(2,pick.Candidates);
  var d2=new ValveAbilityChooser();Assert.Equal("NoLiveEnemy",d2.ThinkKit(10,D,true,Ctx(500) with{EnemyPassesPawnCheck=null},kit,new Ints(0)).Reason);
 }
}
