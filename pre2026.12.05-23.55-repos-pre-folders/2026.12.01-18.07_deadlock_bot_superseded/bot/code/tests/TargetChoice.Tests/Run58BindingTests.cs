using Bot.Contracts;
using Bot.Perception;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Selection;
using Xunit;
public class Run58BindingTests
{
 [Fact] public void NamedNegativeTargetSurvivesDeliveryButNotExpiryRangeOrRetreat()
 {
  var s=new LeashScene{Alive=true,Actor=1,Tick=10,UtilityFocusEnabled=true,UtilityFocus=7,UtilityFocusExpires=26,UtilityFocusValue=-4};
  var t=new LeashTarget(7,LeashTargetClass.Minion,PositionEstimate.From(new(1,2,3),SourceId.Admission),default,10,true,default,true);s.SetTargets([t]);
  Assert.True(UtilityTargetDelivery.Choose(s,ActivityKind.LanePresence).HasTarget);
  Assert.False(UtilityTargetDelivery.Choose(s,ActivityKind.RetreatHeal).HasTarget);
  s.SetTargets([t with{InPrimaryRange=false}]);Assert.False(UtilityTargetDelivery.Choose(s,ActivityKind.LanePresence).HasTarget);
  s.SetTargets([t]);s.Tick=27;Assert.False(UtilityTargetDelivery.Choose(s,ActivityKind.LanePresence).HasTarget);
 }
 // N5_CHOOSER_PRIORITY: delivery in every activity and for structures / neutrals; OFF keeps lane-only hero/trooper.
 [Fact] public void ChooserPriorityDeliversInEveryActivity()
 {
  var s=new LeashScene{Alive=true,Actor=1,Tick=10,UtilityFocusEnabled=true,UtilityFocus=7,UtilityFocusExpires=26};
  var camp=new LeashTarget(7,LeashTargetClass.Objective,PositionEstimate.From(new(1,2,3),SourceId.Admission),default,10,true,default,true);s.SetTargets([camp]);
  Assert.False(UtilityTargetDelivery.Choose(s,ActivityKind.FarmCamp).HasTarget);
  Assert.False(UtilityTargetDelivery.Choose(s,ActivityKind.LanePresence).HasTarget);
  s.UtilityAllActivities=true;
  Assert.True(UtilityTargetDelivery.Choose(s,ActivityKind.FarmCamp).HasTarget);
  s.SetTargets([camp with{Class=LeashTargetClass.Tower}]);Assert.True(UtilityTargetDelivery.Choose(s,ActivityKind.PressureStructure).HasTarget);
  s.SetTargets([camp with{InPrimaryRange=false}]);Assert.False(UtilityTargetDelivery.Choose(s,ActivityKind.FarmCamp).HasTarget);
 }
 [Fact] public void OwnedIncomingHistoryIsWindowAndLifeScoped()
 {
  var h=new TargetChoiceThreatHistory();var actor=new BotSession(new(1),new(1),new(1),new(1));var target=new EntityRef(new(7),new(1),new(1));
  h.Record(actor,target,1,10);Assert.Equal(40f,h.ObservedLowerDps(actor,target,1.1));
  Assert.Null(h.ObservedLowerDps(actor,target,1.3));h.Record(actor,target,2,10);
  Assert.Null(h.ObservedLowerDps(actor with{Life=new(2)},target,2));
 }
}
