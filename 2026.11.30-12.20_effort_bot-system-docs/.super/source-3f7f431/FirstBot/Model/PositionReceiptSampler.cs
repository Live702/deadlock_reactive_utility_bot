namespace MetaBot.Model;
// Diagnostic rate limit only; never gates scoring/control. One flat candidate row per32ticks
// per actor, cycling purposes so pressure/retreat are not starved by lane-first call order.
internal sealed class PositionReceiptSampler
{
    internal const int PeriodTicks=32,MaximumActors=128;
    private sealed class State {internal uint Life;internal int Tick,NextPurpose;internal long Skipped;}
    private readonly Dictionary<uint,State> states=new();
    private long attempts,emitted,omitted,resets;private bool summarized;
    internal bool ShouldEmit(uint actor,uint life,int tick,int purpose,out long skipped)
    {
        attempts++;skipped=0;
        if(!states.TryGetValue(actor,out var s))
        {
            if(states.Count>=MaximumActors){states.Clear();resets++;}
            states[actor]=s=new(){Life=life,Tick=tick-PeriodTicks,NextPurpose=purpose};
        }
        if(life!=s.Life){s.Life=life;s.NextPurpose=purpose;}
        if(tick<s.Tick){s.Tick=tick-PeriodTicks;s.NextPurpose=purpose;}
        if((long)tick-s.Tick<PeriodTicks||purpose!=s.NextPurpose){s.Skipped++;omitted++;return false;}
        skipped=s.Skipped;s.Skipped=0;s.Tick=tick;s.NextPurpose=(purpose+1)%3;emitted++;return true;
    }
    internal object? TakeSummary()
    {
        if(summarized||attempts==0)return null;summarized=true;
        return new{attempts,emitted,omitted,capacityResets=resets,periodTicks=PeriodTicks,maximumActors=MaximumActors,
            pending=states.Select(x=>new{actor=x.Key,life=x.Value.Life,lastTick=x.Value.Tick,nextPurpose=x.Value.NextPurpose,omitted=x.Value.Skipped}).ToArray(),
            scope="bounded2Hz per actor, purpose rotation, unsampled scores UNKNOWN; life changes preserve rate bound; clock reset restarts cadence"};
    }
}
