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
    public static TowerAggroReason Decide(bool insideRange,bool? targetsUs,bool friendlyTrooperInRange,bool heroHitWithinAggroSeconds,float selfToTower)
    {
        if(!insideRange||!float.IsFinite(selfToTower))return TowerAggroReason.None;
        if(targetsUs is{} seen)return seen&&!friendlyTrooperInRange?TowerAggroReason.TargetsUs:TowerAggroReason.None;
        return heroHitWithinAggroSeconds&&selfToTower<=AggroRadius?TowerAggroReason.PredictedHeroDamage:TowerAggroReason.None;
    }
    // Radially out of the tower's range plus a margin; the host snaps it to the nav mesh.
    public static Vector3? ExitPoint(Vector3 self,Vector3 tower,float range)
    {
        if(!float.IsFinite(range)||range<=0)return null;
        var away=new Vector2(self.X-tower.X,self.Y-tower.Y);if(away.LengthSquared()<1)return null;
        away=Vector2.Normalize(away)*(range+ExitMargin);return new(tower.X+away.X,tower.Y+away.Y,self.Z);
    }
}
