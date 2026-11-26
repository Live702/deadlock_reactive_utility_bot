using System.Numerics;
using System.Text.Json;
using MetaBot.Decision;
using MetaBot.Decision.Assessments;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using MetaBot.Model;

int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
Estimate K(float value)=>Estimate.From(value,SourceId.DeveloperPrior);
PositionEstimate P(Vector3 value,float age=0,float precision=0)=>PositionEstimate.From(value,SourceId.PublicMap,age,precision);
Vector3 V(JsonElement value)=>new(value.GetProperty("x").GetSingle(),value.GetProperty("y").GetSingle(),value.GetProperty("z").GetSingle());
var straight=new LaneGeometry(1,2,[new(0,0,800),new(2000,0,800)],"synthetic team-oriented lane with untrusted transport height");
var guardian=P(new(1000,0,248),age:2,precision:3);
var amber=PositionAttractors.BehindGuardian(straight,2,guardian,K(500));
var sapphire=PositionAttractors.BehindGuardian(straight,3,guardian,K(500));
Check(amber.HasValue&&amber.Value==new Vector3(500,0,248),"Amber fallback is behind public Guardian, at Guardian ground height");
Check(sapphire.HasValue&&sapphire.Value==new Vector3(1500,0,248),"Sapphire fallback reverses lane orientation");
Check(amber.Status==EstimateStatus.Estimated&&amber.Source==SourceId.Assessment&&amber.Age==2&&amber.Precision==3,"fallback remains a dated estimated position");
var uncertain=PositionAttractors.BehindGuardian(straight,2,guardian,Estimate.From(500,SourceId.DeveloperPrior,spread:4,age:5,precision:6));
Check(uncertain.Age==5&&uncertain.Precision==13,"landmark and standoff uncertainty propagate");
Check(PositionAttractors.BehindGuardian(straight,2,guardian,K(2000)).Value==new Vector3(0,0,248),"fallback clamps to this team's lane start");
Check(PositionAttractors.BehindGuardian(straight,3,guardian,K(2000)).Value==new Vector3(2000,0,248),"reverse-team fallback clamps to its own start");
Check(!PositionAttractors.BehindGuardian(straight,2,default,K(500)).HasValue,"missing Guardian cannot become an invented position");
Check(!PositionAttractors.BehindGuardian(straight,2,guardian with{Status=EstimateStatus.Unavailable},K(500)).HasValue,"unavailable Guardian stays unavailable to the estimate");
Check(!PositionAttractors.BehindGuardian(straight,2,guardian with{Value=new(float.NaN,0,0)},K(500)).HasValue,"nonfinite supplied landmark fails closed");
Check(!PositionAttractors.BehindGuardian(straight,1,guardian,K(500)).HasValue,"unsupported team fails closed");
Check(!PositionAttractors.BehindGuardian(straight,2,guardian,K(-1)).HasValue,"negative standoff fails closed");
Check(!PositionAttractors.BehindGuardian(straight,2,guardian,K(float.NaN)).HasValue,"unknown standoff cannot silently become zero");
Check(!PositionAttractors.BehindFront(straight,2,default,K(500)).HasValue,"a public landmark does not make an Unknown wave front Known");

using var map=JsonDocument.Parse(File.ReadAllText("config/lane-selected.json"));
var laneJson=map.RootElement.GetProperty("lanes").EnumerateArray().Single(l=>l.GetProperty("lane").GetInt32()==1);
var lane=new LaneGeometry(1,laneJson.GetProperty("teamAtStart").GetInt32(),laneJson.GetProperty("points").EnumerateArray().Select(V),laneJson.GetProperty("provenance").GetString()!);
using var retained=JsonDocument.Parse(File.ReadAllText("Run29Checks/fixtures/lane1-retained.json"));
var g=retained.RootElement.GetProperty("guardian").EnumerateArray().Select(x=>x.GetSingle()).ToArray();
var oldReference=new Vector3(g[0],g[1],g[2]);
int rows=0;
foreach(var row in retained.RootElement.GetProperty("rows").EnumerateArray())
{
    rows++;
    Check(!row.GetProperty("frontKnown").GetBoolean()&&row.GetProperty("purpose").GetInt32()==0,"retained cohort is no-front LanePresence alternative only");
    var self=V(row.GetProperty("selfPosition"));
    var next=PositionAttractors.BehindGuardian(lane,2,P(oldReference),K(row.GetProperty("standoff").GetSingle()));
    Check(next.HasValue&&MathF.Abs(next.Value.X-(-8197.774f))<.1f&&MathF.Abs(next.Value.Y-(-2188.931f))<.1f&&next.Value.Z==oldReference.Z,"actual selected lane reproduces proposed fallback, overriding transport Z");
    float Attraction(Vector3 at,Vector3 reference)=>2*MathF.Exp(-Vector3.Distance(at,reference)/500)+(Vector3.Distance(self,reference)-Vector3.Distance(at,reference))*.002f;
    var raw=row.GetProperty("candidates").EnumerateArray().ToArray();
    PositionCandidate[] Candidates(bool replace)=>raw.Select(c=>
    {
        var at=V(c.GetProperty("point"));float score=c.GetProperty("score").GetSingle();
        if(replace)score+=Attraction(at,next.Value)-Attraction(at,oldReference);
        // Preserve the recorded total of all other terms. This does not reconstruct
        // missing admitted inputs, native snap results, or full controller state.
        return new PositionCandidate(c.GetProperty("id").GetInt32(),P(at),true,new FieldResult(K(0),K(1)),K(score),K(0));
    }).ToArray();
    var weights=new PositionWeights(0,0,0,.01f,row.GetProperty("hysteresis").GetSingle());
    var prior=new UnknownContributionPrior(UncertainPolicy.Neutral,0,0,0);
    var oldCandidates=Candidates(false);var oldTrace=new PositionScore[oldCandidates.Length];
    var oldChoice=PositionalScorer.Choose(oldCandidates,oldTrace,weights,prior,prior,incumbent:8);
    Check(oldChoice.Id==row.GetProperty("originalWinner").GetInt32()&&oldChoice.KeptIncumbent==row.GetProperty("originalKeptIncumbent").GetBoolean(),"baseline reproduces recorded winner and hysteresis");
    var changed=Candidates(true);var trace=new PositionScore[changed.Length];
    var winner=PositionalScorer.Choose(changed,trace,weights,prior,prior,incumbent:8);
    Check(winner.Id==3&&!winner.KeptIncumbent,"reference-only change defeats inside-Guardian incumbent beyond existing hysteresis");
    Check(winner.Point.Value.Y< -1896-40,"winner lies behind the friendly Guardian footprint with clearance");
    var incumbent=trace.Single(c=>c.Id==8);var winning=trace.Single(c=>c.Id==winner.Id);
    Check(winning.Score.TryValue(out float score)&&incumbent.Score.TryValue(out float old)&&score>old+weights.Hysteresis,"score change is soft, with no candidate exclusion");
    Check(changed.Any(c=>c.Id==8&&c.NativeSnapConfirmed&&c.Point.HasValue),"old goal remains an eligible scored candidate");
    winner.Score.TryValue(out float winningScore);
    incumbent.Score.TryValue(out float incumbentScore);
    Console.WriteLine($"retained actor={row.GetProperty("actor").GetUInt32()} tick={row.GetProperty("tick").GetInt32()} old=8 new={winner.Id} score={winningScore:F6} incumbent={incumbentScore:F6}");
}
Check(rows==4,"both runs retain both sampled stall rows");
Console.WriteLine($"PASS {checks} run29 fallback and retained-score checks; conditional scoring only, no native stationary/structure/speed/damage claim.");
