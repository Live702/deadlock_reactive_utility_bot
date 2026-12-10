namespace MetaBot.Model;
public static class LaningGoalPolicy
{
    public static bool Allowed(float progress,float? friendly,float? enemy,float? support,bool retreat,bool safe)=>
        safe && EnemyWaveGuard.GoalAllowed(progress,friendly,enemy) && SupportFrontPolicy.GoalAllowed(progress,support) &&
        (!retreat || enemy is{} e && progress<=EnemyWaveGuard.RetreatLimit(friendly,e));
    public static bool Replace(bool hasGoal,bool cachedAllowed,float separation,bool preferSafer)=>
        !hasGoal || !cachedAllowed || separation>=50 || preferSafer;
}
