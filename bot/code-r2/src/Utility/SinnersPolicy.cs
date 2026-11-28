using Bot.Contracts;
namespace Bot.Utility;

// FAB ROAMING 'take sinners, if my health is above what they would deal' (USER 03:10), with n8's 6880 mechanics
// (16:20, research 2026.11.27-16.20_research_sinners-sacrifice-damage-6880): Sinner's Sacrifice is melee-only;
// every punch that takes HP makes it hit the PUNCHER for 80 + 1% of the puncher's max HP.
// N = ceil(sinner current HP / melee damage per punch of the type the adapter ACTUALLY delivers); the encounter
// upper bound is N x retaliation x margin (n8: margin at least 1.2). Unknown inputs give Unknown, never a guess.
public static class SinnersPolicy
{
    public const float RetaliationBase=80f, RetaliationMaxHpFraction=.01f, Margin=1.2f;
    public const int MaximumPunches=20; // bounds a nonsense damage read; ten light punches at base is the known worst case

    public readonly record struct Budget(bool Known,int Punches,float Retaliation,float EncounterDamageUpper,string Reason);

    public static float Retaliation(float ownMaximumHealth)=>RetaliationBase+RetaliationMaxHpFraction*ownMaximumHealth;

    public static Budget Assess(float? sinnerHealth,float? meleeDamagePerPunch,float? ownMaximumHealth)
    {
        if(sinnerHealth is not{} hp||!float.IsFinite(hp)||hp<=0)return new(false,0,0,0,"SinnerHealthUnknown");
        if(meleeDamagePerPunch is not{} dmg||!float.IsFinite(dmg)||dmg<=0)return new(false,0,0,0,"DeliveredMeleeDamageUnknown");
        if(ownMaximumHealth is not{} max||!float.IsFinite(max)||max<=0)return new(false,0,0,0,"OwnMaximumHealthUnknown");
        int punches=(int)MathF.Ceiling(hp/dmg);
        if(punches>MaximumPunches)return new(false,punches,0,0,"TooManyPunches");
        float each=Retaliation(max);
        return new(true,punches,each,punches*each*Margin,"KnownRetaliationBudget");
    }

    // The delivered type: heavy only when a true held-button transport is enabled (the Force-every-tick path is a
    // stream of presses, n2 09:05); otherwise light. A missing damage read stays Unknown.
    public static float? DeliveredDamage(bool heavyHoldDelivered,float? light,float? heavy)=>heavyHoldDelivered?heavy:light;
}

public enum SinnersMeleeAction { None, HoldHeavy, Release }
public readonly record struct SinnersMeleeObservation(BotSession Actor,EntityRef Sinner,double Time,bool Selected,bool FreshOwnSight,
    bool? SinnerAlive,bool InRange,float OwnHealth,float OwnMaximumHealth,int? SinnerHealth,float? DeliveredDamage,
    float? RequiredHoldSeconds=null,bool Threat=false);
public readonly record struct SinnersMeleeDecision(SinnersMeleeAction Action,int Attempts,bool Exhausted,string Reason);

// n2 ruling 16:44 / 16:49 (true hold extended to sinner punches), exactly:
// hold = native m_flHeavyAttackRequiredHoldTime + 0.1 s, capped at 1.0 s; a required time above 0.9 s or Unknown = no window.
// At most N windows (N at the first window) + 1 spare, and at most 8. Before EVERY window:
// own HP - remaining windows x (80 + 1% own max HP) must stay above the retreat floor; Unknown N or own HP = no window.
// Hot-stove / ThreatOverride cancels the window and releases immediately. Then release, recover, repeat.
public sealed class SinnersMeleeState
{
    public const double HoldMargin=.1,MaximumHold=1.0,MaximumRequiredHold=.9,RecoverySeconds=.6,TripSeconds=30;
    public const float RetreatFloor=.3f;
    public const int SpareWindows=1,MaximumWindows=8;
    public static double? HoldFor(float? required)
        =>required is{} r&&float.IsFinite(r)&&r>0&&r<=MaximumRequiredHold?Math.Min(r+HoldMargin,MaximumHold):null;
    double holdFor;int windowCap;
    BotSession actor;EntityRef target;bool started,holding;
    double tripAt,chargeAt,nextAttempt,lastTime=double.NegativeInfinity;
    public int Attempts {get;private set;}
    public bool Exhausted {get;private set;}
    public string LastStop {get;private set;}="";
    public void Selected(BotSession owner,EntityRef sinner,double now)
    {
        if(!started||owner!=actor||sinner!=target||now<lastTime)
        {actor=owner;target=sinner;tripAt=now;started=true;holding=false;Attempts=0;Exhausted=false;nextAttempt=now;LastStop="";windowCap=0;}
        lastTime=now;
    }
    public bool CanOffer(BotSession owner,EntityRef sinner)=>!started||owner!=actor||sinner!=target||!Exhausted;
    public SinnersMeleeDecision Tick(in SinnersMeleeObservation o)
    {
        bool identity=started&&o.Actor==actor&&o.Sinner==target&&o.Sinner.Match==o.Actor.Match;
        bool current=identity&&double.IsFinite(o.Time)&&o.Time>=lastTime&&o.Selected&&o.FreshOwnSight&&o.SinnerAlive==true&&o.InRange;
        SinnersMeleeDecision Stop(string why,bool exhaust)
        {bool release=holding;holding=false;if(exhaust){Exhausted=true;LastStop=why;}return new(release?SinnersMeleeAction.Release:SinnersMeleeAction.None,Attempts,Exhausted,why);}
        if(!current)return Stop("NoCurrentQualifiedSinner",false);
        if(o.Threat)return Stop("ThreatCancel",false);
        lastTime=o.Time;
        if(o.Time-tripAt>=TripSeconds)return Stop("TripBudget",true);
        if(holding)
        {
            if(o.Time-chargeAt<holdFor)return new(SinnersMeleeAction.HoldHeavy,Attempts,false,"HeavyHold");
            holding=false;nextAttempt=o.Time+RecoverySeconds;
            return new(SinnersMeleeAction.Release,Attempts,Exhausted,"HeavyRelease");
        }
        if(Exhausted||o.Time<nextAttempt)return new(SinnersMeleeAction.None,Attempts,Exhausted,"Recovery");
        if(!float.IsFinite(o.OwnHealth)||!float.IsFinite(o.OwnMaximumHealth)||o.OwnMaximumHealth<=0||o.OwnHealth/o.OwnMaximumHealth<=RetreatFloor)
            return Stop("AtOrBelowRetreatFloor",true);
        if(HoldFor(o.RequiredHoldSeconds) is not{} hold)return Stop("RequiredHoldUnknownOrAboveCap",true);
        var budget=SinnersPolicy.Assess(o.SinnerHealth,o.DeliveredDamage,o.OwnMaximumHealth);
        if(!budget.Known)return Stop("BudgetUnknown:"+budget.Reason,true);
        if(o.OwnHealth-budget.Punches*budget.Retaliation<=RetreatFloor*o.OwnMaximumHealth)return Stop("RemainingRetaliationBreachesRetreatFloor",true);
        if(windowCap==0)windowCap=Math.Min(budget.Punches+SpareWindows,MaximumWindows);
        if(Attempts>=windowCap)return Stop("WindowCap",true);
        Attempts++;chargeAt=o.Time;holding=true;holdFor=hold;
        return new(SinnersMeleeAction.HoldHeavy,Attempts,false,"BeginHeavy");
    }
}
