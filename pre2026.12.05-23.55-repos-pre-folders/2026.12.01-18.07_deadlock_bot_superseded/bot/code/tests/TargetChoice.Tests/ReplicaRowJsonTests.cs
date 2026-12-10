using System.Text.Json;
using Bot.Utility.ValveReplica;
using Xunit;
// Run 162 lost every CONTROL order row: System.Text.Json threw on ReplicaEnemyState's -Infinity deadline. These tests push the
// enemy block through the same serializer in the three states n2 named, and pin that nothing non-finite reaches a row.
public class ReplicaRowJsonTests
{
 static JsonElement Write(ReplicaEnemyState s){var json=JsonSerializer.Serialize(ReplicaRowJson.Enemy(s.Snapshot,3,1,"a"));return JsonDocument.Parse(json).RootElement;}   // throws if non-finite
 [Fact] public void AFreshActorSerializesWithANullDeadline(){Assert.Equal(JsonValueKind.Null,Write(new ReplicaEnemyState(7)).GetProperty("deadline").ValueKind);}
 [Theory] [InlineData(ReplicaDirtyEvent.OwnDeath)] [InlineData(ReplicaDirtyEvent.OwnRespawn)]
 public void AfterOwnDeathOrRespawnTheDeadlineIsNull(ReplicaDirtyEvent e){var s=new ReplicaEnemyState(7);s.Notify(e);Assert.Equal(JsonValueKind.Null,Write(s).GetProperty("deadline").ValueKind);}
 [Fact] public void ANormalHeldEnemyHasAFiniteDeadline()
 {
  var s=new ReplicaEnemyState(7);
  var mem=new List<ValveMemoryEntry>{new(55,3,new System.Numerics.Vector3(10,0,0),true,false,ValveUnitKind.Trooper,new ValveCandidateStates(false,false,false,false,false,false,false))};
  s.Step(1f,System.Numerics.Vector3.Zero,2,()=>mem,ValveDifficulty.Easy,h=>mem.FirstOrDefault(m=>m.Handle==h),false,h=>true,System.Numerics.Vector3.Zero);
  var row=Write(s);
  Assert.Equal(55u,s.Enemy);Assert.Equal(JsonValueKind.Number,row.GetProperty("deadline").ValueKind);Assert.Equal(55u,row.GetProperty("held").GetUInt32());
  Assert.Equal(JsonValueKind.Number,row.GetProperty("draws").ValueKind);
 }
 [Fact] public void FinMapsEveryNonFiniteToNull()
 {
  Assert.Null(ReplicaRowJson.Fin(float.NegativeInfinity));Assert.Null(ReplicaRowJson.Fin(float.NaN));Assert.Null(ReplicaRowJson.Fin(double.PositiveInfinity));Assert.Null(ReplicaRowJson.Fin((float?)float.NaN));
  Assert.Equal(1.5f,ReplicaRowJson.Fin(1.5f));Assert.All(ReplicaRowJson.Fin3(float.NaN,1,2).Take(1),v=>Assert.Null(v));
  JsonSerializer.Serialize(new{a=ReplicaRowJson.Fin(float.NegativeInfinity),g=ReplicaRowJson.Fin3(float.NaN,float.PositiveInfinity,0)});   // must not throw
 }
 // Every float/double that the order row writes goes through Fin; none is written raw.
 [Fact] public void TheOrderRowWritesNoRawFloat()
 {
  var s=System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(Path.Combine(Root(),"FirstBot","ReplicaControl.cs")),@"//[^\n]*","");
  Assert.DoesNotContain("deadline=n.Deadline",s);Assert.DoesNotContain("goal=order.Goal is{} g?new[]{g.X",s);Assert.DoesNotContain("time=now,",s);
  Assert.Contains("ReplicaRowJson.Enemy(",s);Assert.Contains("ReplicaRowJson.Fin(s.HoldMaxDisplacement)",s);
 }
 static string Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!.FullName;}
}
