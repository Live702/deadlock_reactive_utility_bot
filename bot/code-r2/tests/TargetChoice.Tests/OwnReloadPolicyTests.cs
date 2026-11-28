using Bot.Utility;
using Xunit;
using R=Bot.Utility.OwnReloadPolicy.Reason;
// Option B R1: our own reload with the AI OFF (N5_OWN_RELOAD).
public class OwnReloadPolicyTests
{
 [Theory]
 [InlineData(0,20,false,true,0f,R.Empty)]        // empty: reload even while wanting to fire
 [InlineData(0,20,true,false,9f,R.InReload)]     // never re-press during the native reload
 [InlineData(9,20,false,false,1.5f,R.TopUp)]     // below half after 1.5 s quiet
 [InlineData(9,20,false,false,1.4f,R.None)]      // not quiet long enough
 [InlineData(10,20,false,false,9f,R.None)]       // exactly half is not below half
 [InlineData(3,20,false,true,9f,R.Firing)]       // a wanted shot with rounds left is never interrupted
 public void Decides(int clip,int size,bool inReload,bool fire,float quiet,R expected)=>Assert.Equal(expected,OwnReloadPolicy.Decide(clip,size,inReload,fire,quiet));
 [Fact]public void MissingClipDataPressesNothing()
 {
  Assert.Equal(R.Unknown,OwnReloadPolicy.Decide(null,20,false,false,9));
  Assert.Equal(R.Unknown,OwnReloadPolicy.Decide(0,20,null,false,9));
  Assert.Equal(R.None,OwnReloadPolicy.Decide(3,null,false,false,9));   // no clip size: only the empty rule applies
  Assert.False(OwnReloadPolicy.Press(R.Unknown));Assert.True(OwnReloadPolicy.Press(R.Empty));Assert.True(OwnReloadPolicy.Press(R.TopUp));
 }
 static string Source(string file)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
 }
 [Fact]public void WiredFlaggedOnTheAiOffButtonPath()
 {
  Assert.Contains("Environment.GetEnvironmentVariable(\"N5_OWN_RELOAD\")==\"1\"",Source("LeashingNativeController.OwnReload.cs"));
  Assert.Contains("if(!OwnReloadEnabled)return 0;",Source("LeashingNativeController.OwnReload.cs"));
  Assert.Contains("ulong buttons=movement|(fire?(ulong)InputButton.Attack:0)|reload|locket;",Source("LeashingNativeController.cs"));
 }
}
