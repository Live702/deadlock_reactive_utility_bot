using System.Numerics;
using System.Text.Json;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Selection;
int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
Estimate Hp(float hp,float age=0,SourceId source=SourceId.Admission,float spread=0)=>Estimate.From(hp,source,spread,age);
float Value(LeashScene scene,LeashTarget t){var v=LastHitReadiness.Value(scene,in t);Check(v.TryValue(out float value)&&float.IsFinite(value),"finite explicitly neutral bonus");return value;}
var scene=new LeashScene{Tick=10,Alive=true,Self=PositionEstimate.From(Vector3.Zero,SourceId.OwnNative),WeaponDamage=Estimate.From(10,SourceId.DeveloperPrior,2.5f,estimated:true),WeaponDamageBound=true,Threat=default,Aggression=Estimate.From(1,SourceId.OwnNative),TargetWeights=new(1,1,1.5f,1.3f,.0002f)};
using var profile=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"profiles/leash-aggressive.json")));
scene.TargetUtility=TargetUtilityProfile.Read(profile.RootElement.GetProperty("targetUtility"));
var target=new LeashTarget(123,LeashTargetClass.Minion,PositionEstimate.From(new Vector3(500,0,0),SourceId.Admission),Hp(10),10,true,default,true);
Check(Math.Abs(Value(scene,target)-1.3f)<1e-6,"one estimated bullet gets existing LastHit weight as finite value");
Check(Math.Abs(Value(scene,target with {Health=Hp(15)})-.65f)<1e-6,"continuous taper above one bullet");
Check(Value(scene,target with {Health=Hp(20)})==0&&Value(scene,target with {Health=Hp(200)})==0,"two-plus bullets do not get terminal value");
foreach(var invalid in new[]{target with {Class=LeashTargetClass.Hero},target with {Class=LeashTargetClass.Tower},target with {InPrimaryRange=false},target with {Alive=false},target with {AdmittedTick=9},target with {Position=default},target with {Position=PositionEstimate.From(new Vector3(500,0,0),SourceId.LastSeen)},target with {Position=PositionEstimate.From(new Vector3(500,0,0),SourceId.Admission,age:.1f)},target with {Health=default},target with {Health=Hp(0)},target with {Health=Hp(-1)},target with {Health=Hp(10,.1f)},target with {Health=Hp(10,source:SourceId.DeveloperPrior)}})
    Check(Value(scene,invalid)==0,"no readiness invented from unknown/private/stale/out-of-range/non-minion/dead input");
scene.WeaponDamageBound=false;Check(Value(scene,target)==0,"unbound fallback20 cannot create a last-hit bonus");
scene.SetTargets([target]);Check(!LeashTargetSelection.Choose(scene,ActivityKind.LanePresence).HasTarget,"original capped-log curve loses to native-free0 under unknown threat cost");
scene.WeaponDamageBound=true;
var choice=LeashTargetSelection.Choose(scene,ActivityKind.LanePresence);
Check(choice.HasTarget&&choice.Target.Handle==123&&choice.Score>0&&choice.LastHitReadyValue.TryValue(out float bonus)&&bonus==1.3f,"finishing value can beat NoOverride without forcing a shot");
Check(new[]{choice.Top1,choice.Top2,choice.Top3}.Any(t=>t.Kind==UtilityTermKind.Bias&&t.Slot==1&&t.Contribution==1.3f),"separate finishing bias retained among target terms");
scene.SetTargets([target with {Handle=124,Health=Hp(200)},target]);Check(LeashTargetSelection.Choose(scene,ActivityKind.LanePresence).Target.Handle==123,"lowHP minion preferred over same-distance healthy minion");
scene.Threat=Estimate.From(1000,SourceId.Admission);Check(!LeashTargetSelection.Choose(scene,ActivityKind.LanePresence).HasTarget,"ordinary high danger can outweigh finishing bonus");
scene.Threat=Estimate.From(0,SourceId.Admission);scene.TargetWeights=scene.TargetWeights with {Hero=100};scene.SetTargets([target,target with {Handle=125,Class=LeashTargetClass.Hero}]);Check(LeashTargetSelection.Choose(scene,ActivityKind.LanePresence).Target.Handle==125,"better competing activity target can still win");
Check(!LeashTargetSelection.Choose(scene,ActivityKind.RetreatHeal).HasTarget,"retreat remains non-targeting");
scene.TargetWeights=scene.TargetWeights with {Minion=10};scene.SetTargets([target with {InPrimaryRange=false}]);var outside=LeashTargetSelection.Choose(scene,ActivityKind.LanePresence);Check(outside.HasTarget&&outside.LastHitReadyValue.TryValue(out float zero)&&zero==0,"out-of-range remains eligible under original scorer, only finishing term is zero");
scene.TargetWeights=scene.TargetWeights with {LastHit=0};Check(Value(scene,target)==0,"zero existing LastHit weight disables added value");
scene.TargetWeights=scene.TargetWeights with {LastHit=1.3f};float previous=float.PositiveInfinity;
for(int hp=1;hp<=40;hp++){float current=Value(scene,target with {Health=Hp(hp)});Check(current<=previous&&current>=0&&current<=1.3f,"finite bounded monotonic HP response");previous=current;}
foreach(var weapon in new[]{default(Estimate),Estimate.From(0,SourceId.OwnNative),Estimate.From(-1,SourceId.OwnNative),Estimate.From(float.NaN,SourceId.OwnNative)}){scene.WeaponDamage=weapon;Check(Value(scene,target)==0,"bad weapon input gives explicit neutral0");}
scene.WeaponDamage=Estimate.From(10,SourceId.DeveloperPrior,20,estimated:true);var uncertain=LastHitReadiness.Value(scene,in target);Check(uncertain.Status==EstimateStatus.Estimated&&uncertain.Spread>=1.3f,"uncertainty spanning zero shot damage is disclosed, not lethal certainty");
Console.WriteLine($"PASS {checks} last-hit readiness/ranking/adversarial checks; no native aim/shot/kill/income proof.");
