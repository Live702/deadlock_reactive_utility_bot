using System.Text.RegularExpressions;
using Xunit;
// n5 / n1 14:5x: N5_VALVE_REPLICA=1 in observe mode is LOG-ONLY. Pinned by source and assembly checks.
public class ValveReplicaLogOnlyTests
{
 static string Root()
 {
  var d=new DirectoryInfo(AppContext.BaseDirectory);
  while(d!=null&&!(Directory.Exists(Path.Combine(d.FullName,"FirstBot"))&&Directory.Exists(Path.Combine(d.FullName,"src","Utility","ValveReplica"))))d=d.Parent;
  return d?.FullName??throw new InvalidOperationException("repo root not found");
 }
 [Fact] public void TheFlagHasExactlyOneReaderTheObserver()
 {
  var readers=Directory.GetFiles(Path.Combine(Root(),"FirstBot"),"*.cs",SearchOption.AllDirectories)
   .Where(f=>File.ReadAllText(f).Contains("ValveReplicaFlag.Enabled")).Select(f=>Path.GetFileName(f)!).ToArray();
  // N5_REPLICA_CONTROL (n6) reads the flag in ReplicaControlFlag to refuse itself without the shadow; it never gathers or thinks.
  Assert.Equal(new[]{"NativeBrainObserver.cs","ReplicaControl.cs"},readers.OrderBy(x=>x,StringComparer.Ordinal).ToArray());
  var users=Directory.GetFiles(Path.Combine(Root(),"FirstBot"),"*.cs",SearchOption.AllDirectories)
   .Where(f=>Regex.IsMatch(File.ReadAllText(f),@"\b(ValveShadow|ValveHostedThink)\.Think\b")).Select(f=>Path.GetFileName(f)!).ToArray();
  Assert.Equal(new[]{"NativeBrainObserver.cs"},users);
 }
 [Fact] public void TheObserverWritesNothingToTheGame()
 {
  var src=Regex.Replace(File.ReadAllText(Path.Combine(Root(),"FirstBot","NativeBrainObserver.cs")),@"//[^\n]*","");  // code only, comments stripped
  // No usercmd / movement / target / AI / schedule write APIs; its only output is the diagnostic journal.
  foreach(var bad in new[]{"SetAiEnabled","MoveTo","SetEnemy","Teleport","Buttons","UserCmd","Usercmd","IN_ATTACK","SetSchedule","ForceButton",".Force(","SetViewAngles","Command(","ExecuteCommand","ClientCommand","Nav.","PathTo"})
   Assert.DoesNotContain(bad,src);
  Assert.Matches(@"m_nCurTask;",src);                                             // reads only
  Assert.DoesNotMatch(@"m_Scheduler\.[A-Za-z_]+\s*=",src);
  Assert.DoesNotMatch(@"brain\.[A-Za-z_]+\s*=[^=]",src);
  Assert.Contains("EvidenceJournalWorker.EnqueueDiagnostic(\"N5_NATIVE_BRAIN_OBSERVE\"",src);
 }
 [Fact] public void NativeFieldReadsAreReadOnly()   // n2 16:41 condition 4
 {
  foreach(var file in new[]{"NativeFieldReader.cs","NativeBrainObserver.cs"})
  {
   var src=Regex.Replace(File.ReadAllText(Path.Combine(Root(),"FirstBot",file)),@"//[^\n]*","");
   foreach(var bad in new[]{"Marshal.Write","WriteInt","WriteByte","WriteInt16","WriteInt64","unsafe","stackalloc","Marshal.Copy","SetString(","NotifyChanged("})Assert.DoesNotContain(bad,src);
   Assert.DoesNotMatch(@"\*\s*\([^)]*\*\)\s*\w+\s*=",src);                                    // no pointer store
  }
  var readers=Directory.GetFiles(Path.Combine(Root(),"FirstBot"),"*.cs",SearchOption.AllDirectories)
   .Where(f=>File.ReadAllText(f).Contains("NativeFieldReader.Read(")).Select(f=>Path.GetFileName(f)!).ToArray();
  Assert.Equal(new[]{"NativeBrainObserver.cs"},readers);
 }
 [Fact] public void TheNavProjectionOnlyQueries()   // rule 12 (n4 tip19b)
 {
  var src=Regex.Replace(File.ReadAllText(Path.Combine(Root(),"FirstBot","NavProjection.cs")),@"//[^\n]*","");
  Assert.Single(Regex.Matches(src,@"\bNav\."));Assert.Contains("Nav.GetNearestPoint(",src);
  foreach(var bad in new[]{"MoveTo","SetMoveInput","WriteMove","PathTo","Teleport"})Assert.DoesNotContain(bad,src);
 }
 [Fact] public void TheReplicaModuleCannotTouchTheGame()
 {
  var refs=typeof(Bot.Utility.ValveReplica.ValveShadow).Assembly.GetReferencedAssemblies().Select(a=>a.Name).ToArray();
  Assert.DoesNotContain(refs,n=>n!.StartsWith("DeadworksManaged"));                // pure: no game assembly referenced
 }
 [Fact] public void ShadowUsesTheBotsActualDifficultyUnknownIsNotEasy()
 {
  Assert.Same(Bot.Utility.ValveReplica.ValveDifficulty.Easy,Bot.Utility.ValveReplica.ValveDifficulty.ForNativeName("Easy"));
  Assert.Same(Bot.Utility.ValveReplica.ValveDifficulty.Medium,Bot.Utility.ValveReplica.ValveDifficulty.ForNativeName("Medium"));
  Assert.Same(Bot.Utility.ValveReplica.ValveDifficulty.Hard,Bot.Utility.ValveReplica.ValveDifficulty.ForNativeName("Hard"));
  Assert.Same(Bot.Utility.ValveReplica.ValveDifficulty.Easy,Bot.Utility.ValveReplica.ValveDifficulty.ForNativeName(null));
  var src=File.ReadAllText(Path.Combine(Root(),"FirstBot","NativeBrainObserver.cs"));
  Assert.Contains("var known=ValveDifficulty.ForNativeNameOrNull(pawn.BotDifficulty?.ToString());",src);Assert.Contains("var host=known is null?null:Host();",src); /* n2 17:46: unknown != Easy */Assert.Contains("ValveHostedThink.Think(difficulty,",src); // tip14: via the shared hosting step
  Assert.DoesNotContain("ValveShadow.Think(ValveDifficulty.Medium",src);
 }
}
// run 152: D3's replicaGoalPreSnap must be on LIVE shadow rows, written from the shared host value like the replay row.
public class ValveLiveRowD3Tests
{
 [Fact] public void LiveRowsCarryReplicaGoalPreSnapFromTheSharedHost()
 {
  var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;
  var live=System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(Path.Combine(d!.FullName,"FirstBot","NativeBrainObserver.cs")),@"//[^\n]*","");
  var replay=File.ReadAllText(Path.Combine(d.FullName,"src","Utility","ValveReplica","ValveReplay.cs"));
  Assert.Contains("replicaGoalPreSnap=reselect&&hosted?.GoalPreSnap",live);
  Assert.Contains("ReplicaGoalPreSnap=reselect&&hosted?.GoalPreSnap",replay);       // the same source on both paths
 }
}
