using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;

// n8 2026.11.30-05.34 (LaneFront pull-back and StandPoint, exact): the replica's relation behind N7_VALVE_STAND_EXACT.
// Every test names the line of the spec it pins. The earlier relation (flag OFF) is pinned unchanged in ValveLaneObjectiveTests.
public class ValveStandExactTests
{
 sealed class Script(params float[] f):IValveRandom
 {
  int i;public readonly List<(float,float)> Calls=new();
  public float Float(float lo,float hi){Calls.Add((lo,hi));return f[i++%f.Length];}
  public int Int(int lo,int hi){Calls.Add((lo,hi));return (int)f[i++%f.Length];}
 }
 sealed class AllOkTests:IValveSpotTests{public bool IsSafe(Vector3 p,float r)=>true;public bool Reachable(Vector3 p)=>true;}
 static readonly AllOkTests AllOk=new();
 // Lane along +x: our base x=0, enemy base x=10000, our front x=5000, enemy front x=6000, pawn x=4000 (as in ValveLaneObjectiveTests).
 static ValveLaneFacts F(Vector3? own=null,Vector3? enemy=null,Vector3? pawn=null,Vector3? node=null,Vector3? step=null,Vector3? fallback=null,Vector3? enemyBase=null)
  =>new(pawn??new(4000,0,0),new(0,0,0),node,step,own,enemy,fallback,enemyBase);

 // 05.34 section 2.6: O = F + dir x s x 39.3701; s = 5 / 2 / 0 metres for easy / medium / hard.
 [Theory][InlineData(ValveDifficultyLevel.Easy,5f)][InlineData(ValveDifficultyLevel.Medium,2f)][InlineData(ValveDifficultyLevel.Hard,0f)]
 public void TheFrontIsPulledBackByTheSafetyDistanceTimes39_3701(ValveDifficultyLevel l,float metres)
 {
  Assert.True(ValveLaneFrontExact.TryGet(F(own:new(5000,0,0)),ValveDifficulty.For(l).SafetyDistanceBehindAllyCreeps,out var p));
  Assert.Equal(5000-metres*39.3701f,p.X,2);Assert.Equal(0,p.Y,4);
 }
 // 05.34 section 6.2 option (a): the direction is unit3D(B - pawn), never a lane node (the finder's reference is stale stack data).
 [Fact]public void TheDirectionIsTowardOurBaseAndIgnoresAnyLaneNode()
 {
  var f=F(own:new(5000,0,0),node:new(3000,1000,0),step:new(2000,1000,0));
  ValveLaneFrontExact.TryGet(f,5,out var p);
  Assert.Equal(5000-5*39.3701f,p.X,2);Assert.Equal(0,p.Y,4);                   // the node at y = 1000 would have pulled P off the axis
  ValveLaneFront.TryGet(f,5,out var legacy,out _);
  Assert.NotEqual(0,legacy.Y);                                                  // the earlier relation DOES follow the node
 }
 // 05.34 section 2.4: a zero vector stays zero.
 [Fact]public void APawnOnTheBaseGivesNoPullBack()
 {
  ValveLaneFrontExact.TryGet(F(own:new(5000,0,0),pawn:new(0,0,0)),5,out var p);
  Assert.Equal(new Vector3(5000,0,0),p);
 }
 // 05.34 section 2.5: no own front (lane missing, past the count, or an invalid entry) returns false and writes nothing.
 [Fact]public void NoOwnFrontMeansNoLaneFront()=>Assert.False(ValveLaneFrontExact.TryGet(F(),5,out _));

 // 05.34 section 3.3: d = unit3D(Q - P), perpendicular = unit3D(d.y, -d.x, 0), r = one draw in [-w, +w], P' = P + perpendicular x r.
 [Fact]public void TheSideOffsetIsOneDrawPerpendicularToTheLineTowardTheEnemyFront()
 {
  var rng=new Script(150,1,0,0);   // side draw, then SafeSpot: 1 sample, angle 0, radius 0
  var r=ValveStandPoint.ChooseExact(F(own:new(5000,0,0),enemy:new(6000,0,0)),ValveDifficulty.Hard,rng,AllOk);
  Assert.Equal(ValveStandPoint.Source.FrontSide,r.Source);Assert.Equal(150,r.SideOffset);
  Assert.Equal((-200f,200f),rng.Calls[0]);
  Assert.Equal(new Vector3(5000,-150,0),r.Unsnapped);Assert.Equal(new Vector3(5000,-150,0),r.Point);
 }
 // 05.34 section 3.2 (the correction): an invalid or missing Q skips the offset and passes P UNCHANGED to SafeSpot. It must not
 // fall to the path walk, even when the host has a path point, and it must not draw for the side.
 [Fact]public void AMissingEnemyFrontSkipsTheOffsetAndStillRunsSafeSpot()
 {
  var rng=new Script(1,0,0);       // SafeSpot only: 1 sample, angle 0, radius 0
  var r=ValveStandPoint.ChooseExact(F(own:new(5000,0,0),fallback:new(4500,0,0)),ValveDifficulty.Hard,rng,AllOk);
  Assert.Equal(ValveStandPoint.Source.FrontOnly,r.Source);Assert.Equal(0,r.SideOffset);
  Assert.Equal(new Vector3(5000,0,0),r.Unsnapped);Assert.Equal(new Vector3(5000,0,0),r.Point);
  Assert.NotEqual((-200f,200f),rng.Calls[0]);                                    // the first draw is SafeSpot's, not the side offset
 }
 // 05.34 section 3.3: "zero if length 0": the draw is still made, the offset is zero.
 [Fact]public void AnEnemyFrontOnTopOfPStillConsumesTheDrawButOffsetsNothing()
 {
  var rng=new Script(150,1,0,0);
  var r=ValveStandPoint.ChooseExact(F(own:new(5000,0,0),enemy:new(5000,0,0)),ValveDifficulty.Hard,rng,AllOk);
  Assert.Equal(ValveStandPoint.Source.FrontSide,r.Source);Assert.Equal((-200f,200f),rng.Calls[0]);
  Assert.Equal(150,r.SideOffset);Assert.Equal(new Vector3(5000,0,0),r.Unsnapped);
 }
 // 05.34 section 4: own front invalid -> the path walk, and its result is NOT passed through SafeSpot (no draw is made at all).
 [Fact]public void AnInvalidOwnFrontTakesThePathWalkAndNeverCallsSafeSpot()
 {
  var rng=new Script(1,0,0);
  var a=ValveStandPoint.ChooseExact(F(fallback:new(3500,0,0),enemyBase:new(10000,0,0)),ValveDifficulty.Hard,rng,AllOk);
  Assert.Equal(ValveStandPoint.Source.FallbackPath,a.Source);Assert.Equal(new Vector3(3500,0,0),a.Point);
  Assert.Empty(rng.Calls);
  var b=ValveStandPoint.ChooseExact(F(enemyBase:new(10000,0,0)),ValveDifficulty.Hard,rng,AllOk);
  Assert.Equal(ValveStandPoint.Source.FallbackEnemyBase,b.Source);Assert.Equal(new Vector3(10000,0,0),b.Point);Assert.Empty(rng.Calls);
  Assert.Equal(ValveStandPoint.Source.None,ValveStandPoint.ChooseExact(F(),ValveDifficulty.Hard,rng,AllOk).Source);
 }
 // The flag selects the relation; the default is the earlier one, unchanged.
 [Fact]public void ChooseDispatchesOnTheExactFlagAndDefaultsToTheEarlierRelation()
 {
  var f=F(own:new(5000,0,0),node:new(3000,1000,0));                              // no enemy front: the relations differ
  var off=ValveStandPoint.Choose(f,ValveDifficulty.Hard,new Script(1,0,0),AllOk);
  var on=ValveStandPoint.Choose(f,ValveDifficulty.Hard,new Script(1,0,0),AllOk,exact:true);
  Assert.Equal(ValveStandPoint.Source.None,off.Source);                           // earlier relation: no Q and no fallback -> nothing
  Assert.Equal(ValveStandPoint.Source.FrontOnly,on.Source);
 }
 [Fact]public void LaneGoalThreadsTheFlagToTheStand()
 {
  var f=F(own:new(5000,0,0),enemy:new(6000,0,0),pawn:new(4800,0,0));
  var g=ValveLaneGoal.Evaluate(f,ValveDifficulty.Hard,new Script(0,1,0,0),AllOk,exactStand:true);
  Assert.Equal(ValveStandPoint.Source.FrontSide,g.Stand.Source);Assert.Equal(new Vector3(5000,0,0),g.Stand.Point);
 }
 // The flag is read once from the environment, defaults OFF, and reaches the hosted think from the one construction site.
 [Fact]public void TheFlagDefaultsOffAndIsWiredIntoTheHostInputs()
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  var flag=File.ReadAllText(Path.Combine(root!.FullName,"FirstBot","ValveReplicaFlag.cs"));
  Assert.Contains("StandExact=Environment.GetEnvironmentVariable(\"N7_VALVE_STAND_EXACT\")==\"1\"",flag);
  var obs=File.ReadAllText(Path.Combine(root.FullName,"FirstBot","NativeBrainObserver.cs"));
  Assert.Contains("ExactStand=ValveReplicaFlag.StandExact",obs);
  var host=File.ReadAllText(Path.Combine(root.FullName,"src","Utility","ValveReplica","ValveHostedThink.cs"));
  Assert.Contains("x.Reachable,x.ExactStand)",host);
 }
}
