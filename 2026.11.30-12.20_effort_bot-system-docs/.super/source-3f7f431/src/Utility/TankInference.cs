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
    // n8 06:23 (6882 npc_units VData, sourced): a tower acquires NPCs only within m_flSightRangeNPCs. Guardian 700,
    // Walker 1417.32. Unknown roles use the smaller Guardian value (conservative).
    public const float GuardianNpcRange=700f,WalkerNpcRange=1417.32f;
    // n8 06:23 item 4: damaging an enemy hero near the Guardian switches its aggro to us (600 u, 3 s). Without reading
    // any enemy position: a hero hit by us in the last 3 s while we are within the Guardian's player sight range
    // (m_flSightRangePlayers 1338.58) means no inference.
    public const float AggroSwitchSeconds=3f,GuardianPlayerSightRange=1338.58f;
    public static float NpcAcquireRange(string? role)=>role=="walker"?WalkerNpcRange:GuardianNpcRange;
    public static bool AggroOnUsPossible(bool heroHitRecently,float selfToTower)=>heroHitRecently&&float.IsFinite(selfToTower)&&selfToTower<=GuardianPlayerSightRange;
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
