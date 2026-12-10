using EntityKind=Bot.Contracts.EntityKind;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using Bot.Contracts;
using Bot.Utility;
using Bot.Perception;
using Xunit;
public class SustainedPressureTests
{
 static MessageEnvelope E(uint life=1)=>new(new(new(1),new(1),new(1),new(life)),new(new(64),new(1),default),new(80),new(1),new(1),new(6875));
 static Fact<T> K<T>(T v)=>new(KnowledgeState.Known,new(true,v),default,new(new(E().Issued,E().ExpiresAfterTick,E().Observation),EvidenceSource.SharedAssessment,new(new(1),new(1),new(1))));
 static EntityRef Id(ulong id)=>new(new(id),new(1),new(1));
 static SustainedPressureTarget T(ulong id=1,float distance=100)=>new(Id(id),K(true),K(true),K(new WorldPoint(0,0,0)),K(true),K(new Units(distance)));
 static SustainedPressureObservation O(params SustainedPressureTarget[] ts)=>new(E(),K(false),K(false),default,new(ts));
 [Fact] public void RealSevenThousandWeaponRangeDoesNotPushTacticalStandOutsideObserverWindow()
 {
  float range=SustainedFireGeometry.WorkingRange(7000,true);Assert.Equal(1200,range);
  var point=SustainedFireGeometry.Stand(new(1800,0,0),new(0,0,0),range)!.Value;Assert.Equal(960,point.X);Assert.True(point.X<2500);
  Assert.Equal(point,SustainedFireGeometry.Stand(point,new(0,0,0),range)!.Value);
  Assert.Equal(7000,SustainedFireGeometry.WorkingRange(7000,false));Assert.Equal(900,SustainedFireGeometry.WorkingRange(900,true));
  Assert.True(float.IsNaN(SustainedFireGeometry.WorkingRange(float.NaN,true)));
 }
 [Fact] public void OffIsNeutral()=>Assert.False(SustainedPressurePolicy.Choose(false,O(T())).Commit);
 [Fact] public void CurrentTankSustainsEvenWithoutOrdinaryPositiveTrade()=>Assert.True(SustainedPressurePolicy.Choose(true,O(T())).Commit);
 [Theory][InlineData(true,false)][InlineData(false,true)]
 public void EmergencyOverridesCommit(bool hot,bool slam)=>Assert.False(SustainedPressurePolicy.Choose(true,O(T()) with{HotStove=K(hot),WalkerSlam=K(slam)}).Commit);
 [Fact] public void UnknownSafetyRefuses()=>Assert.False(SustainedPressurePolicy.Choose(true,O(T()) with{HotStove=K(false) with{State=KnowledgeState.Unknown}}).Commit);
 [Fact] public void LostTankDeathUnusableStandAndStaleFactsRevoke()
 {
  foreach(var t in new[]{T() with{FriendlyWaveTanking=K(false)},T() with{EnemyAlive=K(false)},T() with{StandUsable=K(false)},
   T() with{FriendlyWaveTanking=K(true) with{State=KnowledgeState.Unknown}},T() with{EffectiveStand=K(new WorldPoint(float.NaN,0,0))},
   T() with{EnemyAlive=K(true) with{Evidence=K(true).Evidence with{Validity=K(true).Evidence.Validity with{ExpiresAfterTick=new(63)}}}}})
   Assert.False(SustainedPressurePolicy.Choose(true,O(t)).Commit);
 }
 [Fact] public void CurrentTargetWinsOverCloserAlternativesButNotDeadOrLostTank()
 {
  var o=O(T(1,500),T(2,100)) with{CurrentTarget=new(true,Id(1))};
  Assert.Equal(Id(1),SustainedPressurePolicy.Choose(true,o).Target.Value);
  Assert.Equal(Id(2),SustainedPressurePolicy.Choose(true,o with{Targets=new([T(1) with{FriendlyWaveTanking=K(false)},T(2)])}).Target.Value);
 }
 [Fact] public void FarAndNearPointsConvergeAtEffectiveRangeAndInRangeHolds()
 {
  var target=new WorldPoint(0,0,0);
  Assert.Equal(new WorldPoint(800,0,0),SustainedFireGeometry.Stand(new(2000,0,0),target,1000)!.Value);
  Assert.Equal(new WorldPoint(800,0,0),SustainedFireGeometry.Stand(new(100,0,0),target,1000)!.Value);
  Assert.Equal(new WorldPoint(750,0,0),SustainedFireGeometry.Stand(new(750,0,0),target,1000)!.Value);
  Assert.Null(SustainedFireGeometry.Stand(new(0,0,0),target,1000));Assert.Null(SustainedFireGeometry.Stand(new(100,0,900),target,1000));
 }
 [Fact] public void NearbyAlliesIncreasePressureAndRallyNeedsRoamingAndDamagedTower()
 {
  var alone=SustainedPressurePolicy.Choose(true,O(T()));var group=SustainedPressurePolicy.Choose(true,O(T() with{NearbyAlliedHeroes=K(3)}));
  Assert.Equal(alone.Score+12,group.Score);Assert.Equal(12,SustainedPressurePolicy.NearbyAllyBonus(100));
  Assert.True(SustainedPressurePolicy.CanRally(true,1,.5f));Assert.False(SustainedPressurePolicy.CanRally(false,4,.5f));
  Assert.False(SustainedPressurePolicy.CanRally(true,0,.5f));Assert.False(SustainedPressurePolicy.CanRally(true,4,null));Assert.False(SustainedPressurePolicy.CanRally(true,4,1));
 }
 [Fact] public void GroupedStructureCanOutscoreCloserSoloTargetWhenNotCommitted()
 {
  var choice=SustainedPressurePolicy.Choose(true,O(T(1,100),T(2,1000) with{NearbyAlliedHeroes=K(3)}));Assert.Equal(Id(2),choice.Target.Value);
 }
 [Fact] public void SharedPortKeepsFiringWhileHoldingThenRevokesLostTarget()
 {
  var stand=PositionEstimate.From(new(750,0,0),SourceId.Admission);
  var point=new PositionChoice(true,91,stand,Estimate.From(30,SourceId.Utility),false,EstimateStatus.Known,HoldOnly:true);
  var scene=new LeashScene(){Actor=1,Tick=64,Alive=true,Self=stand,PhasePlan=new(PhaseOption.TankSupportedTower,ActivityKind.PressureStructure,point,9,true,30,"test")};
  scene.SetTargets([new(9,LeashTargetClass.Tower,PositionEstimate.From(new(0,0,0),SourceId.Admission),default,64,true,default,true)]);
  var port=new LeashExecutionPort(scene,[]);
  port.Tick(ActivityKind.PressureStructure,new(1,64,1,1,new(ActivityKind.PressureStructure,9,0),Channel.Move|Channel.Look|Channel.Fire));
  Assert.True(port.Command.FireRequested);Assert.False(port.Command.MoveRequested);Assert.Equal(9u,port.Command.Target);
  scene.Tick=65;scene.SetTargets([]);
  port.Tick(ActivityKind.PressureStructure,new(1,65,1.01f,1,new(ActivityKind.PressureStructure,9,0),Channel.Move|Channel.Look|Channel.Fire));
  Assert.False(port.Command.FireRequested);Assert.Equal(0u,port.Command.Target);
 }
 static AbilityOpportunityObservation A(EntityKind kind=EntityKind.Hero)=>new(E(),new(1),Id(1),K(kind),K(true),K(true),K(true));
 [Theory][InlineData(EntityKind.Hero)][InlineData(EntityKind.Guardian)][InlineData(EntityKind.Walker)][InlineData(EntityKind.OtherStructure)]
 public void UtilityOffersCastOnCurrentInRangeHeroOrStructure(EntityKind kind)=>Assert.Equal(AbilityUseDisposition.Request,AbilityOpportunityPolicy.Choose(true,A(kind)).Disposition);
 [Fact] public void AbilityOffUnknownOutOfRangeOrRetreatRefuses()
 {
  Assert.Equal(AbilityUseDisposition.None,AbilityOpportunityPolicy.Choose(false,A()).Disposition);
  foreach(var o in new[]{A(EntityKind.Trooper),A() with{InRange=K(false)},A() with{CombatAllowed=K(false)},A() with{AdmittedAliveEnemy=K(true) with{State=KnowledgeState.Unknown}}})
   Assert.Equal(AbilityUseDisposition.None,AbilityOpportunityPolicy.Choose(true,o).Disposition);
 }
}
public class TowerDamageRangeTests
{
 static float D(Bot.Contracts.WorldPoint a,Bot.Contracts.WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y)+(a.Z-b.Z)*(a.Z-b.Z));
 // n8 20:37, run 99: working range 1,200 gave a 780-1,080 band (target 960); the Guardian zeroes player damage beyond 944.9 u, the Walker beyond 866.1 u.
 [Theory][InlineData("guardian",944.882f)][InlineData("walker",866.142f)]
 public void CappedStandIsInsideTheNativeDamageRange(string role,float native)
 {
  float range=Bot.Perception.SustainedFireGeometry.CappedRange(1200,role);
  Assert.True(range*.9f<=Bot.Perception.SustainedFireGeometry.DamageCap(role)+.01f);Assert.True(Bot.Perception.SustainedFireGeometry.DamageCap(role)<native);
  var target=new Bot.Contracts.WorldPoint(0,0,0);
  foreach(var own in new[]{new Bot.Contracts.WorldPoint(1400,0,0),new Bot.Contracts.WorldPoint(960,0,0),new Bot.Contracts.WorldPoint(300,0,0)})
  {var s=Bot.Perception.SustainedFireGeometry.Stand(own,target,range);Assert.NotNull(s);Assert.True(D(s!.Value,target)<native,$"{role} {own.X} -> {D(s.Value,target)}");}
 }
 [Fact] public void OldUncappedBandReachedPastTheGuardianLimit()
 {var s=Bot.Perception.SustainedFireGeometry.Stand(new(1400,0,0),new(0,0,0),1200);Assert.True(D(s!.Value,new(0,0,0))>944.882f);}
 [Fact] public void OtherStructuresAreNotCapped()=>Assert.Equal(1200,Bot.Perception.SustainedFireGeometry.CappedRange(1200,"barrack"));
 [Theory][InlineData("guardian",80,100,true)][InlineData("guardian",79,100,false)][InlineData("walker",0,100,true)][InlineData(null,0,100,true)][InlineData("guardian",float.NaN,100,false)]
 public void GuardianTooLowGate(string? role,float standZ,float targetZ,bool expected)=>Assert.Equal(expected,Bot.Perception.SustainedFireGeometry.HeightAllowed(role,standZ,targetZ));
}
public class TowerFireAdmissionTests
{
 [Theory][InlineData("guardian",920,0,true)][InlineData("guardian",930,0,false)][InlineData("guardian",500,-30,false)][InlineData("walker",840,0,true)][InlineData("walker",850,0,false)][InlineData("barrack",5000,0,true)]
 public void FireOnlyWhereTheNativeGateLetsDamageLand(string role,float x,float z,bool expected)
  =>Assert.Equal(expected,Bot.Perception.SustainedFireGeometry.FireAdmitted(role,new(x,0,z),new(0,0,0)));
}
