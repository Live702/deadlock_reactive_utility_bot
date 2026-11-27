using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Fixtures;
using MetaBot.Decision.Selection;
using MetaBot.Model;
namespace Bot.Replay.Production;
public sealed record ImportedBoundary(string Verdict,uint Actor,uint Life,int Tick,string Phase,string[] MissingInputs,ReplayRow? Replayed,string? Difference);
public sealed class BoundaryImporter
{
    private enum WeaponBind {AlreadyBound,Bound,AbilityComponentUnavailable,PrimaryUnavailable,PrimaryInvalid,PrimarySchemaMismatch,VDataUnavailable,MapEntryMissing}
    private readonly Dictionary<(uint Actor,uint Life,string Id),JsonElement> profiles=[];
    public void ReadProfiles(string path)
    {
        foreach(string line in File.ReadLines(path))
        {
            if(string.IsNullOrWhiteSpace(line))continue;
            using var doc=JsonDocument.Parse(line);var p=doc.RootElement;
            if(p.GetProperty("schema").GetString()!="utility-boundary-profile-v1")throw new InvalidDataException("Boundary profile schema");
            string raw=p.GetProperty("profileRawUtf8").GetString()!;
            string hash=Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));
            if(hash!=p.GetProperty("profileSHA256").GetString()||hash!=p.GetProperty("profileId").GetString())throw new InvalidDataException("Boundary raw UTF8 profile hash/id");
            using var parsed=JsonDocument.Parse(raw);
            if(TapeJson.Write(parsed.RootElement)!=TapeJson.Write(p.GetProperty("profile")))throw new InvalidDataException("Boundary profile/raw disagreement");
            var key=(p.GetProperty("actor").GetUInt32(),p.GetProperty("life").GetUInt32(),hash);
            if(!profiles.TryAdd(key,parsed.RootElement.Clone()))throw new InvalidDataException("Duplicate profile actor/life/id");
        }
    }
    private static JsonElement Get(JsonElement value,string name)
    {
        var fields=Checkpoint.Fields(value);
        if(fields.ValueKind!=JsonValueKind.Object||!fields.TryGetProperty(name,out var result))throw new MissingAnswer(name);
        return result;
    }
    private static T Value<T>(JsonElement value,string name)=>Checkpoint.Read<T>(Get(value,name));
    private static JsonElement StableTap(JsonElement packet,string name,bool required=true)
    {
        int count=Value<int>(packet.GetProperty("inputs"),"utilityTapCount");
        if(count<0||count>packet.GetProperty("taps").GetArrayLength())throw new MissingAnswer("invalid utility tap prefix count");
        var taps=packet.GetProperty("taps").EnumerateArray().Take(count).Where(t=>t.GetProperty("name").GetString()==name).Select(t=>t.GetProperty("value")).ToArray();
        if(taps.Length==0){if(required)throw new MissingAnswer("utility getter tap "+name);return default;}
        string first=TapeJson.Write(taps[0]);
        if(taps.Skip(1).Any(t=>TapeJson.Write(t)!=first))throw new MissingAnswer("unstable phase-prefix getter "+name);
        return taps[0];
    }
    private static EntityValue[] ReadProducerInventory(JsonElement packet,bool isPlan)
    {
        if(!isPlan)return []; // Tick handle resolution is validated separately; never filled from admitted facts.
        int count=Value<int>(packet.GetProperty("inputs"),"utilityTapCount");
        if(count<0||count>packet.GetProperty("taps").GetArrayLength())throw new MissingAnswer("invalid utility tap prefix count");
        var taps=packet.GetProperty("taps").EnumerateArray().Take(count).ToArray();
        var inventory=taps.Where(t=>t.GetProperty("name").GetString()=="native-inventory").Select(t=>Checkpoint.Fields(t.GetProperty("value"))).ToArray();
        if(inventory.Length!=4)throw new MissingAnswer("ordered native inventory categories");
        int[] expected=[1,0,2,3];var result=new List<EntityValue>();
        for(int categoryIndex=0;categoryIndex<4;categoryIndex++)
        {
            int category=Value<int>(inventory[categoryIndex],"category");
            if(category!=expected[categoryIndex])throw new MissingAnswer("native inventory category/order");
            foreach(var reference in Get(inventory[categoryIndex],"references").EnumerateArray())
            {
                int id=reference.GetInt32();
                var values=new Dictionary<string,JsonElement>();
                foreach(var tap in taps.Where(t=>t.GetProperty("name").GetString()!.StartsWith("candidate.",StringComparison.Ordinal)))
                {
                    var value=Checkpoint.Fields(tap.GetProperty("value"));
                    if(Value<int>(value,"reference")!=id)continue;
                    string name=tap.GetProperty("name").GetString()!;var field=Get(value,"value");
                    if(values.TryGetValue(name,out var old)&&TapeJson.Write(old)!=TapeJson.Write(field))throw new MissingAnswer("unstable producer field "+name);
                    values[name]=field.Clone();
                }
                bool hasHandle=values.TryGetValue("candidate.EntityHandle",out var handle),hasTeam=values.TryGetValue("candidate.TeamNum",out var team),hasPosition=values.TryGetValue("candidate.Position",out var position),hasValid=values.TryGetValue("candidate.IsValid",out var valid);
                bool? structure=values.TryGetValue("candidate.is-structure",out var shape)?Checkpoint.Read<bool>(shape):null;
                string kind=structure==false?"opaque-non-structure":structure==true?"guardian":category==1?"Hero":category==0?"Trooper":category==2?"guardian":"walker";
                result.Add(new(hasHandle?Checkpoint.Read<uint>(handle):0,hasTeam?Checkpoint.Read<int>(team):0,
                    hasPosition?Checkpoint.Read<Vector3>(position):default,kind,hasValid&&Checkpoint.Read<bool>(valid),category,
                    hasHandle,hasTeam,hasPosition,hasValid,structure,id));
            }
        }
        return result.ToArray();
    }
    public ImportedBoundary Replay(JsonElement packet,string run)
    {
        uint actor=packet.GetProperty("actor").GetUInt32(),life=packet.GetProperty("life").GetUInt32();
        int tick=packet.GetProperty("tick").GetInt32();string phase=packet.GetProperty("phase").GetString()!;
        ImportedBoundary Missing(string why)=>new("UNCOVERED",actor,life,tick,phase,[why],null,null);
        L5ReadAudit.Begin(packet);
        try
        {
            if(L5Lifecycle.Enabled)L5Lifecycle.Enter(packet);
            if(packet.GetProperty("schema").GetString()!="utility-boundary-v1")throw new InvalidDataException("Boundary packet schema");
            if(!packet.GetProperty("complete").GetBoolean()||packet.GetProperty("missingInputs").GetArrayLength()!=0)return Missing("producer incomplete");
            var inputs=packet.GetProperty("inputs");
            if(packet.EnumerateObject().Any(p=>p.Name.Equals("ConstructedSnapOracle",StringComparison.OrdinalIgnoreCase))||
                Checkpoint.Fields(inputs).EnumerateObject().Any(p=>p.Name.Equals("ConstructedSnapOracle",StringComparison.OrdinalIgnoreCase)))
                return Missing("constructed SDK oracle forbidden in recorded packet");
            var clocks=Get(inputs,"clocks");
            if(Value<int>(clocks,"nativeTickCount")!=tick)throw new MissingAnswer("native tick/header mismatch");
            float time=Value<float>(clocks,"curTime"),dt=Value<float>(clocks,"frameTime");
            var reference=Get(inputs,"profileRef");string id=Value<string>(reference,"profileId");
            if(!profiles.TryGetValue((actor,life,id),out var profile))throw new MissingAnswer("profile reference");
            var state=Get(inputs,"preState");var planned=Get(inputs,"plannedState");
            bool isPlan=phase=="Plan.End",isApply=phase=="Apply.End";
            if(!isPlan&&!isApply){L5Lifecycle.Failed("command callback importer unsupported");return Missing("command-phase real-source provider not yet implemented");}
            var pawn=Checkpoint.Read<Vector3>(StableTap(packet,"pawn.Position",required:false).ValueKind==JsonValueKind.Undefined?StableTap(packet,"own-position"):StableTap(packet,"pawn.Position"));
            var eyeTap=StableTap(packet,"pawn.EyePosition",required:false);
            // A missing eye value cannot be filled from Self.Position+an assumed hull offset.
            bool eyeCaptured=eyeTap.ValueKind!=JsonValueKind.Undefined;
            var eye=eyeCaptured?Checkpoint.Read<Vector3>(eyeTap):default;
            int hp=Checkpoint.Read<int>(StableTap(packet,"pawn.Health")),maximum=Checkpoint.Read<int>(StableTap(packet,"pawn.GetMaxHealth()"));
            bool alive=Checkpoint.Read<bool>(StableTap(packet,"pawn.IsAlive"));
            bool pose=Checkpoint.Read<bool>(StableTap(packet,"own-scene-node"));
            var binding=Get(inputs,"ownWeaponBind");string bind=Value<string>(binding,"status");
            bool already=Value<bool>(binding,"weaponBoundBefore");
            if(!Enum.GetNames<WeaponBind>().Contains(bind))throw new MissingAnswer("first-bind unavailable native provider: "+bind);
            bool boundNow=bind=="Bound";
            float range=boundNow?Checkpoint.Read<float>(StableTap(packet,"w.m_flRange")):Value<float>(state,"Range");
            float bullet=boundNow?Checkpoint.Read<float>(StableTap(packet,"w.m_flBulletDamage")):Value<float>(state,"Bullet");
            float cycle=boundNow?Checkpoint.Read<float>(StableTap(packet,"w.m_flCycleTime")):0;
            var bulletsTap=StableTap(packet,"w.m_iBullets",required:false);int bullets=boundNow&&bulletsTap.ValueKind!=JsonValueKind.Undefined?Checkpoint.Read<int>(bulletsTap):0;
            var mapKeys=packet.GetProperty("taps").EnumerateArray().Take(Value<int>(inputs,"utilityTapCount")).Where(t=>t.GetProperty("name").GetString()=="own-map-key").Select(t=>t.GetProperty("value").GetString()!).ToArray();
            var policy=isPlan?Checkpoint.Read<PolicyFrame>(Get(inputs,"policyFrame")):new PolicyFrame(time,new(actor,Value<int>(state,"Team"),pawn,"Self"),[],"no Plan capture in this phase");
            PolicyFrame? aim=null;
            if(Checkpoint.Fields(inputs).TryGetProperty("admission:native-aim-utility-target",out var admitted))aim=Checkpoint.Read<PolicyFrame>(admitted);
            var geometry=Get(inputs,"laneGeometry");var lanePoints=Checkpoint.Read<Vector3[]>(Get(geometry,"_points"));
            var snaps=Get(inputs,"navSnaps").EnumerateArray().Select(s=>new SnapAnswer(Value<Vector3>(s,"query"),Value<float>(s,"maxDistance"),Value<int>(s,"hull"),Checkpoint.Read<Vector3?>(Get(s,"result")))).ToArray();
            // Raw producer inputs must be present; they are never synthesized from admitted facts.
            var inventory=ReadProducerInventory(packet,isPlan);
            var guardian=StableTap(packet,"runtime-guardian-range",required:false);
            float? guardianRange=guardian.ValueKind==JsonValueKind.Undefined?null:Checkpoint.Read<float?>(guardian);
            var frame=new ControllerFrame(ControllerFrame.Version,run,actor,life,tick,isPlan?0:1,packet.GetProperty("ordinal").GetInt32(),time,dt,true,true,[],id,
                Value<int>(state,"Team"),Value<int>(state,"Lane"),Value<LeashMovementExecutor>(state,"Executor"),Checkpoint.Read<PositionEstimate>(Get(state,"Home")),isPlan,isApply,
                new(actor,Value<int>(state,"Team"),pawn,eye,hp,maximum,alive,pose,range,bullet,cycle,bullets,bind,eyeCaptured,mapKeys),inventory,policy,aim,lanePoints,snaps,false,guardianRange,[]);
            frame=frame with{GuardianRangeCaptured=guardian.ValueKind!=JsonValueKind.Undefined};
            var readSession=new UtilityBoundaryCapture.Session("Plan.End");
            var previousSession=UtilityBoundaryCapture.Current;ReplayRow actual;
            try
            {
                UtilityBoundaryCapture.Current=readSession;
                actual=ProductionSubject.ExecuteRecorded(frame,profile,state,planned,Get(inputs,"route"));
            }
            finally{UtilityBoundaryCapture.Current=previousSession;}
            if(isPlan||isApply)
            {
                using var observed=JsonDocument.Parse(readSession.Finish(actor,life,0,tick,time).FormatOnWorker());
                var expectedReads=packet.GetProperty("taps").EnumerateArray().Take(Value<int>(inputs,"utilityTapCount")).ToArray();
                var actualReads=observed.RootElement.GetProperty("taps").EnumerateArray().ToArray();
                var expectedCanonical=ReadVocabulary.Canonical(expectedReads,clocks);var actualCanonical=ReadVocabulary.Canonical(actualReads,clocks);
                L5ReadAudit.Reads(JsonSerializer.SerializeToElement(expectedCanonical,TapeJson.Options),JsonSerializer.SerializeToElement(actualCanonical,TapeJson.Options),expectedReads,actualReads);
                if(TapeJson.Write(expectedCanonical)!=TapeJson.Write(actualCanonical)&&!(isPlan&&L5ReadAudit.RouteDuplicateOnly(expectedCanonical,actualCanonical)))
                {
                    int first=Enumerable.Range(0,Math.Min(expectedCanonical.Length,actualCanonical.Length)).FirstOrDefault(i=>TapeJson.Write(expectedCanonical[i])!=TapeJson.Write(actualCanonical[i]),Math.Min(expectedCanonical.Length,actualCanonical.Length));
                    if(isApply)L5Lifecycle.Failed("Apply callback read-set unsupported");
                    return new("DIVERGED",actor,life,tick,phase,[],actual,"BLOCKER utility read-set/order differs or has unconsumed taps at "+first+" expected="+(first<expectedCanonical.Length?expectedCanonical[first].GetRawText():"END")+" actual="+(first<actualCanonical.Length?actualCanonical[first].GetRawText():"END"));
                }
            }
            var expected=Checkpoint.Fields(Get(inputs,"output"));
            var command=Checkpoint.Read<LeashCommand>(Get(expected,"command"));
            if(TapeJson.Write(actual.Intent)!=TapeJson.Write((LeashCommand?)command))return new("DIVERGED",actor,life,tick,phase,[],actual,"Port.Command");
            if(isPlan)
            {
                var selected=Checkpoint.Read<SelectionResult>(Get(expected,"selected"));
                if(TapeJson.Write(actual.Selection)!=TapeJson.Write((SelectionResult?)selected))return new("DIVERGED",actor,life,tick,phase,[],actual,"selection");
                var options=Checkpoint.Read<ScoredOption[]>(Get(expected,"options"));
                if(TapeJson.Write(actual.Scores)!=TapeJson.Write(options))return new("DIVERGED",actor,life,tick,phase,[],actual,"activity options");
            }
            if(actual.Controller!.Value.GetProperty("Focus").GetUInt32()!=Value<uint>(expected,"Focus"))return new("DIVERGED",actor,life,tick,phase,[],actual,"Focus");
            return new("PASS",actor,life,tick,phase,[],actual,null);
        }
        catch(MissingAnswer error){L5Lifecycle.Failed(error.Message);return Missing(error.Message);}
        catch(ProductionExecutionException error)
        {L5Lifecycle.Failed(error.Message);return new("DIVERGED",actor,life,tick,phase,[],null,"production execution threw "+error.GetType().Name+": "+error.Message);}
        catch(Exception error) when(error is KeyNotFoundException or JsonException or InvalidOperationException or ArgumentException)
        {L5Lifecycle.Failed(error.Message);return Missing("unsupported/missing checkpoint shape: "+error.Message);}
        finally{L5ReadAudit.End();L5Lifecycle.Finish(packet,ProductionSubject.L5GoalState(actor));}
    }
}
