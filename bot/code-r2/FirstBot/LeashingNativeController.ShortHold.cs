using System.Numerics;
using System.Diagnostics;
using DeadworksManaged.Api;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Fixtures;
using MetaBot.Movement.Legacy;

internal static partial class LeashingNativeController
{
    // Learning-only: a brief Hold may finish part of the already active leg.
    private static readonly bool OwnShortHoldContinuationEnabled=Environment.GetEnvironmentVariable("N5_OWN_SHORT_HOLD_CONTINUE")=="1";
    private static bool ShortHoldSafety(Actor a)=>a.HotCancelNative||a.DelegationThreatOverride||a.PendingIntervalCancellation
        ||a.AppliedUtilityUrgency!=a.UtilityGoals.UrgentRevision;
    private static bool TryOwnShortHold(Actor a,CCitadelPlayerPawn pawn,CCitadelUserCmdPB scratch,in LeashCommand intent)
    {
        if(!OwnShortHoldContinuationEnabled)return false;
        long started=Stopwatch.GetTimestamp();
        var state=a.ShortHold;var before=state.Status;state.BeginFrame();
        bool active=false;
        if(a.Executor!=LeashMovementExecutor.Ours||!HoldDeliveryEnabled||!OwnArrivalInhibitEnabled)
            state.Clear();
        else if(!intent.HoldOnly||intent.MoveRequested)
        {if(!intent.MoveRequested||state.Status==ShortHoldStatus.Continuing)state.Clear(ShortHoldStatus.NotHold);}
        else
        {
            bool fresh=!LeashAiGuard.Stopped&&!PluginFrameCosts.WindowEnded&&pawn.IsValid&&pawn.IsAlive&&a.SelfPoseKnown
                &&intent.Actor==a.Handle&&intent.Tick==GlobalVars.TickCount&&intent.Epoch==a.Port.Parameters.Epoch;
            active=state.Continue(a.Handle,a.Life,pawn.BotBrain is{IsValid:true} brain?brain.EntityHandle:0,intent.Epoch,
                GlobalVars.TickCount,GlobalVars.CurTime,pawn.Position,fresh,ShortHoldSafety(a),a.HoldDelivery.StopOwner.Active||a.HoldDelivery.Requested);
        }
        if(before!=state.Status)
            EvidenceJournalWorker.EnqueueDiagnostic("N5_OWN_SHORT_HOLD",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,
                tick=GlobalVars.TickCount,time=GlobalVars.CurTime,originalUtilityHold=intent.HoldOnly,originalMoveRequested=intent.MoveRequested,
                status=state.Status.ToString(),continuing=active,elapsed=state.Age,maximumSeconds=OwnShortHoldContinuation.MaximumSeconds,
                leg=new{x=state.Leg.X,y=state.Leg.Y,z=state.Leg.Z},state.ContinuedFrames,state.ExpiredEpisodes,
                scope="learning-only bounded executor continuation of prior leg; original utility Hold not delivered as Stop during grace; no route/MoveTo/aim/utility write"});
        if(!active)return false;
        a.ExecutorMs=Stopwatch.GetElapsedTime(started).TotalMilliseconds;a.ExecutorCalls++;a.ExecutorTotalMs+=a.ExecutorMs;a.ExecutorMaxMs=Math.Max(a.ExecutorMaxMs,a.ExecutorMs);
        a.NativeWorldMove=state.FrameAxes;a.NeedsJump=false;
        a.OwnArrivalFreshness.Observe(a.Life,GlobalVars.CurTime,true);a.OwnArrivalInhibited=false;
        a.OwnArrivalObservedTick=GlobalVars.TickCount;a.OwnArrivalLeaseLife=a.Life;a.OwnArrivalLeaseEpoch=intent.Epoch;
        a.OwnArrivalVerticalOffset=state.Leg.Z-pawn.Position.Z;
        scratch.Base!.Forwardmove=state.FrameAxes.X;scratch.Base.Leftmove=state.FrameAxes.Y;
        RecordOwnArrivalFrame(a);
        if(GlobalVars.CurTime>=a.NextContext)
        {a.NextContext=GlobalVars.CurTime+.2f;var angles=pawn.EyeAngles;EmitContext(a,pawn,new(0,0,angles.X,angles.Y,false,false,"short-hold-continuation"),intent);}
        return true;
    }
    private static void RememberOwnShortHoldLeg(Actor a,CCitadelPlayerPawn pawn,in LeashCommand intent,Vector3 waypoint,bool fresh)
    {
        if(!OwnShortHoldContinuationEnabled)return;
        if(a.Executor==LeashMovementExecutor.Ours&&fresh&&intent.MoveRequested&&!intent.HoldOnly&&!a.OwnNullLegDelegated
            &&!ShortHoldSafety(a)&&!a.HoldDelivery.StopOwner.Active&&pawn.BotBrain is{IsValid:true} brain)
            a.ShortHold.RememberMove(a.Handle,a.Life,brain.EntityHandle,GlobalVars.TickCount,GlobalVars.CurTime,pawn.Position,waypoint);
        else a.ShortHold.Clear();
    }
}
