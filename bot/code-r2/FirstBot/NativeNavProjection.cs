using DeadworksManaged.Api;
// Rule 12's nav projection (n8 17:58: 0x54de00 = GetNearestNav, a nearest-nav QUERY, not a path or a move): the existing
// read-only Nav.GetNearestPoint with Valve's max distance 10000. Kept apart from the observer so the observer's log-only scan
// can keep banning every Nav call; this file may only query (pinned by ValveReplicaLogOnlyTests).
internal static class NativeNavProjection
{
    internal static bool? Projects(System.Numerics.Vector3 p)
    {
        try{return Nav.GetNearestPoint(p,maxDistance:10000,hull:0) is not null;}
        catch(Exception){return null;}   // a query failure is Unknown, never a default
    }
}
