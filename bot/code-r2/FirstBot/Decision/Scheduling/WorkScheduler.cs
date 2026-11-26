namespace MetaBot.Decision.Scheduling;
[Flags]
public enum DirtyReason : ushort { None=0, Scheduled=1, Admission=2, Damage=4, TargetChanged=8, Outcome=16, Viability=32 }
public readonly record struct WorkItem(uint Actor,DirtyReason Reasons,int RequestedTick,long Sequence,long RequestedUtcTicks=0,long RequestedStamp=0);
// Bounded round-robin service. Coalescing preserves all reasons; interrupt storms cannot monopolize a tick.
public enum WorkRejection : byte { None, InvalidActor, InvalidReason, Capacity }
public sealed class WorkScheduler(int capacity=64,bool trackWallTime=false)
{
    private struct Slot {internal uint Actor;internal DirtyReason Reasons;internal int RequestedTick;internal long Sequence,RequestedUtcTicks,RequestedStamp;}
    private readonly Slot[] slots=new Slot[capacity];
    private int count,cursor,lastRunTick=int.MinValue;private long sequence;
    public int Capacity=>slots.Length;
    public int Occupancy=>count;
    public WorkRejection LastRejection {get;private set;}
    public bool Reserve(uint actor)
    {
        LastRejection=WorkRejection.None;if(actor==0){LastRejection=WorkRejection.InvalidActor;return false;}
        for(int j=0;j<count;j++)if(slots[j].Actor==actor)return true;
        if(count==slots.Length){LastRejection=WorkRejection.Capacity;return false;}
        slots[count++].Actor=actor;return true;
    }
    public bool Pending(uint actor,out WorkItem item)
    {for(int i=0;i<count;i++)if(slots[i].Actor==actor&&slots[i].Reasons!=DirtyReason.None){var s=slots[i];item=new(s.Actor,s.Reasons,s.RequestedTick,s.Sequence,s.RequestedUtcTicks,s.RequestedStamp);return true;}item=default;return false;}
    public bool Peek(int tick,out WorkItem item)
    {for(int j=0;j<count;j++){var s=slots[(cursor+j)%count];if(s.Reasons!=DirtyReason.None&&s.RequestedTick<=tick){item=new(s.Actor,s.Reasons,s.RequestedTick,s.Sequence,s.RequestedUtcTicks,s.RequestedStamp);return true;}}item=default;return false;}
    public bool MarkDirty(uint actor,DirtyReason reasons,int tick)
    {
        LastRejection=WorkRejection.None;
        if(actor==0){LastRejection=WorkRejection.InvalidActor;return false;}
        if(reasons==DirtyReason.None){LastRejection=WorkRejection.InvalidReason;return false;}
        int i=0;for(;i<count;i++)if(slots[i].Actor==actor)break;
        if(i==count){if(count==slots.Length){LastRejection=WorkRejection.Capacity;return false;}slots[count++].Actor=actor;}
        ref var slot=ref slots[i];
        if(slot.Reasons==DirtyReason.None){slot.RequestedTick=tick;slot.Sequence=++sequence;if(trackWallTime){slot.RequestedUtcTicks=DateTime.UtcNow.Ticks;slot.RequestedStamp=System.Diagnostics.Stopwatch.GetTimestamp();}}
        slot.Reasons|=reasons;return true;
    }
    public bool TryRun(int tick,bool computeAvailable,out WorkItem item)
    {
        item=default;if(!computeAvailable||lastRunTick==tick||count==0)return false;
        for(int offset=0;offset<count;offset++)
        {
            int i=(cursor+offset)%count;ref var slot=ref slots[i];
            if(slot.Reasons==DirtyReason.None||slot.RequestedTick>tick)continue;
            item=new(slot.Actor,slot.Reasons,slot.RequestedTick,slot.Sequence,slot.RequestedUtcTicks,slot.RequestedStamp);slot.Reasons=DirtyReason.None;
            cursor=(i+1)%count;lastRunTick=tick;return true;
        }
        return false;
    }
    public void Remove(uint actor)
    {
        for(int i=0;i<count;i++)if(slots[i].Actor==actor)
        {for(int j=i;j<count-1;j++)slots[j]=slots[j+1];slots[--count]=default;cursor=count==0?0:cursor%count;return;}
    }
    public bool HasPending {get{for(int i=0;i<count;i++)if(slots[i].Reasons!=DirtyReason.None)return true;return false;}}
}
