// Exact production NativeAim frame method, delegated actuator prefix and final command composition slice.
// SDK/perception/aim value providers are inert; diagnostics beyond delegated request prefix excluded.
using System.Numerics;using System.Diagnostics;using DeadworksManaged.Api;using MetaBot.Decision;using MetaBot.Decision.Motor;using MetaBot.Decision.Activities;
internal static partial class LeashingNativeController {
    private static readonly bool DelegationHoldExperiment=Environment.GetEnvironmentVariable("N5_DELEGATION_HOLD_EXPERIMENT")=="1";
    private static readonly bool OwnArrivalInhibitEnabled=Environment.GetEnvironmentVariable("N5_OWN_ARRIVAL_INHIBIT")=="1";
private static bool ApplyNativeAim(Actor a,CCitadelPlayerPawn pawn,CCitadelUserCmdPB scratch)
    {
        PlanRuneMelee(a,pawn);PlanMidBossFire(a,pawn);PlanAbility(a,pawn);
        PlanLevelUp(a,pawn);
        bool hotOrderCancelled=false;
        bool utilityCancellation=a.AppliedUtilityUrgency!=a.UtilityGoals.UrgentRevision;
        if(utilityCancellation)
        {
            // OFF preserves L5's original pre-runner cancellation. With the seam
            // ON the Stop waits for current-frame authority and its shared owner.
            if(!StopSeamEnabled&&pawn.BotBrain is{IsValid:true}){StopNative(pawn);hotOrderCancelled=true;}
            a.NativeOrder.Clear();a.NativeFacingOrder.Clear();a.Follower=null;a.BootstrapActive=false;a.NeedsJump=false;a.NextPath=GlobalVars.CurTime;
            if(!StopSeamEnabled)a.AppliedUtilityUrgency=a.UtilityGoals.UrgentRevision;
        }
        if(a.HotCancelNative&&!StopSeamEnabled)
        {
            if(!hotOrderCancelled&&pawn.BotBrain is{IsValid:true}){StopNative(pawn);hotOrderCancelled=true;}
            a.NativeOrder.Clear();a.NativeFacingOrder.Clear();a.HotCancelNative=false;
            Emit(a,TraceRowType.Parameter,stackalloc float[1]{GlobalVars.TickCount-a.HotTriggerTick},1424);
        }
        ReactHotStoveFromCopiedPoints(a,pawn);
        SetNativeEnemy(a,pawn,GlobalVars.TickCount,"frame");a.Runner.Tick(Context(a),Channel.None);var intent=a.Port.Command;
        if(StopSeamEnabled||OwnNullLegDelegationEnabled)
        {
            if(a.OwnArrivalIntentLife!=a.Life)a.OwnArrivalLifeStartedTick=GlobalVars.TickCount;
            a.OwnArrivalIntentLife=a.Life;
        }
        if(OwnNullLegDelegationEnabled&&(intent.HoldOnly||!intent.MoveRequested||intent.Actor!=a.Handle||intent.Tick!=GlobalVars.TickCount
            ||intent.Epoch!=a.Port.Parameters.Epoch||LeashAiGuard.Stopped||PluginFrameCosts.WindowEnded))
            EndNullLegDelegation(a,"HoldArrivalOrStale");
        if(TryOwnShortHold(a,pawn,scratch,intent))
        {ObserveNativeActions(a,pawn);ConfirmNativeKills();return true;}
        if(ApplyHoldFrame(a,pawn,scratch,intent,hotOrderCancelled))
        {
            if(a.HoldDelivery.StopOwner.EntryReturned)
            {a.HotCancelNative=false;if(utilityCancellation)a.AppliedUtilityUrgency=a.UtilityGoals.UrgentRevision;}
            StampHoldArrivalObservation(a);ObserveNativeActions(a,pawn);ConfirmNativeKills();return true;
        }
        if(StopSeamEnabled&&(intent.Actor!=a.Handle||intent.Tick!=GlobalVars.TickCount
            ||intent.Epoch!=a.Port.Parameters.Epoch||LeashAiGuard.Stopped||PluginFrameCosts.WindowEnded))
        {
            ReleaseCommonStop(a,MetaBot.Movement.Legacy.StopIntervalRelease.Stale);
            a.OwnArrivalFreshness.Observe(a.Life,GlobalVars.CurTime,false);
            ObserveNativeActions(a,pawn);ConfirmNativeKills();return true;
        }
        if(StopSeamEnabled&&(a.HotCancelNative||utilityCancellation))
        {
            if(pawn.BotBrain is{IsValid:true})hotOrderCancelled=CancelNativeOrder(a,pawn);
            // A stale/missing-brain request remains pending. A shared interval
            // owns deferred cancellation until a genuine travel handoff.
            if(hotOrderCancelled||a.PendingIntervalCancellation)
            {
                a.NativeOrder.Clear();a.NativeFacingOrder.Clear();
                if(a.HotCancelNative)Emit(a,TraceRowType.Parameter,stackalloc float[1]{GlobalVars.TickCount-a.HotTriggerTick},1424);
                a.HotCancelNative=false;if(utilityCancellation)a.AppliedUtilityUrgency=a.UtilityGoals.UrgentRevision;
            }
        }
        if(a.Executor==LeashMovementExecutor.Delegation)
        {
            EndNullLegDelegation(a,"ExecutorChanged");
            return ApplyDelegatedMovement(a,pawn,scratch,intent,hotOrderCancelled);
        }
        Vector3 destination=intent.Stand.HasValue?intent.Stand.Value:pawn.Position;Vector3 move=pawn.Position;
        long started=Stopwatch.GetTimestamp();var brain=pawn.BotBrain;
        Vector3 executionSelf=move;
        bool ownArrivalEnabled=OwnArrivalInhibitEnabled&&a.Executor==LeashMovementExecutor.Ours;
        bool ownExecutionFresh=!LeashAiGuard.Stopped&&!PluginFrameCosts.WindowEnded&&pawn.IsValid&&pawn.IsAlive&&intent.Actor==a.Handle&&intent.Tick==GlobalVars.TickCount&&a.OwnArrivalIntentLife==a.Life&&a.SelfPoseKnown
            &&PositionEstimate.Finite(executionSelf)&&(!intent.Stand.HasValue||PositionEstimate.Finite(destination));
        bool releaseOwnArrival=ownArrivalEnabled&&a.OwnArrivalFreshness.Observe(a.Life,GlobalVars.CurTime,ownExecutionFresh);
        bool inhibitOwnArrival=ownArrivalEnabled
            &&MetaBot.Movement.Legacy.OwnArrivalInhibit.MustStop(intent.Actor==a.Handle&&intent.Tick==GlobalVars.TickCount&&a.OwnArrivalIntentLife==a.Life,
                a.SelfPoseKnown,intent.Stand.HasValue,intent.MoveRequested,intent.HoldOnly,executionSelf,destination,
                MetaBot.Movement.Legacy.OwnArrivalInhibit.MechanicalRadius,Bot.Contracts.DistanceMetric.SpatialXYZ);
        if(intent.MoveRequested&&intent.Stand.HasValue&&!LeashAiGuard.Stopped&&!inhibitOwnArrival&&!releaseOwnArrival)
        {
            uint identity=a.Executor==LeashMovementExecutor.Valve?brain?.EntityHandle??0:a.Handle;
            var reason=a.NativeOrder.Update(a.Life,identity,pawn.Position,destination,GlobalVars.CurTime,
                retryOutsideArrivalRadius:a.Executor==LeashMovementExecutor.Ours?a.Follower?.ArriveRadius??25:null);
            if(a.Executor==LeashMovementExecutor.Ours)
            {
                if(reason!=MoveOrderReason.None){a.Follower=null;a.BootstrapActive=false;a.NextPath=0;}
                move=Walk(a,pawn,destination);
                // Hint Valve's OWN navigation/facing with our route point. Our final
                // usercmd axes stay authoritative; this never writes native view.
                Vector3 facingGoal=Vector3.DistanceSquared(move,pawn.Position)>1?move:destination;
                bool nullLegDelegated=DelegateNullLeg(a,pawn,intent,ownExecutionFresh,ref hotOrderCancelled);
                bool noOwnPropulsion=OwnArrivalInhibitEnabled
                    &&!MetaBot.Movement.Legacy.OwnArrivalInhibit.HasHorizontalMove(executionSelf,move);
                if(nullLegDelegated) { /* Valve owns locomotion for this fresh missing-leg request. */ }
                else if(noOwnPropulsion)
                {
                    // A finished/unavailable route is not a request for Valve to navigate
                    // to the stand as a facing fallback. Preserve path retry/backoff state.
                    if(a.NativeFacingOrder.Active&&brain is{IsValid:true})
                        RequestNoTranslationStop(a,pawn,MetaBot.Movement.Legacy.NoTranslationReason.NoPropulsion,ownExecutionFresh,hotOrderCancelled);
                    a.NativeFacingOrder.Clear();a.NeedsJump=false;
                }
                else if(brain is{IsValid:true}&&PositionEstimate.Finite(facingGoal))
                {
                    hotOrderCancelled|=ReleaseStopForReplacement(a,pawn,intent,move);
                    var facingReason=a.NativeFacingOrder.Update(a.Life,brain.EntityHandle,pawn.Position,facingGoal,GlobalVars.CurTime);
                    if(facingReason!=MoveOrderReason.None)
                    {
                        var receipt=ValveAimResearchAdapter.RequestValveMove(pawn,facingGoal,run:true,tolerance:40);
                        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_FACING_GOAL_RECEIPT",new{actor=a.Handle,team=a.Team,lane=a.Lane,life=a.Life,
                            command=a.NativeInputCalls,tick=GlobalVars.TickCount,phase="frame",reason=facingReason.ToString(),
                            goal=new{x=facingGoal.X,y=facingGoal.Y,z=facingGoal.Z},source="OUR004 waypoint, or OUR stand while route unavailable",
                            movementExecutor="ours",viewOwner="native",receipt});
                    }
                }
                else a.NativeFacingOrder.Clear();
            }
            else if(reason!=MoveOrderReason.None)
            {hotOrderCancelled|=ReleaseStopForReplacement(a,pawn,intent);var receipt=ValveAimResearchAdapter.RequestValveMove(pawn,destination,run:true,tolerance:40);
                EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_MOVE_RECEIPT",new{actor=a.Handle,command=a.NativeInputCalls,tick=GlobalVars.TickCount,phase="frame",goal=new{x=destination.X,y=destination.Y,z=destination.Z},receipt});}
            if(reason!=MoveOrderReason.None)
            {Span<float> values=stackalloc float[4]{Vector3.Distance(pawn.Position,destination),(float)a.Executor,0,(float)Stopwatch.GetElapsedTime(started).TotalMilliseconds};Emit(a,TraceRowType.Parameter,values,(ushort)reason,0x80000000);}
        }
        else
        {
            EndNullLegDelegation(a,"HoldArrivalOrStale");
            bool nativeGoalActive=a.Executor==LeashMovementExecutor.Valve?a.NativeOrder.Active:a.NativeFacingOrder.Active;
            if(!releaseOwnArrival&&(nativeGoalActive||ownArrivalEnabled&&inhibitOwnArrival)&&brain is{IsValid:true})
            {
                if(StopSeamEnabled)
                    RequestNoTranslationStop(a,pawn,MetaBot.Movement.Legacy.NoTranslationReason.Arrival,ownExecutionFresh,hotOrderCancelled);
                else if(!hotOrderCancelled)StopNative(pawn);
            }
            a.NativeFacingOrder.Clear();a.NativeOrder.Clear();a.Follower=null;a.BootstrapActive=false;a.NeedsJump=false;
        }
        if(ownArrivalEnabled&&releaseOwnArrival)ReleaseCommonStop(a,MetaBot.Movement.Legacy.StopIntervalRelease.Stale);
        a.OwnArrivalInhibited=ownArrivalEnabled&&!releaseOwnArrival&&!a.OwnNullLegDelegated&&(inhibitOwnArrival
            ||!MetaBot.Movement.Legacy.OwnArrivalInhibit.HasHorizontalMove(executionSelf,move));
        a.OwnArrivalLeaseLife=a.Life;a.OwnArrivalLeaseEpoch=intent.Epoch;
        a.OwnArrivalObservedTick=GlobalVars.TickCount;
        a.OwnArrivalVerticalOffset=intent.Stand.HasValue?destination.Z-executionSelf.Z:0;
        var delta=new Vector2(move.X-pawn.Position.X,move.Y-pawn.Position.Y);float length=delta.Length();
        a.NativeWorldMove=intent.MoveRequested&&length>1?delta/length*Math.Clamp(length/80,0,1):Vector2.Zero;
        RememberOwnShortHoldLeg(a,pawn,intent,move,ownExecutionFresh);
        a.ExecutorMs=Stopwatch.GetElapsedTime(started).TotalMilliseconds;a.ExecutorCalls++;a.ExecutorTotalMs+=a.ExecutorMs;a.ExecutorMaxMs=Math.Max(a.ExecutorMaxMs,a.ExecutorMs);
        RecordOwnArrivalFrame(a);
        // Cached movement only. In research the actual native command retains view/Attack/Reload.
        scratch.Base!.Forwardmove=a.NativeWorldMove.X;scratch.Base.Leftmove=a.NativeWorldMove.Y;
        if(GlobalVars.CurTime>=a.NextContext)
        {
            a.NextContext=GlobalVars.CurTime+.2f;var angles=pawn.EyeAngles;
            EmitContext(a,pawn,new(0,0,angles.X,angles.Y,false,false,"native-research"),intent);
        }
        ObserveNativeActions(a,pawn);ConfirmNativeKills();return true;
    }
internal static void FinishBoundary(){FlushNativeAbilityCounts(true);FinishTowerTrade();foreach(var a in Actors.Values)EndNullLegDelegation(a,"RunEnd");if(HoldDeliveryEnabled&&HoldRetaskW1Enabled)foreach(var held in Actors.Values)CloseHoldTelemetry(held);}

internal static void ExecuteLegacyMovement(Actor a,CCitadelPlayerPawn pawn,CCitadelUserCmdPB cmd,in LeashCommand intent) {
 a.Port.Command=intent;
        bool holdDelivered=ApplyHoldFrame(a,pawn,cmd,intent,false);
        Vector3 move=intent.Stand.HasValue?intent.Stand.Value:pawn.Position;
 var motor=new MotorOutput(0,0);
        var b=cmd.Base!;b.Forwardmove=0;b.Leftmove=0;b.ButtonsPb!.Buttonstate1=0;b.ButtonsPb.Buttonstate2=0;b.ButtonsPb.Buttonstate3=0;
        var brain=pawn.BotBrain;
        if(!holdDelivered&&brain is{IsValid:true}&&!LeashAiGuard.Stopped&&PositionEstimate.Finite(pawn.Position)&&PositionEstimate.Finite(pawn.EyePosition)&&PositionEstimate.Finite(move))
        {
            if(intent.MoveRequested&&intent.Stand.HasValue)
            {
                var reason=a.NativeOrder.Update(a.Life,brain.EntityHandle,pawn.Position,move,GlobalVars.CurTime);
                if(reason!=MoveOrderReason.None)
                {
                    long at=Stopwatch.GetTimestamp();brain.MoveTo(move,run:true,tolerance:40);
                    Span<float> values=stackalloc float[4]{Vector3.Distance(pawn.Position,move),motor.Pitch,motor.Yaw,(float)Stopwatch.GetElapsedTime(at).TotalMilliseconds};
                    Emit(a,TraceRowType.Parameter,values,(ushort)reason);
                }
            }
            else if(a.NativeOrder.Active){CancelNativeOrder(a,pawn);a.NativeOrder.Clear();}
            brain.ApplyMovement(cmd,lookAt:LeashExecutionRules.LookPoint(pawn.EyePosition,motor));
            if(!intent.MoveRequested){b.Forwardmove=0;b.Leftmove=0;b.ButtonsPb.Buttonstate1=0;b.ButtonsPb.Buttonstate2=0;}
        }
        else a.NativeOrder.Clear();

}

private static bool ApplyDelegatedMovement(Actor a,CCitadelPlayerPawn pawn,CCitadelUserCmdPB scratch,in LeashCommand intent,bool hotOrderCancelled)
    {
        if(a.DelegationMeasuredAt<0)a.DelegationMeasuredAt=GlobalVars.CurTime;
        long started=Stopwatch.GetTimestamp();var brain=pawn.BotBrain;
        bool valid=!LeashAiGuard.Stopped&&!PluginFrameCosts.WindowEnded&&brain is{IsValid:true}
            &&intent.Actor==a.Handle&&intent.Tick==GlobalVars.TickCount&&(intent.MoveRequested||intent.HoldOnly);
        // Native Position returns0 when its scene node is absent. That fallback
        // is not a physical pose we may use as a goal.
        bool poseKnown=pawn.BodyComponent?.SceneNode!=null;
        var self=poseKnown?OwnPosition(pawn):default;
        bool threatOverride=a.DelegationThreatOverride; // Shared Utility decision, not adapter-local sensing.
        // Current own-brain readback only. Cached/relative navigator coordinates
        // are UNKNOWN and cannot become a mismatched world-goal trigger.
        var ownership=ReadDelegationState(brain);
        var ownedVelocity=poseKnown?(Vector3?)pawn.AbsVelocity:null;
        PositionEstimate worldGoal=default; // ReadDelegationState marks navigator coordinates cached; freshness is not certified.
        var receipt=new DelegationNativeReceipt(ownership.Schedule!=null,ownership.Schedule=="SCHED_FORCED_GO",
            ownership.TaskIndex??-1,worldGoal,ownedVelocity??default,ownedVelocity.HasValue,ownership.Schedule=="SCHED_MOVE_WITHOUT_GOAL");
        bool activeRequestBefore=a.Delegation.HasActiveRequest;float sinceMoveBefore=a.Delegation.SecondsSinceMove(GlobalVars.CurTime);
        var order=a.Delegation.Update(a.Life,brain is{IsValid:true}?brain.EntityHandle:0,intent.Epoch,GlobalVars.TickCount,GlobalVars.CurTime,
            valid?self:default,intent.Stand,intent.MoveRequested,DelegationHoldExperiment,a.DelegationUrgentRevision,threatOverride,receipt,utilityOwnsGoalLifecycle:true,currentUtilityGoalIdentity:a.UtilityGoals.Current.HasValue?a.UtilityGoals.Current.Value.Goal.Value:0);
        string request="NONE";bool? idleAccepted=null;bool cancelledBeforeMove=false;
        if(brain is{IsValid:true})
        {
            if(order.Action==DelegationAction.MoveTo)
            {
                hotOrderCancelled|=ReleaseStopForReplacement(a,pawn,intent);
                a.DelegationMoveRequests++;
                // An urgent replacement must revoke the pending forced goal,
                // rather than waiting for that goal to finish under damage.
                if(order.CancelBeforeMove(threatOverride))
                {if(!hotOrderCancelled)CancelNativeOrder(a,pawn);cancelledBeforeMove=true;}
                request=ValveAimResearchAdapter.RequestValveMove(pawn,order.Goal,run:true,tolerance:order.Tolerance);
            }
            else if(order.Action==DelegationAction.Stop)
            {a.DelegationStopRequests++;bool cancelled=hotOrderCancelled||CancelNativeOrder(a,pawn);
                request=cancelled?"REQUESTED: cancel our move order; native AI may select another; not persistent hold":"COALESCED: active no-translation owner; cancellation deferred until genuine travel";}
            else if(order.Action==DelegationAction.IdleSchedule&&DelegationHoldExperiment&&!threatOverride)
            {idleAccepted=brain.SetSchedule("SCHED_BOT_IDLE");request=idleAccepted==true?"hold_idle_requested: native request accepted; combat/continued task state unproven":"hold_idle_requested: native request refused";}
        }
        else request="UNKNOWN: native brain unavailable; no native request issued";
        // These are unused cached placeholders, NOT writes to the live usercmd.
        // ApplyNativeInput uses ObserveCommand for this executor, never ComposeNative.
        a.NativeWorldMove=Vector2.Zero;scratch.Base!.Forwardmove=0;scratch.Base.Leftmove=0;
        a.ExecutorMs=Stopwatch.GetElapsedTime(started).TotalMilliseconds;a.ExecutorCalls++;
        a.ExecutorTotalMs+=a.ExecutorMs;a.ExecutorMaxMs=Math.Max(a.ExecutorMaxMs,a.ExecutorMs);
        if(order.Action==DelegationAction.MoveTo&&request.StartsWith("REQUESTED",StringComparison.Ordinal))
        {
            Span<float> move=stackalloc float[4]{intent.Stand.HasValue?Vector3.Distance(self.Value,intent.Stand.Value):float.NaN,
                (float)LeashMovementExecutor.Delegation,0,(float)a.ExecutorMs};
            Emit(a,TraceRowType.Parameter,move,order.Reason==DelegationReason.StallRetry?(ushort)115:(ushort)114,0x80000000);
        }

_=cancelledBeforeMove;return true;
}
internal static void ExecuteCommandNative(Actor a,CCitadelPlayerPawn pawn,MetaBot.Model.ScalarCommandIntent intent,int tick,bool running,CCitadelUserCmdPB command) {var b=command.Base!;
        bool ownCommandGuard=OwnArrivalInhibitEnabled&&a.Executor==LeashMovementExecutor.Ours;
        bool ownCommandFresh=MetaBot.Movement.Legacy.OwnArrivalInhibit.CommandIsFresh(intent.Fresh(tick),intent.DecisionTick,
            a.OwnArrivalLifeStartedTick,a.OwnArrivalIntentLife,a.Life);
        bool commandReleased=ownCommandGuard&&running&&a.OwnArrivalCommandFreshness.Observe(a.Life,GlobalVars.CurTime,ownCommandFresh);
        bool frameReleased=ownCommandGuard&&a.OwnArrivalFreshness.CurrentLife==a.Life&&a.OwnArrivalFreshness.Released;
        bool holdObserved=HoldDeliveryEnabled&&a.HoldDelivery.Requested;
        bool holdJoined=holdObserved&&HoldCommandJoined(a,intent,tick,running);
        float nativeHoldForward=b.Forwardmove,nativeHoldLeft=b.Leftmove;
        if(holdObserved&&!holdJoined)ReleaseCommonStop(a,MetaBot.Movement.Legacy.StopIntervalRelease.Stale);
        if(ownCommandGuard&&(frameReleased||commandReleased))ReleaseCommonStop(a,MetaBot.Movement.Legacy.StopIntervalRelease.Stale);
        Vector2? world=a.Executor==LeashMovementExecutor.Ours
            ?ownCommandGuard?MetaBot.Movement.Legacy.OwnArrivalInhibit.CommandOverride(running,frameReleased||commandReleased,
                ownCommandFresh,new Vector2(intent.Forward,intent.Left))
                :running&&intent.Fresh(tick)?new Vector2(intent.Forward,intent.Left):Vector2.Zero:null;
        if(OwnShortHoldContinuationEnabled&&a.Executor==LeashMovementExecutor.Ours&&a.ShortHold.FrameWasContinuation)
            world=a.ShortHold.CommandAxes(a.Handle,a.Life,pawn?.BotBrain?.EntityHandle??0,a.Port.Parameters.Epoch,intent.DecisionTick,tick,
                GlobalVars.CurTime,running&&ownCommandFresh&&!frameReleased&&!commandReleased,ShortHoldSafety(a));
        bool nullLegDelegated=NullLegCommandCurrent(a,intent,tick,running);
        if(nullLegDelegated)world=null; // Same native-axis ownership as the Valve executor.
        if(holdObserved&&a.Executor==LeashMovementExecutor.Ours)world=holdJoined?Vector2.Zero:null;
        var receipt=a.Executor==LeashMovementExecutor.Delegation
            ?ValveAimResearchAdapter.ObserveCommand(command):ValveAimResearchAdapter.ComposeNative(command,world);
        if(holdJoined&&a.Executor==LeashMovementExecutor.Ours)ZeroHoldTranslation(command);
        if(!running)
        {b.Forwardmove=0;b.Leftmove=0;if(b.ButtonsPb is{} stopped)stopped.Buttonstate1=stopped.Buttonstate2=stopped.Buttonstate3=0;}
        if(holdObserved)ObserveHoldNativeIntent(a,pawn,tick,holdJoined,nativeHoldForward,nativeHoldLeft,b.Forwardmove,b.Leftmove);
        if(holdObserved)RecordHoldDelivery(a,pawn,"command",!holdJoined,b.Forwardmove,b.Leftmove,command);

}
}
internal static class ValveAimResearchAdapter {
    public sealed record CommandReceipt(string Status, float? NativeYaw, ulong? ButtonsBefore1,
        ulong? ButtonsBefore2, ulong? ButtonsBefore3, ulong? ButtonsAfter1, ulong? ButtonsAfter2,
        ulong? ButtonsAfter3, bool MovementAxesWritten);
public static CommandReceipt ComposeNative(CCitadelUserCmdPB command, Vector2? ourWorldMove)
    {
        var native = command.Base;
        if (native is null)
            return new("UNKNOWN: native command base absent", null, null, null, null, null, null, null, false);
        var view = native.Viewangles;
        float? yaw = view is not null && float.IsFinite(view.Y) ? view.Y : null;
        var buttons = native.ButtonsPb;
        ulong? b1 = buttons?.Buttonstate1, b2 = buttons?.Buttonstate2, b3 = buttons?.Buttonstate3;
        if (buttons is not null)
        {
            buttons.Buttonstate1 = MaskButtons(buttons.Buttonstate1);
            buttons.Buttonstate2 = MaskButtons(buttons.Buttonstate2);
            buttons.Buttonstate3 = MaskButtons(buttons.Buttonstate3);
        }
        string status = buttons is null ? "UNKNOWN: native buttons absent" : "KNOWN";
        bool written = false;
        if (ourWorldMove is { } move)
        {
            written = true;
            if (yaw is { } nativeYaw && TryProjectAxes(move, nativeYaw, out var axes))
            { native.Forwardmove = axes.X; native.Leftmove = axes.Y; }
            else
            {
                native.Forwardmove = 0; native.Leftmove = 0;
                status = "UNKNOWN: native yaw or movement invalid; our axes stopped";
            }
        }
        if (yaw is null && status == "KNOWN") status = "UNKNOWN: native yaw absent/nonfinite";
        return new(status, yaw, b1, b2, b3, buttons?.Buttonstate1, buttons?.Buttonstate2,
            buttons?.Buttonstate3, written);
    }
public static CommandReceipt ObserveCommand(CCitadelUserCmdPB command)
    {
        var native=command.Base;var view=native?.Viewangles;var buttons=native?.ButtonsPb;
        float? yaw=view is not null&&float.IsFinite(view.Y)?view.Y:null;
        return new(buttons is null?"UNKNOWN: raw native buttons unobserved; PB absent":"OBSERVED: PB only; native command not modified",
            yaw,buttons?.Buttonstate1,buttons?.Buttonstate2,buttons?.Buttonstate3,
            buttons?.Buttonstate1,buttons?.Buttonstate2,buttons?.Buttonstate3,false);
    }
public static bool TryProjectAxes(Vector2 worldMove, float nativeYawDegrees, out Vector2 axes)
    {
        axes = Vector2.Zero;
        if (!float.IsFinite(worldMove.X) || !float.IsFinite(worldMove.Y) ||
            !float.IsFinite(nativeYawDegrees)) return false;
        float length = worldMove.Length();
        if (!float.IsFinite(length)) return false;
        if (length > 1) worldMove /= length;
        float yaw = (nativeYawDegrees % 360) * (MathF.PI / 180);
        float c = MathF.Cos(yaw), s = MathF.Sin(yaw);
        axes = new(worldMove.X * c + worldMove.Y * s, -worldMove.X * s + worldMove.Y * c);
        return true;
    }
public static ulong MaskButtons(ulong nativeButtons)=>nativeButtons & (ulong)(InputButton.Attack|InputButton.Reload);
internal static string RequestValveMove(CCitadelPlayerPawn pawn,Vector3 goal,bool run,float tolerance){pawn.BotBrain!.MoveTo();return "REQUESTED: inert native port";}
}
