namespace Bot.Utility;

// Option B (USER: left click plus the Restorative Locket only). When to cast our own Locket: it heals by its stored
// stacks (authored HealPerStack 16, MaxStacks 25), so cast when it matters and is worth it: at or below 1/8 HP with any
// stack (survive, USER priority 2), or at or below half HP with at least MinStacks stacks. Never on cooldown, never
// while stunned/silenced/items disabled, never twice inside RepressSeconds. Missing data casts nothing.
public static class LocketCastPolicy
{
    public const float SurviveFraction=1f/8,HealFraction=.5f,RepressSeconds=1;public const int MinStacks=5;
    public enum Reason : byte { None, Survive, Heal, Unknown, OnCooldown, Disabled, NoStacks, Recent }
    public static Reason Decide(float? health,float? maximum,int? stacks,bool? onCooldown,bool disabled,double sinceLastPress)
    {
        if(health is not{} hp||maximum is not{} max||!float.IsFinite(hp)||!float.IsFinite(max)||max<=0||hp<=0||onCooldown is not{} cd||stacks is not{} n)return Reason.Unknown;
        if(cd)return Reason.OnCooldown;if(disabled)return Reason.Disabled;
        if(double.IsFinite(sinceLastPress)&&sinceLastPress<RepressSeconds)return Reason.Recent;
        float f=hp/max;
        if(f<=SurviveFraction)return n>=1?Reason.Survive:Reason.NoStacks;
        if(f<=HealFraction)return n>=MinStacks?Reason.Heal:Reason.NoStacks;
        return Reason.None;
    }
    public static bool Cast(Reason r)=>r is Reason.Survive or Reason.Heal;
    // ActiveItem1..4 occupy ability slots 4..7 and press Item1..4 (bits 37..40).
    public static ulong ItemButton(int slot)=>slot is >=4 and <=7?1UL<<(37+slot-4):0;
}
