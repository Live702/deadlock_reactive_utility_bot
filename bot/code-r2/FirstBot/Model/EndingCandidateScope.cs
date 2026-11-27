using Bot.Contracts;

namespace MetaBot.Model;

// Apply the per-hero strategy unlock BEFORE native sensing spends its budget.
// Feature configuration alone never opens base or mid-boss candidates.
public static class EndingCandidateScope
{
    public static bool Open(bool contentEnabled,PhaseGateDecision? gate)
        =>contentEnabled&&gate is{Enabled:true,Phase:GamePhase.ENDING}
            &&gate.IsUnlocked(PhaseOption.BaseAssault);

    public static ReadOnlySpan<T> Select<T>(bool contentEnabled,PhaseGateDecision? gate,
        ReadOnlySpan<T> ordinary,ReadOnlySpan<T> expanded)
        =>Open(contentEnabled,gate)?expanded:ordinary;
}
