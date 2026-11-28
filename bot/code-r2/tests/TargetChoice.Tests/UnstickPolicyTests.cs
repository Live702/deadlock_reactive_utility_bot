using Bot.Contracts;
using Bot.Utility;
using Xunit;
using K=Bot.Utility.UnstickPolicy.Kind;
// Option B R3: our own stall and unstick recovery (N5_OWN_UNSTICK).
public class UnstickPolicyTests
{
 static readonly WorldPoint Goal=new(1000,0,0),Stuck=new(0,0,0);
 static UnstickPolicy.Action Run(UnstickPolicy p,double from,double to,WorldPoint at,double dt=.0625)
 {UnstickPolicy.Action last=default;for(double t=from;t<=to+1e-9;t+=dt){var a=p.Observe(t,at,Goal,true);if(a.Kind!=K.None||a.Recovered)last=a;}return last;}
 [Fact]public void WalkingNormallyNeverIntervenes()
 {
  var p=new UnstickPolicy();
  for(int i=0;i<200;i++)Assert.Equal(K.None,p.Observe(i*.0625,new(i*5,0,0),Goal,true).Kind);   // 80 u/s
  Assert.Equal(0,p.Stalls);
 }
 [Fact]public void AStallEscalatesLeftThenRightThenDetourThenRepeats()
 {
  var p=new UnstickPolicy();
  Assert.Equal(K.None,p.Observe(0,Stuck,Goal,true).Kind);
  Assert.Equal(K.None,p.Observe(1.9,Stuck,Goal,true).Kind);
  var s1=p.Observe(2.0,Stuck,Goal,true);Assert.Equal(K.Maneuver,s1.Kind);Assert.Equal(1,s1.Stage);Assert.True(s1.Jump);Assert.True(s1.StageStarted);
  Assert.True(s1.DirX<0,"backs off from the goal");Assert.True(s1.DirY>0,"stage 1 strafes to the left of the goal direction");
  var mid=p.Observe(2.3,Stuck,Goal,true);Assert.Equal(K.Maneuver,mid.Kind);Assert.False(mid.Jump);   // one Jump press per step
  Assert.Equal(K.None,p.Observe(2.71,Stuck,Goal,true).Kind);         // the step ended: judged by its outcome from here
  var s2=p.Observe(4.75,Stuck,Goal,true);Assert.Equal(2,s2.Stage);Assert.True(s2.DirY<0,"stage 2 strafes right");
  p.Observe(5.5,Stuck,Goal,true);
  var s3=p.Observe(7.6,Stuck,Goal,true);Assert.Equal(K.Detour,s3.Kind);Assert.Equal(3,s3.Stage);Assert.NotNull(s3.Detour);
  Assert.Equal(UnstickPolicy.DetourDistance,MathF.Abs(s3.Detour!.Value.Y),2);
  Assert.Equal(K.Detour,p.Observe(9.0,Stuck,Goal,true).Kind);        // the detour goal is held
  p.Observe(10.2,Stuck,Goal,true);
  var again=p.Observe(12.3,Stuck,Goal,true);Assert.Equal(1,again.Stage);Assert.Equal(1,p.Cycles);Assert.Equal(1,p.Stalls);
 }
 [Fact]public void ProgressTowardTheGoalAfterAStepIsARecovery()
 {
  var p=new UnstickPolicy();p.Observe(0,Stuck,Goal,true);p.Observe(2,Stuck,Goal,true);p.Observe(2.71,Stuck,Goal,true);
  var r=p.Observe(3.5,new(110,0,0),Goal,true);Assert.True(r.Recovered);Assert.Equal(1,p.Recoveries);Assert.Equal(0,p.Stage);
 }
 [Fact]public void SidewaysDriftAfterAStepIsNotARecovery()
 {
  var p=new UnstickPolicy();p.Observe(0,Stuck,Goal,true);p.Observe(2,Stuck,Goal,true);p.Observe(2.71,new(0,200,0),Goal,true);
  Assert.False(p.Observe(3.5,new(0,320,0),Goal,true).Recovered);Assert.Equal(0,p.Recoveries);
 }
 [Fact]public void NoGoalArrivedOrBadInputResets()
 {
  var p=new UnstickPolicy();p.Observe(0,Stuck,Goal,true);
  Assert.Equal(K.None,p.Observe(2.5,Stuck,Goal,false).Kind);                       // no move wanted
  Assert.Equal(K.None,p.Observe(5,new(900,0,0),Goal,true).Kind);                   // within 120 u of the goal
  Assert.Equal(K.None,p.Observe(9,new(float.NaN,0,0),Goal,true).Kind);
  Assert.Equal(K.None,p.Observe(double.NaN,Stuck,Goal,true).Kind);
  Assert.Equal(0,p.Stalls);
 }
 [Fact]public void ANewMatchClockResetsTheAnchor()
 {
  var p=new UnstickPolicy();p.Observe(100,Stuck,Goal,true);
  Assert.Equal(K.None,p.Observe(1,Stuck,Goal,true).Kind);Assert.Equal(K.None,p.Observe(2.9,Stuck,Goal,true).Kind);
  Assert.Equal(K.Maneuver,p.Observe(3.1,Stuck,Goal,true).Kind);
 }
 static string Source(string file)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
 }
 [Fact]public void WiredFlaggedOnTheAiOffPathWithNoFindPath()
 {
  string s=Source("LeashingNativeController.OwnUnstick.cs"),host=Source("LeashingNativeController.cs");
  Assert.Contains("Environment.GetEnvironmentVariable(\"N5_OWN_UNSTICK\")==\"1\"",s);Assert.Contains("if(!OwnUnstickEnabled)return default;",s);
  Assert.DoesNotContain("FindPath(",s);Assert.DoesNotContain("SetSchedule(",s);
  Assert.Contains("var unstick=OwnUnstickPlan(a,pawn,",host);Assert.Contains("|(climbing?0:unstickJump)|",host);
 }
}
