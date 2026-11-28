using Bot.Contracts;
using Bot.Utility;
using Bot.Perception;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using System.Numerics;

internal static partial class LeashingNativeController
{
    internal static readonly bool EndingTuningEnabled=Environment.GetEnvironmentVariable("N5_ENDING_TUNING")=="1";
    internal static readonly bool EndingBaseRouteLaneEnabled=Environment.GetEnvironmentVariable("N5_ENDING_BASE_ROUTE_LANE")=="1";
    internal static readonly bool EndingSupportEnabled=Environment.GetEnvironmentVariable("N5_ENDING_SUPPORT")=="1";
    private sealed record TunedEndingEntry(EndingCandidate Candidate,EndingTuningObjective Target,int? NativeObjectiveLane,EndingSupportAssessment Support);
    private static void CollectTunedEndingCandidates(Actor a,PolicyFrame frame,PhaseGateDecision gate,EndingState state,BaseAssaultFacts assault=default)
    {
        var phase=a.PhaseObservation!;var self=a.Scene.Self.Value;
        if(!a.Scene.Health.TryValue(out float hp)||!a.Scene.MaximumHealth.TryValue(out float maximum)||maximum<=0)return;
        var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(a.Handle);if(pawn is not{IsValid:true})return;
        bool? ownGrounded=pawn.Schema is Schema.CCitadelPlayerPawn physical?physical.m_hGroundEntity is{IsValid:true}:null;
        var grounded=WaveFrontDefinition.Grounded(LanePositioning.Troops(frame),ApprovedGroundMovement.ClassifierReference).ToArray();
        var allies=frame.AdmittedEntities.Where(e=>e.Kind=="AlliedHero"&&e.Team==a.Team&&e.Alive==true).ToArray();
        var supportAllies=EndingSupportEnabled?allies.Select(e=>new EndingSupportAlly(new(new(e.Handle),new(1),a.UtilityMatch),e.Team,World(e.Position),e.Alive)).ToArray():Array.Empty<EndingSupportAlly>();
        var enemies=frame.AdmittedEntities.Where(e=>e.Kind=="EnemyHero"&&e.Alive==true).ToArray();
        var structures=frame.AdmittedEntities.Where(e=>e.Kind=="Structure"&&e.Team!=a.Team&&e.Alive==true
            &&e.Fields.HasFlag(PolicyField.StructureIdentity)&&e.StructureRole is "guardian" or "walker" or "barrack")
            .Select(e=>new LaneStructure(e.Handle,e.Position,e.Fields.HasFlag(PolicyField.StructureRange)?e.StructureRange:null,e.Lane,e.StructureType,e.StructureRole)).ToArray();
        var situation=new EndingSituation(phase.Envelope,true,a.Team,World(self),hp,maximum,a.Range,a.Dps,
            a.Scene.Threat.TryValue(out float incoming)?incoming:null,allies.Count(e=>Vector3.DistanceSquared(e.Position,self)<=1200*1200));
        var bases=new List<TunedEndingEntry>(16);TunedEndingEntry? mid=null;EndingCandidate direct=default;
        var midMemory=MidBossMemoryFor(a);bool midAdmitted=false;bool urgent=a.UtilityGoals.ThreatOverride||a.HotCancelNative;
        (int Committed,int Enemies) MidCommit(WorldPoint boss)
        {
            var bossV=Vector(boss);var committed=new HashSet<uint>();
            foreach(var ally in allies)if(ally.Handle!=a.Handle&&Vector3.Distance(ally.Position,bossV)<=MidBossUtilityPolicy.CommitRadius)committed.Add(ally.Handle);
            foreach(var other in Actors.Values)
            {
                if(other.Handle==a.Handle||other.Team!=a.Team||!other.Scene.Health.TryValue(out float otherHp)||otherHp<=0)continue;
                // Already committed by our utility, or a healthy teammate grouped with this bot (they can go together).
                bool grouped=other.Scene.MaximumHealth.TryValue(out float otherMax)&&otherMax>0&&otherHp/otherMax>MidBossUtilityPolicy.HealthFloor
                    &&other.Scene.Self.HasValue&&Vector3.Distance(other.Scene.Self.Value,self)<=MidBossUtilityPolicy.GroupRadius;
                if(other.Activity==ActivityKind.MidBoss||grouped)committed.Add(other.Handle);
            }
            return (committed.Count,enemies.Count(e=>Vector3.Distance(e.Position,bossV)<=MidBossUtilityPolicy.CommitRadius));
        }
        MidBossUtilityPolicy.Assessment MidAssess(EndingCandidate c){var k=MidCommit(c.Destination);return MidBossUtilityPolicy.Assess(true,urgent,situation,c,k.Committed,k.Enemies);}
        foreach(var seen in frame.AdmittedEntities)
        {
            if(!seen.Fields.HasFlag(PolicyField.StructureIdentity)||seen.Kind!="Structure"&&seen.Kind!="NeutralUnit"||seen.Team==a.Team
                ||seen.StructureRole is not("barrack" or "shrine" or "patron" or "mid-boss"))continue;
            if(seen.StructureRole=="mid-boss"&&MidBossUtilityEnabled&&seen.Fields.HasFlag(PolicyField.Position))
            {midMemory.Seen(seen.Handle,seen.Team,World(seen.Position),seen.Alive,GlobalVars.TickCount);midAdmitted=true;}
            if(state.RouteRefusals.TryGetValue(seen.Handle,out var refusal)&&GlobalVars.TickCount<refusal.Until)continue;
            if(seen.StructureRole=="mid-boss"&&!MidBossOptionEnabled)continue;
            var raw=seen.Fields.HasFlag(PolicyField.EndingObjective)?seen.EndingObjective:null;
            if(raw!=null)
            {
                if(EndingFinishEnabled)
                {
                    // A currently seen shield/transition must not monopolize every existing sensing slot.
                    // Retry after1s, never infer that the shield subsequently disappeared.
                    if(raw.Damageable==false||raw.Transitioning)state.FinishSightBackoff[seen.Handle]=GlobalVars.TickCount+EndingSightPriority.BlockedProbeRetryTicks;
                    else state.FinishSightBackoff.Remove(seen.Handle);
                }
                var observed=(raw.Phase,raw.AliveState,raw.Damageable,raw.OwnPitEligible,seen.Alive);
                if(!state.NativeStates.TryGetValue(seen.Handle,out var prior)||prior!=observed)
                {
                    state.NativeStates[seen.Handle]=observed;
                    EvidenceJournalWorker.EnqueueDiagnostic("N5_ENDING_NATIVE_OBSERVATION",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,
                        target=seen.Handle,role=seen.StructureRole,raw.Phase,raw.AliveState,raw.Damageable,raw.NotDamageableCause,raw.Transitioning,raw.OwnPitEligible,raw.MidBossDamageWindow,seen.Alive,
                        source="current field-scoped own sight; no inferred phase/kill/claim"});
                }
            }
            var kind=seen.StructureRole switch{"barrack"=>EndingObjectiveKind.BaseGuardian,"shrine"=>EndingObjectiveKind.Shrine,
                "mid-boss"=>EndingObjectiveKind.MidBoss,_=>raw?.Phase==1?EndingObjectiveKind.PatronPit:EndingObjectiveKind.Patron};
            bool ownSeen=seen.Fields.HasFlag(PolicyField.EndingObjective)&&seen.Fields.HasFlag(PolicyField.SelfLineOfFire)&&seen.SelfLineOfFire&&seen.Observer==a.Handle;
            var objective=new EndingObjective(new(new(seen.Handle),new(1),a.UtilityMatch),seen.Team,kind,World(seen.Position),
                seen.Fields.HasFlag(PolicyField.Position),seen.Alive,ownSeen,raw?.Damageable,raw?.Transitioning??false,raw?.OwnPitEligible,
                seen.Fields.HasFlag(PolicyField.VisibleResources)?seen.VisibleHealth:null,raw?.MidBossDamageWindow);
            float range=seen.Fields.HasFlag(PolicyField.StructureRange)?seen.StructureRange??1300:1300;
            bool? tanked=ownSeen&&seen.Fields.HasFlag(PolicyField.VisibleStructureTarget)?seen.StructureTankedByFriendly:null;
            if(tanked==true)tanked=grounded.Count(t=>t.Team==a.Team&&t.Alive&&!t.Dormant&&Vector3.Distance(t.Position,seen.Position)<=Math.Max(1300,range))>=3;
            var target=new EndingTuningObjective(objective,seen.Lane??a.Lane,tanked);
            var candidate=EndingFinishPolicy.Evaluate(EndingFinishEnabled,kind==EndingObjectiveKind.MidBoss?situation with{WeaponRange=Math.Min(a.Range,MidBossFireRules.WorkingRange)}:situation,target);
            candidate=ApplyBaseAssault(a,assault,candidate,objective);
            if(!candidate.Available)continue;
            if(BaseAssaultPolicy.DirectDestination(candidate)||FireStandEnabled&&candidate.Kind is EndingObjectiveKind.Patron or EndingObjectiveKind.PatronPit&&candidate.Reason is not(BaseAssaultPolicy.FocusDefenders or BaseAssaultPolicy.FocusHalvingDefender)){if(!direct.Available||candidate.Score>direct.Score)direct=candidate;continue;}
            var support=EndingSupportPolicy.Assess(EndingSupportEnabled,a.UtilityGoals.ThreatOverride||a.HotCancelNative,situation,candidate,objective,supportAllies);
            var entry=new TunedEndingEntry(candidate,target,seen.Lane,support);
            if(kind==EndingObjectiveKind.MidBoss)
            {
                if(MidBossUtilityEnabled)entry=entry with{Candidate=MidBossUtilityPolicy.Apply(candidate,MidAssess(candidate))};
                if(mid==null||entry.Candidate.Score>mid.Candidate.Score)mid=entry;
            }
            else bases.Add(entry);
        }
        var midUtility=new MidBossUtilityPolicy.Assessment(0,MidBossUtilityEnabled?"NoCandidate":"Disabled");bool midRemote=false;
        if(MidBossUtilityEnabled)
        {
            if(!midAdmitted)midMemory.NotSeenFrom(World(self),GlobalVars.TickCount);
            if(mid==null&&MidBossOptionEnabled&&midMemory.Offerable&&gate.CanOffer(PhaseOption.MidBoss)
                &&!(state.RouteRefusals.TryGetValue(midMemory.Handle,out var midRefusal)&&GlobalVars.TickCount<midRefusal.Until))
            {
                var remembered=midMemory.Objective(a.UtilityMatch);
                var target=new EndingTuningObjective(remembered,a.Lane,null);
                var candidate=EndingFinishPolicy.Evaluate(EndingFinishEnabled,situation with{WeaponRange=Math.Min(a.Range,MidBossFireRules.WorkingRange)},target);
                if(candidate.Available)
                {
                    midUtility=MidAssess(candidate);
                    mid=new TunedEndingEntry(MidBossUtilityPolicy.Apply(candidate,midUtility),target,null,default);midRemote=true;
                }
            }
            else if(mid!=null)midUtility=MidAssess(mid.Candidate with{Score=0});
        }
        bases.Sort((x,y)=>{int c=(y.Candidate.Score+y.Support.Bonus).CompareTo(x.Candidate.Score+x.Support.Bonus);return c!=0?c:x.Candidate.Objective.Id.Value.CompareTo(y.Candidate.Objective.Id.Value);});
        if(EndingFinishEnabled&&GlobalVars.TickCount>=state.NextFinishReceipt)
        {
            state.NextFinishReceipt=GlobalVars.TickCount+64;
            var readiness=bases.Select(e=>new{objective=e.Candidate.Objective.Id.Value,kind=e.Candidate.Kind.ToString(),e.Candidate.Score,e.Candidate.Reason,
                distance=Vector3.Distance(self,Vector(e.Target.Objective.Position)),primaryRange=a.Range,inPrimaryRange=Vector3.Distance(self,Vector(e.Target.Objective.Position))<=a.Range,
                focus=e.Candidate.Focus.HasValue?e.Candidate.Focus.Value.Id.Value:0,fire=e.Candidate.RequestFire,supportPotential=e.Support,
                blocker=EndingFinishPolicy.ReadinessBlocker(situation,e.Target),e.Target.Objective.SeenNow,e.Target.Objective.Alive,e.Target.Objective.Damageable,
                e.Target.Objective.Transitioning,e.Target.Objective.OwnPitEligible,e.Target.Objective.Health,e.Target.GroundedFriendlyWaveTanking}).ToArray();
            EvidenceJournalWorker.EnqueueDiagnostic("N5_ENDING_FINISH",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,
                phase=gate.Phase.ToString(),sightCandidate=state.FinishSightCandidate,ownGrounded,readiness,
                scope="one existing LOS slot reprioritized; candidate ranking only, current own target and fire gates/absolute danger costs remain; no shot or kill credit"});
        }
        var budget=new EndingSnapBudget();var attempts=new List<object>(3);
        var preparedBases=new Dictionary<EntityRef,(PhaseActivityPlan Plan,Action Selected)>();
        bool reserveMid=mid!=null&&gate.CanOffer(PhaseOption.MidBoss);
        bool Safe(Vector3 point,int lane)
        {
            float? lag=null;
            if(LaneGeometryCatalog.Current.TryGetValue(lane,out var path))
            {
                var wave=grounded.Where(t=>t.Team==a.Team&&t.Lane==lane).Select(t=>path.ProjectXY(t.Position,a.Team).Progress).ToArray();
                if(wave.Length>0)lag=wave.Max()-path.ProjectXY(point,a.Team).Progress;
            }
            float? near=allies.Length==0?null:allies.Min(e=>Vector3.Distance(e.Position,point));
            var assessment=PhaseSafeArea.Assess(new(lag,near,null,enemies.Any(e=>Vector3.Distance(e.Position,point)<=1200),null));
            return assessment.State==PhaseSafetyState.Safe&&StructureSafetyRules.MayOccupy(point,hp/maximum,a.Team,grounded,structures)
                &&StructureSafetyRules.MayTraverse(self,point,hp/maximum,a.Team,grounded,structures);
        }
        bool TryOffer(TunedEndingEntry entry,bool isMid)
        {
            var c=entry.Candidate;uint objective=(uint)c.Objective.Id.Value;
            int lane=EndingRouteLanePolicy.Resolve(EndingBaseRouteLaneEnabled,c.Kind,entry.Target.Lane,a.Lane,
                LaneGeometryCatalog.Current.ContainsKey(entry.Target.Lane),LaneGeometryCatalog.Current.ContainsKey(a.Lane));
            bool geometryKnown=LaneGeometryCatalog.Current.TryGetValue(lane,out var path),groundedWaveKnown=false;
            Optional<WorldPoint> wavePoint=default;bool? safe=null;
            if(geometryKnown&&path is not null)
            {
                var front=grounded.Where(t=>t.Team==a.Team&&t.Lane==lane&&t.Alive&&!t.Dormant)
                    .OrderByDescending(t=>path.ProjectXY(t.Position,a.Team).Progress).FirstOrDefault();
                if(front!=null)
                {
                    groundedWaveKnown=true;
                    float progress=Math.Max(0,Math.Min(path.ProjectXY(front.Position,a.Team).Progress-300,path.ProjectXY(Vector(c.Destination),a.Team).Progress-300));
                    var point=path.AtProgress(progress,a.Team);point.Z=front.Position.Z;
                    wavePoint=new(true,World(point));
                    var shortStep=EndingTuningPolicy.BoundWaveStep(World(self),World(point),c.Destination);
                    safe=shortStep.HasValue?Safe(Vector(shortStep.Value),lane):null;
                }
            }
            var route=new{enabled=EndingBaseRouteLaneEnabled,nativeObjectiveLane=entry.NativeObjectiveLane,
                routeLane=lane,fallback=lane!=entry.Target.Lane,geometryKnown,groundedWaveKnown};
            var stage=EndingTuningPolicy.Stage(new(c,World(self),ownGrounded,wavePoint,safe));
            // Mid Boss's existing actual-pit approach is essential to wake it; do
            // not replace that mechanic with a remote lane-wave stand.
            if(isMid&&!stage.RetainOwnStand)
            {
                if(!budget.Spend()){attempts.Add(new{objective,route,reason="MidBossSnapBudget"});return false;}
                int before=a.PhaseOffers.Count;OfferEnding(a,frame,state,c,PhaseOption.MidBoss,ActivityKind.MidBoss);
                bool offered=a.PhaseOffers.Count>before;attempts.Add(new{objective,route,reason="ExistingMidBossPitApproach",offered});return offered;
            }
            if(!stage.Offer){attempts.Add(new{objective,route,kind=c.Kind.ToString(),reason=stage.Reason});return false;}
            Vector3 proposed=Vector(stage.Point),pointGround;
            if(stage.RetainOwnStand)pointGround=self;
            else
            {
                var approved=ApprovedGroundMovement.Resolve(lane,proposed);
                if(approved.PinnedRetreat){attempts.Add(new{objective,route,reason="StageGroundLevelUnknown"});return false;}
                if(!budget.Spend(!isMid&&reserveMid)){attempts.Add(new{objective,route,reason="SharedTwoSnapBudgetOrMidReservation"});return false;}
                proposed=approved.Point;a.Snaps++;
                var snap=Nav.GetNearestPoint(proposed,maxDistance:250,hull:0);
                if(snap is not{} point||!PositionEstimate.Finite(point)||Vector3.Distance(point,proposed)>250)
                {
                    state.RouteRefusals[objective]=(GlobalVars.TickCount+128,"staged ground snap unavailable");
                    attempts.Add(new{objective,route,reason="StageSnapRefused",proposed=World(proposed)});return false;
                }
                pointGround=point;
                if(Vector3.Distance(self,pointGround)>EndingTuningPolicy.MaximumStage+250)
                {attempts.Add(new{objective,route,reason="SnappedStageDisplacementBound"});return false;}
                if(!Safe(pointGround,lane)||ApprovedGroundMovement.RailDistance(lane,pointGround)<=100)
                {attempts.Add(new{objective,route,reason="SnappedStageSafetyOrRailRefused",point=World(pointGround)});return false;}
            }
            if(!StructureSafetyRules.MayOccupy(pointGround,hp/maximum,a.Team,grounded,structures))
            {attempts.Add(new{objective,route,reason="StandStructureSafetyRefused"});return false;}
            var structure=ScoreStructurePoint(a,self,pointGround).Total;
            var hot=HotStoveCost.At(self,pointGround,a.HotView,a.HotProfile);
            var field=MetaBot.Decision.Assessments.Fields.At(pointGround,a.Team,
                System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
            float exposure=field.UnknownThreats==0&&field.ExpectedDamage.TryValue(out float damage)?Math.Max(0,damage)/Math.Max(1,hp)*4:.6f;
            var supported=EndingSupportPolicy.ApplyToPrepared(c,entry.Support,true);
            var support=new{enabled=EndingSupportEnabled,applied=supported.Score!=c.Score,bonus=supported.Score-c.Score,
                allyCount=entry.Support.AllyCount,distance=entry.Support.Distance,healthFraction=entry.Support.HealthFraction,
                radius=EndingSupportPolicy.Radius,maximumBonus=EndingSupportPolicy.MaximumBonus,retreatFloor=SustainedRetreatPolicy.HealthFloor,entry.Support.Reason};
            float? score=EndingTuningPolicy.FinalScore(supported,exposure,structure,hot);
            if(score is not{} value){attempts.Add(new{objective,route,reason="NonfiniteHazardOrScore"});return false;}
            var choice=new PositionChoice(true,0,PositionEstimate.From(pointGround,stage.RetainOwnStand?SourceId.OwnNative:SourceId.NativeRouteSample,estimated:!stage.RetainOwnStand),
                Estimate.From(value,SourceId.Utility,estimated:true),false,EstimateStatus.Estimated,HoldOnly:stage.RetainOwnStand);
            uint focus=c.Focus.HasValue?(uint)c.Focus.Value.Id.Value:0;
            var plan=new PhaseActivityPlan(isMid?PhaseOption.MidBoss:PhaseOption.BaseAssault,isMid?ActivityKind.MidBoss:ActivityKind.BaseAttack,
                choice,focus,c.RequestFire,value,c.Reason,(int)c.Kind);
            Action onSelected=()=>
                {
                    if(isMid)SelectMidBoss(a,objective);
                    int tick=GlobalVars.TickCount;
                    if(state.TunedSelectedTarget==objective&&state.TunedSelectedFire==c.RequestFire&&state.TunedSelectedKind==c.Kind
                        &&state.TunedSelectedRetain==stage.RetainOwnStand&&tick<state.NextTunedSelectedReceipt)return;
                    state.TunedSelectedTarget=objective;state.TunedSelectedFire=c.RequestFire;state.TunedSelectedKind=c.Kind;
                    state.TunedSelectedRetain=stage.RetainOwnStand;state.NextTunedSelectedReceipt=tick+64;
                    EvidenceJournalWorker.EnqueueDiagnostic("N5_ENDING_SELECTED",new{actor=a.Handle,life=a.Life,tick,decision=a.Decision+1,
                        objective,route,support,kind=c.Kind.ToString(),reason=c.Reason,focus,fire=c.RequestFire,stage.RetainOwnStand,point=World(pointGround),score=value,
                        scope="winning utility callback; not native adoption, shot, HP loss or victory"});
                };
            bool registered=isMid&&OfferPhasePlan(a,plan,onSelected,UtilityWinnerLabel.End(c.Action,c.Kind));
            if(!isMid)preparedBases[c.Objective]=(plan,onSelected);
            attempts.Add(new{objective,route,support,kind=c.Kind.ToString(),action=c.Action.ToString(),reason=stage.Reason,registered,prepared=!isMid,entry.Target.GroundedFriendlyWaveTanking,
                rawTuned=c.Score,structureCost=float.IsFinite(structure)?(float?)structure:null,hotStoveCost=float.IsFinite(hot)?(float?)hot:null,
                exposureCost=exposure,finalScore=value,proposed=World(proposed),ground=World(pointGround),stage.RetainOwnStand,focus,fire=c.RequestFire});
            return registered||!isMid;
        }
        // Fix H: a plinth/curse-wave destination outranking every staged base offer replaces them.
        if(direct.Available&&(bases.Count==0||direct.Score>=bases[0].Candidate.Score+bases[0].Support.Bonus)&&OfferBaseAssaultDirect(a,direct))bases.Clear();
        var ranked=bases.Select(e=>e.Candidate with{Score=e.Candidate.Score+e.Support.Bonus}).ToArray();
        bool hasBase=EndingTuningPolicy.BestBaseAlternatives(ranked,c=>
        {
            if(!TryOffer(bases.First(e=>e.Candidate.Objective==c.Objective),false))return null;
            return preparedBases[c.Objective].Plan.Score;
        },out var chosen);
        bool baseRegistered=hasBase&&OfferPhasePlan(a,preparedBases[chosen.Objective].Plan,preparedBases[chosen.Objective].Selected,UtilityWinnerLabel.End(chosen.Action,chosen.Kind));
        bool midRegistered=reserveMid&&TryOffer(mid!,true);
        uint bestRaw=bases.Count>0?(uint)bases[0].Candidate.Objective.Id.Value:0;
        if(MidBossUtilityEnabled&&GlobalVars.TickCount>=state.NextMidUtilityReceipt)
        {
            state.NextMidUtilityReceipt=GlobalVars.TickCount+64;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_MID_BOSS_UTILITY",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,decision=a.Decision+1,
                phase=gate.Phase.ToString(),canOffer=gate.CanOffer(PhaseOption.MidBoss),memoryKnown=midMemory.Known,memoryHandle=midMemory.Handle,
                memoryAlive=midMemory.Alive,memoryAbsent=midMemory.Absent,memorySeenTick=midMemory.SeenTick,admittedNow=midAdmitted,remote=midRemote,
                candidate=mid?.Candidate.Available==true,score=mid?.Candidate.Score,commit=mid is null?null:(object)new{MidCommit(mid.Candidate.Destination).Committed,MidCommit(mid.Candidate.Destination).Enemies},action=mid?.Candidate.Action.ToString(),bonus=midUtility.Bonus,midUtility.Reason,
                midRegistered,scope="offer and registration only; selection is ENDING_SELECTED/UTILITY_WINNER; fire stays on the native window/pit/range lease"});
        }
        if(GlobalVars.TickCount>=state.NextReceipt||state.LastObjective!=bestRaw)
        {
            state.NextReceipt=GlobalVars.TickCount+64;state.LastObjective=bestRaw;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_ENDING_OPTIONS",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,decision=a.Decision+1,
                phase=gate.Phase.ToString(),considered=bases.Count+(mid==null?0:1),baseOffer=bases.Count>0?bases[0].Candidate:default,
                midOffer=mid?.Candidate??default,baseSupportPotential=bases.Count>0?bases[0].Support:default,
                baseRankScore=bases.Count>0?(float?)(bases[0].Candidate.Score+bases[0].Support.Bonus):null,endingTuning=true,scope="pre-route best offers, not registration or selection; see ENDING_TUNING and ENDING_SELECTED"});
            EvidenceJournalWorker.EnqueueDiagnostic("N5_ENDING_TUNING",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,decision=a.Decision+1,
                phase=gate.Phase.ToString(),endingSupport=EndingSupportEnabled,baseCandidates=bases.Count,baseRegistered,midRegistered,registeredBaseOffer=baseRegistered?(uint?)chosen.Objective.Id.Value:null,
                snapQueries=budget.Used,maximumSnapQueries=EndingSnapBudget.Maximum,ownGrounded,
                attempts=attempts.ToArray(),scope="staged/registered offers, not utility selection or physical success; absolute structure/hot-stove/exposure costs preserved; ordinary escape remains"});
        }
    }
}
