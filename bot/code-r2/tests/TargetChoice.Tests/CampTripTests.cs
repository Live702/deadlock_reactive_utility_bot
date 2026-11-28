using Bot.Contracts;
using Bot.Utility;
using Xunit;
public class CampTripTests
{
 static BotSession A(uint life=1)=>new(new(1),new(1),new(1),new(life));
 static CampTripObservation O(double now,bool clear=false,bool wave=false,bool emergency=false,bool fresh=true,float? distance=1000,uint life=1)=>new(A(life),now,clear,wave,emergency,fresh,distance);
 static RoamingCandidate C(RoamingOptionKind kind=RoamingOptionKind.SideCamp)=>new(1,kind,new(0,0,0),9,1,true,true,2,1,100,true);
 static RoamingObservation F(double now=120,bool roaming=false)=>new(true,roaming,now,1000,1000,[]);
 [Fact] public void VisibleNeutralDoesNotEnterOrdinaryFocusUnlessCampWins()
 {
  var scene=new MetaBot.Decision.Activities.LeashScene(){Actor=1,Tick=64,Alive=true};
  MetaBot.Decision.Activities.LeashTarget[] neutral=[new(9,MetaBot.Decision.Activities.LeashTargetClass.Objective,MetaBot.Decision.PositionEstimate.From(new(0,0,0),MetaBot.Decision.SourceId.Admission),default,64,true,default,true)];
  MetaBot.Decision.Activities.CampTargetDelivery.Apply(false,scene,neutral);
  Assert.Empty(scene.Targets.ToArray());
  Assert.False(MetaBot.Decision.Activities.LeashTargetSelection.Choose(scene,MetaBot.Decision.Selection.ActivityKind.LanePresence).HasTarget);
  MetaBot.Decision.Activities.CampTargetDelivery.Apply(true,scene,neutral);Assert.Single(scene.Targets.ToArray());
 }
 [Fact] public void TwoMinutesUnlocksSideCampWithoutRoaming()
 {Assert.False(CampPolicy.Assess(F(119),C()).Eligible);Assert.True(CampPolicy.Assess(F(),C()).Eligible);Assert.False(CampPolicy.Assess(F(),C(RoamingOptionKind.OtherSafeCamp)).Eligible);Assert.True(CampPolicy.Assess(F(roaming:true),C(RoamingOptionKind.OtherSafeCamp)).Eligible);}
 [Fact] public void CommonRoamingEntryUsesSameCampPolicy()=>Assert.Equal(CampPolicy.Assess(F(),C()),RoamingPolicy.Assess(F(),C()));
 [Fact] public void QuietSideCampCanBeatPassiveStandButOtherCampStaysBelowOtherWave()
 {Assert.True(CampPolicy.Assess(F(),C()).Score>8);Assert.True(RoamingPolicy.Assess(F(roaming:true),C(RoamingOptionKind.OtherWave)).Score>CampPolicy.Assess(F(roaming:true),C(RoamingOptionKind.OtherSafeCamp)).Score);}
 [Fact] public void UnknownRosterOrDangerOrUnsurvivableEncounterRefuses()
 {
  foreach(var c in new[]{C() with{RosterComplete=false},C() with{Safe=null},C() with{Safe=false},C() with{EncounterDamageUpper=null},C() with{EncounterDamageUpper=1000f}})Assert.False(CampPolicy.Assess(F(),c).Eligible);
 }
 [Fact] public void RepeatedSelectionDoesNotResetTripBudget()
 {var s=new CampTripState();s.Selected(A(),0,0);for(int i=1;i<45;i++){s.Selected(A(),0,i);Assert.Equal(CampTripPhase.Farming,s.Read(O(i)).Phase);}Assert.Equal(CampTripPhase.Returning,s.Read(O(45)).Phase);}
 [Theory][InlineData(true,false,false)][InlineData(false,true,false)][InlineData(false,false,true)]
 public void ClearWaveOrEmergencyReturns(bool clear,bool wave,bool emergency)
 {var s=new CampTripState();s.Selected(A(),0,0);Assert.Equal(CampTripPhase.Returning,s.Read(O(1,clear,wave,emergency)).Phase);}
 [Fact] public void MissingRosterCannotClaimClearAndReturnsAfterGrace()
 {var s=new CampTripState();s.Selected(A(),0,0);Assert.Equal(CampTripPhase.Farming,s.Read(O(1,fresh:false)).Phase);var d=s.Read(O(3,fresh:false));Assert.Equal(CampTripPhase.Returning,d.Phase);Assert.Equal("LostRosterReturn",d.Reason);}
 [Fact] public void ReachingActualWaveReleasesThenRetryIsBounded()
 {var s=new CampTripState();s.Selected(A(),0,0);s.Read(O(1,clear:true));Assert.Equal(CampTripPhase.Idle,s.Read(O(2,distance:100)).Phase);Assert.False(s.CanStart(A(),9));Assert.True(s.CanStart(A(),10));}
 [Fact] public void UnknownReturnDoesNotHoldForever()
 {var s=new CampTripState();s.Selected(A(),0,0);s.Read(O(1,clear:true,distance:null));Assert.Equal(CampTripPhase.Idle,s.Read(O(31,distance:null)).Phase);}
 [Fact] public void LifeOrClockRewindResetsTrip()
 {var s=new CampTripState();s.Selected(A(),0,2);Assert.Equal(CampTripPhase.Idle,s.Read(O(3,life:2)).Phase);s.Selected(A(2),0,4);Assert.Equal(CampTripPhase.Idle,s.Read(O(1,life:2)).Phase);}
}
public class OtherSafeCampApproachTests
{
 static RoamingCandidate Approach(RoamingOptionKind kind,bool flag)=>new RoamingCandidate(1,kind,new(0,0,0),0,1,true,true,6,1){CampApproach=true,OtherCampApproach=flag};
 static RoamingObservation F(bool roaming)=>new(true,roaming,300,1000,1000,[]);
 [Fact] public void OtherCampApproachIsRefusedWithoutTheFlag()=>Assert.False(CampPolicy.Assess(F(true),Approach(RoamingOptionKind.OtherSafeCamp,false)).Eligible);
 [Fact] public void OtherCampApproachIsARealRoamingOption()=>Assert.True(CampPolicy.Assess(F(true),Approach(RoamingOptionKind.OtherSafeCamp,true)).Eligible);
 [Fact] public void OtherCampApproachStaysOutOfLaning()=>Assert.False(CampPolicy.Assess(F(false),Approach(RoamingOptionKind.OtherSafeCamp,true)).Eligible);
 [Fact] public void OtherLaneWaveStillBeatsAnOtherCampAtTheSameTravel()
 {
  var camp=CampPolicy.Assess(F(true),Approach(RoamingOptionKind.OtherSafeCamp,true)).Score;
  var wave=RoamingPolicy.Assess(F(true),new(2,RoamingOptionKind.OtherWave,new(0,0,0),0,4,true,true,6,1)).Score;
  Assert.True(wave>camp);Assert.True(camp>5);
 }
 [Fact] public void OtherCampApproachMustNotNameAHiddenTarget()=>Assert.False(CampPolicy.Assess(F(true),Approach(RoamingOptionKind.OtherSafeCamp,true) with{Target=9}).Eligible);
}
