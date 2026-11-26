using System.Text.Json;
using MetaBot.Decision.Selection;
namespace MetaBot.Decision.Activities;

// Developer score-scale hypotheses, not health eligibility thresholds or a rank model.
public readonly record struct LeashHealthProfile(float RetreatWeight,float RetreatExponent,float ThreatWeight,
    float UnknownHealthBonus,float UnknownThreatFraction,float HealthyRetreatCost=0,float HomeAttractionWeight=1,float HomeStep=200,float HomeFarStep=600)
{
    public static LeashHealthProfile Read(JsonElement element)
    {
        float Read(string key)=>element.GetProperty(key).GetSingle();
        float Optional(string key,float fallback)=>element.TryGetProperty(key,out var value)?value.GetSingle():fallback;
        var p=new LeashHealthProfile(Read("retreatWeight"),Read("retreatExponent"),Read("threatWeight"),Read("unknownHealthBonus"),Read("unknownThreatFraction"),Optional("healthyRetreatCost",0),Optional("homeAttractionWeight",1),Optional("homeStep",200),Optional("homeFarStep",600));
        if(!float.IsFinite(p.RetreatWeight)||p.RetreatWeight<0||!float.IsFinite(p.RetreatExponent)||p.RetreatExponent<1||
           !float.IsFinite(p.ThreatWeight)||p.ThreatWeight<0||!float.IsFinite(p.UnknownHealthBonus)||p.UnknownHealthBonus<0||
           !float.IsFinite(p.UnknownThreatFraction)||p.UnknownThreatFraction<0||!float.IsFinite(p.HealthyRetreatCost)||p.HealthyRetreatCost<0||!float.IsFinite(p.HomeAttractionWeight)||p.HomeAttractionWeight<0||!float.IsFinite(p.HomeStep)||p.HomeStep<=0||!float.IsFinite(p.HomeFarStep)||p.HomeFarStep<p.HomeStep)throw new InvalidDataException("Invalid leash health scoring profile");
        return p;
    }
}

public static class LeashActivityScoring
{
    public const int TermCount=7; // Existing five terms, then retreat-health bonus and HP-scaled threat cost.
    public static Estimate RetreatBonus(Estimate health,Estimate maximum,LeashHealthProfile profile)
    {
        var fraction=Estimate.Divide(health,maximum);
        if(!fraction.TryValue(out float hp))return default;
        float fractionClamped=Math.Clamp(hp,0,1);
        float value=profile.RetreatWeight*MathF.Pow(1-fractionClamped,profile.RetreatExponent)-profile.HealthyRetreatCost*fractionClamped*fractionClamped;
        return Estimate.From(value,SourceId.Utility,(profile.RetreatWeight*profile.RetreatExponent+2*profile.HealthyRetreatCost)*fraction.Spread,
            fraction.Age,estimated:true);
    }

    public static Estimate Score(float positionUtility,float opportunity,Estimate budgetCost,Estimate health,Estimate maximum,
        Estimate expectedDamage,LeashHealthProfile profile,OptionKey option,OptionKey? incumbent,
        Span<float> contributions,out uint approximate)
    {
        if(contributions.Length<TermCount)throw new ArgumentException("Seven activity contribution slots required");
        contributions=contributions[..TermCount];contributions.Clear();approximate=0;
        bool retreat=option.Kind==ActivityKind.RetreatHeal;
        float baseline=option.Kind==ActivityKind.LanePresence?1:0;
        var bonus=retreat?RetreatBonus(health,maximum,profile):Estimate.From(0,SourceId.Utility);
        bool bonusPrior=!bonus.TryValue(out float healthBonus);if(bonusPrior)healthBonus=profile.UnknownHealthBonus;
        // Fields.At supplies admitted expected damage over its existing one-second horizon.
        // Unknown damage stays Unknown until the explicit dimensionless persona prior is resolved by UtilityScoring.
        var relativeThreat=retreat?Estimate.From(0,SourceId.Utility):Estimate.Divide(expectedDamage,health);
        Span<PhysicalCost> costs=stackalloc PhysicalCost[2];
        costs[0]=new(budgetCost,1,UncertainPolicy.Neutral,0,0,0);
        costs[1]=new(relativeThreat,profile.ThreatWeight,UncertainPolicy.Neutral,
            profile.UnknownThreatFraction,profile.UnknownThreatFraction,profile.UnknownThreatFraction);
        Span<UtilityTerm> trace=stackalloc UtilityTerm[4];
        trace.Clear();
        var score=UtilityScoring.Score([],costs,positionUtility+baseline+opportunity+healthBonus,option,incumbent,default,trace:trace);
        contributions[0]=positionUtility;contributions[1]=baseline;contributions[2]=opportunity;contributions[5]=healthBonus;
        foreach(ref readonly var term in trace)
            if(term.Kind==UtilityTermKind.Cost)contributions[term.Slot==0?3:6]+=term.Contribution;
            else if(term.Kind==UtilityTermKind.Switching)contributions[4]+=term.Contribution;
        if(bonusPrior||bonus.Status==EstimateStatus.Estimated)approximate|=1u<<5;
        if(!relativeThreat.HasValue||relativeThreat.Status==EstimateStatus.Estimated)approximate|=1u<<6;
        return score.TryValue(out float result)?Estimate.From(result,SourceId.Utility,score.Spread+bonus.Spread,
            MathF.Max(score.Age,bonus.Age),estimated:score.Status==EstimateStatus.Estimated||bonus.Status==EstimateStatus.Estimated||bonusPrior):score;
    }
}
