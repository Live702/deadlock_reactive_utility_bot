using Bot.Utility.ValveReplica;
using Xunit;
// N5_NATIVE_OBSERVE_EXTRA (USER 16:38: richer logging through existing interfaces): source pins + the fair usable test.
public class NativeObserveExtrasTests
{
 static string Src(string f)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",f));
 }
 [Fact]public void FlaggedOffByDefaultObserveOnlyAndSchemaNamed()
 {
  var s=Src("NativeObserveExtras.cs");
  Assert.Contains("Environment.GetEnvironmentVariable(\"N5_NATIVE_OBSERVE_EXTRA\")==\"1\"",s);
  foreach(var f in new[]{"m_pNavigator","m_pPath","m_nSerialNumber","m_vGoalBasePos_Initial","m_vGoalActualPos_Initial","m_flPathCreationTime","m_bSuccess","m_nFailureCode","m_eAttachState","m_flDamagedTime","m_flCooldownEnd","EModifierState.InFountain"})Assert.Contains(f,s);
  Assert.Contains("observeOnly=true,policyInput=false,commands=0",s);
  Assert.DoesNotContain("Set(",s);Assert.DoesNotContain("MoveTo",s);Assert.DoesNotContain("Marshal",s);Assert.DoesNotContain("+0x",s);   // no write, no raw offset
 }
 [Fact]public void TheThinkRowCarriesTheReplayFieldNames()
 {
  var o=Src("NativeBrainObserver.cs");
  foreach(var f in new[]{"brainLane,","zipAttachState=","zipDamagedTime=","zipCooldownEnd=","zipUsable=","inFountain=","usingZipline=","holdingIdol=","NativeObserveExtras.Path("})Assert.Contains(f,o);
 }
 [Theory]
 [InlineData(true,10f,9f,0f,true)][InlineData(true,10f,11f,0f,false)]     // fountain: cooldown end
 [InlineData(false,10f,99f,0f,true)][InlineData(false,10f,99f,8f,false)][InlineData(false,11f,99f,8f,true)]   // elsewhere: damaged + 3 s
 public void ZiplineUsableFair(bool fountain,float now,float cooldownEnd,float damaged,bool usable)
  =>Assert.Equal(usable,ValveZiplineData.UsableFair(fountain,now,cooldownEnd,damaged));
 [Fact]public void UsableIsUnknownWithoutTheFountainState()=>Assert.Null(ValveZiplineData.UsableFair(null,1,0,0));
}
