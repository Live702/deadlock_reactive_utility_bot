using System.Text.RegularExpressions;
using Xunit;
// N5_CONFIG_RECEIPT: unconditional at load, covers the fixture / observer flags, carries the build tip, reads only.
public class ConfigReceiptTests
{
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 static string Src=>File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","ConfigReceipt.cs"));
 [Fact] public void ItLogsUnconditionallyAtLoadToTheConsole()
 {
  var s=Src;int at=s.IndexOf("protected override void OnLoadCore",StringComparison.Ordinal);Assert.True(at>0);
  var body=s[at..];Assert.Contains("Console.WriteLine(\"N5_CONFIG_RECEIPT \"",body);
  Assert.DoesNotMatch(@"OnLoadCore\(bool isReload\)\s*\{\s*if\s*\(",body);                  // no gate before the write
 }
 [Theory]
 [InlineData("N5_OBSERVE_FIXTURE")][InlineData("N5_NATIVE_BRAIN_OBSERVE")][InlineData("N5_VALVE_REPLICA")][InlineData("N5_LEASHING_SLICE")]
 [InlineData("N5_LANE_AUTOSTART")][InlineData("N5_PROBE_AUTOSTART")][InlineData("N5_EVIDENCE_COMPLETIONS_FILE")]
 public void EveryFlagTheFixtureAndObserverReadIsListed(string key)=>Assert.Contains("\""+key+"\"",Src);
 [Fact] public void EveryFlagReadByTheFixtureAndObserverSourceIsInTheKeyList()
 {
  var keys=Regex.Matches(Src,"\"(N5_[A-Z0-9_]+)\"").Select(m=>m.Groups[1].Value).ToHashSet();
  foreach(var f in new[]{"FirstBot.ObserveFixture.cs","NativeBrainObserver.cs"})
   foreach(Match m in Regex.Matches(File.ReadAllText(Path.Combine(Root().FullName,"FirstBot",f)),"GetEnvironmentVariable\\(\"(N5_[A-Z0-9_]+)\"\\)"))
    Assert.Contains(m.Groups[1].Value,keys);
 }
 [Fact] public void ItCarriesTheBuildTipAndTheInProcessFlagsAndAllN5Values()
 {
  var s=Src;foreach(var f in new[]{"buildTip=Meta(\"N5BuildTip\")","mvid=","ObserveFixture.Enabled","NativeBrainObserver.Enabled","allN5=env"})Assert.Contains(f,s);
  var proj=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","FirstBot.csproj"));
  Assert.Contains("<_Parameter1>N5BuildTip</_Parameter1>",proj);Assert.Contains("git rev-parse HEAD",proj);
 }
 [Fact] public void ItReadsOnly()
 {
  foreach(var bad in new[]{"SetEnvironmentVariable","Bots.","ExecuteCommand","ConVar","SetAiEnabled","Register("})Assert.DoesNotContain(bad,Src);
 }
}
