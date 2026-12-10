using Bot.Utility.ValveReplica;
using System.Text.RegularExpressions;
using Xunit;
// n2 07:05 B3b: the four env-gated NativeAim early returns that skip the replica must refuse the launch and be printed, never assumed unset.
public class ReplicaBypassEnvTests
{
 static string Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!.FullName;}
 static string Src(string f)=>Regex.Replace(File.ReadAllText(Directory.GetFiles(Path.Combine(Root(),"FirstBot"),f,SearchOption.AllDirectories).Single()),@"//[^\r\n]*","");
 static Func<string,string?> Env(params string[] on)=>k=>on.Contains(k)?"1":null;
 [Fact] public void NoBypassOnIsNotRefused()=>Assert.Null(ReplicaBypassEnv.Refusal(Env()));
 [Theory]
 [InlineData("N5_RUNE_PLATFORM_ACCESS")][InlineData("N5_URN")][InlineData("N5_HOLD_DELIVERY")][InlineData("N5_PHASE_ZIPLINE")]
 public void EachBypassAloneRefusesAndIsNamed(string key){var r=ReplicaBypassEnv.Refusal(Env(key));Assert.NotNull(r);Assert.Contains(key+"=1",r);}
 [Fact] public void EveryBypassOnNamesAll()
 {
  var r=ReplicaBypassEnv.Refusal(Env(ReplicaBypassEnv.Keys.Select(k=>k.Key).ToArray()))!;
  foreach(var (key,_) in ReplicaBypassEnv.Keys)Assert.Contains(key+"=1",r);
 }
 [Fact] public void OnlyTheExactValueOneCountsAsOn(){Assert.Null(ReplicaBypassEnv.Refusal(k=>"0"));Assert.Null(ReplicaBypassEnv.Refusal(k=>"true"));}
 [Fact] public void TheReceiptPrintsUnsetInsteadOfOmitting()
 {
  var r=ReplicaBypassEnv.Receipt(Env("N5_URN"));
  Assert.Equal(4,r.Count);Assert.Equal("1",r["N5_URN"]);Assert.Equal("unset",r["N5_HOLD_DELIVERY"]);
 }
 // The key list must be the real gates: each key is read in FirstBot, otherwise the refusal guards nothing.
 [Fact] public void EveryListedKeyIsReadSomewhereInFirstBot()
 {
  var all=string.Join("\n",Directory.GetFiles(Path.Combine(Root(),"FirstBot"),"*.cs",SearchOption.AllDirectories).Select(f=>Regex.Replace(File.ReadAllText(f),@"//[^\r\n]*","")));
  foreach(var (key,_) in ReplicaBypassEnv.Keys)Assert.Contains("\""+key+"\"",all);
 }
}
