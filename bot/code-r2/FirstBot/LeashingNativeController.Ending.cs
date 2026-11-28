using Bot.Contracts;
using Bot.Utility;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using System.Numerics;

internal static partial class LeashingNativeController
{
    private static readonly bool EndingContentEnabled=Environment.GetEnvironmentVariable("N5_ENDING_CONTENT")=="1";
    private static readonly int[] OrdinarySensingCategories=[NativeCandidateInventory.Hero,NativeCandidateInventory.Trooper,NativeCandidateInventory.Guardian,NativeCandidateInventory.Walker];
    private static readonly int[] BaseEndingSensingCategories=[..OrdinarySensingCategories,NativeCandidateInventory.Barrack,NativeCandidateInventory.Building,NativeCandidateInventory.Patron];
    private static readonly int[] MidBossEndingSensingCategories=[..BaseEndingSensingCategories,NativeCandidateInventory.MidBoss];
    private static int[] EndingSensingCategories=>MidBossOptionEnabled?MidBossEndingSensingCategories:BaseEndingSensingCategories;
    private sealed class EndingState
    {
        internal uint Life;
        internal int NextReceipt;internal int NextFinishReceipt;internal int NextMidUtilityReceipt;internal uint FinishSightCandidate;
        internal readonly Dictionary<uint,(int? Phase,int? State,bool? Damageable,bool? Pit,bool? Alive)> NativeStates=new();
        internal uint LastObjective;
        internal uint TunedSelectedTarget;internal bool TunedSelectedFire,TunedSelectedRetain;internal EndingObjectiveKind TunedSelectedKind;internal int NextTunedSelectedReceipt;
        internal readonly Dictionary<uint,(int Until,string Reason)> RouteRefusals=new();
        internal readonly Dictionary<uint,int> FinishSightBackoff=new();
    }

    static partial void CollectEndingPhaseCandidates(Actor a,PolicyFrame frame,PhaseGateDecision gate)
    {
        if(!EndingCandidateScope.Open(EndingContentEnabled,gate)||!a.Scene.Self.HasValue||!a.SelfPoseKnown||!gate.IsUnlocked(PhaseOption.BaseAssault)||a.PhaseObservation is not{} phase)return;
        var state=a.Ending;
        if(state.Life!=a.Life){state.Life=a.Life;state.RouteRefusals.Clear();state.NativeStates.Clear();state.FinishSightBackoff.Clear();state.NextReceipt=0;state.TunedSelectedTarget=0;state.NextTunedSelectedReceipt=0;state.NextFinishReceipt=0;}
        OfferPitDefence(a,frame,gate);
        var assault=BaseAssaultOrderEnabled||EndingWaveEscortEnabled?AssessBaseAssault(a,frame):default;
        OfferWaveEscort(a,frame,gate,assault);
        if(EndingTuningEnabled){CollectTunedEndingCandidates(a,frame,gate,state,assault);return;}
        var sit=new EndingSituation(phase.Envelope,true,a.Team,World(a.Scene.Self.Value),
            a.Scene.Health.TryValue(out float hp)?hp:float.NaN,
            a.Scene.MaximumHealth.TryValue(out float maximum)?maximum:float.NaN,a.Range,a.Dps,
            a.Scene.Threat.TryValue(out float danger)?danger:null,0);
        int allies=0;
        foreach(var seen in frame.AdmittedEntities)
            if(seen.Kind=="AlliedHero"&&seen.Team==a.Team&&seen.Alive==true&&Vector3.DistanceSquared(a.Scene.Self.Value,seen.Position)<=1200*1200)allies++;
        sit=sit with{NearbyAllies=allies};
        EndingCandidate bestBase=default,bestMid=default;
        int considered=0;
        foreach(var seen in frame.AdmittedEntities)
        {
            if(!seen.Fields.HasFlag(PolicyField.StructureIdentity)||seen.Kind!="Structure"&&seen.Kind!="NeutralUnit"||seen.Team==a.Team||seen.StructureRole is not("barrack" or "shrine" or "patron" or "mid-boss"))continue;
            if(state.RouteRefusals.TryGetValue(seen.Handle,out var refusal)&&GlobalVars.TickCount<refusal.Until)continue;
            var raw=seen.Fields.HasFlag(PolicyField.EndingObjective)?seen.EndingObjective:null;
            if(raw is not null)
            {
                var observed=(raw.Phase,raw.AliveState,raw.Damageable,raw.OwnPitEligible,seen.Alive);
                if(!state.NativeStates.TryGetValue(seen.Handle,out var previous)||previous!=observed)
                {
                    state.NativeStates[seen.Handle]=observed;
                    EvidenceJournalWorker.EnqueueDiagnostic("N5_ENDING_NATIVE_OBSERVATION",new{actor=a.Handle,life=a.Life,
                        tick=GlobalVars.TickCount,frame=frame.AuditId,target=seen.Handle,role=seen.StructureRole,
                        raw.Phase,raw.AliveState,raw.Damageable,raw.NotDamageableCause,raw.Transitioning,raw.OwnPitEligible,seen.Alive,
                        source="current field-scoped own sight; body retained; no inferred core binding or final victory"});
                }
            }
            if(seen.StructureRole=="mid-boss"&&!MidBossOptionEnabled)continue;
            var kind=seen.StructureRole switch{"barrack"=>EndingObjectiveKind.BaseGuardian,"shrine"=>EndingObjectiveKind.Shrine,
                "mid-boss"=>EndingObjectiveKind.MidBoss,_=>raw?.Phase==1?EndingObjectiveKind.PatronPit:EndingObjectiveKind.Patron};
            bool ownSeen=seen.Fields.HasFlag(PolicyField.EndingObjective)&&seen.Fields.HasFlag(PolicyField.SelfLineOfFire)&&seen.SelfLineOfFire;
            var objective=new EndingObjective(new(new(seen.Handle),new(1),a.UtilityMatch),seen.Team,kind,World(seen.Position),
                seen.Fields.HasFlag(PolicyField.Position),seen.Alive,ownSeen,raw?.Damageable,raw?.Transitioning??false,raw?.OwnPitEligible,
                seen.Fields.HasFlag(PolicyField.VisibleResources)?seen.VisibleHealth:null,raw?.MidBossDamageWindow);
            var option=EndingPolicy.Evaluate(kind==EndingObjectiveKind.MidBoss?sit with{WeaponRange=Math.Min(sit.WeaponRange,MidBossFireRules.WorkingRange)}:sit,objective);
            option=ApplyBaseAssault(a,assault,option,objective);if(!option.Available)continue;considered++;
            if(kind==EndingObjectiveKind.MidBoss)
            {if(!bestMid.Available||option.Score>bestMid.Score||option.Score==bestMid.Score&&option.Objective.Id.Value<bestMid.Objective.Id.Value)bestMid=option;}
            else if(!bestBase.Available||option.Score>bestBase.Score||option.Score==bestBase.Score&&option.Objective.Id.Value<bestBase.Objective.Id.Value)bestBase=option;
        }
        OfferEnding(a,frame,state,bestBase,PhaseOption.BaseAssault,ActivityKind.BaseAttack);
        if(MidBossOptionEnabled&&gate.CanOffer(PhaseOption.MidBoss))OfferEnding(a,frame,state,bestMid,PhaseOption.MidBoss,ActivityKind.MidBoss);
        if(GlobalVars.TickCount>=state.NextReceipt||bestBase.Available&&state.LastObjective!=(uint)bestBase.Objective.Id.Value)
        {
            state.NextReceipt=GlobalVars.TickCount+64;state.LastObjective=bestBase.Available?(uint)bestBase.Objective.Id.Value:0;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_ENDING_OPTIONS",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,
                decision=a.Decision+1,phase=gate.Phase.ToString(),considered,baseOffer=bestBase,midOffer=bestMid,
                scope="FAB ENDING additions only; native transitions/outcomes are observed, never forced; focus/fire is current-qualified intent, not shot or victory proof"});
        }
    }


    private static void ObserveEndingDamage(Actor actor,CBaseEntity? victim,float before,float lost)
    {
        if(!EndingContentEnabled||victim is not{IsValid:true})return;
        string? kind=victim.Schema switch
        {
            DeadworksManaged.Game.Schema.CNPC_BarrackBoss=>"base-guardian",
            DeadworksManaged.Game.Schema.CNPC_Boss_Tier3=>"patron-body",
            DeadworksManaged.Game.Schema.CNPC_MidBoss=>"mid-boss",
            DeadworksManaged.Game.Schema.CCitadel_Destroyable_Building=>"shrine",_=>null
        };
        if(kind is null)return;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_ENDING_APPLIED_DAMAGE",new{actor=actor.Handle,life=actor.Life,
            tick=GlobalVars.TickCount,target=victim.EntityHandle,kind,before,lost,
            utilityNamed=actor.Focus==victim.EntityHandle,activity=actor.Activity.ToString(),policyInput=false,
            scope="native owned-attacker health-loss event; not a request, kill, phase transition or match-end certificate"});
    }

    private static void OfferEnding(Actor a,PolicyFrame frame,EndingState state,EndingCandidate candidate,PhaseOption option,ActivityKind kind)
    {
        if(!candidate.Available)return;
        var self=a.Scene.Self.Value;var destination=Vector(candidate.Destination);
        Vector2 direction=new(self.X-destination.X,self.Y-destination.Y);
        float length=direction.Length();
        if(length>1)direction/=length;
        // A ground stand at effective gun range, never a walk to the airborne body.
        // Phase2 needs actual pit entry; an outside gun-range ring would
        // never acquire the own-pit marker. Use snapped centre approach, then
        // the current marker + shield facts decide whether to request fire.
        float standOff=candidate.Kind is EndingObjectiveKind.PatronPit or EndingObjectiveKind.MidBoss||BaseAssaultPolicy.DirectDestination(candidate)?0:Math.Min(a.Range*.8f,900);
        var proposed=new Vector3(destination.X+direction.X*standOff,destination.Y+direction.Y*standOff,
            candidate.Kind==EndingObjectiveKind.MidBoss||ShrinePlinth3DEnabled&&candidate.Reason is BaseAssaultPolicy.OntoPlinthTop or BaseAssaultPolicy.HoldPlinthTop?destination.Z:self.Z); // plinth top: its own z
        a.Snaps++;var snap=Nav.GetNearestPoint(proposed,maxDistance:250,hull:0);
        if(snap is not{} ground||!PositionEstimate.Finite(ground))
        {
            uint objective=(uint)candidate.Objective.Id.Value;
            state.RouteRefusals[objective]=(GlobalVars.TickCount+128,"ground snap unavailable");
            EvidenceJournalWorker.EnqueueDiagnostic("N5_ENDING_ROUTE_REFUSED",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,
                objective,reason="no current ground snap; this offer deferred for2s, other options remain",proposed});
            return;
        }
        var hazard=ScoreStructurePoint(a,self,ground).Total+HotStoveCost.At(self,ground,a.HotView,a.HotProfile);
        var exposure=MetaBot.Decision.Assessments.Fields.At(ground,a.Team,
            System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
        float pointDanger=exposure.UnknownThreats==0&&exposure.ExpectedDamage.TryValue(out float incoming)
            &&a.Scene.Health.TryValue(out float currentHp)?Math.Max(0,incoming)/Math.Max(1,currentHp)*4:.6f;
        // Replace the current-point danger term with the shared destination assessment.
        var score=EndingStructureBasis(a,candidate)+candidate.DangerCost-pointDanger-hazard; // one-unit price (N5_ENDING_STRUCTURE_VALUE)
        var point=new PositionChoice(true,0,PositionEstimate.From(ground,SourceId.NativeRouteSample,estimated:true),
            Estimate.From(score,SourceId.Utility,estimated:true),false,EstimateStatus.Estimated);
        uint focus=candidate.Focus.HasValue?(uint)candidate.Focus.Value.Id.Value:0;
        OfferPhasePlan(a,new(option,kind,point,focus,candidate.RequestFire,score,candidate.Reason,(int)candidate.Kind),
            candidate.Kind==EndingObjectiveKind.MidBoss?()=>SelectMidBoss(a,(uint)candidate.Objective.Id.Value):null,
            UtilityWinnerLabel.End(candidate.Action,candidate.Kind));
    }
}
