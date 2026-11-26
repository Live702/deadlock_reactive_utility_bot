using System.Diagnostics;
using System.Numerics;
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
    private static PerceptionAudit NewAudit()=>new(detail=>Console.WriteLine("N5_PERCEPTION_VIOLATION "+JsonSerializer.Serialize(detail)));
    private static readonly List<double> Costs=new();
    private static int _auditTick=-1;private static float _nextSummary;
    private static string? AuditJournal;
    private static long AuditSequence;
    private static string? NearJournal;private static int NearSequence;
    private const int NearObserverCap=24,NearTargetCap=8; //32 fixed-value evidence rows + one summary per lane plan
    private static int NearObserverRows,NearTargetRows,NearObserverOverflow,NearTargetOverflow;
    private static uint NearActor;
    private static void BeginNearPlan(uint actor){NearActor=actor;NearObserverRows=NearTargetRows=NearObserverOverflow=NearTargetOverflow=0;}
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
    internal static PolicyFrame Capture(CCitadelPlayerPawn pawn,IEnumerable<CBaseEntity> entities,string consumer,bool requireSelfShot=false)
    {
        if(!GlobalVars.IsValid || !BotOwnership.IsInitialized(pawn.EntityHandle)) throw new InvalidOperationException("Owned initialized policy actor required.");
        var timer=Stopwatch.StartNew();
        if(consumer=="lane-command")BeginNearPlan(pawn.EntityHandle);
        var facts=new List<ObservedEntity>{new(pawn.EntityHandle,pawn.TeamNum,pawn.Position,"Self",Alive:pawn.IsAlive,
            Lane:NativeBotLane.Read(pawn))};
        if(consumer=="engagement-score") facts[0]=NativeHeroKnowledge.EnrichSelf(pawn,facts[0]);
        double observeMs=0,visibilityMs=0;int candidateCount=0;
        var visibility=new Dictionary<uint,VisibilityEvidence>();
        var observerPosition=facts[0].Position;int observerTeam=pawn.TeamNum;
        foreach(var entity in entities.Where(e=>e!=null && e.IsValid && e.EntityHandle!=pawn.EntityHandle).DistinctBy(e=>e.EntityHandle)
            .OrderBy(e=>{try{var f=SharedWorldFact(e,observerTeam);return NearEnemyAwareness.Priority(f.Kind=="Trooper" && f.Team!=observerTeam,f.Dormant,Vector3.DistanceSquared(observerPosition,f.Position));}catch{return float.PositiveInfinity;}}))
        {
            try
            {
                candidateCount++;long stage=Stopwatch.GetTimestamp();
                var observed=SharedWorldFact(entity,pawn.TeamNum);
                observeMs+=Stopwatch.GetElapsedTime(stage).TotalMilliseconds;stage=Stopwatch.GetTimestamp();
                visibility[entity.EntityHandle]=requireSelfShot?TeamKnowledge.ObserveAction(pawn,entity,consumer):TeamKnowledge.Observe(pawn,entity,observed,consumer);
                visibilityMs+=Stopwatch.GetElapsedTime(stage).TotalMilliseconds;
                if(consumer=="engagement-score")
                {
                    var enriched=NativeHeroKnowledge.EnrichRemote(pawn,entity,observed,visibility[entity.EntityHandle]);
                    observed=enriched.Item1;visibility[entity.EntityHandle]=enriched.Item2;
                }
                facts.Add(observed with {KnowledgeSource=visibility[entity.EntityHandle].Source});
            }
            catch(Exception ex)
            {
                Console.WriteLine("N5_PERCEPTION_FIELD_UNKNOWN "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,consumer,
                    handle=entity.EntityHandle,reason=ex.GetType().Name,ex.Message,policyInput=false}));
                visibility[entity.EntityHandle]=new(Visibility.Unknown,GlobalVars.CurTime,"native observation failed");
            }
        }
        var frame=Audit.Issue(PerceptionBoundary.Project(new(GlobalVars.CurTime,facts),pawn.EntityHandle,visibility,.25f),consumer,GlobalVars.TickCount);
        // Record the complete set a consumer may inspect, even when it ultimately selects no target.
        if(!Audit.Use(frame,consumer,frame.AdmittedEntities.Select(e=>e.Handle).Append(frame.Self.Handle),GlobalVars.CurTime))
        { _rejectedTotal++;throw new InvalidOperationException("Perception audit refused policy frame."); }
        if(consumer=="lane-command" && NearJournal!=null)
        {
            foreach(var fact in facts)
            {
                if(fact.Kind!="Trooper" || fact.Team==observerTeam || Vector3.DistanceSquared(observerPosition,fact.Position)>600*600)continue;
                var evidence=visibility.GetValueOrDefault(fact.Handle);
                bool admitted=false;foreach(var offered in frame.AdmittedEntities)if(offered.Handle==fact.Handle){admitted=true;break;}
                if(NearTargetRows>=NearTargetCap){NearTargetOverflow++;continue;}NearTargetRows++;
                var packet=new Combat028Packet(Combat028PacketKind.NearAdmission,++NearSequence,GlobalVars.TickCount,"unknown",
                    Combat028Identity.FromPacked(pawn.EntityHandle),Combat028Identity.FromPacked(fact.Handle),
                    Source:evidence?.Source??"candidate missing visibility observation",Flag:admitted,
                    AimSample:new(default,default,observerPosition,default,fact.Position),
                    VisibilityState:evidence?.State switch{Visibility.Visible=>"visible",Visibility.Hidden=>"hidden",_=>"unknown"},
                    DormantState:fact.Dormant is{} dormant?(dormant?1:0):-1);
                EvidenceJournalWorker.Enqueue028(NearJournal,in packet);
            }
            if(NearTargetRows+NearObserverRows+NearObserverOverflow+NearTargetOverflow>0)
            {
                var summary=new Combat028Packet(Combat028PacketKind.NearPlanSummary,++NearSequence,GlobalVars.TickCount,"unknown",
                    Combat028Identity.FromPacked(pawn.EntityHandle),null,Amount:NearObserverOverflow,HealthBefore:NearTargetOverflow,
                    RawAttackerIndex:NearObserverRows,RawTargetIndex:NearTargetRows);
                EvidenceJournalWorker.Enqueue028(NearJournal,in summary);
            }
        }
        double total=timer.Elapsed.TotalMilliseconds;Costs.Add(total);
        if(total>4)Console.WriteLine("N5_PERCEPTION_CAPTURE_COST "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,consumer,candidateCount,observeMs,visibilityMs,total,otherMs=total-observeMs-visibilityMs}));
        return frame;
    }
    internal static void RecordNearObserver(uint actor,string consumer,uint observer,uint target,Vector3 eye,Vector3 angles,Vector3 targetPoint,VisibilityEvidence result,bool peripheral,bool cached)
    {
        if(NearJournal==null || consumer!="lane-command")return;
        if(actor!=NearActor || NearObserverRows>=NearObserverCap){NearObserverOverflow++;return;}NearObserverRows++;
        var packet=new Combat028Packet(Combat028PacketKind.NearObserver,++NearSequence,GlobalVars.TickCount,"unknown",
            Combat028Identity.FromPacked(actor),Combat028Identity.FromPacked(target),Source:result.Source,
            DiagnosticOwner:Combat028Identity.FromPacked(observer),Flag:peripheral,DiagnosticOnly:cached,
            AimSample:new(eye,angles,eye,default,targetPoint),VisibilityState:result.State switch{Visibility.Visible=>"visible",Visibility.Hidden=>"hidden",_=>"unknown"},
            NativeClearLOS:result.NativeClearLOS,TraceFraction:result.NativeTraceFraction,StartInSolid:result.NativeStartInSolid,TraceHit:result.NativeTraceHit);
        EvidenceJournalWorker.Enqueue028(NearJournal,in packet);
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
    protected override void OnStartupServerCore(){Audit=NewAudit();NearSequence=0;NearJournal=Environment.GetEnvironmentVariable("N5_FRAME_COST_FILE") is{} path?path.Replace("-frame-costs.jsonl","-near-admission.jsonl"):null;WorldFacts.Clear();WorldFactsTick=-1;PlanTick=-1;PlannedActor=0;Costs.Clear();TeamKnowledge.Clear();ClearObjectives();_auditTick=-1;_nextSummary=0;_rejectedTotal=0;}
    protected override void OnUnloadCore()=>Flush(true);
}
