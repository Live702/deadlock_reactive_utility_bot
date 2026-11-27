using Bot.Contracts;
using Bot.Perception;
using Bot.Utility;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Fixtures;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using System.Numerics;
internal static partial class LeashingNativeController
{
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,PhaseCampProducer.Memory> CampMemories=new();
    internal static readonly bool CampApproachEnabled=Environment.GetEnvironmentVariable("N5_CAMP_APPROACH")=="1";
    private sealed class CampTripMemory {internal readonly CampTripState State=new();internal uint Life;internal Vector3? ApproachPoint;internal bool Inner;internal int Camp=-1;}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,CampTripMemory> CampTrips=new();
    private static void PrioritizeCampSensing(Actor a)
    {
        if(!PhaseGateEnabled||!(SideCampsEnabled||RoamingOptionsEnabled)||GameRules.GameClock<120||a.Targets.Any(t=>t.Class==LeashTargetClass.Minion&&t.InPrimaryRange))return;
        var neutrals=a.Candidates.Where(e=>e.Schema is Schema.CNPC_TrooperNeutral).ToArray();if(neutrals.Length==0)return;
        var selected=neutrals[0];a.Candidates.Remove(selected);a.Candidates.Insert(0,selected);
        // ONE rotating identity gets first admission slot; unchanged actor/global trace caps.
    }
    internal static HookResult CampPublicDeath(GameEvent e)
    {
        if(!(SideCampsEnabled||RoamingOptionsEnabled))return HookResult.Continue;
        int victimIndex=e.GetInt("entindex_killed",-1),attackerIndex=e.GetInt("entindex_attacker",-1);
        if(victimIndex<0||attackerIndex<0)return HookResult.Continue;
        var victim=CBaseEntity.FromIndex(victimIndex);var attacker=CBaseEntity.FromIndex(attackerIndex);
        if(victim is not{IsValid:true}||attacker is not{IsValid:true}||!Actors.TryGetValue(attacker.EntityHandle,out var a)||
            !CampMemories.TryGetValue(a,out var memory)||memory.Life!=a.Life)return HookResult.Continue;
        foreach(var pair in memory.Members.Where(p=>p.Value.Handle==victim.EntityHandle&&!p.Value.Dead).ToArray())
        {
            // Own kill joined to an already own-sight admitted member; never infer hidden occupants.
            memory.Members[pair.Key]=pair.Value with{Dead=true,Hp=0,At=GlobalVars.CurTime};
            EvidenceJournalWorker.EnqueueDiagnostic("N5_CAMP_MEMBER_DEATH",new{actor=a.Handle,life=a.Life,camp=pair.Key.Camp,slot=pair.Key.Slot,victim=pair.Value.Handle,time=GlobalVars.CurTime,scope="public death joined to own attacker and previously admitted roster member"});
        }
        return HookResult.Continue;
    }
    private delegate void CampOffer(RoamingOptionKind kind,PhaseOption option,ActivityKind activity,Vector3 destination,int lane,uint focus,float opportunity,float? damage,bool complete,Action? selected,bool approach=false);
    // ONE camp module: ALWAYS and ROAMING both feed this collector and the same CampPolicy.
    private static int CollectPhaseCamps(Actor a,PolicyFrame frame,PhaseGateDecision gate,bool allowOtherCamps,CampOffer offer,Func<Vector3,int,bool> safe,Action<int,string> refuse)
    {
        var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(a.Handle);if(pawn is not{IsValid:true}||!a.Scene.MaximumHealth.TryValue(out float max)){refuse(-1,"PawnOrMaximumHealthUnknown");return 0;}
        int directSnaps=0;var paths=LaneGeometryCatalog.Current;
        var troops=WaveFrontDefinition.Grounded(LanePositioning.Troops(frame),ApprovedGroundMovement.ClassifierReference).ToArray();
        var memory=CampMemories.GetValue(a,_=>new());PhaseCampProducer.Observe(memory,a.Life,frame);
        var tripMemory=CampTrips.GetValue(a,_=>new());var trip=tripMemory.State;
        if(tripMemory.Life!=a.Life){tripMemory.Life=a.Life;tripMemory.ApproachPoint=null;tripMemory.Camp=-1;tripMemory.Inner=false;}
        var campActor=a.UtilityGoals.Actor;double campNow=GlobalVars.CurTime;
        bool urgent=a.Targets.Any(t=>t.Class==LeashTargetClass.Minion&&t.InPrimaryRange&&(!CampApproachEnabled||Vector3.Distance(frame.Self.Position,t.Position.Value)<=Math.Min(a.Range,1200))&&a.Admitted.TryGetValue(t.Handle,out var e)&&e.Lane==a.Lane);
        trip.CanStart(campActor,campNow); // Establish this actor/life before reading excursion memory.
        int activeCamp=trip.ActiveCamp;
        var returnWave=PositionAttractors.BehindFront(paths[a.Lane],a.Team,a.Front,K(300));
        if(returnWave.HasValue&&a.Wave.HasValue)returnWave=returnWave with{Value=new(returnWave.Value.X,returnWave.Value.Y,a.Wave.Value.Z)};
        bool rosterFresh=activeCamp<0||PhaseCampProducer.TryRoster(memory,activeCamp,frame.Time,out _);
        bool cleared=activeCamp>=0&&PhaseCampProducer.TryRoster(memory,activeCamp,frame.Time,out var activeRoster)&&activeRoster.All(m=>m.Dead)&&activeRoster.Max(m=>m.At)>=trip.BeganAt;
        var state=trip.Read(new(campActor,campNow,cleared,urgent,a.HotView.Active||a.StructureWindupBonus>0,rosterFresh,
            returnWave.HasValue?Vector3.Distance(frame.Self.Position,returnWave.Value):null)
            {DistanceToCamp=tripMemory.ApproachPoint is{} approachPoint?Vector3.Distance(frame.Self.Position,approachPoint):null});
        if(state.Phase==CampTripPhase.Returning&&gate.CanOffer(PhaseOption.CatchOwnWave)&&returnWave.HasValue&&safe(returnWave.Value,a.Lane))
        {
            var focus=a.Targets.FirstOrDefault(t=>t.Class==LeashTargetClass.Minion&&a.Admitted.TryGetValue(t.Handle,out var e)&&e.Lane==a.Lane).Handle;
            a.Snaps++;directSnaps++;var returned=Nav.GetNearestPoint(returnWave.Value,maxDistance:250,hull:0);
            if(returned is{} point)
            {
                float returnScore=CampTripState.ReturnWaveScore-ScoreStructurePoint(a,frame.Self.Position,point).Total;
                var choice=new PositionChoice(true,900,PositionEstimate.From(point,SourceId.NativeRouteSample),K(returnScore),false,EstimateStatus.Estimated);
                OfferPhasePlan(a,new(PhaseOption.CatchOwnWave,ActivityKind.CatchWave,choice,focus,focus!=0,returnScore,state.Reason,900));
            }
        }
        int sideCamp=-1;float sideDistance=float.PositiveInfinity;
        for(int c=0;c<PhaseCampProducer.Camps.Length;c++)
        {
            var def=PhaseCampProducer.Camps[c];if(def.Centre.Y*(a.Team==2?-1:1)<=0)continue;
            float distance=paths[a.Lane].ProjectXY(def.Centre,a.Team).LateralDistance;
            if(distance<sideDistance){sideCamp=c;sideDistance=distance;}
        }
        for(int camp=0;camp<PhaseCampProducer.Camps.Length;camp++)
        {
            if(!CampTripState.CampOffersAllowed(state)||urgent||a.HotView.Active||a.StructureWindupBonus>0){refuse(camp,urgent?"UrgentOwnLaneWave":a.HotView.Active||a.StructureWindupBonus>0?"EmergencyOrWindup":"ReturningToWave");continue;}
            if(state.Phase is CampTripPhase.Farming or CampTripPhase.Approaching&&state.Camp!=camp){refuse(camp,"DifferentActiveCamp");continue;}
            if(state.Phase==CampTripPhase.Idle&&!trip.CanStart(campActor,campNow)){refuse(camp,"RetryCooldown");continue;}
            var definition=PhaseCampProducer.Camps[camp];
            bool ownSide=definition.Centre.Y*(a.Team==2?-1:1)>0;
            bool side=ownSide&&camp==sideCamp;
            int nearestLane=side?a.Lane:paths.OrderBy(p=>p.Value.ProjectXY(definition.Centre,a.Team).LateralDistance).First().Key;
            var path=paths[nearestLane];
            float campProgress=path.ProjectXY(definition.Centre,a.Team).Progress;
            var friendly=troops.Where(t=>t.Team==a.Team&&t.Lane==nearestLane).Select(t=>path.ProjectXY(t.Position,a.Team).Progress).ToArray();
            if(friendly.Length==0||friendly.Max()<campProgress+300){refuse(camp,friendly.Length==0?"NoFriendlyWaveForCampLane":"WaveNotPushedPastCamp");continue;}
            bool completeRoster=PhaseCampProducer.TryRoster(memory,camp,frame.Time,out var roster);
            bool clearKnown=completeRoster&&roster.All(m=>m.Dead);
            bool needsInspection=!completeRoster||clearKnown&&frame.Time-roster.Max(m=>m.At)>=85;
            if(needsInspection)
            {
                if(!CampApproachEnabled||!side){refuse(camp,!CampApproachEnabled?"IncompleteRosterAndApproachDisabled":"IncompleteRosterOutsideSideCamp");continue;}
                var proposed=tripMemory.Camp==camp&&state.Phase==CampTripPhase.Approaching?tripMemory.ApproachPoint:null;
                if(proposed is null)
                {var raw=PublicCampApproach.Stand(World(frame.Self.Position),World(definition.Centre));if(raw is null){refuse(camp,"InvalidPublicApproachGeometry");continue;}proposed=Vector(raw.Value);}
                if(state.Phase==CampTripPhase.Approaching&&!tripMemory.Inner&&Vector3.Distance(frame.Self.Position,proposed.Value)<=150)
                {proposed=Vector(PublicCampApproach.Inner(World(proposed.Value),World(definition.Centre)));tripMemory.ApproachPoint=proposed;tripMemory.Inner=true;}
                int approachCamp=camp;Vector3 point=proposed.Value,centre=definition.Centre;
                offer(RoamingOptionKind.SideCamp,PhaseOption.SideCamp,ActivityKind.FarmCamp,point,a.Lane,0,1,null,false,()=>
                {
                    bool starting=trip.Phase==CampTripPhase.Idle;
                    trip.SelectedApproach(campActor,approachCamp,campNow);
                    if(starting||tripMemory.Camp!=approachCamp){tripMemory.Camp=approachCamp;tripMemory.ApproachPoint=point;tripMemory.Inner=false;}
                    else tripMemory.ApproachPoint=point;
                    if(a.Scene.PhasePlan is{} plan)a.Scene.PhasePlan=plan with{FacingPoint=PositionEstimate.From(centre,SourceId.PublicMap)};
                },true);
                continue;
            }
            var live=roster.Where(m=>!m.Dead).ToArray();if(live.Length==0){refuse(camp,"ObservedDeadRosterBeforeRespawnPrior");continue;}
            var first=live.OrderBy(m=>m.Hp).First();
            float outgoing=MathF.Max(0,a.Dps*.65f-live.Length);if(outgoing<=0){refuse(camp,"InsufficientOutgoingDpsPrior");continue;}
            float incoming=live.Length*12+20; // Explicit developer conservative encounter prior plus unseen-threat reserve.
            float recent=a.HotView.DamageFractionPerSecond*max;
            incoming=MathF.Max(incoming,recent*1.5f);
            float encounter=incoming*(live.Sum(m=>m.Hp)/outgoing+3)+max*.3f;
            Vector3 stand=first.Position;var away=frame.Self.Position-first.Position;
            if(away.LengthSquared()>.01f)stand+=Vector3.Normalize(away)*MathF.Min(a.Range*.7f,450);
            var kind=side?RoamingOptionKind.SideCamp:RoamingOptionKind.OtherSafeCamp;
            var option=kind==RoamingOptionKind.SideCamp?PhaseOption.SideCamp:PhaseOption.OtherSafeCamp;
            if(kind==RoamingOptionKind.OtherSafeCamp&&!allowOtherCamps){refuse(camp,"OtherCampRoamingContentDisabled");continue;}
            int selectedCamp=camp;
            var handles=live.Select(m=>m.Handle).ToHashSet();
            var winningMembers=frame.AdmittedEntities.Where(e=>handles.Contains(e.Handle)&&e.Observer==a.Handle&&e.SelfLineOfFire&&e.EvidenceAt==frame.Time&&e.Alive==true&&
                e.Fields.HasFlag(PolicyField.AttackEligibility|PolicyField.VisibleResources)&&e.NativeAttack==AttackKind.Gun)
                .Select(e=>new LeashTarget(e.Handle,LeashTargetClass.Objective,PositionEstimate.From(e.Position,SourceId.Admission),e.VisibleHealth is{} hp?K(hp):default,GlobalVars.TickCount,
                    PerceptionRange.InRange(pawn.EyePosition,e.Position,a.Range),default,true)).ToArray();
            offer(kind,option,ActivityKind.FarmCamp,stand,nearestLane,first.Handle,1,encounter,true,()=>
            {
                trip.Selected(campActor,selectedCamp,campNow);
                CampTargetDelivery.Apply(true,a.Scene,winningMembers);
            });
        }
        if(frame.Time>=memory.NextReceipt)
            EvidenceJournalWorker.EnqueueDiagnostic("N5_CAMP_TRIP",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,state,rosterFresh,cleared,urgent,sideCamp,approachEnabled=CampApproachEnabled,inspectionPoint=tripMemory.ApproachPoint,scope="public approach before own-sight roster; attack requires full own-sight roster; empty is unknown; clear requires witnessed deaths; 45s trip/30s return/8s retry development budgets"});
        return directSnaps;
    }
}
