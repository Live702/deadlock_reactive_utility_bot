namespace Bot.Utility;
public readonly record struct HeroEncounterCostEstimate(bool Eligible,float Damage,bool UsedPrior,int PricedEnemies,double EngagementSeconds,string Reason);
public static class HeroEncounterCost
{
    // Declared bounded utility prior, not a native DPS measurement or safe-exit certificate.
    public const float DpsPerEnemy=50;
    public static float PriorDps(bool halfPrior)=>halfPrior?DpsPerEnemy*.5f:DpsPerEnemy;
    public const double DefaultEngagementSeconds=2,MinimumEngagementSeconds=1,MaximumEngagementSeconds=3;
    public const int MaximumPricedEnemies=6;
    public static HeroEncounterCostEstimate Assess(float health,float maximum,int? admittedEnemyCount,double? expectedSeconds,float? knownDamage,bool halfPrior=false)
    {
        HeroEncounterCostEstimate No(string reason)=>new(false,0,false,0,0,reason);
        if(!float.IsFinite(health)||!float.IsFinite(maximum)||health<=0||maximum<=0||health>maximum)return No("OwnHealthUnknown");
        if(knownDamage is{} invalid&&(!float.IsFinite(invalid)||invalid<0))return No("InvalidEncounterDamage");
        int count=Math.Clamp(admittedEnemyCount??1,1,MaximumPricedEnemies);
        double seconds=expectedSeconds is{} t&&double.IsFinite(t)&&t>0?Math.Clamp(t,MinimumEngagementSeconds,MaximumEngagementSeconds):DefaultEngagementSeconds;
        bool prior=knownDamage is null;float damage=knownDamage??(float)(count*PriorDps(halfPrior)*seconds);
        bool alive=health-damage>=maximum*SustainedRetreatPolicy.HealthFloor;
        return new(alive,damage,prior,count,seconds,alive?prior?"DeclaredHeroIncomingPrior":"AdmittedEncounterDamage":"ProjectedHealthBelowExistingFloor");
    }
}
