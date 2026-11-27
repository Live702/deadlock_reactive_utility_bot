namespace Bot.Utility;

public static class SustainedRetreatPolicy
{
    // Development defaults: n2 04:06 requires retreat below 30% and while an
    // admitted hero is hurting us. This is not a native mechanic or hard flee.
    public const float HealthFloor=.30f;
    public const float HeroDamageMemorySeconds=1;

    public static bool MaySuppressHealthRetreat(float? ownHealthFraction,bool? admittedHeroDamaging)
        =>ownHealthFraction is{} hp&&float.IsFinite(hp)&&hp>=HealthFloor
            &&hp<=1&&admittedHeroDamaging==false;
}
