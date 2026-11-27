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

    // Must precede Delegation.Update, Walk, native MoveTo and the facing fallback.
    // The caller continues the independent aim/fire lifecycle after this returns.
    private static bool ApplyHoldFrame(Actor a,CCitadelPlayerPawn pawn,CCitadelUserCmdPB scratch,
        in LeashCommand intent,bool alreadyStopped)
    {
        if(!HoldDeliveryEnabled)return false;
        long started=System.Diagnostics.Stopwatch.GetTimestamp();
        bool requested=a.HoldDelivery.Begin(a.Handle,a.Life,a.Port.Parameters.Epoch,GlobalVars.TickCount,
            intent.Actor,intent.Tick,intent.Epoch,intent.HoldOnly,
            !LeashAiGuard.Stopped&&!PluginFrameCosts.WindowEnded&&pawn.IsValid&&pawn.IsAlive);
        if(!requested)return false;
        if(a.HoldDelivery.Fresh&&a.HoldCancelledEdge!=a.HoldDelivery.Edge)
        {a.Delegation.CancelMovementRequest();a.HoldCancelledEdge=a.HoldDelivery.Edge;}
        if(pawn.BotBrain is{IsValid:true} brain&&a.HoldDelivery.ClaimStop())
        {
            try{if(!alreadyStopped)brain.Stop();a.HoldDelivery.CompleteStop(true,alreadyStopped);}
            catch(Exception){a.HoldDelivery.CompleteStop(false,false);}
        }
        if(a.HoldDelivery.Fresh)
        {
            var native=ReadHoldNativeState(pawn);
            bool idle=native.Schedule=="SCHED_BOT_IDLE";
            bool moving=native.Schedule is "SCHED_FORCED_GO" or "SCHED_BOT_PUSH_LANE" or "SCHED_MOVE_WITHOUT_GOAL";
            if(a.HoldDelivery.ObserveNative(native.Known&&(idle||moving),idle,moving,
                native.Schedule,native.Task,native.Status,GlobalVars.TickCount)&&pawn.BotBrain is{IsValid:true} retaskBrain)
            {
                try{retaskBrain.Stop();a.HoldDelivery.CompleteRetaskStop(true);}
                catch(Exception){a.HoldDelivery.CompleteRetaskStop(false);}
                var after=ReadHoldNativeState(pawn);a.HoldDelivery.RecordAfterRetask(after.Known,after.Schedule,after.Task,after.Status);
            }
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

    private static void RecordHoldDelivery(Actor a,CCitadelPlayerPawn? pawn,string phase,bool gap,float? forward,float? left,CCitadelUserCmdPB? command=null)
    {
        if(!HoldDeliveryEnabled)return;
        var state=a.HoldDelivery;
        bool changed=a.HoldLastEdge!=state.Edge||a.HoldLastRequested!=state.Requested||a.HoldLastRetaskAttempts!=state.RetaskStopAttempts;
        if(!changed&&!gap&&GlobalVars.TickCount-a.HoldReceiptTick<64)return;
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
            state.RetaskStopAttempts,state.RetaskStopReturned,state.RetaskStopFailures,
            state.RetaskFromSchedule,state.RetaskFromTask,state.RetaskFromStatus,state.RetaskFromTick,state.RetaskTriggerTick,
            state.RetaskBeforeSchedule,state.RetaskBeforeTask,state.RetaskBeforeStatus,
            state.RetaskAfterSchedule,state.RetaskAfterTask,state.RetaskAfterStatus,
            scope="request/command joins only; native whitelist observes current idle-to-movement transitions; max1extraStop per life/epoch; persistent Hold/traversal/physical adherence UNSUPPORTED"});
    }
}
