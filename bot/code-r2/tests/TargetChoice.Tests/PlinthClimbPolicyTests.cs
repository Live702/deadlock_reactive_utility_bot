using Bot.Contracts;
using Bot.Utility;
using Xunit;
using P=Bot.Utility.PlinthClimbPolicy.Press;
// R2: our own plinth climb (N5_PLINTH_CLIMB), re-implemented from n8's description of Valve's Mantle traversal.
public class PlinthClimbPolicyTests
{
 static readonly WorldPoint Top=new(300,-7535,1010);
 [Fact]public void CloseBelowALedgeNearAShrineJumpsThenMantlesTwiceAndIsJudged()
 {
  var p=new PlinthClimbPolicy();var self=new WorldPoint(300,-7335,910);   // 200 u out, 100 u below (a mantle-height rise)
  var a=p.Observe(0,self,Top,true,false);Assert.True(a.Started);Assert.Equal(P.Jump,a.Press);
  Assert.Equal(P.None,p.Observe(.1,self,Top,true,false).Press);
  Assert.Equal(P.Mantle,p.Observe(.16,self,Top,true,false).Press);
  Assert.Equal(P.None,p.Observe(.3,self,Top,true,false).Press);
  Assert.Equal(P.Mantle,p.Observe(.46,self,Top,true,false).Press);
  var j=p.Observe(1.0,new(300,-7500,980),Top,true,false);Assert.True(j.Judged);Assert.True(j.Climbed);Assert.Equal(910,j.ZBefore);Assert.Equal(980,j.ZAfter);
 }
 [Fact]public void AFailedAttemptIsJudgedNotClimbed()
 {
  var p=new PlinthClimbPolicy();var self=new WorldPoint(300,-7335,910);p.Observe(0,self,Top,true,false);
  var j=p.Observe(1.0,self,Top,true,false);Assert.True(j.Judged);Assert.False(j.Climbed);
 }
 [Fact]public void FarAwayStartsOnlyWhenStalled()
 {
  var p=new PlinthClimbPolicy();var self=new WorldPoint(300,-7135,910);   // 400 u out
  Assert.False(p.Observe(0,self,Top,true,false).Started);
  Assert.False(p.Observe(.3,self,Top,true,false).Started);
  Assert.True(p.Observe(.6,self,Top,true,false).Started);                  // < 32 u in 0.5 s: stalled
  var q=new PlinthClimbPolicy();q.Observe(0,self,Top,true,false);
  Assert.False(q.Observe(.6,new(300,-7035,910),Top,true,false).Started);  // walking: no attempt
 }
 [Fact]public void NeverOnAZiplineNotFlatNotFarNotWithoutAShrine()
 {
  var s=new WorldPoint(300,-7335,910);
  Assert.False(PlinthClimbPolicy.Applies(s,Top,true,true));
  Assert.False(PlinthClimbPolicy.Applies(new(300,-7335,760),Top,true,false));   // 250 u wall: not a mantle rise (n2 07:51)
  Assert.True(PlinthClimbPolicy.Applies(new(300,-7335,986),Top,true,false));    // 24 u: lowest
  Assert.True(PlinthClimbPolicy.Applies(new(300,-7335,876),Top,true,false));    // 134 u: highest
  Assert.False(PlinthClimbPolicy.Applies(new(300,-7335,987),Top,true,false));   // 23 u: a step
  Assert.False(PlinthClimbPolicy.Applies(s,new(300,-7535,920),true,false));   // not above step height
  Assert.False(PlinthClimbPolicy.Applies(new(300,-6900,910),Top,true,false)); // > 450 u
  Assert.False(PlinthClimbPolicy.Applies(s,Top,false,false));
 }
 [Fact]public void AttemptsAreBounded()
 {
  var p=new PlinthClimbPolicy();var s=new WorldPoint(300,-7335,910);int started=0;
  for(double t=0;t<29;t+=.05)if(p.Observe(t,s,Top,true,false).Started)started++;
  Assert.Equal(PlinthClimbPolicy.MaxAttempts,started);
 }
 static string Source(string file)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
 }
 [Fact]public void WiredFlaggedUsercmdOnlyAndShrinesFromTheLease()
 {
  string s=Source("LeashingNativeController.PlinthClimb.cs"),host=Source("LeashingNativeController.cs");
  Assert.Contains("Environment.GetEnvironmentVariable(\"N5_PLINTH_CLIMB\")==\"1\"",s);
  int use=s.IndexOf("private static ulong OwnPlinthClimb(",StringComparison.Ordinal);Assert.DoesNotContain("Admitted",s[use..]);
  Assert.DoesNotContain("Force(",s);Assert.DoesNotContain("SetSchedule(",s);
  Assert.Contains("CapturePlinthFacts(a);",host);
  Assert.Contains("(PlinthClimbEnabled&&(encoded.Forward!=0||encoded.Left!=0)?(b.ButtonsPb.Buttonstate1&MantleBit)|climb:0)",host);
  Assert.Contains("unstick.Kind==Bot.Utility.UnstickPolicy.Kind.Maneuver&&!climbing",host);
 }
}
