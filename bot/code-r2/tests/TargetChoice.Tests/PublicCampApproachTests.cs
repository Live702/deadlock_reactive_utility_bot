using Bot.Contracts;
using Bot.Perception;
using Bot.Utility;
using Xunit;
public class PublicCampApproachTests
{
 static BotSession A(uint life=1)=>new(new(1),new(1),new(1),new(life));
 static CampTripObservation O(double now,float? near=null,bool emergency=false,bool wave=false)=>new(A(),now,false,wave,emergency,false,null){DistanceToCamp=near};
 static RoamingCandidate C()=>new(1,RoamingOptionKind.SideCamp,new(0,0,0),0,4,true,true,2,1,null,false){CampApproach=true};
 static RoamingObservation F(double time=120)=>new(true,false,time,1000,1000,[]);
 [Fact] public void PublicCatalogueCanRegisterApproachWithNoOccupantsAndNoDamageEstimate()
 {
  using var input=typeof(PublicCampApproachTests).Assembly.GetManifestResourceStream("MetaBot.PhaseWeakCamps")!;
  var camps=WeakCampCatalogue.Load(input);Assert.Equal(4,camps.Length);
  var offers=new PhaseOfferSet<RoamingCandidate>();
  foreach(var camp in camps)
  {
   var stand=PublicCampApproach.Stand(new(camp.Centre.X+2000,camp.Centre.Y,camp.Centre.Z),camp.Centre);
   Assert.NotNull(stand);var candidate=C() with{Destination=stand.Value};
   var assessed=CampPolicy.Assess(F(),candidate);Assert.True(assessed.Eligible);Assert.Contains("NoFire",assessed.Reason);
   Assert.True(offers.TryAdd(new PhaseGateDecision(true,GamePhase.LANING,1UL<<(int)PhaseOption.SideCamp,1UL<<(int)PhaseOption.SideCamp,"test",false),PhaseOption.SideCamp,assessed.Score,candidate));
  }
  Assert.Equal(4,offers.Count);
 }
 [Fact] public void TwoMinutesAndSafetyStillGatePublicApproach()
 {
  Assert.False(CampPolicy.Assess(F(119),C()).Eligible);Assert.True(CampPolicy.Assess(F(),C()).Eligible);
  foreach(var candidate in new[]{C() with{Safe=null},C() with{Safe=false},C() with{Target=99},C() with{Kind=RoamingOptionKind.OtherSafeCamp}})
   Assert.False(CampPolicy.Assess(F(),candidate).Eligible);
  Assert.False(CampPolicy.Assess(F() with{Enabled=false},C()).Eligible);
 }
 [Fact] public void AttackStillRequiresFullRosterAndKnownSurvival()
 {
  Assert.False(CampPolicy.Assess(F(),C() with{CampApproach=false,Target=9}).Eligible);
  Assert.False(CampPolicy.Assess(F(),C() with{CampApproach=false,Target=9,RosterComplete=true}).Eligible);
  Assert.True(CampPolicy.Assess(F(),C() with{CampApproach=false,Target=9,RosterComplete=true,EncounterDamageUpper=100}).Eligible);
 }
 [Fact] public void MissingSightDoesNotImmediatelyAbortTravelButInspectionIsBounded()
 {
  var trip=new CampTripState();trip.SelectedApproach(A(),0,120);
  Assert.Equal(CampTripPhase.Approaching,trip.Read(O(123)).Phase);
  Assert.Equal(CampTripPhase.Approaching,trip.Read(O(130,100)).Phase);
  var expired=trip.Read(O(138,100));Assert.Equal(CampTripPhase.Returning,expired.Phase);Assert.Equal("InspectionUnknownReturn",expired.Reason);
  Assert.DoesNotContain("Clear",expired.Reason);
 }
 [Fact] public void ReselectionAndRosterAcquisitionDoNotRenewTotalExcursion()
 {
  var trip=new CampTripState();trip.SelectedApproach(A(),0,120);
  for(int t=121;t<150;t++){trip.SelectedApproach(A(),0,t);Assert.Equal(CampTripPhase.Approaching,trip.Read(O(t)).Phase);}
  trip.Selected(A(),0,150);Assert.Equal(120,trip.BeganAt);
  Assert.Equal(CampTripPhase.Farming,trip.Read(new(A(),164,false,false,false,true,null)).Phase);
  Assert.Equal(CampTripPhase.Returning,trip.Read(new(A(),165,false,false,false,true,null)).Phase);
 }
 [Fact] public void TravelWithoutArrivalAlsoExpires()
 {var trip=new CampTripState();trip.SelectedApproach(A(),0,120);Assert.Equal(CampTripPhase.Returning,trip.Read(O(165)).Phase);}
 [Theory][InlineData(true,false)][InlineData(false,true)]
 public void EmergencyOrCatchableWaveInterruptsApproach(bool emergency,bool wave)
 {var trip=new CampTripState();trip.SelectedApproach(A(),0,120);Assert.Equal(CampTripPhase.Returning,trip.Read(O(121,emergency:emergency,wave:wave)).Phase);}
 [Fact] public void PublicInwardLegHasNoHiddenTargetAndPreservesSiteHeight()
 {
  WorldPoint centre=new(10,20,30);var outer=PublicCampApproach.Stand(new(2010,20,30),centre)!.Value;
  Assert.Equal(new WorldPoint(710,20,30),outer);Assert.Equal(new WorldPoint(360,20,30),PublicCampApproach.Inner(outer,centre));
  Assert.Null(PublicCampApproach.Stand(new(float.NaN,0,0),centre));
 }
 [Fact] public void SharedPortDeliversApproachAndPublicFacingWithoutTargetOrFire()
 {
  var stand=MetaBot.Decision.PositionEstimate.From(new(700,0,0),MetaBot.Decision.SourceId.PublicMap);
  var centre=MetaBot.Decision.PositionEstimate.From(new(0,0,0),MetaBot.Decision.SourceId.PublicMap);
  var point=new MetaBot.Decision.Positioning.PositionChoice(true,1,stand,MetaBot.Decision.Estimate.From(10,MetaBot.Decision.SourceId.Utility),false,MetaBot.Decision.EstimateStatus.Known);
  var scene=new MetaBot.Decision.Activities.LeashScene(){Actor=1,Tick=64,Alive=true,
   Self=MetaBot.Decision.PositionEstimate.From(new(2000,0,0),MetaBot.Decision.SourceId.Admission),
   PhasePlan=new(PhaseOption.SideCamp,MetaBot.Decision.Selection.ActivityKind.FarmCamp,point,0,false,10,"PublicCampApproach"){FacingPoint=centre}};
  var port=new MetaBot.Decision.Activities.LeashExecutionPort(scene,[]);
  port.Tick(MetaBot.Decision.Selection.ActivityKind.FarmCamp,new(1,64,1,1,new(MetaBot.Decision.Selection.ActivityKind.FarmCamp,0,1),MetaBot.Decision.Activities.Channel.Move|MetaBot.Decision.Activities.Channel.Look|MetaBot.Decision.Activities.Channel.Fire));
  Assert.True(port.Command.MoveRequested);Assert.Equal(stand.Value,port.Command.Stand.Value);Assert.Equal(centre.Value,port.Command.Face.Value);
  Assert.False(port.Command.FireRequested);Assert.False(port.TargetChoice.HasTarget);
 }

}
