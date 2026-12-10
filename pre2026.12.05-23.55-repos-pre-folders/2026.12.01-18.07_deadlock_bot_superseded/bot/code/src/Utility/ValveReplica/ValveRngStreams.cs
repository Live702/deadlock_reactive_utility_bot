namespace Bot.Utility.ValveReplica;
// n2 13:13: ONE IValveRandom PER BOT PER SUBSYSTEM, seeded from (match seed, bot, subsystem), so a change in one
// subsystem's draw count never shifts another's. Valve's shared global RNG cannot be matched draw-for-draw; comparisons
// against native runs are statistical (n9's bands).
public enum ValveSubsystem { Aim=1, Lane=2, Objectives=3, Abilities=4, Shop=5, Perturb=6 }
public sealed class ValveRngStreams(ulong matchSeed)
{
    private readonly Dictionary<(ulong Bot,ValveSubsystem Sub),IValveRandom> streams=new();
    public ulong MatchSeed=>matchSeed;
    public IValveRandom For(ulong bot,ValveSubsystem sub)
    {
        if(!streams.TryGetValue((bot,sub),out var r))streams[(bot,sub)]=r=new ValveRandom(Seed(matchSeed,bot,sub));
        return r;
    }
    // Stable across processes (no string.GetHashCode): SplitMix64 over the three inputs, folded to int.
    public static int Seed(ulong match,ulong bot,ValveSubsystem sub)
    {
        ulong x=Mix(Mix(Mix(match)^bot)^(ulong)sub);
        return unchecked((int)(x^(x>>32)));
    }
    private static ulong Mix(ulong z){unchecked{z+=0x9E3779B97F4A7C15UL;z=(z^(z>>30))*0xBF58476D1CE4E5B9UL;z=(z^(z>>27))*0x94D049BB133111EBUL;return z^(z>>31);}}
}
