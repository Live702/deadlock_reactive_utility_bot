using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.Model;
internal static class ProactiveExitObserver
{
    private static readonly Dictionary<uint,float> NextCheck=new();
    internal static void ClearActors()=>NextCheck.Clear();
    internal static void Remove(uint actor)=>NextCheck.Remove(actor);
    internal static void Evaluate(PolicyFrame frame,HeroPhase phase,LaneEnvelope envelope)
    {
        if(phase.Phase!="laning" || GlobalVars.CurTime<NextCheck.GetValueOrDefault(frame.Self.Handle)) return;
        NextCheck[frame.Self.Handle]=GlobalVars.CurTime+1;
        int lane=frame.Self.Lane??-1;
        if(!LaneGeometryCatalog.Current.TryGetValue(lane,out var path)) return;
        var map=frame.AdmittedEntities.Where(e=>e.Kind=="Structure" && e.StructureRole=="guardian" && e.Lane!=null && e.Alive!=null)
            .Select(e=>new GuardianStatus(e.Handle,e.Team,e.Lane!.Value,e.Alive!.Value,"map-public guardian state")).ToList();
        foreach(var death in PolicyPerception.ObjectiveDeaths)
            if(map.All(g=>g.Team!=death.Team || g.Lane!=death.Lane))
            {map.Add(new(death.Handle,death.Team,death.Lane,false,death.Evidence));PolicyPerception.ReadObjective(frame.Self.Handle,death);}
        if(frame.AdmittedEntities.Any(e=>e.Kind=="Structure" && e.Team==frame.Self.Team && e.StructureRole=="unknown-trooper-boss"))
        {Console.WriteLine("N5_PROACTIVE_EXIT_UNKNOWN unrecognized own TrooperBoss; guardian catalogue not trusted");return;}
        var assessment=EngagementObserver.Assessment(frame.Self.Handle);
        var candidates=new List<ProactiveOpportunity>();
        if(assessment!=null && assessment.UnknownThreats==0 && frame.UnknownEnemyHeroCandidates==0 && (frame.UnknownEnemyLaneCandidates?.Values.Sum()??1)==0)
        foreach(var target in frame.AdmittedEntities.Where(e=>e.Kind is "NeutralUnit" or "EnemyHero" && e.Alive==true &&
            path.Project(e.Position,frame.Self.Team).LateralDistance>500 && envelope.FarmSafe(e.Position)))
        {
            var start=Nav.GetNearestPoint(frame.Self.Position);var goal=Nav.GetNearestPoint(target.Position);
            var route=start==null || goal==null?null:Nav.FindPath(start.Value,goal.Value,hull:0,allowPartial:false);
            if(route==null || Vector3.Distance(route.End,goal!.Value)>40) continue;
            float arrival=route.Length/225f; // 300 developer speed with -25% uncertainty, not a native movement ability prediction
            float utility;
            if(target.Kind=="EnemyHero")
            {
                var fight=EngagementObserver.Decision(frame.Self.Handle,target.Handle);
                if(fight?.Decision.Action!="accept") continue;
                utility=MathF.Min(1,(fight.Decision.PostureAdvantage??0)/1.5f)/(1+arrival/ProactiveExit.MaximumArrival);
            }
            else utility=assessment.Readiness.Minimum/(1+arrival/ProactiveExit.MaximumArrival);
            candidates.Add(new(target.Handle,target.Kind,utility,arrival,
                "developer off-lane utility: farm readiness lower bound or 012 quantile advantage/1.5, discounted by 1+ETA/12; no invented camp payout or enemy cooldown"));
        }
        var chosen=candidates.OrderByDescending(o=>o.Utility).FirstOrDefault();
        int lastStanding=1;string? configured=Environment.GetEnvironmentVariable("N5_LAST_GUARDIANS_STANDING");
        if(configured!=null && (!int.TryParse(configured,out lastStanding) || lastStanding<1 || lastStanding>3))
        {Console.WriteLine("N5_PROACTIVE_EXIT_UNKNOWN invalid developer last-standing count; no transition");return;}
        var decision=ProactiveExit.Evaluate(frame.Self.Team,lane,map,chosen,lastStanding);
        bool changed=phase.ObserveProactive(decision);
        Console.WriteLine("N5_PROACTIVE_EXIT_DECISION "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,actor=frame.Self.Handle,lane,sourceFrame=frame.AuditId,
            guardians=map,candidates,decision,changed,assessment,phase.Phase,phase.NextAction,
            coverage="admitted map-public structures plus scoped native death events; unknown local enemy coverage withholds attraction"}));
        if(changed) Console.WriteLine("N5_PHASE_TRANSITION "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,actor=frame.Self.Handle,
            phase.Phase,phase.ExitKind,phase.NextAction,phase.OpportunityTarget,phase.OpportunityKind,sourceFrame=frame.AuditId,
            authority=decision.Authority,threshold=decision.Threshold}));
    }
}
