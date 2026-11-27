using System.Text.Json;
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
    internal static JsonElement CoverageWitness(uint actor,JsonElement? feedback)
    {
        var a=Actors[actor];var field=Fields.At(a.Scene.Self.Value,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
        return JsonSerializer.SerializeToElement(new{enabled=PositionValueEnabled(a),a.CommittedGoal,
            ongoing=a.Delegation.MayRetainIncumbent(a.CommittedGoal),retained=a.Positions[8].Point.HasValue,
            commitmentCosts=a.CommitmentCosts.ToArray(),holdAtSelf=a.HoldHistory.Cost(a.Scene.Self.Value,GlobalVars.CurTime,false),
            sceneThreat=a.Scene.Threat,field,proposals=a.Proposals.ToArray(),hazards=a.StructureHazards.Count,feedback},TapeJson.Options);
    }
}
