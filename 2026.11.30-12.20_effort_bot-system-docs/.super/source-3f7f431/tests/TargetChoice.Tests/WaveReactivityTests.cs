using Bot.Contracts;
using Bot.Utility;
using MetaBot.Decision;
using MetaBot.Decision.Selection;
using Xunit;
public class WaveReactivityTests
{
 static RoamingCandidate C(RoamingOptionKind kind)=>new(1,kind,new(0,0,0),0,1,true,true,0,1,0,true){CatchableWave=kind==RoamingOptionKind.OtherWave};
 static RoamingObservation O()=>new(true,true,600,1000,1000,[]);
 static RoamingAssessment Wave()=>RoamingPolicy.Assess(O(),C(RoamingOptionKind.OtherWave));
 static RoamingAssessment Camp(RoamingOptionKind kind=RoamingOptionKind.SideCamp)=>RoamingPolicy.Assess(O(),C(kind));
 [Fact] public void ReproduceSideCampBeatingWaveThenActualSelectorChoosesWaveOnFlag()
 {
  var wave=Wave();var camp=Camp();Assert.True(camp.Score>wave.Score);
  Assert.Equal(camp,WaveReactivity.Adjust(false,camp,[wave,camp]));
  var corrected=WaveReactivity.Adjust(true,camp,[wave,camp]);Assert.True(wave.Score>corrected.Score);
  ScoredOption[] options=[new(new(ActivityKind.CatchWave,0,1),Estimate.From(wave.Score,SourceId.Utility)),new(new(ActivityKind.FarmCamp,0,2),Estimate.From(corrected.Score,SourceId.Utility))];
  var selected=new UtilitySelector().Select(options,new OptionAssessment[2]);Assert.Equal(ActivityKind.CatchWave,selected.Key.Kind);
 }
 [Theory][InlineData(RoamingOptionKind.SideCamp)][InlineData(RoamingOptionKind.OtherSafeCamp)]
 public void CoverageTravelAndDangerArePreservedButCatchablePositiveWaveStillBeatsCamp(RoamingOptionKind kind)
 {
  // Represents FINAL scores after the host's allied coverage, travel, health and structure costs.
  var wave=Wave() with{Score=.05f};var camp=Camp(kind);var adjusted=WaveReactivity.Adjust(true,camp,[wave,camp]);
  Assert.True(adjusted.Score<wave.Score);Assert.InRange(camp.Score-adjusted.Score,0,WaveReactivity.MaximumCampDiscount);Assert.Equal(.05f,wave.Score);
 }
 [Fact] public void UnsafeUnknownUncatchableOrBadNetWaveDoesNotStarveCamps()
 {
  var camp=Camp();
  foreach(var wave in new[]{Wave() with{Eligible=false},Wave() with{Candidate=C(RoamingOptionKind.OtherWave) with{Safe=null}},Wave() with{Candidate=C(RoamingOptionKind.OtherWave) with{CatchableWave=null}},Wave() with{Candidate=C(RoamingOptionKind.OtherWave) with{CatchableWave=false}},Wave() with{Score=-1}})
   Assert.Equal(camp,WaveReactivity.Adjust(true,camp,[wave,camp]));
 }
 [Fact] public void NoWaveStillOffersSideCampAndNoDefenseOrFightIsPromotedOrDemoted()
 {
  var camp=Camp();Assert.True(camp.Eligible);Assert.Equal(camp,WaveReactivity.Adjust(true,camp,[camp]));
  foreach(var kind in new[]{RoamingOptionKind.DefendWalker,RoamingOptionKind.JoinFight,RoamingOptionKind.Gank})
  {var option=RoamingPolicy.Assess(O(),C(kind));Assert.Equal(option,WaveReactivity.Adjust(true,option,[Wave(),camp]));}
 }
 [Fact] public void AfterCampOwnWaveReturnWinsOverOtherWavesAndNewCampCannotEnter()
 {
  var actor=new BotSession(new(1),new(1),new(1),new(1));var trip=new CampTripState();trip.Selected(actor,0,1);
  var returned=trip.Read(new(actor,2,true,false,false,true,1000));Assert.Equal(CampTripPhase.Returning,returned.Phase);Assert.False(CampTripState.CampOffersAllowed(returned));
  ScoredOption[] options=[new(new(ActivityKind.CatchWave,0,900),Estimate.From(CampTripState.ReturnWaveScore,SourceId.Utility)),new(new(ActivityKind.CatchWave,0,1),Estimate.From(Wave().Score,SourceId.Utility))];
  Assert.Equal(900,new UtilitySelector().Select(options,new OptionAssessment[2]).Key.Goal);
  var wavePoint=MetaBot.Decision.PositionEstimate.From(new(100,200,0),SourceId.Admission);
  var point=new MetaBot.Decision.Positioning.PositionChoice(true,900,wavePoint,Estimate.From(CampTripState.ReturnWaveScore,SourceId.Utility),false,EstimateStatus.Known);
  var scene=new MetaBot.Decision.Activities.LeashScene(){Actor=1,Tick=64,Alive=true,Self=MetaBot.Decision.PositionEstimate.From(new(1000,2000,0),SourceId.Admission),
   PhasePlan=new(PhaseOption.CatchOwnWave,ActivityKind.CatchWave,point,0,false,CampTripState.ReturnWaveScore,"ReturnToCurrentOwnWave")};
  var port=new MetaBot.Decision.Activities.LeashExecutionPort(scene,[]);
  port.Tick(ActivityKind.CatchWave,new(1,64,1,1,new(ActivityKind.CatchWave,0,900),MetaBot.Decision.Activities.Channel.Move|MetaBot.Decision.Activities.Channel.Look));
  Assert.True(port.Command.MoveRequested);Assert.Equal(wavePoint.Value,port.Command.Stand.Value);
  var reached=trip.Read(new(actor,3,false,false,false,true,100));Assert.Equal(CampTripPhase.Idle,reached.Phase);Assert.False(trip.CanStart(actor,3));Assert.True(trip.CanStart(actor,11));
 }
 [Fact] public void CatchabilityEstimateRequiresObservedEnemyWaveAndFiniteShortEta()
 {Assert.True(WaveReactivity.EstimatedCatchable(true,15));Assert.False(WaveReactivity.EstimatedCatchable(true,15.01f));Assert.False(WaveReactivity.EstimatedCatchable(false,1));Assert.False(WaveReactivity.EstimatedCatchable(true,float.NaN));}
}
