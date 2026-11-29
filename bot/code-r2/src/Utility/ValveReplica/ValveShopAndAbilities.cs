namespace Bot.Utility.ValveReplica;
// RVAs (6882, n8 spec 6/7): shop think 0x858a40 (siblings 0x859130, 0x877d20), item resolve 0xfad9f0, eligibility 0xc71da0, excluded 0x55d7a0, blocked 0x55d9f0, buy-now 0xc6f0f0/0x864e30/0xc626c0/0x8650c0; ability chooser 0x853a40, pending clear 0x7d8bb0.
// n8 spec 6 (2026.11.28-13.04_spec_valve-items-and-abilities-outline.md), re-implemented from its prose; no code copied.
// ITEMS: choice + log only. Buying is USER-gated, so nothing here sends a buy. ABILITIES: the chooser only picks a slot;
// the host casts through the EXISTING usercmd path (n2: no new e.Force). Per-ability can-cast / range / target-validity
// virtuals are Unknown and arrive as host inputs.
public enum ValveShopPath { RandomUpgrades, UpgradesInOrder, GuidedOrTakeover }
// Spec 6 as UPDATED 13:41 (CORE). Unknown helpers arrive as host booleans; null fails closed.
public readonly record struct ValveShopItem(string Name,int Tier,bool Disabled,bool Excluded /*0x55d7a0*/,bool Owned,bool Blocked /*0x55d9f0*/,bool Eligible /*0xc71da0(pawn,item,7)*/);
public readonly record struct ValveBuyNowFacts(bool? Field78IsOne,bool? C6f0f0,bool? Controller864e30,bool? C626c0,bool? Check8650c0);
public readonly record struct ValveShopChoice(string? Item,ValveShopPath Path,int Candidates,int MinimumTier,bool? BuyNow,string Reason);
public static class ValveShop
{
    // Per-bot stagger so bots do not shop on the same tick: (entity index mod 32) / 32 x 0.5 s.
    public static float Stagger(int entityIndex)=>(((entityIndex%32)+32)%32)/32f*.5f;
    // The think interval is a parameter (value Unknown); the gate field (+0x1370) arrives as a host boolean.
    public static bool ShouldThink(double now,double lastShop,float interval,int entityIndex,bool gate)
        =>gate&&now>=lastShop+interval+Stagger(entityIndex);
    // Minimum tier: inventory FULL (owned == capacity, capacity = 0xc6da40(pawn) + 8) -> min(lowest owned tier, 4) + 1;
    // otherwise 1.
    public const int MaxTierCap=4;
    public static int MinimumTier(IReadOnlyList<int> ownedTiers,int capacity)
        =>capacity>0&&ownedTiers.Count>=capacity&&ownedTiers.Count>0?Math.Min(ownedTiers.Min(),MaxTierCap)+1:1;
    // Filters in the 13:41 order: not disabled, not excluded, tier >= minimum, not owned, not blocked, eligible.
    public static List<ValveShopItem> Candidates(IEnumerable<ValveShopItem> items,int minimumTier)
    {
        var list=new List<ValveShopItem>();
        foreach(var i in items)
        {
            if(i.Disabled||i.Excluded||i.Tier<minimumTier||i.Owned||i.Blocked||!i.Eligible)continue;
            list.Add(i);
        }
        return list;
    }
    // Buy now if: +0x78 == 1, OR 0xc6f0f0(pawn, X), OR (0x864e30(controller) AND 0xc626c0(pawn, X) AND the 0x8650c0
    // check). Read as "in the shop or allowed anywhere, else only on a shop trip" (inference). Unknown parts fail closed.
    public static bool? BuyNow(in ValveBuyNowFacts f)
    {
        if(f.Field78IsOne==true||f.C6f0f0==true)return true;
        if(f.Controller864e30==true&&f.C626c0==true&&f.Check8650c0==true)return true;
        bool anyUnknown=f.Field78IsOne is null||f.C6f0f0 is null||f.Controller864e30 is null||f.C626c0 is null||f.Check8650c0 is null;
        return anyUnknown?null:false;
    }
    // The main think (0x858a40): a uniform random candidate, then the buy-now verdict. CHOICE + LOG ONLY: nothing buys
    // (USER-gated). The sibling paths (0x859130 / 0x877d20, read as in-order and guided) are not decoded: no choice.
    public static ValveShopChoice Choose(ValveShopPath path,IReadOnlyList<ValveShopItem> candidates,int minimumTier,Func<ValveShopItem,ValveBuyNowFacts> buyNowFacts,IValveRandom rng)
    {
        if(path!=ValveShopPath.RandomUpgrades)return new(null,path,candidates.Count,minimumTier,null,"PathNotDecoded");
        if(candidates.Count==0)return new(null,path,0,minimumTier,null,"NoCandidates");
        var x=candidates[rng.Int(0,candidates.Count-1)];var now=BuyNow(buyNowFacts(x));
        return new(x.Name,path,candidates.Count,minimumTier,now,now==true?"BuyNow(logged only)":now==false?"WaitForShopTrip":"BuyNowUnknown");
    }
    public static ValveShopPath PathFor(ValveDifficulty d)=>d.PurchaseRandomUpgrades?ValveShopPath.RandomUpgrades:d.PurchaseUpgradesInOrder?ValveShopPath.UpgradesInOrder:ValveShopPath.GuidedOrTakeover;
}
public readonly record struct ValveAbilityOption(int Slot,bool CanCast,bool InRange,bool TargetValid);
public readonly record struct ValveAbilityChoice(int? Slot,int Candidates,string Reason);
public sealed class ValveAbilityChooser(ValveReevaluateFlag? reevaluate=null)
{
    // Element 2: every pick raises the brain reevaluate flag, so the running schedule is interrupted and rule 9 runs USE_ABILITY.
    public ValveReevaluateFlag? Reevaluate=>reevaluate;
    public const int NoPending=0xffff;
    public int Pending {get;private set;}=NoPending;
    public double LastChoice {get;private set;}=double.NegativeInfinity;
    // Timer. Spec 7 (13:12, the fuller read): interval = use_ability_cooldown. Spec 6 (13:04) added the brain constant
    // +0xcb4 (0.5 s). CONFLICT pending n8; spec 7 is followed (extra 0). The boundary (>= vs >) is Unknown; >= here.
    public const float TimerExtraSeconds=0f;
    public static bool TimerReady(double now,double last,float cooldown)=>now-last>=cooldown+TimerExtraSeconds;
    public ValveAbilityChoice Think(double now,ValveDifficulty d,bool hasLiveEnemy,IReadOnlyList<ValveAbilityOption> abilities,IValveRandom rng)
    {
        if(Pending!=NoPending)return new(null,0,"AbilityPending");
        float cd=d.UseAbilityCooldown??ValveDifficulty.DefaultUseAbilityCooldown;
        if(!TimerReady(now,LastChoice,cd))return new(null,0,"Cooldown");
        if(!hasLiveEnemy)return new(null,0,"NoLiveEnemy");
        var c=abilities.Where(x=>x.CanCast&&x.InRange&&x.TargetValid).ToList(); // filter order Unknown; all three required
        LastChoice=now; // UNKNOWN whether an empty evaluation restarts the timer; read here as "the timer is the evaluation cadence"
        if(c.Count==0)return new(null,0,"NoCandidates");
        Pending=c[rng.Int(0,c.Count-1)].Slot;reevaluate?.Raise();
        return new(Pending,c.Count,"RandomCandidate");
    }
    // Spec 7: the same chooser over the data-driven rule. Candidates are the abilities whose verdict is Candidate.
    public ValveAbilityChoice ThinkKit(double now,ValveDifficulty d,bool hasLiveEnemy,in ValveAbilityContext x,IReadOnlyList<(ValveAbilityData Data,ValveAbilityState State)> kit,IValveRandom rng)
    {
        bool gate=ValveAbilityRule.EnemyGate(hasLiveEnemy,x.EnemyPassesPawnCheck);
        var ctx=x;
        var opts=kit.Select(k=>new ValveAbilityOption(k.Data.Slot,ValveAbilityRule.Evaluate(k.Data,k.State,ctx,d)==ValveAbilityVerdict.Candidate,true,true)).ToList();
        return Think(now,d,gate,opts,rng);
    }
    // SCHED_BOT_USE_ABILITY completes or fails: the pending word is reset (the small 0x7d8bb0 writer, read as a clear).
    public void Clear()=>Pending=NoPending;
}
