using Bot.Contracts;
namespace Bot.Utility;

public static class RoamingPolicy
{
    // Developer starting weights, not USER thresholds. Walker defense and catchable
    // other-lane waves have higher base value than optional camp farming.
    // USER one-formula rule: the shared value / travel / danger / health score every option is judged by.
    public const float DefendWalkerBasis=16;
    public static float SharedScore(float basis,float opportunity,double travelSeconds,float risk,float healthFraction)
        =>basis*Math.Clamp(opportunity,0,1)-MathF.Log(1+(float)Math.Max(0,travelSeconds))*.65f-risk*5-(1-Math.Clamp(healthFraction,0,1))*3;
    public static RoamingAssessment Assess(RoamingObservation o,RoamingCandidate c,bool heroEncounterCost=false,int? admittedHeroCount=null,double? engagementSeconds=null,float basisScale=1,float? sharedValue=null)
    {
        RoamingAssessment No(string reason)=>new(c,false,0,reason);
        if(c.Kind is RoamingOptionKind.SideCamp or RoamingOptionKind.OtherSafeCamp)return CampPolicy.Assess(o,c,sharedValue);
        if(!o.Enabled)return No("Disabled");
        if(!float.IsFinite(o.OwnHealth)||!float.IsFinite(o.MaximumHealth)||o.OwnHealth<=0||o.MaximumHealth<o.OwnHealth)return No("OwnHealthUnknown");
        if(c.Safe!=true||c.Useful!=true)return No("SafetyOrUsefulnessUnknownOrFalse");
        if(!double.IsFinite(c.TravelSeconds)||c.TravelSeconds<0||!float.IsFinite(c.Opportunity)||c.Opportunity<=0||!float.IsFinite(c.Destination.X)||!float.IsFinite(c.Destination.Y)||!float.IsFinite(c.Destination.Z))return No("InvalidCandidate");
        if(c.Kind is not(RoamingOptionKind.SideCamp or RoamingOptionKind.Rune or RoamingOptionKind.Buy)&&!o.RoamingUnlocked&&!(c.Kind==RoamingOptionKind.OtherWave&&c.OwnLaneWave==true))return No("RoamingLocked");
        if(c.Kind is RoamingOptionKind.SideCamp or RoamingOptionKind.OtherSafeCamp)
        {
            if(o.MatchElapsed is not{} now||!double.IsFinite(now)||now<120)return No("CampTimeLocked");
            if(!c.RosterComplete)return No("IncompleteRoster");
        }
        if(c.Kind==RoamingOptionKind.Rune&&(o.MatchElapsed is not{} runeTime||!double.IsFinite(runeTime)||runeTime<300))return No("RuneTimeLocked");
        if(c.Kind is RoamingOptionKind.SideCamp or RoamingOptionKind.OtherSafeCamp or RoamingOptionKind.Sinners)
        {
            if(c.EncounterDamageUpper is not{} damage||!float.IsFinite(damage)||damage<0)return No("EncounterDamageUnknown");
            if(o.OwnHealth<=damage)return No("CannotFinishAlive");
        }
        float basis=c.Kind switch{RoamingOptionKind.DefendWalker=>DefendWalkerBasis,RoamingOptionKind.OtherWave=>11,
            RoamingOptionKind.JoinFight=>9,RoamingOptionKind.Gank=>8,RoamingOptionKind.SplitPush=>7,
            RoamingOptionKind.Buy=>8,RoamingOptionKind.Rune=>5,RoamingOptionKind.Sinners=>5,_=>4};
        if(float.IsFinite(basisScale)&&basisScale>0)basis*=basisScale; // RoamingTuningPolicy rule-6 ramp (default 1)
        float? encounter=c.EncounterDamageUpper;bool prior=false;
        if(heroEncounterCost&&c.Kind is RoamingOptionKind.JoinFight or RoamingOptionKind.Gank)
        {
            var assessment=HeroEncounterCost.Assess(o.OwnHealth,o.MaximumHealth,admittedHeroCount,engagementSeconds,encounter);
            if(!assessment.Eligible)return No(assessment.Reason);
            encounter=assessment.Damage;prior=assessment.UsedPrior;
        }
        float health=Math.Clamp(o.OwnHealth/o.MaximumHealth,0,1);
        float risk=encounter is{} expected?expected/o.OwnHealth:0;
        // N5_ONE_VALUE_UNIT (F1): the shared souls-per-second value replaces basis x opportunity minus log travel.
        // F5 (n6): a fight's shared value already carries its loss through the real-threat rule, so the legacy
        // encounter risk term is not charged twice. HeroEncounterCost's projected-floor refusal above still applies.
        bool lossInValue=c.Kind is RoamingOptionKind.JoinFight or RoamingOptionKind.Gank;
        float score=sharedValue is{} shared&&float.IsFinite(shared)?shared-(lossInValue?0:risk*5)-(1-health)*3:SharedScore(basis,c.Opportunity,c.TravelSeconds,risk,health);
        return new(c,true,score,prior?"DeclaredOpportunityMinusTravelSurvivalAndHeroIncomingPrior":"DeclaredOpportunityMinusTravelAndSurvivalCost");
    }
}
