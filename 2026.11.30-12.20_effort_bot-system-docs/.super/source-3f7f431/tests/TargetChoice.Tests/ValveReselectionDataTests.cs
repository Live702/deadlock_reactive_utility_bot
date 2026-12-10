using Bot.Utility.ValveReplica;
using Xunit;
// Element 2 data (n4): the interrupt table equals n6's spec table; the reevaluate flag; the ability pick raises it.
public class ValveReselectionDataTests
{
 sealed class Ints(params int[] v):IValveRandom{int i;public float Float(float lo,float hi)=>lo;public int Int(int lo,int hi)=>Math.Clamp(v[i++%v.Length],lo,hi);}
 [Fact] public void InterruptTableEqualsTheSpecTable()
 {
  Assert.Equal(ValveReselectionTests.Spec.Count,ValveSchedules.Interrupts.Count);
  foreach(var (k,v) in ValveReselectionTests.Spec)Assert.Equal(v,ValveSchedules.Interrupts[k]);
 }
 [Fact] public void DefaultSchedulerUsesTheTable()
 {
  var s=new ValveScheduler(new([new("push",ValveSchedule.BotPushLane,_=>true)]));s.Tick(0,ValveTaskStatus.Running,ValveCondition.None,new());
  Assert.Equal(ValveScheduleEnd.Interrupted,s.Tick(1,ValveTaskStatus.Running,ValveCondition.Reevaluate,new()).Ended);
  var t=new ValveScheduler(new([new("push",ValveSchedule.BotPushLane,_=>true)]));t.Tick(0,ValveTaskStatus.Running,ValveCondition.None,new());
  Assert.Equal(ValveScheduleEnd.None,t.Tick(1,ValveTaskStatus.Running,ValveCondition.ZiplineUsable,new()).Ended);
 }
 [Fact] public void AbilityPickRaisesTheFlagAndGatherConsumesItAfterTheDash()
 {
  var flag=new ValveReevaluateFlag();var ch=new ValveAbilityChooser(flag);
  ch.Think(1,ValveDifficulty.Medium,true,[new ValveAbilityOption(0,true,true,true)],new Ints(0));Assert.True(flag.Pending);
  var c=ValveConditions.Gather(new(flag.Pending,true,false,null,null,null),out bool used);flag.Consume(used);
  Assert.Equal(ValveCondition.None,c);Assert.True(flag.Pending);                                   // dashing: still pending
  c=ValveConditions.Gather(new(flag.Pending,false,false,null,null,null),out used);flag.Consume(used);
  Assert.Equal(ValveCondition.Reevaluate,c);Assert.False(flag.Pending);
  var none=new ValveAbilityChooser(flag);none.Think(1,ValveDifficulty.Medium,true,[],new Ints(0));Assert.False(flag.Pending);
 }
}
