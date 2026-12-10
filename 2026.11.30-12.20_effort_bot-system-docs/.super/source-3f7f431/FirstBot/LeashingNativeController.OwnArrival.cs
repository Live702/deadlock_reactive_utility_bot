using DeadworksManaged.Api;
using MetaBot.Decision.Selection;
using MetaBot.Decision.Fixtures;

internal static partial class LeashingNativeController
{
    internal static bool OwnArrivalDiagnosticsEnabled=>Enabled&&OwnArrivalInhibitEnabled&&!LeashAiGuard.Stopped&&!PluginFrameCosts.WindowEnded;

    private static void RecordOwnArrivalFrame(Actor a)
    {
        if(!OwnArrivalDiagnosticsEnabled||a.Executor!=LeashMovementExecutor.Ours)return;
        var point=a.Activity==ActivityKind.PressureStructure?a.Scene.TowerPoint:a.Activity==ActivityKind.RetreatHeal?a.Scene.RetreatPoint:a.Scene.LanePoint;
        float? verticalOffset=a.SelfPoseKnown&&a.Scene.Self.HasValue&&point.Point.HasValue
            ?point.Point.Value.Z-a.Scene.Self.Value.Z:null;
        bool commandReleased=a.OwnArrivalCommandFreshness.CurrentLife==a.Life&&a.OwnArrivalCommandFreshness.Released;
        bool released=a.OwnArrivalFreshness.Released||commandReleased;
        bool changed=a.OwnArrivalLastInhibited!=a.OwnArrivalInhibited||a.OwnArrivalLastReleased!=released;
        a.OwnArrivalLastInhibited=a.OwnArrivalInhibited;a.OwnArrivalLastReleased=released;
        if(!changed&&GlobalVars.CurTime<a.NextOwnArrivalDiagnostic)return;
        a.NextOwnArrivalDiagnostic=GlobalVars.CurTime+1;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_OWN_ARRIVAL_STATE",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,
            tick=GlobalVars.TickCount,time=GlobalVars.CurTime,inhibited=a.OwnArrivalInhibited&&!released,released,frameReleased=a.OwnArrivalFreshness.Released,commandReleased,
            holdRequested=a.Port.Command.HoldOnly,moveRequested=a.Port.Command.MoveRequested,
            intentActor=a.Port.Command.Actor,intentTick=a.Port.Command.Tick,intentEpoch=a.Port.Command.Epoch,
            intentLife=a.OwnArrivalIntentLife,leaseLife=a.OwnArrivalLeaseLife,leaseEpoch=a.OwnArrivalLeaseEpoch,
            staleCalls=a.OwnArrivalFreshness.StaleCalls,staleSeconds=a.OwnArrivalFreshness.StaleSeconds,
            commandStaleCalls=a.OwnArrivalCommandFreshness.StaleCalls,commandStaleSeconds=a.OwnArrivalCommandFreshness.StaleSeconds,
            commandReleaseTransitions=a.OwnArrivalCommandFreshness.ReleaseTransitions,
            staleLimitSeconds=MetaBot.Movement.Legacy.OwnArrivalFreshness.StaleLimitSeconds,
            releaseTransitions=a.OwnArrivalFreshness.ReleaseTransitions,
            a.PendingIntervalCancellation,a.CommonCancellationDeferred,a.CommonCancellationDrained,a.CommonCancellationDropped,
            attemptObservations=a.OwnArrivalAttemptObservations,unknownAttemptPhase=a.OwnArrivalAttemptUnknown,
            jumpObservations=a.OwnArrivalJumpAttempts,mantleObservations=a.OwnArrivalMantleAttempts,innate1Observations=a.OwnArrivalInnate1Attempts,
            verticalOffset,verticalOffsetOver25=verticalOffset.HasValue?(bool?)(MathF.Abs(verticalOffset.Value)>25):null,
            arrivalScope="mechanical25XYZ or explicit common Hold; common goal50XYZ remains utility-owned",
            scope="executor state only; stale input immediately releases OUR axes until fresh; no utility completion or native traversal veto"});
    }

    // Read-only verification of native Jump, Mantle AND Innate1, independent of PB presence.
    // n2's veto stays parked. This is PRE AbilityThink service-mask evidence, not a
    // guarantee that another native consumer or later writer sees the same masks.
    internal static void ObserveOwnArrivalAttempt(AbilityAttemptEvent e)
    {
        if(!OwnArrivalDiagnosticsEnabled)return;
        var controller=e.Controller;
        if(controller is not{IsValid:true}||!Controllers.TryGetValue(controller.EntityHandle,out var seat))return;
        var pawn=controller.GetHeroPawn();
        if(pawn is not{IsValid:true,IsAlive:true}||!Actors.TryGetValue(pawn.EntityHandle,out var a)
            ||a.Controller!=controller.EntityHandle||a.Life!=seat.Life||a.Executor!=LeashMovementExecutor.Ours)return;
        bool current=MetaBot.Movement.Legacy.OwnArrivalInhibit.AttemptFrameIsFresh(a.OwnArrivalObservedTick,GlobalVars.TickCount,
                a.OwnArrivalLeaseLife,a.Life,a.OwnArrivalLeaseEpoch,a.Port.Parameters.Epoch)
            &&a.Port.Command.Actor==a.Handle&&a.Port.Command.Tick==a.OwnArrivalObservedTick
            &&a.Port.Command.Epoch==a.OwnArrivalLeaseEpoch;
        if(!current){a.OwnArrivalAttemptUnknown++;return;}
        if(!a.OwnArrivalInhibited||a.OwnArrivalCommandFreshness.CurrentLife==a.Life&&a.OwnArrivalCommandFreshness.Released)return;
        a.OwnArrivalAttemptObservations++;
        ulong held=(ulong)e.HeldButtons,changed=(ulong)e.ChangedButtons,scroll=(ulong)e.ScrollButtons;
        ulong all=held|changed|scroll;
        ulong monitored=MetaBot.Movement.Legacy.OwnArrivalInhibit.ObservedRecoveryBits(held,changed,scroll);
        if((all&(ulong)InputButton.Jump)!=0)a.OwnArrivalJumpAttempts++;
        if((all&(ulong)InputButton.Mantle)!=0)a.OwnArrivalMantleAttempts++;
        if((all&(ulong)InputButton.Innate1)!=0)a.OwnArrivalInnate1Attempts++;
        bool transition=monitored!=a.OwnArrivalLastAttemptBits;a.OwnArrivalLastAttemptBits=monitored;
        if(!transition&&GlobalVars.CurTime<a.NextOwnArrivalAttemptDiagnostic)return;
        a.NextOwnArrivalAttemptDiagnostic=GlobalVars.CurTime+1;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_OWN_ARRIVAL_ATTEMPT",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,
            tick=GlobalVars.TickCount,time=GlobalVars.CurTime,inhibited=true,current,
            observedFrameTick=a.OwnArrivalObservedTick,observedFrameLag=GlobalVars.TickCount-a.OwnArrivalObservedTick,
            observedLife=a.OwnArrivalLeaseLife,observedEpoch=a.OwnArrivalLeaseEpoch,
            holdRequested=a.Port.Command.HoldOnly,intentEpoch=a.Port.Command.Epoch,intentLife=a.OwnArrivalIntentLife,
            held,changed,scroll,alreadyBlocked=(ulong)e.BlockedButtons,forced=(ulong)e.ForcedButtons,
            observations=a.OwnArrivalAttemptObservations,unknownPhase=a.OwnArrivalAttemptUnknown,
            jumpObservations=a.OwnArrivalJumpAttempts,mantleObservations=a.OwnArrivalMantleAttempts,innate1Observations=a.OwnArrivalInnate1Attempts,
            suppressionRequested=false,scope="pre-AbilityThink raw native masks; Innate1 displacement subtype unproven; any nonzero recovery bit prevents a zero-consumer claim; unknown phase is not zero"});
    }
}
