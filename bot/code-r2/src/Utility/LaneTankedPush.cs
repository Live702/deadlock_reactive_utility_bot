using System.Numerics;
namespace Bot.Utility;

// Push pace (run 123: our wave tanked each Guardian 12-41 s per 10 min, with a bot present for only 24% of those s).
// N5_LANE_TANKED_PUSH (n2 09:24 GO): while the ONE tank fact holds for an enemy Guardian/Walker on OUR lane, the lane
// reference is the tower-pressure stand (inside the native damage cap; the fire path's 20 u height rule applies).
// Candidate set only. It yields to the tower-aggro escape: no push while the hot stove (the tower hitting us) or a
// Walker wind-up is active, and an untanked tower is never a push target (the lane edge holds outside it).
public static class LaneTankedPush
{
    public const float MaximumDistance=2500f; // the tower must be near our lane stand to be "under the wave"
    public static bool Applies(bool tanked,bool sameLane,bool hotStove,bool windup,float distance)
        =>tanked&&sameLane&&!hotStove&&!windup&&float.IsFinite(distance)&&distance<=MaximumDistance;
}
