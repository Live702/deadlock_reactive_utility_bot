using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Decision;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Fixtures;
using MetaBot.Decision.Selection;
internal static partial class LeashingNativeController
{
    // n1-directed J2 experiment. Finite score cost, never a timer/eligibility lock.
    internal static readonly bool DestinationMomentumEnabled=Environment.GetEnvironmentVariable("N5_DESTINATION_MOMENTUM")=="1";
    private static bool UseDestinationMomentum(Actor a)=>DestinationMomentumEnabled&&a.Executor is LeashMovementExecutor.Delegation or LeashMovementExecutor.Valve;
    private static void RememberIssuedDestination(Actor a,Vector3 destination)
    {
        if(!UseDestinationMomentum(a)||!PositionEstimate.Finite(destination))return;
        if(a.CommittedGoal.HasValue&&Vector3.Distance(a.CommittedGoal.Value,destination)<1)return;
        // Own issued request only, NOT engine adherence or a renewed sensing lease.
        a.CommittedGoal=PositionEstimate.From(destination,SourceId.Utility,estimated:true);
        a.DestinationAdoptedAt=GlobalVars.CurTime;a.DestinationActivity=a.Activity;
    }
    private static bool MomentumForPurpose(Actor a,int purpose)
    {
        var activity=purpose==0?ActivityKind.LanePresence:purpose==1?ActivityKind.PressureStructure:ActivityKind.RetreatHeal;
        return purpose!=2&&a.DestinationActivity==activity&&!a.HotView.Active&&GlobalVars.CurTime>=a.MomentumBypassUntil;
    }
}
