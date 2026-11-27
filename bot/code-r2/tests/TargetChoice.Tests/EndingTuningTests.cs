using Bot.Contracts;
using Bot.Utility;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using Xunit;
public class EndingTuningTests
{
 static readonly MessageEnvelope Env=new(new(new(1),new(2),new(1),new(1)),new(new(100),new(10),default),new(116),new(1),new(1),new(6875));
 static EndingSituation Self()=>new(Env,true,2,new(0,0,0),1000,1000,1200,80,0,1);
 static EndingObjective Target(EndingObjectiveKind kind=EndingObjectiveKind.BaseGuardian)=>new(new(new(7),new(1),new(1)),3,kind,new(600,0,0),true,true,true,true,false,true,4000,true);
 static EndingCandidate Ready()=>EndingTuningPolicy.Evaluate(true,Self(),new(Target(),1,true));
 static EndingCandidate Approach()=>EndingPolicy.Evaluate(Self(),Target() with{Position=new(6000,0,0),SeenNow=false,Damageable=null});
 [Theory][InlineData(EndingObjectiveKind.BaseGuardian)][InlineData(EndingObjectiveKind.Shrine)][InlineData(EndingObjectiveKind.Patron)][InlineData(EndingObjectiveKind.PatronPit)][InlineData(EndingObjectiveKind.MidBoss)]
 public void FlagOffEqualsLegacyExactly(EndingObjectiveKind kind)
 {var target=Target(kind);Assert.Equal(EndingPolicy.Evaluate(Self(),target),EndingTuningPolicy.Evaluate(false,Self(),new(target,1,null)));}
 [Theory][InlineData(true)][InlineData(false)][InlineData(null)]
 public void BaseGuardianReadyRequiresCurrentGroundedFriendlyWaveTank(bool? tanked)
 {
  var c=EndingTuningPolicy.Evaluate(true,Self(),new(Target(),1,tanked));
  Assert.Equal(tanked==true,c.RequestFire);Assert.Equal(tanked==true,c.Focus.HasValue);
  Assert.Equal(EndingPolicy.Evaluate(Self(),Target()).Score+(tanked==true?2:-2),c.Score);
 }
 [Fact]public void MidBossWindowAndValueRemainExistingMechanic()
 {
  var mid=Target(EndingObjectiveKind.MidBoss) with{Team=4};
  Assert.Equal(EndingPolicy.Evaluate(Self(),mid),EndingTuningPolicy.Evaluate(true,Self(),new(mid,1,null)));
  Assert.False(EndingTuningPolicy.Evaluate(true,Self(),new(mid with{MidBossDamageWindow=false},1,true)).RequestFire);
 }
 [Fact]public void LockedPhaseCannotBecomeAvailableAndBadShieldCannotBecomeFire()
 {
  Assert.False(EndingTuningPolicy.Evaluate(true,Self() with{Unlocked=false},new(Target(),1,true)).Available);
  Assert.False(EndingTuningPolicy.Evaluate(true,Self(),new(Target() with{Damageable=null},1,true)).RequestFire);
  Assert.False(EndingTuningPolicy.Evaluate(true,Self(),new(Target() with{Transitioning=true},1,true)).RequestFire);
  Assert.False(EndingTuningPolicy.Evaluate(true,Self(),new(Target(EndingObjectiveKind.PatronPit) with{OwnPitEligible=null},1,true)).RequestFire);
 }
 [Fact]public void ReadyGroundedStandRetainsFocusFireWithoutMoveOrSnapProposal()
 {
  var c=Ready();var stage=EndingTuningPolicy.Stage(new(c,Self().Self,true,default,null));
  Assert.True(stage.Offer);Assert.True(stage.RetainOwnStand);Assert.Equal(Self().Self,stage.Point);Assert.True(c.RequestFire);Assert.True(c.Focus.HasValue);
 }
 [Fact]public void UnknownOrAirborneGroundDoesNotInventAReadyHold()
 {
  foreach(bool? ground in new bool?[]{null,false})Assert.False(EndingTuningPolicy.Stage(new(Ready(),Self().Self,ground,default,null)).Offer);
 }
 [Fact]public void DistantTerminalChordBecomesShortKnownSafeWaveStep()
 {
  var c=Approach();var step=EndingTuningPolicy.BoundWaveStep(Self().Self,new(5000,0,0),c.Destination);
  Assert.True(step.HasValue);Assert.Equal(800,step.Value.X);
  var stage=EndingTuningPolicy.Stage(new(c,Self().Self,true,new(true,new(5000,0,0)),true));
  Assert.True(stage.Offer);Assert.False(stage.RetainOwnStand);Assert.Equal(step.Value,stage.Point);Assert.False(c.RequestFire);Assert.False(c.Focus.HasValue);
 }
 [Fact]public void SafetyIsAssessedOnShortStepRatherThanTerminalChord()
 {
  var c=Approach();var shortPoint=EndingTuningPolicy.BoundWaveStep(Self().Self,new(5000,0,0),c.Destination);
  bool SafeAt(WorldPoint p)=>p.X<1000; // blocked far corridor; current800u step is known safe
  Assert.False(SafeAt(new(5000,0,0)));Assert.True(SafeAt(shortPoint.Value));
  Assert.True(EndingTuningPolicy.Stage(new(c,Self().Self,true,new(true,new(5000,0,0)),SafeAt(shortPoint.Value))).Offer);
 }
 [Theory][InlineData(false)][InlineData(null)]
 public void UnknownUnsafeWaveCannotGrantAnApproach(bool? safe)
 {Assert.False(EndingTuningPolicy.Stage(new(Approach(),Self().Self,true,new(true,new(5000,0,0)),safe)).Offer);}
 [Fact]public void NoWaveAlreadyAtStageAndBackwardStageDoNotMakePermanentHold()
 {
  var c=Approach();Assert.False(EndingTuningPolicy.Stage(new(c,Self().Self,true,default,true)).Offer);
  foreach(float x in new[]{0f,50f,-500f})Assert.False(EndingTuningPolicy.Stage(new(c,Self().Self,true,new(true,new(x,0,0)),true)).Offer);
 }
 [Fact]public void FirstRouteFailureCanOfferOneAlternativeWithinTwoQueries()
 {
  var a=Approach();var b=a with{Objective=new(new(8),new(1),new(1))};var third=a with{Objective=new(new(9),new(1),new(1))};
  var budget=new EndingSnapBudget();var ids=new List<ulong>();
  bool result=EndingTuningPolicy.BestBaseAlternatives([a,b,third],c=>{ids.Add(c.Objective.Id.Value);return budget.Spend()&&c.Objective.Id.Value==8?(float?)6:null;},out var chosen);
  Assert.True(result);Assert.Equal(new ulong[]{7,8},ids);Assert.Equal(8UL,chosen.Objective.Id.Value);Assert.Equal(2,budget.Used);Assert.False(budget.Spend());
 }
 [Fact]public void PostRouteHazardCanMakeSecondObjectiveBetterWithoutDiscardingHazard()
 {
  var first=Approach();var second=first with{Objective=new(new(8),new(1),new(1)),Score=first.Score-1};
  Assert.True(EndingTuningPolicy.BestBaseAlternatives([first,second],c=>EndingTuningPolicy.FinalScore(c,.6f,c.Objective.Id.Value==7?10000:0,0),out var chosen));
  Assert.Equal(8UL,chosen.Objective.Id.Value);Assert.True(chosen.Score>0);
 }
 [Fact]public void MidBossReservationPreventsThirdNativeQuery()
 {
  var budget=new EndingSnapBudget();Assert.True(budget.Spend(true));Assert.False(budget.Spend(true));Assert.True(budget.Spend());Assert.False(budget.Spend());Assert.Equal(2,budget.Used);
 }
 [Fact]public void RetainingReadyStandConsumesZeroRouteQueries()
 {
  var budget=new EndingSnapBudget();var ready=Ready();
  Assert.True(EndingTuningPolicy.BestBaseAlternatives([ready],c=>EndingTuningPolicy.Stage(new(c,Self().Self,true,default,null)).RetainOwnStand?(float?)c.Score:null,out _));
  Assert.Equal(0,budget.Used);Assert.True(budget.Spend()); // Mid Boss can still use its existing pit query
 }
 [Fact]public void AbsoluteStructureHotStoveAndUnknownExposureCostsAreNotZeroed()
 {
  var c=Ready();float baseline=EndingTuningPolicy.FinalScore(c,.6f,0,0)!.Value;
  Assert.Equal(baseline-10000,EndingTuningPolicy.FinalScore(c,.6f,10000,0)!.Value,2);
  Assert.Equal(baseline-100000,EndingTuningPolicy.FinalScore(c,.6f,0,100000)!.Value,2);
  Assert.True(EndingTuningPolicy.FinalScore(c,10,0,0)<baseline);Assert.Null(EndingTuningPolicy.FinalScore(c,.6f,float.NaN,0));
 }
 [Fact]public void ReadyHoldCanFireThroughExistingSharedPortWithoutMove()
 {
  var c=Ready();var stage=EndingTuningPolicy.Stage(new(c,Self().Self,true,default,null));
  var scene=new LeashScene{Actor=11,Tick=100,Alive=true,Self=PositionEstimate.From(new(0,0,0),SourceId.OwnNative)};
  scene.SetTargets([new(7,LeashTargetClass.Tower,PositionEstimate.From(new(600,0,0),SourceId.Admission),default,100,true,default,true)]);
  var point=new PositionChoice(true,0,PositionEstimate.From(new(0,0,0),SourceId.OwnNative),Estimate.From(c.Score,SourceId.Utility),false,EstimateStatus.Known,HoldOnly:stage.RetainOwnStand);
  scene.PhasePlan=new(PhaseOption.BaseAssault,ActivityKind.BaseAttack,point,7,true,c.Score,"ready");
  var port=new LeashExecutionPort(scene,[]);var ctx=new ActivityContext(11,100,1,1,new(ActivityKind.BaseAttack,7,0),Channel.Move|Channel.Look|Channel.Fire);
  port.Enter(ctx);port.Tick(ActivityKind.BaseAttack,ctx);
  Assert.False(port.Command.MoveRequested);Assert.True(port.Command.HoldOnly);Assert.True(port.Command.FireRequested);Assert.Equal(7u,port.Command.Target);
 }
}
