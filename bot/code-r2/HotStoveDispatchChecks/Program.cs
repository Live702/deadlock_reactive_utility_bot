using System.Numerics;
using System.Reflection;
using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.Decision.Positioning;
int count=0;void Check(bool value,string why){count++;if(!value)throw new Exception(why);}
// Test-only internal handle constructor: pinned source stores a uint, base ctor is empty.
// No Handle/IsValid/schema/game getter/native API is invoked by this fixture.
var ctor=typeof(CBaseEntity).GetConstructor(BindingFlags.Instance|BindingFlags.NonPublic,null,[typeof(uint)],null)??throw new Exception("pinned CBaseEntity handle ctor changed");
CBaseEntity Plain(uint h)=>(CBaseEntity)ctor.Invoke([h]);
uint owned=(7u<<14)|33;var plain=Plain(owned);var otherSerial=Plain((8u<<14)|33);var otherIndex=Plain((7u<<14)|34);
Check(plain.GetType()==typeof(CBaseEntity)&&plain is not CCitadelPlayerPawn,"actual API plain victim fails old CLR subclass test");
Check(OwnedDamageVictim.Matches(owned,plain),"actual plain wrapper matches owned full packed handle");
Check(!OwnedDamageVictim.Matches(owned,otherSerial),"same index with another generation is not our victim");
Check(!OwnedDamageVictim.Matches(owned,otherIndex),"different index is not our victim");
Check(!OwnedDamageVictim.Matches(owned,null)&&!OwnedDamageVictim.Matches(0,Plain(0))&&!OwnedDamageVictim.Matches(uint.MaxValue,Plain(uint.MaxValue)),"null/sentinel/zero cannot route an owned call");
using var profileJson=JsonDocument.Parse(File.ReadAllText("config/personas/leash-aggressive.json"));var profile=HotStoveProfile.Read(profileJson.RootElement.GetProperty("hotStove"));
Check(profile.WindowSeconds==.4f&&profile.TriggerFraction==.3f,"USER window/threshold unchanged");
var state=new HotStoveState(profile);int recordCalls=0;bool Record(CBaseEntity? victim,float applied,float maxHp){if(!OwnedDamageVictim.Matches(owned,victim))return false;recordCalls++;return state.Record(1,applied,maxHp,Vector3.Zero);}
Check(!Record(otherSerial,320,1477)&&recordCalls==0,"unowned same-index wrapper cannot call state producer");
Check(Record(plain,320,1477)&&recordCalls==1,"plain owned victim reaches real HotStoveState and triggers at320/(1477*.4)>.30");
var view=state.Read(1,1477);Check(view.Active&&view.DamageFractionPerSecond>.3f,"actual state records crossing, not only an identity match");
state.Clear();Check(!Record(plain,47,1265)&&recordCalls==2,"one retainedGuardian47/.4s/1265 case is below threshold but call still recorded");
Console.WriteLine(JsonSerializer.Serialize(new{scope="actual pinned API plain CBaseEntity constructed with uint-only managed ctor; only stored identity read; no entity system/native calls",checks=count,owned,recordCalls,crossingRate=320/(1477*.4),guardianRate=47/(1265*.4),sourceProfileUnchanged=true}));
Console.WriteLine($"PASS {count} plain-wrapper/full-generation dispatch and actual hot-stove state checks.");
