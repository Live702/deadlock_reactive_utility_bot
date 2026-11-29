using Bot.Utility.ValveReplica;
using Xunit;
// tip19c (n2 19:13; n8 19:18 / n1): every-frame brain words, the brain modifier count, the post-entity-think crate probe.
public class Tip19cProbeTests
{
 static string Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d is not null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!.FullName;}
 static string Src(string f)=>System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(Path.Combine(Root(),"FirstBot",f)),@"//[^\n]*","");
 [Fact] public void OffsetsAreTheDecodedOnes()
 {
  Assert.Equal(0x32c,ValveNativeOffsets.GameRulesTimeLastSpawnCrates);Assert.Equal(0x364,ValveNativeOffsets.GameRulesNotifiedNextCrateSpawn);Assert.Equal(0x15f4,ValveNativeOffsets.GameRulesCheckIdleTimerTimestamp);Assert.Equal(0x15f0,ValveNativeOffsets.GameRulesCheckIdleTimerDuration);
  Assert.Equal(0x1890,ValveNativeOffsets.PendingAbility);Assert.Equal(0x1880,ValveNativeOffsets.LastAbilityTime);Assert.Equal(0x1898,ValveNativeOffsets.Reevaluate);
 }
 [Fact] public void TheProbesRunEveryFrameAndOnEveryRow()
 {
  var o=Src("NativeBrainObserver.cs");
  int frame=o.IndexOf("protected override void OnGameFrameCore");Assert.True(frame>0);
  Assert.True(o.IndexOf("CrateProbe(tick)",frame)>frame&&o.IndexOf("CrateProbe(tick)",frame)<o.IndexOf("foreach(var handle",frame));   // once per frame, before the bots
  Assert.True(o.IndexOf("BrainWordsFrame(handle,life,tick,pawn);")<o.IndexOf("if(!_sampler.ShouldEmit("));                         // before the sampler can skip
  Assert.Contains("checkIdleTimerTimestamp=idleTimer,checkIdleTimerDuration=idleDuration",o);Assert.Contains("curTime=GlobalVars.CurTime",o);
  Assert.Contains("brainWords=new{",o);Assert.Contains("brainModifierCount=BrainModifierCount(pawn)",o);
  Assert.DoesNotContain("reselect?new{pendingAbility",o);
 }
 [Fact] public void TheReadersAreReadOnlyAndGuarded()
 {
  var r=Src("NativeFieldReader.cs");
  foreach(var m in new[]{"GameRulesByte(","BrainWords("})
  {
   int i=r.IndexOf("internal static",r.IndexOf(m)-200);var body=r.Substring(r.IndexOf(m),600);
   Assert.Contains("Refusal is not null",body);Assert.Contains("catch(Exception",body);Assert.DoesNotContain("Marshal.Write",body);
  }
  Assert.DoesNotContain("Marshal.Write",r);
 }
}
public class Tip19cSeenStoreTests
{
 [Fact] public void TheSeenListIsInTheLostStoreCheck()
 {
  var read=new ValveNativeFields{SeenUnits=null,TimeLastLook=null,Errors=[]};
  Assert.Contains("seenUnits",read.NotStored());Assert.Contains("timeLastLook",read.NotStored());           // read, no error, null: a lost store
  var named=new ValveNativeFields{SeenUnits=null,TimeLastLook=null,Errors=["SeenCount(999)"]};
  Assert.DoesNotContain("seenUnits",named.NotStored());Assert.DoesNotContain("timeLastLook",named.NotStored());   // the reader named its failure
  Assert.DoesNotContain("seenUnits",new ValveNativeFields{SeenUnits=[1u],TimeLastLook=3f,Errors=[]}.NotStored());
 }
}
public class Tip19cLaneOpenTests
{
 [Fact] public void LaneOnePathsOneAndThreeAreBneUntilTheCountRule()   // n1: mark lane 1 p1 / p3 BNE until n8 gives the count rule
 {
  Assert.Null(ValveLanePathTable.ExactNodes(1,1));Assert.Null(ValveLanePathTable.ExactNodes(1,3));
  Assert.NotNull(ValveLanePathTable.ExactNodes(1,0));Assert.NotNull(ValveLanePathTable.ExactNodes(4,1));
  Assert.Null(ValveLanePathTable.ExactNodesInLane(1));                     // the snap searches the whole lane
  Assert.NotNull(ValveLanePathTable.ExactNodesInLane(4));Assert.NotNull(ValveLanePathTable.ExactNodesInLane(6));
 }
}
public class Tip19dLaneExactTests
{
 [Fact] public void TheExactTableHostDecidesFOnlyOnFullyExactLanes()
 {
  var src=File.ReadAllText(Path.Combine(new DirectoryInfo(AppContext.BaseDirectory).Parent!.Parent!.Parent!.Parent!.Parent!.FullName,"src","Utility","ValveReplica","ValveReplayHost.cs"));
  Assert.Contains("fF=!LaneExact(l)?null:",src);Assert.Contains("if(lanePaths is not null&&!LaneExact(lane))return null;",src);
  var h=ValveReplayHost.FromExactLaneTable();
  Assert.Null(h.Front([new(2,"patron",true,new(0,-10000,0)),new(3,"patron",true,new(0,10000,0))],2,1,600f));   // lane 1: BNE
  Assert.Contains("Where(l=>ValveLanePathTable.ExactNodesInLane(l) is not null)",src);
  Assert.Equal(new[]{4,6},ValveLanePathTable.Paths.Select(p=>p.Lane).Distinct().Where(l=>ValveLanePathTable.ExactNodesInLane(l) is not null).OrderBy(x=>x).ToArray());
 }
}
public class Tip19dRetentionStoreTests
{
 [Fact] public void RetentionFieldsAreInTheLostStoreCheck()
 {
  Assert.Contains("repickDeadline",new ValveNativeFields{Errors=[]}.NotStored());Assert.Contains("enemyChoiceDirty",new ValveNativeFields{Errors=[]}.NotStored());
  Assert.DoesNotContain("repickDeadline",new ValveNativeFields{Errors=["RepickDeadline(99)"]}.NotStored());
  Assert.DoesNotContain("enemyChoiceDirty",new ValveNativeFields{Errors=["NoEnemyServices"]}.NotStored());
 }
}
