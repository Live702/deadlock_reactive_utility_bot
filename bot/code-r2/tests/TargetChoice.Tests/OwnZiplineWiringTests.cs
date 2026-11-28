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
  =>Assert.Contains("Environment.GetEnvironmentVariable(\"N5_OWN_ZIPLINE\")==\"1\"&&ZiplineTravelEnabled",Source("LeashingNativeController.OwnZipline.cs"));
 [Fact]public void OwnBoardingNeverRequestsANativeScheduleAndOffKeepsTheOldRequest()
 {
  string t=Source("LeashingNativeController.ZiplineTravel.cs");
  Assert.Contains("bool accepted=OwnZiplineEnabled||pawn.BotBrain is{IsValid:true} brain&&brain.SetSchedule(schedule);",t);
  Assert.DoesNotContain("SetSchedule(",Source("LeashingNativeController.OwnZipline.cs"));
  Assert.Contains("if(OwnZiplineBoardPress(e,a,pawn,s,tick))return;",t);
 }
 [Fact]public void TheTripRunsOnTheAiOffPathOnlyUnderTheFlag()
  =>Assert.Contains("if(OwnZiplineEnabled){if(TryZiplineTravel(a,pawn,intent,out var zipRouted)){OwnZiplineCommand(a,pawn,cmd);return true;}intent=zipRouted;}",Source("LeashingNativeController.cs"));
 [Fact]public void ThePressIsPulsedBoundedAndOnlyWhileNotAttached()
 {
  string s=Source("LeashingNativeController.OwnZipline.cs");
  Assert.Contains("OwnBoardPulseTicks=16,OwnBoardMaximumPulses=12",s);
  Assert.Contains("HasModifierState(EModifierState.UsingZipline)==true)return false;",s);
  Assert.Contains("e.Force(InputButton.Zipline);",s);
 }
}
