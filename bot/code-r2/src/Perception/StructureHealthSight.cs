namespace Bot.Perception;

// n2 22:40 ruling on n8 22:39 (N5_STRUCTURE_HP_SIGHT, default OFF). Enemy structure HP legitimacy:
// 1. SHRINE: always (native always-transmit state 4).
// 2. GUARDIAN / WALKER / PATRON / BASE GUARDIAN: only while currently SEEN by our team, or the LAST-SEEN value with
//    its age. Never a fresh unseen read.
// 3. The minimap health percent (m_vecFOWEntities) is NOT used until a receipt proves it (n4's dump); not here.
// Pure: the host passes what it legitimately admitted; this decides what HP a fact may carry and from when.
public enum StructureHealthRule : byte { NotGated, Always, SeenOrLastSeen }
public enum StructureHealthSource : byte { None, Live, Remembered, AlwaysTransmitted }
public readonly record struct StructureHealthSample(int? Health,int? Maximum,float? Fraction,float SeenAt)
{
    public bool HasValue=>Health is not null||Fraction is not null;
}
public readonly record struct StructureHealthAdmission(StructureHealthSource Source,StructureHealthSample Sample,float? Age);

public static class StructureHealthSight
{
    // n2 22:56: a last-seen structure HP older than this (disclosed prior) is Unknown for KillProjected, the dive decision
    // and the finisher. Valuation readers may still use older values with their age. seenAt null = this frame's evidence.
    public const float KillProjectionMaximumAgeSeconds=Bot.Contracts.StructureHealthAge.KillProjectionMaximumAgeSeconds;
    public static bool CountsForKill(float? seenAt,float now)
        =>seenAt is not{} at||float.IsFinite(at)&&float.IsFinite(now)&&now>=at&&now-at<=KillProjectionMaximumAgeSeconds;
    public static float? Age(float? seenAt,float now)=>seenAt is{} at&&float.IsFinite(at)&&float.IsFinite(now)&&now>=at?now-at:null;
    public static StructureHealthRule RuleFor(string? role)=>role switch
    {
        "shrine"=>StructureHealthRule.Always,
        "guardian" or "walker" or "patron" or "barrack"=>StructureHealthRule.SeenOrLastSeen,
        _=>StructureHealthRule.NotGated
    };

    // seenWithResources: this frame's admission already grants VisibleResources (own self-LOS of the structure).
    // live: the native values, used ONLY when they are legitimate (seen, or the always-transmitted shrine).
    public static StructureHealthAdmission Admit(StructureHealthMemory memory,int team,uint handle,string? role,bool seenWithResources,StructureHealthSample live,float now)
    {
        memory.Advance(now);
        switch(RuleFor(role))
        {
            case StructureHealthRule.Always:
                if(!live.HasValue)return new(StructureHealthSource.None,default,null);
                memory.Record(team,handle,live with{SeenAt=now});
                return new(StructureHealthSource.AlwaysTransmitted,live with{SeenAt=now},0);
            case StructureHealthRule.SeenOrLastSeen:
                if(seenWithResources&&live.HasValue){memory.Record(team,handle,live with{SeenAt=now});return new(StructureHealthSource.Live,live with{SeenAt=now},0);}
                if(memory.TryRecall(team,handle,now,out var last))return new(StructureHealthSource.Remembered,last,now-last.SeenAt);
                return new(StructureHealthSource.None,default,null);
            default:
                // Not gated by this ruling: the host leaves the existing admission unchanged.
                return new(StructureHealthSource.None,default,null);
        }
    }
}

// One memory per team: teammates share legitimate sight. A current time that goes backwards (new match) clears it.
public sealed class StructureHealthMemory
{
    readonly Dictionary<(int Team,uint Handle),StructureHealthSample> last=[];
    float latest=float.NegativeInfinity;
    public int Count=>last.Count;
    public void Record(int team,uint handle,StructureHealthSample sample)
    {
        if(handle==0||!float.IsFinite(sample.SeenAt)||!sample.HasValue)return;
        if(!last.TryGetValue((team,handle),out var old)||sample.SeenAt>=old.SeenAt)last[(team,handle)]=sample;
    }
    public bool TryRecall(int team,uint handle,float now,out StructureHealthSample sample)
    {
        return last.TryGetValue((team,handle),out sample)&&float.IsFinite(now)&&sample.SeenAt<=now;
    }
    public void Clear(){last.Clear();latest=float.NegativeInfinity;}
    // The host's current time: a clock that goes back by more than 1 s is a new match and clears the memory.
    public void Advance(float now){if(!float.IsFinite(now))return;if(now<latest-1){last.Clear();latest=now;}else latest=MathF.Max(latest,now);}
}
