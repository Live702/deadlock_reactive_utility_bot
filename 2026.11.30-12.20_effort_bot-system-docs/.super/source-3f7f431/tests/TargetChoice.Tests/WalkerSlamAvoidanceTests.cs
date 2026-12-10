using System.Numerics;
using System.Text.Json;
using Bot.Contracts;
using Bot.Perception;
using Bot.Utility;
using MetaBot.Decision;
using MetaBot.Decision.Positioning;
using Xunit;
public class WalkerSlamAvoidanceTests
{
 static StructureDangerProfile Profile(string name)
 {using var stream=typeof(WalkerSlamAvoidanceTests).Assembly.GetManifestResourceStream(name)!;using var doc=JsonDocument.Parse(stream);return StructureDangerProfile.Read(doc.RootElement.GetProperty("structureDanger"));}
 [Theory][InlineData("Fixture.SlamAggressive")][InlineData("Fixture.SlamCautious")]
 public void ActualProfileAndPositionSelectorPreferEscapingObservedWindup(string name)
 {
  var p=Profile(name);var self=new Vector3(650,0,0);var walker=new StructureHazard(9,Vector3.Zero,true,true,true);
  var outside=new Vector3(1850,0,0);var insideCost=StructureDanger.Score(self,self,walker,p).Total;var escapeCost=StructureDanger.Score(self,outside,walker,p).Total;
  Assert.True(insideCost>escapeCost);
  PositionCandidate[] choices=[new(0,PositionEstimate.From(self,SourceId.Admission),true,default,Estimate.From(30-insideCost,SourceId.Utility),Estimate.From(0,SourceId.Assessment)),
    new(1,PositionEstimate.From(outside,SourceId.Admission),true,default,Estimate.From(-escapeCost,SourceId.Utility),Estimate.From(1200,SourceId.Assessment))];
  var selected=PositionalScorer.Choose(choices,new PositionScore[2],new(0,0,0,.01f,.1f),new(MetaBot.Decision.Selection.UncertainPolicy.Neutral,0,0,0),new(MetaBot.Decision.Selection.UncertainPolicy.Neutral,0,0,0),currentPosition:choices[0].Point);
  Assert.Equal(1,selected.Id);Assert.True(selected.Point.Value.X>StructureDanger.StompRadius+p.HullMargin+p.PositionMargin+p.EscapeSpeed*p.EscapeLatency);
 }
 [Fact] public void TelegraphInsideMarginBecomesThreatButUnknownOrOutsideDoesNot()
 {
  var p=Profile("Fixture.SlamAggressive");float margin=p.HullMargin+p.PositionMargin+p.EscapeSpeed*p.EscapeLatency;
  Assert.True(WalkerSlamAssessment.Threatens(new(650,0,0),new(0,0,0),true,new(StructureDanger.StompRadius),new(margin)));
  Assert.True(WalkerSlamAssessment.Threatens(new(0,0,10000),new(0,0,0),true,new(StructureDanger.StompRadius),new(margin)));
  Assert.True(WalkerSlamAssessment.Threatens(new(StructureDanger.StompRadius+margin,0,0),new(0,0,0),true,new(StructureDanger.StompRadius),new(margin)));
  Assert.False(WalkerSlamAssessment.Threatens(new(StructureDanger.StompRadius+margin+.01f,0,0),new(0,0,0),true,new(StructureDanger.StompRadius),new(margin)));
  Assert.False(WalkerSlamAssessment.Threatens(new(2000,0,0),new(0,0,0),true,new(StructureDanger.StompRadius),new(margin)));
  Assert.False(WalkerSlamAssessment.Threatens(new(650,0,0),new(0,0,0),null,new(StructureDanger.StompRadius),new(margin)));
 }
 static Fact<T> Own<T>(T value)=>new(KnowledgeState.Known,new(true,value),default,new(new(new(new(64),new(1),default),new(64),new(1)),EvidenceSource.OwnObservable,new(new(1),new(1),new(1))));
 [Fact] public void PreDamageSlamUrgencyAllowsRetiredSafeGoalReacquisition()
 {
  var g=new CommonGoalState();var actor=new BotSession(new(1),new(1),new(1),new(1));g.Begin(actor,new(new(64),new(1),default));
  var point=new WorldPoint(900,0,0);var arrival=new ArrivalTolerance(new(50),default,DistanceMetric.SpatialXYZ,new(0));
  g.Select(new(3),point,arrival);Assert.True(g.CompleteIfSatisfied(actor,Own(new WorldPose(point,default)),Own(new Seconds(0)),new(1)));
  Assert.Equal(UtilityGoalAction.Retire,g.Select(new(3),point,arrival).Action);
  var threat=WalkerSlamAssessment.Threatens(new(650,0,0),new(0,0,0),true,new(StructureDanger.StompRadius),new(208));g.SetThreat(threat);
  Assert.True(g.ThreatOverride);Assert.True(g.UrgentRevision>0);Assert.False(g.MayRetainIncumbent);
  Assert.Equal(UtilityGoalAction.Reacquire,g.Select(new(3),point,arrival,explicitReacquire:g.ThreatOverride,reacquireReason:new(7)).Action);
  g.SetThreat(false);Assert.False(g.ThreatOverride);
 }
 [Fact] public void TelegraphAuthorityExpiresAndDoesNotCreateAnotherStickyFlinch()
 {
  Assert.True(WalkerSlamAssessment.CurrentTelegraph(1,1,true,null));
  Assert.False(WalkerSlamAssessment.CurrentTelegraph(1.3,1,true,null));
  Assert.True(WalkerSlamAssessment.CurrentTelegraph(2,1,false,2.43));
  Assert.False(WalkerSlamAssessment.CurrentTelegraph(2.44,1,true,2.43));
  Assert.False(WalkerSlamAssessment.CurrentTelegraph(1,null,null,null));
  Assert.False(WalkerSlamAssessment.CurrentTelegraph(1,null,null,1000));
 }
 [Fact] public void UnknownTelegraphKeepsExistingStaticStompCost()
 {
  var p=Profile("Fixture.SlamAggressive");Assert.True(StructureDanger.Score(new(300,0,0),new(300,0,0),new(9,Vector3.Zero,true,true,false),p).Stomp>0);
 }
}
