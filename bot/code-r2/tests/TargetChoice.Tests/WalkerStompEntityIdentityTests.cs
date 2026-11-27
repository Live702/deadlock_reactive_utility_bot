using MetaBot.Model;
using Xunit;
public class WalkerStompEntityIdentityTests
{
 static DamageParty Empty()=>new(null,null,null,null);
 static OwnedDamageSnapshot Recorded()=>new(new(1902708430,"npc_boss_tier2","CNPC_Boss_Tier2",null,true),
  new(336249585,"citadel_ability_tier2boss_stomp","CCitadel_Ability_Tier2Boss_Stomp",null),
  new(1902708430,"npc_boss_tier2","CNPC_Boss_Tier2",null,true),Empty(),2908,804,804,804.65f,1145645466,2,2,true);
 [Fact]public void Run73ActualAppliedStompWithNullAbilityNameIsRecoveredOnlyWhenFlagOn()
 {var d=Recorded();Assert.Equal(WalkerDamageClassification.UnknownWalkerDamage,WalkerDamageEvidence.Classify(d));
  Assert.Equal(WalkerDamageClassification.ExactStompAbility,WalkerDamageEvidence.Classify(d,true));Assert.True(WalkerDamageEvidence.Applied(d));Assert.Equal("Info.Ability.Designer",WalkerDamageEvidence.StompIdentitySource(d,true));}
 [Fact]public void ExactPrimarySchemaAloneAlsoIdentifiesStomp()
 {var d=Recorded() with{Ability=Recorded().Ability with{Designer=null}};Assert.Equal(WalkerDamageClassification.ExactStompAbility,WalkerDamageEvidence.Classify(d,true));Assert.Equal("Info.Ability.Schema",WalkerDamageEvidence.StompIdentitySource(d,true));}
 [Theory][InlineData("CITADEL_ABILITY_TIER2BOSS_STOMP","CCITADEL_ABILITY_TIER2BOSS_STOMP")][InlineData("citadel_ability_tier2boss_stomp_extra","CCitadel_Ability_Tier2Boss_StompExtra")]
 public void IdentityIsExactOrdinalNoSubstringOrCaseFallback(string designer,string schema)
 {var d=Recorded() with{Ability=Recorded().Ability with{Designer=designer,Schema=schema}};Assert.Equal(WalkerDamageClassification.UnknownWalkerDamage,WalkerDamageEvidence.Classify(d,true));}
 [Fact]public void SecondaryInflictorOriginatorOrAttackerNeverRescuesMissingPrimary()
 {var d=Recorded();var secondary=d.Ability;d=d with{Ability=Empty(),Inflictor=secondary,Originator=secondary,InfoAttacker=secondary};Assert.NotEqual(WalkerDamageClassification.ExactStompAbility,WalkerDamageEvidence.Classify(d,true));}
 [Fact]public void MissingInfoCannotPromoteCopiedEntityStrings()
 {var d=Recorded() with{InfoCaptured=false};Assert.NotEqual(WalkerDamageClassification.ExactStompAbility,WalkerDamageEvidence.Classify(d,true));}
 [Fact]public void ConflictingExplicitAbilityNameIsNotSilentlyOverridden()
 {var d=Recorded() with{Ability=Recorded().Ability with{AbilityName="citadel_ability_tier2boss_laser"}};Assert.NotEqual(WalkerDamageClassification.ExactStompAbility,WalkerDamageEvidence.Classify(d,true));}
 [Fact]public void ZeroDamageIdentityDoesNotInventAppliedHit()
 {var d=Recorded() with{HealthLost=0,DamageDealt=0};Assert.Equal(WalkerDamageClassification.ExactStompAbility,WalkerDamageEvidence.Classify(d,true));Assert.False(WalkerDamageEvidence.Applied(d));}
}
