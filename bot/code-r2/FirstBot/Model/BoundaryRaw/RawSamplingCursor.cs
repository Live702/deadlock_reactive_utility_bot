namespace MetaBot.Model.BoundaryRaw;

internal readonly record struct RawPlanEntry(RawCheckpoint Checkpoint,bool Sampled);

// One cursor per actor; lifecycle identity is part of every query. A callback
// cannot borrow an older tick's checkpoint or an earlier Plan on this tick.
internal struct RawSamplingCursor
{
    private RawPlanOrdinal ordinal;
    private RawCheckpoint checkpoint;
    private bool sampled,returned;
    internal RawPlanEntry EnterPlan(uint actor,uint life,int tick,long captureSequence,int n,ulong seed)
    {
        ulong current=ordinal.Enter(actor,life);
        checkpoint=new(actor,life,current,captureSequence,tick);
        sampled=RawPlanSelector.Select(actor,life,current,n,seed);returned=false;
        return new(checkpoint,sampled);
    }
    internal void PlanReturned()=>returned=true;
    internal bool TryDeltaBase(uint actor,uint life,int tick,out RawCheckpoint value)
    {
        value=checkpoint;
        return sampled&&returned&&checkpoint.Actor==actor&&checkpoint.Life==life&&checkpoint.Tick==tick;
    }
}
