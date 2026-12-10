using System.Numerics;
namespace Bot.Utility;

// N5_RETREAT_ROUTE_SAFE (n2 09:33; n9 09:32: 73% of run 123's face-tank was Escape routing through, or leaving the bot
// inside, an UNTANKED enemy Guardian's range). Retreat-structure-safety keeps the GOAL out of range, not the start or
// the leg. (a) A retreat that starts inside an untanked tower's player range stands on the bearing straight away from
// it, just past its range. (b) A retreat candidate whose straight leg crosses such a range is retired.
public static class RetreatRouteSafety
{
    public static float PlayerRange(bool walker)=>LaneTowerEdge.PlayerRange(walker);
    public static bool Inside(Vector3 self,Vector3 tower,float range)=>Flat(self,tower)<range;
    // Exit stand: straight away from the tower to its range + margin (ground plane; z kept from self).
    public static Vector3? ExitStand(Vector3 self,Vector3 tower,float range)
    {
        var d=new Vector2(self.X-tower.X,self.Y-tower.Y);
        if(!float.IsFinite(d.X)||!float.IsFinite(d.Y)||!float.IsFinite(range)||range<=0)return null;
        if(d.LengthSquared()<1)return null;
        var u=Vector2.Normalize(d)*(range+LaneTowerEdge.Margin);
        return new(tower.X+u.X,tower.Y+u.Y,self.Z);
    }
    // Segment-circle test on the ground plane: does the straight leg from `from` to `to` enter the circle?
    public static bool LegCrosses(Vector3 from,Vector3 to,Vector3 centre,float radius)
        =>float.IsFinite(radius)&&radius>0&&ChooserPriority.SegmentDistance(new(from.X,from.Y),new(to.X,to.Y),new(centre.X,centre.Y))<radius;
    static float Flat(Vector3 a,Vector3 b)=>Vector2.Distance(new(a.X,a.Y),new(b.X,b.Y));
}
