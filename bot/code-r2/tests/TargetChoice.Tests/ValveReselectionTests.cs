using Bot.Utility.ValveReplica;
using Xunit;
// Element 2 (n8 13:29): re-selection is EVENT-DRIVEN. One test per event, plus the commitment property.
public class ValveReselectionTests
{
 sealed class Ints(params int[] v):IValveRandom{int i;public float Float(float lo,float hi)=>lo;public int Int(int lo,int hi)=>Math.Clamp(v[i++%v.Length],lo,hi);}
 // A ladder whose pick depends on the facts: low HP -> retreat walk, else push lane.
 static ValveScheduleLadder L()=>new([
  new("retreat",ValveSchedule.BotRetreatWalk,f=>f.HealthPercent is{} h?h<20:null),
  new("push",ValveSchedule.BotPushLane,_=>true)]);
 static ValveBrainFacts Hp(float h)=>new(){HealthPercent=h};
 static ValveScheduler Started(ValveSchedule expect,float hp=100)
 {var s=new ValveScheduler(L());s.Tick(0,ValveTaskStatus.Running,ValveCondition.None,Hp(hp));Assert.Equal(expect,s.Current);return s;}

 [Fact] public void InterruptTableMatchesTheLoader()
 {
  var I=ValveSchedules.Interrupts;
  foreach(var s in new[]{ValveSchedule.BotIdle,ValveSchedule.BotAttackEnemy,ValveSchedule.BotUseAbility,ValveSchedule.BotUseZiplineFromBase,ValveSchedule.BotZiplining,ValveSchedule.BotRetreatZipline,ValveSchedule.BotPushLane,ValveSchedule.BotTakeoverSupportAlly})
   Assert.Equal(ValveCondition.Reevaluate,I[s]);
  Assert.Equal(ValveCondition.Reevaluate|ValveCondition.ZiplineUsable,I[ValveSchedule.BotRetreatWalk]);
  Assert.Equal(ValveCondition.Reevaluate|ValveCondition.ObjectiveLost|ValveCondition.HoldingIdol,I[ValveSchedule.BotRetrieveIdol]);
  Assert.Equal(ValveCondition.Reevaluate|ValveCondition.HealthCritical,I[ValveSchedule.BotReturnIdol]);
  Assert.Equal(ValveCondition.Reevaluate|ValveCondition.ObjectiveLost,I[ValveSchedule.BotDefendBase]);
  Assert.False(I.ContainsKey(ValveSchedule.WaitForReevaluate));Assert.False(I.ContainsKey(ValveSchedule.MoveWithoutGoal));
 }
 [Fact] public void NoReselectMidLegWhenHpDrops()
 {
  var s=Started(ValveSchedule.BotPushLane);
  for(int t=1;t<50;t++){var st=s.Tick(t,ValveTaskStatus.Running,ValveCondition.None,Hp(5));Assert.Equal(ValveScheduleEnd.None,st.Ended);}
  Assert.Equal(ValveSchedule.BotPushLane,s.Current);                                   // committed: no timer, no HP re-think
 }
 [Fact] public void CompletionReselects()
 {
  var s=Started(ValveSchedule.BotPushLane);
  s.Tick(1,ValveTaskStatus.Complete,ValveCondition.None,Hp(5));                         // path built
  var st=s.Tick(2,ValveTaskStatus.Complete,ValveCondition.None,Hp(5));                  // arrived: the last task completes
  Assert.Equal(ValveScheduleEnd.Completed,st.Ended);Assert.Equal(ValveSchedule.BotRetreatWalk,s.Current);
 }
 [Fact] public void TaskFailureGoesThroughFailThenReselects()
 {
  var s=Started(ValveSchedule.BotPushLane);
  var st=s.Tick(1,ValveTaskStatus.Failed,ValveCondition.None,Hp(5));
  Assert.Equal(ValveScheduleEnd.Failed,st.Ended);Assert.Equal(ValveSchedule.Fail,s.Current);
  s.Tick(2,ValveTaskStatus.Running,ValveCondition.None,Hp(5));Assert.Equal(ValveSchedule.BotRetreatWalk,s.Current);
 }
 [Fact] public void ReevaluateInterruptsEveryBotSchedule()
 {
  var s=Started(ValveSchedule.BotPushLane);
  var st=s.Tick(1,ValveTaskStatus.Running,ValveCondition.Reevaluate,Hp(5));
  Assert.Equal(ValveScheduleEnd.Interrupted,st.Ended);Assert.Equal(ValveSchedule.BotRetreatWalk,s.Current);
 }
 [Fact] public void ZiplineUsableInterruptsOnlyRetreatWalk()
 {
  var push=Started(ValveSchedule.BotPushLane);
  Assert.Equal(ValveScheduleEnd.None,push.Tick(1,ValveTaskStatus.Running,ValveCondition.ZiplineUsable,Hp(100)).Ended);
  var walk=Started(ValveSchedule.BotRetreatWalk,hp:5);
  Assert.Equal(ValveScheduleEnd.Interrupted,walk.Tick(1,ValveTaskStatus.Running,ValveCondition.ZiplineUsable,Hp(5)).Ended);
 }
 [Fact] public void HoldingIdolInterruptsOnlyRetrieveIdol()
 {
  var s=new ValveScheduler(new([new("idol",ValveSchedule.BotRetrieveIdol,f=>f.RetrieveIdol),new("push",ValveSchedule.BotPushLane,_=>true)]));
  s.Tick(0,ValveTaskStatus.Running,ValveCondition.None,new(){RetrieveIdol=true});Assert.Equal(ValveSchedule.BotRetrieveIdol,s.Current);
  Assert.Equal(ValveScheduleEnd.Interrupted,s.Tick(1,ValveTaskStatus.Running,ValveCondition.HoldingIdol,new(){RetrieveIdol=false}).Ended);
  Assert.Equal(ValveSchedule.BotPushLane,s.Current);
  Assert.Equal(ValveScheduleEnd.None,s.Tick(2,ValveTaskStatus.Running,ValveCondition.HoldingIdol,new()).Ended);
 }
 [Fact] public void WaitForReevaluateIsNeverInterrupted()
 {
  var s=new ValveScheduler(new([]));s.Tick(0,ValveTaskStatus.Running,ValveCondition.None,new());
  Assert.Equal(ValveSchedule.WaitForReevaluate,s.Current);
  Assert.Equal(ValveScheduleEnd.None,s.Tick(1,ValveTaskStatus.Running,ValveCondition.Reevaluate|ValveCondition.ZiplineUsable,new()).Ended);
 }
 [Fact] public void ReevaluateFlagIsDeferredWhileDashingThenFiresOnceAndClears()
 {
  var f=new ValveReevaluateFlag();
  Assert.Equal(ValveCondition.None,ValveGatherConditions.Gather(f,false,null,false,false));
  f.Raise();
  Assert.Equal(ValveCondition.None,ValveGatherConditions.Gather(f,true,null,false,false));Assert.True(f.Pending);   // dashing: held
  Assert.Equal(ValveCondition.Reevaluate,ValveGatherConditions.Gather(f,false,null,false,false));Assert.False(f.Pending);
  Assert.Equal(ValveCondition.None,ValveGatherConditions.Gather(f,false,null,false,false));                        // cleared once applied
  Assert.Equal(ValveCondition.ZiplineUsable|ValveCondition.Silenced|ValveCondition.HoldingIdol,ValveGatherConditions.Gather(f,false,true,true,true));
  Assert.Equal(ValveCondition.None,ValveGatherConditions.Gather(f,false,null,false,false)&ValveGatherConditions.NeverSetOn6882);
 }
 [Fact] public void AbilityPickRaisesReevaluateAndInterruptsTheLeg()
 {
  var flag=new ValveReevaluateFlag();var chooser=new ValveAbilityChooser(flag);
  var s=Started(ValveSchedule.BotPushLane);
  var pick=chooser.Think(1,ValveDifficulty.Medium,true,[new ValveAbilityOption(0,true,true,true)],new Ints(0));
  Assert.Equal(0,pick.Slot);Assert.True(flag.Pending);
  var c=ValveGatherConditions.Gather(flag,false,null,false,false);
  Assert.Equal(ValveScheduleEnd.Interrupted,s.Tick(1,ValveTaskStatus.Running,c,Hp(100)).Ended);
  var none=new ValveAbilityChooser(flag);none.Think(1,ValveDifficulty.Medium,true,[],new Ints(0));Assert.False(flag.Pending); // no pick, no flag
 }
}
