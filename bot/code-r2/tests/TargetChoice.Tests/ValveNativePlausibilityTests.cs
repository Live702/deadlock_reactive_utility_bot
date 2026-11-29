using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// n2 17:29: a wrong-object native read must fail LOUDLY (dropped + named), never pass as Valve's value.
public class ValveNativePlausibilityTests
{
 static ValveNativeFields Good=>new(){TargetSlot=new(-7000,-700,129),PendingAbility=0xffff,LastAbilityTime=50,ZiplineDamagedTime=0,ZiplineAttachState=3,LaneObjective=2,LastLaneChangeTime=30};
 [Fact] public void SaneValuesPassUnchanged()
 {var r=ValveNativePlausibility.Check(Good,100);Assert.Equal(Good with{Errors=r.Errors},r);Assert.Empty(r.Errors);}
 [Theory]
 [InlineData(-1f)][InlineData(150f)][InlineData(float.NaN)][InlineData(float.PositiveInfinity)][InlineData(1.4e-42f)/*kept: tiny positive is in range*/]
 public void ATimeMustBeFiniteAndWithinZeroAndNow(float t)
 {
  var r=ValveNativePlausibility.Check(Good with{LastLaneChangeTime=t},100);
  bool ok=float.IsFinite(t)&&t>=0&&t<=100.1f;
  Assert.Equal(ok?t:null,r.LastLaneChangeTime);Assert.Equal(!ok,r.Errors.Any(x=>x.StartsWith("implausible:lastLaneChangeTime=")));
 }
 [Fact] public void Run150StyleGarbageIsDroppedAndNamed()
 {
  // controller+0x4988 / +0x4998 read the wrong object in run 150: arbitrary bits as a float time and an int objective.
  var r=ValveNativePlausibility.Check(Good with{LastLaneChangeTime=BitConverter.Int32BitsToSingle(0x7f12_3456),LaneObjective=0x01a2_b3c4},100);
  Assert.Null(r.LastLaneChangeTime);Assert.Null(r.LaneObjective);
  Assert.Contains(r.Errors,x=>x.StartsWith("implausible:lastLaneChangeTime="));Assert.Contains(r.Errors,x=>x.StartsWith("implausible:laneObjective="));
 }
 [Fact] public void EachFieldHasItsRange()
 {
  Assert.Null(ValveNativePlausibility.Check(Good with{TargetSlot=new(1e7f,0,0)},100).TargetSlot);
  Assert.Equal(Vector3.Zero,ValveNativePlausibility.Check(Good with{TargetSlot=Vector3.Zero},100).TargetSlot);            // unset is allowed
  Assert.Null(ValveNativePlausibility.Check(Good with{PendingAbility=500},100).PendingAbility);
  Assert.Equal(3,ValveNativePlausibility.Check(Good with{PendingAbility=3},100).PendingAbility);
  Assert.Null(ValveNativePlausibility.Check(Good with{LaneObjective=9},100).LaneObjective);
  Assert.Null(ValveNativePlausibility.Check(Good with{ZiplineAttachState=99},100).ZiplineAttachState);
  Assert.Null(ValveNativePlausibility.Check(Good with{LastAbilityTime=-5},100).LastAbilityTime);
  Assert.True(ValveNativePlausibility.Lane(4));Assert.False(ValveNativePlausibility.Lane(5));
  Assert.True(ValveNativePlausibility.Amount(120));Assert.False(ValveNativePlausibility.Amount(-1));Assert.False(ValveNativePlausibility.Amount(float.NaN));
 }
 [Fact] public void ExistingErrorsAreKept()
 {var r=ValveNativePlausibility.Check(Good with{Errors=["NoController"],LaneObjective=-3},100);Assert.Equal(new[]{"NoController","implausible:laneObjective=-3"},r.Errors);}
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 [Fact] public void TheReaderAppliesTheCheckToEveryRead()
  =>Assert.Contains("return ValveNativePlausibility.Check(new(){ServerVersion=Version,",File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeFieldReader.cs")));
 [Fact] public void LaneObjectiveRangeIsZeroToEight()   // n2 17:38: n8 spec 9 objectives 0..8 (my 17:36 guidance said 0..2; wrong)
 {
  for(int o=0;o<=8;o++)Assert.True(ValveNativePlausibility.LaneObjective(o));
  Assert.False(ValveNativePlausibility.LaneObjective(9));Assert.False(ValveNativePlausibility.LaneObjective(-1));
  Assert.Equal(8,ValveNativePlausibility.Check(Good with{LaneObjective=8},100).LaneObjective);   // 8 is kept, not dropped
 }
}
