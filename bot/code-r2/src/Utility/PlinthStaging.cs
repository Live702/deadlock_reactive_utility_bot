using Bot.Contracts;

namespace Bot.Utility;

// n1 10:1x (run 125: a selected shrine approach stalled 2,600-3,300 u out; the MoveTo goal was the plinth top ~385 u
// above the pit floor, and N5_PLINTH_ROUTE checks a path only inside 1,000 u). N5_PLINTH_STAGING: two-stage approach.
// Beyond StageRadius from the top: MoveTo a GROUND staging point at the plinth's foot, StageDistance from the shrine
// toward us at pit-floor height (FloorDrop below the top), nav-snapped by the host and accepted only if it is ground
// (>= GroundMargin below the top) and inside StageRadius horizontally. Inside StageRadius the top goal stands (n4's
// route check, then the mantle / dash climb).
public static class PlinthStaging
{
    public const float StageRadius=1000,StageDistance=700,FloorDrop=385,GroundMargin=150,MinFromTop=300;
    static float H(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y));
    // The raw staging query, or null when we are already inside StageRadius (or input is bad).
    public static WorldPoint? Query(WorldPoint self,WorldPoint top)
    {
        if(!float.IsFinite(self.X)||!float.IsFinite(self.Y)||!float.IsFinite(top.X)||!float.IsFinite(top.Y)||!float.IsFinite(top.Z))return null;
        float d=H(self,top);if(d<=StageRadius)return null;
        float dx=(self.X-top.X)/d,dy=(self.Y-top.Y)/d;
        return new(top.X+dx*StageDistance,top.Y+dy*StageDistance,top.Z-FloorDrop);
    }
    // n1 10:2x N5_PATRON_STAGING: the same two stages for the Patron pit; no floor drop, the point stays within
    // PatronZBand of the attack destination's height.
    public const float PatronZBand=300;
    public static WorldPoint? QueryPatron(WorldPoint self,WorldPoint stand)
        =>Query(self,stand) is{} q?new(q.X,q.Y,stand.Z):null;
    public static bool AcceptPatron(WorldPoint snapped,WorldPoint stand)
    {
        if(!float.IsFinite(snapped.X)||!float.IsFinite(snapped.Z))return false;
        float h=H(snapped,stand);
        return MathF.Abs(snapped.Z-stand.Z)<=PatronZBand&&h<=StageRadius&&h>=MinFromTop;
    }
    public static bool Accept(WorldPoint snapped,WorldPoint top)
    {
        if(!float.IsFinite(snapped.X)||!float.IsFinite(snapped.Z))return false;
        float h=H(snapped,top);
        return snapped.Z<=top.Z-GroundMargin&&h<=StageRadius&&h>=MinFromTop;
    }
}
