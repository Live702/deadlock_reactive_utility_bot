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
    internal static readonly bool CampVisibleAttackEnabled=Environment.GetEnvironmentVariable("N5_CAMP_VISIBLE_ATTACK")=="1";
    internal static readonly bool CampApproachEnabled=Environment.GetEnvironmentVariable("N5_CAMP_APPROACH")=="1";
    // n2 J14: no-progress abandon (6 s / 300 u, 30 s backoff) and a 2,500 u public-approach cap outside LANING.
    internal static readonly bool CampApproachGuardEnabled=Environment.GetEnvironmentVariable("N5_CAMP_APPROACH_GUARD")=="1";
    // F-a (J14, n2 04:35): a committed approach (closer to the camp than to the wave) is not ended by the urgent-wave
    // signal, and it gets the same 2 s selector grace as a committed farming camp. Default OFF.
    // J14 under B (n1 05:40): at the inspection point, face each authored spawn slot in turn (body height, 1 s each)
    // instead of the camp centre, so our own view sweeps the camp. Public static geometry only. Default OFF.
    internal static readonly bool CampInspectSweepEnabled=Environment.GetEnvironmentVariable("N5_CAMP_INSPECT_SWEEP")=="1";
    private static Vector3 CampInspectFacing(Actor a,int camp,Vector3 approach,Vector3 centre)
    {
        if(!CampInspectSweepEnabled||camp<0||camp>=PhaseCampProducer.Camps.Length||!a.Scene.Self.HasValue)return centre;
        if(Vector3.Distance(a.Scene.Self.Value,approach)>CampTripState.ArrivalDistance)return centre;
        var slots=PhaseCampProducer.Camps[camp].Slots;if(slots.Length==0)return centre;
        return Bot.Utility.CampPolicy.InspectFacing(slots.Select(s=>new Bot.Contracts.WorldPoint(s.X,s.Y,s.Z)).ToArray(),GlobalVars.CurTime) is{} f?new(f.X,f.Y,f.Z):centre;
    }
    internal static readonly bool CampApproachCommitEnabled=Environment.GetEnvironmentVariable("N5_CAMP_APPROACH_COMMIT")=="1";
    // F-b (J14, n2 04:35): the camp's income in the one value unit; needs N5_ONE_VALUE_UNIT. Default OFF.
    internal static readonly bool CampOneValueEnabled=Environment.GetEnvironmentVariable("N5_CAMP_ONE_VALUE")=="1";
    internal const float CampApproachMaximumDistance=2500;
    // FAB ROAMING 'farm the other safe camps': never offered in runs 81-91 (only visible-member attacks, which need
    // the bot already at the camp). Default OFF; N5_OTHER_CAMP_APPROACH=1 offers a public approach in ROAMING only.
    internal static readonly bool OtherCampApproachEnabled=Environment.GetEnvironmentVariable("N5_OTHER_CAMP_APPROACH")=="1";
    private sealed class CampTripMemory {internal readonly CampTripState State=new();internal readonly CampInspectionBackoff Backoff=new();internal uint Life;internal double NativeClearAt=double.NegativeInfinity;internal int LastClearTick=-1;internal uint AttackMember;internal int SensingTick=-1;internal uint SensingTarget;internal string SensingReason="NotQueried";internal Vector3? ApproachPoint;internal bool Inner;internal int Camp=-1;internal int DamageCamp=-1;internal double DamageBegan=double.NaN;internal float Damage;internal bool ApproachCommitted;internal object? SensingView;}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,CampTripMemory> CampTrips=new();
    internal static void RecordCampSensing(uint actor,uint target,VisibilityEvidence evidence)
    {
        if(!CampVisibleAttackEnabled||!Actors.TryGetValue(actor,out var owned)||!CampTrips.TryGetValue(owned,out var memory)||memory.SensingTick==GlobalVars.TickCount)return;
        memory.SensingTick=GlobalVars.TickCount;memory.SensingTarget=target;memory.SensingReason=evidence.State+": "+evidence.Source;
        // Diagnostic only (n1 05:40, J14 under B): where our own view points relative to the member.
        if(CBaseEntity.FromHandle<CCitadelPlayerPawn>(actor) is{IsValid:true} pawn&&CBaseEntity.FromHandle(target) is{IsValid:true} member)
        {
            var eye=pawn.EyePosition;var ang=pawn.EyeAngles;var d=member.Position+new Vector3(0,0,50)-eye;
            float wantYaw=MathF.Atan2(d.Y,d.X)*180/MathF.PI,wantPitch=-MathF.Atan2(d.Z,new Vector2(d.X,d.Y).Length())*180/MathF.PI;
            float yawErr=((wantYaw-ang.Y)%360+540)%360-180;
            memory.SensingView=new{pitch=ang.X,yaw=ang.Y,wantPitch,yawError=yawErr,pitchError=wantPitch-ang.X,distance=d.Length(),
                inFov=DeveloperPerception.FieldOfView is{} fov?VisibilityRules.InFieldOfView(eye,member.Position+new Vector3(0,0,50),ang,fov):(bool?)null};
        }
        // Diagnostic only. Neither this reason nor an unadmitted handle authorizes an attack.
    }
    private static bool HasActiveCampInspection(Actor a)
        =>CampVisibleAttackEnabled&&CampTrips.TryGetValue(a,out var trip)&&trip.Life==a.Life&&trip.State.ActiveCamp>=0&&trip.State.ActiveCamp<PhaseCampProducer.Camps.Length&&trip.State.Phase is CampTripPhase.Approaching or CampTripPhase.Farming;
    private static void PrioritizeCampSensing(Actor a)
    {
        if(!PhaseGateEnabled||!(SideCampsEnabled||RoamingOptionsEnabled)||GameRules.GameClock<120)return;
        bool active=HasActiveCampInspection(a);
        if(!active&&a.Targets.Any(t=>t.Class==LeashTargetClass.Minion&&t.InPrimaryRange))return;
        var neutrals=a.Candidates.Where(e=>e.Schema is Schema.CNPC_TrooperNeutral).ToArray();if(neutrals.Length==0)return;
        if(active&&CampTrips.TryGetValue(a,out var trip))
        {
            var definition=PhaseCampProducer.Camps[trip.State.ActiveCamp];
            neutrals=neutrals.Where(e=>e.Schema is Schema.CNPC_TrooperNeutral n&&definition.Slots.Any(slot=>Vector3.DistanceSquared(n.m_vecSpawnOrigin,slot)<=64))
                .OrderBy(e=>a.RoamingProducerRanks.GetValueOrDefault(e.EntityHandle)).ToArray();
            if(neutrals.Length==0)return;
        }
        var selected=neutrals[0];a.Candidates.Remove(selected);a.Candidates.Insert(0,selected);
        // ONE rotating identity gets first admission slot; unchanged actor/global trace caps.
    }
    internal static void CampNativeClear(EntityOutputEvent e)
    {
        if(!CampVisibleAttackEnabled||e.OutputName!="OnCampCleared"||e.Activator is not{IsValid:true} activator||
            !Actors.TryGetValue(activator.EntityHandle,out var actor)||e.Caller is not{IsValid:true} caller||caller.Schema is not Schema.CInfoTrooperNeutralCamp native||
            !CampTrips.TryGetValue(actor,out var memory))return;
        var matches=PhaseCampProducer.Camps.Select((camp,index)=>(camp,index)).Where(p=>NativeCampClearWitness.SameSite(p.camp.Name,caller.Name)||NativeCampClearWitness.SameSite(p.camp.Name,native.m_iszCampName)).ToArray();
        if(matches.Length!=1)
        {
            EvidenceJournalWorker.EnqueueDiagnostic("N5_CAMP_CLEAR_JOIN",new{actor=actor.Handle,life=actor.Life,tick=GlobalVars.TickCount,caller=caller.EntityHandle,
                callerName=caller.Name,schemaName=native.m_iszCampName,matches=matches.Length,accepted=false,reason="NoUniquePublicCampIdentity"});
            return;
        }
        int camp=matches[0].index;double now=GlobalVars.CurTime;
        bool joined=NativeCampClearWitness.Accept(new(actor.Handle,activator.EntityHandle,actor.Life,memory.Life,memory.State.ActiveCamp,camp,
            memory.State.BeganAt,now,memory.AttackMember!=0,memory.State.Phase is CampTripPhase.Approaching or CampTripPhase.Farming){AlreadyCleared=memory.NativeClearAt>=memory.State.BeganAt});
        if(!joined||memory.LastClearTick==GlobalVars.TickCount)
        {
            EvidenceJournalWorker.EnqueueDiagnostic("N5_CAMP_CLEAR_JOIN",new{actor=actor.Handle,life=actor.Life,tick=GlobalVars.TickCount,caller=caller.EntityHandle,
                callerName=caller.Name,schemaName=native.m_iszCampName,catalogueName=matches[0].camp.Name,accepted=false,reason="TripLifeEngagementOrDuplicate",
                camp,activeCamp=memory.State.ActiveCamp,tripLife=memory.Life,phase=memory.State.Phase.ToString(),memory.AttackMember,memory.State.BeganAt,
                alreadyCleared=memory.NativeClearAt>=memory.State.BeganAt});
            return;
        }
        memory.LastClearTick=GlobalVars.TickCount;memory.NativeClearAt=now;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_CAMP_NATIVE_CLEAR",new{actor=actor.Handle,life=actor.Life,tick=GlobalVars.TickCount,camp,caller=caller.EntityHandle,
            callerName=caller.Name,schemaName=native.m_iszCampName,catalogueName=matches[0].camp.Name,activator=activator.EntityHandle,tripBegan=memory.State.BeganAt,member=memory.AttackMember,scope="native OnCampCleared POST joined to exact active own camp trip and own last killer; not proof we killed every member"});
    }
    internal static void CampAppliedDamage(ModifierEvent e)
    {
        if(!CampVisibleAttackEnabled||e.EventData==0||e.Event!=EModifierEvent.DamageTaken||e.Damage is not{} d||d.HealthLost<=0||
            d.Attacker is not{IsValid:true} attacker||d.Victim is not{} victim||!Actors.TryGetValue(attacker.EntityHandle,out var actor)||
            !CampMemories.TryGetValue(actor,out var memory)||memory.Life!=actor.Life)return;
        foreach(var pair in memory.Members.Where(p=>p.Value.Handle==victim.EntityHandle))
        {
            RecordCampDamage(actor,pair.Key.Camp,d.HealthLost);
            EvidenceJournalWorker.EnqueueDiagnostic("N5_CAMP_DAMAGE",new{actor=actor.Handle,life=actor.Life,tick=GlobalVars.TickCount,camp=pair.Key.Camp,slot=pair.Key.Slot,
                victim=victim.EntityHandle,d.HealthBefore,d.HealthLost,d.DamageDealt,scope="native applied damage from owned actor to previously own-sight admitted exact camp member; not whole-camp credit"});
        }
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
    // A4d: one full-rate (Critical) receipt per trip end with its real cause, so committed exits are visible
    // (the 1 Hz N5_CAMP_TRIP masked most of them as ReturnToCurrentWave).
    private static void EmitCampTripEnd(Actor a,CampTripMemory trip,int camp,CampTripPhase from,string reason,bool committed,bool? urgent,bool? rosterFresh,bool? cleared,string? winner)
        =>EvidenceJournalWorker.EnqueueDiagnostic("N5_CAMP_TRIP_END",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,tick=GlobalVars.TickCount,camp,from=from.ToString(),reason,
            committed,campDamage=trip.DamageCamp==camp?trip.Damage:0,urgent,rosterFresh,cleared,winner,hotStove=a.HotView.Active,windup=a.StructureWindupBonus>0,
            scope="trip end at the transition, full rate; winner names the selector choice for SelectorAbandonedReturn"});
    private delegate void CampOffer(RoamingOptionKind kind,PhaseOption option,ActivityKind activity,Vector3 destination,int lane,uint focus,float opportunity,float? damage,bool complete,Action? selected,bool approach=false,bool visibleMember=false,int camp=-1,float? oneValue=null);
    // ONE camp module: ALWAYS and ROAMING both feed this collector and the same CampPolicy.
    private static int CollectPhaseCamps(Actor a,PolicyFrame frame,PhaseGateDecision gate,bool allowOtherCamps,CampOffer offer,Func<Vector3,int,bool> safe,Action<int,string> refuse)
    {
        var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(a.Handle);if(pawn is not{IsValid:true}||!a.Scene.MaximumHealth.TryValue(out float max)){refuse(-1,"PawnOrMaximumHealthUnknown");return 0;}
        int directSnaps=0;var paths=LaneGeometryCatalog.Current;
        var troops=WaveFrontDefinition.Grounded(LanePositioning.Troops(frame),ApprovedGroundMovement.ClassifierReference).ToArray();
        PhaseCampProducer.ExtendJungle(GameRules.GameClock); // R1: static jungle layout, flag N5_JUNGLE_ALL_CAMPS
        ObserveJungleOccupancy(a,frame);
        ScanSeenBoxes(a,pawn); // R2: seen boxes, flag N5_JUNGLE_BOX_ROUTE
        var memory=CampMemories.GetValue(a,_=>new());PhaseCampProducer.Observe(memory,a.Life,frame);
        var tripMemory=CampTrips.GetValue(a,_=>new());var trip=tripMemory.State;
        if(tripMemory.Life!=a.Life){tripMemory.Life=a.Life;tripMemory.ApproachPoint=null;tripMemory.Camp=-1;tripMemory.Inner=false;tripMemory.NativeClearAt=double.NegativeInfinity;tripMemory.AttackMember=0;tripMemory.LastClearTick=-1;}
        var campActor=a.UtilityGoals.Actor;double campNow=GlobalVars.CurTime;
        bool urgent=a.Targets.Any(t=>t.Class==LeashTargetClass.Minion&&t.InPrimaryRange&&(!CampApproachEnabled||Vector3.Distance(frame.Self.Position,t.Position.Value)<=Math.Min(a.Range,1200))&&a.Admitted.TryGetValue(t.Handle,out var e)&&e.Lane==a.Lane);
        trip.CanStart(campActor,campNow); // Establish this actor/life before reading excursion memory.
        int activeCamp=trip.ActiveCamp;var previousTripPhase=trip.Phase;
        var returnWave=PositionAttractors.BehindFront(paths[a.Lane],a.Team,a.Front,K(300));
        if(returnWave.HasValue&&a.Wave.HasValue)returnWave=returnWave with{Value=new(returnWave.Value.X,returnWave.Value.Y,a.Wave.Value.Z)};
        bool rosterFresh=activeCamp<0||(CampVisibleAttackEnabled?PhaseCampProducer.CurrentVisibleMembers(memory,activeCamp,frame).Length>0:PhaseCampProducer.TryRoster(memory,activeCamp,frame.Time,out _));
        bool cleared=activeCamp>=0&&(CampVisibleAttackEnabled?tripMemory.NativeClearAt>=trip.BeganAt:PhaseCampProducer.TryRoster(memory,activeCamp,frame.Time,out var activeRoster)&&activeRoster.All(m=>m.Dead)&&activeRoster.Max(m=>m.At)>=trip.BeganAt);
        bool committed=CampCommitted(a);
        float? toWave=returnWave.HasValue?Vector3.Distance(frame.Self.Position,returnWave.Value):null;
        float? toCamp=tripMemory.ApproachPoint is{} approachPoint?Vector3.Distance(frame.Self.Position,approachPoint):null;
        bool approachCommitted=CampApproachCommitEnabled&&trip.Phase==CampTripPhase.Approaching&&CampPolicy.ApproachCommitted(toCamp,toWave);
        tripMemory.ApproachCommitted=approachCommitted;
        CampApproachNoHoldWatch(a,trip,tripMemory,campActor,campNow,activeCamp,frame.Self.Position,toCamp);   // N5_CAMP_APPROACH_NO_HOLD
        var state=trip.Read(new(campActor,campNow,cleared,urgent,a.HotView.Active||a.StructureWindupBonus>0,rosterFresh,toWave)
            {DistanceToCamp=toCamp,Committed=committed,ProgressGuard=CampApproachGuardEnabled||EscapeNoProgressEnabled,ApproachCommitted=approachCommitted,
             NoProgressSeconds=EscapeNoProgressEnabled?Bot.Utility.GoalProgressWatch.Window:null,NoProgressDistance=EscapeNoProgressEnabled?Bot.Utility.GoalProgressWatch.MinimumGain:null});
        if((CampApproachGuardEnabled||EscapeNoProgressEnabled)&&previousTripPhase==CampTripPhase.Approaching&&state.Phase==CampTripPhase.Returning&&state.Reason=="NoProgressReturn")
            tripMemory.Backoff.NoProgress(campActor,state.Camp,campNow);
        if(previousTripPhase is CampTripPhase.Approaching or CampTripPhase.Farming&&state.Phase is CampTripPhase.Returning or CampTripPhase.Idle)
            EmitCampTripEnd(a,tripMemory,activeCamp,previousTripPhase,state.Reason,committed,urgent,rosterFresh,cleared,null);
        if(CampVisibleAttackEnabled&&previousTripPhase==CampTripPhase.Approaching&&state.Phase==CampTripPhase.Returning&&state.Reason=="InspectionUnknownReturn")
            tripMemory.Backoff.UnknownInspection(campActor,state.Camp,campNow);
        if(state.Phase==CampTripPhase.Returning&&gate.CanOffer(PhaseOption.CatchOwnWave)&&returnWave.HasValue&&safe(returnWave.Value,a.Lane))
        {
            var focus=a.Targets.FirstOrDefault(t=>t.Class==LeashTargetClass.Minion&&a.Admitted.TryGetValue(t.Handle,out var e)&&e.Lane==a.Lane).Handle;
            a.Snaps++;directSnaps++;var returned=Nav.GetNearestPoint(returnWave.Value,maxDistance:250,hull:0);
            if(returned is{} point)
            {
                float returnScore=CampTripState.ReturnWaveScore-ScoreStructurePoint(a,frame.Self.Position,point).Total;
                var choice=new PositionChoice(true,900,PositionEstimate.From(point,SourceId.NativeRouteSample),K(returnScore),false,EstimateStatus.Estimated);
                OfferPhasePlan(a,new(PhaseOption.CatchOwnWave,ActivityKind.CatchWave,choice,focus,focus!=0,returnScore,state.Reason,900),winnerLabel:UtilityWinnerLabel.Phase(PhaseOption.CatchOwnWave,"CampReturn"));
            }
        }
        // FAB side camp: own side AND next to this lane; otherwise this lane has no side camp.
        var sideCandidates=new (bool OwnSide,float LateralDistance)[PhaseCampProducer.Camps.Length];
        for(int c=0;c<sideCandidates.Length;c++)
        {var def=PhaseCampProducer.Camps[c];if(def.Jungle){sideCandidates[c]=(false,float.PositiveInfinity);continue;}sideCandidates[c]=(def.Centre.Y*(a.Team==2?-1:1)>0,paths[a.Lane].ProjectXY(def.Centre,a.Team).LateralDistance);}
        int sideCamp=SideCampSelection.Choose(sideCandidates);
        for(int camp=0;camp<PhaseCampProducer.Camps.Length;camp++)
        {
            bool committedCamp=committed&&state.Camp==camp&&state.Phase==CampTripPhase.Farming;
            if(!CampTripState.CampOffersAllowed(state)||urgent&&!committedCamp||a.HotView.Active||a.StructureWindupBonus>0){refuse(camp,urgent?"UrgentOwnLaneWave":a.HotView.Active||a.StructureWindupBonus>0?"EmergencyOrWindup":"ReturningToWave");continue;}
            if(state.Phase is CampTripPhase.Farming or CampTripPhase.Approaching&&state.Camp!=camp){refuse(camp,"DifferentActiveCamp");continue;}
            if(state.Phase==CampTripPhase.Idle&&!trip.CanStart(campActor,campNow)){refuse(camp,"RetryCooldown");continue;}
            if(CampVisibleAttackEnabled&&!tripMemory.Backoff.CanVisit(campActor,camp,campNow)){refuse(camp,"RepeatedUnknownInspectionBackoff120s");continue;}
            var definition=PhaseCampProducer.Camps[camp];
            // R1 (n2 04:54): a jungle camp is a candidate only while its occupancy is SEEN (team sight, live member
            // within the last 30 s), and only in ROAMING as an other safe camp.
            if(CampApproachNoHoldBlocked(a,camp,campNow)){refuse(camp,"ApproachHeldInPlace;Backoff60s");continue;}   // N5_CAMP_APPROACH_NO_HOLD
            if(definition.Jungle&&!JungleOccupancySeen(a.Team,camp)){refuse(camp,"JungleOccupancyNotSeen");continue;}
            bool ownSide=definition.Centre.Y*(a.Team==2?-1:1)>0;
            bool side=ownSide&&camp==sideCamp;
            int nearestLane=side?a.Lane:paths.OrderBy(p=>p.Value.ProjectXY(definition.Centre,a.Team).LateralDistance).First().Key;
            var path=paths[nearestLane];
            float campProgress=path.ProjectXY(definition.Centre,a.Team).Progress;
            var friendly=troops.Where(t=>t.Team==a.Team&&t.Lane==nearestLane).Select(t=>path.ProjectXY(t.Position,a.Team).Progress).ToArray();
            // B2 (run 92: committed camps left mid-clear): the wave-position gate decides STARTING a camp, not finishing a committed one.
            if(CampPolicy.WaveGateRefusal(committedCamp,friendly.Length,friendly.Length>0?friendly.Max():float.NegativeInfinity,campProgress) is{} waveRefusal){refuse(camp,waveRefusal);continue;}
            bool completeRoster=PhaseCampProducer.TryRoster(memory,camp,frame.Time,out var roster);
            bool clearKnown=completeRoster&&roster.All(m=>m.Dead);
            var visible=CampVisibleAttackEnabled?PhaseCampProducer.CurrentVisibleMembers(memory,camp,frame):[];
            bool visibleAttack=CampVisibleAttackEnabled&&PublicCampApproach.Arrived(World(frame.Self.Position),World(definition.Centre))&&visible.Length>0;
            bool needsInspection=CampVisibleAttackEnabled?!visibleAttack:!completeRoster||clearKnown&&frame.Time-roster.Max(m=>m.At)>=85;
            if(needsInspection)
            {
                bool otherApproach=!side&&OtherCampApproachEnabled&&allowOtherCamps&&gate.Phase>=GamePhase.ROAMING&&gate.CanOffer(PhaseOption.OtherSafeCamp);
                if(!CampApproachEnabled||!side&&!otherApproach){refuse(camp,!CampApproachEnabled?"IncompleteRosterAndApproachDisabled":"IncompleteRosterOutsideSideCamp");continue;}
                var proposed=tripMemory.Camp==camp&&state.Phase==CampTripPhase.Approaching?tripMemory.ApproachPoint:null;
                if(proposed is null)
                {var raw=PublicCampApproach.Stand(World(frame.Self.Position),World(definition.Centre));if(raw is null){refuse(camp,"InvalidPublicApproachGeometry");continue;}proposed=Vector(raw.Value);}
                if(CampApproachGuardEnabled&&gate.Phase!=GamePhase.LANING&&state.Phase!=CampTripPhase.Approaching&&Vector3.Distance(frame.Self.Position,proposed.Value)>CampApproachMaximumDistance){refuse(camp,"PublicApproachBeyond2500");continue;}
                if(state.Phase==CampTripPhase.Approaching&&!tripMemory.Inner&&Vector3.Distance(frame.Self.Position,proposed.Value)<=150)
                {proposed=Vector(PublicCampApproach.Inner(World(proposed.Value),World(definition.Centre)));tripMemory.ApproachPoint=proposed;tripMemory.Inner=true;}
                int approachCamp=camp;Vector3 point=proposed.Value,centre=definition.Centre;
                offer(side?RoamingOptionKind.SideCamp:RoamingOptionKind.OtherSafeCamp,side?PhaseOption.SideCamp:PhaseOption.OtherSafeCamp,ActivityKind.FarmCamp,point,side?a.Lane:nearestLane,0,1,null,false,()=>
                {
                    bool starting=trip.Phase==CampTripPhase.Idle;
                    if(starting){tripMemory.AttackMember=0;tripMemory.NativeClearAt=double.NegativeInfinity;}
                    trip.SelectedApproach(campActor,approachCamp,campNow);
                    if(starting||tripMemory.Camp!=approachCamp){tripMemory.Camp=approachCamp;tripMemory.ApproachPoint=point;tripMemory.Inner=false;}
                    else tripMemory.ApproachPoint=point;
                    if(a.Scene.PhasePlan is{} plan)a.Scene.PhasePlan=plan with{FacingPoint=PositionEstimate.From(CampInspectFacing(a,approachCamp,point,centre),SourceId.PublicMap)};
                },true,camp:approachCamp,oneValue:CampOneValueEnabled?OneValueUnitPolicy.CampFromSouls(PhaseCampProducer.CampSouls(approachCamp,definition.Slots.Length,GameRules.GameClock),Vector3.Distance(frame.Self.Position,point)/OneValueUnitPolicy.Priors.SpeedUnitsPerSecond,null,a.Dps):null);
                continue;
            }
            var live=visibleAttack?visible:roster.Where(m=>!m.Dead).ToArray();if(live.Length==0){refuse(camp,"NoCurrentVisibleLiveMember");continue;}
            var first=live.OrderBy(m=>m.Hp).First();
            // Kill preference: keep the member we are already damaging until it dies (focus retention).
            if(KillPreferenceEnabled&&tripMemory.AttackMember!=0&&live.FirstOrDefault(m=>m.Handle==tripMemory.AttackMember) is{} current&&DamagedRecently(a,current.Handle,KillProgressSeconds,out _))first=current;
            float outgoing=MathF.Max(0,a.Dps*.65f-(visibleAttack?1:live.Length));if(outgoing<=0){refuse(camp,"InsufficientOutgoingDpsPrior");continue;}
            float incoming=live.Length*12+20; // Explicit developer conservative encounter prior plus unseen-threat reserve.
            float recent=a.HotView.DamageFractionPerSecond*max;
            incoming=MathF.Max(incoming,recent*1.5f);
            float encounter=incoming*((visibleAttack?first.Hp:live.Sum(m=>m.Hp))/outgoing+3)+max*.3f; // Visible-member engagement estimate plus unseen-threat reserve; not a whole-camp completion certificate.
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
            offer(kind,option,ActivityKind.FarmCamp,stand,nearestLane,first.Handle,1,encounter,completeRoster,()=>
            {
                trip.Selected(campActor,selectedCamp,campNow);
                if(visibleAttack)
                {
                    tripMemory.Backoff.MemberEngagement(campActor,selectedCamp,campNow);
                    if(tripMemory.AttackMember!=first.Handle)
                        EvidenceJournalWorker.EnqueueDiagnostic("N5_CAMP_ATTACK",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,camp=selectedCamp,target=first.Handle,
                            visibleMembers=live.Length,completeRoster,ownHealth=pawn.Health,encounterEstimate=encounter,unseenDpsReserve=20,
                            scope="winning current own-sight member attack intent; not shot/hit/kill/clear proof"});
                    tripMemory.AttackMember=first.Handle;
                }
                CampTargetDelivery.Apply(true,a.Scene,winningMembers);
            },visibleMember:visibleAttack,camp:selectedCamp,
              oneValue:CampOneValueEnabled?OneValueUnitPolicy.CampFromSouls(PhaseCampProducer.CampSouls(selectedCamp,live.Length,GameRules.GameClock),Vector3.Distance(frame.Self.Position,stand)/OneValueUnitPolicy.Priors.SpeedUnitsPerSecond,
                  live.All(m=>m.Hp>0)?live.Sum(m=>(float)m.Hp):null,a.Dps):null);
        }
        if(frame.Time>=memory.NextReceipt)
            EvidenceJournalWorker.EnqueueDiagnostic("N5_CAMP_TRIP",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,state,rosterFresh,cleared,urgent,sideCamp,visibleAttackEnabled=CampVisibleAttackEnabled,sensingTarget=tripMemory.SensingTick==GlobalVars.TickCount?tripMemory.SensingTarget:0,sensingReason=tripMemory.SensingTick==GlobalVars.TickCount?tripMemory.SensingReason:"NoNeutralQueryThisPlan",sensingView=tripMemory.SensingTick==GlobalVars.TickCount?tripMemory.SensingView:null,killPreference=KillPreferenceEnabled,campDamage=tripMemory.DamageCamp==activeCamp?tripMemory.Damage:0,campCommitted=committed,approachCommitted=CampApproachCommitEnabled?tripMemory.ApproachCommitted:(bool?)null,lostSelectionSince=double.IsNaN(trip.LostSince)?(double?)null:trip.LostSince,backoffUntil=tripMemory.Backoff.Until(activeCamp),knownMembers=memory.Members.Where(p=>p.Key.Camp==activeCamp).Select(p=>new{slot=p.Key.Slot,p.Value.Handle,age=frame.Time-p.Value.At,p.Value.Dead}).ToArray(),visibleMembers=activeCamp>=0?PhaseCampProducer.CurrentVisibleMembers(memory,activeCamp,frame).Select(m=>new{m.Handle,age=frame.Time-m.At,m.Hp}).ToArray():[],nativeClearAt=double.IsFinite(tripMemory.NativeClearAt)?(double?)tripMemory.NativeClearAt:null,approachEnabled=CampApproachEnabled,inspectionPoint=tripMemory.ApproachPoint,scope=CampVisibleAttackEnabled?"public approach; any current own-sight live member at camp may be attacked; unseen DPS reserve20; native clear joined to trip; 45s trip/8s inspection":"public approach before own-sight roster; full roster attack; empty unknown; witnessed deaths clear"});
        return directSnaps;
    }
}
internal static partial class LeashingNativeController
{
    // R1 seen occupancy: per team, the last time a live member of each jungle camp was admitted to any of our plans
    // (team sight). A member maps to its camp by its authored spawn origin and subclass (static).
    public const float JungleOccupancyMemorySeconds=30f; // disclosed developer prior
    private static readonly Dictionary<(int Team,int Camp),float> JungleSeenAlive=new();
    private static float JungleLastTime=float.NegativeInfinity;
    private static void ObserveJungleOccupancy(Actor a,PolicyFrame frame)
    {
        if(!PhaseCampProducer.JungleAllCampsEnabled||PhaseCampProducer.Camps.Length<=PhaseCampProducer.CatalogueCount)return;
        float now=GlobalVars.CurTime;if(now<JungleLastTime)JungleSeenAlive.Clear();JungleLastTime=now;
        foreach(var f in frame.AdmittedEntities)
        {
            if(f.Kind!="NeutralUnit"||f.Alive!=true||!f.Fields.HasFlag(PolicyField.Position))continue;
            if(CBaseEntity.FromHandle(f.Handle) is not{IsValid:true} e||e.Schema is not Schema.CNPC_TrooperNeutral n)continue;
            string? sub=e.SubclassVData?.Name;var origin=n.m_vecSpawnOrigin;
            for(int c=PhaseCampProducer.CatalogueCount;c<PhaseCampProducer.Camps.Length;c++)
            {
                var camp=PhaseCampProducer.Camps[c];bool hit=false;
                for(int s=0;s<camp.Slots.Length&&!hit;s++)hit=camp.Subclasses[s]==sub&&Vector3.DistanceSquared(camp.Slots[s],origin)<=64;
                if(hit){JungleSeenAlive[(a.Team,c)]=now;break;}
            }
        }
    }
    private static bool JungleOccupancySeen(int team,int camp)
        =>JungleSeenAlive.TryGetValue((team,camp),out float at)&&GlobalVars.CurTime-at<=JungleOccupancyMemorySeconds;
}
