namespace Bot.Utility.ValveReplica;
// Valve's HasModifierState (n8 18:38, 0xe3cbc0): (m_bvEnabledStateMask OR m_bvEnabledPredictedStateMask)[s >> 5] bit (s & 31),
// two networked uint32[12] arrays on CModifierProperty. Deadworks' API wraps the ENABLED mask only, which missed state 89
// (UsingZipline) on every native ZIPLINING row of runs 150 / 152 (n1 / n2 18:39: apply to ALL modifier-state inputs).
public static class ValveModifierState
{
    public static bool Has(ReadOnlySpan<uint> enabled,ReadOnlySpan<uint> predicted,int state)
    {
        int w=state>>5;uint bit=1u<<(state&31);
        return w<enabled.Length&&w<predicted.Length&&((enabled[w]|predicted[w])&bit)!=0;
    }
}
