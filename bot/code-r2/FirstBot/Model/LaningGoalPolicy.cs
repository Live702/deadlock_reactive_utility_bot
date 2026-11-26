namespace MetaBot.Model;
public static class LaningGoalPolicy
{
    public static bool Allowed(float progress,float? friendly,float? enemy,float? support,bool retreat,bool safe)=>
        safe && EnemyWaveGuard.GoalAllowed(progress,friendly,enemy) && SupportFrontPolicy.GoalAllowed(progress,support) &&
        UnknownCoverageAllowed(progress,enemy,support) &&
        (!retreat || enemy is{} e && progress<=EnemyWaveGuard.RetreatLimit(friendly,e));
    public static bool UnknownCoverageAllowed(float progress,float? enemy,float? support)=>
        enemy!=null || support is not{} s || progress<=SupportFrontPolicy.Goal(s,null);
    public static bool RetreatStepAllowed(bool retreat,float from,float to)=>
        !retreat || float.IsFinite(from) && float.IsFinite(to) && to<=from;
    public static bool Replace(bool hasGoal,bool cachedAllowed,float separation,bool preferSafer)=>
        !hasGoal || !cachedAllowed || separation>=50 || preferSafer;
}
