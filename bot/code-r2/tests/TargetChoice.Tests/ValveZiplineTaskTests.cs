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
 // Stop (spec 10): Mantle in the PRESSED mask every riding tick; Complete when not riding.
 [Fact]public void StopZipliningPressesMantleEveryRidingTickAndCompletesOffTheLine()
 {
  for(int i=0;i<3;i++){var c=ReplicaCommand.Fresh;Assert.Equal(ValveTaskStatus.Running,ValveZiplineTasks.StopZiplining(ref c,true));Assert.Equal(ReplicaKeys.Mantle,c.Pressed);}
  var off=ReplicaCommand.Fresh;Assert.Equal(ValveTaskStatus.Complete,ValveZiplineTasks.StopZiplining(ref off,false));Assert.Equal(ReplicaKeys.None,off.Pressed);
  Assert.True(ValveZiplineTasks.Detached(ValveAttachState.None,false));Assert.False(ValveZiplineTasks.Detached(ValveAttachState.Attached,false));
 }
 // Spec 10 task statuses.
 static readonly Vector3 Node=new(100,0,0);
 [Fact]public void WaitToUseCompletesWhenRidingFailsWithoutANodeFacesFirstAndFailsWithoutTheAbility()
 {
  var c=ReplicaCommand.Fresh;
  Assert.Equal(ValveTaskStatus.Complete,ValveZiplineTaskStatus.WaitToUse(ref c,true,null,default,false,false,false,ValveTaskStatus.Running).Status);
  var r=ValveZiplineTaskStatus.WaitToUse(ref c,false,null,default,true,true,true,ValveTaskStatus.Running);Assert.Equal((ValveTaskStatus.Failed,(int?)1),(r.Status,r.FailCode));
  var d=ReplicaCommand.Fresh;var x=ValveZiplineTaskStatus.WaitToUse(ref d,false,Node,default,false,true,true,ValveTaskStatus.Running);
  Assert.Equal((ValveTaskStatus.Failed,(int?)30),(x.Status,x.FailCode));Assert.True(d.FaceOverride);   // faced before the ability check
 }
 [Fact]public void WaitToUseCompletesOnReadyAndBoardableElseFollowsThePath()
 {
  var c=ReplicaCommand.Fresh;
  Assert.Equal(ValveTaskStatus.Complete,ValveZiplineTaskStatus.WaitToUse(ref c,false,Node,default,true,true,true,ValveTaskStatus.Running).Status);
  Assert.Equal(ValveTaskStatus.Running,ValveZiplineTaskStatus.WaitToUse(ref c,false,Node,default,true,true,false,ValveTaskStatus.Running).Status);
  Assert.Equal(ValveTaskStatus.Complete,ValveZiplineTaskStatus.WaitToUse(ref c,false,Node,default,true,false,true,ValveTaskStatus.Complete).Status);   // path arrival
  Assert.Equal(ValveTaskStatus.Failed,ValveZiplineTaskStatus.WaitToUse(ref c,false,Node,default,true,false,true,ValveTaskStatus.Failed).Status);
 }
 [Fact]public void ExecuteFollowsTheDecodedOrder()
 {
  var c=ReplicaCommand.Fresh;
  Assert.Equal(30,ValveZiplineTaskStatus.Execute(ref c,.5f,true,Node,false,true,true).FailCode);              // cooldown beats attached
  Assert.Equal(ValveTaskStatus.Complete,ValveZiplineTaskStatus.Execute(ref c,0,true,null,false,false,false).Status);
  Assert.Equal(1,ValveZiplineTaskStatus.Execute(ref c,0,false,null,false,true,true).FailCode);
  Assert.Equal("RidingNotYetAttached",ValveZiplineTaskStatus.Execute(ref c,0,false,Node,true,true,true).Step);Assert.Equal(ReplicaKeys.None,c.Held);
  var h=ValveZiplineTaskStatus.Execute(ref c,0,false,Node,false,true,true);Assert.Equal(ValveTaskStatus.Running,h.Status);Assert.Equal(ReplicaKeys.Zipline,c.Held);
  Assert.Equal(30,ValveZiplineTaskStatus.Execute(ref c,0,false,Node,false,true,false).FailCode);
 }
 [Fact]public void TheRideCompletesWhenItEndsAndAttacksALiveEnemyWithin1181u()
 {
  Assert.Equal(ValveTaskStatus.Complete,ValveZiplineTaskStatus.Ride(false,true,10).Result.Status);
  Assert.True(ValveZiplineTaskStatus.Ride(true,true,1180).Attack);Assert.False(ValveZiplineTaskStatus.Ride(true,true,1182).Attack);
  Assert.False(ValveZiplineTaskStatus.Ride(true,false,10).Attack);Assert.Equal(ValveTaskStatus.Running,ValveZiplineTaskStatus.Ride(true,false,10).Result.Status);
 }
 [Fact]public void TheOnlyDeliberateDetachIsStopZipliningInDefendBase()
 {
  Assert.Equal([ValveSchedule.BotDefendBase],ValveZiplineTaskStatus.DeliberateDetachSchedules);
  foreach(var (s,tasks) in ValveSchedules.Tasks)Assert.Equal(s==ValveSchedule.BotDefendBase,tasks.Contains(ValveTask.BotStopZiplining));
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
