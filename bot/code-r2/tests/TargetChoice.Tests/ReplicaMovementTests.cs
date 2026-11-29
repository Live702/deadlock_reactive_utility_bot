using Bot.Contracts;
using Bot.Utility.ValveReplica;
using Xunit;
// One test per element of n8's 04:16 movement-executor description (section a), so each element is shown understood.
public class ReplicaMovementTests
{
 static ReplicaCommand Steer(WorldPoint dir,float yaw,bool disabled=false,bool innate=false,bool dead=false,bool task=true)
 {var c=ReplicaCommand.Fresh;ReplicaSteering.Apply(ref c,dir,yaw,disabled,innate,dead,task);return c;}

 // --- Ordinary steering ---
 [Fact]public void AxesAreFullMagnitudeWithNoSlowDownNearTheGoal()
 {
  var far=Steer(new(1000,0,0),0);var near=Steer(new(.5f,0,0),0);
  Assert.Equal(1,far.Forward,5);Assert.Equal(1,near.Forward,5);Assert.Equal(0,near.Left,5);
  Assert.Equal(ReplicaKeys.Forward,near.Held);
 }
 [Fact]public void NoDeadzoneATinySidewaysComponentStillHoldsAStrafeKey()
 {
  var c=Steer(new(1,.001f,0),0);Assert.True(c.Left>0);Assert.True(c.Held.HasFlag(ReplicaKeys.MoveLeft));
 }
 [Theory]
 [InlineData(0f,1f,0f,ReplicaKeys.Forward)]      // travel +x, view +x
 [InlineData(180f,-1f,0f,ReplicaKeys.Back)]      // view -x: backpedal
 [InlineData(-90f,0f,1f,ReplicaKeys.MoveLeft)]   // view -y: +x is to the left
 [InlineData(90f,0f,-1f,ReplicaKeys.MoveRight)]  // view +y: +x is to the right
 public void AxesAreTravelProjectedOnTheFlattenedView(float yaw,float f,float l,ReplicaKeys key)
 {
  var c=Steer(new(10,0,0),yaw);Assert.Equal(f,c.Forward,4);Assert.Equal(l,c.Left,4);Assert.True(c.Held.HasFlag(key));
 }
 [Fact]public void TheViewIsNotTurnedByMovement()=>Assert.Null(Steer(new(0,10,0),0).ViewYaw);
 [Fact]public void VerticalTravelIsFlattenedAway()
 {var c=Steer(new(3,4,100),0);Assert.Equal(.6f,c.Forward,4);Assert.Equal(.8f,c.Left,4);}
 [Theory][InlineData(true,false,false,true)][InlineData(false,true,false,true)][InlineData(false,false,true,true)][InlineData(false,false,false,false)]
 public void EarlyOuts_DisabledInnate1HeldDeadOrNonMovementTask(bool disabled,bool innate,bool dead,bool task)
 {var c=Steer(new(10,0,0),0,disabled,innate,dead,task);Assert.Equal(0,c.Forward);Assert.Equal(ReplicaKeys.None,c.Held);}
 [Fact]public void AZeroDirectionWritesNothing()=>Assert.Equal(ReplicaKeys.None,Steer(new(0,0,0),0).Held);
 [Fact]public void DesiredDirectionByTaskKind()
 {
  WorldPoint path=new(1,0,0),zip=new(0,1,0),vel=new(0,0,0),enemy=new(-1,0,0),fwd=new(0,-1,0);
  Assert.Equal(path,ReplicaSteering.DesiredDirection(ReplicaMotorKind.Ordinary,path,zip,vel,enemy,fwd));
  Assert.Equal(zip,ReplicaSteering.DesiredDirection(ReplicaMotorKind.Zipline,path,zip,vel,enemy,fwd));
  Assert.Equal(enemy,ReplicaSteering.DesiredDirection(ReplicaMotorKind.MoveWithoutGoal,path,zip,vel,enemy,fwd));   // velocity zero: toward the enemy
  Assert.Equal(new WorldPoint(5,5,0),ReplicaSteering.DesiredDirection(ReplicaMotorKind.MoveWithoutGoal,path,zip,new(5,5,0),enemy,fwd));
  Assert.Equal(fwd,ReplicaSteering.DesiredDirection(ReplicaMotorKind.MoveWithoutGoal,path,zip,vel,null,fwd));     // no enemy: facing forward
 }

 // --- Jump and mantle traversal ---
 [Fact]public void AJumpOrClimbLinkAboveStepHeightFacesAndMantlesNeverJumps()
 {
  foreach(var t in new[]{ReplicaNavType.Jump,ReplicaNavType.Climb})
  {
   var r=ReplicaTraversal.Evaluate(false,t,700,600,18,airborne:false,motorTimerElapsed:false,mantleUsable:true);
   Assert.True(r.Face);Assert.True(r.PressMantle);Assert.True(r.ResetMotorTimer);
   var c=ReplicaCommand.Fresh;ReplicaTraversal.Apply(ref c,r,42);
   Assert.Equal(ReplicaKeys.Mantle,c.Pressed);Assert.Equal(42f,c.ViewYaw);Assert.True(c.FaceOverride);
  }
 }
 [Fact]public void MantlePressNeedsAirborneOrTimerOrUsable()
 {
  var none=ReplicaTraversal.Evaluate(false,ReplicaNavType.Jump,700,600,18,false,false,false);Assert.True(none.Face);Assert.False(none.PressMantle);
  Assert.True(ReplicaTraversal.Evaluate(false,ReplicaNavType.Jump,700,600,18,true,false,false).PressMantle);
  Assert.True(ReplicaTraversal.Evaluate(false,ReplicaNavType.Jump,700,600,18,false,true,false).PressMantle);
 }
 [Fact]public void NoTraversalForGroundLinksAtStepHeightOrWhenTheStateBitIsSet()
 {
  Assert.False(ReplicaTraversal.Evaluate(false,ReplicaNavType.Ground,700,600,18,true,true,true).Face);
  Assert.False(ReplicaTraversal.Evaluate(false,ReplicaNavType.Jump,618,600,18,true,true,true).Face);   // exactly step height: not above
  Assert.False(ReplicaTraversal.Evaluate(true,ReplicaNavType.Jump,700,600,18,true,true,true).Face);
 }
 [Fact]public void MantleCanFireWithZeroHorizontalAxes()
 {
  var c=Steer(new(0,0,50),0);   // vertical-only direction
  ReplicaTraversal.Apply(ref c,ReplicaTraversal.Evaluate(false,ReplicaNavType.Climb,700,600,18,true,false,false),0);
  Assert.Equal(0,c.Forward);Assert.Equal(0,c.Left);Assert.Equal(ReplicaKeys.Mantle,c.Pressed);
 }

 // --- Stuck detection ---
 [Fact]public void HorizontalProgressBeyond32uResetsTheTimers()
 {
  var s=new ReplicaStuck();s.Evaluate(0,new(0,0,0),false,false,false,false,false,false);
  Assert.Equal(ReplicaStuck.Verdict.Progress,s.Evaluate(1,new(33,0,0),false,false,false,false,false,false));
  Assert.Equal(1,s.ShortTimer);
 }
 [Fact]public void VerticalMotionIsNotProgress()
 {
  var s=new ReplicaStuck();s.Evaluate(0,new(0,0,0),false,false,false,false,false,false);
  Assert.Equal(ReplicaStuck.Verdict.Recover,s.Evaluate(1.6,new(0,0,500),false,false,false,false,false,false));
 }
 [Fact]public void RecoverAfter1Point5sOnTheGroundAnd3sInTheAir()
 {
  var s=new ReplicaStuck();s.Evaluate(0,default,false,false,false,false,false,false);
  Assert.Equal(ReplicaStuck.Verdict.Waiting,s.Evaluate(1.5,default,false,false,false,false,false,false));   // strictly greater
  Assert.Equal(ReplicaStuck.Verdict.Recover,s.Evaluate(1.51,default,false,false,false,false,false,false));
  Assert.Equal(ReplicaStuck.Verdict.Waiting,s.Evaluate(2.9,default,true,false,false,false,false,false));
  Assert.Equal(ReplicaStuck.Verdict.Recover,s.Evaluate(3.01,default,true,false,false,false,false,false));
 }
 [Theory][InlineData(true,false,false,false)][InlineData(false,true,false,false)][InlineData(false,false,true,false)][InlineData(false,false,false,true)]
 public void BusyDisallowedStunnedOrRestrictedSuppressRecovery(bool busy,bool task,bool stun,bool restrict)
 {
  var s=new ReplicaStuck();s.Evaluate(0,default,false,false,false,false,false,false);
  Assert.Equal(ReplicaStuck.Verdict.Suppressed,s.Evaluate(5,default,false,false,busy,task,stun,restrict));
 }
 [Fact]public void MajorEscapeAfter30sUnlessHoldingTheIdolAndEvenWhenSuppressed()
 {
  var s=new ReplicaStuck();s.Evaluate(0,default,false,false,false,false,false,false);
  Assert.Equal(ReplicaStuck.Verdict.MajorEscape,s.Evaluate(30.1,default,false,false,true,false,true,false));   // checked before the suppressions
  Assert.NotEqual(ReplicaStuck.Verdict.MajorEscape,s.Evaluate(30.1,default,false,holdingIdol:true,false,false,false,false));
 }
 [Fact]public void MajorEscapeAfterMoreThan30AttemptsIn30s()
 {
  var s=new ReplicaStuck();var c=ReplicaCommand.Fresh;s.Evaluate(0,default,false,false,false,false,false,false);
  for(int i=0;i<31;i++)s.Recover(ref c,10+i*.3,0,[0,0,0,0],0);
  Assert.Equal(31,s.RecentAttempts);
  Assert.Equal(ReplicaStuck.Verdict.MajorEscape,s.Evaluate(19.5,default,false,false,false,false,false,false));
  Assert.Equal(0,s.Evaluate(60,new(100,0,0),false,false,false,false,false,false)==ReplicaStuck.Verdict.Progress?s.RecentAttempts:-1);   // all pruned after 30 s
 }

 // --- Recovery ---
 [Fact]public void ProbeTiesGoToTheFirstAndAllZeroKeepsTheStartAngle_I9()
 {
  var s=new ReplicaStuck();var c=ReplicaCommand.Fresh;
  Assert.Equal(1,s.Recover(ref c,1,170,[.1f,.9f,.9f,0],.9f).BestProbe);                                 // tie: the first
  Assert.Equal(-100f,c.ViewYaw);                                                                         // 260 normalised to [-180, 180]
  var z=ReplicaCommand.Fresh;var r=s.Recover(ref z,2,30,[0,0,0,0],.9f);Assert.Equal(0,r.BestProbe);Assert.False(r.Dash);Assert.Equal(30f,z.ViewYaw);
 }
 [Fact]public void RecoveryTurnsToTheBestOfFourProbesAtLevelPitch()
 {
  var s=new ReplicaStuck();var c=ReplicaCommand.Fresh;
  var r=s.Recover(ref c,5,30,[.1f,.9f,.3f,.9f],.5f);
  Assert.Equal(1,r.BestProbe);Assert.Equal(120f,r.Yaw);Assert.Equal(120f,c.ViewYaw);Assert.Equal(0f,c.ViewPitch);Assert.True(c.FaceOverride);
 }
 [Fact]public void AGoodProbeAndRandomAtLeast0Point3DashesForward()
 {
  var s=new ReplicaStuck();var c=ReplicaCommand.Fresh;c.Held=ReplicaKeys.Back|ReplicaKeys.MoveLeft|ReplicaKeys.Mantle;c.Left=-1;
  var r=s.Recover(ref c,5,0,[.2f,0,0,0],.3f);
  Assert.True(r.Dash);Assert.Equal(1,c.Forward);Assert.Equal(0,c.Left);
  Assert.Equal(ReplicaKeys.Forward|ReplicaKeys.Innate1,c.Held);Assert.Equal(5,s.ShortTimer);
 }
 [Theory][InlineData(.19f,.9f)][InlineData(.9f,.29f)]
 public void OtherwiseMantleAndRetryIn0Point3s(float score,float random)
 {
  var s=new ReplicaStuck();var c=ReplicaCommand.Fresh;s.Evaluate(0,default,false,false,false,false,false,false);
  var r=s.Recover(ref c,5,0,[score,0,0,0],random);
  Assert.False(r.Dash);Assert.Equal(ReplicaKeys.Mantle,c.Pressed);
  Assert.Equal(5-1.5+.3,s.ShortTimer,6);
  Assert.Equal(ReplicaStuck.Verdict.Waiting,s.Evaluate(5.29,default,false,false,false,false,false,false));
  Assert.Equal(ReplicaStuck.Verdict.Recover,s.Evaluate(5.31,default,false,false,false,false,false,false));
 }
 [Fact]public void RecoveryIsTheLastWriterAndOverridesAimAndMovement()
 {
  var c=Steer(new(0,10,0),0);c.ViewYaw=270;   // aim and movement already wrote this tick
  new ReplicaStuck().Recover(ref c,1,10,[1,0,0,0],.9f);
  Assert.Equal(10f,c.ViewYaw);Assert.Equal(1,c.Forward);Assert.Equal(0,c.Left);Assert.False(c.Held.HasFlag(ReplicaKeys.MoveLeft));
 }
 [Fact]public void TheScratchStartsZeroedEveryTick()
 {var c=ReplicaCommand.Fresh;Assert.Equal(0,c.Forward);Assert.Equal(ReplicaKeys.None,c.Held|c.Pressed);Assert.Null(c.ViewYaw);}
 [Fact]public void ConstantsMatchTheDecodedValues()
 {
  Assert.Equal(32,ReplicaMovementConstants.StuckDistance);Assert.Equal(1.5f,ReplicaMovementConstants.StuckTime);Assert.Equal(3,ReplicaMovementConstants.StuckTimeAir);
  Assert.Equal(30,ReplicaMovementConstants.MajorStuckTime);Assert.Equal(30,ReplicaMovementConstants.MajorStuckAttemptCount);
  Assert.Equal(400,ReplicaMovementConstants.ProbeLength);Assert.Equal(1300,ReplicaMovementConstants.MaxPathDistance);Assert.Equal(250,ReplicaMovementConstants.MinLanePathDistance);
  Assert.Equal(1UL<<48,(ulong)ReplicaKeys.Mantle);Assert.Equal(1UL<<44,(ulong)ReplicaKeys.Innate1);   // SDK d210ecf2 (OwnArrivalInhibit.RecoveryMask)Assert.Equal(0x8UL,(ulong)ReplicaKeys.Forward);
 }
}
