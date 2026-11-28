namespace Bot.Contracts;
public enum CampTripPhase { Idle, Farming, Returning, Approaching }
public sealed record CampTripObservation(BotSession Actor,double Now,bool CampCleared,bool UrgentWave,bool Emergency,bool RosterFresh,float? DistanceToWave)
{ public float? DistanceToCamp {get;init;}
  // Kill preference: own damage on this trip's camp reached the commitment threshold.
  public bool Committed {get;init;}
  // F-a N5_CAMP_APPROACH_COMMIT (n2 04:35): past the halfway point of the approach (closer to the camp than to the
  // wave) the trip is committed: going back costs more than finishing. Urgent wave no longer ends it.
  public bool ApproachCommitted {get;init;}
  // N5_ESCAPE_NO_PROGRESS: the approach no-progress bar (default 6 s / 300 u; under the flag 2 s / 100 u).
  public double? NoProgressSeconds {get;init;}public float? NoProgressDistance {get;init;}
  // Approach guard: judge goal-distance progress while approaching (no-progress return).
  public bool ProgressGuard {get;init;} }
public sealed record CampTripDecision(CampTripPhase Phase,int Camp,string Reason);
