namespace Bot.Utility;
// N5_NATIVE_BRAIN_OBSERVE (n2 12:58 / 13:17 option (a)): an OBSERVE-ONLY row per bot of Valve's own brain state for the
// true-Valve reference (snapshot mode, leash off). Field names are the comparator's: schedule, task, enemy, actor, life,
// tick, team, lane. This sampler only decides WHEN to write: immediately on any schedule / task / enemy / life change,
// otherwise a heartbeat every HeartbeatTicks (64 ticks = about 1 s). It issues nothing.
public readonly record struct NativeBrainObserveKey(uint Life,string? Schedule,int? Task,uint? Enemy,string? Replica=null); // Replica: the shadow's schedule pair, so a replica change also emits
public sealed class NativeBrainObserveSampler(int heartbeatTicks=NativeBrainObserveSampler.HeartbeatTicks)
{
    public const int HeartbeatTicks=64;
    sealed class Slot{public NativeBrainObserveKey Last;public int Next;public long Coalesced;public bool Seen;public bool WasAlive;public uint Life;}
    readonly Dictionary<uint,Slot> slots=new();
    // Life counts respawns per handle (observe mode has no actor layer to supply one): +1 on each dead -> alive edge.
    public uint Life(uint actor,bool alive)
    {
        if(!slots.TryGetValue(actor,out var s))slots[actor]=s=new(){Life=alive?1u:0u,WasAlive=alive};
        else{if(alive&&!s.WasAlive)s.Life++;s.WasAlive=alive;}
        return s.Life;
    }
    public bool ShouldEmit(uint actor,int tick,in NativeBrainObserveKey key,out bool changed,out long coalesced)
    {
        if(!slots.TryGetValue(actor,out var s))slots[actor]=s=new();
        changed=!s.Seen||key!=s.Last;
        if(!changed&&tick<s.Next){s.Coalesced++;coalesced=0;return false;}
        coalesced=s.Coalesced;s.Coalesced=0;s.Last=key;s.Seen=true;s.Next=tick+heartbeatTicks;
        return true;
    }
}
