using System.Numerics;
namespace Bot.Utility;

// Passivity fix (n1 06:20; run 111: 44,189 tower-trade decisions with no target, tanked fact null in 5,366 of 5,376
// tower rows because the tower's native target was never SEEN under B). USER's laning rule is "do not enter its range
// unless our wave is tanking it". A human reads that from positions: our own troopers (team-known) inside the tower's
// range and nearer to it than we are. Used ONLY when the tower's target was not seen; never reads the native target.
// Flag N5_TANK_INFERRED_FROM_WAVE, default OFF.
public static class TankInference
{
    public const int MinimumTroopers=2; // disclosed developer prior: one trooper dies too fast to be cover
    public static bool Tanked(Vector3 tower,float towerRange,Vector3 self,ReadOnlySpan<Vector3> friendlyTroopers)
    {
        if(!float.IsFinite(towerRange)||towerRange<=0||!Finite(tower)||!Finite(self))return false;
        float selfDistance=Vector3.Distance(self,tower);int n=0;
        foreach(var t in friendlyTroopers)
        {
            if(!Finite(t))continue;float d=Vector3.Distance(t,tower);
            if(d<=towerRange&&d<selfDistance)n++;
        }
        return n>=MinimumTroopers;
    }
    static bool Finite(Vector3 v)=>float.IsFinite(v.X)&&float.IsFinite(v.Y)&&float.IsFinite(v.Z);
}
