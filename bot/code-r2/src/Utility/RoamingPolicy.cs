using Bot.Contracts;
namespace Bot.Utility;

public static class RoamingPolicy
{
    // Developer starting weights, not USER thresholds. Walker defense and catchable
    // other-lane waves have higher base value than optional camp farming.
    public static RoamingAssessment Assess(RoamingObservation o,RoamingCandidate c,bool heroEncounterCost=false,int? admittedHeroCount=null,double? engagementSeconds=null,float basisScale=1)
    {
        RoamingAssessment No(string reason)=>new(c,false,0,reason);
        if(c.Kind is RoamingOptionKind.SideCamp or RoamingOptionKind.OtherSafeCamp)return CampPolicy.Assess(o,c);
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
        float basis=c.Kind switch{RoamingOptionKind.DefendWalker=>16,RoamingOptionKind.OtherWave=>11,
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
        float score=basis*Math.Clamp(c.Opportunity,0,1)-MathF.Log(1+(float)c.TravelSeconds)*.65f-risk*5-(1-health)*3;
        return new(c,true,score,prior?"DeclaredOpportunityMinusTravelSurvivalAndHeroIncomingPrior":"DeclaredOpportunityMinusTravelAndSurvivalCost");
    }
}
