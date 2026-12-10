using MetaBot.Model;
// P5 N5_ADMISSION_RECEIPT (n2 21:55; n6 21:54 (E)). Diagnostic only, default OFF: per ROAMING receipt, how many enemy heroes
// the plan frame admitted, and for each enemy hero the leash-plan capture considered, why it was or was not admitted.
internal static partial class LeashingNativeController
{
    private static object? HeroAdmissionReceipt(Actor a,ObservedEntity[] admittedEnemies)
    {
        if(!TeamKnowledge.AdmissionReceiptEnabled)return null;
        var samples=PolicyPerception.LeashPlanHeroAdmission.GetValueOrDefault(a.Handle);
        var admitted=admittedEnemies.Select(e=>e.Handle).ToHashSet();
        return new{admittedEnemyHeroes=admittedEnemies.Length,considered=samples?.Count??0,
            heroes=samples?.Select(x=>new{target=x.Target,admitted=admitted.Contains(x.Target),visible=x.Visible,distance=MathF.Round(x.Distance),
                reasons=x.Visible?"Visible":((TeamKnowledge.AdmissionReason)x.Reasons).ToString()}).ToArray(),
            scope="latest leash-plan capture of this actor; candidates are enemy heroes within 2,500 u (Plan's sensing scope); reasons are the failed self / ally checks (Range, Fov, Budget = TraceBudgetExhausted, NoLos, Stale); diagnostic only"};
    }
    private static void EmitTraceBudgetSummary()
    {
        if(!TeamKnowledge.AdmissionReceiptEnabled)return;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_TRACE_BUDGET_SUMMARY",TeamKnowledge.LeashPlanBudgetSummary());
    }
}
