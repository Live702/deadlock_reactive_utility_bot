using System.Text.Json;
using System.Numerics;
using Bot.Contracts;
using Bot.Utility;
using MetaBot.Decision;
using MetaBot.Decision.Assessments;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using Xunit;
public class HoldProgressTests
{
 static BotSession A(uint life=1)=>new(new(1),new(1),new(1),new(life));
 static HoldProgressObservation O(double time=0,WorldPoint? pose=null,float? lag=900,bool target=false,bool fire=false,bool safety=false,long shots=0,uint life=1)
  =>new(A(life),time,pose??new(0,0,0),lag,target,fire,safety,shots);
 [Fact] public void ReplanningCannotRenewAQuietStationaryHoldBehindFreshFront()
 {
  var p=new HoldProgressPolicy();Assert.False(p.Observe(true,O()).SuppressCurrentPose);
  for(int i=1;i<15;i++)Assert.False(p.Observe(true,O(i*.2)).SuppressCurrentPose);
  Assert.True(p.Observe(true,O(3)).SuppressCurrentPose);Assert.True(p.Observe(true,O(20)).SuppressCurrentPose);
 }
 [Fact] public void PhysicalProgressResetsButVerticalHopDoesNotRenewTimer()
 {
  var p=new HoldProgressPolicy();p.Observe(true,O());Assert.True(p.Observe(true,O(3,new(0,0,100))).SuppressCurrentPose);
  Assert.False(p.Observe(true,O(3.1,new(50,0,100))).SuppressCurrentPose);Assert.True(p.Observe(true,O(6.2,new(50,0,100))).SuppressCurrentPose);
 }
 [Fact] public void UnknownFrontSafetyUsefulTargetAndRecentOwnShotPreserveHold()
 {
  var p=new HoldProgressPolicy();p.Observe(true,O());
  Assert.False(p.Observe(true,O(10,lag:null)).SuppressCurrentPose);
  Assert.False(p.Observe(true,O(11,safety:true)).SuppressCurrentPose);
  Assert.False(p.Observe(true,O(12,target:true)).SuppressCurrentPose);
  Assert.False(p.Observe(true,O(13,shots:1)).SuppressCurrentPose);
  Assert.False(p.Observe(true,O(14,shots:1)).SuppressCurrentPose);
  Assert.True(p.Observe(true,O(14.6,shots:1)).SuppressCurrentPose);
 }
 [Fact] public void WithinWaveStandoffCanHoldButUnderFireWithoutTargetReconsiders()
 {
  var p=new HoldProgressPolicy();p.Observe(true,O());
  Assert.False(p.Observe(true,O(4,lag:600)).SuppressCurrentPose);
  Assert.True(p.Observe(true,O(5,lag:300,fire:true)).SuppressCurrentPose);
 }
 [Fact] public void OffInvalidInputLifeClockAndCounterResetAreNeutral()
 {
  var p=new HoldProgressPolicy();p.Observe(true,O());Assert.False(p.Observe(false,O(20)).SuppressCurrentPose);
  Assert.False(p.Observe(true,O(21,new(float.NaN,0,0))).SuppressCurrentPose);
  Assert.False(p.Observe(true,O(22,life:2)).SuppressCurrentPose);Assert.False(p.Observe(true,O(1,life:2)).SuppressCurrentPose);
  p.Observe(true,O(5,shots:5,life:2));Assert.False(p.Observe(true,O(8,shots:0,life:2)).SuppressCurrentPose);
 }
 [Fact] public void Run65OwnPoseShotAndFrontSequencesExpireWithoutInventingAUtilityTarget()
 {
  using var stream=typeof(HoldProgressTests).Assembly.GetManifestResourceStream("Fixture.Run65QuietHolds")!;
  using var doc=JsonDocument.Parse(stream);int count=0;
  foreach(var clip in doc.RootElement.EnumerateArray())
  {
   // Missing full target snapshot is explicit: no-useful-target is a controlled input.
   // Replaying the SAME own observations with a useful target must preserve the hold.
   var quiet=new HoldProgressPolicy();var fighting=new HoldProgressPolicy();HoldProgressDecision? decision=null;
   foreach(var f in clip.GetProperty("frames").EnumerateArray())
   {
    var pos=f.GetProperty("position").EnumerateArray().Select(x=>x.GetSingle()).ToArray();
    var observation=O(f.GetProperty("time").GetDouble(),new(pos[0],pos[1],pos[2]),f.GetProperty("frontLag").GetSingle(),shots:checked((long)f.GetProperty("shots").GetDouble()));
    decision=quiet.Observe(true,observation);Assert.False(fighting.Observe(true,observation with{HasUsefulTarget=true}).SuppressCurrentPose);
   }
   Assert.NotNull(decision);Assert.True(decision.SuppressCurrentPose);count++;
  }
  Assert.Equal(3,count);
 }
 static PositionCandidate Candidate(int id,float x,float value,bool suppressed=false)=>new(id,PositionEstimate.From(new(x,0,0),SourceId.NativeRouteSample),true,
  new(Estimate.From(0,SourceId.Admission),Estimate.From(1,SourceId.Admission)),Estimate.From(value,SourceId.Utility),Estimate.From(0,SourceId.Utility),suppressed);
 [Fact] public void ExpiredCurrentPoseLetsExistingSafeAdvanceWinAndKeepsDangerCost()
 {
  var p=new HoldProgressPolicy();p.Observe(true,O());bool suppress=p.Observe(true,O(3)).SuppressCurrentPose;
  PositionCandidate[] candidates=[Candidate(0,0,10,suppress),Candidate(1,300,9),Candidate(2,-300,1)];
  var choice=PositionalScorer.Choose(candidates,new PositionScore[3],new(0,0,0,1,0),new(UncertainPolicy.Neutral,0,0,0),new(UncertainPolicy.Neutral,0,0,0));
  Assert.Equal(1,choice.Id);Assert.False(choice.HoldOnly);
  candidates[1]=Candidate(1,300,-10000); // Existing structure cost may outweigh forward movement.
  choice=PositionalScorer.Choose(candidates,new PositionScore[3],new(0,0,0,1,0),new(UncertainPolicy.Neutral,0,0,0),new(UncertainPolicy.Neutral,0,0,0));Assert.Equal(2,choice.Id);
 }
}
