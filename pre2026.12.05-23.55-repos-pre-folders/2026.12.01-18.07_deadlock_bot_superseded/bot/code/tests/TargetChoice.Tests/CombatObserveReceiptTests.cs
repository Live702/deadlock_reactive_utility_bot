using System.Text.RegularExpressions;
using Xunit;
// N5_COMBAT observe receipt: the RECEIPTS cover the unowned observe seats; control and the B-aim parity hook stay owned-only.
public class CombatObserveReceiptTests
{
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 static string Src=>File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","CombatController.cs"));
 [Theory]
 [InlineData("native-damage-hook")][InlineData("native-applied-damage")][InlineData("native-ability-event")][InlineData("native-kill-event")]
 public void EachReceiptIsGatedByReceiptedAndTagsObserveSeats(string kind)
 {
  var s=Src;int at=s.IndexOf("Log(\""+kind+"\"",StringComparison.Ordinal);Assert.True(at>0);
  var head=s[Math.Max(0,at-260)..at];Assert.Contains("Receipted(",head);
  Assert.Contains("observeSeat=",s.Substring(at,200));
 }
 [Fact] public void ReceiptedIsOwnedOrObserveSeatOnly()
  =>Assert.Contains("static bool Receipted(uint h)=>BotOwnership.Contains(h)||ObserveFixture.Lanes.ContainsKey(h);",Src);
 [Fact] public void TheBAimParityHookAndTheControlPathsStayOwnedOnly()
 {
  var s=Src;Assert.Contains("if(actor is {} owned && BotOwnership.Contains(owned)) LeashingNativeController.BAimObserveDamage(e);",s);
  Assert.DoesNotContain("ObserveFixture.Lanes",s[..s.IndexOf("static bool Receipted",StringComparison.Ordinal)]);   // nothing before the receipts reads observe seats
 }
 [Fact] public void ObserveSeatsGetADamageTakenReceiptAndItWritesNothing()
 {
  var s=Src;int at=s.IndexOf("Log(\"native-damage-taken\"",StringComparison.Ordinal);Assert.True(at>0);
  var block=s[s.LastIndexOf("if(ObserveFixture.Lanes.ContainsKey(e.Entity.EntityHandle))",at,StringComparison.Ordinal)..s.IndexOf("});",at,StringComparison.Ordinal)];
  Assert.DoesNotMatch(@"\b(e\.Info\.\w+|e\.Entity\.\w+)\s*=[^=]",block);Assert.DoesNotContain("SetMoveInput",block);
 }
}
