using System.Numerics;
using System.Text.Json;
using MetaBot.Decision;
using MetaBot.Decision.Camps;
internal static class MemoryFixture
{
    internal static bool Replay(JsonElement row,SideCampProfile profile,CampDefinition definition,out CampRoster roster)
    {
        roster=new(definition);uint actor=row.GetProperty("actor").GetUInt32(),life=row.GetProperty("life").GetUInt32();
        var members=row.GetProperty("members").EnumerateArray().ToArray();
        foreach(var group in members.GroupBy(m=>m.GetProperty("SeenTick").GetInt32()).OrderBy(g=>g.Key))
        {
            float now=group.First().GetProperty("SeenAt").GetSingle();
            var seen=group.Select(m=>new CampObservation(actor,m.GetProperty("handle").GetUInt32(),group.Key,now,
                new Vector3(m.GetProperty("x").GetSingle(),m.GetProperty("y").GetSingle(),m.GetProperty("z").GetSingle()),definition.Subclass,true,
                !m.GetProperty("Dead").GetBoolean(),Estimate.From(m.GetProperty("health").GetSingle(),SourceId.Admission))).ToArray();
            roster.Capture(actor,life,group.Key,now,seen,profile);
        }
        return roster.Complete;
    }
    internal static void Run(Action<bool,string> check,SideCampProfile memory,CampDefinition definition)
    {
        var strict=memory with{RosterObservedSpanSeconds=0};
        check(memory.MaxEvidenceAge==.25f&&strict.RosterMaxEvidenceAge==.25f&&memory.RosterMaxEvidenceAge==1.5234375f,"memory is separate from strict.25s current observation/death bound");
        check((memory with{RosterObservedSpanSeconds=100}).RosterMaxEvidenceAge==2,"declared roster memory cap is bounded2s");
        foreach(var malformed in new[]{memory with{RosterMemoryCapSeconds=3},memory with{RosterMemoryMultiplier=0}})
        {
            bool refused=false;try{_=SideCampProfile.Read(JsonSerializer.SerializeToElement(malformed));}catch(InvalidDataException){refused=true;}
            check(refused,"out-of-cap or invalid multiplier calibration is rejected");
        }
        CampObservation O(int slot,int tick,float now,uint handle=0,bool alive=true,float hp=142,uint observer=10)=>new(observer,handle==0?(uint)(100+slot):handle,tick,now,definition.Slots[slot],definition.Subclass,true,alive,Estimate.From(hp,SourceId.Admission));
        var wide=new CampRoster(definition);var narrow=new CampRoster(definition);
        foreach(var pair in new[]{(Tick:0,Time:0f,Slots:new[]{1}),(Tick:65,Time:65/64f,Slots:new[]{0,2})})
        {
            var obs=pair.Slots.Select(slot=>O(slot,pair.Tick,pair.Time)).ToArray();
            wide.Capture(10,1,pair.Tick,pair.Time,obs,memory);narrow.Capture(10,1,pair.Tick,pair.Time,obs,strict);
        }
        check(wide.Complete&&wide.WidenedWindowOnly&&!wide.StrictComplete&&!narrow.Complete,"actual retained65tick span completes only optional memory");
        check(wide.Members[1].SeenAt==0&&wide.Members[1].SeenTick==0,"widened memory does NOT renew observation timestamps");
        check(wide.Remaining(65/64f,memory,out var hp,out int aliveCount)&&aliveCount==3&&hp.Source==SourceId.LastSeen&&hp.Age==65/64f&&hp.TryValue(out float health)&&MathF.Abs(health-(426+memory.MemberRegenUpper*65/64f))<.001f,"entire REAL elapsed age charges regeneration upper bound and remains LastSeen");
        check(wide.RecordWidenedAdmission(65)&&wide.WidenedAdmissionCount==1&&!wide.RecordWidenedAdmission(65)&&!wide.RecordWidenedAdmission(64),"count only validated widened capture once per actual capture tick");
        wide.Capture(10,1,66,66/64f,[],memory);check(wide.RecordWidenedAdmission(66)&&wide.WidenedAdmissionCount==2,"each subsequent widened-only admission remains disclosed");
        wide.Capture(10,1,98,98/64f,[],memory);check(!wide.Complete&&!wide.RecordWidenedAdmission(98)&&!wide.Remaining(98/64f,memory,out _,out _),"oldest live member expires at bounded memory, with no cache refresh");
        var denied=new CampRoster(definition);denied.Capture(10,1,1,0,[O(0,1,0),O(1,1,0),O(2,1,0,observer:11)],memory);check(!denied.Complete,"longer memory cannot create missing own-observer admission");
        var reused=new CampRoster(definition);reused.Capture(10,1,0,0,[O(0,0,0),O(1,0,0),O(2,0,0)],memory);reused.Capture(10,1,65,65/64f,[O(0,65,65/64f,handle:0x10064)],memory);check(reused.Ambiguous&&!reused.Complete&&!reused.RecordWidenedAdmission(65),"serial conflict quarantines widened memory too");
        reused.Capture(10,2,66,66/64f,[O(0,66,66/64f)],memory);check(!reused.Complete&&!reused.Ambiguous&&reused.WidenedAdmissionCount==0,"new own life resets all widened memory and admission counts");
        var staleDeath=new CampRoster(definition);staleDeath.Capture(10,1,0,0,[O(0,0,0),O(1,0,0),O(2,0,0)],memory);staleDeath.Capture(10,1,65,65/64f,[O(0,65,65/64f,alive:false,hp:0)],memory);check(!staleDeath.Members[0].Dead&&!staleDeath.ObservedClear,"1s old live witness does NOT become death permission under memory");
        var a=new CampRoster(definition);var b=new CampRoster(definition with{Id=2});
        foreach(var camp in new[]{a,b}){camp.Capture(10,1,0,0,[O(0,0,0)],memory);camp.Capture(10,1,65,65/64f,[O(1,65,65/64f),O(2,65,65/64f)],memory);}
        check(!CampRoster.CheckDisjoint([a,b])&&!a.Complete&&!a.StrictComplete&&!a.RecordWidenedAdmission(65),"cross-camp conflict invalidates memory before logging/counting admitted coverage");
        var cadence=new CampEvidenceCadence();var key=new CampEvidenceKey(1,100,101,102,0,true,false,"None",false,false);
        check(cadence.Emit(key,0,out _)&&cadence.Emit(key with{WidenedWindowOnly=true},.1f,out _),"strict-to-widened transition cannot hide behind1Hz coalescing");
    }
}
