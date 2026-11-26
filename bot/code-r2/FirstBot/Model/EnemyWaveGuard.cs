namespace MetaBot.Model;
// n2 09.25.06: exact admitted grounded fronts; no replacement of the frozen diagnostic classifier.
public static class EnemyWaveGuard
{
    public const float ApproachMargin=300;
    public static bool Retreat(float actor,float? friendly,float? enemy)=>
        enemy is{} e && (friendly is not{} f || actor>f) && actor>=e-ApproachMargin;
    // F1e, n2 19.23.59: interleaved friendly waves never authorize holding
    // past a grounded enemy. The200 margin applies on every final/cached goal.
    public static bool GoalAllowed(float goal,float? friendly,float? enemy)=>
        enemy is not{} e || goal<=RetreatLimit(friendly,e);
    public static float RetreatLimit(float? friendly,float enemy)=>MathF.Max(0,MathF.Min(friendly??enemy,enemy)-200);
    public static float GoalLimit(float enemy)=>MathF.Max(0,enemy-ApproachMargin);
    public static bool StepAllowed(float from,float to,float? friendly,float? enemy)=>
        (GoalAllowed(to,friendly,enemy) || !GoalAllowed(from,friendly,enemy) && to<from) &&
        (!Retreat(from,friendly,enemy) || to<from);
}
