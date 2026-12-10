using Bot.Contracts;
using Bot.Perception;
using Bot.Utility;
using MetaBot.Model;
using Xunit;
public class MidBossTests
{
 static readonly BotSession Actor=new(new(1),new(2),new(1),new(1));
 static readonly EntityRef Boss=new(new(7),new(1),new(1));
 static readonly MessageEnvelope Envelope=new(Actor,new(new(100),new(10),default),new(116),new(1),new(1),new(6875));
 static MidBossFireObservation O()=>new(Actor,Boss,100,true,true,true,true,500,1000);
 static EndingSituation S()=>new(Envelope,true,2,new(0,0,0),1000,1000,1000,80,0,1);
 static EndingObjective B()=>new(Boss,4,EndingObjectiveKind.MidBoss,new(500,0,0),true,true,true,true,false,true,15000,true);
 [Theory][InlineData(true,false,false,false)][InlineData(false,true,false,false)][InlineData(false,false,true,false)][InlineData(false,false,false,true)]
 public void EachNativeVulnerabilityWindowWorks(bool beam,bool stun,bool asleep,bool disarm)
 {Assert.True(MidBossVulnerability.Window(beam,stun,asleep,disarm));}
 [Fact]public void IdleBlocksAndMissingIsUnknown()
 {Assert.False(MidBossVulnerability.Window(false,false,false,false));Assert.Null(MidBossVulnerability.Window(null,false,false,false));Assert.True(MidBossVulnerability.Window(true,null,null,null));}
 [Fact]public void PrimaryNeedsWindowANDOwnPitAndAllOrdinaryFacts()
 {
  Assert.True(MidBossFireRules.Assess(O()).Permit);
  foreach(var o in new[]{O() with{SeenAlive=false},O() with{Damageable=null},O() with{Damageable=false},O() with{DamageWindow=false},O() with{DamageWindow=null},O() with{OwnPit=false},O() with{OwnPit=null},O() with{Distance=null},O() with{Range=null},O() with{Distance=1201,Range=7000},O() with{Boss=Boss with{Match=new(2)}}})Assert.False(MidBossFireRules.Assess(o).Permit);
 }
 [Fact]public void LeaseUsesLiveTminusOnePatternButRejectsStaleWrongLifeAndTarget()
 {
  var lease=MidBossFireRules.Assess(O());Assert.True(MidBossFireRules.Allows(lease,Actor,Boss,100));Assert.True(MidBossFireRules.Allows(lease,Actor,Boss,101));
  Assert.False(MidBossFireRules.Allows(lease,Actor,Boss,102));Assert.False(MidBossFireRules.Allows(lease,Actor,Boss,99));
  Assert.False(MidBossFireRules.Allows(lease,Actor with{Life=new(2)},Boss,101));Assert.False(MidBossFireRules.Allows(lease,Actor,Boss with{Id=new(8)},101));
 }
 [Fact]public void ClosedWindowOrPitAllowsApproachButNeverNamesFireTarget()
 {
  foreach(var b in new[]{B() with{MidBossDamageWindow=false},B() with{MidBossDamageWindow=null},B() with{OwnPitEligible=false},B() with{OwnPitEligible=null},B() with{SeenNow=false},B() with{Damageable=false}})
  {var c=EndingPolicy.Evaluate(S(),b);Assert.True(c.Available);Assert.Equal(EndingAction.Approach,c.Action);Assert.False(c.RequestFire);Assert.False(c.Focus.HasValue);}
  var attack=EndingPolicy.Evaluate(S(),B());Assert.True(attack.RequestFire);Assert.Equal(Boss,attack.Focus.Value);
 }
 [Fact]public void DeathAndLockedEndingRemoveOptionAndDoNotGrantReward()
 {Assert.False(EndingPolicy.Evaluate(S() with{Unlocked=false},B()).Available);Assert.False(EndingPolicy.Evaluate(S(),B() with{Alive=false}).Available);}
 [Fact]public void MidBossCompetesWithRetreatDangerHealthAndSupportedBase()
 {
  float value=EndingPolicy.Evaluate(S(),B()).Score;
  Assert.True(EndingPolicy.Evaluate(S() with{ExpectedIncomingDamage=1000},B()).Score<value);
  Assert.True(EndingPolicy.Evaluate(S() with{Health=100},B()).Score<value);
  Assert.True(EndingPolicy.Evaluate(S(),B() with{Team=3,Kind=EndingObjectiveKind.Shrine}).Score>value);
 }
 [Fact]public void CurrentFocusAdmissionRequiresMidWindowAndPit()
 {
  var seen=new ObservedEntity(7,4,new(500,0,0),"NeutralUnit",Alive:true){StructureRole="mid-boss",SelfLineOfFire=true,
    Fields=PolicyFields.Seen|PolicyField.StructureIdentity|PolicyField.SelfLineOfFire|PolicyField.EndingObjective,EndingObjective=new(null,null,true,false,true,true)};
  Assert.True(EndingAttackAdmission.AllowsFocus(seen));
  Assert.False(EndingAttackAdmission.AllowsFocus(seen with{EndingObjective=new(null,null,true,false,false,true)}));
  Assert.False(EndingAttackAdmission.AllowsFocus(seen with{EndingObjective=new(null,null,true,false,true,false)}));
 }
 [Fact]public void InputPortDefaultOffAndOtherActivityAreUntouched()
 {
  var lease=MidBossFireRules.Assess(O());
  Assert.Equal(0UL,MidBossButtonAdapter.Compose(false,true,true,lease,Actor,Boss,101,true));
  Assert.Equal(0UL,MidBossButtonAdapter.Compose(true,false,true,lease,Actor,Boss,101,true));
 }
 [Fact]public void QualifiedPrimaryPassesOnlyPrimaryCombatAndDoesNotMaskMovementReload()
 {
  ulong block=MidBossButtonAdapter.Compose(true,true,true,MidBossFireRules.Assess(O()),Actor,Boss,101,true);
  Assert.Equal(0UL,block&MidBossButtonAdapter.Attack);
  Assert.Equal(MidBossButtonAdapter.Abilities|MidBossButtonAdapter.Items|MidBossButtonAdapter.Weapon1|MidBossButtonAdapter.Attack2,block);
  Assert.Equal(0UL,block&(0x2UL|0x8UL|0x10UL|0x200UL|0x400UL|0x2000UL|(1UL<<48))); // Jump,axes,Reload,Mantle untouched
 }
 [Fact]public void ClosedOrStaleOrDifferentFocusBlocksPrimary()
 {
  var lease=MidBossFireRules.Assess(O());
  foreach(ulong block in new[]{MidBossButtonAdapter.Compose(true,true,false,lease,Actor,Boss,101,true),MidBossButtonAdapter.Compose(true,true,true,lease,Actor,Boss,102,true),MidBossButtonAdapter.Compose(true,true,true,lease,Actor,Boss,101,false),MidBossButtonAdapter.Compose(true,true,true,lease with{Permit=false},Actor,Boss,101,true)})Assert.NotEqual(0UL,block&MidBossButtonAdapter.Attack);
 }
 [Fact]public void OnlyTwoConfirmedWalkersAfterSettlingOpenFlaggedMidBoss()
 {
  PhaseGateObservation O(int fallen,double time)
  {
   var e=Envelope with{Issued=new(new((long)(time*64)),new(time),default),ExpiresAfterTick=new((long)(time*64)+16)};
   Fact<T> K<T>(T v)=>new(KnowledgeState.Known,new(true,v),default,new(new(e.Issued,e.ExpiresAfterTick,e.Observation),EvidenceSource.PublicEvent,new(new(1),new(1),e.Observation)));
   return new(e,K(fallen),new(),K(new Seconds(time)),new(PhaseSafetyState.Safe,500,null,0,0,"test"),K(0),K(0),K(new Hp(1000)),K(new Hp(0)));
  }
  var p=new PhaseGatePolicy(new(true));
  Assert.False(MidBossFireRules.Open(true,p.Choose(O(0,1))));Assert.False(MidBossFireRules.Open(true,p.Choose(O(1,2))));
  Assert.False(MidBossFireRules.Open(true,p.Choose(O(2,3))));var ending=p.Choose(O(2,6));
  Assert.True(MidBossFireRules.Open(true,ending));Assert.False(MidBossFireRules.Open(false,ending));
  Assert.False(MidBossFireRules.Open(true,new(true,GamePhase.ROAMING,ulong.MaxValue,ulong.MaxValue,"bad mask",false)));
 }
}
