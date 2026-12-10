using Bot.Contracts;
namespace Bot.Utility;
public static class SustainedTradeGate
{
    // An absent/unknown assessment preserves existing behavior, per n2's run76 ruling.
    public static bool Allows(bool enabled,TowerTradeDecision? sameStructureAssessment)
        =>!enabled||sameStructureAssessment is null||sameStructureAssessment.Reason is not
            ("NegativeExchangeWithoutKill" or "DiveNeedsKillAndSafeExit" or "ExitHpBelowMinimum" or "NonPositiveTradeValue");
}
