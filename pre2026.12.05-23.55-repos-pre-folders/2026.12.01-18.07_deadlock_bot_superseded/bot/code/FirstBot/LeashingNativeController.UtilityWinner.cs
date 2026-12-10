using Bot.Contracts;
using MetaBot.Decision.Selection;
using MetaBot.Model;
using DeadworksManaged.Api;
internal static partial class LeashingNativeController
{
    // One call immediately after Select returns, before either activation branch.
    // The worker receives scalar/string copies, never live buffers.
    private static void EmitUtilityWinner(Actor a,in SelectionResult selected)
    {
        var w=UtilityWinnerDiagnostic.Capture(selected,a.Options.AsSpan(0,a.PhaseOptionCount),a.WinnerLabels.AsSpan(0,a.PhaseOptionCount));
        bool? unlocked=PhaseGateEnabled?a.PhaseDecision?.IsUnlocked(PhaseOption.TakeDenySouls):null;
        bool? eligible=PhaseGateEnabled?a.PhaseDecision?.CanOffer(PhaseOption.TakeDenySouls):null;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_UTILITY_WINNER",new{schemaVersion=1,actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,
            tick=GlobalVars.TickCount,decision=a.Decision+1,stage="SelectorReturned",hasChoice=selected.HasChoice,
            family=w.Option is null?null:w.Label.Family.ToString(),option=w.Option,producer=w.Label.Producer,
            activity=selected.Key.Kind.ToString(),phaseOption=w.GateOption?.ToString(),roamingOptionKind=w.Label.Roaming?.ToString(),
            endingAction=w.Label.Ending?.ToString(),endingObjectiveKind=w.Label.Objective?.ToString(),
            target=selected.Key.Target,goal=selected.Key.Goal,score=w.Score,scoreKnown=selected.ScoreKnown,estimatedScore=selected.EstimatedScore,degraded=selected.Degraded,
            selectedCandidate=w.Candidate,offeredScore=w.OfferedScore,identityStatus=w.IdentityStatus,holdOnly=w.HoldOnly,fireRequested=w.FireRequested,
            takeDenySouls=new{unlocked,eligible,candidates=w.TakeDenySoulsCandidates,selected=w.TakeDenySoulsSelected,
                coverage=w.TakeDenySoulsCandidates==0?"NotRepresentedInThisSelector;SeparateSoulControllerOutcomeUnknown":"RegisteredUtilityCandidate;NotCollectionProof"},
            scope="final selector winner/intent only; no execution, hit, deny, pickup or win proof"});
    }
}
