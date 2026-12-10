using System.Numerics;
using Bot.Contracts;
using Bot.Utility;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using Xunit;
public class VisibleCampAttackTests
{
 static ObservedEntity M(uint h=9,float now=120)=>new(h,4,new(100,0,0),"NeutralUnit",AttackKind.Gun,true)
 {Fields=PolicyFields.Seen|PolicyField.SelfLineOfFire,Observer=1,SelfLineOfFire=true,EvidenceAt=now,VisibleHealth=100};
 static RoamingCandidate C()=>new(1,RoamingOptionKind.SideCamp,new(0,0,0),9,4,true,true,0,1,100,false){VisibleCampMemberAttack=true};
 static RoamingObservation O()=>new(true,false,120,760,760,[]);
 [Fact] public void VisibleMemberAttackOnlyStartsAtCampAndInvalidGeometryRefuses()
 {
  Assert.True(Bot.Perception.PublicCampApproach.Arrived(new(1000,0,0),new(0,0,0)));
  Assert.False(Bot.Perception.PublicCampApproach.Arrived(new(1001,0,0),new(0,0,0)));
  Assert.False(Bot.Perception.PublicCampApproach.Arrived(new(float.NaN,0,0),new(0,0,0)));
 }
 [Fact] public void OneVisibleMemberIsEnoughWithoutOtherTwoRosterSlots()
 {
  Assert.True(VisibleCampMemberFacts.Current(M(),1,120));
  var decision=CampPolicy.Assess(O(),C());Assert.True(decision.Eligible);Assert.Contains("VisibleCampMemberAttack",decision.Reason);
  Assert.False(CampPolicy.Assess(O(),C() with{VisibleCampMemberAttack=false}).Eligible);
 }
 [Fact] public void MemberOnEachConsecutiveFrameCanBeAttackedWithoutSameFrameRoster()
 {
  for(int i=0;i<3;i++)
  {
   float time=120+i/64f;var m=M((uint)(9+i),time);
   Assert.True(VisibleCampMemberFacts.Current(m,1,time));Assert.False(VisibleCampMemberFacts.Current(m,1,time+1/64f));
   Assert.True(CampPolicy.Assess(O() with{MatchElapsed=time},C() with{Target=m.Handle}).Eligible);
  }
 }
 [Fact] public void StaleSharedDeadHiddenUnknownHpAndNonGunMemberCannotAuthorizeAttack()
 {
  foreach(var m in new[]{M() with{EvidenceAt=119.99f},M() with{Observer=2},M() with{Alive=false},M() with{SelfLineOfFire=false},
   M() with{VisibleHealth=null},M() with{VisibleHealth=0},M() with{NativeAttack=AttackKind.LightMelee},M() with{Fields=PolicyFields.TeamKnown}})
   Assert.False(VisibleCampMemberFacts.Current(m,1,120));
 }
 [Fact] public void SafetyAndCurrentHealthStillGateVisibleMemberAttack()
 {
  foreach(var c in new[]{C() with{Target=0},C() with{CampApproach=true},C() with{EncounterDamageUpper=null},C() with{EncounterDamageUpper=760},C() with{Safe=false}})
   Assert.False(CampPolicy.Assess(O(),c).Eligible);
  Assert.False(CampPolicy.Assess(O() with{OwnHealth=50},C()).Eligible);
 }
 [Fact] public void CurrentVisibleMemberReachesSharedAimFirePortOnlyAfterCampWins()
 {
  var p=PositionEstimate.From(new Vector3(100,0,0),SourceId.Admission);
  var scene=new LeashScene(){Actor=1,Tick=64,Alive=true,Self=PositionEstimate.From(Vector3.Zero,SourceId.OwnNative)};
  LeashTarget[] members=[new(9,LeashTargetClass.Objective,p,default,64,true,default,true)];
  CampTargetDelivery.Apply(false,scene,members);Assert.Empty(scene.Targets.ToArray());
  CampTargetDelivery.Apply(true,scene,members);
  scene.PhasePlan=new(PhaseOption.SideCamp,ActivityKind.FarmCamp,new(true,1,p,Estimate.From(10,SourceId.Utility),false,EstimateStatus.Known),9,true,10,"VisibleCampMemberAttack");
  var port=new LeashExecutionPort(scene,[]);port.Tick(ActivityKind.FarmCamp,new(1,64,1,1,new(ActivityKind.FarmCamp,9,1),Channel.Move|Channel.Look|Channel.Fire));
  Assert.Equal(9u,port.Command.Target);Assert.True(port.Command.FireRequested);
  scene.Tick=65;scene.SetTargets([]);port.Tick(ActivityKind.FarmCamp,new(1,65,2,1,new(ActivityKind.FarmCamp,9,1),Channel.Move|Channel.Look|Channel.Fire));Assert.False(port.Command.FireRequested);
 }
 static NativeCampClearJoin Join()=>new(1,1,2,2,0,0,120,125,true,true);
 [Fact] public void NativeClearRequiresExactOwnTripLifeCampKillerAndDeduplicates()
 {
  Assert.True(NativeCampClearWitness.Accept(Join()));
  foreach(var c in new[]{Join() with{Actor=0},Join() with{Activator=3},Join() with{TripLife=1},Join() with{OutputCamp=1},Join() with{At=119},
   Join() with{ActiveTrip=false},Join() with{OwnMemberEngagement=false},Join() with{AlreadyCleared=true}})Assert.False(NativeCampClearWitness.Accept(c));
 }
 [Fact] public void EmptyInspectionAndMemberDeathAreNotNativeClearWitnesses()
 {
  var actor=new BotSession(new(1),new(1),new(1),new(2));var state=new CampTripState();state.SelectedApproach(actor,0,120);
  state.Selected(actor,0,121);Assert.Equal(CampTripPhase.Farming,state.Read(new(actor,122,false,false,false,true,null)).Phase);
  Assert.Equal(CampTripPhase.Returning,state.Read(new(actor,123,true,false,false,true,null)).Phase);
 }
}
public class CampInspectionBackoffTests
{
 static BotSession A(uint life=1)=>new(new(1),new(1),new(1),new(life));
 [Fact] public void TwoUnknownInspectionsAtSameCampBackOffFor120Seconds()
 {
  var s=new CampInspectionBackoff();s.UnknownInspection(A(),0,120);Assert.True(s.CanVisit(A(),0,121));
  s.UnknownInspection(A(),0,140);Assert.False(s.CanVisit(A(),0,259.99));Assert.True(s.CanVisit(A(),0,260));Assert.True(s.CanVisit(A(),1,150));
 }
 [Fact] public void DifferentCampOrSuccessfulMemberEngagementBreaksConsecutiveUnknowns()
 {
  var s=new CampInspectionBackoff();s.UnknownInspection(A(),0,120);s.UnknownInspection(A(),1,130);s.UnknownInspection(A(),0,140);Assert.True(s.CanVisit(A(),0,141));
  s.MemberEngagement(A(),0,142);s.UnknownInspection(A(),0,150);Assert.True(s.CanVisit(A(),0,151));
 }
 [Fact] public void LifeChangeAndClockRewindResetBackoff()
 {
  var s=new CampInspectionBackoff();s.UnknownInspection(A(),0,120);s.UnknownInspection(A(),0,140);Assert.False(s.CanVisit(A(),0,150));Assert.True(s.CanVisit(A(2),0,151));
  s.UnknownInspection(A(2),0,160);s.UnknownInspection(A(2),0,170);Assert.True(s.CanVisit(A(2),0,100));
 }
}
