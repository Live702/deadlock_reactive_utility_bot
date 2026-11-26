namespace MetaBot.Model;
// n2 F1f 19.24.57: developer peripheral-awareness radius, LOS still required.
public static class NearEnemyAwareness
{
    public const float Radius=600;
    public static bool Candidate(bool enemyTrooper,bool? dormant,float distanceSquared)=>
        enemyTrooper && dormant==false && float.IsFinite(distanceSquared) && distanceSquared>=0 && distanceSquared<=Radius*Radius;
    public static float Priority(bool enemyTrooper,bool? dormant,float distanceSquared)=>
        Candidate(enemyTrooper,dormant,distanceSquared)?distanceSquared:float.PositiveInfinity;
}
