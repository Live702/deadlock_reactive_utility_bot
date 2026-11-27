using Bot.Contracts;
using Bot.Perception;
using Bot.Utility;
using Xunit;
public class ZiplineTravelTests
{
 static readonly BotSession Actor=new(new(1),new(2),new(1),new(1));
 static readonly MessageEnvelope Env=new(Actor,new(new(100),new(10),default),new(116),new(1),new(1),new(6875));
 static ZiplinePath Path()=>new("synthetic",1,3,new(Enumerable.Range(0,11).Select(i=>new ZiplineNode(i,new(i*1000,0,100),true,false,false)).ToArray()));
 static ZiplineTravelObservation O()=>new(Env,true,new(0,0,0),new(10000,0,0),1,2,1,true,false,Path(),new(Enumerable.Range(0,11).Select(i=>new ZiplineNodeSafety(i,true)).ToArray()));
 static ZiplineRoute Route()=>new(true,"synthetic",1,0,10,1,new(0,0,100),new(10000,0,100),36,15,21,"test");
 static ZiplineTravelState Trip()
 {var s=new ZiplineTravelState();s.Begin(Actor,Route(),new(11000,0,0),new(0,0,0),new(10000,0,0),0,0,10000);return s;}
 static ZiplineTripObservation T(double time=0,bool usingZip=false,int? state=0,float x=0,float progress=0,bool landing=true,bool ground=true)
  =>new(Actor,(int)(time*64),time,true,usingZip,state,usingZip?1:null,new(x,0,0),ground,true,landing,progress);
 static void Board(ZiplineTravelState s)
 {Assert.True(s.Tick(T()).RequestBoard);Assert.Equal(ZiplineTravelStage.Riding,s.Tick(T(1,true,3,100,100)).Stage);}
 [Fact]public void RealResourceHas129NodesThreeNonemptyPathsAndReversedLaneOne()
 {
  var paths=ZiplineCatalogue.Paths.AsSpan().ToArray();Assert.Equal(3,paths.Length);Assert.Equal(129,paths.Sum(p=>p.Nodes.Count));
  var one=paths.Single(p=>p.Lane==1);Assert.Equal(3,one.FirstTeam);Assert.True(one.Nodes[0].Position.Y>one.Nodes[one.Nodes.Count-1].Position.Y);
  Assert.Equal("8785:586",paths.Single(p=>p.Lane==4).Id); // empty duplicate lane4 excluded
  foreach(var p in paths)Assert.Equal(3,p.Nodes.AsSpan().ToArray().Count(n=>n.MountDisabled));
 }
 [Fact]public void FasterRouteUsesMeasuredNodeOrderWithoutTeamIndexAssumption()
 {
  var c=ZiplineTravelPolicy.Choose(true,O());Assert.True(c.Offer);Assert.True(c.Saving>=4);Assert.True(c.RideSeconds<c.WalkSeconds);Assert.Equal(1,c.Direction);
  Assert.Equal("SCHED_BOT_RETREAT_ZIPLINE",ZiplineTravelPolicy.BoardingSchedule(Path(),2,1));
  Assert.Equal("SCHED_BOT_USE_ZIPLINE_FROM_BASE",ZiplineTravelPolicy.BoardingSchedule(Path(),2,-1));
  Assert.Equal("SCHED_BOT_USE_ZIPLINE_FROM_BASE",ZiplineTravelPolicy.BoardingSchedule(Path() with{FirstTeam=2},2,1));
 }
 [Fact]public void ReversedTripChoosesNegativeIndexTravel()
 {var c=ZiplineTravelPolicy.Choose(true,O() with{Self=new(10000,0,0),Goal=new(0,0,0)});Assert.True(c.Offer);Assert.Equal(-1,c.Direction);}
 [Fact]public void DefaultOffLockedShortLowHealthUnknownReadyAndNativeRideNeverOffer()
 {
  Assert.False(ZiplineTravelPolicy.Choose(false,O()).Offer);
  foreach(var o in new[]{O() with{Unlocked=false},O() with{Goal=new(2000,0,0)},O() with{HealthFraction=.59f},O() with{HealthFraction=float.NaN},O() with{AbilityReady=null},O() with{NativeRiding=true},O() with{Lane=4},O() with{Self=new(float.NaN,0,0)}})Assert.False(ZiplineTravelPolicy.Choose(true,o).Offer);
 }
 [Fact]public void UnknownOrDangerousCorridorCannotBeCalledSafe()
 {
  foreach(bool? safe in new bool?[]{null,false})
  {var safety=O().Safety.AsSpan().ToArray();safety[5]=new(5,safe);Assert.False(ZiplineTravelPolicy.Choose(true,O() with{Safety=new(safety)}).Offer);}
 }
 [Fact]public void DisabledMountAndOneWayAreNotInventedNativeAccess()
 {
  var nodes=Path().Nodes.AsSpan().ToArray().Select(n=>n with{MountDisabled=true}).ToArray();
  Assert.False(ZiplineTravelPolicy.Choose(true,O() with{Path=Path() with{Nodes=new(nodes)}}).Offer);
  nodes=Path().Nodes.AsSpan().ToArray().Select(n=>n with{OneWay=true}).ToArray();
  Assert.False(ZiplineTravelPolicy.Choose(true,O() with{Path=Path() with{Nodes=new(nodes)}}).Offer);
 }
 [Fact]public void PublicChordProgressUsesGeometryAndIsMonotone()
 {Assert.Equal(2500,ZiplineCatalogue.Progress(Path(),new(2500,0,0)));Assert.Equal(7500,ZiplineCatalogue.Progress(Path(),new(7500,0,0)));}
 [Fact]public void ApproachUsesGroundPointThenRequestsOneNativeSchedule()
 {
  var s=Trip();var c=s.Tick(T(x:500));Assert.Equal(ZiplineTravelStage.Approach,c.Stage);Assert.False(c.RequestBoard);Assert.False(c.OwnMovement);
  Assert.True(s.Tick(T(.1)).RequestBoard);Assert.False(s.Tick(T(.2)).RequestBoard);Assert.True(s.Tick(T(.2)).OwnMovement);
 }
 [Fact]public void RefusedOrUnconfirmedMountReturnsWithoutFakeAttachment()
 {var s=Trip();s.Tick(T());var c=s.Tick(T(5.1));Assert.Equal(ZiplineTravelStage.Failed,c.Stage);Assert.False(c.OwnMovement);Assert.False(c.RequestDismount);Assert.True(s.RetryAfter>=35);}
 [Fact]public void NativeRideAlreadyStartedIsNeverOwned()
 {var s=Trip();var c=s.Tick(T(usingZip:true,state:3));Assert.Equal(ZiplineTravelStage.Failed,c.Stage);Assert.False(c.OwnMovement);Assert.False(c.RequestDismount);}
 [Fact]public void ActualAttachedRideDoesNotRequestMoveStopOrRepeatedBoarding()
 {var s=Trip();Board(s);var c=s.Tick(T(2,true,3,3000,3000));Assert.Equal(ZiplineTravelStage.Riding,c.Stage);Assert.True(c.OwnMovement);Assert.False(c.RequestBoard);Assert.False(c.RequestDismount);}
 [Fact]public void WrongLaneAndWrongDirectionReleaseInsteadOfDrivingAgainstNative()
 {
  var lane=Trip();lane.Tick(T());Assert.Equal(ZiplineTravelStage.Failed,lane.Tick(T(1,true,3) with{AttachedLane=6}).Stage);
  var reverse=Trip();Board(reverse);for(int i=1;i<13;i++)Assert.True(reverse.Tick(T(1+i*.01,true,3,100-i*20,100-i*20)).OwnMovement);
  Assert.Equal(ZiplineTravelStage.Failed,reverse.Tick(T(2,true,3,-200,-200)).Stage);
 }
 [Fact]public void ExitRequiresSafeGroundAreaAndDismountIsDistinctBoundedPulse()
 {
  var s=Trip();Board(s);var c=s.Tick(T(10,true,3,9800,9800));Assert.True(c.RequestDismount);Assert.True(c.Pulse>0);
  Assert.False(s.Tick(T(10.1,true,3,9800,9800)).RequestDismount);
  Assert.True(s.Tick(T(11,true,3,9800,9800)).RequestDismount);Assert.True(s.Tick(T(12,true,3,9800,9800)).RequestDismount);
  Assert.False(s.Tick(T(13,true,3,9800,9800)).RequestDismount);Assert.Equal(ZiplineTravelStage.Failed,s.Tick(T(14.1,true,3,9800,9800)).Stage);
 }
 [Fact]public void UnsafeLandingDoesNotForceMantle()
 {var s=Trip();Board(s);Assert.False(s.Tick(T(10,true,3,9800,9800,landing:false)).RequestDismount);}
 [Fact]public void DetachAloneIsNotCompletedTravel()
 {
  var falling=Trip();Board(falling);falling.Tick(T(10,true,3,9800,9800));Assert.Equal(ZiplineTravelStage.Failed,falling.Tick(T(11,false,0,10000,10000,ground:false)).Stage);
  var landed=Trip();Board(landed);landed.Tick(T(10,true,3,9800,9800));Assert.Equal(ZiplineTravelStage.Completed,landed.Tick(T(11,false,0,10000,10000)).Stage);
 }
 [Fact]public void DismountPulseCannotBecomeGroundHopOrCrossLifeRepeatedInput()
 {
  bool Allow(BotSession owner,int command,bool? usingNow,ulong consumed=0)=>ZiplineTravelPolicy.DismountAllowed(owner,Actor,100,command,true,true,1,consumed,usingNow);
  Assert.True(Allow(Actor,101,true));Assert.False(Allow(Actor,101,false));Assert.False(Allow(Actor,101,null));
  Assert.False(Allow(Actor,102,true));Assert.False(Allow(Actor,99,true));Assert.False(Allow(Actor with{Life=new(2)},101,true));Assert.False(Allow(Actor,101,true,1));
 }
 [Fact]public void WithdrawalRespawnAndTimeoutCannotFreezeOrForceOldLifeInput()
 {
  foreach(var change in new[]{T(2,true,3) with{ScopeFresh=false},T(2,true,3) with{Actor=Actor with{Life=new(2)}},T(46,true,3)})
  {var s=Trip();Board(s);var c=s.Tick(change);Assert.Equal(ZiplineTravelStage.Failed,c.Stage);Assert.False(c.OwnMovement);Assert.False(c.RequestDismount);Assert.False(s.Active);}
 }
}
