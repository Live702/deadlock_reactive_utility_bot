using Bot.Contracts;

namespace Bot.Utility;

// Order: the first slot is levelled until maxed, then the rest in the fixed order.
// Default = Infernus: Afterburn (slot 3, the passive) first, then 1, 2, 4.
// TierCosts[i] = current6875 native AP cost of purchased tier i+1 (n8: 1,2,5).
public sealed record AbilityLevelUpProfile(bool Enabled=false, int[]? Order=null, int[]? TierCosts=null, int RetryTicks=128)
{
    public int[] EffectiveOrder=>Order??[3,1,2,4];
    public int[] EffectiveCosts=>TierCosts??[1,2,5];
}

public sealed class AbilityLevelUpPolicy
{
    // Purchased upgrade tiers from the native UpgradeBits field (bit0=trained; bits1..3 = tiers 1..3).
    public static int UpgradesFromBits(int bits)=>System.Numerics.BitOperations.PopCount((uint)(bits&0b1110));
    public const int MaximumUpgrades=3;
    private readonly AbilityLevelUpProfile p;private int lastIssued=int.MinValue;
    public AbilityLevelUpPolicy(AbilityLevelUpProfile profile)
    {
        var order=profile.EffectiveOrder;var costs=profile.EffectiveCosts;
        if(order.Length==0||order.Any(s=>s is <1 or >4)||order.Distinct().Count()!=order.Length||costs.Length==0||costs.Any(c=>c<=0)||profile.RetryTicks<1)
            throw new ArgumentException("Invalid level-up profile");
        p=profile;
    }
    public AbilityLevelUpIntent? Choose(AbilityLevelUpObservation o)
    {
        if(!p.Enabled||o.UnspentPoints is not int points||points<=0)return null;
        if(o.Tick<lastIssued)lastIssued=int.MinValue;
        if(lastIssued!=int.MinValue&&(long)o.Tick-lastIssued<p.RetryTicks)return null; // wait for native readback
        foreach(int slot in p.EffectiveOrder)
        {
            var s=o.Slots.FirstOrDefault(x=>x.Slot==slot);
            // Unknown facts for the slot due next stop the walk: never skip ahead on Unknown.
            if(s is null||s.Upgrades is not int have||s.MaximumUpgrades is not int max||have<0||max<0)return null;
            if(have>=max)continue;                       // maxed: next slot in the fixed order
            if(have>=p.EffectiveCosts.Length)return null; // no declared cost for this tier
            int cost=p.EffectiveCosts[have];
            if(points<cost)return null;                  // save up rather than skip the priority slot
            lastIssued=o.Tick;return new(slot,have,cost,o.Tick);
        }
        return null;
    }
}
