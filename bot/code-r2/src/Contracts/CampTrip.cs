namespace Bot.Contracts;
public enum CampTripPhase { Idle, Farming, Returning, Approaching }
public sealed record CampTripObservation(BotSession Actor,double Now,bool CampCleared,bool UrgentWave,bool Emergency,bool RosterFresh,float? DistanceToWave)
{ public float? DistanceToCamp {get;init;}
  // Kill preference: own damage on this trip's camp reached the commitment threshold.
  public bool Committed {get;init;}
  // Approach guard: judge goal-distance progress while approaching (no-progress return).
  public bool ProgressGuard {get;init;} }
public sealed record CampTripDecision(CampTripPhase Phase,int Camp,string Reason);
