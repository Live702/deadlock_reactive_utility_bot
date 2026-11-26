namespace MetaBot.Decision.Parameters;
public enum ParamKind : byte { Stateless, Budget, Elapsed }
public enum ParamTiming : byte { FrozenAtEnter, Live }
public enum ParamUnit : byte { Scalar, WorldUnits, HealthDamage, Seconds }
public readonly record struct ParameterSpec(ushort Id,ParamKind Kind,ParamTiming Timing,ParamUnit Unit,float OverrunCostPerUnit);
public enum LeashParameterId : ushort { Standoff=1, StepForwardDepth=2, Aggression=3, DamageBudget=4 }
public static class LeashParameterSpecs
{
    public static ParameterSpec Standoff=>new((ushort)LeashParameterId.Standoff,ParamKind.Stateless,ParamTiming.Live,ParamUnit.WorldUnits,0);
    public static ParameterSpec StepForwardDepth=>new((ushort)LeashParameterId.StepForwardDepth,ParamKind.Stateless,ParamTiming.Live,ParamUnit.WorldUnits,0);
    public static ParameterSpec Aggression=>new((ushort)LeashParameterId.Aggression,ParamKind.Stateless,ParamTiming.Live,ParamUnit.Scalar,0);
    public static ParameterSpec DamageBudget(float overrunCostPerHealth)=>new((ushort)LeashParameterId.DamageBudget,ParamKind.Budget,ParamTiming.FrozenAtEnter,ParamUnit.HealthDamage,overrunCostPerHealth);
}
public readonly record struct ParameterInputs(Estimate Threat,Estimate Readiness,Estimate Value);
public interface IParameterModel
{
    ParameterSpec Spec {get;}
    Estimate Evaluate(in ParameterInputs inputs);
}
// One pure model serves both L3 option preview and L5 execution; preview consumes no state/events.
public readonly record struct LinearParameterModel(ParameterSpec Spec,float Bias,float ThreatWeight,float ReadinessWeight,float ValueWeight):IParameterModel
{
    public Estimate Evaluate(in ParameterInputs inputs)
    {
        float result=Bias,age=0,spread=0;bool estimated=false;
        if(!float.IsFinite(Bias))return default;
        bool Add(Estimate value,float weight)
        {
            if(!float.IsFinite(weight))return false;if(weight==0)return true;
            if(!value.TryValue(out float v))return false;
            result+=v*weight;spread+=value.Spread*MathF.Abs(weight);age=MathF.Max(age,value.Age);estimated|=value.Status==EstimateStatus.Estimated;return true;
        }
        return Add(inputs.Threat,ThreatWeight)&&Add(inputs.Readiness,ReadinessWeight)&&Add(inputs.Value,ValueWeight)
            ?Estimate.From(MathF.Max(0,result),SourceId.Assessment,spread,age,estimated:estimated):default;
    }
}
public readonly record struct ParameterSeed(ParameterSpec Spec,Estimate Value);
public readonly record struct ParameterReading(ParameterSpec Spec,Estimate Value,Estimate Spent,Estimate OverrunCost,float Elapsed,bool Exhausted,bool SuggestRethink,Estimate ConfirmedSpendLowerBound=default,bool SpendComplete=true,long AmbiguousReceiptAttempts=0);
public enum DamageAttribution : byte { Unattributed, Ambiguous, UniqueCompatible }
// ReceiptId deduplicates the applied-event stream. Epoch alone is NEVER an attribution witness.
public readonly record struct AppliedDamageReceipt(ulong ReceiptId,ulong BudgetEpoch,uint Victim,Estimate AppliedDamage,DamageAttribution Attribution);
public enum ReceiptStatus : byte { Accepted, Duplicate, WrongEpochOrVictim, Ambiguous, InvalidDamage, CapacityExhausted }
public sealed class ParameterState(int capacity=16,int receiptCapacity=2048)
{
    private struct Cell {internal ParameterSpec Spec;internal Estimate Value;internal float ValueAt;}
    private readonly Cell[] cells=new Cell[capacity];private readonly ulong[] receipts=new ulong[receiptCapacity];
    private int count,receiptCount;private ulong epoch;private uint actor;private float enteredAt,spent;private bool spentKnown=true;
    public ulong Epoch=>epoch;
    public long LostReceipts {get;private set;}
    public long AmbiguousReceiptAttempts {get;private set;}
    private static bool ValidDomain(Estimate value)=>!value.TryValue(out float v)||v>=0;
    public bool Enter(ulong budgetEpoch,uint owner,float now,ReadOnlySpan<ParameterSeed> seeds)
    {
        if(budgetEpoch==0||owner==0||!float.IsFinite(now)||seeds.Length>cells.Length)return false;
        for(int i=0;i<seeds.Length;i++)
        {
            var spec=seeds[i].Spec;if(!ValidDomain(seeds[i].Value))return false;
            if(!float.IsFinite(spec.OverrunCostPerUnit)||spec.OverrunCostPerUnit<0)return false;
            if(spec.Kind==ParamKind.Budget&&spec.Unit!=ParamUnit.HealthDamage||spec.Kind==ParamKind.Elapsed&&spec.Unit!=ParamUnit.Seconds)return false;
            for(int j=0;j<i;j++)if(seeds[j].Spec.Id==spec.Id)return false;
        }
        epoch=budgetEpoch;actor=owner;enteredAt=now;count=seeds.Length;receiptCount=0;spent=0;spentKnown=true;LostReceipts=0;AmbiguousReceiptAttempts=0;
        for(int i=0;i<count;i++)cells[i]=new(){Spec=seeds[i].Spec,Value=seeds[i].Value,ValueAt=now};
        return true;
    }
    public bool UpdateLive(ushort id,Estimate value,float now)
    {
        for(int i=0;i<count;i++)if(cells[i].Spec.Id==id)
        {
            if(cells[i].Spec.Timing!=ParamTiming.Live||!float.IsFinite(now)||now<cells[i].ValueAt)return false;
            if(!ValidDomain(value)){cells[i].Value=default;cells[i].ValueAt=now;return false;}
            cells[i].Value=value;cells[i].ValueAt=now;return true;
        }
        return false;
    }
    public ReceiptStatus Consume(in AppliedDamageReceipt receipt)
    {
        if(epoch==0||receipt.BudgetEpoch!=epoch||receipt.Victim!=actor)return ReceiptStatus.WrongEpochOrVictim;
        if(receipt.Attribution!=DamageAttribution.UniqueCompatible){spentKnown=false;AmbiguousReceiptAttempts++;return ReceiptStatus.Ambiguous;}
        if(receipt.ReceiptId==0||receipt.AppliedDamage.Status!=EstimateStatus.Known||!receipt.AppliedDamage.TryValue(out float damage)||damage<0)return ReceiptStatus.InvalidDamage;
        for(int i=0;i<receiptCount;i++)if(receipts[i]==receipt.ReceiptId)return ReceiptStatus.Duplicate;
        // Never evict old receipt IDs and risk double-spending. Capacity loss becomes unknown, not zero spend.
        if(receiptCount==receipts.Length){spentKnown=false;LostReceipts++;return ReceiptStatus.CapacityExhausted;}
        receipts[receiptCount++]=receipt.ReceiptId;spent+=damage;if(!float.IsFinite(spent))spentKnown=false;
        return ReceiptStatus.Accepted;
    }
    public bool TryRead(ushort id,float now,out ParameterReading reading)
    {
        reading=default;if(!float.IsFinite(now)||now<enteredAt)return false;
        for(int i=0;i<count;i++)if(cells[i].Spec.Id==id)
        {
            var cell=cells[i];if(now<cell.ValueAt)return false;
            var value=cell.Value.TryValue(out float limit)?Estimate.From(limit,cell.Value.Source,cell.Value.Spread,cell.Value.Age+now-cell.ValueAt,cell.Value.Precision,cell.Value.Status==EstimateStatus.Estimated):cell.Value;
            float elapsed=now-enteredAt;
            Estimate used=cell.Spec.Kind switch {ParamKind.Budget=>spentKnown?Estimate.From(spent,SourceId.Assessment):default,ParamKind.Elapsed=>Estimate.From(elapsed,SourceId.Assessment),_=>Estimate.From(0,SourceId.Assessment)};
            float consumed=0;bool known=value.TryValue(out float bound)&&used.TryValue(out consumed);float over=known?MathF.Max(0,consumed-bound):0;
            var cost=cell.Spec.Kind==ParamKind.Stateless?Estimate.From(0,SourceId.Assessment):known?Estimate.From(over*cell.Spec.OverrunCostPerUnit,SourceId.Assessment,value.Spread*cell.Spec.OverrunCostPerUnit,value.Age,estimated:value.Status==EstimateStatus.Estimated):default;
            reading=new(cell.Spec,value,used,cost,elapsed,cell.Spec.Kind!=ParamKind.Stateless&&known&&consumed>=bound,known&&over>0,Estimate.From(spent,SourceId.Assessment),spentKnown,AmbiguousReceiptAttempts);return true;
        }
        return false;
    }
}
