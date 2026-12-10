using MetaBot.Model;
using Xunit;
public class WalkerDamageEvidenceTests
{
 static DamageParty Empty()=>new(null,null,null,null);
 static OwnedDamageSnapshot D(string? ability=null,string? inflictorAbility=null,bool walker=true,bool captured=true,int hp=100,int dealt=100)=>new(
  new(9,"npc_boss_tier2","CNPC_Boss_Tier2",null,walker),new(10,null,null,ability),new(11,null,null,inflictorAbility),Empty(),1000,hp,dealt,120,0,0,0,captured);
 [Fact] public void ExactNativeStompAbilityIdentifiesAppliedStomp()
 {
  var d=D(WalkerDamageEvidence.StompAbility);Assert.Equal(WalkerDamageClassification.ExactStompAbility,WalkerDamageEvidence.Classify(d));Assert.True(WalkerDamageEvidence.Applied(d));
 }
 [Fact] public void ConflictingNamedAbilityAndStompInflictorRemainsUnknown()
  =>Assert.Equal(WalkerDamageClassification.UnknownWalkerDamage,WalkerDamageEvidence.Classify(D("citadel_ability_tier2boss_laser",WalkerDamageEvidence.StompAbility)));
 [Fact] public void InfoAttackerWalkerAlsoPreservesUnknownIdentity()
 {var d=D(walker:false) with{InfoAttacker=new(9,"npc_boss_tier2","CNPC_Boss_Tier2",null,true)};Assert.Equal(WalkerDamageClassification.UnknownWalkerDamage,WalkerDamageEvidence.Classify(d));}
 [Fact] public void InflictorNameDoesNotReplaceMissingInfoAbility()
  =>Assert.Equal(WalkerDamageClassification.UnknownWalkerDamage,WalkerDamageEvidence.Classify(D(inflictorAbility:WalkerDamageEvidence.StompAbility)));
 [Theory][InlineData("citadel_ability_tier2boss_laser")][InlineData("citadel_ability_tier2boss_barrage")][InlineData("citadel_ability_tier2boss_melee")]
 public void DifferentNamedWalkerAbilityIsNotSlam(string name)
  =>Assert.Equal(WalkerDamageClassification.OtherNamedWalkerAbility,WalkerDamageEvidence.Classify(D(name)));
 [Theory][InlineData(null)][InlineData("")]
 public void WalkerWithoutNamedAbilityStaysUnknownRegardlessOfDamageAmount(string? name)
 {
  foreach(int amount in new[]{12,16,100,300})Assert.Equal(WalkerDamageClassification.UnknownWalkerDamage,WalkerDamageEvidence.Classify(D(name,hp:amount,dealt:amount)));
 }
 [Fact] public void BroadAbilityDamageTypeDoesNotIdentifyStomp()
  =>Assert.Equal(WalkerDamageClassification.UnknownWalkerDamage,WalkerDamageEvidence.Classify(D() with{CitadelDamageType=2}));
 [Fact] public void MissingInfoCannotPromoteEvenStompLookingStringsToProof()
  =>Assert.Equal(WalkerDamageClassification.UnknownWalkerDamage,WalkerDamageEvidence.Classify(D(WalkerDamageEvidence.StompAbility,captured:false)));
 [Theory][InlineData("CITADEL_ABILITY_TIER2BOSS_STOMP")][InlineData("citadel_ability_tier2boss_stomp_extra")]
 public void NoCaseOrSubstringInference(string name)
  =>Assert.NotEqual(WalkerDamageClassification.ExactStompAbility,WalkerDamageEvidence.Classify(D(name)));
 [Fact] public void PositiveAppliedDamageWithZeroHpLossStillCountsAsAnAppliedHit()
 {
  var d=D(WalkerDamageEvidence.StompAbility,hp:0,dealt:100);Assert.True(WalkerDamageEvidence.Applied(d));Assert.Equal(WalkerDamageClassification.ExactStompAbility,WalkerDamageEvidence.Classify(d));
 }
 [Fact] public void PostMortemEventDoesNotCountAsAnAppliedHitOnALiveBot()
  =>Assert.False(WalkerDamageEvidence.Applied(D(WalkerDamageEvidence.StompAbility) with{HealthBefore=0}));
 [Fact] public void ZeroDamageEventDoesNotBecomeAnAppliedHit()
 {var d=D(WalkerDamageEvidence.StompAbility,hp:0,dealt:0);Assert.False(WalkerDamageEvidence.Applied(d));Assert.Equal(WalkerDamageClassification.ExactStompAbility,WalkerDamageEvidence.Classify(d));}
 [Fact] public void NonWalkerUnidentifiedDamageIsNotRelabelledAsWalker()
  =>Assert.Equal(WalkerDamageClassification.NotWalker,WalkerDamageEvidence.Classify(D(walker:false)));
 [Fact] public void OriginatorWalkerCanKeepUnidentifiedDamageExplicitlyUnknown()
 {var d=D(walker:false) with{Originator=new(9,"npc_boss_tier2","CNPC_Boss_Tier2",null,true)};Assert.Equal(WalkerDamageClassification.UnknownWalkerDamage,WalkerDamageEvidence.Classify(d));}
 [Fact] public void DetachedReceiptSerializesWithoutNativeObjectsOrBorrowedPointers()
 {
  var d=D(WalkerDamageEvidence.StompAbility) with{PreModifiedDamage=null};
  var json=System.Text.Json.JsonSerializer.Serialize(d);Assert.Contains(WalkerDamageEvidence.StompAbility,json);Assert.DoesNotContain("EventData",json);Assert.DoesNotContain("IntPtr",json);
 }
}
