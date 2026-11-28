using Xunit;
// n1 05:4x: player-legit buy route when buyitem is not a registered ConCommand (N5_BUY_CLIENT_COMMAND).
public class BuyClientCommandRouteTests
{
 static string Source(string file)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
 }
 [Fact]public void FlaggedOnlyWhenTheRegisteredRouteIsAbsent()
 {
  string s=Source("PurchasePortIntegration.cs");
  Assert.Contains("Environment.GetEnvironmentVariable(\"N5_BUY_CLIENT_COMMAND\")==\"1\"",s);
  Assert.Contains("ClientCommandRoute=>CommandEnabled&&ClientCommandRequested&&!RegisteredCommand",s);
  Assert.Contains("return HookResult.Continue;",s);   // observe only, never blocks a command
 }
 [Fact]public void UsesThePlayersBuyitemOnTheClientCommandPathAndJudgesTheOutcome()
 {
  string p=Source("LeashingNativeController.Purchases.cs");
  Assert.Contains("Server.ClientCommand(pawn.Controller!.Slot,\"buyitem \"+item)",p);
  Assert.Contains("acquired=after.ItemCount>p.Before.ItemCount",p);
  Assert.DoesNotContain("AddItem(",p);Assert.DoesNotContain("TryAddItem(",p);Assert.DoesNotContain("ModifyCurrency(",p);
 }
}
