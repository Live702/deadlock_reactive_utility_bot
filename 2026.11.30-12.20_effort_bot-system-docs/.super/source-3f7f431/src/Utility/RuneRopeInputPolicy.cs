using Bot.Contracts;
namespace Bot.Utility;

public readonly record struct RuneRopeInput(bool Attach,bool Ascend,string Reason);
public sealed class RuneRopeInputPolicy
{
    // Bounded ordinary-input attempt; .25s exceeds the sourced .15s activation
    // hold. Retry/timeout are developer budgets, not native success criteria.
    public const double AttachHoldSeconds=.25,AttachRetrySeconds=.75,ClimbBudgetSeconds=8;
    public const int MaximumAttachAttempts=3;
    private BotSession owner;private ulong rope;private bool active,initialized;
    private double attachAt=double.NegativeInfinity,nextAttach,climbAt=double.NaN,last=double.NegativeInfinity;
    public int Attempts {get;private set;}
    public bool Begin(BotSession actor,ulong ropeHandle,double now)
    {
        if(!double.IsFinite(now))return false;
        bool started=!initialized||owner!=actor||rope!=ropeHandle||!active||now<last;
        if(started)
        {initialized=true;owner=actor;rope=ropeHandle;active=true;Attempts=0;attachAt=double.NegativeInfinity;nextAttach=now;climbAt=double.NaN;}
        last=now;return started;
    }
    public RuneRopeInput Tick(BotSession actor,double now,bool selected,RunePlatformStage stage,bool inputBindingKnown,bool available,bool? nearRope,bool ropeMatches)
    {
        if(!active||actor!=owner||!double.IsFinite(now)||now<last)return new(false,false,"NoCurrentOwnedAccessTrip");
        last=now;
        if(!selected){active=false;return new(false,false,"UtilityInterrupted;ReleaseOwnedInput");}
        if(!inputBindingKnown)return new(false,false,"NativeRopeInputBindingUnknown");
        if(stage==RunePlatformStage.Climb)
        {
            if(!ropeMatches)return new(false,false,"NativeRopeMismatch;NoOverride");
            if(double.IsNaN(climbAt))climbAt=now;
            return now-climbAt<ClimbBudgetSeconds?new(false,true,"OwnMatchingNativeClimb;OrdinaryAscent")
                :new(false,false,"ClimbInputBudget;ReleaseOwnedInput");
        }
        if(stage!=RunePlatformStage.Attach||nearRope!=true)return new(false,false,"NoCurrentOwnedRopeProximity");
        if(now-attachAt<AttachHoldSeconds)return new(true,false,"BoundedAttachHold");
        if(!available||now<nextAttach||Attempts>=MaximumAttachAttempts)return new(false,false,"AttachNotReadyOrBoundedRetry");
        attachAt=now;nextAttach=now+AttachRetrySeconds;Attempts++;return new(true,false,"OrdinaryAttachAttempt");
    }
    // 6877 native ClimbRope: held Mantle ascends; fresh Mantle/Zipline
    // while attached jumps off. AbilityThink Force creates a fresh press each
    // tick, so deliver these bits in ordinary usercmds with one changed edge.
    public const ulong UpHeld=(1UL<<48)|(1UL<<56),Down=(1UL<<2)|(1UL<<59),Control=UpHeld|Down;
    public static RuneRopeCommand Compose(BotSession owner,BotSession current,int frame,int tick,bool selected,ulong requested,
        bool owned,ulong previousHeld,bool nativeAttached,bool roofDetached,ulong held,ulong changed,ulong scroll)
    {
        bool fresh=RunePlatformAccessPolicy.Fresh(owner,current,frame,tick,selected);
        if(owner!=current)return new(false,held,changed,scroll,false,0,"OtherLife;NoOverride");
        ulong desired=fresh&&!roofDetached?requested&UpHeld:0;
        // Native can attach between the Plan sample and this command. Never
        // acquire a new lease by pressing an attached actor's detach buttons.
        if(!owned&&(desired==0||nativeAttached))return new(false,held,changed,scroll,false,0,"NoOwnedAttach;NativeUntouched");
        ulong mask=desired!=0?Control:UpHeld;
        ulong edges=(previousHeld^desired)&UpHeld;
        return new(true,(held&~mask)|desired,(changed&~mask)|edges,scroll&~mask,desired!=0,desired,
            desired!=0?owned?"ContinuousOwnedHold;NoRepeatedPress":"FirstOwnedAttachPress":"ReleaseOwnedRopeHold");
    }
}
public readonly record struct RuneRopeCommand(bool Applied,ulong Held,ulong Changed,ulong Scroll,bool Owned,ulong Delivered,string Reason);
