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
        bool threatOverride=!MetaBot.ReplicaControlFlag.Enabled&&a.DelegationThreatOverride;   // n2 B3: the persona's threat override never cancels a replica Move // Shared Utility decision, not adapter-local sensing.
        // Current own-brain readback only. Cached/relative navigator coordinates
        // are UNKNOWN and cannot become a mismatched world-goal trigger.
        var ownership=ReadDelegationState(brain);
        var ownedVelocity=poseKnown?(Vector3?)pawn.AbsVelocity:null;
        PositionEstimate worldGoal=default; // ReadDelegationState marks navigator coordinates cached; freshness is not certified.
        var receipt=new DelegationNativeReceipt(ownership.Schedule!=null,ownership.Schedule=="SCHED_FORCED_GO",
            ownership.TaskIndex??-1,worldGoal,ownedVelocity??default,ownedVelocity.HasValue,ownership.Schedule=="SCHED_MOVE_WITHOUT_GOAL");
        bool activeRequestBefore=a.Delegation.HasActiveRequest;float sinceMoveBefore=a.Delegation.SecondsSinceMove(GlobalVars.CurTime);
        a.Delegation.FloorZ=MetaBot.ReplicaControlFlag.GoalFloorRetry&&valid?self.Value.Z:null;
        var order=a.Delegation.Update(a.Life,brain is{IsValid:true}?brain.EntityHandle:0,intent.Epoch,GlobalVars.TickCount,GlobalVars.CurTime,
            valid?self:default,intent.Stand,intent.MoveRequested,DelegationHoldExperiment,a.DelegationUrgentRevision,threatOverride,receipt,utilityOwnsGoalLifecycle:true,currentUtilityGoalIdentity:a.UtilityGoals.Current.HasValue?a.UtilityGoals.Current.Value.Goal.Value:0);
        if(MetaBot.ReplicaControlFlag.Enabled&&order.Reason==DelegationReason.NativeRefused)MetaBot.ReplicaControl.NoteRefused(a.Handle,a.Life);   // n2 R5
        if(MetaBot.ReplicaControlFlag.ArrivalCompletes&&order.Reason==DelegationReason.Arrived)MetaBot.ReplicaControl.NoteArrived(a.Handle,a.Life);   // n2 08:41:49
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
                var snap=Bot.Utility.ValveReplica.ReplicaGoalSnap.Resolve(order.Goal,MetaBot.ReplicaControlFlag.GoalNavSnap,g=>Bot.Utility.ValveReplica.ReplicaGoalSnap.Query(g,a.Delegation.FloorZ,h=>Nav.GetNearestPoint(h,maxDistance:500,hull:0)));
                var moveGoal=snap.Sent;
                if(snap.Queried)a.SnapProbe=new NavSnapProbe(GlobalVars.CurTime,MetaBot.ReplicaControlFlag.GoalNavSnap?a.Delegation.LegPreSnap:order.Goal,snap.Snapped,order.Reason.ToString());
                request=ValveAimResearchAdapter.RequestValveMove(pawn,moveGoal,run:true,tolerance:order.Tolerance);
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
                request,native,activeRequestBefore,activeRequestAfter=a.Delegation.HasActiveRequest,secondsSinceMoveBefore=float.IsFinite(sinceMoveBefore)?(float?)sinceMoveBefore:null,standReacquireDistance=GoalDelegationProfile.Default.StandReacquireDistance,standReacquisitions=a.Delegation.StandReacquisitions,ownershipBefore=ownership,reassertions=a.Delegation.Reassertions,nativeRefusals=a.Delegation.NativeRefusals,refusal=order.Reason==DelegationReason.NativeRefused?"native refused":null,costMs=a.ExecutorMs,readbackMs=Stopwatch.GetElapsedTime(readStarted).TotalMilliseconds,
                costScope="executorMs covers request/controller only; aggregate frame journal also includes readback/evidence/sensing",
                scope="requests/readback only; finite IDLE experiment, combat unproven; no persistent hold/adherence/teleport-prevention proof; normal live command untouched"});
            Span<float> values=stackalloc float[7]{(float)order.Action,(float)order.Reason,(float)order.Mode,order.Tolerance,order.HoldSeconds,(float)a.ExecutorMs,DelegationHoldExperiment?1:0};
            var header=Header(a,TraceRowType.Parameter,125,0x80000000) with {Goal=order.Goal,Valid=127};Trace?.Append(in header,values);
        }
        if(a.SnapProbe is{} probe)ProbeNavSnap(a,brain,probe);
        if(GlobalVars.CurTime>=a.NextContext)
        {
            a.NextContext=GlobalVars.CurTime+.2f;var angles=pawn.EyeAngles;
            EmitContext(a,pawn,new(0,0,angles.X,angles.Y,false,false,"native-delegation"),intent);
        }
        ObserveNativeActions(a,pawn);ConfirmNativeKills();return true;
    }

    // n2 07:43:44 diagnostic: per Move, the pre-snap goal, the snapped goal (null = snapNull, the pre-snap goal was sent) and the native Schedule at +0.05/+0.25/+0.5 s.
    internal sealed class NavSnapProbe(float at,Vector3 pre,Vector3? snapped,string reason)
    {
        internal readonly float At=at;internal readonly Vector3 Pre=pre;internal readonly Vector3? Snapped=snapped;internal readonly string Reason=reason;
        internal readonly List<object> Reads=[];internal int Next;
    }
    private static readonly float[] SnapProbeOffsets=[.05f,.25f,.5f];
    private static void ProbeNavSnap(Actor a,CCitadelPlayerBotNPCBrain? brain,NavSnapProbe p)
    {
        float age=GlobalVars.CurTime-p.At;
        while(p.Next<SnapProbeOffsets.Length&&age>=SnapProbeOffsets[p.Next])
        {
            var native=ReadDelegationState(brain);
            p.Reads.Add(new{offset=SnapProbeOffsets[p.Next],age,schedule=native.Schedule,taskIndex=native.TaskIndex,taskStatus=native.TaskStatus});
            p.Next++;
        }
        if(p.Next<SnapProbeOffsets.Length)return;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_REPLICA_NAV_SNAP",new{actor=a.Handle,life=a.Life,time=p.At,reason=p.Reason,
            diagnostic="N5_REPLICA_GOAL_NAV_SNAP: Nav.GetNearestPoint(goal,500,hull 0); not accepted as Valve's snap",
            preSnap=new{x=p.Pre.X,y=p.Pre.Y,z=p.Pre.Z},snapped=p.Snapped is{} s?new{x=s.X,y=s.Y,z=s.Z}:null,snapNull=p.Snapped is null,
            snapDz=p.Snapped is{} s3?(float?)(s3.Z-p.Pre.Z):null,sent=p.Snapped is null?"preSnap":"snapped",reads=p.Reads});
        a.SnapProbe=null;
    }

    private sealed record DelegationNativeState(string? Schedule,int? TaskIndex,int? TaskStatus,bool? MovementTask,string MovementTaskStatus,
        int? GoalType,float? GoalX,float? GoalY,float? GoalZ,string Status);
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

}
