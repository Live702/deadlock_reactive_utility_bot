using Bot.Utility.ValveReplica;
using Xunit;
// Run 149 fix: steam.inf on the DEPLOYED fixed-path layout (n5 17:10):
//   bot/server/game/citadel/steam.inf, deadworks.exe in bot/server/game/bin/win64, FirstBot.dll in .../managed/plugins.
public class ValveVersionProbeTests
{
 static (string Root,string Exe,string Plugins,string Inf) Layout(bool withInf=true,string version="6883")
 {
  var root=Path.Combine(Path.GetTempPath(),"n4-probe-"+Guid.NewGuid().ToString("N"));
  var game=Path.Combine(root,"bot","server","game");
  var win64=Path.Combine(game,"bin","win64");var plugins=Path.Combine(win64,"managed","plugins");
  Directory.CreateDirectory(plugins);Directory.CreateDirectory(Path.Combine(game,"citadel"));
  var inf=Path.Combine(game,"citadel","steam.inf");
  if(withInf)File.WriteAllText(inf,$"ClientVersion={version}\r\nServerVersion={version}\r\nProductName=citadel\r\n");
  return (root,Path.Combine(win64,"deadworks.exe"),plugins,inf);
 }
 [Fact] public void ProcessExeAnchorFindsTheDeployedSteamInf()
 {
  var l=Layout();
  try
  {
   var p=ValveVersionGuard.Resolve(l.Exe,null,"",File.Exists,File.ReadAllText);              // run 149: empty Assembly.Location
   Assert.Equal(6883,p.Version);Assert.Equal(Path.GetFullPath(l.Inf),p.Path);Assert.Null(ValveVersionGuard.Refusal(p.Version));
   Assert.Single(p.Tried);Assert.EndsWith("(ok)",p.Tried[0]);
  }finally{Directory.Delete(l.Root,true);}
 }
 [Fact] public void BaseDirectoryWalkFindsItWhenTheProcessPathIsUnknown()
 {
  var l=Layout();
  try
  {
   var p=ValveVersionGuard.Resolve(null,l.Plugins+Path.DirectorySeparatorChar,null,File.Exists,File.ReadAllText);
   Assert.Equal(6883,p.Version);Assert.Equal(Path.GetFullPath(l.Inf),p.Path);
  }finally{Directory.Delete(l.Root,true);}
 }
 [Fact] public void MissingOrUnknownVersionIsRefusedWithEveryPathLoggedAndNoDefault()
 {
  var l=Layout(withInf:false);
  try
  {
   var p=ValveVersionGuard.Resolve(l.Exe,l.Plugins,Path.Combine(l.Plugins,"FirstBot.dll"),File.Exists,File.ReadAllText);
   Assert.Null(p.Version);Assert.Equal("ServerVersionUnknown",ValveVersionGuard.Refusal(p.Version));
   Assert.True(p.Tried.Count>=3);Assert.All(p.Tried,t=>Assert.Contains("(absent)",t));
  }finally{Directory.Delete(l.Root,true);}
  var l2=Layout(version:"6884");
  try
  {
   var p=ValveVersionGuard.Resolve(l2.Exe,null,null,File.Exists,File.ReadAllText);
   Assert.Equal(6884,p.Version);Assert.Equal("ServerVersion6884NotAllowed",ValveVersionGuard.Refusal(p.Version));    // found, still refused
  }finally{Directory.Delete(l2.Root,true);}
 }
 // The staged mod-v1 tree: DEADLOCK_CONTEXT_ROOT if set, else <ancestor>/context/<mod-v1> found above the test binary.
 static string? ModRoot()
 {
  var env=Environment.GetEnvironmentVariable("DEADLOCK_CONTEXT_ROOT");if(!string.IsNullOrEmpty(env))return env;
  for(var d=new DirectoryInfo(AppContext.BaseDirectory);d!=null;d=d.Parent)
  {var c=Path.Combine(d.FullName,"context","2026.11.24-18.08_deadlock-bot-mod-v1");if(Directory.Exists(c))return c;}
  return null;
 }
 [Fact] public void TheRealStagedServerResolves()
 {
  // The actual fixed-path layout on this machine (read-only check; skipped when absent).
  var mod=ModRoot();if(mod==null)return;
  var exe=Path.Combine(mod,"bot","server","game","bin","win64","deadworks.exe");
  if(!Directory.Exists(Path.GetDirectoryName(exe)))return;
  var p=ValveVersionGuard.Resolve(exe,null,"",File.Exists,File.ReadAllText);
  Assert.NotNull(p.Version);Assert.EndsWith(Path.Combine("game","citadel","steam.inf"),p.Path);   // found and read; at rest bot\server is
  // another build (6868 outside a run; the fixed-path swap puts 6883 there during runs), which the guard then refuses by name.
 }
 [Fact] public void TheStaged6883TreeResolvesAndIsAllowed()
 {
  var mod=ModRoot();if(mod==null)return;
  var exe=Path.Combine(mod,"bot-6883","server","game","bin","win64","deadworks.exe");
  if(!File.Exists(Path.Combine(Path.GetDirectoryName(exe)!,"..","..","citadel","steam.inf")))return;
  var p=ValveVersionGuard.Resolve(exe,null,"",File.Exists,File.ReadAllText);
  Assert.Equal(6883,p.Version);Assert.Null(ValveVersionGuard.Refusal(p.Version));
 }
 [Fact] public void ReaderAnchorsOnProcessPathWithNoAssemblyLocationAndNoEmptyCatch()
 {
  var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;
  var src=System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(Path.Combine(d!.FullName,"FirstBot","NativeFieldReader.cs")),@"//[^\n]*","");
  Assert.Contains("ValveVersionGuard.Resolve(Environment.ProcessPath",src);Assert.DoesNotContain("Assembly.Location",src);
  Assert.DoesNotMatch(@"catch\s*\{\s*\}",src);Assert.DoesNotMatch(@"catch\s*\{\s*return null;\s*\}",src);
  Assert.Contains("N5_VERSION_PROBE",src);
 }
}
