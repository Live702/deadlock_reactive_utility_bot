using System.Numerics;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Motor;
using MetaBot.Movement.Legacy;

internal static partial class LeashingNativeController
{
    // Default OFF: command delivery is tested offline; persistent native Hold is unsupported.
    private static readonly bool HoldDeliveryEnabled=Environment.GetEnvironmentVariable("N5_HOLD_DELIVERY")=="1";

    private static readonly bool HoldRetaskW1Enabled=Environment.GetEnvironmentVariable("N5_HOLD_RETASK_W1")=="1";

    // Must precede Delegation.Update, Walk, native MoveTo and the facing fallback.
    // The caller continues the independent aim/fire lifecycle after this returns.
    private static bool ApplyHoldFrame(Actor a,CCitadelPlayerPawn pawn,CCitadelUserCmdPB scratch,
        in LeashCommand intent,bool alreadyStopped)
    {
        if(!HoldDeliveryEnabled)return false;
        long started=System.Diagnostics.Stopwatch.GetTimestamp();
        bool wasRequested=a.HoldDelivery.Requested;
        bool requested=a.HoldDelivery.Begin(a.Handle,a.Life,a.Port.Parameters.Epoch,GlobalVars.TickCount,
            intent.Actor,intent.Tick,intent.Epoch,intent.HoldOnly,
            !LeashAiGuard.Stopped&&!PluginFrameCosts.WindowEnded&&pawn.IsValid&&pawn.IsAlive);
        if(!requested)
        {
            if(HoldRetaskW1Enabled&&wasRequested)RecordHoldDelivery(a,pawn,"hold-end",false,null,null,force:true);
            return false;
        }
        if(a.HoldDelivery.Fresh&&a.HoldCancelledEdge!=a.HoldDelivery.Edge)
        {a.Delegation.CancelMovementRequest();a.HoldCancelledEdge=a.HoldDelivery.Edge;}
        if(pawn.BotBrain is{IsValid:true} brain&&a.HoldDelivery.StopOwner.ObserveNoTranslation(
            a.Handle,a.Life,brain.EntityHandle,GlobalVars.TickCount,a.HoldDelivery.Fresh,NoTranslationReason.Hold))
        {
            var owner=a.HoldDelivery.StopOwner;
            if(owner.TryClaimEntry())
            {
                bool returned=false;
                try{if(!alreadyStopped)brain.Stop();returned=true;}catch(Exception){}
                owner.CompleteEntry(returned,alreadyStopped);
                a.HoldDelivery.StopAttempts++;a.HoldDelivery.CompleteStop(returned,alreadyStopped);
                if(returned)a.HoldDelivery.RecordSharedStopReturned(GlobalVars.TickCount);
            }
            a.HoldDelivery.ObserveSharedEntry(owner.EntryReturned,false);
        }
        if(a.HoldDelivery.Fresh)
        {
            var native=ReadHoldNativeState(pawn);
            // n2 22.33: no certified motor/path inactivity witness exists.
            // A schedule name, TASK_WAIT, or Stop return cannot certify idle.
            a.HoldDelivery.IdleWitnessUnknownFrames++;
            if(!native.Known)a.HoldDelivery.RawNativeReadFailures++;
            a.HoldDelivery.ObserveNative(false,false,false,
                native.Schedule,native.Task,native.Status,GlobalVars.TickCount);
        }
        a.NativeOrder.Clear();a.NativeFacingOrder.Clear();a.Follower=null;
        a.BootstrapActive=false;a.NeedsJump=false;a.NativeWorldMove=Vector2.Zero;
        if(scratch.Base is{} b){b.Forwardmove=0;b.Leftmove=0;}
        a.HoldDelivery.ObserveMotion(a.SelfPoseKnown?(bool?)pawn.IsOnGround:null,GlobalVars.TickCount);
        a.ExecutorMs=System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;a.ExecutorCalls++;
        a.ExecutorTotalMs+=a.ExecutorMs;a.ExecutorMaxMs=Math.Max(a.ExecutorMaxMs,a.ExecutorMs);
        if(GlobalVars.CurTime>=a.NextContext)
        {
            a.NextContext=GlobalVars.CurTime+.2f;var angles=pawn.EyeAngles;
            EmitContext(a,pawn,new(0,0,angles.X,angles.Y,false,false,"hold-delivery"),intent);
        }
        RecordHoldDelivery(a,pawn,"frame",false,null,null);
        return true;
    }

    private static void ObserveHoldNativeIntent(Actor a,CCitadelPlayerPawn? pawn,int tick,bool joined,
        float nativeForward,float nativeLeft,float ownedForward,float ownedLeft)
    {
        if(!HoldRetaskW1Enabled)return;
        var state=a.HoldDelivery;ulong revision=state.IntentReceiptRevision;
        if(pawn is{IsValid:true,IsAlive:false})state.CloseLifeIntentTelemetry();
        var brain=pawn?.BotBrain;
        bool trigger=state.ObserveNativeIntent(a.Handle,a.Life,brain is{IsValid:true}?brain.EntityHandle:0,
            tick,joined,nativeForward,nativeLeft,ownedForward,ownedLeft,GlobalVars.CurTime);
        if(trigger&&brain is{IsValid:true})
        {
            bool returned=state.StopOwner.DeliverGrantedRetask(trigger,()=>brain.Stop())==true;
            state.CompleteRetaskStop(returned);
            if(returned)state.RecordSharedStopReturned(tick,retask:true);
        }
        if(revision!=state.IntentReceiptRevision)RecordHoldDelivery(a,pawn,"native-intent",!joined,ownedForward,ownedLeft,force:true);
    }

    // Current OWN scheduler fields only. Task indices are schedule-local; they
    // never establish movement capability without an explicitly known schedule.
    private static (bool Known,string? Schedule,int? Task,int? Status) ReadHoldNativeState(CCitadelPlayerPawn pawn)
    {
        try
        {
            if(pawn.BotBrain is{IsValid:true} brain&&brain.Schema is Schema.CAI_BaseNPC schema)
            {
                var state=schema.m_Scheduler.m_ScheduleState;
                return(true,brain.Schedule,state.m_nCurTask,(int)state.m_nTaskStatus);
            }
        }
        catch(Exception){}
        return(false,null,null,null);
    }

    // The exact scalar lease produced by this frame is required, including its
    // existing two-tick expiry. Stale Hold releases axes ownership and reports a gap.
    private static bool HoldCommandJoined(Actor a,in MetaBot.Model.ScalarCommandIntent intent,int tick,bool running)
        =>a.HoldDelivery.JoinCommand(a.Life,a.Port.Parameters.Epoch,intent.DecisionTick,tick,intent.Fresh(tick),running);

    private static void ZeroHoldTranslation(CCitadelUserCmdPB command)
    {
        if(command.Base is not{} b)return;
        b.Forwardmove=0;b.Leftmove=0;
        if(b.ButtonsPb is{} buttons)
        {
            const ulong direction=(ulong)(InputButton.Forward|InputButton.Back|InputButton.MoveLeft|InputButton.MoveRight);
            buttons.Buttonstate1&=~direction;buttons.Buttonstate2&=~direction;buttons.Buttonstate3&=~direction;
        }
    }

    private static void RecordHoldDelivery(Actor a,CCitadelPlayerPawn? pawn,string phase,bool gap,float? forward,float? left,CCitadelUserCmdPB? command=null,bool force=false)
    {
        if(!HoldDeliveryEnabled)return;
        var state=a.HoldDelivery;
        bool changed=a.HoldLastEdge!=state.Edge||a.HoldLastRequested!=state.Requested||a.HoldLastRetaskAttempts!=state.RetaskStopAttempts;
        if(!force&&!changed&&!gap&&GlobalVars.TickCount-a.HoldReceiptTick<64)return;
        a.HoldLastRetaskAttempts=state.RetaskStopAttempts;a.HoldLastEdge=state.Edge;a.HoldLastRequested=state.Requested;a.HoldReceiptTick=GlobalVars.TickCount;

        EvidenceJournalWorker.EnqueueDiagnostic("N5_HOLD_DELIVERY",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,
            tick=GlobalVars.TickCount,phase,executor=a.Executor.ToString(),state.Edge,state.Requested,state.Fresh,
            intentTick=state.FrameTick,intentEpoch=state.Epoch,intentLife=state.Life,gap,forward,left,
            state.RequestedFrames,state.ExpectedCommandFrames,state.JoinedCommandFrames,state.JoinedCommands,
            state.GapCommands,state.MissingCommandFrames,state.UnknownFrameTicks,state.InvalidFrames,state.PendingCommandFrame,
            state.StopAttempts,state.StopReturned,state.StopFailures,state.CoalescedStops,
            state.MotionSamples,state.MotionGaps,state.VerticalTakeoffs,state.VerticalLandings,
            position=a.SelfPoseKnown?new{x=a.Scene.Self.Value.X,y=a.Scene.Self.Value.Y,z=a.Scene.Self.Value.Z}:null,
            finalButtons1=command?.Base?.ButtonsPb?.Buttonstate1,finalButtons2=command?.Base?.ButtonsPb?.Buttonstate2,
            finalButtons3=command?.Base?.ButtonsPb?.Buttonstate3,
            state.NativeSchedule,state.NativeTask,state.NativeStatus,state.NativeReadbackGaps,state.UnsupportedContinuation,
            state.IdleWitnessUnknownFrames,state.RawNativeReadFailures,retaskRuntimeStatus=HoldRetaskW1Enabled?"W1_ENABLED: exact native intent, not schedule idle":"DISABLED: W1 flag OFF; no certified native inactivity witness",
            state.RetaskStopAttempts,state.RetaskStopReturned,state.RetaskStopFailures,
            state.RetaskFromSchedule,state.RetaskFromTask,state.RetaskFromStatus,state.RetaskFromTick,state.RetaskTriggerTick,
            state.RetaskBeforeSchedule,state.RetaskBeforeTask,state.RetaskBeforeStatus,
            state.RetaskAfterSchedule,state.RetaskAfterTask,state.RetaskAfterStatus,
            w1Enabled=HoldRetaskW1Enabled,w1Threshold=HoldDeliveryState.NativeIntentPersistenceTicks,rateBoundSeconds=HoldDeliveryState.RetaskMinimumGameSeconds,
            state.LastRetaskAttemptGameTime,state.LastRateLimitedGameTime,state.RetaskRateLimitedEpisodes,state.RetaskRateLimitedTicks,
            state.NativeIntentWindowStarts,state.NativeIntentWindowResets,state.NativeIntentWindowStartedTick,state.NativeIntentWindowResetTick,state.NativeIntentWindowResetReason,
            state.StopOwner.RetaskPortCalls,state.StopOwner.RetaskPortReturned,state.StopOwner.RetaskPortFailures,state.StopOwner.RetaskPortRejected,
            state.NativeIntentStreak,state.NativeIntentTick,state.NativeIntentSamples,state.NativeIntentGaps,state.NativeIntentDuplicates,state.OwnedAxesNonzeroFrames,
            state.NativeBeforeForward,state.NativeBeforeLeft,state.OwnedAfterForward,state.OwnedAfterLeft,
            state.EntryIntentCensorReasons,state.RetaskIntentCensorReasons,entryCensorReason=state.EntryIntentCensorReasons.ToString(),retaskCensorReason=state.RetaskIntentCensorReasons.ToString(),
            state.EntryStopIntentTick,state.EntryIntentZeroLatencyTicks,state.EntryFirstObservedNonzeroTicks,state.EntryIntentLatencyCensored,
            state.RetaskStopIntentTick,state.RetaskIntentZeroLatencyTicks,state.RetaskFirstObservedNonzeroTicks,state.RetaskIntentLatencyCensored,
            entryStopReturned=state.StopOwner.EntryReturned,stopInterval=state.StopOwner.Interval,
            scope="request/command joins only; W1 sees same-callback before native axes and final owned-zero axes, K8 after shared entry RETURNED; max1extraStop per Hold scope; schedule-idle UNKNOWN; persistent Hold/traversal/physical adherence UNSUPPORTED"});
    }
}
