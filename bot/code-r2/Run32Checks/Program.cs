using System.Numerics;
using System.Text.Json;
using MetaBot.Decision;
using MetaBot.Decision.Positioning;
using MetaBot.Model;
int count=0;void Check(bool ok,string why){count++;if(!ok)throw new Exception(why);}
using var cautious=JsonDocument.Parse(File.ReadAllText("config/personas/leash-cautious.json"));
using var aggressive=JsonDocument.Parse(File.ReadAllText("config/personas/leash-aggressive.json"));
float front=PositionAttractors.ReadKnownFrontStandoff(cautious.RootElement),fallback=cautious.RootElement.GetProperty("standoff").GetSingle();
Check(front==250&&fallback==500,"ONLY known-front cautious offset250; fallback remains500");
Check(PositionAttractors.ReadKnownFrontStandoff(aggressive.RootElement)==100,"unconfigured aggressive profile keeps original100");
Estimate K(float x)=>Estimate.From(x,SourceId.DeveloperPrior);
var lane=new LaneGeometry(4,2,new[]{Vector3.Zero,new Vector3(0,6000,0)},"synthetic reference geometry, not native nav proof");
foreach(int team in new[]{2,3})
{
 var wave=Estimate.From(3000,SourceId.Admission);
 var old=PositionAttractors.BehindFront(lane,team,wave,K(500));
 var now=PositionAttractors.BehindFront(lane,team,wave,K(front));
 Check(old.HasValue&&now.HasValue&&MathF.Abs(lane.ProjectXY(now.Value,team).Progress-lane.ProjectXY(old.Value,team).Progress-250)<.001f,"known-front reference advances250 in both team orientations");
 Check(!PositionAttractors.BehindFront(lane,team,default,K(front)).HasValue,"missing front stays missing");
 var guardian=PositionEstimate.From(new Vector3(0,2000,123),SourceId.PublicMap);
 var behind=PositionAttractors.BehindGuardian(lane,team,guardian,K(fallback));
 Check(behind.HasValue&&behind.Value.Z==123&&MathF.Abs(lane.ProjectXY(guardian.Value,team).Progress-lane.ProjectXY(behind.Value,team).Progress-500)<.001f,"no-front reference keeps500landmark clearance and guardian groundZ");
}
using var legacy=JsonDocument.Parse("{\"standoff\":500}");
Check(PositionAttractors.ReadKnownFrontStandoff(legacy.RootElement)==500,"legacy profiles preserve29behavior");
using var bad=JsonDocument.Parse("{\"standoff\":500,\"knownFrontStandoff\":-1}");
bool rejected=false;try{PositionAttractors.ReadKnownFrontStandoff(bad.RootElement);}catch(InvalidDataException){rejected=true;}
Check(rejected,"negative override rejected");
Console.WriteLine($"PASS {count} run32 known-front-only reference/profile checks; no native operation.");
