using Bot.Contracts;
namespace Bot.Utility;
// Shared for ALWAYS SideCamp and ROAMING OtherSafeCamp; no native dependencies.
public static class CampPolicy
{
 public static RoamingAssessment Assess(RoamingObservation o,RoamingCandidate c)
 {
  RoamingAssessment No(string s)=>new(c,false,0,s);
  if(!o.Enabled)return No("Disabled");
  if(o.MatchElapsed is not{} now||!double.IsFinite(now)||now<120)return No("CampTimeLocked");
  if(c.Kind==RoamingOptionKind.OtherSafeCamp&&!o.RoamingUnlocked)return No("RoamingLocked");
  if(c.Safe!=true||c.Useful!=true||!c.RosterComplete)return No("UnsafeOrIncompleteRoster");
  if(!float.IsFinite(o.OwnHealth)||!float.IsFinite(o.MaximumHealth)||o.OwnHealth<=0||o.MaximumHealth<o.OwnHealth)return No("OwnHealthUnknown");
  if(c.EncounterDamageUpper is not{} damage||!float.IsFinite(damage)||damage<0||o.OwnHealth<=damage)return No("CannotFinishAlive");
  if(!double.IsFinite(c.TravelSeconds)||c.TravelSeconds<0||!float.IsFinite(c.Opportunity)||c.Opportunity<=0||!float.IsFinite(c.Destination.X)||!float.IsFinite(c.Destination.Y)||!float.IsFinite(c.Destination.Z))return No("InvalidCandidate");
  float basis=c.Kind==RoamingOptionKind.SideCamp?14:4; // Development calibration: a quiet-wave side trip can beat passive stand, other-lane wave stays above optional camps.
  float score=basis*Math.Clamp(c.Opportunity,0,1)-MathF.Log(1+(float)c.TravelSeconds)*.65f-damage/o.OwnHealth*5-(1-o.OwnHealth/o.MaximumHealth)*3;
  return new(c,true,score,"SharedCampIncomeMinusTravelAndSurvival");
 }
}
public sealed class CampTripState
{
 public const float ReturnWaveScore=12;
 public const double MaximumTripSeconds=45,MissingRosterSeconds=2,ReturnTimeoutSeconds=30,RetrySeconds=8;
 private BotSession owner;private bool begun;private CampTripPhase phase;private int camp=-1;private double started,lastFresh,last=double.NegativeInfinity,returnAt,notBefore;
 private void Own(BotSession actor,double now)
 {if(!begun||owner!=actor||now<last){owner=actor;begun=true;phase=CampTripPhase.Idle;camp=-1;notBefore=0;}last=now;}
 public static bool CampOffersAllowed(CampTripDecision decision)=>decision.Phase!=CampTripPhase.Returning;
 public int ActiveCamp=>camp;
 public bool CanStart(BotSession actor,double now){Own(actor,now);return phase==CampTripPhase.Idle&&double.IsFinite(now)&&now>=notBefore;}
 public void Selected(BotSession actor,int selected,double now)
 {Own(actor,now);if(phase==CampTripPhase.Farming&&camp==selected)return;if(phase!=CampTripPhase.Idle||now<notBefore)return;phase=CampTripPhase.Farming;camp=selected;started=lastFresh=now;}
 public CampTripDecision Read(CampTripObservation o)
 {
  Own(o.Actor,o.Now);string reason="Idle";
  if(phase==CampTripPhase.Farming)
  {
   if(o.RosterFresh)lastFresh=o.Now;
   reason=o.Emergency?"EmergencyReturn":o.CampCleared?"ObservedClearReturn":o.UrgentWave?"CatchWaveReturn":o.Now-started>=MaximumTripSeconds?"TripBudgetReturn":o.Now-lastFresh>MissingRosterSeconds?"LostRosterReturn":"ContinueCamp";
   if(reason!="ContinueCamp"){phase=CampTripPhase.Returning;returnAt=o.Now;}
  }
  if(phase==CampTripPhase.Returning)
  {
   if(o.DistanceToWave is{} d&&float.IsFinite(d)&&d<=150||o.Now-returnAt>=ReturnTimeoutSeconds)
   {phase=CampTripPhase.Idle;notBefore=o.Now+RetrySeconds;reason="WaveReachedOrReturnBudget;ResumeOrdinaryUtility";camp=-1;}
   else if(reason=="Idle")reason="ReturnToCurrentWave";
  }
  return new(phase,camp,reason);
 }
}
