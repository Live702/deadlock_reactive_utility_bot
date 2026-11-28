using System.Text.Json;
using System.Reflection;
using System.Text.RegularExpressions;
using Bot.Contracts;
using Bot.Utility;
using MetaBot.Decision;
using MetaBot.Decision.Selection;
using MetaBot.Model;
using Xunit;
public class UtilityWinnerDiagnosticTests
{
 static ScoredOption O(ActivityKind kind,float value,uint target=1,int goal=0)=>new(new(kind,target,goal),Estimate.From(value,SourceId.Utility));
 static SelectionResult Select(ScoredOption[] options,OptionKey? incumbent=null)=>new UtilitySelector().Select(options,new OptionAssessment[options.Length],incumbent);
 static JsonElement Emit(ScoredOption[] options,UtilityWinnerSlot[] labels,OptionKey? incumbent=null,PhaseGateDecision? gate=null)
 {
  EvidenceJournalWorker.Rows.Clear();LeashingNativeController.PhaseGateEnabled=true;DeadworksManaged.Api.GlobalVars.TickCount=1234;
  var a=new LeashingNativeController.Actor{Options=options,WinnerLabels=labels,PhaseDecision=gate};var selected=Select(options,incumbent);
  LeashingNativeController.EmitForTest(a,selected);Assert.Single(EvidenceJournalWorker.Rows);
  Assert.Equal("N5_UTILITY_WINNER",EvidenceJournalWorker.Rows[0].Marker);
  return JsonSerializer.SerializeToElement(EvidenceJournalWorker.Rows[0].Payload);
 }
 [Fact]public void ActualSelectorWinnerBeatsTopRoamingOfferAndRecordDoesNotSelectAgain()
 {
  ScoredOption[] offers=[O(ActivityKind.FarmCamp,7,11,6001),O(ActivityKind.CatchWave,6,12,8001),O(ActivityKind.RetreatHeal,20)];
  UtilityWinnerSlot[] labels=[new(UtilityWinnerLabel.Roam(RoamingOptionKind.SideCamp),PhaseOption.SideCamp),new(UtilityWinnerLabel.Roam(RoamingOptionKind.OtherWave),PhaseOption.CatchOtherWave),new(UtilityWinnerLabel.Legacy(ActivityKind.RetreatHeal))];
  var before=offers.ToArray();var meta=labels.ToArray();var result=Select(offers);var w=UtilityWinnerDiagnostic.Capture(result,offers,labels);
  Assert.Equal("Escape",w.Option);Assert.Equal(20,w.Score);Assert.Equal(2,w.Candidate);Assert.Equal(before,offers);Assert.Equal(meta,labels);Assert.Equal(result,Select(offers));
  var row=Emit(offers,labels);Assert.Equal("Escape",row.GetProperty("option").GetString());Assert.Equal(20,row.GetProperty("score").GetSingle());
  Assert.Equal("RetreatHeal",row.GetProperty("activity").GetString());Assert.Equal("LegacyActivityAlias",row.GetProperty("identityStatus").GetString());
 }
 [Theory][InlineData(RoamingOptionKind.OtherWave)][InlineData(RoamingOptionKind.OtherSafeCamp)][InlineData(RoamingOptionKind.SideCamp)]
 [InlineData(RoamingOptionKind.Sinners)][InlineData(RoamingOptionKind.DefendWalker)][InlineData(RoamingOptionKind.Gank)]
 [InlineData(RoamingOptionKind.JoinFight)][InlineData(RoamingOptionKind.SplitPush)][InlineData(RoamingOptionKind.Rune)][InlineData(RoamingOptionKind.Buy)]
 public void EveryRoamingKindIsNamedFromTheRegisteredLabel(RoamingOptionKind kind)
 {
  var row=Emit([O(ActivityKind.FightHero,4,77,12003)],[new(UtilityWinnerLabel.Roam(kind),PhaseOption.JoinFight)]);
  Assert.Equal(kind.ToString(),row.GetProperty("option").GetString());Assert.Equal(kind.ToString(),row.GetProperty("roamingOptionKind").GetString());Assert.Equal("Roaming",row.GetProperty("family").GetString());
 }
 [Theory][InlineData(EndingAction.Approach)][InlineData(EndingAction.Attack)][InlineData(EndingAction.ObserveTransition)]
 public void EndingActionAndObjectiveAreRetainedNotGuessedFromActivity(EndingAction action)
 {
  var row=Emit([O(ActivityKind.BaseAttack,9,99,16004)],[new(UtilityWinnerLabel.End(action,EndingObjectiveKind.PatronPit),PhaseOption.BaseAssault,true,false)]);
  Assert.Equal(action.ToString(),row.GetProperty("endingAction").GetString());Assert.Equal("PatronPit",row.GetProperty("endingObjectiveKind").GetString());
  Assert.Equal("Ending",row.GetProperty("family").GetString());Assert.False(row.GetProperty("fireRequested").GetBoolean());Assert.True(row.GetProperty("holdOnly").GetBoolean());
 }
 [Fact]public void TowerRallySharingJoinFightGateIsNotMislabelledRoamingJoinFight()
 {
  // n1 16:11: the rally now has its own gate option, so no row of it can be counted as 'join useful fights'.
  var row=Emit([O(ActivityKind.PressureStructure,12,45,13092)],[new(UtilityWinnerLabel.Phase(PhaseOption.RallyStructure,"SustainedStructureRally"),PhaseOption.RallyStructure)]);
  Assert.Equal("RallyStructure",row.GetProperty("option").GetString());Assert.Equal("RallyStructure",row.GetProperty("phaseOption").GetString());
  Assert.NotEqual("JoinFight",row.GetProperty("phaseOption").GetString());
  Assert.Equal(JsonValueKind.Null,row.GetProperty("roamingOptionKind").ValueKind);Assert.Equal("SustainedStructureRally",row.GetProperty("producer").GetString());
 }
 [Fact]public void IncumbentTieUsesFinalSelectionNotFirstHighestOffer()
 {
  ScoredOption[] options=[O(ActivityKind.FarmCamp,5,1,1),O(ActivityKind.CatchWave,5,2,2)];
  UtilityWinnerSlot[] labels=[new(UtilityWinnerLabel.Roam(RoamingOptionKind.SideCamp)),new(UtilityWinnerLabel.Roam(RoamingOptionKind.OtherWave))];
  var selected=Select(options,options[1].Key);Assert.Equal(options[1].Key,selected.Key);
  Assert.Equal("OtherWave",UtilityWinnerDiagnostic.Capture(selected,options,labels).Option);
 }
 [Fact]public void UnknownFallbackKeepsScoreNullAndDoesNotPretendZeroIsKnown()
 {
  ScoredOption[] options=[new(new(ActivityKind.LanePresence,0,0),default)];var selected=Select(options);
  Assert.True(selected.Degraded);Assert.False(selected.ScoreKnown);
  var row=Emit(options,[new(UtilityWinnerLabel.Legacy(ActivityKind.LanePresence))]);
  Assert.Equal(JsonValueKind.Null,row.GetProperty("score").ValueKind);Assert.False(row.GetProperty("scoreKnown").GetBoolean());Assert.True(row.GetProperty("degraded").GetBoolean());
 }
 [Fact]public void NoChoiceOrMissingCurrentWinnerCannotBorrowAnotherOffersName()
 {
  ScoredOption[] options=[O(ActivityKind.FarmCamp,100)];UtilityWinnerSlot[] labels=[new(UtilityWinnerLabel.Roam(RoamingOptionKind.SideCamp))];
  Assert.Null(UtilityWinnerDiagnostic.Capture(new(false,options[0].Key,100,false),options,labels).Option);
  var absent=UtilityWinnerDiagnostic.Capture(new(true,new(ActivityKind.Gank,222,9),1,false),options,labels);
  Assert.Null(absent.Option);Assert.Equal("WinnerNotInCurrentCandidates",absent.IdentityStatus);
 }
 [Fact]public void DuplicateKeyWithDifferentScoresUsesSelectedScoreAndTrueAmbiguityStaysUnknown()
 {
  var key=new OptionKey(ActivityKind.FarmCamp,7,8);
  ScoredOption[] options=[new(key,Estimate.From(1,SourceId.Utility)),new(key,Estimate.From(10,SourceId.Utility))];
  UtilityWinnerSlot[] labels=[new(UtilityWinnerLabel.Roam(RoamingOptionKind.SideCamp)),new(UtilityWinnerLabel.Roam(RoamingOptionKind.OtherSafeCamp))];
  Assert.Equal("OtherSafeCamp",UtilityWinnerDiagnostic.Capture(Select(options),options,labels).Option);
  options[0]=options[1];var ambiguous=UtilityWinnerDiagnostic.Capture(Select(options),options,labels);
  Assert.Null(ambiguous.Option);Assert.Equal("AmbiguousDuplicateKey",ambiguous.IdentityStatus);
 }
 [Fact]public void SoulUnlockIsNotASelectedSoulCandidateButARealRegisteredOneIsNamed()
 {
  var gate=new PhaseGateDecision(true,GamePhase.ROAMING,ulong.MaxValue,ulong.MaxValue,"test",false);
  var row=Emit([O(ActivityKind.LanePresence,4)],[new(UtilityWinnerLabel.Legacy(ActivityKind.LanePresence))],gate:gate);
  var souls=row.GetProperty("takeDenySouls");Assert.True(souls.GetProperty("unlocked").GetBoolean());Assert.True(souls.GetProperty("eligible").GetBoolean());
  Assert.Equal(0,souls.GetProperty("candidates").GetInt32());Assert.False(souls.GetProperty("selected").GetBoolean());Assert.StartsWith("NotRepresented",souls.GetProperty("coverage").GetString());
  row=Emit([O(ActivityKind.CatchWave,8,44,2000)],[new(UtilityWinnerLabel.Phase(PhaseOption.TakeDenySouls),PhaseOption.TakeDenySouls)],gate:gate);
  Assert.Equal("TakeDenySouls",row.GetProperty("option").GetString());Assert.True(row.GetProperty("takeDenySouls").GetProperty("selected").GetBoolean());
 }
 [Fact]public void MissingGateOrLabelIsUnknownAndSnapshotsSurviveReusedArray()
 {
  var option=O(ActivityKind.FarmCamp,3);ScoredOption[] options=[option];UtilityWinnerSlot[] labels=[new(UtilityWinnerLabel.Roam(RoamingOptionKind.SideCamp))];
  var first=UtilityWinnerDiagnostic.Capture(Select(options),options,labels);labels[0]=new(UtilityWinnerLabel.Roam(RoamingOptionKind.Gank));
  Assert.Equal("SideCamp",first.Option);Assert.Equal(RoamingOptionKind.SideCamp,first.Label.Roaming);
  Assert.Null(UtilityWinnerDiagnostic.Capture(Select(options),options,[]).Option);
  var row=Emit(options,labels);Assert.Equal(JsonValueKind.Null,row.GetProperty("takeDenySouls").GetProperty("unlocked").ValueKind);
 }
 [Fact]public void ActualEmitterWritesOneRecordForEveryCallEvenWhenWinnerUnchanged()
 {
  var a=new LeashingNativeController.Actor{Options=[O(ActivityKind.LanePresence,3)],WinnerLabels=[new(UtilityWinnerLabel.Legacy(ActivityKind.LanePresence))]};
  var selected=Select(a.Options);EvidenceJournalWorker.Rows.Clear();
  for(int i=0;i<3;i++){a.Decision=(ulong)i;DeadworksManaged.Api.GlobalVars.TickCount=100+i;LeashingNativeController.EmitForTest(a,selected);}
  Assert.Equal(3,EvidenceJournalWorker.Rows.Count);
  for(int i=0;i<3;i++){var row=JsonSerializer.SerializeToElement(EvidenceJournalWorker.Rows[i].Payload);Assert.Equal((ulong)i+1,row.GetProperty("decision").GetUInt64());Assert.Equal(100+i,row.GetProperty("tick").GetInt32());Assert.Equal(901u,row.GetProperty("actor").GetUInt32());Assert.Equal(3u,row.GetProperty("life").GetUInt32());}
 }
 [Fact]public void HostHooksExactlyOnceAfterSelectBeforeBothActivationBranches()
 {
  using var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Fixture.UtilityWinnerHostSource")!;
  using var reader=new StreamReader(stream);string source=reader.ReadToEnd();
  Assert.Single(Regex.Matches(source,@"EmitUtilityWinner\(a,selected\)"));
  int select=source.IndexOf("var selected=a.Selector.Select",StringComparison.Ordinal),emit=source.IndexOf("EmitUtilityWinner(a,selected)",StringComparison.Ordinal),branch=source.IndexOf("if(SelectedPhaseOffer(a,selected.Key)",StringComparison.Ordinal);
  Assert.True(select>=0&&select<emit&&emit<branch);Assert.Equal(2,Regex.Matches(source,@"EmitDecision\(a,selected,changed\)").Count);
 }
}
