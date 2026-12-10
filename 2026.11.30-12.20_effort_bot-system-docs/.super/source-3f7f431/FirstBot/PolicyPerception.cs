using System.Diagnostics;
using System.Text;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.Model;
// The only native-entity -> policy entry point. Self, static map geometry, and public
// native objective-death events have explicit separate authority; no implicit team vision.
public sealed class PolicyPerception : N5PluginBase
{
    public override string Name=>"PolicyPerception";
    private static PerceptionAudit Audit=NewAudit();
    private static PerceptionAudit NewAudit()=>new(detail=>EvidenceJournalWorker.EnqueueDiagnostic("N5_PERCEPTION_VIOLATION",detail));
    private static readonly List<double> Costs=new();
    private static int _auditTick=-1;private static float _nextSummary;
    private static string? AuditJournal;
    private static long AuditSequence;
    private static long _rejectedTotal;
    private static int WorldFactsTick=-1,PlanTick=-1;private static uint PlannedActor;
    internal static bool TryPlanActor(uint actor)
    {
        int tick=GlobalVars.TickCount;
        if(PlanTick==tick)return PlannedActor==actor;
        PlanTick=tick;PlannedActor=actor;return true;
    }
    private static readonly Dictionary<(uint Handle,int Team),ObservedEntity> WorldFacts=new();
    private static ObservedEntity SharedWorldFact(CBaseEntity entity,int team)
    {
        int tick=GlobalVars.TickCount;if(WorldFactsTick!=tick){WorldFacts.Clear();WorldFactsTick=tick;}
        var key=(entity.EntityHandle,team);
        if(!WorldFacts.TryGetValue(key,out var fact))WorldFacts[key]=fact=NativeTargetFacts.Observe(entity,team);
        return fact;
    }
    private static readonly List<GuardianDeath> PublicDeaths=new();
    internal static IReadOnlyList<GuardianDeath> ObjectiveDeaths=>PublicDeaths;
    internal static void ClearObjectives()=>PublicDeaths.Clear();
    internal static void PublishObjective(GuardianDeath death)
    {
        if(death.Team is not (2 or 3) || death.Lane is not (1 or 4 or 6) || string.IsNullOrWhiteSpace(death.Evidence)) return;
        if(PublicDeaths.Any(d=>d.Handle==death.Handle)) return;
        PublicDeaths.Add(death);
        Console.WriteLine("N5_PUBLIC_OBJECTIVE_ADMISSION "+JsonSerializer.Serialize(new{death,
            fields=new[]{"identity","team","assigned lane","guardian destroyed"},source="map-public native objective-death event; no position, health, inventory or cooldown grant"}));
    }
    internal static void ReadObjective(uint actor,GuardianDeath death)=>Console.WriteLine("N5_PERCEPTION_PUBLIC_EVENT_READ "+JsonSerializer.Serialize(new{
        actor,death.Handle,death.Time,fields=new[]{"team","assigned lane","guardian destroyed"},source=death.Evidence}));
    private static void ValidateConsumerName(string consumer)
    {
        if(!LeashingNativeController.RuneCollectionFixEnabled)return;
        try{SharedTraceBudget.RequireRegisteredConsumer(consumer);}
        catch(Exception error)
        {
            EvidenceJournalWorker.EnqueueDiagnostic("N5_STARTUP_FAULT",new{plugin="PolicyPerception",stage="ConsumerRegistration",consumer,error.Message,
                scope="unregistered effective source consumer; no quiet zero-quota feature"});
            throw;
        }
    }
    private static void ReportConsumerRegistration()
    {
        bool enabled=LeashingNativeController.RuneCollectionFixEnabled;
        var consumers=PerceptionConsumerRegistry.Effective(enabled);
        if(enabled)PerceptionConsumerRegistry.Validate(consumers); // N5PluginBase emits STARTUP_FAULT and rethrows.
        EvidenceJournalWorker.EnqueueDiagnostic("N5_PERCEPTION_CONSUMER_REGISTRY",new{enabled,
            status=enabled?"ValidatedEffectiveConsumers":"SkippedLegacyOffCompatibility",consumers,
            runeConsumer=RuneSightConsumer.For(enabled),selfOnly="phase-state",weightedConsumers=SharedTraceBudget.RegisteredConsumers.ToArray(),
            globalCap=SharedTraceBudget.GlobalLimit,scope="one startup receipt; no new ray quota; OFF preserves legacy arm"});
    }
    // P5 N5_ADMISSION_RECEIPT (n2 21:55), diagnostic only: per actor, the latest leash-plan capture's enemy-hero visibility
    // verdicts with the reason bits of the checks that failed. Never read by policy.
    internal readonly record struct HeroAdmissionSample(uint Target,int Reasons,bool Visible,float Distance);
    internal static readonly Dictionary<uint,List<HeroAdmissionSample>> LeashPlanHeroAdmission=new();
    internal static readonly bool TankInferredEnabled=Environment.GetEnvironmentVariable("N5_TANK_INFERRED_FROM_WAVE")=="1";
    private static int FriendlyTroopTick=-1;private static readonly Dictionary<int,System.Numerics.Vector3[]> FriendlyTroops=new();
    private static bool InferTanked(CCitadelPlayerPawn pawn,CBaseEntity tower,MetaBot.Model.ObservedEntity observed)
    {
        if(FriendlyTroopTick!=GlobalVars.TickCount)
        {
            FriendlyTroopTick=GlobalVars.TickCount;FriendlyTroops.Clear();
            foreach(var g in Entities.ByClass<CNPC_Trooper>().Where(t=>t.IsValid&&t.IsAlive&&t.TeamNum is 2 or 3).GroupBy(t=>t.TeamNum))
                FriendlyTroops[g.Key]=g.Select(t=>t.Position).ToArray(); // own-team troopers are team-known (minimap)
        }
        if(!FriendlyTroops.TryGetValue(pawn.TeamNum,out var own))return false;
        // n8 06:23: the NPC acquisition range by role (Guardian 700, Walker 1417.32), not the player range / 1300 fallback.
        float range=Bot.Utility.TankInference.NpcAcquireRange(observed.StructureRole);
        if(Bot.Utility.TankInference.AggroOnUsPossible(LeashingNativeController.HitEnemyHeroWithin(pawn,Bot.Utility.TankInference.AggroSwitchSeconds),
            System.Numerics.Vector3.Distance(pawn.Position,tower.Position)))return false;
        return Bot.Utility.TankInference.Tanked(tower.Position,range,pawn.Position,own);
    }
    internal static PolicyFrame Capture(CCitadelPlayerPawn pawn,IEnumerable<CBaseEntity> entities,string consumer,bool requireSelfShot=false)
    {
        ValidateConsumerName(consumer);
        if(!GlobalVars.IsValid || !BotOwnership.IsInitialized(pawn.EntityHandle)) throw new InvalidOperationException("Owned initialized policy actor required.");
        var timer=Stopwatch.StartNew();
        var facts=new List<ObservedEntity>{new(pawn.EntityHandle,pawn.TeamNum,pawn.Position,"Self",Alive:pawn.IsAlive,
            Lane:NativeBotLane.Read(pawn))};
        if(consumer=="engagement-score") facts[0]=NativeHeroKnowledge.EnrichSelf(pawn,facts[0]);
        var observerSensing=TeamKnowledge.Sensing(pawn); // frozen before any target-dependent work
        double observeMs=0,visibilityMs=0;int candidateCount=0;
        var visibility=new Dictionary<uint,VisibilityEvidence>();
        if(TeamKnowledge.AdmissionReceiptEnabled&&consumer=="leash-plan"){if(!LeashPlanHeroAdmission.TryGetValue(pawn.EntityHandle,out var list))LeashPlanHeroAdmission[pawn.EntityHandle]=list=new();list.Clear();}
        foreach(var entity in entities.Where(e=>e!=null && e.IsValid && e.EntityHandle!=pawn.EntityHandle).DistinctBy(e=>e.EntityHandle))
        {
            if(LeashingNativeController.RuneCollectionFixEnabled&&SharedTraceBudget.IsNoRayConsumer(consumer))
            {
                EvidenceJournalWorker.EnqueueDiagnostic("N5_STARTUP_FAULT",new{plugin="PolicyPerception",stage="NoRayConsumer",consumer,
                    reason="self-only producer supplied a remote target; no trace quota granted"});
                throw new InvalidOperationException("Self-only consumer cannot sense remote targets: "+consumer);
            }
            try
            {
                candidateCount++;long stage=Stopwatch.GetTimestamp();
                var observed=SharedWorldFact(entity,pawn.TeamNum);
                observeMs+=Stopwatch.GetElapsedTime(stage).TotalMilliseconds;stage=Stopwatch.GetTimestamp();
                visibility[entity.EntityHandle]=requireSelfShot?TeamKnowledge.ObserveAction(pawn,entity,consumer):TeamKnowledge.Observe(pawn,entity,observed,consumer);
                if(TeamKnowledge.AdmissionReceiptEnabled&&consumer=="leash-plan"&&!requireSelfShot&&observed.Kind=="EnemyHero")
                    LeashPlanHeroAdmission.GetValueOrDefault(pawn.EntityHandle)?.Add(new(entity.EntityHandle,(int)TeamKnowledge.LastObserveReasons,visibility[entity.EntityHandle].State==Visibility.Visible,System.Numerics.Vector3.Distance(pawn.Position,entity.Position)));
                if(LeashingNativeController.RuneOptionEnabled&&observed.Kind=="RunePickup"&&visibility[entity.EntityHandle] is{State:Visibility.Visible,SelfLineOfFire:true} runeSight&&runeSight.Observer==pawn.EntityHandle)
                {
                    visibility[entity.EntityHandle]=runeSight with{Fields=runeSight.Fields|PolicyField.RuneAvailability};
                    if(entity.Schema is DeadworksManaged.Game.Schema.CCitadel_Pickup pickup)
                        observed=observed with{Rune=new(pickup.m_bActive,pickup.m_bInteractive)};
                }
                if(consumer=="leash-plan"&&(observed.Kind=="Structure"||NativeEndingObservation.Enabled&&observed.Kind=="NeutralUnit"&&observed.StructureRole=="mid-boss")&&entity.TeamNum!=pawn.TeamNum)
                {
                    var seenStructure=TeamKnowledge.ObserveAction(pawn,entity,consumer);
                    if(seenStructure.State==Visibility.Visible)visibility[entity.EntityHandle]=seenStructure with {Fields=seenStructure.Fields|(observed.Kind=="Structure"?PolicyFields.MapPublic:PolicyField.StructureIdentity)|PolicyField.VisibleStructureTarget|PolicyField.StructureWindup};
                }
                if(NativeEndingObservation.Enabled&&(observed.Kind=="Structure"||observed.Kind=="NeutralUnit"&&observed.StructureRole=="mid-boss")&&visibility[entity.EntityHandle] is{State:Visibility.Visible,SelfLineOfFire:true} objectiveSight)
                    visibility[entity.EntityHandle]=objectiveSight with{Fields=objectiveSight.Fields|PolicyField.EndingObjective|PolicyField.StructureIdentity|PolicyField.SelfLineOfFire};
                if(consumer=="leash-plan"&&HeroFinisherAdmission.Enabled&&observed.Kind=="EnemyHero"
                    &&visibility[entity.EntityHandle] is{State:Visibility.Visible,SelfLineOfFire:true} heroSight&&heroSight.Observer==pawn.EntityHandle)
                    visibility[entity.EntityHandle]=heroSight with {Fields=heroSight.Fields|PolicyField.ExactHeroResources|PolicyField.VisibleResources};
                if(consumer is "leash-plan" or "native-aim-utility-target")observed=NativeLeashObservation.Enrich(pawn,entity,observed,visibility[entity.EntityHandle]);
                if(StructureHpSight.Enabled&&consumer is "leash-plan" or "native-aim-utility-target"&&observed.Kind=="Structure"&&entity.TeamNum!=pawn.TeamNum)
                {var v=visibility[entity.EntityHandle];observed=StructureHpSight.Apply(pawn.TeamNum,entity.EntityHandle,observed,ref v);visibility[entity.EntityHandle]=v;}
                if(consumer=="leash-plan"&&LeashingNativeController.CampVisibleAttackEnabled&&observed.Kind=="NeutralUnit")
                    LeashingNativeController.RecordCampSensing(pawn.EntityHandle,entity.EntityHandle,visibility[entity.EntityHandle]);
                visibilityMs+=Stopwatch.GetElapsedTime(stage).TotalMilliseconds;
                if(consumer=="engagement-score")
                {
                    var enriched=NativeHeroKnowledge.EnrichRemote(pawn,entity,observed,visibility[entity.EntityHandle]);
                    observed=enriched.Item1;visibility[entity.EntityHandle]=enriched.Item2;
                }
                // N5_TANK_INFERRED_FROM_WAVE: after Enrich (no native target read), only when the tower's target was NOT seen.
                if(TankInferredEnabled&&consumer=="leash-plan"&&observed.Kind=="Structure"&&entity.TeamNum!=pawn.TeamNum&&
                    !visibility[entity.EntityHandle].Fields.HasFlag(PolicyField.VisibleStructureTarget)&&InferTanked(pawn,entity,observed))
                {
                    observed=observed with{StructureTankedByFriendly=true,StructureTargetsSelf=null};
                    visibility[entity.EntityHandle]=visibility[entity.EntityHandle] with{Fields=visibility[entity.EntityHandle].Fields|PolicyField.VisibleStructureTarget,
                        Source=visibility[entity.EntityHandle].Source+"; tank INFERRED (developer prior: >=2 of our troopers inside its NPC range 700/1417 and nearer than us; positions only)"};
                }
                facts.Add(observed with {KnowledgeSource=visibility[entity.EntityHandle].Source});
            }
            catch(Exception ex)
            {
                Console.WriteLine("N5_PERCEPTION_FIELD_UNKNOWN "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,consumer,
                    handle=entity.EntityHandle,reason=ex.GetType().Name,ex.Message,policyInput=false}));
                visibility[entity.EntityHandle]=new(Visibility.Unknown,GlobalVars.CurTime,"native observation failed");
                TeamKnowledge.RecordObservationFailure();
            }
        }
        var raw=new DiagnosticFrame(GlobalVars.CurTime,facts);
        var frame=Audit.Issue(PerceptionBoundary.Project(raw,pawn.EntityHandle,visibility,.25f,observerSensing),consumer,GlobalVars.TickCount,
            PerceptionBoundary.Diagnose(raw,pawn.EntityHandle,visibility,.25f));
        // Record the complete set a consumer may inspect, even when it ultimately selects no target.
        if(!Audit.Use(frame,consumer,frame.AdmittedEntities.Select(e=>e.Handle).Append(frame.Self.Handle),GlobalVars.CurTime))
        { _rejectedTotal++;throw new InvalidOperationException("Perception audit refused policy frame."); }
        double total=timer.Elapsed.TotalMilliseconds;Costs.Add(total);
        if(total>4)Console.WriteLine("N5_PERCEPTION_CAPTURE_COST "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,consumer,candidateCount,observeMs,visibilityMs,total,otherMs=total-observeMs-visibilityMs}));
        return frame;
    }
    internal static PolicyFrame CaptureFiring(CCitadelPlayerPawn pawn,CBaseEntity target,out MetaBot.Decision.Motor.FiringLease proof)
    {
        if(!GlobalVars.IsValid||!BotOwnership.IsInitialized(pawn.EntityHandle))throw new InvalidOperationException("Owned initialized firing actor required");
        var observer=TeamKnowledge.Sensing(pawn); // observer-only, before any target work
        var evidence=LeashFiringAuthority.Observe(pawn,target,out proof);
        var self=new ObservedEntity(pawn.EntityHandle,pawn.TeamNum,pawn.Position,"Self",Alive:pawn.IsAlive);
        var rawFact=SharedWorldFact(target,pawn.TeamNum);
        if(evidence.State==Visibility.Visible&&rawFact.Kind=="Structure")evidence=evidence with {Fields=evidence.Fields|PolicyFields.MapPublic|PolicyField.VisibleStructureTarget|PolicyField.StructureWindup};
        if(NativeEndingObservation.Enabled&&(rawFact.Kind=="Structure"||rawFact.Kind=="NeutralUnit"&&rawFact.StructureRole=="mid-boss")&&evidence is{State:Visibility.Visible,SelfLineOfFire:true})
            evidence=evidence with{Fields=evidence.Fields|PolicyField.EndingObjective|PolicyField.StructureIdentity};
        var fact=NativeLeashObservation.Enrich(pawn,target,rawFact,evidence);
        var raw=new DiagnosticFrame(GlobalVars.CurTime,new[]{self,fact});var visible=new Dictionary<uint,VisibilityEvidence>{{target.EntityHandle,evidence}};
        var frame=Audit.Issue(PerceptionBoundary.Project(raw,pawn.EntityHandle,visible,0,observer),"leash-firing",GlobalVars.TickCount,PerceptionBoundary.Diagnose(raw,pawn.EntityHandle,visible,0));
        bool admitted=frame.AdmittedEntities.Any(e=>e.Handle==target.EntityHandle)&&Audit.Use(frame,"leash-firing",new[]{target.EntityHandle},GlobalVars.CurTime);
        proof=proof with {Admitted=admitted,AdmissionDenial=!admitted&&proof.AdmissionDenial==MetaBot.Decision.Motor.FireDenial.None
            ?MetaBot.Decision.Motor.FireDenial.AdmissionRejected:proof.AdmissionDenial};return frame;
    }
    internal static bool Use(PolicyFrame frame,string consumer,params uint[] handles)
    {
        bool allowed=Audit.Use(frame,consumer,handles,GlobalVars.CurTime);
        if(!allowed) _rejectedTotal++;
        return allowed;
    }
    internal static void Flush(bool force=false)
    {
        if(!EvidenceJournalWorker.Running)return;
        if(!force && GlobalVars.TickCount==_auditTick)return;
        _auditTick=GlobalVars.TickCount;
        long flushStart=Stopwatch.GetTimestamp(),stageStart=flushStart;
        Audit.CompleteBeforeTick(force?GlobalVars.TickCount+1:GlobalVars.TickCount);
        if(!force && GlobalVars.CurTime<_nextSummary)return;
        _nextSummary=PeriodicWorkSchedule.Next(GlobalVars.CurTime,1,0);
        var summary=Audit.TakeSummary();
        double drainMs=Stopwatch.GetElapsedTime(stageStart).TotalMilliseconds;stageStart=Stopwatch.GetTimestamp();
        string payload=JsonSerializer.Serialize(new{time=GlobalVars.CurTime,summary,
            rejectedTotal=_rejectedTotal,violations="every rejected use or field read emitted immediately as N5_PERCEPTION_VIOLATION; counters in summary",producerCost=CostStatistics.Summarize(Costs),transport="complete hash-verified JSONL audit, not a full console line",
            producer="minimap allies + USER-confirmed team-shared enemy vision policy; developer ally-LOS-union producer; native fog delivery unverified",visionBudget=TeamKnowledge.Counters(),scope="admitted references offered to each consumer, plus explicit target-use checks; raw class/range prefilters select admission-check candidates ONLY, not policy knowledge or absence proof; raw diagnostics are separate; static geometry and native objective-death events labelled separately"});
        if(AuditJournal==null)
        {
            string path=Environment.GetEnvironmentVariable("N5_POLICY_AUDIT_FILE")??throw new InvalidOperationException("Perception audit journal required");
            AuditJournal=path;
        }
        double serializeMs=Stopwatch.GetElapsedTime(stageStart).TotalMilliseconds;stageStart=Stopwatch.GetTimestamp();
        byte[] plain=Encoding.UTF8.GetBytes(payload);
        string sha256=Convert.ToHexString(SHA256.HashData(plain)).ToLowerInvariant();
        using var compressed=new MemoryStream();
        using(var gzip=new GZipStream(compressed,CompressionLevel.Fastest,leaveOpen:true))gzip.Write(plain);
        double encodeMs=Stopwatch.GetElapsedTime(stageStart).TotalMilliseconds;stageStart=Stopwatch.GetTimestamp();
        string envelope=JsonSerializer.Serialize(new{sequence=++AuditSequence,sha256,payloadEncoding="gzip-base64",payload=Convert.ToBase64String(compressed.ToArray()),
            scope="once-second counters, running full read-set hash chain, labelled full tick samples modulo64; violations immediate; hash uncompressed UTF8"});
        EvidenceJournalWorker.Enqueue(AuditJournal,envelope,"N5_PERCEPTION_AUDIT_MARKER "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,sequence=AuditSequence,sha256,protocol="counters-chain-sampled64-v1"}));
        double writeMs=Stopwatch.GetElapsedTime(stageStart).TotalMilliseconds;
        if(Stopwatch.GetElapsedTime(flushStart).TotalMilliseconds>5)Console.WriteLine("N5_PERCEPTION_FLUSH_COST "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,sequence=AuditSequence,drainMs,serializeMs,encodeMs,writeMs,plainBytes=plain.Length}));
        Costs.Clear();
    }
    protected override void OnCheckTransmitCore(CheckTransmitEvent e)=>TeamKnowledge.RecordTransmit(e);
    protected override void OnEntityDeletedCore(EntityDeletedEvent e)=>TeamKnowledge.Remove(e.Entity.EntityHandle);
    protected override void OnGameFrameCore(bool simulating,bool firstTick,bool lastTick){if(simulating && GlobalVars.IsValid) Flush();}
    protected override void OnStartupServerCore(){ReportConsumerRegistration();Audit=NewAudit();WorldFacts.Clear();WorldFactsTick=-1;PlanTick=-1;PlannedActor=0;Costs.Clear();TeamKnowledge.Clear();ClearObjectives();_auditTick=-1;_nextSummary=0;_rejectedTotal=0;}
    protected override void OnUnloadCore()=>Flush(true);
}
