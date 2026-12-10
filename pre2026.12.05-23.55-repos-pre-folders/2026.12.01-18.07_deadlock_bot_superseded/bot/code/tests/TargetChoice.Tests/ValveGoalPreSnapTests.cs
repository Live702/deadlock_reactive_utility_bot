using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// D3 (n8 17:37): compare the replica's PRE-snap chooser goal with Valve's brain +0x1714 (G1), never the post-snap nav point.
public class ValveGoalPreSnapTests
{
 sealed class Ok:IValveSpotTests{public bool IsSafe(Vector3 p,float r)=>true;public bool Reachable(Vector3 p)=>true;}
 sealed class Zero:IValveRandom{public float Float(float lo,float hi)=>(lo+hi)/2;public int Int(int lo,int hi)=>lo;}
 static ValveLaneFacts F(Vector3 pawn)=>new(pawn,new(0,-9500,0),null,null,new(0,0,0),new(0,3000,0),null,null);
 [Fact]public void PushGoalIsTheStand()
 {var g=ValveLaneGoal.Evaluate(F(new(0,-800,0)),ValveDifficulty.Hard,new Zero(),new Ok());Assert.Equal(ValveLaneGoal.Verdict.Push,g.Verdict);Assert.Equal(g.Stand.Point,ValveLaneGoal.PreSnapGoal(g));}
 [Fact]public void ArrivedStillHoldsTheStandAsValveDoesInPlus0x1714()
 {var g=ValveLaneGoal.Evaluate(F(new(0,-100,0)),ValveDifficulty.Hard,new Zero(),new Ok());Assert.Equal(ValveLaneGoal.Verdict.Arrived,g.Verdict);Assert.Equal(g.Stand.Point,ValveLaneGoal.PreSnapGoal(g));}
 [Fact]public void ALegGoalIs1300TowardTheStandThroughItsOwnSafeSpot()
 {
  var g=ValveLaneGoal.Evaluate(F(new(0,-5000,0)),ValveDifficulty.Hard,new Zero(),new Ok());
  Assert.Equal(ValveLaneGoal.Verdict.PushLeg,g.Verdict);var pre=ValveLaneGoal.PreSnapGoal(g)!.Value;
  Assert.Equal(-5000+1300,pre.Y,1);Assert.NotEqual(g.Stand.Point,pre);
 }
 [Fact]public void TheReplayRowCarriesThePreSnapGoalOnlyAtReselections()
 {
  var src=File.ReadAllText(Path.Combine(Root(),"src","Utility","ValveReplica","ValveReplay.cs"));
  Assert.Contains("ReplicaGoalPreSnap=reselect&&hosted?.GoalPreSnap",src);
 }
 static string Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!File.Exists(Path.Combine(d.FullName,"FirstBot","EvidenceJournalWorker.cs")))d=d.Parent;return d!.FullName;}
}
