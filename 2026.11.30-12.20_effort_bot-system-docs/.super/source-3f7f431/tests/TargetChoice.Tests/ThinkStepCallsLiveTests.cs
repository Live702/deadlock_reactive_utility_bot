using Xunit;
// B14 (run 125): SnapshotTowerAggro(a) and TickCurseWaves() were appended INSIDE a // comment and never ran, so
// N5_TOWER_AGGRO_ESCAPE wrote 0 rows while F7 saw AggroOnUs 7 times. The think-step calls must be live code.
public class ThinkStepCallsLiveTests
{
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 [Theory]
 [InlineData("SnapshotTowerAggro(a);")]
 [InlineData("SnapshotTowerFireLimits(a);")]
 [InlineData("TickCurseWaves();")]
 public void ThinkStepCallIsNotCommentedOut(string call)
 {
  var lines=File.ReadAllLines(Path.Combine(Root().FullName,"FirstBot","LeashingNativeController.cs"));
  bool live=false;
  foreach(var line in lines)
  {
   int at=line.IndexOf(call,StringComparison.Ordinal);if(at<0)continue;
   int comment=line.IndexOf("//",StringComparison.Ordinal);
   if(comment<0||at<comment)live=true;
  }
  Assert.True(live,call+" must appear as live code (not after // on its line) in LeashingNativeController.cs");
 }
}
