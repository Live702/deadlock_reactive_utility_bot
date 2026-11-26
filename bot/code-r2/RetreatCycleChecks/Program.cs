using System.Numerics;
using System.Text.Json;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
int checks=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
static Estimate K(float value)=>Estimate.From(value,SourceId.OwnNative);
using var data=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"regression-run14r.json")));var row=data.RootElement;
float hp=row.GetProperty("health").GetSingle(),maximum=row.GetProperty("maxHealth").GetSingle();
float lanePosition=row.GetProperty("terms").GetProperty("0")[0].GetSingle(),retreatPosition=row.GetProperty("terms").GetProperty("4")[0].GetSingle(),towerPosition=row.GetProperty("terms").GetProperty("6")[0].GetSingle();
foreach(string name in new[]{"cautious","aggressive"})
{
 using var json=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"profiles","leash-"+name+".json")));
 var profile=LeashHealthProfile.Read(json.RootElement.GetProperty("activityHealth"));
 float Score(ActivityKind kind,float health,float position,OptionKey incumbent)
 {Span<float> terms=stackalloc float[LeashActivityScoring.TermCount];var score=LeashActivityScoring.Score(position,0,K(0),K(health),K(maximum),K(0),profile,new(kind,0,0),incumbent,terms,out _);Check(score.TryValue(out float value),"soft score remains finite");float sum=0;foreach(float term in terms)sum+=term;Check(MathF.Abs(sum-value)<.0001f,"health benefit/cost remains explained in existing term5");return value;}
 SelectionResult Select(float health,OptionKey incumbent)
 {var options=new[]{new ScoredOption(new(ActivityKind.LanePresence,0,0),K(Score(ActivityKind.LanePresence,health,lanePosition,incumbent))),new ScoredOption(new(ActivityKind.PressureStructure,0,0),K(Score(ActivityKind.PressureStructure,health,towerPosition,incumbent))),new ScoredOption(new(ActivityKind.RetreatHeal,0,0),K(Score(ActivityKind.RetreatHeal,health,retreatPosition,incumbent)))};return new UtilitySelector().Select(options,new OptionAssessment[3],incumbent);}
 var lane=new OptionKey(ActivityKind.LanePresence,0,0);var retreat=new OptionKey(ActivityKind.RetreatHeal,0,0);
 Check(Select(hp,lane).Key.Kind==ActivityKind.RetreatHeal,name+": real466/1032 state now prefers recovery");
 Check(Select(maximum,lane).Key.Kind==ActivityKind.LanePresence,name+": full HP prefers lane despite safety-only retreat point");
 Check(Select(.85f*maximum,retreat).Key.Kind==ActivityKind.LanePresence,name+": recoveredHP leaves recovery through normal selector");
 Check(Select(.15f*maximum,lane).Key.Kind==ActivityKind.RetreatHeal,name+": low HP still retreats");
 float health=Score(ActivityKind.RetreatHeal,hp,retreatPosition,lane);
 if(name=="aggressive")
 {
  Check(LeashActivityScoring.RetreatBonus(K(hp),K(maximum),profile with {RetreatExponent=4,HealthyRetreatCost=0}).TryValue(out float original)&&MathF.Abs(original-row.GetProperty("oldBonus").GetSingle())<.00001f,"recorded health term independently agrees with466/1032");
  Check(MathF.Abs(health-row.GetProperty("newRetreatScore").GetSingle())<.0001f,"offline new score agrees with independent recorded-term replay");
 }
 Console.WriteLine($"{name}: real state Lane={Score(ActivityKind.LanePresence,hp,lanePosition,lane):F4} Retreat={health:F4}; recovered selects lane");
 // A huge competing value can still overrule recovery; no HP gate/latch.
 var huge=new[]{new ScoredOption(lane,K(1000)),new ScoredOption(retreat,K(health))};Check(new UtilitySelector().Select(huge,new OptionAssessment[2],retreat).Key.Kind==ActivityKind.LanePresence,"finite recovery preference can lose to better utility");
 var points=new Vector3[8];for(int i=0;i<8;i++)points[i]=new(i,i,100);var before=points.ToArray();
 var self=new Vector3(7000,-1800,300);var home=PositionEstimate.From(new(-1216,-9984,1230.73f),SourceId.PublicMap);
 Check(PositionAttractors.HomeCandidates(self,home,profile.HomeStep,profile.HomeFarStep,points),"current-relative home proposals available");
 Check(points[2].Z==self.Z&&points[3].Z==self.Z,"home samples preserve local height pending native snap");
 Check(MathF.Abs(Vector3.Distance(points[2],self)-profile.HomeStep)<.01f&&MathF.Abs(Vector3.Distance(points[3],self)-profile.HomeFarStep)<.01f,"bounded ordinary home steps");
 Check(Vector3.Distance(points[3],home.Value)<Vector3.Distance(points[2],home.Value)&&Vector3.Distance(points[2],home.Value)<Vector3.Distance(self,home.Value),"both proposals actually reduce base distance");
 foreach(int i in new[]{0,1,4,5,6,7})Check(points[i]==before[i],"current/front/urgent escape slots preserved");
 var saved=points.ToArray();Check(!PositionAttractors.HomeCandidates(self,default,200,600,points)&&points.SequenceEqual(saved),"Unknown home cannot fabricate proposals");
 var near=new Vector3(home.Value.X+10,home.Value.Y,300);PositionAttractors.HomeCandidates(near,home,200,600,points);Check(points[2].X==home.Value.X&&points[2].Y==home.Value.Y,"no overshoot near home");
 var other=new Vector3(-7000,1800,300);var sapphire=PositionEstimate.From(new(1216,10240,1218),SourceId.PublicMap);PositionAttractors.HomeCandidates(other,sapphire,200,600,points);Check(Vector3.Distance(points[3],sapphire.Value)<Vector3.Distance(other,sapphire.Value),"Sapphire orientation also points toward own home");
}
// A home option still pays the existing physical danger/snap costs.
var candidates=new PositionCandidate[8];var trace=new PositionScore[8];
for(int i=0;i<8;i++)candidates[i]=new(i,PositionEstimate.From(new Vector3(i*100,0,0),SourceId.NativeRouteSample),true,new(K(0),K(1)),K(i==3?2:i==2?1:0),K(0));
var weights=new PositionWeights(1,1,0,.01f,0);var prior=new UnknownContributionPrior(UncertainPolicy.Neutral,100,50,0);
Check(PositionalScorer.Choose(candidates,trace,weights,prior,prior).Id==3,"beneficial home point can win positional utility");
candidates[3]=candidates[3] with {Fields=new(K(1000),K(1))};Check(PositionalScorer.Choose(candidates,trace,weights,prior,prior).Id==2,"unsafe home path can lose normally, no forced march to base");
candidates[2]=candidates[2] with {NativeSnapConfirmed=false};candidates[3]=candidates[3] with {NativeSnapConfirmed=false};Check(PositionalScorer.Choose(candidates,trace,weights,prior,prior).Id is not(2 or 3),"unvalidated home proposals cannot become applied native goals");
Console.WriteLine($"PASS {checks} retreat utility/return/home-proposal checks; synthetic geometry, no native heal/motion/complete-cycle proof");
