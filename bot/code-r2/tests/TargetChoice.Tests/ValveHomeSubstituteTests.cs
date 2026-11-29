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
 // n2 16:52 / n1: the EXACT GameRules points replace the substitutes; the substitutes remain only as a tagged fallback, and the
 // raw reads live ONLY in the guarded GameRulesPointReader (never in the observer itself).
 [Fact] public void ExactPointsFirstSubstituteFallbackAndRawReadsOnlyInTheGuardedReader()
 {
  Assert.Contains(ValveFairInfo.Tags,t=>t.Input.StartsWith("Retreat.home")&&t.Note.StartsWith("EXACT")&&t.Note.Contains("SUBSTITUTE fallback"));
  Assert.Contains(ValveFairInfo.Tags,t=>t.Input.StartsWith("Base point")&&t.Note.StartsWith("EXACT")&&t.Note.Contains("SUBSTITUTE fallback"));
  var src=System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(Path.Combine(Root(),"FirstBot","NativeBrainObserver.cs")),@"//[^\n]*","");
  Assert.Contains("HomeDistance2D(pawn)",src);Assert.Contains("NativeCandidateInventory.Patron",src);           // the fallback is still there
  Assert.DoesNotContain("GameRules.Pointer",src);Assert.DoesNotContain("Marshal.",src);                           // no raw read in the observer
  var readers=Directory.GetFiles(Path.Combine(Root(),"FirstBot"),"*.cs",SearchOption.AllDirectories).Where(f=>File.ReadAllText(f).Contains("GameRules.Pointer")).Select(Path.GetFileName).ToArray();
  Assert.Equal(new[]{"GameRulesPointReader.cs"},readers);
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
