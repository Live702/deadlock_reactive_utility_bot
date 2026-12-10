using Bot.Utility.ValveReplica;
using Xunit;
// tip19d.1 (n2 20:04; n9 156): +0x1890 / +0x1898 / +0x1880 are class A (row t); the shadow takes them from the current read.
public class Tip19d1ClassTests
{
 static string Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d is not null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!.FullName;}
 [Fact] public void TheAbilityChooserWordsAreClassARowT()
 {
  Assert.Equal(ValveInputClass.A,ValveInputClasses.Of("reevaluate +0x1898"));Assert.Equal(ValveInputClass.A,ValveInputClasses.Of("lastAbilityTime +0x1880"));
  Assert.Equal(ValveInputClass.A,ValveInputClasses.Of("pendingAbility +0x1890"));
  Assert.Contains("var cn=cu.Native with{PendingAbility=native.PendingAbility,Reevaluate=native.Reevaluate,LastAbilityTime=native.LastAbilityTime};",File.ReadAllText(Path.Combine(Root(),"FirstBot","NativeBrainObserver.cs")));
 }
}
