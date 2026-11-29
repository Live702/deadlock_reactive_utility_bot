using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// One or more tests per element of n8's spec 3 (PUSH_LANE stand) and spec 4 (objective choice).
public class ValvePushLaneTests
{
 // Scripted RNG: replays exact draws so each element is checked numerically; ValveRandom(seed) is checked for replay.
 sealed class Script(params float[] f):IValveRandom
 {
  int i;public readonly List<(float,float)> Calls=new();
  public float Float(float lo,float hi){Calls.Add((lo,hi));return f[i++%f.Length];}
  public int Int(int lo,int hi){Calls.Add((lo,hi));return (int)f[i++%f.Length];}
 }
 sealed class Tests(Func<Vector3,bool> safe,Func<Vector3,bool>? reach=null):IValveSpotTests
 {public float LastRadius;public bool IsSafe(Vector3 p,float r){LastRadius=r;return safe(p);}public bool Reachable(Vector3 p)=>(reach??(_=>true))(p);}
 static readonly Tests AllOk=new(_=>true),NoneOk=new(_=>false);
 // Lane along +x: our base at x=0, enemy base at x=10000. Our front at x=5000, enemy front at x=6000.
 static ValveLaneFacts F(Vector3? own=null,Vector3? enemy=null,Vector3? pawn=null,Vector3? node=null,Vector3? step=null,Vector3? fallback=null,Vector3? enemyBase=null)
  =>new(pawn??new(4000,0,0),new(0,0,0),node,step,own,enemy,fallback,enemyBase);

 [Theory][InlineData(ValveDifficultyLevel.Easy,5f)][InlineData(ValveDifficultyLevel.Medium,2f)][InlineData(ValveDifficultyLevel.Hard,0f)][InlineData(ValveDifficultyLevel.Guided,5f)]
 public void TheFrontIsPulledBackTowardOurBaseBy5_2_0MetresByDifficulty(ValveDifficultyLevel l,float metres)
 {
  Assert.True(ValveLaneFront.TryGet(F(own:new(5000,0,0)),ValveDifficulty.For(l).SafetyDistanceBehindAllyCreeps,out var p,out var dir));
  Assert.Equal(-1,dir.X,4);                                     // no node: toward our base
  Assert.Equal(5000-metres*39.3701f,p.X,2);                      // 197 / 79 / 0 u
 }
 [Fact]public void TheDirectionFollowsTheNearestLaneNodeAndStepsItTowardBaseIfItIsBeyondUs()
 {
  // Node behind us (closer to base): direction toward it.
  ValveLaneFront.TryGet(F(own:new(5000,0,0),node:new(3000,1000,0)),5,out _,out var d1);
  Assert.Equal(Vector3.Normalize(new Vector3(-1000,1000,0)),d1);
  // Node farther from base than we are: use the node one step toward base.
  ValveLaneFront.TryGet(F(own:new(5000,0,0),node:new(4500,0,0),step:new(3500,0,0)),5,out _,out var d2);
  Assert.Equal(-1,d2.X,4);
 }
 [Fact]public void NoValidOwnFrontMeansNoLaneFront()=>Assert.False(ValveLaneFront.TryGet(F(),5,out _,out _));
 [Fact]public void TheStandIsShiftedPerpendicularToTheLineTowardTheEnemyFrontByAUniformDrawIn200()
 {
  var rng=new Script(150,1,0,0);   // side draw 150, then SafeSpot: 1 sample, angle 0, radius 0
  var r=ValveStandPoint.Choose(F(own:new(5000,0,0),enemy:new(6000,0,0)),ValveDifficulty.Hard,rng,AllOk);
  Assert.Equal(ValveStandPoint.Source.FrontSide,r.Source);Assert.Equal(150,r.SideOffset);
  Assert.Equal((-200f,200f),rng.Calls[0]);
  // lane = +x, side = (lane.y, -lane.x, 0) = (0,-1,0): +150 moves to y = -150.
  Assert.Equal(new Vector3(5000,-150,0),r.Unsnapped);Assert.Equal(new Vector3(5000,-150,0),r.Point);
 }
 [Fact]public void TheSideOffsetRangeComesFromTheDifficultyProfile()
 {
  var rng=new Script(10,1,0,0);var d=ValveDifficulty.Hard with{EngageLaneSideDist=50};
  ValveStandPoint.Choose(F(own:new(5000,0,0),enemy:new(6000,0,0)),d,rng,AllOk);Assert.Equal((-50f,50f),rng.Calls[0]);
 }
 [Fact]public void TheSideOffsetIsReRolledEveryCall()
 {
  var rng=new ValveRandom(7);var f=F(own:new(5000,0,0),enemy:new(6000,0,0));
  var a=ValveStandPoint.Choose(f,ValveDifficulty.Hard,rng,AllOk).SideOffset;var b=ValveStandPoint.Choose(f,ValveDifficulty.Hard,rng,AllOk).SideOffset;
  Assert.NotEqual(a,b);Assert.InRange(a,-200,200);Assert.InRange(b,-200,200);
 }
 [Fact]public void ASeedReplaysTheSameStandsExactly()
 {
  var f=F(own:new(5000,0,0),enemy:new(6000,0,0));
  var x=new ValveRandom(42);var y=new ValveRandom(42);
  for(int i=0;i<20;i++)Assert.Equal(ValveStandPoint.Choose(f,ValveDifficulty.Medium,x,AllOk).Point,ValveStandPoint.Choose(f,ValveDifficulty.Medium,y,AllOk).Point);
 }
 [Fact]public void WithoutAnEnemyFrontItFallsBackToTheLanePathPointThenTheEnemyBase()
 {
  Assert.Equal(ValveStandPoint.Source.FallbackPath,ValveStandPoint.Choose(F(own:new(5000,0,0),fallback:new(4500,0,0)),ValveDifficulty.Hard,new Script(0),AllOk).Source);
  Assert.Equal(ValveStandPoint.Source.FallbackEnemyBase,ValveStandPoint.Choose(F(enemyBase:new(10000,0,0)),ValveDifficulty.Hard,new Script(0),AllOk).Source);
  Assert.Equal(ValveStandPoint.Source.None,ValveStandPoint.Choose(F(),ValveDifficulty.Hard,new Script(0),AllOk).Source);
 }
 [Fact]public void SafeSpotTakesTheFirstSafeReachableOf1To3SquareSamples_FourDrawsEach()
 {
  var s=new Vector3(1,0,0);                                    // S itself is unsafe (score -1000), so a safe sample beats it
  var t=new Tests(p=>p.X<0);                                   // only samples with negative x are safe
  var rng=new Script(3, 100,50,7,1, -100,20,7,1, -50,0,7,1);   // count 3; coin 1 = raw; sample 1 unsafe, 2 safe, 3 safe (a tie)
  var r=ValveSafeSpot.Pick(s,rng,t);
  Assert.Equal(3,r.Samples);Assert.Equal(1,r.Chosen);Assert.Equal(new Vector3(-99,20,0),r.Point);
  Assert.Equal(276f,t.LastRadius,0);
  Assert.Equal((1f,3f),rng.Calls[0]);
  float R=ValveLaneData.SafeSpotTargetRadius;Assert.Equal((-R,R),rng.Calls[1]);Assert.Equal((-R,R),rng.Calls[2]);Assert.Equal((-R,R),rng.Calls[3]);Assert.Equal((0f,1f),rng.Calls[4]);
  Assert.Equal(13,rng.Calls.Count);                            // best-of: ALL 3 samples are drawn (1 + 4 x 3), n8 16:57
 }
 sealed class Scored(Func<Vector3,float> f):IValveSpotTests{public bool IsSafe(Vector3 p,float r)=>true;public bool Reachable(Vector3 p)=>true;public float Score(Vector3 p,float r)=>f(p);}
 [Fact]public void SafeSpotKeepsTheBestScoringSampleNotTheFirstSafe_n8_1657()
 {
  var rng=new Script(3, 100,0,0,1, -100,0,0,1, 50,0,0,1);
  var r=ValveSafeSpot.Pick(default,rng,new Scored(p=>-MathF.Abs(p.X-50)));   // best at x = 50 (the third sample)
  Assert.Equal(2,r.Chosen);Assert.Equal(50,r.Point.X);
  var tie=ValveSafeSpot.Pick(default,new Script(2, 10,0,0,1, 20,0,0,1),new Scored(_=>1));Assert.Equal(-1,tie.Chosen);Assert.Equal(Vector3.Zero,tie.Point);   // n8 17:21: best starts at score(S); a tie keeps S
  var first=ValveSafeSpot.Pick(default,new Script(2, 10,0,0,1, 20,0,0,1),new Scored(p=>p==Vector3.Zero?0:1));Assert.Equal(0,first.Chosen);   // equal samples: the first wins
 }
 [Fact]public void SafeSpotReturnsTheRawPointWhenNoSamplePasses()
 {var r=ValveSafeSpot.Pick(new(5,5,5),new Script(2,10,10,0,0,20,20,0,0),NoneOk);Assert.Equal(-1,r.Chosen);Assert.Equal(new Vector3(5,5,5),r.Point);}
 [Fact]public void AnUnreachableSampleIsRejectedEvenIfSafe()
 {var r=ValveSafeSpot.Pick(default,new Script(1,0,50),new Tests(_=>true,_=>false));Assert.Equal(-1,r.Chosen);}
 // LaneGoal.
 static ValveLaneGoal.Result Goal(Vector3 pawn,Vector3 front)=>ValveLaneGoal.Evaluate(F(own:front,enemy:front+new Vector3(1000,0,0),pawn:pawn),ValveDifficulty.Hard,new Script(0,1,0,0),AllOk);
 [Fact]public void FarStandsArePushedInLegsOf1300u()
 {
  var r=Goal(new(0,0,0),new(5000,0,0));
  Assert.Equal(ValveLaneGoal.Verdict.PushLeg,r.Verdict);Assert.Equal(1300,r.Target!.Value.X,2);Assert.Equal(5000,r.Distance2D,1);
 }
 [Fact]public void Between250And1300TheStandIsTheTarget()
 {var r=Goal(new(4000,0,0),new(5000,0,0));Assert.Equal(ValveLaneGoal.Verdict.Push,r.Verdict);Assert.Equal(new Vector3(5000,0,0),r.Target);}
 [Fact]public void Inside250uIsArrivedAndTheLadderFallsThrough()
 {
  Assert.Equal(ValveLaneGoal.Verdict.Arrived,Goal(new(4751,0,0),new(5000,0,0)).Verdict);
  Assert.Equal(ValveLaneGoal.Verdict.Push,Goal(new(4750,0,0),new(5000,0,0)).Verdict);      // exactly 250: push (d >= 250)
 }
 [Fact]public void TheLegTestIs2DSoHeightDoesNotCount()
  =>Assert.Equal(ValveLaneGoal.Verdict.Arrived,Goal(new(4900,0,-2000),new(5000,0,0)).Verdict);
 [Fact]public void NoStandAtAll()=>Assert.Equal(ValveLaneGoal.Verdict.NoStand,ValveLaneGoal.Evaluate(F(),ValveDifficulty.Hard,new Script(0),AllOk).Verdict);
}

public class ValveObjectiveTests
{
 sealed class Fixed(float v):IValveRandom{public float Float(float lo,float hi)=>v;public int Int(int lo,int hi)=>1;}
 sealed class Ok:IValveSpotTests{public bool IsSafe(Vector3 p,float r)=>true;public bool Reachable(Vector3 p)=>true;}
 static readonly Vector3 Base=new(0,0,0);

 [Fact]public void DefendBaseClaimsForTheNearestLiveEnemyInside2000u2D()
 {
  ValveUnit[] e=[new(1,new(1900,0,0),true),new(2,new(1500,0,900),true),new(3,new(500,0,0),false),new(4,new(2100,0,0),true)];
  var c=ValveObjectives.DefendBase(Base,e,new ValveDefendResponders([new ValveAlly(9,Vector3.Zero,true)],9),new Fixed(0),new Ok());
  Assert.True(c.Claims);Assert.Equal(2ul,c.Subject);                     // dead #3 ignored; 2-D: #2 at 1500
  Assert.Equal(1500+ValveDefendDispatcher.EngageRadius,c.Target!.Value.X,2);  // angle 0 at enemy_hero_engage_distance 394 u (SafeSpot r 0)
 }
 [Fact]public void DefendBaseIsQuietWhenNoEnemyIsInside2000u()
 {
  Assert.False(ValveObjectives.DefendBase(Base,[new(1,new(2000,0,0),true)],new ValveDefendResponders([new ValveAlly(9,Vector3.Zero,true)],9),new Fixed(0),new Ok()).Claims);   // strictly less than 2000
 }
 [Fact]public void ZiplineFromBaseNeedsBaseHealthyNoNearEnemyAndAReachableNode()
 {
  var near=new ValveUnit(9,new(1000,0,0),true);var far=new ValveUnit(9,new(1300,0,0),true);var b=new Vector3(50,50,0);
  Assert.True(ValveObjectives.ZiplineFromBase(true,false,Base,null,b,true).Claims);
  Assert.True(ValveObjectives.ZiplineFromBase(true,false,Base,far,b,true).Claims);                  // 1300 > 1181
  Assert.Equal("EnemyWithin30m",ValveObjectives.ZiplineFromBase(true,false,Base,near,b,true).Reason);
  Assert.True(ValveObjectives.ZiplineFromBase(true,false,Base,near with{Alive=false},b,true).Claims);
  Assert.Equal("NotInFriendlyBase",ValveObjectives.ZiplineFromBase(false,false,Base,null,b,true).Reason);
  Assert.Equal("ShouldRetreat",ValveObjectives.ZiplineFromBase(true,true,Base,null,b,true).Reason);
  Assert.Equal("NoReachableLaneZipNode",ValveObjectives.ZiplineFromBase(true,false,Base,null,b,false).Reason);
  Assert.Equal(1181.1f,ValveObjectiveData.ZiplineFromBaseEnemyUnits,1);
 }
 [Fact]public void ReturnIdolTakesTheNearestSiteThenOneReachabilityTest_I3Corrected()
 {
  (Vector3,bool)[] s=[(new(100,0,0),false),(new(500,0,0),true),(new(300,0,0),true)];
  Assert.Equal("NearestReturnSiteUnreachable",ValveObjectives.ReturnIdol(true,Base,s).Reason);          // no fallback to the next site
  (Vector3,bool)[] ok=[(new(400,0,0),true),(new(300,0,0),true),(new(300,0,0),false)];
  Assert.Equal(new Vector3(300,0,32),ValveObjectives.ReturnIdol(true,Base,ok).Target);                 // nearest, earlier tie, z + 32
  Assert.Equal(new Vector3(400,0,32),ValveObjectives.ReturnIdol(true,Base,ok,[false,true,true]).Target); // disabled sites skipped
  Assert.False(ValveObjectives.ReturnIdol(false,Base,s).Claims);
 }
 [Fact]public void TakeoverSupportNeverFiresForOurBots()=>Assert.False(ValveObjectives.TakeoverSupportAlly(false).Claims);
 // Attack gate: lane along +x, our front at x=5000.
 static ValveObjectives.AttackFacts A(Vector3 enemy,bool alive=true,bool player=true,bool npcOk=true,bool phase=false,int rel=1,bool noFront=false)
  =>new(new ValveUnit(5,enemy,alive),player,npcOk,phase,rel,Base,noFront?null:new Vector3(5000,0,0),new(4000,0,0),Priority:1); // gate logic beyond the dead Priority check
 [Fact]public void AttackGateLeashesEnemiesMoreThan1200PastOurFront()
 {
  Assert.True(ValveObjectives.AttackGate(A(new(6200,0,0))).Claims);                 // exactly 1200 past: attack
  Assert.Equal("Beyond1200PastFront",ValveObjectives.AttackGate(A(new(6201,0,0))).Reason);
  Assert.True(ValveObjectives.AttackGate(A(new(2000,0,0))).Claims);                 // on our side of the front, 3000 away: attack
  Assert.True(ValveObjectives.AttackGate(A(new(6201,0,0),noFront:true)).Claims);       // no valid front: no leash
 }
 [Fact]public void AttackGateRefusesDeadInvalidNpcPhaseAndNonHostile()
 {
  Assert.Equal("NoLiveEnemy",ValveObjectives.AttackGate(A(new(5000,0,0),alive:false)).Reason);
  Assert.Equal("NpcTargetInvalid",ValveObjectives.AttackGate(A(new(5000,0,0),player:false,npcOk:false)).Reason);
  Assert.True(ValveObjectives.AttackGate(A(new(5000,0,0),player:false,npcOk:true)).Claims);
  Assert.Equal("GamePhase",ValveObjectives.AttackGate(A(new(5000,0,0),phase:true)).Reason);
  Assert.Equal("NotHostile",ValveObjectives.AttackGate(A(new(5000,0,0),rel:0)).Reason);
  Assert.Equal(new Vector3(4000,0,0),ValveObjectives.AttackGate(A(new(5000,0,0))).Target);   // the host's attack position
 }
 [Fact]public void DefendObjectiveOnlyInLaneMode2WithALaneGoal()
 {
  var push=new ValveLaneGoal.Result(ValveLaneGoal.Verdict.Push,new(1,2,3),default,500);
  Assert.True(ValveObjectives.DefendObjective(2,push).Claims);
  Assert.False(ValveObjectives.DefendObjective(1,push).Claims);
  Assert.False(ValveObjectives.DefendObjective(2,push with{Verdict=ValveLaneGoal.Verdict.Arrived}).Claims);
 }
 [Fact]public void ConstantsMatchTheSpec()
 {
  Assert.Equal(1200,ValveObjectiveData.AttackLeashPastFront);Assert.Equal(2000,ValveObjectiveData.DefendBaseRadius);
  Assert.Equal(6/.0254f,ValveLaneData.SafeSpotTargetRadius);Assert.Equal(7/.0254f,ValveLaneData.SafeSpotSafetyRadius);   // divide by 0.0254 (spec 3), not x 39.3701
  Assert.Equal(200,ValveLaneData.EngageLaneSideDist);
  foreach(var d in new[]{ValveDifficulty.Easy,ValveDifficulty.Medium,ValveDifficulty.Hard,ValveDifficulty.Guided})
  {Assert.Equal(ValveLaneData.EngageLaneSideDist,d.EngageLaneSideDist);Assert.Equal(ValveLaneData.SafeSpotTargetRadius,ValveLaneData.SafeSpotMetres(d.SafeSpotTargetRadius),3);Assert.Equal(3,d.SafeSpotSamplesMax);}
 }
}
