namespace Bot.Utility;
// N5_NATIVE_BRAIN_OBSERVE (n2 12:58 / 13:17 option (a)): an OBSERVE-ONLY row per bot of Valve's own brain state for the
// true-Valve reference (snapshot mode, leash off). Field names are the comparator's: schedule, task, enemy, actor, life,
// tick, team, lane. This sampler only decides WHEN to write: immediately on any schedule / task / enemy / life change,
// otherwise a heartbeat every HeartbeatTicks (64 ticks = about 1 s). It issues nothing.
public readonly record struct NativeBrainObserveKey(uint Life,string? Schedule,int? Task,uint? Enemy);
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
    // Valve's RE-SELECTION instant (n2 13:38): the native schedule changed, or its task index reset to 0 (a re-pick of the
    // same schedule). The first observation counts; a respawn alone does not (n8 18:23). Limit: re-picking the same one-task schedule while it is
    // still on task 0 is invisible from outside (no index change).
    sealed class Native{public string? Schedule;public int? Task;public uint Life;public bool Seen;}
    readonly Dictionary<uint,Native> natives=new();
    public bool Reselected(uint actor,uint life,string? schedule,int? task)
    {
        if(!natives.TryGetValue(actor,out var n))natives[actor]=n=new();
        // n8 18:23: a RESPAWN does NOT re-select (the ladder runs only on completion / failure / interrupt). A new life alone is
        // therefore not an instant; the first observation still is.
        bool r=!n.Seen||schedule!=n.Schedule||task==0&&n.Task is>0;
        n.Seen=true;n.Life=life;n.Schedule=schedule;n.Task=task;
        return r&&schedule is not null;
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
