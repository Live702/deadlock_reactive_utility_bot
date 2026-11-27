using DeadworksManaged.Api;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Fixtures;
using MetaBot.Decision.Motor;
using MetaBot.Model;

internal static partial class LeashingNativeController
{
    // n1 run74: motor fallback only; default OFF, utility goal and aim remain unchanged.
    private static readonly bool OwnNullLegDelegationEnabled=Environment.GetEnvironmentVariable("N5_OWN_NULL_LEG_DELEGATION")=="1";

    private static bool DelegateNullLeg(Actor a,CCitadelPlayerPawn pawn,in LeashCommand intent,bool fresh,ref bool hotOrderCancelled)
    {
        bool wanted=OwnNullLegDelegationEnabled&&a.Executor==LeashMovementExecutor.Ours&&fresh&&a.OwnRouteNullShortLeg
            &&intent.MoveRequested&&!intent.HoldOnly&&intent.Stand.HasValue&&intent.Epoch==a.Port.Parameters.Epoch
            &&pawn.BotBrain is{IsValid:true};
        if(!wanted){EndNullLegDelegation(a,"ApprovedLegOrAuthorityChanged");return false;}
        bool replaced=a.OwnNullLegDelegated&&(a.OwnNullLegLife!=a.Life||a.OwnNullLegEpoch!=intent.Epoch);
        if(replaced)EndNullLegDelegation(a,"GoalChanged");
        bool starting=!a.OwnNullLegDelegated;
        if(starting)a.NativeFacingOrder.Clear();
        // This is the same actual native handoff as the Valve-executor arm, not an OWN route outcome.
        hotOrderCancelled|=ReleaseStopForReplacement(a,pawn,intent,nativeHandoff:true);
        var reason=a.NativeFacingOrder.Update(a.Life,pawn.BotBrain!.EntityHandle,pawn.Position,intent.Stand.Value,GlobalVars.CurTime);
        string request="RetainNativeMove";
        if(reason!=MoveOrderReason.None)
            request=ValveAimResearchAdapter.RequestValveMove(pawn,intent.Stand.Value,run:true,tolerance:40);
        a.OwnNullLegDelegated=true;a.OwnNullLegLife=a.Life;a.OwnNullLegEpoch=intent.Epoch;a.OwnNullLegFrame=GlobalVars.TickCount;
        if(starting||reason==MoveOrderReason.Stall)
            EvidenceJournalWorker.EnqueueDiagnostic("N5_OWN_NULL_LEG_DELEGATION",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,
                tick=GlobalVars.TickCount,time=GlobalVars.CurTime,transition=starting?"Start":"Retry",reason="NullShortLeg",epoch=intent.Epoch,
                goal=new{x=intent.Stand.Value.X,y=intent.Stand.Value.Y,z=intent.Stand.Value.Z},request,
                scope="same utility goal handed to existing Valve MoveTo; native axes retained, no view/aim/utility change; arrival and physical progress unproved"});
        return true;
    }
    private static void EndNullLegDelegation(Actor a,string reason)
    {
        if(!a.OwnNullLegDelegated)return;
        a.OwnNullLegDelegated=false;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_OWN_NULL_LEG_DELEGATION",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,
            tick=GlobalVars.TickCount,time=GlobalVars.CurTime,transition="Stop",reason="NullShortLeg",releaseReason=reason,delegatedLife=a.OwnNullLegLife,epoch=a.OwnNullLegEpoch,
            scope="executor fallback released; existing Hold/cancel/replacement owns native requests, no independent Stop"});
    }
    private static bool NullLegCommandCurrent(Actor a,in ScalarCommandIntent intent,int tick,bool running)
        =>OwnNullLegDelegationEnabled&&a.Executor==LeashMovementExecutor.Ours&&a.OwnNullLegDelegated&&running
            &&a.OwnNullLegLife==a.Life&&a.OwnNullLegEpoch==a.Port.Parameters.Epoch
            &&a.Port.Command.Actor==a.Handle&&!a.Port.Command.HoldOnly&&a.Port.Command.MoveRequested
            &&a.Port.Command.Epoch==a.OwnNullLegEpoch&&a.Port.Command.Tick==a.OwnNullLegFrame
            &&intent.Fresh(tick)&&intent.DecisionTick==a.OwnNullLegFrame&&tick>=a.OwnNullLegFrame&&tick-a.OwnNullLegFrame<=1;
}
