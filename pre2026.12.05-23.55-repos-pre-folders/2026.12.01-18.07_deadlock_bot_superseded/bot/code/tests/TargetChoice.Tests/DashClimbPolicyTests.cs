using Bot.Contracts;
using Bot.Utility;
using Xunit;
using B=Bot.Utility.DashClimbPolicy.Buttons;
// R2b: dash-jump + air jump + mantle over the ~250 u plinth edge (N5_PLINTH_DASH_CLIMB), from n8's 07:52 read.
public class DashClimbPolicyTests
{
 static readonly WorldPoint Top=new(300,-7535,1010);
 static DashClimbPolicy.Action At(DashClimbPolicy p,double t,WorldPoint s)=>p.Observe(t,s,Top,true,false);
 [Fact]public void AStallBelowA250uEdgeRunsTheDashJumpSequence()
 {
  var p=new DashClimbPolicy();var s=new WorldPoint(300,-7135,760);   // 400 u out, 250 u below
  Assert.False(At(p,0,s).Active);Assert.False(At(p,1.4,s).Active);
  var a=At(p,1.5,s);Assert.True(a.Started);Assert.Equal(B.Dash,a.Pressed);
  Assert.Equal(B.None,At(p,1.8,s).Pressed);
  Assert.Equal(B.Jump,At(p,1.91,s).Pressed);                      // dash-jump at +0.40
  Assert.Equal(B.Jump,At(p,2.44,s).Pressed);                      // air jump at +0.93
  var m=At(p,2.46,new(300,-7300,900));Assert.True((m.Pressed&B.Mantle)!=0);Assert.True((m.Held&B.Mantle)!=0);
  Assert.True((At(p,2.6,new(300,-7400,960)).Held&B.Mantle)!=0);
  var j=At(p,3.5,new(300,-7500,1000));Assert.True(j.Judged);Assert.True(j.Climbed);Assert.Equal(760,j.ZBefore);
 }
 [Fact]public void NoRiseAfterTheAirJumpAbortsAndIsJudgedAborted()
 {
  var p=new DashClimbPolicy();var s=new WorldPoint(300,-7135,760);At(p,0,s);var a=At(p,1.5,s);Assert.True(a.Started);
  At(p,2.0,s);At(p,2.5,s);var x=At(p,2.76,s);Assert.True(x.Aborted);Assert.Equal(B.None,x.Held&B.Mantle);
  var j=At(p,2.8,s);Assert.True(j.Judged);Assert.True(j.Aborted);Assert.False(j.Climbed);
 }
 [Fact]public void OnlyForEdgesAboveMantleHeightAndNotWhileProgressing()
 {
  Assert.False(DashClimbPolicy.Applies(new(300,-7135,900),Top,true,false));   // 110 u: the mantle climb's job
  Assert.False(DashClimbPolicy.Applies(new(300,-7135,625),Top,true,false));   // 385 u pit face: unreachable
  Assert.False(DashClimbPolicy.Applies(new(300,-7135,760),Top,false,false));  // no shrine near
  Assert.False(DashClimbPolicy.Applies(new(300,-7135,760),Top,true,true));    // zipline
  var p=new DashClimbPolicy();At(p,0,new(300,-6700,760));
  Assert.False(At(p,1.6,new(300,-6900,760)).Started);                        // walking toward it (a ramp route works)
 }
 [Fact]public void AttemptsAreBoundedByStamina()
 {
  var p=new DashClimbPolicy();var s=new WorldPoint(300,-7135,760);int n=0;
  for(double t=0;t<29;t+=.05)if(At(p,t,s).Started)n++;
  Assert.Equal(DashClimbPolicy.MaxAttempts,n);
 }
 [Fact]public void NotAtOrBelow30PercentHp()
 {
  var s=new WorldPoint(300,-7135,760);
  Assert.False(DashClimbPolicy.Applies(s,Top,true,false,.30f));Assert.True(DashClimbPolicy.Applies(s,Top,true,false,.31f));
  var p=new DashClimbPolicy();p.Observe(0,s,Top,true,false,.2f);Assert.False(p.Observe(2,s,Top,true,false,.2f).Started);
 }
 [Fact]public void AtMostTwoAttemptsPerEdge()=>Assert.Equal(2,DashClimbPolicy.MaxAttempts);
 static string Source(string file)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
 }
 [Fact]public void FlaggedMovementInputsOnly()
 {
  string s=Source("LeashingNativeController.PlinthClimb.cs");
  Assert.Contains("PlinthDashClimbEnabled=PlinthClimbEnabled&&Environment.GetEnvironmentVariable(\"N5_PLINTH_DASH_CLIMB\")==\"1\";",s);
  Assert.Contains("bits|=(ulong)InputButton.Innate1;",s);
  Assert.DoesNotContain("InputButton.Ability",s);
  // n2 07:5x: only when n4's route check found no full path to the top; one policy (2 attempts) per shrine edge.
  Assert.Contains("PlinthRoutes.TryGetValue(a,out var route)&&route.Life==a.Life&&route.TopReachable==false&&route.Top is{} top",s);
  Assert.Contains("if(!s.Dash.TryGetValue(route.Shrine,out var edge))s.Dash[route.Shrine]=edge=new();",s);Assert.DoesNotContain("ExecuteAbility",s);Assert.DoesNotContain("Force(",s);
 }
}
