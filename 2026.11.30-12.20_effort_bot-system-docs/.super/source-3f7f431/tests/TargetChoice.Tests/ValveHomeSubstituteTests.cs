using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// n8 host-input points 17/25: home and base = own Patron (SUBSTITUTE; no raw GameRules read, n2 14:42 / n1 14:5x).
public class ValveHomeSubstituteTests
{
 static string Root()
 {
  var d=new DirectoryInfo(AppContext.BaseDirectory);
  while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;
  return d!.FullName;
 }
 [Fact] public void PatronIsUsedAsIsForHomeAndBase()
 {
  Assert.Equal(new Vector3(1,2,3),ValveHomeSubstitute.BaseFor(new(1,2,3)));
  Assert.Equal(5f,ValveHomeSubstitute.DistanceToHome2D(new(3,4,99),Vector3.Zero)!.Value,4);   // 2-D, height ignored
  Assert.Null(ValveHomeSubstitute.DistanceToHome2D(Vector3.Zero,null));
  Assert.Null(ValveHomeSubstitute.BaseFor(null));
 }
 [Fact] public void RetreatGoesIdleWithin250OfThePatronSubstitute()
 {
  var d=ValveDifficulty.Easy;
  var near=ValveRetreat.Decide(d,new(10,100,ValveLaneFlag.NotModeled,ValveHomeSubstitute.DistanceToHome2D(new(200,0,0),Vector3.Zero)!.Value,false,false,false));
  Assert.Equal(ValveSchedule.BotIdle,near.Schedule);
  var far=ValveRetreat.Decide(d,new(10,100,ValveLaneFlag.NotModeled,ValveHomeSubstitute.DistanceToHome2D(new(300,0,0),Vector3.Zero)!.Value,false,false,false));
  Assert.Equal(ValveSchedule.BotRetreatWalk,far.Schedule);
 }
 [Fact] public void TaggedSubstituteAndNoRawGameRulesRead()
 {
  Assert.Contains(ValveFairInfo.Tags,t=>t.Input.StartsWith("Retreat.home")&&t.Note.StartsWith("SUBSTITUTE"));
  Assert.Contains(ValveFairInfo.Tags,t=>t.Input.StartsWith("Base point")&&t.Note.StartsWith("SUBSTITUTE"));
  var src=System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(Path.Combine(Root(),"FirstBot","NativeBrainObserver.cs")),@"//[^\n]*","");
  Assert.Contains("DistanceToHome2D(cu.Position,Home(pawn.TeamNum))",src); /* read order: the class-C position of t-1 */Assert.Contains("NativeCandidateInventory.Patron",src);
  Assert.DoesNotContain("GameRules.Pointer",src);   // the only GameRules read is NativeFieldReader's EXACT path (flag-gated)
  Assert.Contains("SUBSTITUTE",File.ReadAllText(Path.Combine(Root(),"docs","valve-replica","pure-module.md")));
 }
 [Fact] public void Spec13HomeIsTheSpawnCentroidAndBrainLaneIsObserved()
 {
  Assert.Equal(new Vector3(-1280,-10016,1231),ValveHomeSubstitute.DlMidtownHome(2));Assert.Equal(new Vector3(1280,10208,1218),ValveHomeSubstitute.DlMidtownHome(3));
  Assert.Equal(new Vector3(2,4,6),ValveHomeSubstitute.Centroid([new(0,0,0),new(4,8,12)]));Assert.Null(ValveHomeSubstitute.Centroid([]));
  var src=File.ReadAllText(Path.Combine(Root(),"FirstBot","NativeBrainObserver.cs"));
  Assert.Contains("Entities.ByDesignerName(\"info_team_spawn\")",src);Assert.Contains("brainLane=NativeBotLane.Read(pawn)",src);
  Assert.Contains(ValveFairInfo.Tags,t=>t.Input.StartsWith("Retreat.home")&&t.Note.Contains("info_team_spawn"));
 }
}
