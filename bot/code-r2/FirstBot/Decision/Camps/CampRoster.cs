using System.Numerics;
using MetaBot.Decision;
namespace MetaBot.Decision.Camps;
public sealed record CampDefinition(int Id,string Key,Vector3 Anchor,Vector3[] Slots,string Subclass);
public readonly record struct CampObservation(uint Observer,uint Handle,int Tick,float Time,Vector3 Position,string Subclass,bool GunCompatible,bool? Alive,Estimate Health);
public readonly record struct CampMember(uint Handle,Vector3 Position,Estimate Health,bool Dead,int SeenTick,float SeenAt,float MatchResidual=0);
// One observer/life owns this memory. No wrappers, spawn origins, hidden roster or server scans.
public sealed class CampRoster
{
    private readonly CampDefinition definition;private readonly CampMember[] members;
    public CampRoster(CampDefinition definition)
    {if(definition.Slots.Length!=3||definition.Subclass is not("neutral_specimen_weak" or "neutral_drain_creature_weak"))throw new ArgumentException("Only reviewed3-member weak camps");this.definition=definition;members=new CampMember[3];}
    private uint observer,life;private int lastTick=-1;private float lastTime;
    public CampDefinition Definition=>definition;
    public ulong Epoch {get;private set;}
    public bool Complete {get;private set;}
    public bool StrictComplete {get;private set;}
    public bool WidenedWindowOnly=>Complete&&!StrictComplete;
    public long WidenedAdmissionCount {get;private set;}
    private int lastRecordedTick=-1;
    public bool RecordWidenedAdmission(int tick)
    {
        if(tick!=lastTick||tick==lastRecordedTick||!WidenedWindowOnly)return false;
        lastRecordedTick=tick;WidenedAdmissionCount++;return true;
    }
    public bool ObservedClear {get;private set;}
    public bool Ambiguous {get;private set;}
    public ReadOnlySpan<CampMember> Members=>members;
    public void Capture(uint actor,uint actorLife,int tick,float now,ReadOnlySpan<CampObservation> seen,SideCampProfile p)
    {
        if(actor==0||actorLife==0||tick<0||!float.IsFinite(now)){Complete=StrictComplete=false;ObservedClear=false;return;}
        if(observer!=actor||life!=actorLife||tick<lastTick||now<lastTime){Array.Clear(members);ObservedClear=false;Ambiguous=false;Epoch++;lastRecordedTick=-1;WidenedAdmissionCount=0;}
        observer=actor;life=actorLife;lastTick=tick;lastTime=now;Complete=StrictComplete=false;
        if(Ambiguous)return; // quarantine conflicting membership until a new observer/life; not a health preference
        // A witnessed dead->alive or live HP increase is a reset/regen ambiguity.
        // Rebind a new epoch only from all authored slots, never keep a dead subset.
        bool reset=false;
        foreach(ref readonly var e in seen)if(Current(e,actor,tick,now)&&e.Alive==true)
            foreach(var old in members)if(old.Handle==e.Handle&&(old.Dead||old.Health.TryValue(out float before)&&e.Health.TryValue(out float after)&&after>before+old.Health.Spread+e.Health.Spread+1))reset=true;
        // Even one newly observed live occupant at a previously dead slot
        // revokes old clear/death memory; never wait for a complete respawn.
        foreach(ref readonly var e in seen)if(Current(e,actor,tick,now)&&e.Alive==true&&e.Subclass==definition.Subclass)
            for(int i=0;i<3;i++)if(members[i].Dead&&Vector3.Distance(e.Position,definition.Slots[i])<=p.SlotTolerance)reset=true;
        if(reset){Array.Clear(members);Epoch++;ObservedClear=false;}
        // Rolling belief must not inherit an old live generation after a conflicting admission.
        foreach(ref readonly var e in seen)if(Current(e,actor,tick,now)&&e.Alive==true&&e.Subclass==definition.Subclass&&e.GunCompatible&&e.Health.HasValue)
            for(int i=0;i<members.Length;i++)if(members[i].Handle!=0&&members[i].Handle!=e.Handle&&!members[i].Dead&&Vector3.Distance(e.Position,definition.Slots[i])<=p.SlotTolerance)
            {Ambiguous=true;Complete=ObservedClear=false;return;}
        Span<CampMember> current=stackalloc CampMember[members.Length];members.CopyTo(current);
        Span<bool> visited=stackalloc bool[members.Length];visited.Clear();
        foreach(ref readonly var e in seen)
        {
            if(!Current(e,actor,tick,now)||e.Subclass!=definition.Subclass||!e.GunCompatible||e.Alive==null||!e.Health.HasValue)continue;
            int slot=-1;
            for(int i=0;i<members.Length;i++)if(members[i].Handle==e.Handle){slot=i;break;}
            if(slot<0)
            {
                int matches=0;
                for(int i=0;i<members.Length;i++)if(Vector3.Distance(e.Position,definition.Slots[i])<=p.SlotTolerance){slot=i;matches++;}
                if(matches!=1||members[slot].Handle!=0)continue;
            }
            if(visited[slot]){Complete=false;return;} // duplicate/ambiguous observation is not extra roster coverage
            for(int j=0;j<current.Length;j++)if(j!=slot&&current[j].Handle==e.Handle){Complete=false;return;}
            bool dead=e.Alive==false&&e.Health.TryValue(out float hp)&&hp==0;
            if(e.Alive==false&&!dead)continue;
            if(dead&&!members[slot].Dead&&(members[slot].Handle!=e.Handle||!members[slot].Health.TryValue(out float priorHp)||priorHp<=0||now-members[slot].SeenAt>p.MaxEvidenceAge))continue; // an old corpse is not a witnessed death in this epoch
            float residual=members[slot].Handle==e.Handle?members[slot].MatchResidual:Vector3.Distance(e.Position,definition.Slots[slot]);
            current[slot]=new(e.Handle,e.Position,e.Health,dead,tick,now,residual);visited[slot]=true;
        }
        current.CopyTo(members);Complete=StrictComplete=true;ObservedClear=true;
        foreach(var m in members)
        {
            float age=now-m.SeenAt;
            bool fresh=m.Handle!=0&&(m.Dead||float.IsFinite(age)&&age>=0&&age<=p.RosterMaxEvidenceAge);
            Complete&=fresh;StrictComplete&=m.Handle!=0&&(m.Dead||float.IsFinite(age)&&age>=0&&age<=p.MaxEvidenceAge);ObservedClear&=fresh&&m.Dead;
        }
    }
    public static bool CheckDisjoint(ReadOnlySpan<CampRoster> camps)
    {
        bool unique=true;
        for(int i=0;i<camps.Length;i++)for(int j=i+1;j<camps.Length;j++)
            foreach(var a in camps[i].members)foreach(var b in camps[j].members)
                if(a.Handle!=0&&a.Handle==b.Handle)
                {camps[i].Ambiguous=camps[j].Ambiguous=true;camps[i].Complete=camps[j].Complete=camps[i].StrictComplete=camps[j].StrictComplete=false;camps[i].ObservedClear=camps[j].ObservedClear=false;unique=false;}
        return unique;
    }
    public bool Remaining(float now,SideCampProfile p,out Estimate hp,out int alive)
    {
        hp=default;alive=0;if(!Complete||ObservedClear||!float.IsFinite(now))return false;
        float upper=0,age=0;
        foreach(var m in members)
        {
            if(m.Dead)continue;
            float elapsed=now-m.SeenAt;
            if(elapsed<0||elapsed>p.RosterMaxEvidenceAge||!CampSurvival.Upper(m.Health,out float value))return false;
            upper+=value+p.MemberRegenUpper*elapsed;age=MathF.Max(age,elapsed);alive++;
        }
        hp=Estimate.From(upper,SourceId.LastSeen,age:age,estimated:true);return hp.HasValue;
    }
    private static bool Current(CampObservation e,uint actor,int tick,float now)=>e.Observer==actor&&e.Handle!=0&&e.Tick==tick&&e.Time==now&&PositionEstimate.Finite(e.Position)&&MathF.Abs(e.Position.X)!=float.MaxValue&&MathF.Abs(e.Position.Y)!=float.MaxValue&&MathF.Abs(e.Position.Z)!=float.MaxValue;
}
