using System.Numerics;
using MetaBot.Model;
using MetaBot.Decision.Motor;
namespace MetaBot.Decision.Activities;
// Inputs are scoped belief facts from the actor's PolicyFrame, never the raw inventory.
// Wave support/rail membership is intentionally not combat-target eligibility.
public static class LeashTargetProducer
{
    public static LeashTarget? Create(in BeliefEntity fact,int team,in Bot.Contracts.TargetRangeObservation range,int tick,
        Estimate tank=default,Estimate relativeTtk=default)
    {
        if(fact.Team==team||!fact.Position.HasValue||!fact.Alive.TryValue(out float alive)||alive<=0||
            !LeashExecutionRules.InRange(range.Observer))return null;
        var cls=fact.Kind switch {EntityKind.Hero=>LeashTargetClass.Hero,EntityKind.Trooper=>LeashTargetClass.Minion,EntityKind.Structure=>LeashTargetClass.Tower,_=>LeashTargetClass.None};
        return cls==LeashTargetClass.None?null:new(fact.Handle,cls,fact.Position,fact.Health,tick,
            LeashExecutionRules.InRange(range.Primary),tank,true,RelativeTtk:relativeTtk);
    }
}
