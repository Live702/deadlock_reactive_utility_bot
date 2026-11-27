namespace MetaBot.Movement.Legacy;

// Adapter lifecycle only: never completes a Utility goal or modifies an intent.
internal sealed class HoldDeliveryState
{
    internal readonly NoTranslationStopOwner StopOwner=new();
    internal bool Requested {get;private set;}
    internal bool Fresh {get;private set;}
    internal bool Active {get;private set;}
    internal uint Life {get;private set;}
    internal ulong Epoch {get;private set;}
    internal int FrameTick {get;private set;}=-1;
    internal ulong Edge {get;private set;}
    internal long RequestedFrames,ExpectedCommandFrames,JoinedCommandFrames,JoinedCommands,GapCommands,
        MissingCommandFrames,UnknownFrameTicks,InvalidFrames,StopAttempts,StopReturned,StopFailures,CoalescedStops;
    internal long MotionSamples,MotionGaps,VerticalTakeoffs,VerticalLandings;
    private bool? grounded;
    private int motionTick=-1;private uint motionLife;
    internal long RetaskStopAttempts,RetaskStopReturned,RetaskStopFailures,NativeReadbackGaps,UnsupportedContinuation;
    internal string? NativeSchedule,RetaskBeforeSchedule,RetaskAfterSchedule,RetaskFromSchedule;
    internal int? RetaskFromTask,RetaskFromStatus;internal int RetaskFromTick,RetaskTriggerTick;
    internal int? NativeTask,NativeStatus,RetaskBeforeTask,RetaskBeforeStatus,RetaskAfterTask,RetaskAfterStatus;
    private bool entryReturned,retaskUsed,lastNativeIdle;
    private int nativeTick=-1;
    private bool stopClaimed,frameJoined;
    internal bool PendingCommandFrame=>Fresh&&!frameJoined;

    internal bool Begin(uint actor,uint life,ulong epoch,int tick,uint intentActor,int intentTick,ulong intentEpoch,
        bool hold,bool running)
    {
        bool newFrame=FrameTick!=tick||Life!=life||Epoch!=epoch;
        if(newFrame)
        {
            if(PendingCommandFrame)MissingCommandFrames++;
            if(Requested&&Life==life&&tick>FrameTick+1)UnknownFrameTicks+=(long)tick-FrameTick-1;
            frameJoined=false;
        }
        bool fresh=running&&intentActor==actor&&intentTick==tick&&intentEpoch==epoch;
        bool edge=hold&&fresh&&(!Active||Life!=life||Epoch!=epoch||tick<FrameTick);
        bool newScope=Life!=life||Epoch!=epoch;
        if(newScope)retaskUsed=false;
        if(edge){Edge++;stopClaimed=false;entryReturned=false;lastNativeIdle=false;nativeTick=-1;grounded=null;}
        Life=life;Epoch=epoch;FrameTick=tick;Requested=hold;Fresh=hold&&fresh;Active=Fresh;
        if(hold&&newFrame){RequestedFrames++;if(fresh)ExpectedCommandFrames++;else InvalidFrames++;}
        if(!hold||!fresh){stopClaimed=false;grounded=null;lastNativeIdle=false;}
        return hold;
    }

    // Diagnostic only. A gap breaks the transition witness rather than fabricating
    // a takeoff/landing from two disconnected samples.
    internal void ObserveMotion(bool? onGround,int tick)
    {
        if(!Fresh||onGround is null){grounded=null;MotionGaps++;return;}
        if(motionTick==tick&&motionLife==Life)return;
        MotionSamples++;
        if(grounded.HasValue&&motionLife==Life&&tick==motionTick+1)
        {if(grounded.Value&&!onGround.Value)VerticalTakeoffs++;if(!grounded.Value&&onGround.Value)VerticalLandings++;}
        else if(grounded.HasValue&&motionLife==Life&&tick>motionTick+1)MotionGaps+=(long)tick-motionTick-1;
        grounded=onGround;motionTick=tick;motionLife=Life;
    }

    // Claim immediately before the actual native call. An exception remains a failed
    // single attempt; an unavailable brain does not claim an attempt prematurely.
    internal bool ClaimStop()
    {
        if(!Fresh||stopClaimed)return false;
        stopClaimed=true;StopAttempts++;return true;
    }
    internal void CompleteStop(bool returned,bool coalesced)
    {entryReturned=returned;if(returned)StopReturned++;else StopFailures++;if(coalesced)CoalescedStops++;}

    // Combined L4 binding supplies the SAME shared entry result for Hold and arrival.
    // This grants no permission and performs no native call.
    internal void ObserveSharedEntry(bool returned,bool coalesced)
    {entryReturned=returned;if(coalesced)CoalescedStops++;}

    // The combined binding calls this only after a FRESH replacement Move has
    // a nonzero route outcome / outside-arrival handoff. An arrived Move must not call it.
    internal void ReleaseForMovement(uint actor,uint life,int tick,StopIntervalRelease reason)
    {
        if(reason is not (StopIntervalRelease.Translation or StopIntervalRelease.OutsideArrivalHandoff))
            throw new ArgumentOutOfRangeException(nameof(reason));
        StopOwner.Release(actor,life,tick,reason);retaskUsed=false;
        Active=false;Fresh=false;lastNativeIdle=false;entryReturned=false;
    }

    // Only the binding classifies native schedules. Unknown or discontinuous
    // readback breaks the transition witness and cannot consume a Stop permit.
    internal bool ObserveNative(bool known,bool idle,bool moving,string? schedule,int? task,int? status,int tick)
    {
        var fromSchedule=NativeSchedule;var fromTask=NativeTask;var fromStatus=NativeStatus;int fromTick=nativeTick;
        NativeSchedule=schedule;NativeTask=task;NativeStatus=status;
        if(!Fresh||!entryReturned){lastNativeIdle=false;return false;}
        if(!known){NativeReadbackGaps++;lastNativeIdle=false;nativeTick=tick;return false;}
        bool continuous=nativeTick>=0&&tick==nativeTick+1;
        if(nativeTick>=0&&tick>nativeTick+1)NativeReadbackGaps+=(long)tick-nativeTick-1;
        bool transition=continuous&&lastNativeIdle&&moving;
        lastNativeIdle=idle;nativeTick=tick;
        if(!transition||retaskUsed)
        {if(moving)UnsupportedContinuation++;return false;}
        retaskUsed=true;RetaskStopAttempts++;StopAttempts++;
        RetaskFromSchedule=fromSchedule;RetaskFromTask=fromTask;RetaskFromStatus=fromStatus;RetaskFromTick=fromTick;RetaskTriggerTick=tick;
        RetaskBeforeSchedule=schedule;RetaskBeforeTask=task;RetaskBeforeStatus=status;
        return true;
    }
    internal void CompleteRetaskStop(bool returned)
    {if(returned){RetaskStopReturned++;StopReturned++;}else{RetaskStopFailures++;StopFailures++;}}
    internal void RecordAfterRetask(bool known,string? schedule,int? task,int? status)
    {if(!known)NativeReadbackGaps++;RetaskAfterSchedule=schedule;RetaskAfterTask=task;RetaskAfterStatus=status;}

    internal bool JoinCommand(uint life,ulong epoch,int decisionTick,int tick,bool scalarFresh,bool running)
    {
        if(!Requested)return false;
        bool joined=Fresh&&Life==life&&Epoch==epoch&&decisionTick==FrameTick&&tick>=FrameTick&&scalarFresh&&running;
        if(joined)
        {JoinedCommands++;if(!frameJoined){frameJoined=true;JoinedCommandFrames++;}}
        else {GapCommands++;Active=false;Fresh=false;grounded=null;lastNativeIdle=false;}
        return joined;
    }
}
