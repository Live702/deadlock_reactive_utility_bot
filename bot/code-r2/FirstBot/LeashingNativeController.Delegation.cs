using System.Diagnostics;
using System.Numerics;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Fixtures;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Trace;

internal static partial class LeashingNativeController
{
    // Default OFF. This does NOT certify a persistent hold or stop the native
    // long-stuck timer. Only an explicitly labelled research run may opt in.
    private static readonly bool RetreatLegSnapExperiment=Environment.GetEnvironmentVariable("N5_RETREAT_LEG_SNAP")=="1";
    private static readonly bool DelegationHoldExperiment=Environment.GetEnvironmentVariable("N5_DELEGATION_HOLD_EXPERIMENT")=="1";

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
        bool recentStructureDamage=GlobalVars.CurTime>=a.LastStructureDamage&&GlobalVars.CurTime-a.LastStructureDamage<=a.DangerProfile.IncomingMemorySeconds;
        bool threatOverride=a.DelegationThreatOverride||recentStructureDamage;
        // Current own-brain readback only. Cached/relative navigator coordinates
        // are UNKNOWN and cannot become a mismatched world-goal trigger.
        var ownership=ReadDelegationState(brain);
        var ownedVelocity=poseKnown?(Vector3?)pawn.AbsVelocity:null;
        PositionEstimate worldGoal=default; // ReadDelegationState marks navigator coordinates cached; freshness is not certified.
        var receipt=new DelegationNativeReceipt(ownership.Schedule!=null,ownership.Schedule=="SCHED_FORCED_GO",
            ownership.TaskIndex??-1,worldGoal,ownedVelocity??default,ownedVelocity.HasValue,ownership.Schedule=="SCHED_MOVE_WITHOUT_GOAL");
        bool activeRequestBefore=a.Delegation.HasActiveRequest;float sinceMoveBefore=a.Delegation.SecondsSinceMove(GlobalVars.CurTime);
        var order=a.Delegation.Update(a.Life,brain is{IsValid:true}?brain.EntityHandle:0,intent.Epoch,GlobalVars.TickCount,GlobalVars.CurTime,
            valid?self:default,intent.Stand,intent.MoveRequested,DelegationHoldExperiment,a.DelegationUrgentRevision,threatOverride,receipt,
            RetreatLegSnapExperiment&&a.Activity==MetaBot.Decision.Selection.ActivityKind.RetreatHeal
                ?(from,raw)=>SnapRetreatLeg(a,from,raw):null);
        if(a.CommittedGoal.HasValue&&a.Delegation.IsCompleted(a.CommittedGoal.Value))a.CommittedGoal=default;
        string request="NONE";bool? idleAccepted=null;bool cancelledBeforeMove=false;
        // Diagnostic copy only, before Stop/MoveTo can replace this state. The
        // original emission predicate and all movement requests remain below.
        var failureBefore=order.Action!=DelegationAction.None||order.Reason==DelegationReason.HoldExpired||GlobalVars.CurTime>=a.NextDelegationReadback
            ?ReadDelegationFailureDiagnostics(brain,"before-native-order"):null;
        if(brain is{IsValid:true})
        {
            if(order.Action==DelegationAction.MoveTo)
            {
                a.DelegationMoveRequests++;
                // An urgent replacement must revoke the pending forced goal,
                // rather than waiting for that goal to finish under damage.
                if(order.CancelBeforeMove(threatOverride))
                {if(!hotOrderCancelled)brain.Stop();cancelledBeforeMove=true;}
                request=ValveAimResearchAdapter.RequestValveMove(pawn,order.Goal,run:true,tolerance:order.Tolerance);
            }
            else if(order.Action==DelegationAction.Stop)
            {a.DelegationStopRequests++;if(!hotOrderCancelled)brain.Stop();request="REQUESTED: cancel our move order; native AI may select another; not persistent hold";}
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
        if(order.Action!=DelegationAction.None||order.Reason==DelegationReason.HoldExpired||GlobalVars.CurTime>=a.NextDelegationReadback)
        {
            a.NextDelegationReadback=GlobalVars.CurTime+.5f; // bounded diagnostic cadence, not native re-path cadence
            long readStarted=Stopwatch.GetTimestamp();
            var native=ReadDelegationState(brain);
            var velocity=poseKnown?(Vector3?)pawn.AbsVelocity:null;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_DELEGATION_RECEIPT",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,
                executor="delegation adapter: Valve movement executor driven by our goals",order.Action,order.Reason,order.Mode,
                controller=a.Controller,brainHandle=brain is{IsValid:true}?(uint?)brain.EntityHandle:null,epoch=intent.Epoch,urgentRevision=a.DelegationUrgentRevision,
                physical=self.HasValue?new{x=self.Value.X,y=self.Value.Y,z=self.Value.Z}:null,
                sceneNodeAvailable=poseKnown,grounded=poseKnown?(bool?)pawn.IsOnGround:null,
                velocity=velocity is{} v?new{x=float.IsFinite(v.X)?(float?)v.X:null,y=float.IsFinite(v.Y)?(float?)v.Y:null,z=float.IsFinite(v.Z)?(float?)v.Z:null}:null,
                utilityStand=intent.Stand.HasValue&&PositionEstimate.Finite(intent.Stand.Value)?new{x=intent.Stand.Value.X,y=intent.Stand.Value.Y,z=intent.Stand.Value.Z}:null,
                requestedGoal=order.Action==DelegationAction.MoveTo?new{x=order.Goal.X,y=order.Goal.Y,z=order.Goal.Z}:null,order.Tolerance,requestedHoldSeconds=order.HoldSeconds,
                holdExperiment=DelegationHoldExperiment,hold_idle_requested=idleAccepted.HasValue,hold_idle_result=idleAccepted,threatOverride,hotOrderCancelled,cancelledBeforeMove,
                holdReleaseCause=order.Mode!=DelegationMode.Hold?order.Reason.ToString():order.Reason is DelegationReason.HoldExpired or DelegationReason.HoldOverride?order.Reason.ToString():null,
                utilityTarget=intent.Target,utilityFireRequested=intent.FireRequested,admittedChoice=a.NativeChosen,primaryRange=a.Range,gunFiredTotal=a.NativeGunFired,
                requestedHoldExceedsDefaultLongStuckTime=order.HoldSeconds>=30,
                longStuckExposure="UNKNOWN: native anchors/timers not captured; teleport call on brain does not prove pawn relocation",
                retreatLegSnapExperiment=RetreatLegSnapExperiment,legId=a.Delegation.LegSerial,lastSnappedRetreatLegId=a.RetreatLegId,retreatLegSnapFallback=a.Delegation.LastLegSnapFallback,retreatLegSnapFallbackCount=a.Delegation.RetreatLegSnapFallbacks,retreatLegSnapFallbackReason=a.Delegation.LastLegSnapFallback?"double snap rejected; original bounded run36 leg retained; no snap-failure Stop":null,retreatLegOutcome= native.Schedule=="SCHED_FORCED_GO"&&native.TaskIndex>0?"routed-task-advanced-not-connectivity-proof":native.Schedule=="SCHED_MOVE_WITHOUT_GOAL"?"free-movement-failure-or-interrupt-unknown":"pending-or-unknown",request,native,activeRequestBefore,activeRequestAfter=a.Delegation.HasActiveRequest,secondsSinceMoveBefore=float.IsFinite(sinceMoveBefore)?(float?)sinceMoveBefore:null,standReacquireDistance=GoalDelegationProfile.Default.StandReacquireDistance,standReacquisitions=a.Delegation.StandReacquisitions,ownershipBefore=ownership,failureBefore,failureAfter=ReadDelegationFailureDiagnostics(brain,"after-native-order-or-periodic-read"),reassertions=a.Delegation.Reassertions,nativeRefusals=a.Delegation.NativeRefusals,refusal=order.Reason==DelegationReason.NativeRefused?"native refused":null,costMs=a.ExecutorMs,readbackMs=Stopwatch.GetElapsedTime(readStarted).TotalMilliseconds,
                costScope="executorMs includes pre-order typed diagnostics; readbackMs includes post-order typed diagnostics; aggregate frame also includes evidence/sensing",
                scope="requests/readback only; finite IDLE experiment, combat unproven; no persistent hold/adherence/teleport-prevention proof; normal live command untouched"});
            Span<float> values=stackalloc float[7]{(float)order.Action,(float)order.Reason,(float)order.Mode,order.Tolerance,order.HoldSeconds,(float)a.ExecutorMs,DelegationHoldExperiment?1:0};
            var header=Header(a,TraceRowType.Parameter,125,0x80000000) with {Goal=order.Goal,Valid=127};Trace?.Append(in header,values);
        }
        if(GlobalVars.CurTime>=a.NextContext)
        {
            a.NextContext=GlobalVars.CurTime+.2f;var angles=pawn.EyeAngles;
            EmitContext(a,pawn,new(0,0,angles.X,angles.Y,false,false,"native-delegation"),intent);
        }
        ObserveNativeActions(a,pawn);ConfirmNativeKills();return true;
    }

    private sealed record DelegationNativeState(string? Schedule,int? TaskIndex,int? TaskStatus,bool? MovementTask,string MovementTaskStatus,
        int? GoalType,float? GoalX,float? GoalY,float? GoalZ,string Status);
    private static object ReadDelegationFailureDiagnostics(CCitadelPlayerBotNPCBrain? brain,string phase)
    {
        int? task=null,status=null,failureCode=null;float? taskStartedAt=null;
        uint? currentPathSerial=null,lastPathSerial=null;bool? forceInterrupt=null,wasInterrupted=null;
        string? interruptText=null,failSchedule=null;bool textClipped=false;string read="UNKNOWN: brain/schema unavailable";
        string? Bounded(string? text){if(text==null)return null;if(text.Length<=256)return text;textClipped=true;return text[..256];}
        try
        {
            if(brain is{IsValid:true}&&brain.Schema is Schema.CAI_BaseNPC schema)
            {
                var scheduler=schema.m_Scheduler;var state=scheduler.m_ScheduleState;
                task=state.m_nCurTask;status=(int)state.m_nTaskStatus;failureCode=(int)state.m_taskFailureCode;
                float started=state.m_flTimeCurTaskStarted.Value;if(float.IsFinite(started))taskStartedAt=started;
                forceInterrupt=state.m_bForceScheduleInterrupt;wasInterrupted=state.m_bScheduleWasInterrupted;
                currentPathSerial=schema.m_nCurrentPathSerialNumber;lastPathSerial=schema.m_nLastPathSerialNumber;
                interruptText=Bounded(scheduler.m_sInterruptText);failSchedule=Bounded(scheduler.m_failSchedule.scheduleID);
                read="OBSERVED own-native typed fields; copied diagnostic only, never movement authority";
            }
        }
        catch(Exception error){read="PARTIAL/UNKNOWN: typed diagnostic "+error.GetType().Name;}
        return new{phase,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,taskIndex=task,taskStatus=status,taskStartedAt,
            taskFailureCode=failureCode,currentPathSerial,lastPathSerial,forceScheduleInterrupt=forceInterrupt,scheduleWasInterrupted=wasInterrupted,
            interruptText,failSchedule,textClipped,status=read,
            interpretation="NEW/taskStatus0 may carry residual failure before task start; task start clears failure, so0 later does not exclude an intervening failure; sampled readback cannot reconstruct same-think transitions"};
    }
    private static DelegationNativeState ReadDelegationState(CCitadelPlayerBotNPCBrain? brain)
    {
        string? schedule=null;int? task=null,status=null,goalType=null;float? x=null,y=null,z=null;string read="UNKNOWN: native brain/schema unavailable";
        try
        {
            if(brain is{IsValid:true})
            {
                schedule=brain.Schedule;
                if(brain.Schema is Schema.CAI_BaseNPC schema)
                {
                    var state=schema.m_Scheduler.m_ScheduleState;task=state.m_nCurTask;status=(int)state.m_nTaskStatus;
                    if(schema.m_pNavigator?.m_pPath is{} path)
                    {
                        var location=path.m_goal.m_goalLocation;goalType=(int)location.m_Type;
                        var goal=location.m_vWorldSpacePos;
                        bool usable=PositionEstimate.Finite(goal)&&MathF.Abs(goal.X)!=float.MaxValue&&MathF.Abs(goal.Y)!=float.MaxValue&&MathF.Abs(goal.Z)!=float.MaxValue;
                        if(usable){x=goal.X;y=goal.Y;z=goal.Z;}
                    }
                    read="OBSERVED: own native state; goal coordinates cached/relative-type dependent, not verified fresh WORLD/adherence";
                }
            }
        }
        catch(Exception error){read="UNKNOWN: native readback "+error.GetType().Name;}
        return new(schedule,task,status,null,"UNKNOWN: typed SDK exposes schedule-local index, not global task identity/predicate",goalType,x,y,z,read);
    }

    // A caller may bump this ONCE for a new urgent utility episode (e.g. hot
    // stove). It is not an automatic per-hit/clock re-order or a new goal source.
    internal static void InvalidateDelegatedGoal(uint actor)
    {if(Actors.TryGetValue(actor,out var owned)&&owned.Executor==LeashMovementExecutor.Delegation)owned.DelegationUrgentRevision++;}
    internal static void SetDelegatedThreatOverride(uint actor,bool active)
    {
        if(!Actors.TryGetValue(actor,out var owned)||owned.Executor!=LeashMovementExecutor.Delegation)return;
        if(active&&!owned.DelegationThreatOverride)owned.DelegationUrgentRevision++;
        owned.DelegationThreatOverride=active;
    }
}
