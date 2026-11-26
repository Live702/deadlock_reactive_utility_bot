using System.Numerics;
using System.Text.Json;
using MetaBot.Decision.Fixtures;
if(args.Length==2&&args[0]=="--trial")
{
 var evidence=JsonSerializer.Deserialize<GuardianEscapeEvidence>(File.ReadAllText(args[1]),new JsonSerializerOptions{PropertyNameCaseInsensitive=true});
 var result=GuardianEscapeTrial.Evaluate(evidence);Console.WriteLine(JsonSerializer.Serialize(new{result=result.ToString(),evidence}));Environment.ExitCode=result==GuardianEscapeResult.Pass?0:2;return;
}
int n=0;void Check(bool v,string why){n++;if(!v)throw new Exception(why);}
Vector3 V(JsonElement v)=>new(v.GetProperty("x").GetSingle(),v.GetProperty("y").GetSingle(),v.GetProperty("z").GetSingle());
using var doc=JsonDocument.Parse(File.ReadAllText("Run35Checks/fixtures/run35c-deep-birth.json"));var root=doc.RootElement;var seed=GuardianEscapeFixture.Seed;var guardian=GuardianEscapeFixture.Guardian;
Check(V(root.GetProperty("point"))==seed,"EXACT recorded NAV point, not interpolation");
Check(root.GetProperty("receipt").GetProperty("candidates").EnumerateArray().Any(c=>c.GetProperty("candidate").GetInt32()==5&&c.GetProperty("reason").GetString()=="Scored"&&V(c.GetProperty("point"))==seed),"scored candidate proves known point and native snap confirmation in producer");
Check(seed.Y<guardian.Y&&Vector3.Distance(seed,guardian)>440&&Vector3.Distance(seed,guardian)<460,"lane-facing450u birth");
Check(GuardianEscapeFixture.ValidSnap(seed,guardian)&&GuardianEscapeFixture.DeepInside(seed,guardian,1000),"strict re-snap envelope and below65percent of recorded player-autoattack range");
Check(!GuardianEscapeFixture.ValidSnap(seed+new Vector3(51,0,0),guardian),"original50u displacement bound unchanged");
Check(!GuardianEscapeFixture.ValidSnap(guardian,guardian),"body centre not legal");
Check(!GuardianEscapeFixture.ValidSnap(new(-4.6600394f,784.72504f,322.72345f),guardian),"35b's1009u point rejected by deep exposure requirement");
Check(!GuardianEscapeFixture.DeepInside(seed,guardian,500)&&!GuardianEscapeFixture.DeepInside(seed,guardian,float.NaN),"actual shorter or unknown range fails closed");
Check(GuardianEscapeFixture.EmptyWindow(6.17f,0)&&GuardianEscapeFixture.EmptyWindow(15,0),"early naturally empty setup only");
Check(!GuardianEscapeFixture.EmptyWindow(15.01f,0)&&!GuardianEscapeFixture.EmptyWindow(6,1)&&!GuardianEscapeFixture.EmptyWindow(6,-1),"late/occupied/unknown troop count refuses");
int bodies=0;float minimum=float.PositiveInfinity;
foreach(var b in root.GetProperty("publicBodyWitness").GetProperty("bodies").EnumerateArray())
{
 bodies++;var origin=V(b.GetProperty("origin"));Check(GuardianEscapeFixture.ClearsBody(seed,origin,V(b.GetProperty("localMins")),V(b.GetProperty("localMaxs")),b.GetProperty("scale").GetSingle(),out var radius),"same112margin clears every captured inventory body");minimum=MathF.Min(minimum,Vector3.Distance(seed,origin)-radius-GuardianEscapeFixture.BodyMargin);
}
Check(bodies==26&&minimum>100,"recorded complete inventory has>100u additional body clearance");
Check(root.GetProperty("emptyTrooperWitness").GetProperty("rows").EnumerateArray().All(r=>r.GetProperty("trooperCount").GetInt32()==0),"retained start-window snapshots independently have zero troops");
Check(LeashingFixture.Seats.ToArray().Count(GuardianEscapeFixture.IsSeat)==1,"one seat changes; default roster unchanged");
var good=new GuardianEscapeEvidence(true,true,true,false,0,6,100,6.2f,true,6.5f,10,1,1);
Check(GuardianEscapeTrial.Evaluate(good)==GuardianEscapeResult.Pass,"positive actual exposure/trigger/exit evidence required");
Check(GuardianEscapeTrial.Evaluate(good with{GuardianDamage=0,FirstGuardianHitAt=null,FirstHotStoveAt=null})==GuardianEscapeResult.NotExposed,"35b zero-fire outcome CANNOT pass even after safe exit");
Check(GuardianEscapeTrial.Evaluate(good with{HotStoveFireCount=0})==GuardianEscapeResult.NoHotStove,"timestamp without actual fire counter cannot pass");
Check(GuardianEscapeTrial.Evaluate(good with{FirstHotStoveAt=null})==GuardianEscapeResult.NoHotStove,"tower damage alone is NOT pass");
Check(GuardianEscapeTrial.Evaluate(good with{QualifyingWindowIncludesGuardian=false})==GuardianEscapeResult.NoHotStove,"hero-only qualifying window insufficient");
Check(GuardianEscapeTrial.Evaluate(good with{LiveTroopersDuringExposure=1})==GuardianEscapeResult.TrooperConfounded,"troop-confounded interval cannot pass");
Check(GuardianEscapeTrial.Evaluate(good with{Complete=false})==GuardianEscapeResult.UnknownEvidence,"gaps do not become a pass");
Check(GuardianEscapeTrial.Evaluate(good with{Died=true})==GuardianEscapeResult.DiedOrChangedLife,"death invalidates escape");
Check(GuardianEscapeTrial.Evaluate(good with{ExitConfirmedAt=17})==GuardianEscapeResult.LateExit,"10s trigger-to-confirmed-exit budget");
Check(GuardianEscapeTrial.Evaluate(good with{FirstHotStoveAt=12})==GuardianEscapeResult.NoHotStove,"activation must occur during first5s after birth");
Check(GuardianEscapeTrial.Evaluate(good with{SustainedOutsideSeconds=.5f})==GuardianEscapeResult.ExitUnconfirmed,"one instant outside range insufficient");
Check(GuardianEscapeTrial.Evaluate(good with{SameLife=false})==GuardianEscapeResult.DiedOrChangedLife,"respawn cannot masquerade as escape");
Console.WriteLine($"PASS {n} deep-birth/empty-wave/strict-pass checks;distance={Vector3.Distance(seed,guardian):F4};minimumAdditionalBodyClearance={minimum:F4};fresh native snap/fire unobserved offline");
