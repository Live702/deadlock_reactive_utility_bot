using Bot.Contracts;
using Bot.Utility;
using Xunit;
// N5_ESCAPE_NO_PROGRESS (run 121: 138 s freeze toward an unreachable escape stand).
public class GoalProgressWatchTests
{
 [Fact] public void FrozenTowardAFixedGoalStallsWithinTwoSeconds()
 {
  var w=new GoalProgressWatch();
  Assert.False(w.Observe(0,1360,2020,1013,259));
  Assert.False(w.Observe(1,1358,2020,1013,259));
  Assert.True(w.Observe(2,1357,2020,1013,259));   // < 100 u gained in 2 s
 }
 [Fact] public void ProgressArrivalAndANewGoalDoNotStall()
 {
  var w=new GoalProgressWatch();
  w.Observe(0,1000,0,0,0);Assert.False(w.Observe(1.5,850,0,0,0));Assert.False(w.Observe(3,700,0,0,0)); // moving
  Assert.False(w.Observe(10,120,0,0,0));                                                              // arrived
  var g=new GoalProgressWatch();g.Observe(0,1000,0,0,0);
  Assert.False(g.Observe(2.5,1000,900,0,0));                                                          // goal moved: restart
  Assert.False(g.Observe(double.NaN,1000,900,0,0));
 }
 [Fact] public void CampApproachUsesTheTwoSecondBar()
 {
  static BotSession A()=>new(new(1),new(1),new(1),new(1));
  var s=new CampTripState();s.SelectedApproach(A(),0,0);
  CampTripObservation O(double t,float d)=>new(A(),t,false,false,false,true,2000){DistanceToCamp=d,ProgressGuard=true,NoProgressSeconds=GoalProgressWatch.Window,NoProgressDistance=GoalProgressWatch.MinimumGain};
  Assert.Equal(CampTripPhase.Approaching,s.Read(O(0.1,1300)).Phase);
  var d=s.Read(O(2.2,1290));
  Assert.Equal("NoProgressReturn",d.Reason);
 }
}
