using System.Numerics;
using System.Diagnostics;
using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.Model;
public sealed class EngagementObserver : DeadworksPluginBase
{
    public override string Name=>"EngagementObserver";
    internal sealed record Snapshot(long Id,float Time,uint Actor,uint Target,EngagementDecision Decision);
    internal sealed record OwnAssessment(float Time,long Frame,Interval Readiness,int UnknownThreats);
    private static readonly Dictionary<uint,OwnAssessment> Own=new();
    internal static OwnAssessment? Assessment(uint actor)=>Own.TryGetValue(actor,out var a) && GlobalVars.CurTime>=a.Time && GlobalVars.CurTime-a.Time<=1.25f?a:null;
    private static readonly Dictionary<(uint Actor,uint Target),Snapshot> Latest=new();
    private static long _sequence;private float _next;
    private static readonly JsonSerializerOptions Json=new(){IncludeFields=true};
    internal static Snapshot? Decision(uint actor,uint target)=>Latest.TryGetValue((actor,target),out var s) && GlobalVars.CurTime>=s.Time && GlobalVars.CurTime-s.Time<=1.25f?s:null;
    internal static void Remove(uint actor){Own.Remove(actor);foreach(var k in Latest.Keys.Where(k=>k.Actor==actor || k.Target==actor).ToArray()) Latest.Remove(k);}
    internal static void ClearActors(){Latest.Clear();Own.Clear();}
    public override void OnStartupServer(){ClearActors();_sequence=0;_next=0;}
    public override void OnEntityDeleted(EntityDeletedEvent e)=>Remove(e.Entity.EntityHandle);
    public override void OnGameFrame(bool simulating,bool firstTick,bool lastTick)
    {
        if(!simulating || !GlobalVars.IsValid || !GameRules.IsValid || GlobalVars.CurTime<_next) return;
        _next=GlobalVars.CurTime+1;
        var heroes=Entities.ByClass<CCitadelPlayerPawn>().Cast<CBaseEntity>().ToArray();
        foreach(uint actor in BotOwnership.Snapshot())
        {
            if(!BotOwnership.IsInitialized(actor)) continue;
            var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(actor);if(pawn is not {IsValid:true,IsAlive:true}) continue;
            var pass=Stopwatch.StartNew();
            try
            {
                // This raw range prefilter only chooses admission-check candidates, never policy facts or an absence proof.
                var candidates=heroes.Where(h=>h.EntityHandle!=actor && (h.TeamNum==pawn.TeamNum || Vector3.DistanceSquared(h.Position,pawn.Position)<=2500*2500));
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
                        var start=Nav.GetNearestPoint(hero.Position);var goal=Nav.GetNearestPoint(target.Position);
                        var path=start==null || goal==null?null:Nav.FindPath(start.Value,goal.Value,hull:0,allowPartial:false);
                        float speed=profiles[hero.Hero!.HeroId].MoveSpeed;
                        arrivals[hero.Handle]=path==null?new(hero.Handle,null,null,"no complete route; arrival unknown"):
                            new(hero.Handle,path.Length,new(path.Length/(speed*1.25f),path.Length/(speed*.75f)),"complete native path / per-hero developer speed +/-25%; no zipline or movement ability prediction");
                    }
                    var structureSupport=StructureSupport.Evaluate(frame,target.Handle,arrivals,profiles[frame.Self.Hero.HeroId].ArrivalHorizon);
                    var decision=EngagementScore.Evaluate(frame,target.Handle,profiles,arrivals,frame.UnknownEnemyHeroCandidates,structureSupport.Bonus);
                    var snapshot=new Snapshot(++_sequence,GlobalVars.CurTime,actor,target.Handle,decision);Latest[(actor,target.Handle)]=snapshot;
                    Console.WriteLine("N5_ENGAGEMENT_DECISION "+JsonSerializer.Serialize(new{snapshot,sourceFrame=frame.AuditId,
                        structureSupport,inputs=all.Select(e=>new{e.Handle,e.Team,e.Position,e.Hero}),profiles,authority=HeroWeightProfiles.Authority,
                        scope="earned net worth + level power proxy; inventory/build inputs logged, independent weights explicitly zero until comparable; unknown readiness intervals retained; candidate radius2500 is not global absence proof"},Json));
                }
            }
            catch(Exception ex){Remove(actor);Console.WriteLine("N5_ENGAGEMENT_UNKNOWN "+JsonSerializer.Serialize(new{actor,error=ex.GetType().Name,ex.Message}));}
            finally{Console.WriteLine("N5_ENGAGEMENT_PASS_COST "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,actor,elapsedMs=pass.Elapsed.TotalMilliseconds,
                scope="candidate discovery, field-scoped perception, all native route estimates, model and decision logs; first authorized runtime must tune costs"}));}
        }
    }
}
