namespace MetaBot.Movement.Legacy;

// Adapter lifecycle only: never completes a Utility goal or modifies an intent.
internal sealed class HoldDeliveryState
{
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
        if(edge){Edge++;stopClaimed=false;}
        Life=life;Epoch=epoch;FrameTick=tick;Requested=hold;Fresh=hold&&fresh;Active=Fresh;
        if(hold&&newFrame){RequestedFrames++;if(fresh)ExpectedCommandFrames++;else InvalidFrames++;}
        if(!hold||!fresh){stopClaimed=false;grounded=null;}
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
    {if(returned)StopReturned++;else StopFailures++;if(coalesced)CoalescedStops++;}

    internal bool JoinCommand(uint life,ulong epoch,int decisionTick,int tick,bool scalarFresh,bool running)
    {
        if(!Requested)return false;
        bool joined=Fresh&&Life==life&&Epoch==epoch&&decisionTick==FrameTick&&tick>=FrameTick&&scalarFresh&&running;
        if(joined)
        {JoinedCommands++;if(!frameJoined){frameJoined=true;JoinedCommandFrames++;}}
        else GapCommands++;
        return joined;
    }
}
