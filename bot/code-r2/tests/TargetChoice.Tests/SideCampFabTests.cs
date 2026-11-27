using System.Reflection;
using System.Text.Json;
using Bot.Contracts;
using Bot.Utility;
using Xunit;
public class SideCampFabTests
{
 static BotSession A()=>new(new(1),new(1),new(1),new(1));
 static JsonDocument Resource(string name)
 {using var s=Assembly.GetExecutingAssembly().GetManifestResourceStream(name)!;return JsonDocument.Parse(s);}
 static (string Name,float X,float Y)[] Camps()
  =>Resource("MetaBot.PhaseWeakCamps").RootElement.GetProperty("weakCamps").EnumerateArray().Select(c=>
  {var o=c.GetProperty("camp").GetProperty("origin").GetString()!.Trim('[',']',' ').Split(',').Select(v=>float.Parse(v,System.Globalization.CultureInfo.InvariantCulture)).ToArray();
   return (c.GetProperty("camp").GetProperty("targetname").GetString()!,o[0],o[1]);}).ToArray();
 static float Lateral(int lane,float x,float y)
 {
  var pts=Resource("Fixture.SelectedLanes").RootElement.GetProperty("lanes").EnumerateArray().First(l=>l.GetProperty("lane").GetInt32()==lane)
   .GetProperty("points").EnumerateArray().Select(p=>(X:p.GetProperty("x").GetSingle(),Y:p.GetProperty("y").GetSingle())).ToArray();
  float best=float.PositiveInfinity;
  for(int i=0;i+1<pts.Length;i++)
  {
   var (ax,ay)=pts[i];var (bx,by)=pts[i+1];float dx=bx-ax,dy=by-ay,l=dx*dx+dy*dy;
   float t=l>0?Math.Clamp(((x-ax)*dx+(y-ay)*dy)/l,0,1):0;best=MathF.Min(best,MathF.Sqrt(MathF.Pow(x-ax-t*dx,2)+MathF.Pow(y-ay-t*dy,2)));
  }
  return best;
 }
 static string? Side(int team,int lane)
 {
  var camps=Camps();var c=camps.Select(k=>(OwnSide:k.Y*(team==2?-1:1)>0,LateralDistance:Lateral(lane,k.X,k.Y))).ToArray();
  int i=SideCampSelection.Choose(c);return i<0?null:camps[i].Name;
 }
 [Fact] public void AmberLeftLaneKeepsDockSideCamp()=>Assert.Contains("dock_authority",Side(2,1));
 [Fact] public void MidLanesKeepTheirUtilityCamps(){Assert.Contains("se_utility",Side(2,4));Assert.Contains("nw_utility",Side(3,4));}
 [Fact] public void SapphireLaneSixKeepsParkClub()=>Assert.Contains("park_club",Side(3,6));
 // Run 88 behaviour 3: Sapphire lane 1 was sent ~5,400 u to nw_utility_south near mid in LANING.
 [Fact] public void FarCampIsNotASideCamp(){Assert.Null(Side(3,1));Assert.Null(Side(2,6));}
 [Fact] public void EnemySideOrUnknownDistanceNeverSide()
 {Assert.Equal(-1,SideCampSelection.Choose([(false,100f),(true,float.NaN)]));Assert.Equal(1,SideCampSelection.Choose([(true,1900f),(true,-300f)]));}
 static CampTripObservation O(double now,float distance,bool guard=true)=>new(A(),now,false,false,false,true,1000){DistanceToCamp=distance,ProgressGuard=guard};
 [Fact] public void ApproachWithoutProgressReturnsAfterSixSeconds()
 {
  var s=new CampTripState();s.SelectedApproach(A(),0,0);
  Assert.Equal(CampTripPhase.Approaching,s.Read(O(0,2400)).Phase);
  Assert.Equal(CampTripPhase.Approaching,s.Read(O(3,2300)).Phase);
  var d=s.Read(O(6.1,2228));Assert.Equal(CampTripPhase.Returning,d.Phase);Assert.Equal("NoProgressReturn",d.Reason);
 }
 [Fact] public void ApproachMakingProgressContinues()
 {
  var s=new CampTripState();s.SelectedApproach(A(),0,0);s.Read(O(0,4200));
  Assert.Equal(CampTripPhase.Approaching,s.Read(O(6,3000)).Phase);Assert.Equal(CampTripPhase.Approaching,s.Read(O(12,1800)).Phase);
 }
 [Fact] public void GuardOffKeepsLegacyApproach()
 {var s=new CampTripState();s.SelectedApproach(A(),0,0);s.Read(O(0,2400,false));Assert.Equal(CampTripPhase.Approaching,s.Read(O(7,2390,false)).Phase);}
 [Fact] public void ArrivedInspectionIsNotJudgedAsStall()
 {var s=new CampTripState();s.SelectedApproach(A(),0,0);s.Read(O(0,100));Assert.Equal(CampTripPhase.Approaching,s.Read(O(6.5,90)).Phase);}
 [Fact] public void NoProgressBacksOffThatCampForThirtySeconds()
 {var b=new CampInspectionBackoff();b.NoProgress(A(),0,10);Assert.False(b.CanVisit(A(),0,39));Assert.True(b.CanVisit(A(),0,40));Assert.True(b.CanVisit(A(),1,11));}
}
