using System.Numerics;
namespace Bot.Utility;
// N5_TOWER_AGGRO_ESCAPE (n1 09:2x, USER instant override "tower fire"): a player sees the tower's beam lock on and steps
// out at once. Inside an enemy tower's range only:
//  - its current target is READABLE (seen VisibleStructureTarget): step out when it is US and no friendly trooper is
//    inside its range;
//  - target UNREADABLE: predict with n8's aggro rule. We damaged an enemy hero within AggroSeconds while within
//    AggroRadius of the tower.
// An override except when stunned; the ordinary utility resumes once outside.
public enum TowerAggroReason { None, TargetsUs, PredictedHeroDamage }
public static class TowerAggroEscape
{
    public const float AggroRadius=600f,AggroSeconds=3f,ExitMargin=100f; // n8 aggro rule (600 u, 3 s); margin: developer prior
    // n2 09:23 (1): a beam ON US means step out regardless of trooper cover; cover only qualifies the PREDICTION.
    public static TowerAggroReason Decide(bool insideRange,bool? targetsUs,bool friendlyTrooperInRange,bool heroHitWithinAggroSeconds,float selfToTower)
    {
        if(!insideRange||!float.IsFinite(selfToTower))return TowerAggroReason.None;
        if(targetsUs is{} seen)return seen?TowerAggroReason.TargetsUs:TowerAggroReason.None;
        return heroHitWithinAggroSeconds&&selfToTower<=AggroRadius&&!friendlyTrooperInRange?TowerAggroReason.PredictedHeroDamage:TowerAggroReason.None;
    }
    // n2 09:23 (2): USER priority 1 (base peel at OUR base) and a confirm on an enemy at <= 1/8 HP keep priority.
    public const float ConfirmExceptionFraction=1f/8;
    public static bool Excepted(bool basePeel,float? confirmTargetHealthFraction)
        =>basePeel||confirmTargetHealthFraction is{} f&&float.IsFinite(f)&&f<=ConfirmExceptionFraction;
    // n2 09:23 (3): after an escape, no re-entry into that tower's range for >= BlockSeconds AND until the beam is off us
    // (n8: the 3 s aggro does not refresh).
    public const float BlockSeconds=3f;
    public static bool BlockActive(float now,float escapeEndedAt,bool beamOnUs)
        =>float.IsFinite(now)&&float.IsFinite(escapeEndedAt)&&(now-escapeEndedAt<BlockSeconds||beamOnUs);
    // A move goal inside the blocked range is moved radially to its edge (+ margin); goals outside are unchanged.
    public static Vector3 ClampOutside(Vector3 goal,Vector3 tower,float range)
    {
        var d=new Vector2(goal.X-tower.X,goal.Y-tower.Y);float r=range+ExitMargin;
        if(!float.IsFinite(range)||d.LengthSquared()>=r*r)return goal;
        if(d.LengthSquared()<1)return goal; // no bearing: leave it to the escape itself
        d=Vector2.Normalize(d)*r;return new(tower.X+d.X,tower.Y+d.Y,goal.Z);
    }
    // n8's switch rule as a geometric test: hitting a hero this close to the tower draws its aggro (one source).
    public static bool DrawsAggro(System.Numerics.Vector3 hero,System.Numerics.Vector3 tower)
        =>float.IsFinite(hero.X)&&float.IsFinite(tower.X)&&System.Numerics.Vector3.Distance(hero,tower)<=AggroRadius;
    // Radially out of the tower's range plus a margin; the host snaps it to the nav mesh.
    public static Vector3? ExitPoint(Vector3 self,Vector3 tower,float range)
    {
        if(!float.IsFinite(range)||range<=0)return null;
        var away=new Vector2(self.X-tower.X,self.Y-tower.Y);if(away.LengthSquared()<1)return null;
        away=Vector2.Normalize(away)*(range+ExitMargin);return new(tower.X+away.X,tower.Y+away.Y,self.Z);
    }
}
