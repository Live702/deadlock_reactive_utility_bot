namespace MetaBot.Movement.Legacy;

[Flags]
internal enum HoldIntentCensorReason
{
    None=0,HoldEnd=1,CaptureEnd=2,RetaskIntervention=4,CallbackGap=8,
    UnjoinedOrStale=16,ScopeChange=32,NonfiniteAxes=64,MechanicalHandoff=128,OwnerGap=256,LifeEnd=512,ClockUnknown=1024
}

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
    internal long IdleWitnessUnknownFrames,RawNativeReadFailures;
    internal long RetaskStopAttempts,RetaskStopReturned,RetaskStopFailures,NativeReadbackGaps,UnsupportedContinuation;
    internal string? NativeSchedule,RetaskBeforeSchedule,RetaskAfterSchedule,RetaskFromSchedule;
    internal int? RetaskFromTask,RetaskFromStatus;internal int RetaskFromTick,RetaskTriggerTick;
    internal int? NativeTask,NativeStatus,RetaskBeforeTask,RetaskBeforeStatus,RetaskAfterTask,RetaskAfterStatus;
    private bool entryReturned,retaskUsed,lastNativeIdle;
    private int nativeTick=-1;
    private bool stopClaimed,frameJoined;
    internal bool PendingCommandFrame=>Fresh&&!frameJoined;
    internal const int NativeIntentPersistenceTicks=8;
    internal const float RetaskMinimumGameSeconds=2;
    internal float? LastRetaskAttemptGameTime,LastRateLimitedGameTime;
    internal long RetaskRateLimitedEpisodes,RetaskRateLimitedTicks;
    private bool rateLimitedInEpisode;

    internal int NativeIntentStreak {get;private set;}
    internal int NativeIntentTick {get;private set;}=-1;
    internal long NativeIntentSamples,NativeIntentGaps,NativeIntentDuplicates,OwnedAxesNonzeroFrames;
    internal ulong IntentReceiptRevision {get;private set;}
    internal long NativeIntentWindowStarts,NativeIntentWindowResets;
    internal int? NativeIntentWindowStartedTick,NativeIntentWindowResetTick;
    internal string? NativeIntentWindowResetReason;
    private void ResetNativeIntentWindow(int tick,string reason)
    {
        if(NativeIntentStreak>0){NativeIntentWindowResets++;NativeIntentWindowResetTick=tick;NativeIntentWindowResetReason=reason;}
        NativeIntentStreak=0;
    }

    internal int? EntryStopIntentTick,EntryIntentZeroLatencyTicks,EntryFirstObservedNonzeroTicks;
    internal int? RetaskStopIntentTick,RetaskIntentZeroLatencyTicks,RetaskFirstObservedNonzeroTicks;
    internal bool EntryIntentLatencyCensored,RetaskIntentLatencyCensored;
    internal HoldIntentCensorReason EntryIntentCensorReasons,RetaskIntentCensorReasons;
    internal float? NativeBeforeForward,NativeBeforeLeft,OwnedAfterForward,OwnedAfterLeft;
    private bool entryLatencyPending,retaskLatencyPending;
    private uint intentBrain;

    // Only a RETURNED shared-owner entry starts latency and persistence evidence.
    internal void RecordSharedStopReturned(int tick,bool retask=false)
    {
        if(retask){RetaskStopIntentTick=tick;RetaskIntentZeroLatencyTicks=null;RetaskFirstObservedNonzeroTicks=null;RetaskIntentLatencyCensored=false;RetaskIntentCensorReasons=HoldIntentCensorReason.None;retaskLatencyPending=true;}
        else{EntryStopIntentTick=tick;EntryIntentZeroLatencyTicks=null;EntryFirstObservedNonzeroTicks=null;EntryIntentLatencyCensored=false;EntryIntentCensorReasons=HoldIntentCensorReason.None;entryLatencyPending=true;}
        ResetNativeIntentWindow(tick,retask?"re-stop-returned":"entry-stop-returned");IntentReceiptRevision++;
    }

    // Same callback's pre-composition native axes and final OWNED axes. No pose,
    // velocity, schedule or task is a movement-intent witness.
    internal bool ObserveNativeIntent(uint actor,uint life,uint brain,int tick,bool joined,
        float nativeForward,float nativeLeft,float ownedForward,float ownedLeft,float gameTime)
    {
        if(tick==NativeIntentTick&&life==Life&&brain==intentBrain){NativeIntentDuplicates++;return false;}
        bool consecutive=NativeIntentTick>=0&&tick==NativeIntentTick+1&&intentBrain==brain;
        bool firstCallbackGap=NativeIntentTick<0&&entryLatencyPending&&!EntryIntentLatencyCensored&&
            EntryStopIntentTick is{} returnedTick&&(long)tick-returnedTick>1;
        if((NativeIntentTick>=0&&!consecutive)||firstCallbackGap){NativeIntentGaps++;ResetNativeIntentWindow(tick,"callback-gap");CensorIntentLatency(HoldIntentCensorReason.CallbackGap);}
        NativeIntentTick=tick;intentBrain=brain;
        NativeBeforeForward=float.IsFinite(nativeForward)?nativeForward:null;NativeBeforeLeft=float.IsFinite(nativeLeft)?nativeLeft:null;
        OwnedAfterForward=float.IsFinite(ownedForward)?ownedForward:null;OwnedAfterLeft=float.IsFinite(ownedLeft)?ownedLeft:null;
        // Native command T precedes frame T: its already-joined scalar lease was
        // delivered in frame T-1. Permit that one-tick phase offset, never older
        // frames, future observations, or an owner from a different frame.
        long frameAge=(long)tick-FrameTick;
        bool fresh=Fresh&&joined&&frameAge is >=0 and <=1&&Life==life&&StopOwner.Active&&StopOwner.ObservationFresh&&
            StopOwner.Actor==actor&&StopOwner.Life==life&&StopOwner.Brain==brain&&
            StopOwner.ObservedTick==FrameTick&&StopOwner.EntryReturned;
        bool finite=NativeBeforeForward.HasValue&&NativeBeforeLeft.HasValue&&OwnedAfterForward.HasValue&&OwnedAfterLeft.HasValue;
        if(!float.IsFinite(gameTime)){NativeIntentGaps++;ResetNativeIntentWindow(tick,"clock-unknown");CensorIntentLatency(HoldIntentCensorReason.ClockUnknown);return false;}
        if(!fresh||!finite){NativeIntentGaps++;ResetNativeIntentWindow(tick,!fresh?"unjoined-or-owner-gap":"nonfinite-axes");CensorIntentLatency(!finite?HoldIntentCensorReason.NonfiniteAxes:!joined||!Fresh?HoldIntentCensorReason.UnjoinedOrStale:HoldIntentCensorReason.OwnerGap);return false;}
        NativeIntentSamples++;
        bool nativeNonzero=nativeForward!=0||nativeLeft!=0;
        ObserveIntentLatency(tick,nativeNonzero);
        bool ourAxesZero=ownedForward==0&&ownedLeft==0;
        if(!ourAxesZero){OwnedAxesNonzeroFrames++;ResetNativeIntentWindow(tick,"owned-axes-nonzero");return false;}
        if(!EntryStopIntentTick.HasValue||tick<=EntryStopIntentTick.Value){ResetNativeIntentWindow(tick,"not-after-return");return false;}
        if(!nativeNonzero){ResetNativeIntentWindow(tick,"native-intent-zero");return false;}
        if(NativeIntentStreak==0){NativeIntentWindowStarts++;NativeIntentWindowStartedTick=tick;}
        NativeIntentStreak=consecutive?Math.Min(NativeIntentStreak+1,NativeIntentPersistenceTicks):1;
        if(retaskUsed){UnsupportedContinuation++;return false;}
        if(NativeIntentStreak<NativeIntentPersistenceTicks)return false;
        if(LastRetaskAttemptGameTime is{} last&&gameTime-last<RetaskMinimumGameSeconds)
        {
            RetaskRateLimitedTicks++;LastRateLimitedGameTime=gameTime;
            if(!rateLimitedInEpisode){rateLimitedInEpisode=true;RetaskRateLimitedEpisodes++;IntentReceiptRevision++;}
            return false;
        }
        LastRetaskAttemptGameTime=gameTime;

        // A second Stop intervenes in the first Stop's observation window.
        // Do not attribute a later zero to the entry Stop alone.
        CensorIntentLatency(HoldIntentCensorReason.RetaskIntervention);
        retaskUsed=true;RetaskStopAttempts++;StopAttempts++;RetaskTriggerTick=tick;IntentReceiptRevision++;
        return true;
    }
    private void ObserveIntentLatency(int tick,bool nonzero)
    {
        if(EntryStopIntentTick is{} entry&&tick>entry)
        {
            if(nonzero&&EntryFirstObservedNonzeroTicks is null){EntryFirstObservedNonzeroTicks=tick-entry;IntentReceiptRevision++;}
            if(!nonzero&&entryLatencyPending){if(!EntryIntentLatencyCensored)EntryIntentZeroLatencyTicks=tick-entry;entryLatencyPending=false;IntentReceiptRevision++;}
        }
        if(RetaskStopIntentTick is{} retask&&tick>retask)
        {
            if(nonzero&&RetaskFirstObservedNonzeroTicks is null){RetaskFirstObservedNonzeroTicks=tick-retask;IntentReceiptRevision++;}
            if(!nonzero&&retaskLatencyPending){if(!RetaskIntentLatencyCensored)RetaskIntentZeroLatencyTicks=tick-retask;retaskLatencyPending=false;IntentReceiptRevision++;}
        }
    }
    internal void CloseLifeIntentTelemetry()=>CensorIntentLatency(HoldIntentCensorReason.LifeEnd);
    internal void CloseIntentTelemetry()=>CensorIntentLatency(HoldIntentCensorReason.CaptureEnd);
    private void CensorIntentLatency(HoldIntentCensorReason reason)
    {
        // Reasons accumulate: a later Hold end must never erase an earlier gap.
        if(entryLatencyPending)
        {
            var reasons=EntryIntentCensorReasons|reason;
            if(reasons!=EntryIntentCensorReasons){EntryIntentCensorReasons=reasons;IntentReceiptRevision++;}
            EntryIntentLatencyCensored=true;
        }
        if(retaskLatencyPending)
        {
            var reasons=RetaskIntentCensorReasons|reason;
            if(reasons!=RetaskIntentCensorReasons){RetaskIntentCensorReasons=reasons;IntentReceiptRevision++;}
            RetaskIntentLatencyCensored=true;
        }
    }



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
        bool lifeChanged=Life!=life;
        bool newScope=lifeChanged||Epoch!=epoch;
        // An epoch alone is not a physical movement handoff. Only life or the
        // explicit mechanical release renews this episode's quota.
        if(lifeChanged){retaskUsed=false;rateLimitedInEpisode=false;}
        if(newScope){ResetNativeIntentWindow(tick,"scope-change");NativeIntentTick=-1;CensorIntentLatency(lifeChanged?HoldIntentCensorReason.ScopeChange|HoldIntentCensorReason.LifeEnd:HoldIntentCensorReason.ScopeChange);}
        if(edge){Edge++;stopClaimed=false;entryReturned=false;lastNativeIdle=false;nativeTick=-1;grounded=null;}
        Life=life;Epoch=epoch;FrameTick=tick;Requested=hold;Fresh=hold&&fresh;Active=Fresh;
        if(hold&&newFrame){RequestedFrames++;if(fresh)ExpectedCommandFrames++;else InvalidFrames++;}
        if(!hold||!fresh){stopClaimed=false;grounded=null;lastNativeIdle=false;ResetNativeIntentWindow(tick,"stale-or-nonhold");CensorIntentLatency(!hold?HoldIntentCensorReason.HoldEnd:HoldIntentCensorReason.UnjoinedOrStale);}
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
        StopOwner.Release(actor,life,tick,reason);retaskUsed=false;rateLimitedInEpisode=false;
        Active=false;Fresh=false;lastNativeIdle=false;entryReturned=false;ResetNativeIntentWindow(tick,"mechanical-handoff");CensorIntentLatency(HoldIntentCensorReason.MechanicalHandoff);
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
        else {GapCommands++;Active=false;Fresh=false;grounded=null;lastNativeIdle=false;ResetNativeIntentWindow(tick,"stale-or-nonhold");CensorIntentLatency(HoldIntentCensorReason.UnjoinedOrStale);}
        return joined;
    }
}
