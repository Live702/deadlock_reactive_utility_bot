using Bot.Contracts;

namespace Bot.Utility;

public sealed record AbilityCastProfile(bool Enabled=false, int Slot=1, int PulseTicks=1, int RetryTicks=128);

// Minimal first policy: cast the configured slot on the current target when it is
// alive, in range and the slot is ready. Unknown facts refuse; a retry spacing stops
// re-pressing while the native cooldown readback lags behind the press.
public sealed class AbilityCastPolicy
{
    private readonly AbilityCastProfile p;
    private int lastIssued=int.MinValue;
    public AbilityCastPolicy(AbilityCastProfile profile)
    {
        if(profile.Slot is <1 or >4||profile.PulseTicks<0||profile.RetryTicks<1)throw new ArgumentException("Invalid ability cast profile");
        p=profile;
    }
    public AbilityIntent? Choose(AbilityCastObservation o)
    {
        if(!p.Enabled||o.Target==0||o.TargetAlive!=true||o.SlotReady!=true)return null;
        if(o.Distance is not float d||o.SlotRange is not float r||!float.IsFinite(d)||!float.IsFinite(r)||d<0||r<=0||d>r)return null;
        if(o.Tick<lastIssued)lastIssued=int.MinValue; // clock rewind or new map
        if(lastIssued!=int.MinValue&&(long)o.Tick-lastIssued<p.RetryTicks)return null;
        lastIssued=o.Tick;
        return new(p.Slot,o.Target,o.Tick,o.Tick+p.PulseTicks);
    }
    // Pass-through decision for Valve's own presses: approve every slot while our
    // utility permits combat, none otherwise (retreat, shopping, rune runs).
    public AbilityApproval Approve(int tick,bool combatPermitted)=>new(tick,p.Enabled&&combatPermitted?0b11110:0);
}
