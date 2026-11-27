using System.Text.Json;
using System.Text.Json.Nodes;
using MetaBot.Decision.Assessments;
using MetaBot.Decision.Positioning;
namespace Bot.Replay.Production;

// Test-only state bridge: actual adapter Update with copied, explicit fixture
// inputs. No goal scoring or actuator simulation is implemented here.
internal static partial class ProductionSubject
{
    internal static JsonElement ApplyCoverageFeedback(uint actor,uint life,CoverageFeedback f)
    {
        if(!Actors.TryGetValue(actor,out var a)||a.Life!=life)throw new MissingAnswer("coverage feedback actor/life");
        var order=a.Delegation.Update(life,f.Brain,f.Epoch,f.Tick,f.Time,f.Self,f.Goal,f.MoveRequested,f.Hold,f.UrgentRevision,f.ThreatOverride);
        return JsonSerializer.SerializeToElement(new{order,completed=f.Goal.HasValue&&a.Delegation.IsCompleted(f.Goal.Value)},TapeJson.Options);
    }
    internal static void ApplyCoverageState(uint actor,uint life,CoverageStateSeed seed)
    {
        if(!Actors.TryGetValue(actor,out var a)||a.Life!=life)throw new MissingAnswer("coverage state actor/life");
        if(seed.Route is{} route)
        {
            if(route.Index<0||route.Index>=route.Waypoints.Length)throw new MissingAnswer("coverage route index");
            a.PathGoal=route.Goal;a.Follower=new(){Index=route.Index,ArriveRadius=route.Arrival,IsFinished=false};
            foreach(var point in route.Waypoints)a.Follower.Path.Waypoints.Add(new(point));
        }
        if(seed.Stomps is{} stomps)foreach(var stomp in stomps)a.SeenStompUntil[stomp.Handle]=stomp.Until;
    }
    internal static JsonElement CoverageWitness(uint actor,JsonElement? feedback,bool detailed=false)
    {
        var a=Actors[actor];var field=Fields.At(a.Scene.Self.Value,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
        var basic=JsonSerializer.SerializeToElement(new{enabled=PositionValueEnabled(a),a.CommittedGoal,
            ongoing=a.Delegation.MayRetainIncumbent(a.CommittedGoal),retained=a.Positions[8].Point.HasValue,
            commitmentCosts=a.CommitmentCosts.ToArray(),holdAtSelf=a.HoldHistory.Cost(a.Scene.Self.Value,GlobalVars.CurTime,false),
            sceneThreat=a.Scene.Threat,field,proposals=a.Proposals.ToArray(),hazards=a.StructureHazards.Count,feedback},TapeJson.Options);
        if(!detailed)return basic;
        var data=JsonNode.Parse(basic.GetRawText())!.AsObject();
        data["routeCost"]="not provided (executor-private term removed)";
        data["candidateChordRisk"]=JsonSerializer.SerializeToNode(a.DangerTerms.Select(t=>t.GuardianPath+t.StompPath+t.MeleePath+t.RangedPath).ToArray(),TapeJson.Options);
        data["nativeRouteTerms"]=JsonSerializer.SerializeToNode(a.DangerTerms.Select(t=>t.NativeRoute).ToArray(),TapeJson.Options);
        data["windups"]=JsonSerializer.SerializeToNode(a.StructureHazards.Select(h=>new{h.Handle,h.Windup}).ToArray(),TapeJson.Options);
        data["plannedTargets"]=JsonSerializer.SerializeToNode(a.Targets.ToArray(),TapeJson.Options);
        return JsonSerializer.SerializeToElement(data,TapeJson.Options);
    }
}
