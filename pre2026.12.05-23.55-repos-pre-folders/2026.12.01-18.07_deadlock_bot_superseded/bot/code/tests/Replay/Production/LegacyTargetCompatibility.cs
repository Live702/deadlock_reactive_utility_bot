using MetaBot.Decision;
using System.Numerics;
using MetaBot.Model;
using MetaBot.Decision.Activities;
namespace Bot.Replay.Production;
// Compatibility for the frozen pre-L3 actual-hook producer only. Both paths call
// the same current target producer and exact extracted point-range service.
internal static class LeashTargetProducer
{
 internal static LeashTarget? Create(in BeliefEntity fact,int team,in Bot.Contracts.TargetRangeObservation range,int tick,Estimate tank=default,Estimate relativeTtk=default)
  => MetaBot.Decision.Activities.LeashTargetProducer.Create(fact,team,range,tick,tank,relativeTtk);
 internal static LeashTarget? Create(in BeliefEntity fact,int team,Vector3 eye,float observerRange,float primaryRange,int tick,Estimate tank=default,Estimate relativeTtk=default)
  => MetaBot.Decision.Activities.LeashTargetProducer.Create(fact,team,PerceptionRange.ObserveTarget(eye,fact.Position.Value,observerRange,primaryRange),tick,tank,relativeTtk);
}
// Frozen hook and L2 host binding still use the pre-extraction argument form.
internal static class LeashExecutionRules
{
 internal static bool InRange(in Bot.Contracts.PointRangeAssessment observed)=>MetaBot.Decision.Motor.LeashExecutionRules.InRange(observed);
 internal static bool InRange(Vector3 eye,Vector3 point,float range)=>PerceptionRange.InRange(eye,point,range);
}
