using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Decision;
using MetaBot.Decision.Selection;
using Bot.Contracts;
// N5_SWITCH_COST_PRICED (n2 GO 10:47/10:48): every phase-plan CHALLENGER (an option that is not the incumbent plan)
// has its value diluted by the real switch time over its own commitment (Bot.Utility.SwitchCost). Commitment C = travel
// to its point at the roaming speed prior (>= 1 s); switch T = yaw turn from our current view to that point at the B
// motor's cap + one re-plan. Exempt: the safety exits (hot stove, windup, own HP <= 1/8), base peel (BaseDefense) and a
// confirm fight (kill-confirm chase or a hero at <= 1/4 HP). NOT exempt: lane defence and ordinary fights. The incumbent
// and legacy options are untouched.
internal static partial class LeashingNativeController
{
    internal static readonly bool SwitchCostPricedEnabled=Environment.GetEnvironmentVariable("N5_SWITCH_COST_PRICED")=="1";
    private static void ApplySwitchCostPriced(Actor a)
    {
        if(!SwitchCostPricedEnabled||!a.Runner.Running||!a.Scene.Self.HasValue||a.PhaseOptionCount<=3)return;
        if(a.HotView.Active||a.StructureWindupBonus>0||OwnHealthFraction(a) is not{} hp||hp<=Bot.Utility.ChooserPriority.SurviveFraction)return;
        if(CBaseEntity.FromHandle<CCitadelPlayerPawn>(a.Handle) is not{IsValid:true} pawn)return;
        OptionKey? incumbent=a.LastPhaseOffer is{} last&&a.LastPhaseLife==a.Life&&a.Activity==last.Plan.Kind
            ?new OptionKey(last.Plan.Kind,last.Plan.Focus,(int)last.Plan.Option*1000+last.Plan.CandidateId):null;
        var self=a.Scene.Self.Value;float yaw=pawn.EyeAngles.Y;int priced=0;float maxCut=0;
        for(int i=3;i<a.PhaseOptionCount;i++)
        {
            var o=a.Options[i];if(!o.Score.TryValue(out float v)||v<=0)continue;
            if(incumbent is{} inc&&o.Key==inc)continue;
            if(o.Key.Kind==ActivityKind.BaseDefense)continue;                                   // base peel (USER priority 1)
            if(o.Key.Kind is ActivityKind.FightHero or ActivityKind.Gank&&IsConfirmFight(a,o.Key))continue; // confirm
            if(SelectedPhaseOffer(a,o.Key) is not{} offer||!offer.Plan.Point.Point.HasValue)continue;
            var p=offer.Plan.Point.Point.Value;var d=new Vector2(p.X-self.X,p.Y-self.Y);
            float commit=d.Length()/RoamingSpeedPrior;
            float bearing=d.LengthSquared()>1?MathF.Atan2(d.Y,d.X)*180/MathF.PI:yaw;
            float turn=((bearing-yaw)%360+540)%360-180;
            float diluted=Bot.Utility.PricedSwitchCost.Diluted(v,commit,Bot.Utility.PricedSwitchCost.SwitchSeconds(turn));
            if(diluted<v){a.Options[i]=o with{Score=Estimate.From(diluted,SourceId.Utility,estimated:true)};priced++;maxCut=MathF.Max(maxCut,v-diluted);}
        }
        if(priced>0&&GlobalVars.CurTime>=a.SwitchCostReceiptAt){a.SwitchCostReceiptAt=GlobalVars.CurTime+1;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_SWITCH_COST_PRICED",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,priced,maxCut,incumbent=incumbent?.Goal,
                activity=a.Activity.ToString(),scope="challenger phase plans diluted by real switch seconds over their commitment; incumbent, peel, confirm and safety untouched"});}
    }
}
