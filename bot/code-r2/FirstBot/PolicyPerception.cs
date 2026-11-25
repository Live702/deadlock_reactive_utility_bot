using System.Diagnostics;
using System.Text;
using System.Security.Cryptography;
using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.Model;
// The only native-entity -> policy entry point. Self, static map geometry, and public
// native objective-death events have explicit separate authority; no implicit team vision.
public sealed class PolicyPerception : N5PluginBase
{
    public override string Name=>"PolicyPerception";
    private static readonly PerceptionAudit Audit=new();
    private static readonly List<double> Costs=new();
    private static float _nextFlush;
    private static StreamWriter? AuditJournal;
    private static long AuditSequence;
    private static long _rejectedTotal;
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
        Flush();
        var timer=Stopwatch.StartNew();
        var facts=new List<ObservedEntity>{new(pawn.EntityHandle,pawn.TeamNum,pawn.Position,"Self",Alive:pawn.IsAlive,
            Lane:NativeBotLane.Read(pawn))};
        if(consumer=="engagement-score") facts[0]=NativeHeroKnowledge.EnrichSelf(pawn,facts[0]);
        var visibility=new Dictionary<uint,VisibilityEvidence>();
        foreach(var entity in entities.Where(e=>e!=null && e.IsValid && e.EntityHandle!=pawn.EntityHandle).DistinctBy(e=>e.EntityHandle))
        {
            try
            {
                var observed=NativeTargetFacts.Observe(entity,pawn.TeamNum);
                visibility[entity.EntityHandle]=requireSelfShot?TeamKnowledge.ObserveAction(pawn,entity,consumer):TeamKnowledge.Observe(pawn,entity,observed,consumer);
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
        var frame=Audit.Issue(PerceptionBoundary.Project(new(GlobalVars.CurTime,facts),pawn.EntityHandle,visibility,.25f),consumer);
        // Record the complete set a consumer may inspect, even when it ultimately selects no target.
        if(!Audit.Use(frame,consumer,frame.AdmittedEntities.Select(e=>e.Handle).Append(frame.Self.Handle),GlobalVars.CurTime))
        { _rejectedTotal++;throw new InvalidOperationException("Perception audit refused policy frame."); }
        Costs.Add(timer.Elapsed.TotalMilliseconds);
        return frame;
    }
    internal static bool Use(PolicyFrame frame,string consumer,params uint[] handles)
    {
        bool allowed=Audit.Use(frame,consumer,handles,GlobalVars.CurTime);
        if(!allowed) _rejectedTotal++;
        return allowed;
    }
    internal static void Flush(bool force=false)
    {
        if(!force && GlobalVars.CurTime<_nextFlush && Costs.Count<256) return;
        _nextFlush=PeriodicWorkSchedule.Next(GlobalVars.CurTime,1,.875f);
        var records=Audit.Drain();
        if(records.Count==0) return;
        string payload=JsonSerializer.Serialize(new{time=GlobalVars.CurTime,records,
            rejectedTotal=_rejectedTotal,rejectedFieldReads=records.SelectMany(r=>r.FieldReads).Where(r=>!r.Allowed).Sum(r=>r.Count),producerCost=CostStatistics.Summarize(Costs),transport="complete hash-verified JSONL audit, not a full console line",
            producer="minimap allies + USER-confirmed team-shared enemy vision policy; developer ally-LOS-union producer; native fog delivery unverified",visionBudget=TeamKnowledge.Counters(),scope="admitted references offered to each consumer, plus explicit target-use checks; raw class/range prefilters select admission-check candidates ONLY, not policy knowledge or absence proof; raw diagnostics are separate; static geometry and native objective-death events labelled separately"});
        if(AuditJournal==null)
        {
            string path=Environment.GetEnvironmentVariable("N5_POLICY_AUDIT_FILE")??throw new InvalidOperationException("Perception audit journal required");
            AuditJournal=new(new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.Read),new UTF8Encoding(false)){AutoFlush=true};
        }
        string sha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();
        AuditJournal.WriteLine(JsonSerializer.Serialize(new{sequence=++AuditSequence,sha256,payload}));
        Console.WriteLine("N5_PERCEPTION_AUDIT_MARKER "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,sequence=AuditSequence,sha256,recordCount=records.Count}));
        Costs.Clear();
    }
    protected override void OnCheckTransmitCore(CheckTransmitEvent e)=>TeamKnowledge.RecordTransmit(e);
    protected override void OnEntityDeletedCore(EntityDeletedEvent e)=>TeamKnowledge.Remove(e.Entity.EntityHandle);
    protected override void OnGameFrameCore(bool simulating,bool firstTick,bool lastTick){if(simulating && GlobalVars.IsValid) Flush();}
    protected override void OnStartupServerCore(){Audit.Drain();Costs.Clear();TeamKnowledge.Clear();ClearObjectives();_nextFlush=0;_rejectedTotal=0;}
    protected override void OnUnloadCore()=>Flush(true);
}
