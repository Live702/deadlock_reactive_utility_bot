using Bot.Contracts;
using Bot.Utility;
using Xunit;
// J14 F-a N5_CAMP_APPROACH_COMMIT and F-b N5_CAMP_ONE_VALUE (n2 04:35; run 106 camps 24/627 cleared).
public class CampJ14Tests
{
 static BotSession A()=>new(new(1),new(1),new(1),new(1));
 static CampTripObservation O(double now,bool urgent,float? toWave,float? toCamp,bool committed)
  =>new(A(),now,false,urgent,false,true,toWave){DistanceToCamp=toCamp,ApproachCommitted=committed};
 static RoamingCandidate C()=>new(1,RoamingOptionKind.SideCamp,new(0,0,0),9,1,true,true,2,1,100,true);
 static RoamingObservation F()=>new(true,false,600,1000,1000,[]);

 [Fact] public void ApproachCommitsPastHalfway()
 {
  Assert.True(CampPolicy.ApproachCommitted(400,900));
  Assert.False(CampPolicy.ApproachCommitted(900,400));
  Assert.False(CampPolicy.ApproachCommitted(500,500));
  Assert.False(CampPolicy.ApproachCommitted(null,900));
  Assert.False(CampPolicy.ApproachCommitted(400,float.NaN));
 }
 [Fact] public void CommittedApproachIgnoresUrgentWave()
 {
  var s=new CampTripState();s.SelectedApproach(A(),0,0);
  Assert.Equal(CampTripPhase.Approaching,s.Read(O(1,true,900,400,true)).Phase);
  var d=s.Read(O(2,true,900,400,false)); // OFF / not committed: unchanged, the wave pulls it back
  Assert.Equal(CampTripPhase.Returning,d.Phase);Assert.Equal("CatchWaveReturn",d.Reason);
 }
 [Fact] public void CommittedApproachStillYieldsToEmergency()
 {
  var s=new CampTripState();s.SelectedApproach(A(),0,0);
  var d=s.Read(new CampTripObservation(A(),1,false,true,true,true,900){DistanceToCamp=400,ApproachCommitted=true});
  Assert.Equal("EmergencyReturn",d.Reason);
 }
 [Fact] public void CampValueInTheOneUnit()
 {
  // 3 weak members at 10:00: 3 x 43 x 1.108 souls; the sourced value grows with the clock.
  Assert.Equal(3*43*(1+.0108f*10),OneValueUnitPolicy.CampSouls(3,600),3);
  Assert.True(OneValueUnitPolicy.CampSouls(3,1200)>OneValueUnitPolicy.CampSouls(3,600));
  Assert.Equal(0,OneValueUnitPolicy.CampSouls(0,600));
  // Remaining travel: closer is worth more; seen HP sets the clear time.
  Assert.True(OneValueUnitPolicy.Camp(3,600,1,null,100)>OneValueUnitPolicy.Camp(3,600,5,null,100));
  Assert.True(OneValueUnitPolicy.Camp(3,600,2,200,100)>OneValueUnitPolicy.Camp(3,600,2,1200,100));
  Assert.Equal(OneValueUnitPolicy.Camp(3,600,2,null,100),OneValueUnitPolicy.Camp(3,600,2,float.NaN,100));
 }
 [Fact] public void SharedValueReplacesOnlyTheIncomeTerm()
 {
  var legacy=CampPolicy.Assess(F(),C());var none=CampPolicy.Assess(F(),C(),null);
  Assert.Equal(legacy,none); // OFF unchanged
  var a=CampPolicy.Assess(F(),C(),10);var b=CampPolicy.Assess(F(),C(),20);
  Assert.True(a.Eligible&&b.Eligible);Assert.Equal(10,b.Score-a.Score,3);
  Assert.Equal(CampPolicy.Assess(F(),C(),10),RoamingPolicy.Assess(F(),C(),sharedValue:10));
 }
}
public class CampInspectSweepTests
{
 [Fact] public void SweepFacesEachSlotAtBodyHeight()
 {
  WorldPoint[] slots=[new(0,0,10),new(100,0,10),new(0,100,10)];
  Assert.Equal(new WorldPoint(0,0,60),CampPolicy.InspectFacing(slots,0.5));
  Assert.Equal(new WorldPoint(100,0,60),CampPolicy.InspectFacing(slots,1.2));
  Assert.Equal(new WorldPoint(0,100,60),CampPolicy.InspectFacing(slots,2.9));
  Assert.Equal(new WorldPoint(0,0,60),CampPolicy.InspectFacing(slots,3.0)); // wraps
  Assert.Null(CampPolicy.InspectFacing([],1));
  Assert.Null(CampPolicy.InspectFacing(slots,double.NaN));
  Assert.Null(CampPolicy.InspectFacing([new(float.NaN,0,0)],0));
 }
}
