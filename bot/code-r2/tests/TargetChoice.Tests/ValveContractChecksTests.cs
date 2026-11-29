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
