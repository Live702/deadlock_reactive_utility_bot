using Bot.Contracts;
namespace Bot.Utility;
public static class RuneCollectionPolicy
{
    // Developer utility prior: actual current pickup is worth more than unknown occupancy.
    // All existing health/wave/safety/damage/travel costs and native melee gates remain.
    public const float CurrentPickupBonus=12;
    public static RuneDecision Choose(bool enabled,RuneObservation observation)
    {
        var choice=RunePolicy.Choose(true,observation);
        return enabled&&choice.Offer?choice with{Score=choice.Score+CurrentPickupBonus,Reason=choice.Reason+";CurrentOwnPickupValue+12"}:choice;
    }
    // A nearby upper surface is observed support, NOT proof of a connected route.
    public static bool GroundAtPickupElevation(WorldPoint pickup,Optional<WorldPoint> snapped,float radius)
    {
        if(!snapped.HasValue||!Finite(pickup)||!Finite(snapped.Value)||!float.IsFinite(radius)||radius<=0)return false;
        var p=snapped.Value;float dx=p.X-pickup.X,dy=p.Y-pickup.Y,dz=p.Z-pickup.Z;
        return dx*dx+dy*dy+dz*dz<=radius*radius&&MathF.Abs(dz)<=100;
    }
    private static bool Finite(WorldPoint p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
    public static string GateBlocker(RuneMeleeObservation o)
        =>!o.Selected?"NotSelectedKnownPickup":!o.FreshOwnSight?"OwnSightMissing":o.Active!=true?"ActiveNotTrue":o.Interactive!=true?"InteractiveNotTrue"
        :!o.InRadius?"Outside85u":!o.Facing?"OutsideFacingCone":!o.BindingKnown?"MeleeBindingUnknown":o.Ready!=true?"MeleeNotReady":"QualifiedExistingHeavyStateMachine";
}

// Owned trip budget. Public spawn-window changes cannot erase a failed-climb backoff.
public sealed class RuneClimbProgress
{
    public const double ClimbSeconds=20,BackoffSeconds=300;
    private BotSession owner;private bool initialized;private double last=double.NegativeInfinity;
    public bool Active {get;private set;} public bool EverAbove600 {get;private set;}
    public float? HighestObservedZ {get;private set;} public double Started {get;private set;} public double RetryAfter {get;private set;}
    public string Reason {get;private set;}="NoSelectedClimb";
    private void Prepare(BotSession actor,double now)
    {
        if(!initialized||owner!=actor||now<last)
        {initialized=true;owner=actor;Active=false;EverAbove600=false;HighestObservedZ=null;RetryAfter=0;Reason="NewLifeOrClock";}
        last=now;
    }
    private void Height(float z)
    {if(!float.IsFinite(z))return;HighestObservedZ=HighestObservedZ.HasValue?Math.Max(HighestObservedZ.Value,z):z;EverAbove600|=z>600;}
    public bool CanOffer(BotSession actor,double now){Prepare(actor,now);return double.IsFinite(now)&&now>=RetryAfter;}
    public void Selected(BotSession actor,double now,float ownZ)
    {
        Prepare(actor,now);if(Active||!double.IsFinite(now)||now<RetryAfter)return;
        Active=true;Started=now;EverAbove600=false;HighestObservedZ=null;Height(ownZ);Reason="Selected;ObserveOwnClimb";
    }
    // true requests withdrawal of this offer, never an engine Stop or movement veto.
    public bool Observe(BotSession actor,double now,bool selected,float ownZ)
    {
        Prepare(actor,now);if(!Active)return false;
        if(!selected){Active=false;Reason="UtilityInterrupted;ClimbUnproved";return false;}
        Height(ownZ);
        if(!EverAbove600&&now-Started>=ClimbSeconds)
        {Active=false;RetryAfter=now+BackoffSeconds;Reason="NoClimbProgress";return true;}
        Reason=EverAbove600?"OwnZAbove600Observed;ArrivalStillUnproved":"AwaitOwnZAbove600";return false;
    }
}
