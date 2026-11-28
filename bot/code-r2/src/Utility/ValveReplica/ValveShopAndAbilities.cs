namespace Bot.Utility.ValveReplica;
// n8 spec 6 (2026.11.28-13.04_spec_valve-items-and-abilities-outline.md), re-implemented from its prose; no code copied.
// ITEMS: choice + log only. Buying is USER-gated, so nothing here sends a buy. ABILITIES: the chooser only picks a slot;
// the host casts through the EXISTING usercmd path (n2: no new e.Force). Per-ability can-cast / range / target-validity
// virtuals are Unknown and arrive as host inputs.
public enum ValveShopPath { RandomUpgrades, UpgradesInOrder, GuidedOrTakeover }
public readonly record struct ValveShopItem(string Name,int Tier,bool Disabled,bool OwnedOrBlocked,bool Eligible);
public readonly record struct ValveShopChoice(string? Item,ValveShopPath Path,int Candidates,string Reason);
public static class ValveShop
{
    // Per-bot stagger so bots do not shop on the same tick: (entity index mod 32) / 32 x 0.5 s.
    public static float Stagger(int entityIndex)=>(((entityIndex%32)+32)%32)/32f*.5f;
    // The think interval is a parameter (value Unknown); the gate field (+0x1370) arrives as a host boolean.
    public static bool ShouldThink(double now,double lastShop,float interval,int entityIndex,bool gate)
        =>gate&&now>=lastShop+interval+Stagger(entityIndex);
    // Candidate filter, in the described order: not disabled, not owned/blocked, tier >= minimum, not a duplicate, eligible.
    public static List<ValveShopItem> Candidates(IEnumerable<ValveShopItem> items,int minimumTier)
    {
        var list=new List<ValveShopItem>();
        foreach(var i in items)
        {
            if(i.Disabled||i.OwnedOrBlocked||i.Tier<minimumTier)continue;
            if(list.Any(x=>x.Name==i.Name))continue;
            if(!i.Eligible)continue;
            list.Add(i);
        }
        return list;
    }
    // purchase_random_upgrades: a uniform random candidate. The other two paths are not decoded: no choice (logged).
    public static ValveShopChoice Choose(ValveShopPath path,IReadOnlyList<ValveShopItem> candidates,IValveRandom rng)
    {
        if(candidates.Count==0)return new(null,path,0,"NoCandidates");
        if(path!=ValveShopPath.RandomUpgrades)return new(null,path,candidates.Count,"PathNotDecoded");
        return new(candidates[rng.Int(0,candidates.Count-1)].Name,path,candidates.Count,"RandomCandidate");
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
