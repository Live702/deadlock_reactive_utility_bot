namespace MetaBot.Decision.Scheduling;
[Flags]
public enum DirtyReason : ushort { None=0, Scheduled=1, Admission=2, Damage=4, TargetChanged=8, Outcome=16, Viability=32 }
public readonly record struct WorkItem(uint Actor,DirtyReason Reasons,int RequestedTick,long Sequence);
// Bounded round-robin service. Coalescing preserves all reasons; interrupt storms cannot monopolize a tick.
public sealed class WorkScheduler(int capacity=64)
{
    private struct Slot {internal uint Actor;internal DirtyReason Reasons;internal int RequestedTick;internal long Sequence;}
    private readonly Slot[] slots=new Slot[capacity];
    private int count,cursor,lastRunTick=int.MinValue;private long sequence;
    public bool MarkDirty(uint actor,DirtyReason reasons,int tick)
    {
        if(actor==0||reasons==DirtyReason.None)return false;
        int i=0;for(;i<count;i++)if(slots[i].Actor==actor)break;
        if(i==count){if(count==slots.Length)return false;slots[count++].Actor=actor;}
        ref var slot=ref slots[i];
        if(slot.Reasons==DirtyReason.None){slot.RequestedTick=tick;slot.Sequence=++sequence;}
        slot.Reasons|=reasons;return true;
    }
    public bool TryRun(int tick,bool computeAvailable,out WorkItem item)
    {
        item=default;if(!computeAvailable||lastRunTick==tick||count==0)return false;
        for(int offset=0;offset<count;offset++)
        {
            int i=(cursor+offset)%count;ref var slot=ref slots[i];
            if(slot.Reasons==DirtyReason.None||slot.RequestedTick>tick)continue;
            item=new(slot.Actor,slot.Reasons,slot.RequestedTick,slot.Sequence);slot.Reasons=DirtyReason.None;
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
