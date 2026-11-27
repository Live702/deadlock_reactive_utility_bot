using Bot.Contracts;

namespace Bot.Utility;

public static class RunePolicy
{
    // Utility priors only; native availability is never inferred from the clock.
    public const float Value=12,TravelSpeed=280,TravelWeight=.4f;
    public static RuneDecision Choose(bool enabled,RuneObservation o)
    {
        if(!enabled||!o.Unlocked||!double.IsFinite(o.MatchSeconds)||o.MatchSeconds<300
            ||!float.IsFinite(o.Health)||o.Health<=0||!float.IsFinite(o.MaximumHealth)||o.MaximumHealth<=0
            ||!Finite(o.Self)||!float.IsFinite(o.WaveOpportunityCost)||o.WaveOpportunityCost<0)return default;
        RuneDecision best=default;
        foreach(ref readonly var p in o.Pickups.AsSpan())
        {
            if(p.Site is <0 or >1||p.Entity.Id.Value==0||p.Entity.Match!=o.Envelope.Actor.Match||!p.OwnSight
                ||p.Active!=true||p.Interactive!=true||!Finite(p.Position))continue;
            if(Score(o.Self,p.Position,o.Health,o.MaximumHealth,o.Safety,o.WaveOpportunityCost,o.ExpectedDamage) is not{} score)continue;
            if(!best.Offer||score>best.Score||score==best.Score&&p.Entity.Id.Value<best.Pickup.Id.Value)
                best=new(true,p.Entity,p.Site,p.Position,score,"OwnSightActiveInteractiveHeavyRune");
        }
        return best;
    }
    public static float? Score(WorldPoint self,WorldPoint point,float hp,float maximum,PhaseSafetyState state,float waveCost,float? damage)
    {
        if(!Finite(self)||!Finite(point)||!float.IsFinite(hp)||hp<=0||!float.IsFinite(maximum)||maximum<=0||!float.IsFinite(waveCost)||waveCost<0)return null;
        float safety=state switch{PhaseSafetyState.Safe=>0,PhaseSafetyState.Dangerous=>16,_=>8};
        float incoming=damage is{} d&&float.IsFinite(d)&&d>=0?d/Math.Max(1,hp)*4:.6f;
        float value=Value-Distance(self,point)/TravelSpeed*TravelWeight-waveCost-safety-incoming-4*MathF.Pow(1-Math.Clamp(hp/maximum,0,1),2);
        return float.IsFinite(value)?value:null;
    }
    private static bool Finite(WorldPoint p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
    private static float Distance(WorldPoint a,WorldPoint b)
        =>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y)+(a.Z-b.Z)*(a.Z-b.Z));
}

// The .8/1.2 timings reuse the existing MeleePulse developer candidate. They are
// not a native threshold or a verified heavy strike. Each site has its own state.
public sealed class RuneMeleeState
{
    public const double HeavyHoldSeconds=.8,RecoverySeconds=1.2,TripSeconds=20;
    public const int MaximumAttempts=3;
    private BotSession actor;private EntityRef target;private bool started,holding;
    private double tripAt,chargeAt,nextAttempt,lastTime=double.NegativeInfinity;
    public int Attempts {get;private set;}
    public bool Exhausted {get;private set;}
    public bool CanOffer(BotSession owner,EntityRef pickup,double now)
        =>!started||owner!=actor||pickup!=target||!Exhausted&&double.IsFinite(now)&&now>=tripAt&&now-tripAt<TripSeconds;
    public void Selected(BotSession owner,EntityRef pickup,double now)
    {
        if(!started||owner!=actor||pickup!=target||now<lastTime)
        {actor=owner;target=pickup;tripAt=now;started=true;holding=false;Attempts=0;Exhausted=false;nextAttempt=now;}
        lastTime=now;
    }
    public RuneMeleeDecision Tick(in RuneMeleeObservation o)
    {
        bool identity=started&&o.Actor==actor&&o.Pickup==target&&o.Pickup.Match==o.Actor.Match;
        bool current=identity&&double.IsFinite(o.Time)&&o.Time>=lastTime&&o.Selected&&o.FreshOwnSight
            &&o.Active==true&&o.Interactive==true&&o.InRadius&&o.Facing&&o.BindingKnown;
        if(!current)
        {
            bool release=holding&&identity;holding=false;
            return new(release?RuneMeleeAction.Release:RuneMeleeAction.None,Attempts,Exhausted,"NoCurrentQualifiedRune");
        }
        lastTime=o.Time;
        if(o.Time-tripAt>=TripSeconds){Exhausted=true;bool release=holding;holding=false;return new(release?RuneMeleeAction.Release:RuneMeleeAction.None,Attempts,true,"TripBudget");}
        if(holding)
        {
            if(o.Time-chargeAt<HeavyHoldSeconds)return new(RuneMeleeAction.HoldHeavy,Attempts,false,"HeavyHoldCandidate");
            holding=false;nextAttempt=o.Time+RecoverySeconds;
            if(Attempts>=MaximumAttempts)Exhausted=true;
            return new(RuneMeleeAction.Release,Attempts,Exhausted,"HeavyReleaseCandidate");
        }
        if(Exhausted||o.Time<nextAttempt||o.Ready!=true)return new(RuneMeleeAction.None,Attempts,Exhausted,"RecoveryOrUnavailable");
        Attempts++;chargeAt=o.Time;holding=true;
        return new(RuneMeleeAction.HoldHeavy,Attempts,false,"BeginHeavyCandidate");
    }
}

// Input adapter seam: Weapon1 INPUT bit32, never the heavy DAMAGE flag bit33.
public static class RuneButtonDelivery
{
    public const ulong Weapon1=1UL<<32;
    public static (ulong Block,ulong Force) Compose(BotSession leaseActor,BotSession currentActor,
        int frameTick,int commandTick,bool selected,RuneMeleeAction action,bool ownedButton)
    {
        if(leaseActor!=currentActor)return (0,0); // Never release another life's input.
        bool fresh=commandTick>=frameTick&&(long)commandTick-frameTick<=1;
        if(fresh&&selected&&action==RuneMeleeAction.HoldHeavy)return (0,Weapon1);
        return ownedButton||fresh&&action==RuneMeleeAction.Release?(Weapon1,0UL):(0UL,0UL);
    }
}
