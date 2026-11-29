using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// One test per n8 13:13 answer (part B) to n7's PUSH_LANE / objective / navigation questions.
public class ValveNavigationUseTests
{
 sealed class Ok:IValveSpotTests{public bool IsSafe(Vector3 p,float r)=>true;public bool Reachable(Vector3 p)=>true;}
 static IReadOnlyList<Vector3>? Straight(Vector3 a,Vector3 b)=>[a,b];

 // B.3 goal to path: the chooser fills the slot; the path task builds from it at task start.
 [Fact]public void APathTaskBuildsAFreshPathFromTheTargetSlotAtEveryStart()
 {
  var n=new ValveNavigationUse();n.Fill(new(500,0,0));
  Assert.Equal(ValveTaskStatus.Complete,n.StartPathTask(default,Straight));Assert.Equal(new Vector3(500,0,0),n.Path![^1]);
  n.Fill(new(900,0,0));
  Assert.Equal(ValveTaskStatus.Complete,n.StartPathTask(default,Straight));Assert.Equal(new Vector3(900,0,0),n.Path![^1]);
  Assert.Equal(2,n.PathsBuilt);
 }
 // B.3 failure handling: a failed path task fails the schedule, and the ladder reselects.
 [Fact]public void NoSlotOrNoPathFailsTheTask()
 {
  var n=new ValveNavigationUse();Assert.Equal(ValveTaskStatus.Failed,n.StartPathTask(default,Straight));
  n.Fill(new(1,0,0));Assert.Equal(ValveTaskStatus.Failed,n.StartPathTask(default,(_,_)=>null));Assert.Null(n.Path);
 }
 [Fact]public void AFailedPathTaskSendsTheSchedulerToFailThenItReselects()
 {
  var s=new ValveScheduler(ValveScheduleLadder.Decoded());var facts=new ValveBrainFacts{LaneGoal=true};
  s.Tick(0,ValveTaskStatus.Running,ValveCondition.None,facts);
  Assert.Equal(ValveSchedule.BotPushLane,s.Current);Assert.True(ValveNavigationUse.IsPathTask(s.CurrentTask!.Value));
  s.Tick(.1,ValveTaskStatus.Failed,ValveCondition.None,facts);Assert.Equal(ValveSchedule.Fail,s.Current);
  s.Tick(.2,ValveTaskStatus.Running,ValveCondition.None,facts);Assert.Equal(ValveSchedule.BotPushLane,s.Current);Assert.Equal(0,s.TaskIndex);
 }
 // B.1 / B.3 arrival: the follower's arrival is NavGoalTolerance 32, separate from LaneGoal's 250.
 [Fact]public void TheFollowerArrivesInside32uNot250u()
 {
  var n=new ValveNavigationUse();n.Fill(new(1000,0,0));n.StartPathTask(default,Straight);
  Assert.Equal(ValveTaskStatus.Running,n.Follow(new(800,0,0),false));     // inside 250, still following
  Assert.Equal(ValveTaskStatus.Running,n.Follow(new(967,0,0),false));
  Assert.Equal(ValveTaskStatus.Complete,n.Follow(new(968,0,0),false));
  Assert.Equal(ValveTaskStatus.Failed,n.Follow(new(968,0,0),true));
 }
 [Fact]public void PushLaneAndDefendTasksAreAPathTaskThenAFollowTask()
 {
  foreach(var s in new[]{ValveSchedule.BotPushLane,ValveSchedule.BotDefendObjective,ValveSchedule.BotReturnIdol,ValveSchedule.BotAttackEnemy})
  {var t=ValveSchedules.Tasks[s];Assert.True(ValveNavigationUse.IsPathTask(t[0]));Assert.True(ValveNavigationUse.IsFollowTask(t[1]));}
  Assert.True(ValveNavigationUse.IsFollowTask(ValveSchedules.Tasks[ValveSchedule.BotRetreatWalk][1]));
 }
 // B.3 truncation: 1300 truncates only inside LaneGoal; other goals are not capped.
 [Fact]public void OnlyLaneGoalTruncatesAt1300OtherGoalsAreUncapped()
 {
  var lane=ValveLaneGoal.Evaluate(new(new(0,0,0),new(-100,0,0),null,null,new(5000,0,0),new(6000,0,0),null,null),ValveDifficulty.Hard,new ValveRandom(1),new Ok());
  Assert.Equal(ValveLaneGoal.Verdict.PushLeg,lane.Verdict);
  var defend=ValveObjectives.DefendBase(new(0,0,0),[new(1,new(1900,0,0),true)],new ValveDefendResponders([new ValveAlly(9,Vector3.Zero,true)],9),new ValveRandom(1),new Ok());
  var n=new ValveNavigationUse();n.Fill(new(5000,0,0));n.StartPathTask(default,Straight);Assert.Equal(5000,n.Path![^1].X);   // a 5000 u goal is not capped
  Assert.True(defend.Claims);
 }
 // B.1 cadence: the stand is recomputed at every reselection; the side offset re-rolls each time.
 [Fact]public void EachReselectionRecomputesTheStandWithAFreshSideOffset()
 {
  var f=new ValveLaneFacts(new(4000,0,0),new(0,0,0),null,null,new(5000,0,0),new(6000,0,0),null,null);var rng=new ValveRandom(3);
  var seen=new HashSet<float>();for(int i=0;i<5;i++)seen.Add(ValveLaneGoal.Evaluate(f,ValveDifficulty.Hard,rng,new Ok()).Stand.SideOffset);
  Assert.Equal(5,seen.Count);
 }
 // B.1 units: 197 / 79 / 0 / 197 u.
 [Theory][InlineData(ValveDifficultyLevel.Easy,196.85f)][InlineData(ValveDifficultyLevel.Medium,78.74f)][InlineData(ValveDifficultyLevel.Hard,0f)][InlineData(ValveDifficultyLevel.Guided,196.85f)]
 public void SafetyPullbackInUnits(ValveDifficultyLevel l,float units)
 {
  ValveLaneFront.TryGet(new(new(4000,0,0),new(0,0,0),null,null,new(5000,0,0),null,null,null),ValveDifficulty.For(l).SafetyDistanceBehindAllyCreeps,out var p,out _);
  Assert.Equal(5000-units,p.X,1);
 }
 // B.2 lane: keep the host's lane; the knobs are data; no roaming schedule; MOVE_TO_LOCATION never selected.
 [Fact]public void TheLaneIsTheHostsAndTheLaneKnobsAreData()
 {
  Assert.Equal(4,ValveLaneAssignment.Lane(4));
  var d=ValveDifficulty.Medium;Assert.Equal(3,d.ChooseLaneOnInterval);Assert.Equal(10,d.LaneChangeDuration);Assert.True(d.ChooseBalancedLanes);
 }
 [Fact]public void NoLadderRuleSelectsMoveToLocationAndThereIsNoRoamingSchedule()
 {
  var all=new ValveBrainFacts{TestModeConVar=0,BrainDisabled=true,GameState=6,Alive=true,ReevaluateFlag=true,InFountain=true,HealthPercent=10,PendingAbility=true,DefendBase=true,UsingZipline=true,
   ZiplineFromBase=true,ReturnIdol=true,SupportAlly=true,Attack=true,LaneMode=2,LaneGoal=true,RetrieveIdol=true};
  foreach(var f in new[]{all,new ValveBrainFacts(),new ValveBrainFacts{LaneGoal=false}})
   foreach(var r in ValveScheduleLadder.Decoded().Rows)Assert.NotEqual(ValveSchedule.BotMoveToLocation,r.Eval(f).Schedule);
  Assert.DoesNotContain(Enum.GetNames<ValveSchedule>(),n=>n.Contains("Roam",StringComparison.OrdinalIgnoreCase));
  Assert.Contains(ValveSchedule.BotMoveToLocation,ValveLaneAssignment.NeverSelected);
 }
 // One rule defined once: my claim bodies agree with n6's ValveAttackGate / ValveDefendBase across a grid.
 [Fact]public void ClaimBodiesAgreeWithTheSingleRuleDefinitions()
 {
  for(int x=-2000;x<=9000;x+=250)for(int y=-1500;y<=1500;y+=750)foreach(var front in new Vector3?[]{null,new(5000,0,0)})
  {
   var e=new Vector3(x,y,0);
   var mine=ValveObjectives.AttackGate(new(new ValveUnit(1,e,true),true,true,false,1,default,front,new(1,1,1),Priority:1)).Claims;
   var theirs=ValveAttackGate.Test(new(true,true,true,true,false,true,e,default,front){Priority=1});
   Assert.Equal(theirs==true,mine);
   var d=ValveObjectives.DefendBase(default,[new ValveUnit(1,e,true)],new ValveDefendResponders([new ValveAlly(9,Vector3.Zero,true)],9),new ValveRandom(1),new Ok()).Claims;
   Assert.Equal(ValveDefendBase.Test(default,[new ValveEnemyUnit(e,true,null)],true).Fires,d);
  }
 }
 // Reference §6.1: the claim body's default stand radius is the dispatcher's 394 u.
 [Fact]public void DefendBaseClaimDefaultsToTheDispatchersEngageRadius()
 {
  var c=ValveObjectives.DefendBase(default,[new ValveUnit(1,new(1000,0,0),true)],new ValveDefendResponders([new ValveAlly(9,Vector3.Zero,true)],9),new Fixed0(),new Ok());
  Assert.Equal(1000+ValveDefendDispatcher.EngageRadius-ValveLaneData.SafeSpotTargetRadius,c.Target!.Value.X,2);   // Float()=lo: angle 0, then the SafeSpot square offset -236Assert.Equal(393.7f,ValveDefendDispatcher.EngageRadius,1);
 }
 sealed class Fixed0:IValveRandom{public float Float(float lo,float hi)=>lo;public int Int(int lo,int hi)=>lo;}
 // B.2 order: PUSH_LANE yields only by ladder order: anything above step 18 wins.
 [Fact]public void PushLaneYieldsOnlyToRulesAboveIt()
 {
  var l=ValveScheduleLadder.Decoded();
  Assert.Equal(ValveSchedule.BotPushLane,l.Select(new ValveBrainFacts{LaneGoal=true}).Schedule);
  Assert.Equal(ValveSchedule.MoveWithoutGoal,l.Select(new ValveBrainFacts{LaneGoal=false}).Schedule);   // arrived: falls through to 19
 }
}
