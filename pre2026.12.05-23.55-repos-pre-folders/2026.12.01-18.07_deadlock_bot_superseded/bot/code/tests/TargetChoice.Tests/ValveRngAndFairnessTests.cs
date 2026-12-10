using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// n2 13:13: RNG per bot per subsystem; DEFEND_BASE fair tag and fair substitute.
public class ValveRngAndFairnessTests
{
 sealed class Ok:IValveSpotTests{public bool IsSafe(Vector3 p,float r)=>true;public bool Reachable(Vector3 p)=>true;}
 static float[] Draw(IValveRandom r,int n)=>Enumerable.Range(0,n).Select(_=>r.Float(0,1)).ToArray();
 [Fact] public void StreamsAreDeterministicAndIndependent()
 {
  var a=new ValveRngStreams(42);var b=new ValveRngStreams(42);
  var laneA=Draw(a.For(7,ValveSubsystem.Lane),5);
  Draw(b.For(7,ValveSubsystem.Aim),100);                                     // heavy aim use on b
  Assert.Equal(laneA,Draw(b.For(7,ValveSubsystem.Lane),5));                  // lane draws unchanged
  Assert.Same(a.For(7,ValveSubsystem.Lane),a.For(7,ValveSubsystem.Lane));
  Assert.NotEqual(ValveRngStreams.Seed(42,7,ValveSubsystem.Lane),ValveRngStreams.Seed(42,8,ValveSubsystem.Lane));
  Assert.NotEqual(ValveRngStreams.Seed(42,7,ValveSubsystem.Lane),ValveRngStreams.Seed(42,7,ValveSubsystem.Aim));
  Assert.NotEqual(ValveRngStreams.Seed(42,7,ValveSubsystem.Lane),ValveRngStreams.Seed(43,7,ValveSubsystem.Lane));
  Assert.Equal(ValveRngStreams.Seed(42,7,ValveSubsystem.Lane),ValveRngStreams.Seed(42,7,ValveSubsystem.Lane));
 }
 [Fact] public void DefendBaseIsTaggedOmniscientAndTheSubstituteFair()
 {
  Assert.Equal(ValveInfo.Omniscient,ValveObjectives.DefendBaseInformation);
  Assert.Equal(ValveInfo.TeamSight,ValveObjectives.DefendBaseFairInformation);
  Assert.Contains(ValveFairInfo.Tags,t=>t.Input=="DefendBaseFair.admittedEnemies"&&t.Replica==ValveInfo.TeamSight);
  Assert.Contains(ValveFairInfo.Tags,t=>t.Input=="DefendBaseFair.ownStructureHpLoss"&&t.Replica==ValveInfo.OwnTeam);
  Assert.DoesNotContain(ValveFairInfo.Tags,t=>t.Replica==ValveInfo.Omniscient);   // no replica input may read omnisciently
 }
 [Fact] public void FairDefendBaseUsesAdmittedEnemiesThenOwnHpLoss()
 {
  var rng=new ValveRandom(1);var home=Vector3.Zero;
  var seen=ValveObjectives.DefendBaseFair(home,[new ValveUnit(5,new(1500,0,0),true)],null,new ValveDefendResponders([new ValveAlly(9,Vector3.Zero,true)],9),rng,new Ok());
  Assert.True(seen.Claims);Assert.Equal(5ul,seen.Subject);Assert.Equal("Fair:AdmittedEnemyWithin2000OfBase",seen.Reason);
  var hp=ValveObjectives.DefendBaseFair(home,[new ValveUnit(5,new(2500,0,0),true)],new Vector3(800,0,0),new ValveDefendResponders([new ValveAlly(9,Vector3.Zero,true)],9),rng,new Ok());
  Assert.True(hp.Claims);Assert.Null(hp.Subject);Assert.Equal("Fair:OwnStructureHpLoss",hp.Reason);
  var off=hp.Target!.Value-new Vector3(800,0,0);Assert.True(MathF.Abs(off.X)<=ValveLaneData.SafeSpotTargetRadius&&MathF.Abs(off.Y)<=ValveLaneData.SafeSpotTargetRadius);   // I-2: a square offset within +/-236 u
  Assert.False(ValveObjectives.DefendBaseFair(home,[],null,new ValveDefendResponders([new ValveAlly(9,Vector3.Zero,true)],9),rng,new Ok()).Claims);
 }
 [Fact] public void DefendBaseHasOneEntryPointThroughTheN6Predicate()
 {
  var rng=new ValveRandom(3);var home=Vector3.Zero;
  var units=new[]{new ValveUnit(1,new(1900,0,0),true),new ValveUnit(2,new(900,0,0),true),new ValveUnit(3,new(500,0,0),false)};
  var valve=ValveObjectives.DefendBase(home,units,new ValveDefendResponders([new ValveAlly(9,Vector3.Zero,true)],9),rng,new Ok());
  var pred=ValveDefendBase.Test(home,units.Select(u=>new ValveEnemyUnit(u.Position,u.Alive,null)).ToList(),valveOmniscient:true);
  Assert.True(valve.Claims);Assert.Equal(2ul,valve.Subject);Assert.Equal(pred.Target!.Value.Position,new Vector3(900,0,0));
  Assert.Equal(ValveDefendBase.Radius,ValveObjectiveData.DefendBaseRadius);
 }
}
