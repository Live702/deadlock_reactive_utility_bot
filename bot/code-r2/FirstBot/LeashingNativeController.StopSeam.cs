using DeadworksManaged.Api;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Fixtures;
using MetaBot.Movement.Legacy;

internal static partial class LeashingNativeController
{
    private static bool StopSeamEnabled=>HoldDeliveryEnabled||OwnArrivalInhibitEnabled;

    // The only native Stop port used by the combined binding. Entry permission
    // comes from StopOwner; W1 permission comes from its shared-owner retask port.
    // Legacy cancellations still use this port when both experiments are OFF.
    private static void StopNative(CCitadelPlayerPawn pawn)=>pawn.BotBrain!.Stop();

    private static void RequestNoTranslationStop(Actor a,CCitadelPlayerPawn pawn,
        NoTranslationReason reason,bool fresh,bool alreadyStopped=false)
    {
        var owner=a.HoldDelivery.StopOwner;
        if(!fresh||pawn.BotBrain is not {IsValid:true} brain)
        {
            owner.ObserveNoTranslation(a.Handle,a.Life,0,GlobalVars.TickCount,false,reason);
            return;
        }
        if(!owner.ObserveNoTranslation(a.Handle,a.Life,brain.EntityHandle,GlobalVars.TickCount,true,reason))return;
        if(owner.TryClaimEntry())
        {
            bool returned=false;
            try{if(!alreadyStopped)StopNative(pawn);returned=true;}catch(Exception){}
            owner.CompleteEntry(returned,alreadyStopped);
            a.HoldDelivery.StopAttempts++;a.HoldDelivery.CompleteStop(returned,alreadyStopped);
            if(returned)
            {
                a.CommonStopReturnedTick=GlobalVars.TickCount;
                a.CommonStopReturnedInterval=owner.Interval;
                a.HoldDelivery.RecordSharedStopReturned(a.CommonStopReturnedTick);
            }
        }
        a.HoldDelivery.ObserveSharedEntry(owner.EntryReturned,false);
    }

    private static void ReleaseCommonStop(Actor a,StopIntervalRelease reason)
    {
        var owner=a.HoldDelivery.StopOwner;
        // Releasing an old mechanical owner never issues a native request.
        owner.Release(owner.Actor,owner.Life,GlobalVars.TickCount,reason);
    }

    private static void ReleaseStopForReplacement(Actor a,CCitadelPlayerPawn pawn,in LeashCommand intent)
    {
        if(!StopSeamEnabled||!a.HoldDelivery.StopOwner.Active||!intent.MoveRequested||intent.HoldOnly
            ||intent.Actor!=a.Handle||intent.Tick!=GlobalVars.TickCount||intent.Epoch!=a.Port.Parameters.Epoch
            ||!a.SelfPoseKnown||!intent.Stand.HasValue
            ||!MetaBot.Decision.PositionEstimate.Finite(pawn.Position)||!MetaBot.Decision.PositionEstimate.Finite(intent.Stand.Value)
            ||OwnArrivalInhibit.WithinArrival(pawn.Position,intent.Stand.Value,OwnArrivalInhibit.MechanicalRadius,Bot.Contracts.DistanceMetric.SpatialXYZ))return;
        // Call sites are either a nonzero OWN route outcome, or an outside-arrival
        // native handoff. A merely arrived Move never ends the shared interval.
        a.HoldDelivery.ReleaseForMovement(a.Handle,a.Life,GlobalVars.TickCount,
            a.Executor==LeashMovementExecutor.Ours?StopIntervalRelease.Translation:StopIntervalRelease.OutsideArrivalHandoff);
    }

    private static void StampHoldArrivalObservation(Actor a)
    {
        if(!OwnArrivalInhibitEnabled||a.Executor!=LeashMovementExecutor.Ours)return;
        a.OwnArrivalFreshness.Observe(a.Life,GlobalVars.CurTime,a.HoldDelivery.Fresh);
        a.OwnArrivalInhibited=a.HoldDelivery.Fresh;
        a.OwnArrivalObservedTick=GlobalVars.TickCount;
        a.OwnArrivalLeaseLife=a.Life;a.OwnArrivalLeaseEpoch=a.Port.Command.Epoch;
        RecordOwnArrivalFrame(a);
    }
}
