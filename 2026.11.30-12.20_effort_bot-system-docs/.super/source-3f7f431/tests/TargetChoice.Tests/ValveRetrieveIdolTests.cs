using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// Element 15, RETRIEVE_IDOL (n8 spec 4 step 17, CORE 13:42; required per n2 14:37).
public class ValveRetrieveIdolTests
{
 sealed class Half:IValveRandom{public float Float(float lo,float hi)=>lo+(hi-lo)*.5f;public int Int(int lo,int hi)=>lo;}
 static readonly ValveObjectives.ValveIdolAssignment Idol=new(9,44,new(100,200,300));
 [Fact] public void LateGameUsesTheLiteral360()
 {
  Assert.True(ValveObjectives.RetrieveIdol(18*60+1,Idol,_=>true,new Half()).Claims);         // 18 min: NOT late with x360
  Assert.Equal("LateGame",ValveObjectives.RetrieveIdol(18*360+1,Idol,_=>true,new Half()).Reason);
  Assert.True(ValveObjectives.RetrieveIdol(18*360,Idol,_=>true,new Half()).Claims);           // equality is not late
 }
 [Fact] public void NeedsAnAssignmentOfAnIdolClass()
 {
  Assert.Equal("NoIdolAssignment",ValveObjectives.RetrieveIdol(0,null,_=>true,new Half()).Reason);
  Assert.Equal("NotAnIdolClass",ValveObjectives.RetrieveIdol(0,Idol with{TargetClass=4},_=>true,new Half()).Reason);
  Assert.True(ValveObjectives.RetrieveIdol(0,Idol with{TargetClass=15},_=>true,new Half()).Claims);
 }
 [Fact] public void ApproachPointIsTheCentreAtARandomAngleAndMustBeReachable()
 {
  var c=ValveObjectives.RetrieveIdol(0,Idol,_=>true,new Half());
  Assert.Equal(Idol.Centre,c.Target);Assert.Equal(9ul,c.Subject);                             // radius 0 = the centre
  var r=ValveObjectives.RetrieveIdol(0,Idol,_=>true,new Half(),approachRadius:100);
  Assert.Equal(0,r.Target!.Value.X,3);Assert.Equal(200,r.Target!.Value.Y,2);                  // 0.5 x 360 = 180 deg -> x - 100
  Assert.Equal("IdolUnreachable",ValveObjectives.RetrieveIdol(0,Idol,_=>false,new Half()).Reason);
  Assert.Equal(4500f,ValveDirectorData.IdolCareDistance);
 }
 [Fact] public void HoldingIdolInterruptsRetrieveThenTheLadderReturnsIt()
 {
  var s=new ValveScheduler(new([new("13 ReturnIdol",ValveSchedule.BotReturnIdol,f=>f.ReturnIdol),new("17 RetrieveIdol",ValveSchedule.BotRetrieveIdol,f=>f.RetrieveIdol)]));
  s.Tick(0,ValveTaskStatus.Running,ValveCondition.None,new(){ReturnIdol=false,RetrieveIdol=true});Assert.Equal(ValveSchedule.BotRetrieveIdol,s.Current);
  s.Tick(1,ValveTaskStatus.Running,ValveCondition.HoldingIdol,new(){ReturnIdol=true,RetrieveIdol=false});
  Assert.Equal(ValveSchedule.BotReturnIdol,s.Current);
 }
}
