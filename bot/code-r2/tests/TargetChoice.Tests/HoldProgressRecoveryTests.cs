using Bot.Utility;
using MetaBot.Decision;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Selection;
using Xunit;
public class HoldProgressRecoveryTests
{
 static HoldProgressDecision Quiet()=>new(true,"NoProgressBehindFront",10);
 [Fact] public void FullHealthRetreatBonusIsAlreadyZeroButPositionValueRemains()
 {
  var hp=Estimate.From(760,SourceId.OwnNative);var profile=new LeashHealthProfile(16,4,1,0,0);
  Assert.True(LeashActivityScoring.RetreatBonus(hp,hp,profile).TryValue(out float bonus));Assert.Equal(0,bonus);
  var score=LeashActivityScoring.Score(10,0,Estimate.From(0,SourceId.Utility),hp,hp,Estimate.From(0,SourceId.Admission),profile,
   new(ActivityKind.RetreatHeal,0,0),null,new float[LeashActivityScoring.TermCount],out _);
  Assert.True(score.TryValue(out float value));Assert.Equal(10,value);
 }
 [Fact] public void QuietExpiredHoldAtFullHealthCannotMigrateIntoRecoveryAlternative()
 {
  Assert.True(HoldProgressPolicy.ExpireRecoveryHold(true,Quiet(),760,760));
  Assert.False(HoldProgressPolicy.ExpireRecoveryHold(false,Quiet(),760,760));
 }
 [Theory][InlineData(759,760)][InlineData(797,840)][InlineData(1,760)]
 public void RealMissingHealthStillPermitsAHealingHold(float hp,float max)
  =>Assert.False(HoldProgressPolicy.ExpireRecoveryHold(true,Quiet(),hp,max));
 [Fact] public void UnknownInvalidOrMismatchedOwnHealthNeverExpiresRecovery()
 {
  foreach(var (hp,max) in new(float?,float?)[]{(null,760),(760,null),(0,0),(-1,760),(761,760),(float.NaN,760),(760,float.PositiveInfinity)})
   Assert.False(HoldProgressPolicy.ExpireRecoveryHold(true,Quiet(),hp,max));
 }
 [Theory][InlineData("FrontUnknown")][InlineData("SafetyOwnsChoice")][InlineData("EngagementHold")][InlineData("NoProgressUnderFireWithoutTarget")][InlineData("WaveStandReached")][InlineData("ProgressGrace")]
 public void SafetyFightingUnknownFrontUnderFireAndOrdinaryWaveHoldsAreUnchanged(string reason)
  =>Assert.False(HoldProgressPolicy.ExpireRecoveryHold(true,new(true,reason,10),760,760));
 [Fact] public void UnexpiredProgressDecisionDoesNotAlterFullHealthRecovery()
  =>Assert.False(HoldProgressPolicy.ExpireRecoveryHold(true,Quiet() with{SuppressCurrentPose=false},760,760));
 static PositionCandidate P(int id,float x,float value,bool suppressed=false)=>new(id,PositionEstimate.From(new(x,0,0),SourceId.NativeRouteSample),true,
  new(Estimate.From(0,SourceId.Admission),Estimate.From(1,SourceId.Admission)),Estimate.From(value,SourceId.Utility),Estimate.From(0,SourceId.Utility),suppressed);
 static PositionChoice Pick(PositionCandidate[] candidates)=>PositionalScorer.Choose(candidates,new PositionScore[candidates.Length],new(0,0,0,1,0),
  new(UncertainPolicy.Neutral,0,0,0),new(UncertainPolicy.Neutral,0,0,0));
 static ActivityKind Choose(PositionChoice lane,PositionChoice retreat)
 {
  var hp=Estimate.From(760,SourceId.OwnNative);var profile=new LeashHealthProfile(16,4,1,0,0);
  Estimate Score(PositionChoice point,ActivityKind kind)
  {
   Assert.True(point.Score.TryValue(out float value));
   return LeashActivityScoring.Score(value,0,Estimate.From(0,SourceId.Utility),hp,hp,
    Estimate.From(380,SourceId.Admission),profile,new(kind,0,point.Id),null,new float[LeashActivityScoring.TermCount],out _);
  }
  ScoredOption[] options=[new(new(ActivityKind.LanePresence,0,lane.Id),Score(lane,ActivityKind.LanePresence)),new(new(ActivityKind.RetreatHeal,0,retreat.Id),Score(retreat,ActivityKind.RetreatHeal))];
  return new UtilitySelector().Select(options,new OptionAssessment[2]).Key.Kind;
 }
 [Fact] public void SideBySideReproducesRetreatStealingExpiredLaneHoldThenLetsAdvanceCompete()
 {
  // Original Lane-only expiry: the identical completed pose remains valuable in recovery.
  var lane=Pick([P(0,0,10,true),P(1,300,9)]);
  var oldRecovery=Pick([P(0,0,10),P(2,-300,7)]);
  Assert.Equal(ActivityKind.RetreatHeal,Choose(lane,oldRecovery));Assert.Equal(0,oldRecovery.Id);
  var fixedRecovery=Pick([P(0,0,10,HoldProgressPolicy.ExpireRecoveryHold(true,Quiet(),760,760)),P(2,-300,7)]);
  Assert.Equal(ActivityKind.LanePresence,Choose(lane,fixedRecovery));Assert.Equal(1,lane.Id);
  // A genuinely unsafe forward alternative still loses to the unchanged retreat score.
  var dangerousLane=Pick([P(0,0,10,true),P(1,300,-10000)]);
  Assert.Equal(ActivityKind.RetreatHeal,Choose(dangerousLane,fixedRecovery));
 }
}
