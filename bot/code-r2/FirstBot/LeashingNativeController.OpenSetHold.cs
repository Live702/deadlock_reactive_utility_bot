using DeadworksManaged.Api;
using MetaBot.Decision;
using MetaBot.Decision.Selection;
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
    internal const float OpenSetGraceSeconds=.5f;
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
            else if(!safety&&now-a.LastPhaseSeenAt<=OpenSetGraceSeconds&&a.PhaseOptionCount<a.Options.Length&&a.PhaseOffers.TryAdd(a.PhaseDecision,p.Option,a.LastPhaseScore,last))
            {
                int i=a.PhaseOptionCount++;
                a.Options[i]=new(key,Estimate.From(a.LastPhaseScore,SourceId.Utility,estimated:true));
                a.WinnerLabels[i]=new(last.WinnerLabel,p.Option,p.Point.HoldOnly,p.Fire);
                RecordChoiceIdentity(a,i,new((int)p.Kind,(int)p.Option,p.StableSubject));
                a.ActivityTerms.AsSpan(i*ActivityTraceTermCount,ActivityTraceTermCount).Clear();a.ActivityTerms[i*ActivityTraceTermCount]=a.LastPhaseScore;
                a.ActivityApproximate[i]=0;a.OpenSetGraces++;grace=p.Option.ToString();
            }
        }
        int removed=0;
        if(!safety)for(int i=0;i<a.PhaseOptionCount;i++)
        {
            var o=a.Options[i];
            bool escape=o.Key.Kind==ActivityKind.RetreatHeal||i>=3&&o.Key.Goal/1000==(int)PhaseOption.Escape;
            if(escape&&o.Score.TryValue(out float s)&&s<=0){a.Options[i]=o with{Score=default,Reason=UnscoredReason.MechanicallyUnavailable};removed++;}
        }
        a.EscapeZeroRemoved+=removed;
        if((grace!=null||removed>0)&&now>=a.NextOpenSetReceipt)
        {
            a.NextOpenSetReceipt=now+1;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_OPEN_SET_HOLD",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,grace,graceScore=grace!=null?a.LastPhaseScore:(float?)null,
                escapeZeroRemoved=removed,totalGraces=a.OpenSetGraces,totalEscapeZero=a.EscapeZeroRemoved,activity=a.Activity.ToString(),
                scope="incumbent phase plan re-offered for <=0.5 s when absent; Escape at score <= 0 unselectable; safety exits disable both"});
        }
    }
}
