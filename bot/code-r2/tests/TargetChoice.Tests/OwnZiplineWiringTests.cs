using Xunit;
// Option B R4 (N5_OWN_ZIPLINE): our own zipline boarding on the AI-off path. Source checks; the press needs the game.
public class OwnZiplineWiringTests
{
 static string Source(string file)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
 }
 [Fact]public void FlaggedAndRequiresThePhaseZiplineFlag()
  =>Assert.Contains("Environment.GetEnvironmentVariable(\"N5_OWN_ZIPLINE\")==\"1\"&&Environment.GetEnvironmentVariable(\"N5_PHASE_ZIPLINE\")==\"1\"",Source("LeashingNativeController.OwnZipline.cs"));
 [Fact]public void OwnBoardingNeverRequestsANativeScheduleAndOffKeepsTheOldRequest()
 {
  string t=Source("LeashingNativeController.ZiplineTravel.cs");
  Assert.Contains("bool accepted=OwnZiplineEnabled||pawn.BotBrain is{IsValid:true} brain&&brain.SetSchedule(schedule);",t);
  Assert.DoesNotContain("SetSchedule(",Source("LeashingNativeController.OwnZipline.cs"));
  Assert.Contains("if(OwnZiplineEnabled)return;",t);                                   // no Force on the own path
  Assert.DoesNotContain("Force(",Source("LeashingNativeController.OwnZipline.cs"));
  Assert.Contains("(OwnZiplineEnabled||a.Executor==LeashMovementExecutor.Valve)",t);       // any executor under AI-off
 }
 [Fact]public void TheTripRunsOnTheAiOffPathOnlyUnderTheFlag()
  =>Assert.Contains("if(OwnZiplineEnabled){if(TryZiplineTravel(a,pawn,intent,out var zipRouted)){OwnZiplineCommand(a,pawn,cmd);return true;}intent=zipRouted;}",Source("LeashingNativeController.cs"));
 [Fact]public void ZiplineIsHeldThroughLatchingWithOneEdgeAndMantleDismountIsAFreshPress()
 {
  string s=Source("LeashingNativeController.OwnZipline.cs");
  Assert.Contains("ZiplineBit=1UL<<56,MantleBit=1UL<<48",s);
  Assert.Contains("held=ZiplineBit;if(!z.EdgeSent&&(state??0)==0){edge=ZiplineBit;z.EdgeSent=true;}",s);
  Assert.Contains("stage==Bot.Contracts.ZiplineTravelStage.Boarding&&s.BoardRequested&&!riding",s);
  Assert.Contains("{held=MantleBit;edge=MantleBit;z.DismountPresses++;z.NextDismountTick=tick+OwnDismountRetryTicks;",s);
 }
 [Fact]public void UnstickJumpAndMantleAreSuppressedOnAZipline()
 {
  string host=Source("LeashingNativeController.cs");
  Assert.Contains("&&!onZipline,ref move);",host);
  Assert.Contains("(onZipline?0:(b.ButtonsPb.Buttonstate1&(ulong)InputButton.Jump)|(climbing?0:unstickJump)",host);   // no Jump/Mantle at all on a zipline
  Assert.Contains("OwnZiplineAttachState(pawn) is >=1",Source("LeashingNativeController.OwnZipline.cs"));
 }
}
// Run 109 follow-up: a failed trip while still attached drops off instead of riding to the end.
public class OwnZiplineOrphanRideTests
{
 static string Source(string file)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
 }
 [Fact]public void OnlyAfterOurTripFailedWhileAttachedWithAFreshMantleRetried()
 {
  string s=Source("LeashingNativeController.OwnZipline.cs");
  Assert.Contains("s.Trip.Active||s.Trip.Stage!=Bot.Contracts.ZiplineTravelStage.Failed||!OwnOnZipline(pawn))return false;",s);
  Assert.Contains("z.OrphanNextTick=tick+OwnDismountRetryTicks;",s);
  Assert.Contains("b.ButtonsPb.Buttonstate1=MantleBit;b.ButtonsPb.Buttonstate2=MantleBit;z.OrphanPresses++;",s);
  // n2 04:47 landing gate: never drop on LandingSafetyWithdrawn; otherwise only where the existing safe-landing predicate holds.
  Assert.True(s.IndexOf("string? why=OrphanDropRefusal(",StringComparison.Ordinal)<s.IndexOf("Buttonstate1=MantleBit;b.ButtonsPb.Buttonstate2=MantleBit;z.OrphanPresses++",StringComparison.Ordinal));
  Assert.Contains("StartsWith(\"LandingSafetyWithdrawn\",StringComparison.Ordinal)==true)return \"landing unsafe\";",s);
  Assert.Contains("s.Safety[nearest].Safe!=true",s);Assert.Contains("now-s.SafetyAt<=.25",s);
  Assert.Contains("ScoreStructurePoint(a,pawn.Position,pawn.Position).Total>0",s);
  Assert.Contains("if(z.OrphanFailure!=s.Trip.RetryAfter)",s);
  Assert.Contains("if(OwnZiplineEnabled&&OwnZiplineOrphanRide(a,pawn,cmd))return true;",Source("LeashingNativeController.cs"));
 }
}
// Run 113: 0 zipline trips. OwnZiplineEnabled read ZiplineTravelEnabled from another partial file before its
// initializer ran, so it was always false. And the trip was ROAMING-only while run 113 never left LANING.
public class OwnZiplineRun113Tests
{
 static string Source(string file)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
 }
 [Fact]public void TheFlagIsReadFromTheEnvironmentNotFromAnotherPartialFilesStatic()
 {
  string s=Source("LeashingNativeController.OwnZipline.cs");
  Assert.Contains("OwnZiplineEnabled=Environment.GetEnvironmentVariable(\"N5_OWN_ZIPLINE\")==\"1\"&&Environment.GetEnvironmentVariable(\"N5_PHASE_ZIPLINE\")==\"1\";",s);
  Assert.DoesNotContain("==\"1\"&&ZiplineTravelEnabled",s);
 }
 // The same trap anywhere: a static readonly flag initialised from ANOTHER file's static flag of the partial class.
 [Fact]public void NoStaticFlagOfThePartialControllerIsInitialisedFromAnotherFilesFlag()
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  var files=Directory.GetFiles(Path.Combine(root!.FullName,"FirstBot"),"LeashingNativeController*.cs");
  var declared=new Dictionary<string,string>();
  var rx=new System.Text.RegularExpressions.Regex(@"static readonly bool (\w+)=([^;]*);");
  foreach(var f in files)foreach(System.Text.RegularExpressions.Match m in rx.Matches(File.ReadAllText(f)))declared[m.Groups[1].Value]=f;
  foreach(var f in files)foreach(System.Text.RegularExpressions.Match m in rx.Matches(File.ReadAllText(f)))
   foreach(var (name,file) in declared)
    if(file!=f&&System.Text.RegularExpressions.Regex.IsMatch(m.Groups[2].Value,@"\b"+name+@"\b"))
     Assert.Fail($"{m.Groups[1].Value} in {Path.GetFileName(f)} reads {name} from {Path.GetFileName(file)} at static init");
 }
 [Fact]public void LaningScopeIsFlaggedAndNarrow()
 {
  string s=Source("LeashingNativeController.OwnZipline.cs"),t=Source("LeashingNativeController.ZiplineTravel.cs");
  Assert.Contains("OwnZiplineLaningEnabled=OwnZiplineEnabled&&Environment.GetEnvironmentVariable(\"N5_OWN_ZIPLINE_LANING\")==\"1\";",s);
  Assert.Contains("||OwnZiplineLaningEnabled&&a.Activity is ActivityKind.LanePresence or ActivityKind.Buy or ActivityKind.RetreatHeal;",t);
  Assert.Contains("s.HealthFraction>=.6f",t);   // the HP floor is unchanged
 }
}
// n2 pre-ruling: a zipline node behind our own front is team-known safe (N5_ZIPLINE_FRONT_SAFE), run 114 declined all.
public class ZiplineFrontSafeTests
{
 static string Source(string file)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
 }
 [Fact]public void BehindOurFrontWithNoThreatOrDangerIsSafeAndEverythingElseUnchanged()
 {
  string t=Source("LeashingNativeController.ZiplineTravel.cs");
  Assert.Contains("ZiplineFrontSafeEnabled=Environment.GetEnvironmentVariable(\"N5_ZIPLINE_FRONT_SAFE\")==\"1\";",t);
  Assert.Contains("bool behindFront=ZiplineFrontSafeEnabled&&lag is{} behind&&float.IsFinite(behind)&&behind>=0&&!threat&&!admittedDanger;",t);
  Assert.Contains("safe[i]=new(i,behindFront?true:assessment.State==PhaseSafetyState.Unknown?null:assessment.State==PhaseSafetyState.Safe&&!admittedDanger);",t);
 }
 // Run 116: Total>0 is always true (the kernel never reaches 0), so every node was "in danger".
 [Fact]public void NodeDangerIsARadiusTestNotAnEpsilonUnderTheFlag()
 {
  string t=Source("LeashingNativeController.ZiplineTravel.cs");
  Assert.Contains("(ZiplineFrontSafeEnabled?NodeInStructureDanger(a,point):ScoreStructurePoint(a,frame.Self.Position,point).Total>0)",t);
  Assert.Contains("if(!h.Tanked&&d<=MathF.Max(1300,h.GuardianRange)+p.GuardianMargin+margin)return true;",t);
  Assert.Contains("else if(d<=StructureDanger.BarrageRadius+margin)return true;",t);
 }
}
// Run 120: GroundLevelUnknown on every offer (the approved-ground "rail" IS the zipline path); and the game-start front.
public class ZiplineRun120Tests
{
 static string Source(string file)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
 }
 [Fact]public void TheApprovedGroundRailIsTheZiplinePathSoRopePointsAlwaysPinned()
 {
  // Evidence for the fix: the movement proposal's nativePaths node counts equal the zipline catalogue's.
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"config","lane-movement-proposal.json")))root=root.Parent;
  using var m=System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(root!.FullName,"config","lane-movement-proposal.json")));
  var counts=m.RootElement.GetProperty("lanes").EnumerateArray().Select(l=>l.GetProperty("nativePaths")[0].GetProperty("nodes").GetArrayLength()).OrderBy(x=>x).ToArray();
  Assert.Equal(new[]{37,46,46},counts);
 }
 [Fact]public void NavGroundAndOpeningFrontAreFlaggedAndWidenOnly()
 {
  string t=Source("LeashingNativeController.ZiplineTravel.cs");
  Assert.Contains("ZiplineNavGroundEnabled=Environment.GetEnvironmentVariable(\"N5_ZIPLINE_NAV_GROUND\")==\"1\";",t);
  Assert.Contains("ZiplineOpeningFrontEnabled=Environment.GetEnvironmentVariable(\"N5_ZIPLINE_OPENING_FRONT\")==\"1\";",t);
  Assert.Contains("if(offer.Offer&&ZiplineNavGroundEnabled)",t);
  Assert.Contains("return h<=OwnMountDistance&&g.Z<=rope.Z+50?g:null;",t);   // 2-D mount distance
  Assert.Contains("frontKnown=frontKnown is{} f0?MathF.Max(f0,own):own;",t);  // widening only
  Assert.Contains("GameRules.GameClock<ZiplineOpeningSeconds||frontKnown is null",t);
 }
}
// Run 124: first real boards (0>1>2>3), then every trip failed StaleWithdrawnOrTripTimeout ~0.2 s after boarding, and the
// orphan landing gate refused every drop (Total>0 is always true).
public class ZiplineRun124Tests
{
 static string Source(string file)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
 }
 [Fact]public void ACommittedTripKeepsItsScopeAndSafetyAgeIsOneSecondUnderTheFlag()
 {
  string t=Source("LeashingNativeController.ZiplineTravel.cs");
  Assert.Contains("ZiplineTripHoldEnabled=Environment.GetEnvironmentVariable(\"N5_ZIPLINE_TRIP_HOLD\")==\"1\";",t);
  Assert.Contains("float safetyAge=ZiplineTripHoldEnabled?1f:.25f;",t);
  Assert.Contains("bool committed=ZiplineTripHoldEnabled&&s.Trip.Stage is ZiplineTravelStage.Boarding or ZiplineTravelStage.Riding or ZiplineTravelStage.Detaching;",t);
  Assert.Contains("scope=owner&&PositionEstimate.Finite(pawn.Position);",t);   // run 125: committed trip needs only the same actor and life
  Assert.Contains("else scope&=original.Stand.HasValue&&s.Trip.SameGoal(World(original.Stand.Value));",t);   // flag OFF unchanged
 }
 [Fact]public void TheOrphanLandingGateUsesTheRadiusTestNotAnEpsilon()
  =>Assert.Contains("if(ZiplineFrontSafeEnabled?NodeInStructureDanger(a,pawn.Position):ScoreStructurePoint(a,pawn.Position,pawn.Position).Total>0)",Source("LeashingNativeController.OwnZipline.cs"));
}
