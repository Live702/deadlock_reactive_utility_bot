using Bot.Utility.ValveReplica;
using Xunit;
// n2 18:29 provenance-against-null and n1 18:2x lost-store check in the ONE row-contract writer.
public class ValveContractChecksTests
{
 static ValveRowContractInput In(params ValveInputRecord[] i)=>new(){Mode=ValveInputMode.Exact,Inputs=i};
 [Fact] public void NativeReadButNullIsDemotedAndNamed()
 {
  var row=ValveRowContract.Write(In(new("health",900,ValveProvenance.NativeRead),new("workingLane",null,ValveProvenance.NativeRead),new("stand",null,ValveProvenance.CapturedRow)));
  Assert.Equal(new[]{"ProvenanceNull:workingLane","ProvenanceNull:stand"},(string[])row["contractViolations"]!);
  var prov=(Dictionary<string,object?>)row["inputProvenance"]!;
  Assert.Equal("substitute",((Dictionary<string,object?>)prov["workingLane"]!)["source"]);Assert.Equal("native-read",((Dictionary<string,object?>)prov["health"]!)["source"]);
  Assert.StartsWith("Hosted;Substitute:",(string)row["hostNote"]!);                                   // so identity.py step 0 fails the row
 }
 [Fact] public void CleanRowsHaveNoViolations()
 {
  Assert.Empty((string[])ValveRowContract.Write(In(new("enemy",null,ValveProvenance.NativeRead),new("enemyPosition",null,ValveProvenance.NativeRead)))["contractViolations"]!); // "no enemy" is a value
  var row=ValveRowContract.Write(In(new("health",900,ValveProvenance.NativeRead),new("lane",null,ValveProvenance.Substitute,null,"not read: NoPlayerBot")));
  Assert.Empty((string[])row["contractViolations"]!);
 }
 [Fact] public void ALostStoreIsDetectedAndExplainedNullsAreNot()
 {
  // tip18f/19a: read with no skip and no error, but the record lacks the values
  var lost=new ValveNativeFields{ServerVersion=6883,TargetSlot=new(1,2,3),PendingAbility=0xffff,Reevaluate=false,LastAbilityTime=1,HeldMask=0,PressedMask=0,
   ZiplineDamagedTime=0,ZiplineAttachState=0,LaneObjective=1,LastLaneChangeTime=1,Conditions=[0u,0,0,0],SeenUnits=[],TimeLastLook=1,RepickDeadline=1,EnemyChoiceDirty=false,OrbTargetHandle=0};
  Assert.Equal(new[]{"workingLane","assignedLane","recentDamage","nextRollTime","unseenA","unseenB"},lost.NotStored());
  Assert.DoesNotContain((lost with{Errors=["NoPlayerBot"]}).NotStored(),k=>k is "workingLane" or "assignedLane");  // explained by the group error
  Assert.Empty((lost with{Skipped="ServerVersionUnknown"}).NotStored());
  var row=ValveRowContract.Write(In(new ValveInputRecord("health",900,ValveProvenance.NativeRead)) with{NotStored=lost.NotStored()});
  Assert.Contains("NotStored:workingLane",(string[])row["contractViolations"]!);
 }
}
public class ValveFlagAgreementTests
{
 static ValveRowContractInput In(params ValveInputRecord[] r)=>new(){Inputs=r,Mode=ValveInputMode.Exact};
 [Fact] public void ALabelThatDisagreesWithItsFlagFailsTheRow()   // n2 20:33 (157: flag on, label substitute)
 {
  var bad=ValveRowContract.Write(In(new ValveInputRecord("laneNodes",12,ValveProvenance.Substitute)) with{FlagRequires=new Dictionary<string,ValveProvenance>{["laneNodes"]=ValveProvenance.NativeRead}});
  Assert.Contains("ProvenanceFlagMismatch:laneNodes(substitute!=native-read)",(string[])bad["contractViolations"]!);
  var ok=ValveRowContract.Write(In(new ValveInputRecord("laneNodes",12,ValveProvenance.NativeRead)) with{FlagRequires=new Dictionary<string,ValveProvenance>{["laneNodes"]=ValveProvenance.NativeRead}});
  Assert.DoesNotContain((string[])ok["contractViolations"]!,v=>v.StartsWith("ProvenanceFlag"));
  var off=ValveRowContract.Write(In(new ValveInputRecord("laneNodes",3,ValveProvenance.Substitute)) with{FlagRequires=new Dictionary<string,ValveProvenance>{["laneNodes"]=ValveProvenance.Substitute}});
  Assert.DoesNotContain((string[])off["contractViolations"]!,v=>v.StartsWith("ProvenanceFlag"));
 }
}
// n4 2026.11.30 run 158 abort: safeSpotTests listed "orbTarget" as a FROM input that was never recorded, so ValveRowContract.Write threw on EVERY
// re-selection row, the observer's catch swallowed it after the sampler had updated its slot, and run 158 had 0 re-selection rows (nativeFields null
// on every surviving row). These tests pin the cause, the fix and the no-silent-loss guard.
public class ObserverContractInputsTests
{
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 static string Obs=>File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeBrainObserver.cs"));
 static string InputsBlock()
 {
  var s=Obs;int a=s.IndexOf("var inputs=new List<Bot.Utility.ValveReplica.ValveInputRecord>",StringComparison.Ordinal),b=s.IndexOf("var picked=shadow.Strict.Schedule;",StringComparison.Ordinal);
  Assert.True(a>0&&b>a);return s.Substring(a,b-a);
 }
 [Fact] public void EveryDerivedFromNameIsARecordedInput()
 {
  var block=InputsBlock();
  var names=System.Text.RegularExpressions.Regex.Matches(block,"new\\(\"([A-Za-z0-9]+)\"").Select(m=>m.Groups[1].Value).ToHashSet();
  var froms=System.Text.RegularExpressions.Regex.Matches(block,",D,\\[([^\\]]*)\\]").SelectMany(m=>System.Text.RegularExpressions.Regex.Matches(m.Groups[1].Value,"\"([A-Za-z0-9]+)\"").Select(x=>x.Groups[1].Value)).ToList();
  Assert.NotEmpty(froms);Assert.Empty(froms.Where(f=>!names.Contains(f)).Distinct());
  Assert.Contains("orbTarget",names);
 }
 [Fact] public void AChangedBrainWordIsSubstituteForItsReaders_n2_0539()
 {
  // +0x1890 and +0x1898 changed t-1 -> t (or t-1 unknown) are BNE; unchanged keeps native-read. The flag comes from the every-frame BrainWordsFrame.
  var block=InputsBlock();var o=Obs;
  Assert.Contains("_bwChanged[handle]=(",o);
  Assert.Contains("bwc.P?new(\"pendingAbility\",native.PendingAbility,S",block);
  Assert.Contains("bwc.R?new(\"reevaluate\",native.Reevaluate,S",block);
  Assert.Contains("new(\"pendingAbility\",native.PendingAbility,N",block);
  Assert.Contains("new(\"reevaluate\",native.Reevaluate,N",block);
  // an unknown t-1 (no entry, new life) counts as changed, never as unchanged
  // n2 05:55: adjacency. An equal word across a skipped frame (prev.Tick != tick-1) or a new life is "changed", never native-read.
  Assert.Contains("bool adj=had&&prev.Life==life&&prev.Tick==tick-1;",o);
  Assert.Contains("_bwChanged[handle]=(!adj||prev.P!=p,!adj||prev.L!=l,!adj||prev.R!=r);",o);
  Assert.DoesNotContain("!had||prev.Life!=life||prev.P!=p",o);
  Assert.Contains("_bwChanged.TryGetValue(handle,out var bw0)?bw0:(true,true,true)",o);
 }
 [Fact] public void TheWriterThrowsOnAnUnrecordedFromSoTheGuardMatters()
 {
  var bad=new ValveRowContractInput{Mode=ValveInputMode.Exact,Inputs=[new("safeSpotTests","Interpreted",ValveProvenance.Derived,["orbTarget"])]};
  Assert.Throws<InvalidOperationException>(()=>ValveRowContract.Write(bad));
  var ok=new ValveRowContractInput{Mode=ValveInputMode.Exact,Inputs=[new("orbTarget",7u,ValveProvenance.NativeRead),new("safeSpotTests","Interpreted",ValveProvenance.Derived,["orbTarget"])]};
  Assert.Empty((string[])ValveRowContract.Write(ok)["contractViolations"]!);
 }
 [Fact] public void AWriterFaultNeverLosesTheReselectionRowSilently()
 {
  var s=Obs;int at=s.IndexOf("if(reselect&&shadow is{} cs)",StringComparison.Ordinal);Assert.True(at>0);
  var w=s.Substring(at,Math.Min(900,s.Length-at));Assert.Contains("try{row=Merge(row,RowContract(",w);Assert.Contains("RowContractWriterThrew",w);Assert.Contains("rowContractError",w);
 }
}
