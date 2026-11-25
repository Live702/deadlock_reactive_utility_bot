using System.Numerics;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.Model;
public sealed class EngagementObserver : N5PluginBase
{
    public override string Name=>"EngagementObserver";
    internal sealed record Snapshot(long Id,float Time,uint Actor,uint Target,EngagementDecision Decision);
    internal sealed record OwnAssessment(float Time,long Frame,Interval Readiness,int UnknownThreats);
    private static readonly Dictionary<uint,OwnAssessment> Own=new();
    internal static OwnAssessment? Assessment(uint actor)=>Own.TryGetValue(actor,out var a) && GlobalVars.CurTime>=a.Time && GlobalVars.CurTime-a.Time<=1.25f?a:null;
    private static readonly Dictionary<(uint Actor,uint Target),Snapshot> Latest=new();
    private static readonly Dictionary<(uint Actor,uint Target),(string Hash,long InputId)> LoggedInputs=new();
    private static long _sequence;private float _next;
    private readonly Queue<uint> _pending=new();
    private CBaseEntity[] _heroes=[];
    private static readonly JsonSerializerOptions Json=new(){IncludeFields=true};
    internal static Snapshot? Decision(uint actor,uint target)=>Latest.TryGetValue((actor,target),out var s) && GlobalVars.CurTime>=s.Time && GlobalVars.CurTime-s.Time<=1.25f?s:null;
    internal static void Remove(uint actor){Own.Remove(actor);foreach(var k in Latest.Keys.Where(k=>k.Actor==actor || k.Target==actor).ToArray()){Latest.Remove(k);LoggedInputs.Remove(k);}}
    internal static void ClearActors(){Latest.Clear();Own.Clear();LoggedInputs.Clear();}
    protected override void OnStartupServerCore(){ClearActors();SharedRouteEstimates.Clear();_sequence=0;_next=0;_pending.Clear();_heroes=[];}
    protected override void OnUnloadCore()=>SharedRouteEstimates.Flush();
    protected override void OnEntityDeletedCore(EntityDeletedEvent e)=>Remove(e.Entity.EntityHandle);
    protected override void OnGameFrameCore(bool simulating,bool firstTick,bool lastTick)
    {
        if(!simulating || !GlobalVars.IsValid || !GameRules.IsValid) return;
        if(GlobalVars.CurTime>=_next)
        {
            _next=PeriodicWorkSchedule.Next(GlobalVars.CurTime,1,.03125f);
            _heroes=Entities.ByClass<CCitadelPlayerPawn>().Cast<CBaseEntity>().ToArray();
            if(_pending.Count>0) Console.WriteLine("N5_ENGAGEMENT_SCHEDULE_DELAY "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,pending=_pending.Count}));
            else foreach(uint handle in BotOwnership.Snapshot())_pending.Enqueue(handle);
        }
        for(int actorIndex=0;actorIndex<1 && _pending.TryDequeue(out uint actor);actorIndex++)
        {
            if(!BotOwnership.IsInitialized(actor)) continue;
            var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(actor);if(pawn is not {IsValid:true,IsAlive:true}) continue;
            var pass=Stopwatch.StartNew();
            try
            {
                // This raw range prefilter only chooses admission-check candidates, never policy facts or an absence proof.
                var position=pawn.Position;
                var candidates=_heroes.Where(h=>h.IsValid && h.EntityHandle!=actor && (h.TeamNum==pawn.TeamNum || Vector3.DistanceSquared(h.Position,position)<=2500*2500)).ToArray();
                if(!candidates.Any(h=>h.TeamNum!=pawn.TeamNum))
                {
                    var selfFrame=PolicyPerception.Capture(pawn,[],"engagement-score");
                    if(selfFrame.Self.Hero is{} self)
                        Own[actor]=new(GlobalVars.CurTime,selfFrame.AuditId,EngagementScore.Readiness(self.Resources,HeroWeightProfiles.Get(self.HeroId)),selfFrame.UnknownEnemyHeroCandidates);
                    Console.WriteLine("N5_ENGAGEMENT_SKIPPED "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,tick=GlobalVars.TickCount,actor,
                        reason="no raw enemy-hero candidate in bounded discovery scope; self-readiness only",scope="not an enemy-absence proof; self admission retained"}));
                    continue;
                }
                var frame=PolicyPerception.Capture(pawn,candidates.Concat(LaningController.Candidates(pawn).Where(e=>!e.Is<CNPC_Trooper>())) ,"engagement-score");
                if(frame.Self.Hero==null) continue;
                var all=frame.AdmittedEntities.Prepend(frame.Self).Where(e=>(e.Handle==frame.Self.Handle || e.Kind is "EnemyHero" or "AlliedHero") && e.Hero!=null && e.Alive==true).ToArray();
                var profiles=all.Select(e=>e.Hero!.HeroId).Distinct().ToDictionary(id=>id,HeroWeightProfiles.Get);
                Own[actor]=new(GlobalVars.CurTime,frame.AuditId,EngagementScore.Readiness(frame.Self.Hero.Resources,profiles[frame.Self.Hero.HeroId]),frame.UnknownEnemyHeroCandidates);
                Console.WriteLine("N5_ENGAGEMENT_CONTEXT "+JsonSerializer.Serialize(new{actor,assessment=Own[actor],self=frame.Self.Hero,
                    ownWeights=profiles[frame.Self.Hero.HeroId],sourceFrame=frame.AuditId,source="self 007 and provisional scoreboard inputs; typed scoped frame"},Json));
                foreach(var target in all.Where(e=>e.Team!=frame.Self.Team && e.Kind=="EnemyHero"))
                {
                    var arrivals=new Dictionary<uint,ArrivalEstimate>();
                    foreach(var hero in all)
                    {
                        if(hero.Handle==target.Handle || Vector3.Distance(hero.Position,target.Position)<=600)
                        {arrivals[hero.Handle]=new(hero.Handle,0,Interval.Known(0),"already inside developer 600-unit engagement radius; no movement required");continue;}
                        var route=SharedRouteEstimates.Get(actor,frame.Self.Team,hero.Handle,target.Handle,hero.Position,target.Position);
                        float speed=profiles[hero.Hero!.HeroId].MoveSpeed;
                        arrivals[hero.Handle]=route.Length is not {} length?new(hero.Handle,null,null,route.Reason):
                            new(hero.Handle,length,new(length/(speed*1.25f),length/(speed*.75f)),"shared native route estimate anchored at "+route.RecordedAt+" / per-hero developer speed +/-25%; stale endpoints labelled, no movement-ability prediction");
                    }
                    var structureSupport=StructureSupport.Evaluate(frame,target.Handle,arrivals,profiles[frame.Self.Hero.HeroId].ArrivalHorizon);
                    var decision=EngagementScore.Evaluate(frame,target.Handle,profiles,arrivals,frame.UnknownEnemyHeroCandidates,structureSupport.Bonus);
                    var snapshot=new Snapshot(++_sequence,GlobalVars.CurTime,actor,target.Handle,decision);Latest[(actor,target.Handle)]=snapshot;
                    var inputs=all.Select(e=>new{e.Handle,e.Team,e.Position,e.Hero}).ToArray();
                    var canonical=new{inputs,profiles,structureSupport,decision.Action,decision.DecisionQuantile,
                        arrivals=arrivals.OrderBy(p=>p.Key).Select(p=>new{p.Key,p.Value.RouteLength,p.Value.Seconds}).ToArray()};
                    string hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(canonical,Json))));
                    var key=(actor,target.Handle);bool changed=!LoggedInputs.TryGetValue(key,out var prior) || prior.Hash!=hash;
                    if(changed)
                    {
                        LoggedInputs[key]=(hash,snapshot.Id);
                        Console.WriteLine("N5_ENGAGEMENT_DECISION "+JsonSerializer.Serialize(new{snapshot,sourceFrame=frame.AuditId,
                            inputsFingerprint=hash,inputs,profiles,structureSupport,authority=HeroWeightProfiles.Authority,
                            scope="per-side power quantiles; full inputs on change; repeated decisions reference unchanged inputs; candidate scope is not global absence proof"},Json));
                    }
                    Console.WriteLine("N5_ENGAGEMENT_DECISION_SUMMARY "+JsonSerializer.Serialize(new{snapshot.Id,snapshot.Time,actor,target=target.Handle,
                        inputsId=LoggedInputs[key].InputId,inputsFingerprint=hash,changed,sourceFrame=frame.AuditId,
                        decision.Action,decision.Reason,decision.Ratio,decision.PostureAdvantage,decision.AllyQuantilePower,decision.EnemyQuantilePower,decision.DecisionQuantile,decision.DecisionMargin}));
                }
            }
            catch(Exception ex){Remove(actor);Console.WriteLine("N5_ENGAGEMENT_UNKNOWN "+JsonSerializer.Serialize(new{actor,error=ex.GetType().Name,ex.Message}));}
            finally{Console.WriteLine("N5_ENGAGEMENT_PASS_COST "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,actor,elapsedMs=pass.Elapsed.TotalMilliseconds,
                tick=GlobalVars.TickCount,scope="one actor per tick; candidate discovery, field-scoped perception, all native route estimates, model and decision logs; first authorized runtime must tune costs"}));}
        }
    }
}
