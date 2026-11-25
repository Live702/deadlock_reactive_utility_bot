using System.Diagnostics;
using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.Model;
// The only native-entity -> policy entry point. Self, static map geometry, and public
// native objective-death events have explicit separate authority; no implicit team vision.
public sealed class PolicyPerception : DeadworksPluginBase
{
    public override string Name=>"PolicyPerception";
    private static readonly PerceptionAudit Audit=new();
    private static readonly List<double> Costs=new();
    private static float _nextFlush;
    private static long _rejectedTotal;
    internal static PolicyFrame Capture(CCitadelPlayerPawn pawn,IEnumerable<CBaseEntity> entities,string consumer,bool requireSelfShot=false)
    {
        Flush();
        var timer=Stopwatch.StartNew();
        var facts=new List<ObservedEntity>{new(pawn.EntityHandle,pawn.TeamNum,pawn.Position,"Self",Alive:pawn.IsAlive,
            Lane:pawn.Controller==null?null:(int)pawn.Controller.AssignedLane)};
        var visibility=new Dictionary<uint,VisibilityEvidence>();
        foreach(var entity in entities.Where(e=>e!=null && e.IsValid && e.EntityHandle!=pawn.EntityHandle).DistinctBy(e=>e.EntityHandle))
        {
            try
            {
                var observed=NativeTargetFacts.Observe(entity,pawn.TeamNum);
                visibility[entity.EntityHandle]=requireSelfShot?TeamKnowledge.ObserveAction(pawn,entity):TeamKnowledge.Observe(pawn,entity,observed);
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
        _nextFlush=GlobalVars.CurTime+1;
        var records=Audit.Drain();
        if(records.Count==0) return;
        Console.WriteLine("N5_PERCEPTION_AUDIT "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,records,
            rejectedTotal=_rejectedTotal,rejectedFieldReads=records.SelectMany(r=>r.FieldReads).Where(r=>!r.Allowed).Sum(r=>r.Count),producerCost=CostStatistics.Summarize(Costs),truncated=false,
            producer="minimap allies + team-shared enemy vision; USER perception pending",visionBudget=TeamKnowledge.Counters(),scope="admitted references offered to each consumer, plus explicit target-use checks; raw diagnostics are separate; static geometry and native objective-death events labelled separately"}));
        Costs.Clear();
    }
    public override void OnCheckTransmit(CheckTransmitEvent e)=>TeamKnowledge.RecordTransmit(e);
    public override void OnEntityDeleted(EntityDeletedEvent e)=>TeamKnowledge.Remove(e.Entity.EntityHandle);
    public override void OnGameFrame(bool simulating,bool firstTick,bool lastTick){if(simulating) Flush();}
    public override void OnStartupServer(){Audit.Drain();Costs.Clear();TeamKnowledge.Clear();_nextFlush=0;_rejectedTotal=0;}
    public override void OnUnload()=>Flush(true);
}
