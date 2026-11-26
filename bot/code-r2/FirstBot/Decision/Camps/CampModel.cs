using System.Numerics;
using System.Text.Json;
using MetaBot.Decision.Selection;
namespace MetaBot.Decision.Camps;

// Numerical hypotheses, never native constants or calibrated survival guarantees.
public sealed record SideCampProfile(float MarginFraction,float RiskWeight,float RiskScaleFraction,float UnknownRiskCost,
    float Bias,float RateScale,float PushScale,float PushWeight,float HealthWeight,float PendingWeight,float LatenessWeight,
    float TravelScale,float CollectionSeconds,float DelaySeconds,float ExitSeconds,float PendingBurst,float DpsLowerFactor,
    float MemberDpsUpper,float MemberRegenUpper,float RewardLower,float DeadlinePriorSeconds,float MaxEvidenceAge,float SlotTolerance,float TravelSpeedLower,float IncomingRateFactor,float UnseenThreatDpsUpper)
{
    // n1-directed optional roster MEMORY calibration, not a current-vision lease.
    // Retained line146685 spans65/64 seconds across already admitted members.
    public float RosterObservedSpanSeconds {get;init;}
    public float RosterMemoryMultiplier {get;init;}
    public float RosterMemoryCapSeconds {get;init;}
    public float RosterMaxEvidenceAge=>RosterObservedSpanSeconds>0
        ?MathF.Max(MaxEvidenceAge,MathF.Min(RosterMemoryCapSeconds,RosterObservedSpanSeconds*RosterMemoryMultiplier)):MaxEvidenceAge;
    public static SideCampProfile Read(JsonElement json)
    {
        var p=JsonSerializer.Deserialize<SideCampProfile>(json.GetRawText(),new JsonSerializerOptions{PropertyNameCaseInsensitive=true})??throw new InvalidDataException("Missing camp priors");
        foreach(var field in typeof(SideCampProfile).GetProperties())if(field.GetValue(p) is float x&&(!float.IsFinite(x)||x<0))throw new InvalidDataException("Invalid camp prior");
        if(p.MarginFraction>=1||p.RiskScaleFraction<=0||p.RateScale<=0||p.PushScale<=0||p.MaxEvidenceAge<=0||p.SlotTolerance<=0||p.DpsLowerFactor<=0||p.DpsLowerFactor>1||p.DeadlinePriorSeconds<=0||p.MemberDpsUpper<=0||p.TravelSpeedLower<=0||p.IncomingRateFactor<1||p.RiskWeight>1000000000||p.UnknownRiskCost>1000000000000||p.RiskWeight<100000||p.UnknownRiskCost<p.RiskWeight)throw new InvalidDataException("Unsupported camp risk/profile scales");
        if(p.RosterObservedSpanSeconds>0&&(p.RosterMemoryMultiplier<1||p.RosterMemoryCapSeconds<p.MaxEvidenceAge||p.RosterMemoryCapSeconds>2))throw new InvalidDataException("Unsupported bounded roster memory calibration");
        return p;
    }
}
public readonly record struct CampProjection(Estimate ClearSeconds,Estimate FinishHealth,Estimate Reserve,Estimate Surplus,string Gap)
{
    public bool Supported=>Surplus.HasValue;
}
public static class CampSurvival
{
    public static bool Upper(Estimate e,out float value)
    {value=0;return e.TryValue(out float x)&&float.IsFinite(e.Spread)&&e.Spread>=0&&float.IsFinite(e.Precision)&&e.Precision>=0&&float.IsFinite(value=x+e.Spread+e.Precision)&&value>=0;}
    public static bool Lower(Estimate e,out float value)
    {value=0;return e.TryValue(out float x)&&float.IsFinite(e.Spread)&&e.Spread>=0&&float.IsFinite(e.Precision)&&e.Precision>=0&&float.IsFinite(value=MathF.Max(0,x-e.Spread-e.Precision));}
    public static CampProjection Project(Estimate ownHp,Estimate maxHp,Estimate remainingHp,Estimate netDps,Estimate incomingDps,Estimate exitSeconds,Estimate burst,SideCampProfile p,bool complete=true,bool attackSupported=true)
    {
        string gap=!complete?"IncompleteRoster":!attackSupported?"UnsupportedAttackCapability":"UnsupportedFiniteBounds";
        if(!complete||!attackSupported||!Lower(ownHp,out float hp)||!Upper(maxHp,out float max)||max<=0||!Upper(remainingHp,out float remaining)||!Lower(netDps,out float outgoing)||outgoing<=0||!Upper(incomingDps,out float incoming)||!Upper(exitSeconds,out float exit)||!Upper(burst,out float pending))return new(default,default,default,default,gap);
        float clear=remaining/outgoing,finish=hp-incoming*clear,reserve=p.MarginFraction*max+incoming*exit+pending,surplus=finish-reserve;
        if(!float.IsFinite(clear)||!float.IsFinite(finish)||!float.IsFinite(reserve)||!float.IsFinite(surplus))return new(default,default,default,default,"NonfiniteProjection");
        Estimate E(float x)=>Estimate.From(x,SourceId.Assessment,age:MathF.Max(remainingHp.Age,incomingDps.Age),estimated:true);
        return new(E(clear),E(finish),E(reserve),E(surplus),"None");
    }
    public static float Cost(CampProjection result,Estimate maxHp,SideCampProfile p)
    {
        if(!result.Surplus.TryValue(out float surplus)||!Upper(maxHp,out float maximum)||maximum<=0)return p.UnknownRiskCost;
        // Continuous finite softplus, not an HP eligibility gate. Charge a
        // shrinking cost even before the reserve boundary so a tiny deficit
        // does not retain a lucrative incumbent through stickiness.
        float ratio=Math.Clamp(-surplus/(maximum*p.RiskScaleFraction),-80,32);
        float softplus=ratio>20?ratio:ratio< -10?MathF.Exp(ratio):(float)Math.Log(1+Math.Exp(ratio));
        return p.RiskWeight*softplus;
    }
    public static float EscapeCost(Estimate hp,Estimate maximum,Estimate incoming,Estimate exit,Estimate pending,SideCampProfile p)
        =>Cost(Project(hp,maximum,Estimate.From(0,SourceId.Assessment),Estimate.From(1,SourceId.Assessment),incoming,exit,pending,p),maximum,p);
}
public readonly record struct CampOpportunity(Estimate Souls,Estimate OutboundSeconds,Estimate ReturnSeconds,Estimate DeadlineSeconds,Estimate PushedProgress,Estimate PendingLaneHits,Estimate OtherThreat,Estimate HealthFraction);
public readonly record struct CampScore(Estimate Score,float Income,float Pushed,float Health,float Pending,float Lateness,float Risk,float Travel,Estimate TripSeconds,Estimate DeadlineSlack);
public static class CampUtility
{
    public static CampScore Score(CampOpportunity o,CampProjection survival,Estimate maxHp,SideCampProfile p)
    {
        float outbound=0,back=0,clear=0;
        bool timing=CampSurvival.Upper(o.OutboundSeconds,out outbound)&&CampSurvival.Upper(o.ReturnSeconds,out back)&&CampSurvival.Upper(survival.ClearSeconds,out clear);
        float trip=timing?outbound+back+clear+p.CollectionSeconds+p.DelaySeconds:0;
        bool tripKnown=timing&&float.IsFinite(trip)&&trip>0;
        float income=tripKnown&&CampSurvival.Lower(o.Souls,out float souls)?MathF.Log(Math.Clamp((souls/trip)/(souls/trip+p.RateScale),.000001f,1)):MathF.Log(.000001f);
        float pushed=o.PushedProgress.TryValue(out float progress)?-p.PushWeight*Softplus(-progress/p.PushScale):-p.PushWeight*Softplus(2);
        float health=o.HealthFraction.TryValue(out float h)?p.HealthWeight*MathF.Log(Math.Clamp(h,.000001f,1)):p.HealthWeight*MathF.Log(.1f);
        // No admitted hits is NOT a proof of no hidden/deferred opportunities.
        float pending=-p.PendingWeight*(o.PendingLaneHits.TryValue(out float count)?MathF.Max(0,count):2);
        bool deadline=CampSurvival.Lower(o.DeadlineSeconds,out float end)&&tripKnown;
        float slack=deadline?end-trip:0;
        float lateness=-p.LatenessWeight*(deadline?MathF.Max(0,-slack)/p.DeadlinePriorSeconds:1);
        float risk=CampSurvival.Cost(survival,maxHp,p);
        float travel=tripKnown?-(outbound+back)*p.TravelScale:-p.UnknownRiskCost;
        float total=p.Bias+income+pushed+health+pending+lateness+travel-risk;
        return new(Estimate.From(total,SourceId.Utility,estimated:true),income,pushed,health,pending,lateness,-risk,travel,
            tripKnown?Estimate.From(trip,SourceId.Assessment,estimated:true):default,deadline?Estimate.From(slack,SourceId.Assessment,estimated:true):default);
    }
    private static float Softplus(float x)=>x>20?x:x< -20?MathF.Exp(x):MathF.Log(1+MathF.Exp(x));
}
