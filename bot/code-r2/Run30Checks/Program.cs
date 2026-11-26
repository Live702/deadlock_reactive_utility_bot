using System.Numerics;
using System.Text.Json;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Selection;
int count=0;void Check(bool ok,string why){count++;if(!ok)throw new Exception(why);}
Estimate K(float x)=>Estimate.From(x,SourceId.Assessment);
PositionEstimate P(float x)=>PositionEstimate.From(new(x,0,0),SourceId.Admission);
using var cautious=JsonDocument.Parse(File.ReadAllText("config/personas/leash-cautious.json"));
using var aggressive=JsonDocument.Parse(File.ReadAllText("config/personas/leash-aggressive.json"));
var profile=TargetUtilityProfile.Read(cautious.RootElement.GetProperty("targetUtility"));
Check(profile.HeroPressureBonus==4&&TargetUtilityProfile.Read(aggressive.RootElement.GetProperty("targetUtility")).HeroPressureBonus==0,"cautious experimental pressure4, aggressive unchanged/defaultOFF");
var scene=new LeashScene(){Actor=1,Tick=100,Alive=true,Self=P(0),Health=K(1000),MaximumHealth=K(1000),WeaponDamage=K(20),Aggression=K(.6f),Threat=K(30),TargetWeights=new(1,.7f,1.1f,1.5f,.0003f),TargetUtility=profile};
var hero=new LeashTarget(9,LeashTargetClass.Hero,P(100),default,100,true,default,true,RelativeTtk:K(1),OwnSeen:true);
LeashTargetChoice Choose(LeashTarget t,ActivityKind activity=ActivityKind.LanePresence){scene.SetTargets(new[]{t});return LeashTargetSelection.Choose(scene,activity);}
scene.TargetUtility=profile with{HeroPressureBonus=0};var old=Choose(hero);
Check(!old.HasTarget&&old.Score==0&&old.RunnerUpScore<0,"bounded-pressureOFF reproduces negative hero vs NoOverride");
scene.TargetUtility=profile;var good=Choose(hero);
Check(good.HasTarget&&good.Target.Handle==9&&good.Score>0&&good.HeroPressureBonus==4,"admitted own seen in-range hero wins when final net utility positive");
Check(MathF.Abs(good.Score-(old.RunnerUpScore!.Value+4))<.0001f,"only bounded bonus changes, all original costs preserved");
Check(!Choose(hero with{OwnSeen=false}).HasTarget,"team-shared or unqualified sight cannot gain pressure value");
Check(!Choose(hero with{InPrimaryRange=false}).HasTarget,"out-of-range hero does not gain pressure");
Check(!Choose(hero with{AdmittedTick=99}).HasTarget,"stale hero never eligible");
Check(!Choose(hero with{Alive=false}).HasTarget,"dead hero never eligible");
Check(!Choose(hero,ActivityKind.RetreatHeal).HasTarget,"RetreatHeal still never overrides native target");
Check(!Choose(hero,ActivityKind.PressureStructure).HasTarget,"structure activity still excludes heroes");
scene.Threat=K(100);var dangerous=Choose(hero);
Check(!dangerous.HasTarget&&dangerous.RunnerUpScore<0,"high exposure remains negative despite pressure: no forced hero attack");
scene.Threat=K(30);var hugeTtk=Choose(hero with{RelativeTtk=K(100)});
Check(!hugeTtk.HasTarget,"relativeTTK cost remains effective");
var minion=hero with{Class=LeashTargetClass.Minion,Health=K(20)};var trooper=Choose(minion);
Check(trooper.HeroPressureBonus==0,"troopers receive no hero bonus");
var tower=hero with{Class=LeashTargetClass.Tower,Health=K(500),FriendlyTankProbability=K(0)};
scene.TargetUtility=profile with{HeroPressureBonus=0};var towerOff=Choose(tower,ActivityKind.PressureStructure);
scene.TargetUtility=profile;var towerOn=Choose(tower,ActivityKind.PressureStructure);
Check(towerOff==towerOn,"untanked structure selection/cost bytewise-equivalent with pressure on/off");
scene.Threat=K(0);scene.Aggression=K(1);scene.TargetWeights=new(1,.7f,1.1f,1.5f,0);
var largeBonus=profile with{HeroPressureBonus=999};scene.TargetUtility=largeBonus;
var capped=Choose(hero with{Health=K(20),RelativeTtk=K(0)});
Check(capped.HeroPressureBonus==4,"bounded even for a forged profile bypassing JSON validation");
foreach(float bad in new[]{-1f,5f})
{
 var json=cautious.RootElement.GetProperty("targetUtility").GetRawText().Replace("\"heroPressureBonus\": 4","\"heroPressureBonus\": "+bad);
 bool rejected=false;try{TargetUtilityProfile.Read(JsonDocument.Parse(json).RootElement);}catch(InvalidDataException){rejected=true;}
 Check(rejected,"invalid pressure configuration rejected");
}
scene.TargetUtility=profile;scene.TargetWeights=new(1,.7f,-4,1.5f,0);
Check(!Choose(hero with{Health=K(20),RelativeTtk=K(0)}).HasTarget,"exact zero after pressure still ties to NoOverride");
Console.WriteLine($"PASS {count} run30 qualified hero/net utility/NoOverride/exposure/retreat/structure/pressure-bound checks; no native calls.");
