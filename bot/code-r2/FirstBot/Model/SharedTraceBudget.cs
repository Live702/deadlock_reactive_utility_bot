namespace MetaBot.Model;
public sealed record TraceShareStats(uint Actor,string Consumer,int Share,int UsedThisSlice,long NativeTraces,long CacheHits,long Capped,string ChargedTo="",long OwnershipConflicts=0);
public sealed class SharedTraceBudget
{
    public const int ActorLimit=96,GlobalLimit=96; // developer ceiling, tune only with allowed runtime cost evidence
    private static readonly string[] Consumers=["leash-firing","leash-plan","lane-command","soul-select","combat-select","front-farm-choice","rune-plan","combat-command","soul-command","engagement-score"];
    public static ReadOnlySpan<string> RegisteredConsumers=>Consumers;
    // Explicit self-only producer. Registration does not give it a ray quota.
    public static bool IsNoRayConsumer(string consumer)=>consumer=="phase-state";
    public static bool IsRegisteredConsumer(string consumer)=>Consumers.Contains(BudgetConsumer(consumer))||IsNoRayConsumer(consumer);
    public static void RequireRegisteredConsumer(string consumer)
    {if(!IsRegisteredConsumer(consumer))throw new InvalidOperationException("Unregistered PolicyPerception consumer: "+consumer);}
    // P1 N5_TRACE_BUDGET_FOLLOWS_PLAN (n2 21:55; n6 21:54). Plan runs one actor per tick, so every other actor's leash-plan
    // reservation is idle that tick. When the planning actor exhausts its own leash-plan quota, it takes the leash-plan
    // slots of actors that have not used theirs this slice. Only leash-plan slots move: every other consumer keeps its
    // reservation, the global cap stays GlobalLimit, and LOS/FOV/range rules are untouched (this is quota only).
    public bool FollowsPlan {get;init;}
    public long PooledSlots {get;private set;}public long PoolEvents {get;private set;}
    private bool _pooled;
    private float _slice=float.NaN;private int _serial;
    private uint[] Roster=[];
    private readonly Dictionary<uint,int> Allocation=new();
    private readonly Dictionary<(uint Actor,string Consumer),int> Quotas=new(),Used=new();
    private readonly Dictionary<uint,int> ActorUsed=new();
    private readonly Dictionary<uint,string> FiringOwner=new();
    private readonly Dictionary<(uint Actor,string Consumer),long> OwnerConflicts=new();
    private readonly Dictionary<(uint Actor,string Consumer),(long Traces,long Hits,long Caps)> Totals=new();
    private readonly Dictionary<(uint Observer,uint Target),VisibilityEvidence> Cache=new();
    public int GlobalUsed {get;private set;}
    public float SliceTime=>_slice;
    public IReadOnlyDictionary<uint,int> ActorAllocation=>Allocation;
    // Registered alias: AI-on target refresh replaces the mutually exclusive custom
    // firing producer. It spends the SAME existing firing allocation, not an eleventh
    // weighted consumer. Existing consumers' quotas and the96 global cap are unchanged.
    public static string BudgetConsumer(string consumer)=>consumer=="native-aim-utility-target"?"leash-firing":consumer;
    public static int Share(string consumer)=>BudgetConsumer(consumer) switch {
        "leash-firing"=>32,"leash-plan"=>48,"lane-command"=>48,"soul-select"=>32,"combat-select" or "front-farm-choice" or "rune-plan" or "engagement-score"=>24,
        "combat-command" or "soul-command"=>8,_=>0};
    public void BeginTick(float now,IEnumerable<uint> actors)
    {
        if(now==_slice) return; // roster frozen for the slice: no mid-tick reallocations or order-dependent borrowing
        Roster=actors.Distinct().Order().ToArray();Slice(now);
    }
    private void Slice(float now)
    {
        if(now==_slice) return;
        _slice=now;_serial++;GlobalUsed=0;_pooled=false;Used.Clear();ActorUsed.Clear();FiringOwner.Clear();Cache.Clear();Allocation.Clear();Quotas.Clear();
        if(Roster.Length==0) return;
        int basic=Math.Min(ActorLimit,GlobalLimit/Roster.Length),extra=GlobalLimit%Roster.Length;
        for(int i=0;i<Roster.Length;i++)
        {
            uint actor=Roster[(i+_serial)%Roster.Length];int quota=Math.Min(ActorLimit,basic+(i<extra?1:0));
            Allocation[actor]=quota;
            // First reserve one slot per consumer, rotating when actor quota cannot cover all known consumers.
            int remaining=quota;
            for(int j=0;j<Consumers.Length && remaining>0;j++,remaining--)
                Quotas[(actor,Consumers[(j+_serial)%Consumers.Length])]=1;
            // Weighted largest-remainder allocation spends exactly the remaining actor quota.
            int total=Consumers.Sum(Share);int distributable=remaining;
            foreach(string c in Consumers){int add=distributable*Share(c)/total;Quotas[(actor,c)]=Quotas.GetValueOrDefault((actor,c))+add;remaining-=add;}
            foreach(string c in Consumers.OrderByDescending(c=>distributable*Share(c)%total).ThenBy(c=>Array.IndexOf(Consumers,c)))
            {if(remaining<=0) break;Quotas[(actor,c)]++;remaining--;}
        }
    }
    public bool TryCached(uint actor,string consumer,uint observer,uint target,float now,out VisibilityEvidence result)
    {
        Slice(now);
        if(!Cache.TryGetValue((observer,target),out result!)) return false;
        var key=(actor,consumer);var t=Totals.GetValueOrDefault(key);Totals[key]=(t.Traces,t.Hits+1,t.Caps);return true;
    }
    public bool Spend(uint actor,string consumer,float now)
    {
        Slice(now);var key=(actor,consumer);var budgetKey=(actor,BudgetConsumer(consumer));var t=Totals.GetValueOrDefault(key);
        if(budgetKey.Item2=="leash-firing"&&FiringOwner.TryGetValue(actor,out var owner)&&owner!=consumer)
        {OwnerConflicts[key]=OwnerConflicts.GetValueOrDefault(key)+1;Totals[key]=(t.Traces,t.Hits,t.Caps+1);return false;}
        if(FollowsPlan&&!_pooled&&budgetKey.Item2=="leash-plan"&&Used.GetValueOrDefault(budgetKey)>=Quotas.GetValueOrDefault(budgetKey))PoolPlanSlots(actor);
        if(Used.GetValueOrDefault(budgetKey)>=Quotas.GetValueOrDefault(budgetKey) || ActorUsed.GetValueOrDefault(actor)>=Allocation.GetValueOrDefault(actor) || GlobalUsed>=GlobalLimit)
        {Totals[key]=(t.Traces,t.Hits,t.Caps+1);return false;}
        if(budgetKey.Item2=="leash-firing")FiringOwner[actor]=consumer;
        Used[budgetKey]=Used.GetValueOrDefault(budgetKey)+1;ActorUsed[actor]=ActorUsed.GetValueOrDefault(actor)+1;GlobalUsed++;
        Totals[key]=(t.Traces+1,t.Hits,t.Caps);return true;
    }
    private void PoolPlanSlots(uint planner)
    {
        _pooled=true;int moved=0;var to=(planner,"leash-plan");
        foreach(uint other in Roster)
        {
            if(other==planner)continue;var from=(other,"leash-plan");int q=Quotas.GetValueOrDefault(from);
            if(q<=0||Used.GetValueOrDefault(from)>0)continue;
            Quotas[from]=0;Allocation[other]=Allocation.GetValueOrDefault(other)-q;moved+=q;
        }
        if(moved==0)return;
        Quotas[to]=Quotas.GetValueOrDefault(to)+moved;Allocation[planner]=Math.Min(ActorLimit,Allocation.GetValueOrDefault(planner)+moved);
        PooledSlots+=moved;PoolEvents++;
    }
    public int QuotaFor(uint actor,string consumer)=>Quotas.GetValueOrDefault((actor,BudgetConsumer(consumer)));
    public int AllocationFor(uint actor)=>Allocation.GetValueOrDefault(actor);
    public void Store(uint observer,uint target,float now,VisibilityEvidence result)
    {Slice(now);Cache[(observer,target)]=result;}
    public IReadOnlyList<TraceShareStats> Statistics()=>Totals.Select(p=>new TraceShareStats(p.Key.Actor,p.Key.Consumer,
        Quotas.GetValueOrDefault((p.Key.Actor,BudgetConsumer(p.Key.Consumer))),Used.GetValueOrDefault((p.Key.Actor,BudgetConsumer(p.Key.Consumer))),p.Value.Traces,p.Value.Hits,p.Value.Caps,BudgetConsumer(p.Key.Consumer),OwnerConflicts.GetValueOrDefault(p.Key))).ToArray();
}
