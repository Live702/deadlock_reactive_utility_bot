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
  Assert.Equal(new[]{"NativeBrainObserver.cs"},readers);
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
 [Fact] public void TheReplicaModuleCannotTouchTheGame()
 {
  var refs=typeof(Bot.Utility.ValveReplica.ValveShadow).Assembly.GetReferencedAssemblies().Select(a=>a.Name).ToArray();
  Assert.DoesNotContain(refs,n=>n!.StartsWith("DeadworksManaged"));                // pure: no game assembly referenced
 }
 [Fact] public void ShadowUsesTheBotsActualDifficultyDefaultEasy()
 {
  Assert.Same(Bot.Utility.ValveReplica.ValveDifficulty.Easy,Bot.Utility.ValveReplica.ValveDifficulty.ForNativeName("Easy"));
  Assert.Same(Bot.Utility.ValveReplica.ValveDifficulty.Medium,Bot.Utility.ValveReplica.ValveDifficulty.ForNativeName("Medium"));
  Assert.Same(Bot.Utility.ValveReplica.ValveDifficulty.Hard,Bot.Utility.ValveReplica.ValveDifficulty.ForNativeName("Hard"));
  Assert.Same(Bot.Utility.ValveReplica.ValveDifficulty.Easy,Bot.Utility.ValveReplica.ValveDifficulty.ForNativeName(null));
  var src=File.ReadAllText(Path.Combine(Root(),"FirstBot","NativeBrainObserver.cs"));
  Assert.Contains("var difficulty=ValveDifficulty.ForNativeName(pawn.BotDifficulty?.ToString());",src);Assert.Contains("ValveHostedThink.Think(difficulty,",src); // tip14: via the shared hosting step
  Assert.DoesNotContain("ValveShadow.Think(ValveDifficulty.Medium",src);
 }
}
