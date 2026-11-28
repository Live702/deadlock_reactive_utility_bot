using Bot.Utility;
using Xunit;
// N5_CAMP_APPROACH_NO_HOLD: run 124's 97 s camp-approach hold in place.
public class CampApproachHoldWatchTests
{
 [Fact]public void HeldInPlaceFarFromTheApproachPointEndsAfter8sAndBacksOff60s()
 {
  var w=new CampApproachHoldWatch();
  Assert.False(w.Observe(1,20,true,900,7713,-4821,1209));
  Assert.False(w.Observe(1,20,true,907.9,7720,-4815,1209));
  Assert.True(w.Observe(1,20,true,908,7720,-4815,1209));          // run 124: stand = self, 1,209 u from the approach point
  Assert.True(w.Blocked(20,908));Assert.True(w.Blocked(20,967.9));Assert.False(w.Blocked(20,968.1));Assert.False(w.Blocked(21,908));
 }
 [Fact]public void WalkingTowardTheCampOrArrivedOrNotApproachingNeverEnds()
 {
  var w=new CampApproachHoldWatch();w.Observe(1,20,true,0,0,0,2000);
  for(int i=1;i<=20;i++)Assert.False(w.Observe(1,20,true,i,i*120,0,2000-i*120));   // 120 u/s
  var x=new CampApproachHoldWatch();x.Observe(1,20,true,0,0,0,140);Assert.False(x.Observe(1,20,true,20,0,0,140));   // at the point: inspection's job
  var y=new CampApproachHoldWatch();y.Observe(1,20,false,0,0,0,2000);Assert.False(y.Observe(1,20,false,20,0,0,2000));
  var z=new CampApproachHoldWatch();z.Observe(1,20,true,0,0,0,null);Assert.False(z.Observe(1,20,true,20,0,0,null));  // unknown distance: no verdict
 }
 [Fact]public void ANewCampOrLifeRestartsTheClock()
 {
  var w=new CampApproachHoldWatch();w.Observe(1,20,true,0,0,0,2000);
  Assert.False(w.Observe(1,21,true,9,0,0,2000));Assert.False(w.Observe(2,21,true,10,0,0,2000));Assert.True(w.Observe(2,21,true,18,0,0,2000));
 }
 static string Source(string file)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
 }
 [Fact]public void FlaggedWiredBeforeTheTripReadAndAsACampRefusal()
 {
  string s=Source("LeashingNativeController.CampNoHold.cs"),host=Source("LeashingNativeController.Camps.cs");
  Assert.Contains("Environment.GetEnvironmentVariable(\"N5_CAMP_APPROACH_NO_HOLD\")==\"1\"",s);
  Assert.True(host.IndexOf("CampApproachNoHoldWatch(a,trip,",StringComparison.Ordinal)<host.IndexOf("var state=trip.Read(",StringComparison.Ordinal));
  Assert.Contains("if(CampApproachNoHoldBlocked(a,camp,campNow)){refuse(camp,\"ApproachHeldInPlace;Backoff60s\");continue;}",host);
 }
}
