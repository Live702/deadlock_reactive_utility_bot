namespace Bot.Contracts;
public enum CampTripPhase { Idle, Farming, Returning }
public sealed record CampTripObservation(BotSession Actor,double Now,bool CampCleared,bool UrgentWave,bool Emergency,bool RosterFresh,float? DistanceToWave);
public sealed record CampTripDecision(CampTripPhase Phase,int Camp,string Reason);
