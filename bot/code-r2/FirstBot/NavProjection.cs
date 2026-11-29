using DeadworksManaged.Api;
// D1 reachability (n8 17:58): Valve's 0x54de00 = GetNearestNav, a nearest-nav PROJECTION (not a path search). READ-ONLY: the
// only Nav call here is GetNearestPoint (no blocker, no path, no write). Kept out of the observer, whose source scan bans Nav.
internal static class NavProjection
{
    internal static bool? Projects(System.Numerics.Vector3 p,CCitadelPlayerPawn pawn,float maxDistance)
    {try{return Nav.GetNearestPoint(p,pawn,maxDistance) is not null;}catch{return null;}}
}
