namespace MetaBot.Model;
// Diagnostic transport only. Never gates native calls, target selection or control.
internal sealed class NativeTargetReceiptSampler
{
    internal readonly record struct Signature(uint Life,uint? Chosen,uint? Before,uint? After,string Status);
    internal readonly record struct Pending(uint Actor,string Phase,uint Life,int LastEmittedTick,long Coalesced);
    internal readonly record struct Summary(long Attempts,long Emitted,long Coalesced,long CapacityResets,int PeriodTicks,int MaximumKeys,Pending[] PendingCounts);
    private readonly record struct State(Signature Signature,int Tick,long Skipped);
    internal const int PeriodTicks=64,MaximumKeys=128;
    private readonly Dictionary<(uint Actor,string Phase),State> states=new();
    private long attempts,emitted,coalesced,resets;private bool summaryTaken;
    internal bool ShouldEmit(uint actor,string phase,int tick,Signature signature,bool exceptional,out long skipped)
    {
        attempts++;var key=(actor,phase);
        bool found=states.TryGetValue(key,out var old);
        if(!found&&states.Count>=MaximumKeys){states.Clear();resets++;}
        bool send=!found||exceptional||signature!=old.Signature||tick<old.Tick||(long)tick-old.Tick>=PeriodTicks;
        if(send){skipped=found?old.Skipped:0;states[key]=new(signature,tick,0);emitted++;return true;}
        skipped=0;states[key]=old with {Skipped=old.Skipped+1};coalesced++;return false;
    }
    internal Summary? TakeSummary()
    {
        if(summaryTaken||attempts==0)return null;summaryTaken=true;
        var pending=states.Select(p=>new Pending(p.Key.Actor,p.Key.Phase,p.Value.Signature.Life,p.Value.Tick,p.Value.Skipped)).ToArray();
        return new(attempts,emitted,coalesced,resets,PeriodTicks,MaximumKeys,pending);
    }
}
