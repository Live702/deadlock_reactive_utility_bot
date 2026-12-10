using Bot.Contracts;
namespace Bot.Utility;
public static class RuneApproachPolicy
{
    public static RuneApproachDecision Choose(bool enabled,RuneApproachObservation o)
    {
        if(!enabled||!double.IsFinite(o.MatchSeconds)||o.MatchSeconds<300||o.Site is <0 or >1||o.KnownConsumedThisWindow)return default;
        // Reuse EXACT travel/wave/danger/safe-area costs. This synthetic scalar
        // candidate is local scoring only; its identity NEVER leaves into focus.
        var score=RunePolicy.Score(o.Self,o.SitePosition,o.Health,o.MaximumHealth,o.Safety,o.WaveOpportunityCost,o.ExpectedDamage);
        return score is{} value?new(true,o.Site,o.SitePosition,value-1,"PublicSiteAndSpawnPrior;OccupancyUnknown;InspectOnly"):default;
    }
    public static int Window(double matchSeconds)=>double.IsFinite(matchSeconds)&&matchSeconds>=300?(int)Math.Floor(matchSeconds/300):-1;
}
public sealed class RuneVisitState
{
    public const double InspectionSeconds=2,TripSeconds=40,RetrySeconds=60;
    private BotSession actor;private int window=-1;private bool initialized;
    private double started,inspectAt,last=double.NegativeInfinity;
    public RuneVisitStage Stage {get;private set;}
    public double RetryAfter {get;private set;}
    public bool KnownConsumedThisWindow {get;private set;}
    public string Reason {get;private set;}="NoVisit";
    public bool Active=>Stage is RuneVisitStage.Approaching or RuneVisitStage.Inspecting or RuneVisitStage.Engaging;
    private void Prepare(BotSession owner,int spawnWindow,double now)
    {
        if(!initialized||owner!=actor||spawnWindow!=window||now<last)
        {initialized=true;actor=owner;window=spawnWindow;Stage=RuneVisitStage.Idle;RetryAfter=0;KnownConsumedThisWindow=false;}
        last=now;
    }
    public void Observe(BotSession owner,int spawnWindow,double now,bool selected,float distance,bool qualifiedPickup)
    {
        Prepare(owner,spawnWindow,now);
        if(!Active)return;
        if(!selected){End(now,"UtilityInterrupted;NoCollectionCredit");return;}
        if(now-started>=TripSeconds){End(now,"TripBudget;NoCollectionCredit");return;}
        if(qualifiedPickup){Stage=RuneVisitStage.Engaging;Reason="OwnSightQualifiedPickup;ExistingMeleeGate";return;}
        if(float.IsFinite(distance)&&distance<=200)
        {
            if(Stage!=RuneVisitStage.Inspecting){Stage=RuneVisitStage.Inspecting;inspectAt=now;}
            Reason="BoundedOwnSightInspection;OccupancyUnknown";
            if(now-inspectAt>=InspectionSeconds)End(now,"NoQualifiedPickupAfterInspection;NoCollectionCredit");
        }
        else {Stage=RuneVisitStage.Approaching;Reason="ApproachPublicSite;NoPickupClaim";}
    }
    public bool CanOffer(BotSession owner,int spawnWindow,double now)
    {Prepare(owner,spawnWindow,now);return window>=1&&!KnownConsumedThisWindow&&double.IsFinite(now)&&now>=RetryAfter;}
    public void Selected(BotSession owner,int spawnWindow,double now)
    {Prepare(owner,spawnWindow,now);if(!Active){started=now;Stage=RuneVisitStage.Approaching;Reason="WinningPublicSiteVisit";}}
    public void ObserveOwnedBuffGain(BotSession owner,int spawnWindow,double now)
    {Prepare(owner,spawnWindow,now);KnownConsumedThisWindow=true;End(now,"OwnBuffGainDuringOwnedTrip;CurrentWindowConsumed");}
    public void Refuse(double now,string why)=>End(now,why);
    private void End(double now,string why){Stage=RuneVisitStage.Backoff;RetryAfter=now+RetrySeconds;Reason=why;}
}

// Own observed effect memory follows the stable controller through pawn deaths.
// A different match/window is Unknown again; no remote actor or disappearance input.
public sealed class RuneWindowKnowledge
{
    private readonly Dictionary<(MatchId Match,BotId Seat,int Site),int> consumed=new();
    public bool Consumed(MatchId match,BotId seat,int site,int window)
        =>window>=1&&consumed.TryGetValue((match,seat,site),out int seen)&&seen==window;
    public void ObserveOwnedBuffGain(MatchId match,BotId seat,int site,int window)
    {if(site is >=0 and <=1&&window>=1)consumed[(match,seat,site)]=window;}
}
