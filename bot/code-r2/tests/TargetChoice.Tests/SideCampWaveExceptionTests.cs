using Bot.Contracts;
using Bot.Utility;
using MetaBot.Decision;
using MetaBot.Decision.Selection;
using Xunit;
public class SideCampWaveExceptionTests
{
 static RoamingObservation O()=>new(true,false,120,1000,1000,[]);
 static RoamingCandidate C(RoamingOptionKind kind,int lane=1)=>new(1,kind,new(0,0,0),0,lane,true,true,0,1,0,true);
 static RoamingAssessment Camp(bool? pushed=true,bool? catchable=false)=>CampPolicy.Assess(O(),C(RoamingOptionKind.SideCamp) with{OwnWavePushedSafe=pushed,OwnWaveCatchable=catchable});
 static RoamingAssessment Wave(int lane=1,bool? unattended=true,bool? uncovered=true,bool catchable=true)=>RoamingPolicy.Assess(O() with{RoamingUnlocked=true},C(RoamingOptionKind.OtherWave,lane) with{CatchableWave=catchable,UnattendedWave=unattended,OwnWaveUncoveredAtEnemyTower=uncovered,OwnLaneWave=lane==1});
 static ActivityKind Select(RoamingAssessment camp,RoamingAssessment wave)
 {
  ScoredOption[] opts=[new(new(ActivityKind.FarmCamp,0,1),Estimate.From(camp.Score,SourceId.Utility)),new(new(ActivityKind.CatchWave,0,2),Estimate.From(wave.Score,SourceId.Utility))];
  return new UtilitySelector().Select(opts,new OptionAssessment[2]).Key.Kind;
 }
 [Fact] public void LaningOwnWavePushedSafelyAndNotCatchableStillLetsRequiredSideCampWin()
 {
  var camp=Camp();var own=Wave(catchable:false);
  var adjusted=WaveReactivity.Adjust(true,camp,[own,camp],sideCampException:true);
  Assert.Equal(camp,adjusted);Assert.True(adjusted.Eligible);Assert.Equal(ActivityKind.FarmCamp,Select(adjusted,own));
 }
 [Fact] public void OwnCatchableUncoveredTowerWaveWinsOverCamp()
 {
  var camp=Camp(catchable:true);var own=Wave();var adjusted=WaveReactivity.Adjust(true,camp,[own,camp],true);
  Assert.True(adjusted.Score<own.Score);Assert.Equal(ActivityKind.CatchWave,Select(adjusted,own));
 }
 [Fact] public void DifferentUnattendedSafeCatchableWaveStillWinsEvenWhenOwnWavePushed()
 {
  var camp=Camp();var other=Wave(4);var adjusted=WaveReactivity.Adjust(true,camp,[other,camp],true);
  Assert.Equal(ActivityKind.CatchWave,Select(adjusted,other));
 }
 [Theory][InlineData(false)][InlineData(null)]
 public void AlreadyCoveredOrUnknownOtherWaveDoesNotCancelSideCamp(bool? unattended)
 {
  var camp=Camp();var other=Wave(4,unattended:unattended);
  Assert.Equal(camp,WaveReactivity.Adjust(true,camp,[other,camp],true));
 }
 [Theory][InlineData(false)][InlineData(null)]
 public void OwnWaveWithoutKnownTowerCoverageNeedDoesNotCancelSideCamp(bool? uncovered)
 {
  var camp=Camp(catchable:true);var own=Wave(uncovered:uncovered);
  Assert.Equal(camp,WaveReactivity.Adjust(true,camp,[own,camp],true));
 }
 [Fact] public void OwnWaveRemainsAlwaysAvailableInLaningButOtherWaveRequiresRoaming()
 {
  var own=C(RoamingOptionKind.OtherWave) with{OwnLaneWave=true};Assert.True(RoamingPolicy.Assess(O(),own).Eligible);
  Assert.False(RoamingPolicy.Assess(O(),own with{OwnLaneWave=null,Lane=4}).Eligible);
 }
 [Fact] public void OffAndOtherCampSemanticsRemainUnchanged()
 {
  var camp=Camp(catchable:true);var wave=Wave();Assert.Equal(camp,WaveReactivity.Adjust(false,camp,[wave,camp],true));
  var other=CampPolicy.Assess(O() with{RoamingUnlocked=true},C(RoamingOptionKind.OtherSafeCamp));
  var reduced=WaveReactivity.Adjust(true,other,[wave with{Score=.1f},other],true);Assert.True(reduced.Score<.1f);
 }
}
