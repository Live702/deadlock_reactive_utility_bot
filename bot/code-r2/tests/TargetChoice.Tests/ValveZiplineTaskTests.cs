using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// One test per decoded zipline-use element (04.16 doc (b), mails 04:30 / 04:37) and the stuck->repath bridge.
public class ValveZiplineTaskTests
{
 [Fact]public void ZiplineIsBit56AndMantleBit48()
 {Assert.Equal(ValveZiplineData.ZiplineBit,(ulong)ReplicaKeys.Zipline);Assert.Equal(ValveZiplineData.MantleBit,(ulong)ReplicaKeys.Mantle);}
 // Hold gate.
 [Fact]public void AZiplinePressAlonePassesTheGateAtOnce()
 {var g=new ValveZiplineHoldGate();Assert.True(g.Tick(0,true,true,false));}
 [Fact]public void ZiplinePlusMantleOnTheSameTickWaitsMoreThan0Point175s()
 {
  var g=new ValveZiplineHoldGate();
  Assert.False(g.Tick(0,true,true,true));Assert.False(g.Tick(.175,true,false,false));Assert.True(g.Tick(.176,true,false,false));
 }
 [Fact]public void ReleasingResetsTheGate()
 {
  var g=new ValveZiplineHoldGate();g.Tick(0,true,true,true);Assert.False(g.Tick(.1,false,false,false));
  Assert.True(g.Tick(.2,true,true,false));                      // a new plain press: NoDelay
 }
 // Edge trap.
 [Fact]public void AHeldKeyIsFreshOnlyOnItsFirstTick()
 {
  Assert.Equal(ReplicaKeys.Zipline,ValveKeyEdges.Fresh(ReplicaKeys.None,ReplicaKeys.Zipline));
  Assert.Equal(ReplicaKeys.None,ValveKeyEdges.Fresh(ReplicaKeys.Zipline,ReplicaKeys.Zipline));
 }
 // Board: face the BOARD node with the override.
 [Fact]public void BoardingFacesTheNodeAndAimYields()
 {
  var c=ReplicaCommand.Fresh;ValveZiplineTasks.FaceNode(ref c,new(0,0,64),new(100,100,164));
  Assert.Equal(45f,c.ViewYaw!.Value,3);Assert.True(c.ViewPitch<0);Assert.True(c.FaceOverride);   // Source pitch: negative is up
 }
 // Execute.
 [Fact]public void ExecuteHoldsZiplineOnlyWhenReadyAndAdmittedAndNeverUsesUse()
 {
  var c=ReplicaCommand.Fresh;Assert.True(ValveZiplineTasks.Execute(ref c,true,true));
  Assert.Equal(ReplicaKeys.Zipline,c.Held);Assert.Equal(ReplicaKeys.None,c.Pressed);
  var d=ReplicaCommand.Fresh;Assert.False(ValveZiplineTasks.Execute(ref d,false,true));Assert.False(ValveZiplineTasks.Execute(ref d,true,false));Assert.Equal(ReplicaKeys.None,d.Held);
 }
 // Ride.
 [Theory][InlineData(true,ValveAttachState.None,true)][InlineData(false,ValveAttachState.Attached,true)][InlineData(false,ValveAttachState.Latched,false)]
 public void RidingIsState89OrAttached(bool s89,ValveAttachState a,bool riding)=>Assert.Equal(riding,ValveZiplineTasks.Riding(s89,a));
 [Fact]public void WhileRidingTraversalAndStuckMantleAreRemovedAndZiplineStaysHeld()
 {
  var c=ReplicaCommand.Fresh;c.Pressed=ReplicaKeys.Mantle;c.Held=ReplicaKeys.Mantle;   // traversal / recovery wrote Mantle
  ValveZiplineTasks.RideGuard(ref c,riding:true,dismountWanted:false,ziplineWasHeld:true);
  Assert.Equal(ReplicaKeys.None,c.Pressed);Assert.Equal(ReplicaKeys.Zipline,c.Held);
  Assert.Equal(ReplicaKeys.None,ValveKeyEdges.Fresh(ReplicaKeys.Zipline,c.Held));       // no fresh Zipline: no self-detach
 }
 [Fact]public void TheRideGuardStandsAsideOffTheLineOrForADismount()
 {
  var c=ReplicaCommand.Fresh;c.Pressed=ReplicaKeys.Mantle;ValveZiplineTasks.RideGuard(ref c,false,false,true);Assert.Equal(ReplicaKeys.Mantle,c.Pressed);
  var d=ReplicaCommand.Fresh;d.Pressed=ReplicaKeys.Mantle;ValveZiplineTasks.RideGuard(ref d,true,true,true);Assert.Equal(ReplicaKeys.Mantle,d.Pressed);
 }
 // Stop.
 [Fact]public void StopZipliningPressesAFreshMantleAndRetriesOnAlternateTicksUntilDetached()
 {
  bool held=false;int presses=0;
  for(int t=0;t<6;t++)
  {
   var c=ReplicaCommand.Fresh;
   if(ValveZiplineTasks.StopZiplining(ref c,true,ValveAttachState.Attached,held)){presses++;Assert.Equal(ReplicaKeys.Mantle,ValveKeyEdges.Fresh(held?ReplicaKeys.Mantle:0,c.Held));}
   held=c.Held.HasFlag(ReplicaKeys.Mantle);
  }
  Assert.Equal(3,presses);   // ticks 0, 2, 4
  var off=ReplicaCommand.Fresh;Assert.False(ValveZiplineTasks.StopZiplining(ref off,false,ValveAttachState.None,false));
  Assert.True(ValveZiplineTasks.Detached(ValveAttachState.None,false));Assert.False(ValveZiplineTasks.Detached(ValveAttachState.Attached,false));
 }
 // Schedules carry the zipline tasks in order.
 [Fact]public void ZiplineSchedulesAreGetPathThenWaitToUseThenExecute()
 {
  foreach(var s in new[]{ValveSchedule.BotUseZiplineFromBase,ValveSchedule.BotRetreatZipline})
   Assert.Equal(new[]{ValveTask.BotGetPathToLocation,ValveTask.BotWaitForMovementToUseZipline,ValveTask.BotExecuteZiplineAbility},ValveSchedules.Tasks[s]);
  Assert.Equal(new[]{ValveTask.BotWaitZipliningAttack},ValveSchedules.Tasks[ValveSchedule.BotZiplining]);
  Assert.Equal(ValveTask.BotStopZiplining,ValveSchedules.Tasks[ValveSchedule.BotDefendBase][0]);
 }
 [Fact]public void AuthoredDirectionsAreDataOnly()
 {
  Assert.True(ValveZiplineTasks.AuthoredDirectionAmberToSapphire(4));Assert.True(ValveZiplineTasks.AuthoredDirectionAmberToSapphire(6));
  Assert.False(ValveZiplineTasks.AuthoredDirectionAmberToSapphire(1));Assert.Null(ValveZiplineTasks.AuthoredDirectionAmberToSapphire(2));
 }
 // Stuck -> repath bridge (departure for the teleport).
 [Fact]public void AMajorEscapeFailsTheTaskSoTheSchedulerReselectsAndRepaths()
 {
  Assert.Equal(ValveTaskStatus.Failed,ValveStuckTaskBridge.StatusFor(ReplicaStuck.Verdict.MajorEscape));
  Assert.Null(ValveStuckTaskBridge.StatusFor(ReplicaStuck.Verdict.Recover));
  var s=new ValveScheduler(ValveScheduleLadder.Decoded());var f=new ValveBrainFacts{LaneGoal=true};
  s.Tick(0,ValveTaskStatus.Running,ValveCondition.None,f);s.Tick(.1,ValveTaskStatus.Complete,ValveCondition.None,f);   // path built; following
  Assert.Equal(ValveTask.WaitForMovement,s.CurrentTask);
  s.Tick(31,ValveStuckTaskBridge.StatusFor(ReplicaStuck.Verdict.MajorEscape)!.Value,ValveCondition.None,f);
  Assert.Equal(ValveSchedule.Fail,s.Current);
  s.Tick(31.1,ValveTaskStatus.Running,ValveCondition.None,f);
  Assert.Equal(ValveSchedule.BotPushLane,s.Current);Assert.True(ValveNavigationUse.IsPathTask(s.CurrentTask!.Value));   // a fresh path next
 }
}
