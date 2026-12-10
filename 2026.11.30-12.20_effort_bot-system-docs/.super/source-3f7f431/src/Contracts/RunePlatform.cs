namespace Bot.Contracts;

// Read-only map geometry and owned physics; these do not grant pickup sight or fire.
public readonly record struct RuneRopeBounds(WorldPoint Lower,WorldPoint Upper);
public readonly record struct RunePlatformRoute(int Site,ulong Rope,WorldPoint Entry,WorldPoint Upper,WorldPoint Pickup);
public enum RunePlatformStage { Unavailable,ApproachAccess,Attach,Climb,ApproachPickup,InMeleeRange }
public readonly record struct RunePlatformStep(bool Offer,RunePlatformStage Stage,WorldPoint Destination,string Reason);
