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
  Assert.True(o.IndexOf("BrainWordsFrame(handle,life,tick,pawn);")<o.IndexOf("_sampler.ShouldEmit(handle"));                         // before the sampler can skip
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
 [Fact] public void NoPathIsOpenAfterTheAdaptiveLength()   // n7 7377d39: all 12 paths match Valve's count
 {
  Assert.Empty(ValveLanePathTable.CountOpen);
  foreach(var l in new[]{1,4,6}){Assert.NotNull(ValveLanePathTable.ExactNodesInLane(l));for(int p=0;p<4;p++)Assert.NotNull(ValveLanePathTable.ExactNodes(l,p));}
 }
}
public class Tip19dLaneExactTests
{
 [Fact] public void TheExactTableHostDecidesFOnlyOnFullyExactLanes()
 {
  var src=File.ReadAllText(Path.Combine(new DirectoryInfo(AppContext.BaseDirectory).Parent!.Parent!.Parent!.Parent!.Parent!.FullName,"src","Utility","ValveReplica","ValveReplayHost.cs"));
  Assert.Contains("fF=!LaneExact(l)?null:",src);Assert.Contains("if(lanePaths is not null&&!LaneExact(lane))return null;",src);
  Assert.Contains("Where(l=>ValveLanePathTable.ExactNodesInLane(l) is not null)",src);
  Assert.Equal(new[]{1,4,6},ValveLanePathTable.Paths.Select(p=>p.Lane).Distinct().Where(l=>ValveLanePathTable.ExactNodesInLane(l) is not null).OrderBy(x=>x).ToArray());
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
public class Tip19dSamplerTests
{
 static string Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d is not null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!.FullName;}
 static string Src(string f)=>System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(Path.Combine(Root(),"FirstBot",f)),@"//[^\n]*","");
 [Fact] public void TheSamplerIsProfiledPerSectionAndProvedIdentical()   // n2 19:47 (1) profile, (2) same capture cheaper, (3) proof
 {
  var o=Src("NativeBrainObserver.cs");var p=Src("ObserverProfile.cs");
  foreach(var sec in new[]{"Frame","GameStateIdol","CrateProbe","BotTotal","BrainWords","CaptureC","EmitPath","ListsCur","IdentityCheck"})Assert.Contains(sec,p);
  Assert.Contains("\"sampler-profile\"",p);Assert.DoesNotContain("new List",p.Substring(p.IndexOf("Add(S s")));
  Assert.Contains("Environment.GetEnvironmentVariable(\"N4_SAMPLER_IDENTITY_CHECK\")==\"1\"",o);
  Assert.Contains("lc.Item3.SequenceEqual(HostTroopers(tick))",o);
  Assert.Contains("var native=cNow?.Native??NativeFieldReader.Read(pawn);",o);
  Assert.Contains("JsonSerializer.Serialize(native)==System.Text.Json.JsonSerializer.Serialize(NativeFieldReader.Read(pawn,resolvePerGroup:true))",o);
  // the lean census keeps HostTroopers' filters and fields
  var lean=o.Substring(o.IndexOf("HostTroopersLean(int tick)\n"));lean=lean.Substring(0,lean.IndexOf("private int _leanCapacity"));
  Assert.Contains("!t.IsAlive||t.Health<=0||t.IsDormant",lean);Assert.Contains("list.Add(new(t.TeamNum,true,t.Position));",lean);
  Assert.Contains("h is{IsValid:true,IsAlive:true}&&h.Health>0)list.Add(new(h.TeamNum,true,h.Position));",lean);Assert.DoesNotContain("CandidateStates",lean);
  // no thinning: every probe row is still written
  Assert.Contains("@event=\"frame-probe\"",o);Assert.Contains("@event=\"brain-words\"",o);
 }
}
public class Tip19dStandRowTests
{
 static string Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d is not null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!.FullName;}
 [Fact] public void StandRowsCarryPAndTheAlongFrontDirection()   // n1 19:5x item (3); n8 19:39
 {
  var o=File.ReadAllText(Path.Combine(Root(),"FirstBot","NativeBrainObserver.cs"));
  Assert.Contains("standP=reselect?A(hosted?.LaneFrontP):null,",o);
  Assert.Contains("standAlongFrontDir=reselect?AlongFront(hosted?.LaneFrontP,hosted?.EnemyFront):null,",o);
  Assert.Contains("float dx=f.X-a.X,dy=f.Y-a.Y,l=MathF.Sqrt(dx*dx+dy*dy);",o);Assert.Contains("new[]{dx/l,dy/l,0f}",o);
 }
}
public class Tip19eOrbStoreTests
{
 [Fact] public void TheOrbTargetIsInTheLostStoreCheck()
 {
  Assert.Contains("orbTargetHandle",new ValveNativeFields{Errors=[]}.NotStored());
  Assert.DoesNotContain("orbTargetHandle",new ValveNativeFields{Errors=["NoPlayerBot"]}.NotStored());
 }
}
public class Tip19eMergePinTests
{
 static string Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d is not null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!.FullName;}
 [Fact] public void TheShadowKeepsEveryMergedInput()   // n4: a merge dropped these silently once (ef28372 -X theirs); pin them
 {
  var o=File.ReadAllText(Path.Combine(Root(),"FirstBot","NativeBrainObserver.cs"));
  foreach(var f in new[]{"EnemyMemory=memEntries,PickLos=pickLos,BotOrigin=pawn.Position","CurrentEnemy=enemy,CurrentEnemyFacts=","RepickDeadline=native.RepickDeadline,EnemyChoiceDirty=native.EnemyChoiceDirty",
   "BotObscured=cl.Obscured","SpotWorld=SpotWorld(pawn,tick,mode,native)","ReturnIdolHosted=ReturnIdolHosted(pawn,cu)","RetrieveIdol=RetrieveIdolDerived(pawn,handle,tick)","(native.Skipped is null?native.WorkingLane:null)??brainLane"})
   Assert.Contains(f,o);
 }
}
public class Tip19eRelabelTests
{
 static string Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d is not null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!.FullName;}
 [Fact] public void SafeSpotIsInterpretedAndARespawnFrameIsBne()   // n2 20:20 / 20:23
 {
  var o=File.ReadAllText(Path.Combine(Root(),"FirstBot","NativeBrainObserver.cs"));var h=File.ReadAllText(Path.Combine(Root(),"src","Utility","ValveReplica","ValveReplayHost.cs"));
  Assert.Contains("new(\"safeSpotTests\",\"Interpreted\",D,",o);Assert.DoesNotContain("new(\"safeSpotTests\",\"Exact\"",o);
  Assert.Contains("note+=\";SafeSpotInterpreted\";",h);Assert.DoesNotContain("SafeSpotExact\"",h);
  Assert.Contains("var cl=cNow!;",o);Assert.DoesNotContain("respawnFrame?cu:cNow",o);
  Assert.Contains("respawnFrame?new(\"respawnFrame\",true,S,",o);Assert.Contains("respawnFrame:respawnFrameLogged",o);
 }
}
