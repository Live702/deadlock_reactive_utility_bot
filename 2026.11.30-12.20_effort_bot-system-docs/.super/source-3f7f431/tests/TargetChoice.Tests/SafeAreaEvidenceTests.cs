using Bot.Contracts;
using Bot.Perception;
using Xunit;
// N5_SAFE_AREA_EVIDENCE (n2 22:11). OFF must be exactly today's expression; (a) no cover + no enemy = Unknown.
public class SafeAreaEvidenceTests
{
 // Verbatim copy of the pre-change PhaseSafeArea.Assess state rule (c65205a).
 static PhaseSafetyState Legacy(PhaseSafeAreaInput x)
 {
  float farm=x.EnemyFarmLead is{} f&&float.IsFinite(f)?Math.Clamp(f,0,3)*100:50;
  float unseen=x.UnseenEnemyArriving==false?0:x.UnknownEnemyMargin;
  if(x.StrongEnemyNearby==true||x.UnseenEnemyArriving==true)return PhaseSafetyState.Dangerous;
  bool wave=x.BehindWaveUnits is{} lag&&float.IsFinite(lag)&&lag>0&&lag>=farm+unseen;
  bool allies=x.NearbyAllyDistance is{} d&&float.IsFinite(d)&&d>=0&&d<=Math.Max(0,x.TeammateRadius-farm-unseen);
  bool cover=x.OwnStructureCover==true;
  return wave||allies||cover?PhaseSafetyState.Safe:x.BehindWaveUnits is null&&x.NearbyAllyDistance is null?PhaseSafetyState.Unknown:PhaseSafetyState.Dangerous;
 }
 static readonly float?[] Lags=[null,-500,0,50,149,150,151,1000,float.NaN];
 static readonly float?[] Allies=[null,0,300,449,450,451,600,601,5000,float.NaN];
 static readonly float?[] Leads=[null,0,.3f,1,5];
 static readonly bool?[] Tri=[null,false,true];
 static IEnumerable<PhaseSafeAreaInput> Grid()
 {
  foreach(var l in Lags)foreach(var al in Allies)foreach(var le in Leads)foreach(var s in Tri)foreach(var u in Tri)foreach(var c in Tri)
   yield return new(l,al,le,s,u,OwnStructureCover:c);
 }
 [Fact] public void OffIsExactlyTodaysExpressionOnAGrid()
 {
  int n=0;
  foreach(var x in Grid()){Assert.Equal(Legacy(x),PhaseSafeArea.Assess(x).State);n++;}
  Assert.Equal(9*10*5*27,n);
 }
 [Fact] public void A_NoCoverWithNothingAdmittedIsUnknown()
 {
  var x=new PhaseSafeAreaInput(null,5000,null,false,null){EvidenceMode=true};
  var r=PhaseSafeArea.Assess(x);Assert.Equal(PhaseSafetyState.Unknown,r.State);Assert.Equal(PhaseSafeArea.NoCoverUnknown,r.Reason);
  Assert.Equal(PhaseSafetyState.Dangerous,PhaseSafeArea.Assess(x with{EvidenceMode=false}).State); // today: Dangerous
  Assert.Equal(PhaseSafetyState.Unknown,PhaseSafeArea.Assess(new PhaseSafeAreaInput(-300,null,null,false,null){EvidenceMode=true}).State); // ahead of the wave
 }
 [Fact] public void A_StrongOrUnseenEnemyStillMakesItDangerous()
 {
  Assert.Equal(PhaseSafetyState.Dangerous,PhaseSafeArea.Assess(new PhaseSafeAreaInput(null,5000,null,true,null){EvidenceMode=true}).State);
  Assert.Equal(PhaseSafetyState.Dangerous,PhaseSafeArea.Assess(new PhaseSafeAreaInput(null,5000,null,false,true){EvidenceMode=true}).State);
  Assert.Equal(PhaseSafetyState.Safe,PhaseSafeArea.Assess(new PhaseSafeAreaInput(500,null,null,false,null){EvidenceMode=true}).State); // covered stays Safe
 }
 [Fact] public void B_UnseenDecaysOnTheNativeRevealAndIsCapped()
 {
  Assert.False(PhaseSafeArea.UnseenBelief(10,10.2f,100));             // fresh (0.25 s): seen, not unseen
  Assert.True(PhaseSafeArea.UnseenBelief(10,11,2900));                // 1 s old: radius 2500 + 400
  Assert.False(PhaseSafeArea.UnseenBelief(10,11,2901));
  Assert.True(PhaseSafeArea.UnseenBelief(10,20,6500));                // 10 s: radius 6500, the cap
  Assert.False(PhaseSafeArea.UnseenBelief(10,20.01f,1));              // past 10 s it stops counting anywhere
  Assert.Equal(6500f,PhaseSafeArea.BeliefRadius(1000));               // never grows past the cap
  Assert.False(PhaseSafeArea.UnseenBelief(null,10,1));Assert.False(PhaseSafeArea.UnseenBelief(10,9,1)); // no evidence / clock reset
  Assert.False(PhaseSafeArea.UnseenBelief(10,11,float.NaN));
 }
 [Fact] public void B_NoLiveBeliefDropsTheUnseenMargin()
 {
  // unseen=false (no belief) removes the 100 u margin: 120 u behind the wave is covered; unseen=null (today) is not.
  Assert.Equal(PhaseSafetyState.Safe,PhaseSafeArea.Assess(new PhaseSafeAreaInput(120,null,null,false,false){EvidenceMode=true}).State);
  Assert.NotEqual(PhaseSafetyState.Safe,PhaseSafeArea.Assess(new PhaseSafeAreaInput(120,null,null,false,null)).State);
 }
 [Fact] public void C_PublicNetWorthReplacesTheUnknownFarmDefault()
 {
  // Unknown lead: 50 u default shrink. Public scoreboard (n8 22:13): even farm gives 0 u; a 50% enemy lead gives 50 u.
  Assert.Equal(50f,PhaseSafeArea.Assess(new PhaseSafeAreaInput(500,null,null,false,false){EvidenceMode=true}).FarmShrink);
  Assert.Equal(0f,PhaseSafeArea.Assess(new PhaseSafeAreaInput(500,null,0,false,false){EvidenceMode=true}).FarmShrink);
  Assert.Equal(50f,PhaseSafeArea.Assess(new PhaseSafeAreaInput(500,null,.5f,false,false){EvidenceMode=true}).FarmShrink,3);
  // An ally at 580 u: covered when farm is even and nothing unseen (600 - 0 - 0), not with both unknown defaults (600 - 150).
  Assert.Equal(PhaseSafetyState.Safe,PhaseSafeArea.Assess(new PhaseSafeAreaInput(null,580,0,false,false){EvidenceMode=true}).State);
  Assert.Equal(PhaseSafetyState.Dangerous,PhaseSafeArea.Assess(new PhaseSafeAreaInput(null,580,null,false,null)).State);
 }
}
