using Bot.Utility;
using Xunit;
using R=Bot.Utility.LocketCastPolicy.Reason;
// Option B: our own Restorative Locket cast (N5_LOCKET_CAST).
public class LocketCastPolicyTests
{
 [Theory]
 [InlineData(100f,1000f,1,false,false,9.0,R.Survive)]   // 1/10 HP, one stack: survive
 [InlineData(125f,1000f,1,false,false,9.0,R.Survive)]   // exactly 1/8
 [InlineData(400f,1000f,5,false,false,9.0,R.Heal)]      // below half, enough stacks
 [InlineData(400f,1000f,4,false,false,9.0,R.NoStacks)]  // below half, too few stacks
 [InlineData(100f,1000f,0,false,false,9.0,R.NoStacks)]
 [InlineData(600f,1000f,25,false,false,9.0,R.None)]     // healthy: keep it
 [InlineData(100f,1000f,9,true,false,9.0,R.OnCooldown)]
 [InlineData(100f,1000f,9,false,true,9.0,R.Disabled)]   // stunned/silenced
 [InlineData(100f,1000f,9,false,false,.5,R.Recent)]     // no double press
 public void Decides(float hp,float max,int stacks,bool cd,bool disabled,double since,R expected)
  =>Assert.Equal(expected,LocketCastPolicy.Decide(hp,max,stacks,cd,disabled,since));
 [Fact]public void MissingDataCastsNothing()
 {
  Assert.Equal(R.Unknown,LocketCastPolicy.Decide(null,1000,5,false,false,9));Assert.Equal(R.Unknown,LocketCastPolicy.Decide(100,1000,null,false,false,9));
  Assert.Equal(R.Unknown,LocketCastPolicy.Decide(100,1000,5,null,false,9));Assert.Equal(R.Unknown,LocketCastPolicy.Decide(0,1000,5,false,false,9));
  Assert.False(LocketCastPolicy.Cast(R.Unknown));
 }
 [Fact]public void TheButtonComesFromTheItemsOwnSlot()
 {
  Assert.Equal(0x2000000000UL,LocketCastPolicy.ItemButton(4));Assert.Equal(0x4000000000UL,LocketCastPolicy.ItemButton(5));
  Assert.Equal(0x8000000000UL,LocketCastPolicy.ItemButton(6));Assert.Equal(0x10000000000UL,LocketCastPolicy.ItemButton(7));
  Assert.Equal(0UL,LocketCastPolicy.ItemButton(3));Assert.Equal(0UL,LocketCastPolicy.ItemButton(8));
 }
 static string Source(string file)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
 }
 [Fact]public void FlaggedOrdinaryInputOnlyOnTheAiOffPath()
 {
  string s=Source("LeashingNativeController.LocketCast.cs");
  Assert.Contains("Environment.GetEnvironmentVariable(\"N5_LOCKET_CAST\")==\"1\"",s);Assert.Contains("if(!LocketCastEnabled||!pawn.IsAlive)return 0;",s);
  Assert.DoesNotContain("ExecuteAbility(",s);Assert.DoesNotContain("ExecuteAbilityBySlot(",s);Assert.DoesNotContain("ResetAbilityCooldown",s);Assert.DoesNotContain("m_nNumStacks=",s);
  Assert.Contains("|reload|locket;",Source("LeashingNativeController.cs"));
 }
}
