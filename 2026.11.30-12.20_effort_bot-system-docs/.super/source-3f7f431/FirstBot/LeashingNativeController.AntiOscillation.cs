using Bot.Contracts;
using Bot.Utility;
using DeadworksManaged.Api;
using MetaBot.Decision;
using MetaBot.Decision.Selection;
// Fix A (USER behaviour 1, run 88): shared-selector anti-oscillation. Additive score terms only;
// the reactive utility still decides. Default OFF; N5_ANTI_OSCILLATION=1 enables it.
internal static partial class LeashingNativeController
{
    internal static readonly bool AntiOscillationEnabled=Environment.GetEnvironmentVariable("N5_ANTI_OSCILLATION")=="1";
    private sealed class OscillationState
    {
        internal readonly OscillationGuard Guard=new();
        internal readonly ChoiceIdentity[] Ids=new ChoiceIdentity[32];
        internal readonly ChoiceIdentity[] Scored=new ChoiceIdentity[32];
        internal readonly OscillationAdjustment[] Adjustments=new OscillationAdjustment[32];
        internal readonly float[] SwitchCosts=new float[32]; // P2 N5_SWITCH_COST
        internal long Flips;
    }
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,OscillationState> OscillationStates=new();
    private static void RecordChoiceIdentity(Actor a,int index,ChoiceIdentity id)
    {if((AntiOscillationEnabled||KillPreferenceEnabled)&&(uint)index<32)OscillationStates.GetValue(a,_=>new()).Ids[index]=id;}
    // A3: the expected damage where this option's chosen stand puts the bot (falls back to the current position).
    private static Estimate OptionThreat(Actor a,in MetaBot.Decision.Positioning.PositionChoice point)
    {
        if(!AntiOscillationEnabled||!point.HasChoice||(uint)point.Id>=(uint)a.Positions.Length)return a.Scene.Threat;
        var fields=a.Positions[point.Id].Fields;
        float? chosen=DestinationThreat.Select(true,true,fields.UnknownThreats,fields.ExpectedDamage.TryValue(out float d)?d:null,null);
        return chosen is{} value?Estimate.From(value,SourceId.Assessment,estimated:true):a.Scene.Threat;
    }
    private static string ChoiceLabel(ChoiceIdentity id)=>((ActivityKind)id.Kind)+(id.Option<0?"":"/"+(PhaseOption)id.Option)+(id.Subject==0?"":"#"+id.Subject);
    // A2: only TRUE emergencies (hot-stove HP drop, Walker windup) bypass the terms; Escape gets hysteresis instead.
    private static float? OwnHealthFraction(Actor a)=>Estimate.Divide(a.Scene.Health,a.Scene.MaximumHealth).TryValue(out float hp)?hp:null;
    // n2 17:57: the narrowed hot-stove exemption is behind the real flag N5_TOWER_REENTRY (default OFF = b9515de behaviour).
    internal static readonly bool TowerReentryEnabled=Environment.GetEnvironmentVariable("N5_TOWER_REENTRY")=="1";
    private static bool OscillationExempt(Actor a,ChoiceIdentity id)=>(TowerReentryEnabled
            ?OscillationGuard.EmergencyExempt(a.HotView.Active,a.StructureWindupBonus>0,OwnHealthFraction(a),a.HotView.DamageFractionPerSecond)
            :a.HotView.Active||a.StructureWindupBonus>0)
        ||OscillationGuard.LowHealthRetreatExempt(id.Kind==(int)ActivityKind.RetreatHeal,OwnHealthFraction(a));
    private static bool EscapeChoice(ChoiceIdentity id)=>id.Kind==(int)ActivityKind.RetreatHeal||id.Option==(int)PhaseOption.Escape;
    // Before Select: commitment bonus for the held choice during its dwell, the switching cost
    // for phase options (legacy options already pay it), and the return penalty.
    private static void ApplyAntiOscillation(Actor a)
    {
        if(!AntiOscillationEnabled)return;
        var s=OscillationStates.GetValue(a,_=>new());double now=GlobalVars.CurTime;
        for(int i=0;i<a.PhaseOptionCount&&i<32;i++)
        {
            s.Adjustments[i]=default;
            var score=a.Options[i].Score;if(!score.TryValue(out float value))continue;
            var id=s.Ids[i];
            var adjustment=s.Guard.Adjust(a.Life,now,id,legacySwitchPaid:i<3,exempt:OscillationExempt(a,id),escape:EscapeChoice(id));
            // P2 rework (n2 06:49): between the two covered families the switch cost REPLACES the guard's return penalty
            // (never stacks); every other family keeps the guard unchanged.
            if(SwitchCostEnabled&&SwitchCovered(id)&&s.Guard.Current is{} held&&SwitchCovered(held)&&held!=id&&adjustment.ReturnPenalty>0)
                adjustment=adjustment with{Delta=adjustment.Delta+adjustment.ReturnPenalty,ReturnPenalty=0};
            s.Adjustments[i]=adjustment;
            if(adjustment.Delta!=0)a.Options[i]=a.Options[i] with{Score=Estimate.From(value+adjustment.Delta,SourceId.Utility,score.Spread,score.Age,estimated:true)};
        }
        if(SwitchCostEnabled)ApplySwitchCost(a,s);
    }
    // P2 N5_SWITCH_COST (reworked per n2 06:49): only between CatchOwnWave and Escape, a switch pays the incumbent value
    // it forfeits while going and coming back, INSTEAD of the guard's return penalty.
    internal static readonly bool SwitchCostEnabled=Environment.GetEnvironmentVariable("N5_SWITCH_COST")=="1";
    // P3 N5_FLIP_TERMS: at each flip, the per-option terms of the scored options (diagnostic only).
    internal static readonly bool FlipTermsEnabled=Environment.GetEnvironmentVariable("N5_FLIP_TERMS")=="1";
    // The two flip families P2 covers (run 113): the own wave (LanePresence / CatchOwnWave) and Escape (RetreatHeal / Escape).
    private static bool SwitchCovered(ChoiceIdentity id)=>id.Kind is (int)ActivityKind.LanePresence or (int)ActivityKind.RetreatHeal
        ||id.Option is (int)PhaseOption.CatchOwnWave or (int)PhaseOption.Escape;
    private static System.Numerics.Vector3? OptionDestination(Actor a,int i)
    {
        if(i==0)return a.Scene.LanePoint.Point.HasValue?a.Scene.LanePoint.Point.Value:null;
        if(i==1)return a.Scene.TowerPoint.Point.HasValue?a.Scene.TowerPoint.Point.Value:null;
        if(i==2)return a.Scene.RetreatPoint.Point.HasValue?a.Scene.RetreatPoint.Point.Value:null;
        var offer=SelectedPhaseOffer(a,a.Options[i].Key);
        return offer is{} o&&o.Plan.Point.Point.HasValue?o.Plan.Point.Point.Value:null;
    }
    private static void ApplySwitchCost(Actor a,OscillationState s)
    {
        Array.Clear(s.SwitchCosts);
        if(s.Guard.Current is not{} held||!a.Scene.Self.HasValue)return;
        int inc=-1;for(int i=0;i<a.PhaseOptionCount&&i<32;i++)if(s.Ids[i]==held){inc=i;break;}
        if(inc<0||!a.Options[inc].Score.TryValue(out float vInc)||OptionDestination(a,inc) is not{} incStand)return;
        var self=a.Scene.Self.Value;
        for(int i=0;i<a.PhaseOptionCount&&i<32;i++)
        {
            s.SwitchCosts[i]=0;
            if(i==inc||!SwitchCovered(held)||!SwitchCovered(s.Ids[i])||OscillationExempt(a,s.Ids[i])||!a.Options[i].Score.TryValue(out float v)||OptionDestination(a,i) is not{} dest)continue;
            float cost=Bot.Utility.SwitchCost.Cost(vInc,Bot.Utility.SwitchCost.Seconds(System.Numerics.Vector3.Distance(self,dest)),Bot.Utility.SwitchCost.Seconds(System.Numerics.Vector3.Distance(dest,incStand)));
            if(cost<=0)continue;
            s.SwitchCosts[i]=cost;var score=a.Options[i].Score;
            a.Options[i]=a.Options[i] with{Score=Estimate.From(v-cost,SourceId.Utility,score.Spread,score.Age,estimated:true)};
        }
    }
    // After Select: record the actual winner, feed it back to an active camp trip, and emit
    // one diagnostic per change of mind (the flip USER counts).
    private static void ObserveAntiOscillation(Actor a,SelectionResult selected)
    {
        if(!AntiOscillationEnabled)return;
        var s=OscillationStates.GetValue(a,_=>new());double now=GlobalVars.CurTime;
        int n=0,won=-1;
        for(int i=0;i<a.PhaseOptionCount&&i<32;i++)
        {
            if(a.Options[i].Score.TryValue(out _))s.Scored[n++]=s.Ids[i];
            if(won<0&&a.Options[i].Key==selected.Key)won=i;
        }
        var winner=won>=0?s.Ids[won]:new((int)selected.Key.Kind,-1,0);
        var flip=s.Guard.Observe(a.Life,now,winner,s.Scored.AsSpan(0,n));
        ObserveCampSelection(a,winner);
        if(flip is not{} f)return;
        s.Flips++;
        if(FlipTermsEnabled)
            EvidenceJournalWorker.EnqueueDiagnostic("N5_FLIP_TERMS",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,from=ChoiceLabel(f.From),to=ChoiceLabel(f.To),
                hp=OwnHealthFraction(a),options=Enumerable.Range(0,Math.Min(a.PhaseOptionCount,32)).Where(i=>a.Options[i].Score.TryValue(out _)).Select(i=>new{
                    label=ChoiceLabel(s.Ids[i]),score=a.Options[i].Score.TryValue(out float sc)?sc:(float?)null,switchCost=SwitchCostEnabled?s.SwitchCosts[i]:(float?)null,
                    guardDelta=s.Adjustments[i].Delta,terms=a.ActivityTerms.AsSpan(i*ActivityTraceTermCount,ActivityTraceTermCount).ToArray()}).ToArray(),
                termIndex="legacy terms per ActivityTraceTermCount slot (0 position, 2 trade, 6 lane danger, 7 escape credit, ...); phase options: slot 0 = plan score",
                scope="per-option terms at a change of mind; diagnostic only"});
        var winnerAdjustment=won>=0?s.Adjustments[won]:default;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_DECISION_FLIP",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,tick=GlobalVars.TickCount,decision=a.Decision+1,
            from=ChoiceLabel(f.From),to=ChoiceLabel(f.To),heldSeconds=f.HeldSeconds,fromAbandonments=f.FromAbandonments,toAbandonmentsBefore=f.ToAbandonments,
            winnerScore=selected.Score,winnerDelta=winnerAdjustment.Delta,winnerReturnPenalty=winnerAdjustment.ReturnPenalty,winnerLifted=winnerAdjustment.Lifted,
            emergency=a.HotView.Active||a.StructureWindupBonus>0,flips=s.Flips,profile=s.Guard.Profile,
            scope="change of selected stable identity (kind/option/subject) after anti-oscillation terms; selection intent, not movement or execution proof"});
    }
    private static void ObserveCampSelection(Actor a,ChoiceIdentity winner)
    {
        if(!CampTrips.TryGetValue(a,out var memory)||memory.Life!=a.Life)return;
        var trip=memory.State;
        if(trip.Phase is not(CampTripPhase.Approaching or CampTripPhase.Farming))return;
        if(winner.Kind==(int)ActivityKind.FarmCamp&&winner.Subject==trip.ActiveCamp+1)return; // OnSelected refreshes the trip
        var before=trip.Phase;int camp=trip.ActiveCamp;bool committed=CampCommitted(a)||CampApproachCommitEnabled&&before==CampTripPhase.Approaching&&memory.ApproachCommitted;
        trip.NotSelected(a.UtilityGoals.Actor,GlobalVars.CurTime,committed?2*CampTripState.LostSelectionGraceSeconds:CampTripState.LostSelectionGraceSeconds);
        if(trip.Phase==CampTripPhase.Returning)EmitCampTripEnd(a,memory,camp,before,"SelectorAbandonedReturn",committed,null,null,null,ChoiceLabel(winner));
    }
}
