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
  if(c.Safe!=true||c.Useful!=true||!c.CampApproach&&!c.VisibleCampMemberAttack&&!c.RosterComplete)return No("UnsafeOrIncompleteRoster");
  if(!float.IsFinite(o.OwnHealth)||!float.IsFinite(o.MaximumHealth)||o.OwnHealth<=0||o.MaximumHealth<o.OwnHealth)return No("OwnHealthUnknown");
  if(c.VisibleCampMemberAttack&&(c.CampApproach||c.Target==0))return No("VisibleMemberAttackNeedsTarget");
  float damage=0;
  if(c.CampApproach)
  {if(c.Kind!=RoamingOptionKind.SideCamp||c.Target!=0)return No("PublicApproachMustNotNameHiddenTarget");}
  else if(c.EncounterDamageUpper is not{} knownDamage||!float.IsFinite(knownDamage)||knownDamage<0||o.OwnHealth<=knownDamage)return No("CannotFinishAlive");
  else damage=knownDamage;
  if(!double.IsFinite(c.TravelSeconds)||c.TravelSeconds<0||!float.IsFinite(c.Opportunity)||c.Opportunity<=0||!float.IsFinite(c.Destination.X)||!float.IsFinite(c.Destination.Y)||!float.IsFinite(c.Destination.Z))return No("InvalidCandidate");
  float basis=c.Kind==RoamingOptionKind.SideCamp?14:4; // Development calibration: a quiet-wave side trip can beat passive stand, other-lane wave stays above optional camps.
  float score=basis*Math.Clamp(c.Opportunity,0,1)-MathF.Log(1+(float)c.TravelSeconds)*.65f-damage/o.OwnHealth*5-(1-o.OwnHealth/o.MaximumHealth)*3;
  return new(c,true,score,c.CampApproach?"PublicCampApproach;OccupancyUnknown;NoFire":c.VisibleCampMemberAttack?"VisibleCampMemberAttack;UnknownOccupantsNotClear":"SharedCampIncomeMinusTravelAndSurvival");
 }
}
public sealed class CampTripState
{
 public const float ReturnWaveScore=12;
 public const double MaximumTripSeconds=45,MissingRosterSeconds=2,ReturnTimeoutSeconds=30,RetrySeconds=8;
 public const double InspectionSeconds=8,CommittedMissingRosterSeconds=4;
 private double inspectionAt=double.NaN;
 private BotSession owner;private bool begun;private CampTripPhase phase;private int camp=-1;private double started,lastFresh,last=double.NegativeInfinity,returnAt,notBefore,lostSince=double.NaN;private string? pendingReturn;
 private void Own(BotSession actor,double now)
 {if(!begun||owner!=actor||now<last){owner=actor;begun=true;phase=CampTripPhase.Idle;camp=-1;notBefore=0;inspectionAt=double.NaN;lostSince=double.NaN;pendingReturn=null;}last=now;}
 public static bool CampOffersAllowed(CampTripDecision decision)=>decision.Phase!=CampTripPhase.Returning;
 public int ActiveCamp=>camp;
 public double BeganAt=>started;
 public CampTripPhase Phase=>phase;
 public bool CanStart(BotSession actor,double now){Own(actor,now);return phase==CampTripPhase.Idle&&double.IsFinite(now)&&now>=notBefore;}
 public void SelectedApproach(BotSession actor,int selected,double now)
 {Own(actor,now);if(camp==selected)lostSince=double.NaN;if(phase!=CampTripPhase.Idle||now<notBefore)return;phase=CampTripPhase.Approaching;camp=selected;started=lastFresh=now;inspectionAt=double.NaN;}
 public void Selected(BotSession actor,int selected,double now)
 {Own(actor,now);if(camp==selected)lostSince=double.NaN;if(phase==CampTripPhase.Approaching&&camp==selected){phase=CampTripPhase.Farming;lastFresh=now;return;}if(phase==CampTripPhase.Farming&&camp==selected)return;if(phase!=CampTripPhase.Idle||now<notBefore)return;phase=CampTripPhase.Farming;camp=selected;started=lastFresh=now;}
 // Selector feedback (anti-oscillation): an active trip that keeps losing the utility selection
 // for longer than the grace ends cleanly as a return instead of staying Approaching/Farming.
 public const double LostSelectionGraceSeconds=1;
 public double LostSince=>lostSince;
 public void NotSelected(BotSession actor,double now,double grace=LostSelectionGraceSeconds)
 {
  Own(actor,now);if(phase is not(CampTripPhase.Approaching or CampTripPhase.Farming)||!double.IsFinite(now))return;
  if(double.IsNaN(lostSince)){lostSince=now;return;}
  if(now-lostSince>=grace){phase=CampTripPhase.Returning;returnAt=now;lostSince=double.NaN;pendingReturn="SelectorAbandonedReturn";}
 }
 public CampTripDecision Read(CampTripObservation o)
 {
  Own(o.Actor,o.Now);string reason="Idle";
  if(phase==CampTripPhase.Approaching)
  {
   if(o.DistanceToCamp is{} d&&float.IsFinite(d)&&d<=150&&!double.IsFinite(inspectionAt))inspectionAt=o.Now;
   reason=o.Emergency?"EmergencyReturn":o.UrgentWave?"CatchWaveReturn":o.CampCleared?"ObservedClearReturn":o.Now-started>=MaximumTripSeconds?"ApproachTripBudgetReturn":double.IsFinite(inspectionAt)&&o.Now-inspectionAt>=InspectionSeconds?"InspectionUnknownReturn":"ApproachPublicCamp;OccupancyUnknown";
   if(reason!="ApproachPublicCamp;OccupancyUnknown"){phase=CampTripPhase.Returning;returnAt=o.Now;}
  }
  if(phase==CampTripPhase.Farming)
  {
   if(o.RosterFresh)lastFresh=o.Now;
   // A committed camp resists the wave pull and short sight gaps; emergencies, clear and budget still end it.
   reason=o.Emergency?"EmergencyReturn":o.CampCleared?"ObservedClearReturn":o.UrgentWave&&!o.Committed?"CatchWaveReturn":o.Now-started>=MaximumTripSeconds?"TripBudgetReturn":o.Now-lastFresh>(o.Committed?CommittedMissingRosterSeconds:MissingRosterSeconds)?"LostRosterReturn":o.Committed?"ContinueCommittedCamp":"ContinueCamp";
   if(reason is not("ContinueCamp" or "ContinueCommittedCamp")){phase=CampTripPhase.Returning;returnAt=o.Now;}
  }
  if(phase==CampTripPhase.Returning)
  {
   if(o.DistanceToWave is{} d&&float.IsFinite(d)&&d<=150||o.Now-returnAt>=ReturnTimeoutSeconds)
   {phase=CampTripPhase.Idle;notBefore=o.Now+RetrySeconds;reason="WaveReachedOrReturnBudget;ResumeOrdinaryUtility";camp=-1;lostSince=double.NaN;pendingReturn=null;}
   else if(reason=="Idle"){reason=pendingReturn??"ReturnToCurrentWave";pendingReturn=null;}
  }
  return new(phase,camp,reason);
 }
}
