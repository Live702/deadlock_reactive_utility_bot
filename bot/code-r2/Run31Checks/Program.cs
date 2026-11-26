using System.Numerics;
using System.Text.Json;
using MetaBot.Decision;
using MetaBot.Decision.Assessments;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
Estimate K(float value)=>Estimate.From(value,SourceId.DeveloperPrior);
Vector3 V(JsonElement e)=>new(e.GetProperty("x").GetSingle(),e.GetProperty("y").GetSingle(),e.GetProperty("z").GetSingle());
var body=FriendlyClearance.Body(new(-16,-16,0),new(16,16,72),Vector3.Zero,1);
Check(body.Known&&MathF.Abs(body.Radius-MathF.Sqrt(512))<.001f&&body.MinZ==0&&body.MaxZ==72,"body comes from supplied measured bounds, not an assumed24/32radius");
var guardian=new FriendlyFootprint(99,new(0,-1792,376.03125f),new(-40,-40,0),new(40,40,220),new(0,90,0),1);
FriendlyClearanceTerms S(Vector3 point,FriendlyFootprint? solid=null,FriendlyBody? shape=null,bool front=true)=>FriendlyClearance.Score(front,point,shape??body,[solid??guardian]);
Check(S(guardian.Origin).Cost==2&&!S(guardian.Origin).UsedPrior,"inside receives a finite declared cost, never exclusion");
Check(S(guardian.Origin+new Vector3(0,40+body.Radius,0)).Cost>1.999f,"body-contact edge still pays full cost");
Check(S(guardian.Origin+new Vector3(0,40+1.5f*body.Radius,0)).Cost>0&&S(guardian.Origin+new Vector3(0,40+1.5f*body.Radius,0)).Cost<2,"cost fades continuously through a measured-radius band");
Check(S(guardian.Origin+new Vector3(0,40+2.01f*body.Radius,0)).Cost==0,"nearby clear space is not a whole-area ban");
Check(S(guardian.Origin+new Vector3(0,0,300)).Cost==0,"vertical separation is respected");
Check(S(guardian.Origin+new Vector3(0,0,-50)).Cost==2,"full actor height catches overlap missed by a foot-only test");
Check(!S(guardian.Origin,front:false).Active&&S(guardian.Origin,front:false).Cost==0,"unknown-front behavior is exactly unchanged from29");
Check(S(guardian.Origin,shape:default(FriendlyBody)).UsedPrior&&S(guardian.Origin,shape:default(FriendlyBody)).BodyRadius==null,"missing own bounds is an explicit prior, not invented geometry");
Check(S(guardian.Origin,guardian with{Known=false}).UnknownStructures==1&&S(guardian.Origin,guardian with{Known=false}).UsedPrior,"unmatched public structure keeps Unknown distinct from clear");
Check(S(guardian.Origin,guardian with{Scale=float.NaN}).UsedPrior,"bad input scale gives finite prior");
Check(S(new(float.NaN,0,0)).Cost==2&&S(new(float.NaN,0,0)).UsedPrior,"nonfinite candidate cannot fabricate known clearance");
Check(!FriendlyClearance.Body(new(-16,-16,0),new(16,16,72),new(.1f,0,0),1).Known,"unverified tilted body remains unknown");
Check(!FriendlyClearance.Body(new(-16,-16,0),new(16,16,72),Vector3.Zero,0).Known,"invalid body scale fails closed to prior");
var turned=guardian with{Min=new(-10,-40,0),Max=new(10,40,220),Rotation=new(0,90,0)};
Check(S(turned.Origin+new Vector3(70,0,0),turned).Cost>S(turned.Origin+new Vector3(0,70,0),turned).Cost,"inverse yaw changes asymmetric footprint clearance");
Check(S(guardian.Origin+new Vector3(100,0,0),guardian with{Scale=2}).Cost>0,"positive scale enlarges enclosing-risk geometry");
var malformed=body with{Radius=0};Check(S(guardian.Origin,shape:malformed).UsedPrior,"malformed known-body input cannot divide by zero");
Check(FriendlyClearance.Score(true,guardian.Origin,body,[]).Cost==0,"known empty admitted-friendly set adds no invented obstruction");

using var catalogue=JsonDocument.Parse(File.ReadAllText("config/friendly-structure-geometry.json"));
var shapes=catalogue.RootElement.GetProperty("bounds").EnumerateArray().ToArray();
Check(catalogue.RootElement.GetProperty("map").GetString()=="dl_midtown"&&shapes.Length==30,"source30 public shapes retained");
Check(shapes.All(e=>!e.TryGetProperty("handle",out _)),"no cross-run native identities in public geometry catalogue");
Check(shapes.Select(e=>V(e.GetProperty("origin"))).Distinct().Count()==30,"public origin join is unique");
var nativeGuardian=shapes.Single(e=>Vector3.Distance(V(e.GetProperty("origin")),guardian.Origin)<.001f);
guardian=new(99,V(nativeGuardian.GetProperty("origin")),V(nativeGuardian.GetProperty("min")),V(nativeGuardian.GetProperty("max")),V(nativeGuardian.GetProperty("rotation")),nativeGuardian.GetProperty("AbsoluteScale").GetSingle());
using var fixture=JsonDocument.Parse(File.ReadAllText("Run31Checks/fixtures/lane4-retained.json"));
foreach(var row in fixture.RootElement.GetProperty("rows").EnumerateArray())
{
    Check(row.GetProperty("frontKnown").GetBoolean(),"retained bank is the known-front case");
    var raw=row.GetProperty("candidates").EnumerateArray().ToArray();
    foreach(float halfWidth in new[]{16f,24f,32f})
    {
        var supplied=FriendlyClearance.Body(new(-halfWidth,-halfWidth,0),new(halfWidth,halfWidth,72),Vector3.Zero,1);
        PositionCandidate[] Bank(bool enabled)=>raw.Select(c=>
        {
            var point=V(c.GetProperty("point"));var t=FriendlyClearance.Score(enabled,point,supplied,[guardian]);
            return new PositionCandidate(c.GetProperty("id").GetInt32(),PositionEstimate.From(point,SourceId.NativeRouteSample),true,new FieldResult(K(0),K(1)),K(c.GetProperty("score").GetSingle()-t.Cost),K(0));
        }).ToArray();
        var weights=new PositionWeights(0,0,0,.01f,.1f);var prior=new UnknownContributionPrior(UncertainPolicy.Neutral,0,0,0);
        var original=Bank(false);var trace=new PositionScore[original.Length];
        var before=PositionalScorer.Choose(original,trace,weights,prior,prior,8);
        Check(before.Id==row.GetProperty("baselineWinner").GetInt32()&&before.KeptIncumbent==row.GetProperty("baselineKept").GetBoolean(),"baseline winner/hysteresis reproduced before any new cost");
        var changed=Bank(true);var after=PositionalScorer.Choose(changed,trace,weights,prior,prior,8);
        int expected=row.GetProperty("tick").GetInt32()==28758?3:4;
        Check(after.Id==expected&&!after.KeptIncumbent,"finite common cost breaks unsafe reference/incumbent; no eligibility changes");
        Check(FriendlyClearance.Score(true,after.Point.Value,supplied,[guardian]).Cost<2,"selected alternative outside body-contact plateau");
        Check(changed.Length==9&&changed.All(c=>c.NativeSnapConfirmed&&c.Point.HasValue)&&trace.All(s=>s.Score.HasValue),"all9 including self and incumbent stay eligible/scored");
        Check(FriendlyClearance.Score(true,V(raw.Single(c=>c.GetProperty("id").GetInt32()==0).GetProperty("point")),supplied,[guardian]).Cost>0,"self candidate receives same body-aware rule");
        after.Score.TryValue(out float score);Console.WriteLine($"retained tick={row.GetProperty("tick")} suppliedHalfWidth={halfWidth} measuredEnclosingRadius={supplied.Radius:F3} winner={after.Id} score={score:F6}");
    }
}
Console.WriteLine($"PASS {checks} run31 finite-clearance/public-shape/known-front retained checks; supplied hull sensitivity, NOT native motion proof.");
