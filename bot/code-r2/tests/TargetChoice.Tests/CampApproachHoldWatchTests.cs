using Bot.Utility;
using Xunit;
using V=Bot.Utility.CampApproachHoldWatch.Verdict;
// N5_CAMP_APPROACH_NO_HOLD (n2 10:05 hold, 10:01 amendment): run 124's 97 s camp-approach hold in place.
public class CampApproachHoldWatchTests
{
 [Fact]public void Run124NoApproachPointStandSelfIsRetargetedThenEnded()
 {
  // Run 124: Amber L6 at (7713,-4821), OtherSafeCamp approach, OccupancyUnknown, stand = self, ApproachPoint NULL.
  var w=new CampApproachHoldWatch();
  Assert.Equal(V.None,w.Observe(1,20,true,918,7713,-4821,null));
  Assert.Equal(V.None,w.Observe(1,20,true,925.9,7713,-4821,null));
  Assert.Equal(V.Retarget,w.Observe(1,20,true,926,7713,-4821,null));   // first hold: go to the inspection point
  Assert.False(w.Blocked(20,926));
  Assert.Equal(V.None,w.Observe(1,20,true,930,7713,-4821,2500));
  Assert.Equal(V.End,w.Observe(1,20,true,934,7713,-4821,2500));        // still held: end + 60 s backoff
  Assert.True(w.Blocked(20,934));Assert.True(w.Blocked(20,993.9));Assert.False(w.Blocked(20,994.1));
 }
 [Fact]public void WalkingTowardTheCampOrAtAKnownPointOrNotApproachingNeverTriggers()
 {
  var w=new CampApproachHoldWatch();w.Observe(1,20,true,0,0,0,2000);
  for(int i=1;i<=20;i++)Assert.Equal(V.None,w.Observe(1,20,true,i,i*120,0,2000-i*120));
  var x=new CampApproachHoldWatch();x.Observe(1,20,true,0,0,0,140);Assert.Equal(V.None,x.Observe(1,20,true,20,0,0,140));
  var y=new CampApproachHoldWatch();y.Observe(1,20,false,0,0,0,null);Assert.Equal(V.None,y.Observe(1,20,false,20,0,0,null));
 }
 [Fact]public void ANewCampOrLifeRestartsTheClockAndTheHoldCount()
 {
  var w=new CampApproachHoldWatch();w.Observe(1,20,true,0,0,0,null);Assert.Equal(V.Retarget,w.Observe(1,20,true,8,0,0,null));
  Assert.Equal(V.None,w.Observe(1,21,true,9,0,0,null));Assert.Equal(V.Retarget,w.Observe(1,21,true,17,0,0,null));
  Assert.Equal(V.None,w.Observe(2,21,true,18,0,0,null));Assert.Equal(V.Retarget,w.Observe(2,21,true,26,0,0,null));
 }
 [Fact]public void NoInspectionPointEndsAtOnce()
 {
  var w=new CampApproachHoldWatch();w.Observe(1,20,true,0,0,0,null);w.Observe(1,20,true,8,0,0,null);
  w.End(20,8);Assert.True(w.Blocked(20,8));
 }
 [Fact]public void Run130APhaseFlickerDoesNotResetTheHoldCount()
 {
  // Run 130: Retarget, the trip flickers out of Approaching, re-enters on the same camp, holds again -> must End.
  var w=new CampApproachHoldWatch();
  w.Observe(1,1,true,0,1215,-913,212);Assert.Equal(V.Retarget,w.Observe(1,1,true,8,1215,-913,212));
  Assert.Equal(V.None,w.Observe(1,1,false,9,1215,-913,212));              // phase flicker
  Assert.Equal(V.None,w.Observe(1,1,true,10,1215,-913,206));
  Assert.Equal(V.End,w.Observe(1,1,true,18,1215,-913,206));                // second hold on camp 1 within 60 s
  Assert.True(w.Blocked(1,18));
  var x=new CampApproachHoldWatch();x.Observe(1,1,true,0,0,0,212);x.Observe(1,1,true,8,0,0,212);x.Observe(1,1,false,9,0,0,212);
  x.Observe(1,1,true,100,0,0,212);Assert.Equal(V.Retarget,x.Observe(1,1,true,108,0,0,212));   // > 60 s later: first hold again
 }
 static string Source(string file)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
 }
 [Fact]public void FlaggedRetargetsToTheInspectionPointAndIsWiredBeforeTheTripRead()
 {
  string s=Source("LeashingNativeController.CampNoHold.cs"),host=Source("LeashingNativeController.Camps.cs");
  Assert.Contains("Environment.GetEnvironmentVariable(\"N5_CAMP_APPROACH_NO_HOLD\")==\"1\"",s);
  Assert.Contains("PublicCampApproach.Stand(World(self),World(centre))",s);
  Assert.Contains("memory.Camp=activeCamp;memory.ApproachPoint=p;memory.Inner=false;",s);
  Assert.DoesNotContain("FindPath(",s);
  Assert.True(host.IndexOf("CampApproachNoHoldWatch(a,trip,tripMemory,",StringComparison.Ordinal)<host.IndexOf("var state=trip.Read(",StringComparison.Ordinal));
  Assert.Contains("if(CampApproachNoHoldBlocked(a,camp,campNow)){refuse(camp,\"ApproachHeldInPlace;Backoff60s\");continue;}",host);
 }
}
