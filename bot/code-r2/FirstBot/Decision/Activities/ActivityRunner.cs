using MetaBot.Decision.Selection;
namespace MetaBot.Decision.Activities;
[Flags]
public enum Channel : byte { None=0,Move=1,Look=2,Fire=4,Melee=8,Ability=16,Buy=32 }
public enum OutcomeKind : byte { Running, Deferred, Completed, Abandoned, Invalidated, Failed, Interrupted, Unsupported }
public enum ExitReason : byte { BetterOption, Completed, MechanicalInvalidity, Failed, Unsupported, OwnershipLost }
public readonly record struct ActivityOutcome(OutcomeKind Kind,ushort Cause=0);
public readonly record struct ActivityContext(uint Actor,int Tick,float Time,ulong Epoch,OptionKey Option,Channel Granted);
public interface IActivity
{
    ActivityKind Kind {get;}
    Channel Channels {get;}
    void Enter(in ActivityContext context);
    ActivityOutcome Tick(in ActivityContext context);
    Estimate Viability(in ActivityContext context);
    void Exit(in ActivityContext context,ExitReason reason);
}
public sealed class ChannelClaims
{
    private readonly ulong[] owners=new ulong[6];private Channel latched;
    private static Channel Busy(Channel nativeBusy)=>(nativeBusy & (Channel.Fire|Channel.Melee|Channel.Ability)) != Channel.None
        ?nativeBusy|Channel.Fire|Channel.Melee|Channel.Ability:nativeBusy;
    public Channel Claim(ulong epoch,Channel wanted,Channel nativeBusy)
    {
        if(epoch==0)return Channel.None;Channel granted=0;var blocked=Busy(nativeBusy);
        for(int i=0;i<owners.Length;i++){var bit=(Channel)(1<<i);if((wanted&bit)!=0&&(blocked&bit)==0&&(owners[i]==0||owners[i]==epoch)){owners[i]=epoch;granted|=bit;}}
        return granted;
    }
    public Channel Release(ulong epoch,Channel nativeBusy)
    {
        Channel released=0;var busy=Busy(nativeBusy);
        for(int i=0;i<owners.Length;i++)if(owners[i]==epoch)
        {var bit=(Channel)(1<<i);if((busy&bit)!=0)latched|=bit;else{owners[i]=0;released|=bit;}}
        return released;
    }
    public void Refresh(Channel nativeBusy)
    {
        var busy=Busy(nativeBusy);
        for(int i=0;i<owners.Length;i++){var bit=(Channel)(1<<i);if((latched&bit)!=0&&(busy&bit)==0){owners[i]=0;latched&=~bit;}}
    }
    public void Clear(){Array.Clear(owners);latched=Channel.None;}
}
// Native mechanism state comes from the adapter. A low viability never forces an exit here.
public sealed class ActivityRunner
{
    private readonly ChannelClaims claims=new();private IActivity? current;private OptionKey option;private ulong epoch;
    public Channel Released {get;private set;}
    public bool Running=>current!=null;
    public void Select(IActivity activity,OptionKey next,in ActivityContext frame,Channel nativeBusy)
    {
        Released=Channel.None;claims.Refresh(nativeBusy);
        if(current==activity&&option==next)return;
        Exit(in frame,ExitReason.BetterOption,nativeBusy);current=activity;option=next;epoch++;
        var context=Context(frame,nativeBusy);activity.Enter(in context);
    }
    private ActivityContext Context(ActivityContext frame,Channel busy)=>frame with {Epoch=epoch,Option=option,Granted=current==null?Channel.None:claims.Claim(epoch,current.Channels,busy)};
    public ActivityOutcome Tick(in ActivityContext frame,Channel nativeBusy)
    {
        claims.Refresh(nativeBusy);if(current==null)return new(OutcomeKind.Deferred);
        var context=Context(frame,nativeBusy);var outcome=current.Tick(in context);
        if(outcome.Kind is OutcomeKind.Completed or OutcomeKind.Invalidated or OutcomeKind.Failed or OutcomeKind.Unsupported)
            Exit(in frame,outcome.Kind switch {OutcomeKind.Completed=>ExitReason.Completed,OutcomeKind.Invalidated=>ExitReason.MechanicalInvalidity,OutcomeKind.Unsupported=>ExitReason.Unsupported,_=>ExitReason.Failed},nativeBusy);
        return outcome;
    }
    public Estimate Viability(in ActivityContext frame,Channel busy)
    {if(current==null)return default;var context=Context(frame,busy);return current.Viability(in context);}
    private void Exit(in ActivityContext frame,ExitReason reason,Channel busy)
    {
        if(current==null)return;var context=frame with {Epoch=epoch,Option=option,Granted=Channel.None};
        try{current.Exit(in context,reason);}finally{Released|=claims.Release(epoch,busy);current=null;}
    }
    public void Yield(in ActivityContext frame)
    {try{Exit(in frame,ExitReason.OwnershipLost,Channel.None);}finally{claims.Clear();}}
}
