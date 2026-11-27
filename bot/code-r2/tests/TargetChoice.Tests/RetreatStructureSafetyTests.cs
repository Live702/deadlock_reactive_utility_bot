using System.Numerics;
using System.Text.Json;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using Xunit;
public class RetreatStructureSafetyTests
{
 static LaneStructure Tower(float x=0,float y=0,float range=950)=>new(7,new(x,y,0),range,1,"fixture","barrack");
 static Vector3 V(JsonElement a)=>new(a[0].GetSingle(),a[1].GetSingle(),a[2].GetSingle());
 static PositionCandidate P(int id,Vector3 point,float score,bool unsafePoint=false)=>new(id,PositionEstimate.From(point,SourceId.NativeRouteSample),true,default,Estimate.From(score,SourceId.Utility),Estimate.From(0,SourceId.Assessment)){StructureUnsafe=unsafePoint};
 [Fact]public void FiveRecordedRun76RetreatGoalsAreIneligibleAndFallbackMovesOutward()
 {
  using var stream=typeof(RetreatStructureSafetyTests).Assembly.GetManifestResourceStream("Fixture.Run76RetreatGoals")!;using var doc=JsonDocument.Parse(stream);int cases=0;
  foreach(var d in doc.RootElement.EnumerateArray())
  {
   var self=V(d.GetProperty("self"));var goal=V(d.GetProperty("goal"));var threats=d.GetProperty("threats").EnumerateArray().Select(t=>new LaneStructure(t.GetProperty("handle").GetUInt32(),V(t.GetProperty("position")),t.GetProperty("range").GetSingle(),null,"recorded",t.GetProperty("role").GetString())).ToArray();
   Assert.False(RetreatStructureSafety.Allows(self,goal,threats));var fallback=RetreatStructureSafety.Fallback(self,self+new Vector3(0,-10000,0),threats,1200);Assert.True(fallback.HasValue);Assert.True(RetreatStructureSafety.Allows(self,fallback.Value,threats));Assert.True(Vector3.Distance(self,fallback.Value)>25);cases++;
  }
  Assert.Equal(5,cases);
 }
 [Fact]public void ValidOutsideGoalAcceptedAndBoundaryMarginRespected()
 {LaneStructure[] threats=[Tower()];Assert.True(RetreatStructureSafety.Allows(new(1000,0,0),new(1600,0,0),threats));Assert.False(RetreatStructureSafety.Allows(new(1000,0,0),new(1050,0,0),threats));}
 [Fact]public void StartingInsideCannotRetreatThroughTowerToAnOutsidePoint()
 {Assert.False(RetreatStructureSafety.Allows(new(800,0,0),new(-2000,0,0),[Tower()]));Assert.True(RetreatStructureSafety.Allows(new(800,0,0),new(2000,0,0),[Tower()]));}
 [Fact]public void EveryKnownStructureConstrainsDestinationAndVerticalHeightDoesNotInventImmunity()
 {Assert.False(RetreatStructureSafety.Allows(new(800,0,0),new(2000,0,5000),[Tower(),Tower(2000)]));}
 [Fact]public void UnsafeHighestScoreIsNotEligibleAndOffKeepsOldChoice()
 {
  var self=new Vector3(800,0,0);var unsafePoint=new Vector3(900,0,0);var safePoint=new Vector3(2000,0,0);var scores=new PositionScore[2];
  var on=PositionalScorer.Choose([P(0,unsafePoint,1000,true),P(1,safePoint,1)],scores,new(0,0,0,1,0),new(UncertainPolicy.Neutral,0,0,0),new(UncertainPolicy.Neutral,0,0,0));Assert.Equal(1,on.Id);Assert.Equal(PositionReason.StructureUnsafe,scores[0].Reason);
  var off=PositionalScorer.Choose([P(0,unsafePoint,1000),P(1,safePoint,1)],scores,new(0,0,0,1,0),new(UncertainPolicy.Neutral,0,0,0),new(UncertainPolicy.Neutral,0,0,0));Assert.Equal(0,off.Id);
 }
 [Fact]public void FailedOrUnsafeSnapDoesNotCauseHoldOrFakeNativeGroundConfirmation()
 {
  LaneStructure[] threats=[Tower()];var self=new Vector3(800,0,0);var raw=RetreatStructureSafety.Fallback(self,new(4000,0,0),threats,1200)!.Value;
  var missing=RetreatStructureSafety.ResolveFallback(self,raw,null,threats)!.Value;Assert.False(missing.Snapped);Assert.True(Vector3.Distance(self,missing.Point)>25);
  var unsafeSnap=RetreatStructureSafety.ResolveFallback(self,raw,new Vector3(800,0,0),threats)!.Value;Assert.Equal(missing,unsafeSnap);
  var validSnap=RetreatStructureSafety.ResolveFallback(self,raw,raw+new Vector3(10,0,0),threats)!.Value;Assert.True(validSnap.Snapped);
 }
 [Fact]public void UnknownRangesDoNotBecomeObservedThreatFactsAndBadCoordinatesRefuse()
 {Assert.True(RetreatStructureSafety.Allows(new(1,0,0),new(2,0,0),[Tower() with{Range=null}]));Assert.False(RetreatStructureSafety.Allows(new(float.NaN,0,0),new(2,0,0),[Tower()]));}
 [Fact]public void AllUnavailableOriginalPointsHaveAnOutwardNonHoldFallback()
 {
  var self=new Vector3(800,0,0);LaneStructure[] threats=[Tower()];
  var old=PositionalScorer.Choose([P(0,self,1000,true)],new PositionScore[1],new(0,0,0,1,0),new(UncertainPolicy.Neutral,0,0,0),new(UncertainPolicy.Neutral,0,0,0),currentPosition:PositionEstimate.From(self,SourceId.OwnNative));
  Assert.True(old.HoldOnly);var fallback=RetreatStructureSafety.Fallback(self,new(4000,0,0),threats,1200);Assert.True(fallback.HasValue);Assert.True(RetreatStructureSafety.Allows(self,fallback.Value,threats));Assert.True(Vector3.Distance(self,fallback.Value)>25);
 }
 [Fact]public void ContainingStructureDeterminesOutwardEscapeEvenIfAnotherTowerIsCloser()
 {
  LaneStructure[] threats=[Tower(-1100,0,500),Tower(1200,0,1300)];var self=Vector3.Zero;
  var fallback=RetreatStructureSafety.Fallback(self,new(-4000,0,0),threats,1200);Assert.True(fallback.HasValue);Assert.True(RetreatStructureSafety.Allows(self,fallback.Value,threats));
 }
}
