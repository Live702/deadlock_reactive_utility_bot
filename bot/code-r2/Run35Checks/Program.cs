using System.Numerics;
using System.Text.Json;
using MetaBot.Decision.Fixtures;
int n=0;void Check(bool v,string why){n++;if(!v)throw new Exception(why);}
var seed=GuardianEscapeFixture.Seed;var guardian=GuardianEscapeFixture.Guardian;
Check(Vector3.Distance(seed,guardian)>1000&&Vector3.Distance(seed,guardian)<1010,"fresh capture Guardian distance1008.6954u");
Check(GuardianEscapeFixture.ValidSnap(seed,guardian),"seed valid");
Check(!GuardianEscapeFixture.ValidSnap(seed+new Vector3(51,0,0),guardian),"snap displacement fail");
Check(!GuardianEscapeFixture.ValidSnap(guardian,guardian),"body-centre birth fails");
Check(!GuardianEscapeFixture.ValidSnap(seed,guardian+new Vector3(129,0,0)),"wrong landmark fails");
Check(!GuardianEscapeFixture.ValidSnap(new(float.NaN,0,0),guardian),"invalid seed fails");
Check(GuardianEscapeFixture.ClearsBody(seed,guardian,new(-100,-100,0),new(100,100,300),1,out var radius)&&radius>300,"conservative three-dimensional body sphere clear");
Check(!GuardianEscapeFixture.ClearsBody(guardian,guardian,new(-100,-100,0),new(100,100,300),1,out _),"inside body rejected");
Check(!GuardianEscapeFixture.ClearsBody(seed,guardian,new(-100,-100,0),new(100,100,300),3,out _),"scaled body and pawn margin considered");
Check(!GuardianEscapeFixture.ClearsBody(seed,guardian,Vector3.One,Vector3.Zero,1,out _),"invalid bounds fail closed");
Check(!GuardianEscapeFixture.ClearsBody(seed,guardian,Vector3.Zero,Vector3.One,float.NaN,out _),"invalid scale fails closed");
Check(LeashingFixture.Seats.ToArray().Count(GuardianEscapeFixture.IsSeat)==1&&GuardianEscapeFixture.IsSeat(new(2,4)),"exactly one Amber seat changes");
using var retained=JsonDocument.Parse(File.ReadAllText("Run35Checks/fixtures/run35b-live-preconditions.json"));var root=retained.RootElement;
Vector3 V(JsonElement v)=>new(v.GetProperty("x").GetSingle(),v.GetProperty("y").GetSingle(),v.GetProperty("z").GetSingle());
var post=root.GetProperty("postSpawn");var liveGuardian=V(post.GetProperty("guardian"));
Check(root.GetProperty("initialGuardianCount").GetInt32()==0&&post.GetProperty("guardianCount").GetInt32()==1,"initial missing Guardian was startup timing, not stale map");
Check(liveGuardian==GuardianEscapeFixture.Guardian,"anchor independently revalidated from post-spawn current-map record");
var gs=root.GetProperty("guardianSnapshot");
Check(gs.GetProperty("role").GetString()=="guardian"&&gs.GetProperty("team").GetInt32()==3&&gs.GetProperty("alive").GetBoolean()&&V(gs.GetProperty("position"))==liveGuardian,"fresh independent public Guardian identity matches capture");
Check(Vector3.Distance(seed,liveGuardian)<gs.GetProperty("actualAttackRange").GetSingle(),"captured snapped birth inside current recorded1300u effective Guardian range");
Check(post.GetProperty("bodies").EnumerateArray().Count(b=>b.GetProperty("handle").GetUInt32()==gs.GetProperty("handle").GetUInt32()&&b.GetProperty("team").GetInt32()==3&&V(b.GetProperty("origin"))==liveGuardian)==1,"same packed Guardian identity joins snapshot and body capture");
int samples=0;foreach(var snap in root.GetProperty("snaps").EnumerateArray())
{
 var point=V(snap.GetProperty("snapped"));samples++;
 Check(Vector3.Distance(point,seed)<.0001f,"new seed is repeatedly observed native NAV point");
 Check(snap.GetProperty("displacement").GetSingle()>50,"old seed's actual displacement exceeded unchanged guard");
 Check(GuardianEscapeFixture.ValidSnap(point,liveGuardian),"offline retained native-point geometry passes NEW seed strict guard");
}
Check(samples==12,"all twelve retained native snaps, not cherry-picked sample");
int bodies=0;float minimumClearance=float.PositiveInfinity;
foreach(var body in post.GetProperty("bodies").EnumerateArray())
{
 bodies++;var origin=V(body.GetProperty("origin"));var min=V(body.GetProperty("localMins"));var max=V(body.GetProperty("localMaxs"));var scale=body.GetProperty("scale").GetSingle();
 bool clear=GuardianEscapeFixture.ClearsBody(seed,origin,min,max,scale,out float bodyRadius);
 Check(clear,"every captured live structure body clears new seed with SAME112u margin");
 minimumClearance=MathF.Min(minimumClearance,Vector3.Distance(seed,origin)-bodyRadius-GuardianEscapeFixture.BodyMargin);
}
Check(bodies==26&&minimumClearance>0,"full post-spawn structure set and positive minimum clearance");
Console.WriteLine($"run35b offline preconditions PASS: snaps={samples},bodies={bodies},GuardianDistance={Vector3.Distance(seed,liveGuardian):F4},minimumAdditionalBodyClearance={minimumClearance:F4}; fresh setup snap/fire still requires runtime verification");
Console.WriteLine($"PASS {n} run35 fixture geometry checks; native snap/actual body bounds/exposure unknown until setup");
