using System.Numerics;
using Bot.Contracts;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
namespace MetaBot.Perception.Legacy;

// Private migration seam, NOT a Bot.Contracts message. Preserve legacy values
// for step2; step5 replaces executed-route knowledge with common assessments.
#pragma warning disable CS0618
[Obsolete("Remove in plan step5: legacy backend-private route contribution, not a public corridor contract.")]
internal sealed record LegacyRouteContribution(EntityId Actor,Generation Life,EngineTick Captured,
    bool HasRemainingRoute,WorldPoint RequestedGoal,OwnedValues<WorldPoint> RemainingWaypoints);

internal interface ILegacyFocusReader<TContext>
{
    bool TryRead(uint focus,in TContext context,ref uint chosen,out LeashTarget target);
}

internal sealed class LegacyPerceptionFacade
{
    // Same copied admitted hazards and candidate chord for every executor. This does
    // not claim visibility, path routability, known-safe travel or damage in HP.
    internal StructureDangerTerms AssessCandidateChord(Vector3 start,Vector3 end,
        ReadOnlySpan<StructureHazard> hazards,StructureDangerProfile profile)
    {
        StructureDangerTerms terms=default;
        foreach(ref readonly var hazard in hazards)terms+=StructureDanger.Score(start,end,hazard,profile);
        return terms;
    }
    private LegacyRouteContribution? route;
    // The current outcome is an explicit input: callers cannot accidentally
    // assess the previous Plan by publishing after assessment.
    internal float AssessRoute(LegacyRouteContribution report,EntityId actor,Generation life,EngineTick tick,Vector3 start,
        ReadOnlySpan<StructureHazard> hazards,StructureDangerProfile profile)
    {
        route=null;
        if(report.Actor!=actor||report.Life!=life||report.Captured!=tick)return 0;
        var r=route=report;
        if(!r.HasRemainingRoute)return 0;
        float risk=0;var from=start;
        foreach(var p in r.RemainingWaypoints.AsSpan())
        {
            var to=new Vector3(p.X,p.Y,p.Z);float segment=0;
            foreach(ref readonly var hazard in hazards)
            {var t=StructureDanger.Score(from,to,hazard,profile);segment+=t.GuardianPath+t.StompPath+t.MeleePath+t.RangedPath;}
            risk=MathF.Max(risk,segment);from=to;
        }
        return risk;
    }
    internal float ContributionAt(Vector3 end,float matchDistance,float assessedRisk)
    {
        // Zero is the ABSENCE OF THIS LEGACY ADDITIONAL TERM, not known-safe travel.
        if(route is not{HasRemainingRoute:true} r)return 0;
        var goal=r.RequestedGoal;
        return Vector3.Distance(end,new(goal.X,goal.Y,goal.Z))<=matchDistance?assessedRisk:0;
    }
    internal void RefreshFocus<TContext>(LeashScene scene,ActivityKind activity,uint focus,int tick,
        in TContext context,ILegacyFocusReader<TContext> reader,ref uint chosen)
    {
        scene.Tick=tick;scene.SetTargets([]);
        if(activity==ActivityKind.RetreatHeal||focus==0)return;
        if(!reader.TryRead(focus,in context,ref chosen,out var target))return;
        Span<LeashTarget> targets=stackalloc LeashTarget[1];targets[0]=target;scene.SetTargets(targets);
    }
}
#pragma warning restore CS0618
