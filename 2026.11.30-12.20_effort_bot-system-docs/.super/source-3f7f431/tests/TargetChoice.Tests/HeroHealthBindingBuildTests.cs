using Xunit;
// n1 04:0x option B: HeroHealthBinding reads on the builds verified by name (6875, 6880, 6882), refuses others with a
// Critical receipt. Source-level checks (the binding needs the live game to run).
public class HeroHealthBindingBuildTests
{
 static string Source(string file)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
 }
 [Fact]public void TheVerifiedBuildsInclude6880And6882AndTheOldStringGateIsGone()
 {
  string s=Source("HeroHealthBinding.cs");
  Assert.Contains("VerifiedBuilds=[6875,6880,6882]",s);
  Assert.DoesNotContain("!=\"6875\"",s);
  Assert.Contains("if(!HeroFinisherAdmission.Enabled)return null;",s);   // still only under the finisher flag
  Assert.True(s.IndexOf("Receipt();",StringComparison.Ordinal)<s.IndexOf("if(!BuildVerified)return null;",StringComparison.Ordinal),"receipt before the refusal");
 }
 [Fact]public void TheBindingReceiptIsCritical()
  =>Assert.Contains("or \"N5_HERO_HEALTH_BINDING\"?EvidenceClass.Critical",Source("EvidenceJournalWorker.cs"));
 [Fact]public void TheFlaggedPathStillNeverFallsBackToAnEnemyGetMaxHealth()
  =>Assert.Contains("int max=HeroFinisherAdmission.Enabled?sample?.Max??0:entity.GetMaxHealth();",Source("NativeLeashObservation.cs"));
}
