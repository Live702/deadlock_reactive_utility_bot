using DeadworksManaged.Api;
using MetaBot.Decision.Fixtures;

// J13 (n2 assigned, n1 approved): Hold-only Mantle block at the pre-AbilityThink raw-mask seam.
// Default OFF. Scope matches n8's observer scope exactly (own executor, current frame, inhibited, not released)
// plus an explicit Hold request. Zipline dismount shares the bit, so this is never global.
internal static partial class LeashingNativeController
{
    private static readonly Dictionary<uint,(uint Life,long Frames,long Blocked,float Next)> HoldMantleBlockState=new();
    internal static bool HoldMantleBlockEnabled=>Enabled&&OwnArrivalInhibitEnabled&&!LeashAiGuard.Stopped
        &&System.Environment.GetEnvironmentVariable("N5_HOLD_MANTLE_BLOCK")=="1";
    internal static void ApplyHoldMantleBlock(AbilityAttemptEvent e)
    {
        if(!HoldMantleBlockEnabled)return;
        var controller=e.Controller;
        if(controller is not{IsValid:true}||!Controllers.TryGetValue(controller.EntityHandle,out var seat))return;
        var pawn=controller.GetHeroPawn();
        if(pawn is not{IsValid:true,IsAlive:true}||!Actors.TryGetValue(pawn.EntityHandle,out var a)
            ||a.Controller!=controller.EntityHandle||a.Life!=seat.Life)return;
        bool current=MetaBot.Movement.Legacy.OwnArrivalInhibit.AttemptFrameIsFresh(a.OwnArrivalObservedTick,GlobalVars.TickCount,
                a.OwnArrivalLeaseLife,a.Life,a.OwnArrivalLeaseEpoch,a.Port.Parameters.Epoch)
            &&a.Port.Command.Actor==a.Handle&&a.Port.Command.Tick==a.OwnArrivalObservedTick&&a.Port.Command.Epoch==a.OwnArrivalLeaseEpoch;
        bool released=a.OwnArrivalCommandFreshness.CurrentLife==a.Life&&a.OwnArrivalCommandFreshness.Released;
        ulong block=MetaBot.Movement.Legacy.HoldMantleBlock.Mask(true,a.Executor==LeashMovementExecutor.Ours,
            current,a.OwnArrivalInhibited,released,a.Port.Command.HoldOnly);
        if(block==0)return;
        ulong raw=(ulong)e.HeldButtons|(ulong)e.ChangedButtons|(ulong)e.ScrollButtons;
        bool present=(raw&block)!=0;
        e.Block((InputButton)block);
        var st=HoldMantleBlockState.TryGetValue(a.Handle,out var prior)&&prior.Life==a.Life?prior:(Life:a.Life,Frames:0L,Blocked:0L,Next:0f);
        st.Frames++;if(present)st.Blocked++;
        bool emit=present&&GlobalVars.CurTime>=st.Next;if(emit)st.Next=GlobalVars.CurTime+1;
        HoldMantleBlockState[a.Handle]=st;
        if(!emit)return;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_HOLD_MANTLE_BLOCK",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,
            tick=GlobalVars.TickCount,time=GlobalVars.CurTime,held=(ulong)e.HeldButtons,changed=(ulong)e.ChangedButtons,scroll=(ulong)e.ScrollButtons,
            blockedMask=block,scopedFrames=st.Frames,blockedPresent=st.Blocked,
            scope="Hold-only Mantle block requested pre-AbilityThink; Deadworks clears blocked bits before the ability system; takeoff suppression is measured by the jank run, not claimed"});
    }
}
