using DeadworksManaged.Api;
using MetaBot.Decision;
using MetaBot.Decision.Selection;
using MetaBot.Decision.Activities;
using Bot.Contracts;
// N5_OPEN_SET_HOLD (n2-approved for run 118; default OFF). Run 116: 1,219 Escape runs, 344 of them A -> Escape -> A within
// 2 s; at entry Escape scored a median 9.9 BELOW the option it replaced, and 24% of Escape wins were at score <= 0. The
// incumbent was dropping out of the open set for a plan or two, and Escape won as the fallback.
//  1. Incumbent grace: the committed phase plan, not offered on this plan, is re-offered at its last offered score for
//     up to 0.5 s (citadel_bot_brain_stop_shooting_los_time, the grace already used for LOS and the tank fact).
//  2. Escape needs value: an Escape option (RetreatHeal or PhaseOption.Escape) scoring <= 0 is not selectable. A positive
//     Escape, which includes the low-HP heal value, is untouched.
// Safety exits disable both at once: hot-stove HP drop, structure windup, own HP <= 1/8 (USER priority 2).
internal static partial class LeashingNativeController
{
    internal static readonly bool OpenSetHoldEnabled=Environment.GetEnvironmentVariable("N5_OPEN_SET_HOLD")=="1";
    // n1/n9 08:37 (run 120: laning flips 4-7.7 per bot-minute, 25% just past the 0.5 s grace): the grace length is a
    // flag, default 0.5 s, about 2 s for run 121. The dead-plan guards stay in force: an executor refusal, a lost or
    // out-of-reach target, or a safety exit releases at once, and a graced commit never refreshes the timer.
    internal static readonly float OpenSetGraceSeconds=float.TryParse(Environment.GetEnvironmentVariable("N5_OPEN_SET_GRACE_SECONDS"),
        System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var g)&&float.IsFinite(g)&&g>0&&g<=5?g:.5f;
    // At the 0.5 s default the grace bridges a single plan (B12); a longer grace may bridge consecutive absent plans.
    private static bool ConsecutiveGraceAllowed(Actor a)=>OpenSetGraceSeconds>.5f||!a.LastPhaseGraced;
    // The held plan is still executable: its target (if any) is alive and admitted, and a camp plan's trip is still
    // Approaching/Farming (an ApproachTripBudgetReturn or any return means the executor refused).
    private static bool OpenSetPlanAlive(Actor a,PhaseActivityPlan p)
    {
        if(p.Focus!=0&&(!a.Admitted.ContainsKey(p.Focus)||CBaseEntity.FromHandle(p.Focus) is not{IsValid:true,IsAlive:true}))return false;
        if(p.Option is PhaseOption.SideCamp or PhaseOption.OtherSafeCamp&&!CampTripActive(a))return false;
        // A hero fight whose target is out of reach (beyond our own observer range) is not held.
        if(p.Kind is ActivityKind.FightHero or ActivityKind.Gank&&p.Focus!=0&&a.Admitted.TryGetValue(p.Focus,out var target)&&a.Scene.Self.HasValue&&
            System.Numerics.Vector3.Distance(target.Position,a.Scene.Self.Value)>TeamKnowledge.ObserverRange)return false;
        return true;
    }
    private static bool CampTripActive(Actor a)
        =>CampTrips.TryGetValue(a,out var trip)&&trip.Life==a.Life&&trip.State.Phase is Bot.Contracts.CampTripPhase.Approaching or Bot.Contracts.CampTripPhase.Farming;
    private static void ApplyOpenSetHold(Actor a)
    {
        if(!OpenSetHoldEnabled||!PhaseGateEnabled||a.PhaseDecision is null)return;
        float now=GlobalVars.CurTime;
        bool safety=a.HotView.Active||a.StructureWindupBonus>0||OwnHealthFraction(a) is float hp&&hp<=Bot.Utility.ChooserPriority.SurviveFraction;
        string? grace=null;
        if(a.LastPhaseOffer is{} last&&a.LastPhaseLife==a.Life&&a.Activity==last.Plan.Kind)
        {
            var p=last.Plan;var key=new OptionKey(p.Kind,p.Focus,(int)p.Option*1000+p.CandidateId);int present=-1;
            for(int i=3;i<a.PhaseOptionCount;i++)if(a.Options[i].Key==key&&a.Options[i].Score.HasValue){present=i;break;}
            if(present>=0){a.LastPhaseSeenAt=now;if(a.Options[present].Score.TryValue(out float cur))a.LastPhaseScore=cur;}
            // Hold the CHOICE, never a dead plan (run 118, n9 08:12: bots stuck 20%; SideCamp held while the camp trip refused,
            // FightWinnable held with the target out of reach). Grace bridges ONE plan only, never twice in a row, and never
            // when the plan's executor refuses or its target is gone.
            else if(!safety&&ConsecutiveGraceAllowed(a)&&now-a.LastPhaseSeenAt<=OpenSetGraceSeconds&&OpenSetPlanAlive(a,p)&&
                a.PhaseOptionCount<a.Options.Length&&a.PhaseOffers.TryAdd(a.PhaseDecision,p.Option,a.LastPhaseScore,last))
            {
                int i=a.PhaseOptionCount++;
                a.Options[i]=new(key,Estimate.From(a.LastPhaseScore,SourceId.Utility,estimated:true));
                a.WinnerLabels[i]=new(last.WinnerLabel,p.Option,p.Point.HoldOnly,p.Fire);
                RecordChoiceIdentity(a,i,new((int)p.Kind,(int)p.Option,p.StableSubject));
                a.ActivityTerms.AsSpan(i*ActivityTraceTermCount,ActivityTraceTermCount).Clear();a.ActivityTerms[i*ActivityTraceTermCount]=a.LastPhaseScore;
                a.ActivityApproximate[i]=0;a.OpenSetGraces++;grace=p.Option.ToString();
            }
        }
        a.LastPhaseGraced=grace!=null;
        int removed=0;
        if(!safety)for(int i=0;i<a.PhaseOptionCount;i++)
        {
            var o=a.Options[i];
            bool escape=o.Key.Kind==ActivityKind.RetreatHeal||i>=3&&o.Key.Goal/1000==(int)PhaseOption.Escape;
            // Only ENTERING Escape needs value > 0: the incumbent Escape is never removed by this rule (run 128 L4 flap).
            bool incumbent=escape&&(i<3?a.Activity==ActivityKind.RetreatHeal:a.LastPhaseOffer is{} lp&&lp.Plan.Option==PhaseOption.Escape&&a.Activity==lp.Plan.Kind);
            if(o.Score.TryValue(out float s)&&Bot.Utility.EscapeValueRule.RemoveZeroValueEscape(escape,s,incumbent,false))
            {a.Options[i]=o with{Score=default,Reason=UnscoredReason.MechanicallyUnavailable};removed++;}
        }
        a.EscapeZeroRemoved+=removed;
        if((grace!=null||removed>0)&&now>=a.NextOpenSetReceipt)
        {
            a.NextOpenSetReceipt=now+1;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_OPEN_SET_HOLD",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,grace,graceScore=grace!=null?a.LastPhaseScore:(float?)null,
                escapeZeroRemoved=removed,totalGraces=a.OpenSetGraces,graceSeconds=OpenSetGraceSeconds,absentFor=grace!=null?now-a.LastPhaseSeenAt:(float?)null,totalEscapeZero=a.EscapeZeroRemoved,activity=a.Activity.ToString(),
                scope="incumbent phase plan re-offered for <=0.5 s when absent; Escape at score <= 0 unselectable; safety exits disable both"});
        }
    }
}
