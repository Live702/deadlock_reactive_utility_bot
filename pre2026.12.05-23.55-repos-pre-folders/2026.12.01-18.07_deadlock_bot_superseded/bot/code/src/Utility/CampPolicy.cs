using Bot.Contracts;
namespace Bot.Utility;
// Shared for ALWAYS SideCamp and ROAMING OtherSafeCamp; no native dependencies.
public static class CampPolicy
{
 public const float OtherCampBasis=10,WavePastCampMargin=300;
 // The wave-position gate decides STARTING a camp; a committed (25-damage) farming camp is finished regardless (B2).
 public static string? WaveGateRefusal(bool committedFarming,int friendlyTroopers,float frontProgress,float campProgress)
  =>committedFarming?null:friendlyTroopers==0?"NoFriendlyWaveForCampLane":frontProgress<campProgress+WavePastCampMargin?"WaveNotPushedPastCamp":null;
 // J14 under B: the inspection view sweeps the authored spawn slots, one per second, aimed at body height (+50 u).
 public const float InspectSecondsPerSlot=1f,BodyHeight=50f;
 public static WorldPoint? InspectFacing(ReadOnlySpan<WorldPoint> slots,double now)
 {
  if(slots.Length==0||!double.IsFinite(now))return null;
  int k=(int)(Math.Floor(Math.Max(0,now)/InspectSecondsPerSlot)%slots.Length);var s=slots[k];
  return float.IsFinite(s.X)&&float.IsFinite(s.Y)&&float.IsFinite(s.Z)?new(s.X,s.Y,s.Z+BodyHeight):null;
 }
 // F-a: an approach is committed once the bot is closer to the camp than to the wave it would return to.
 public static bool ApproachCommitted(float? distanceToCamp,float? distanceToWave)
  =>distanceToCamp is{} c&&distanceToWave is{} w&&float.IsFinite(c)&&float.IsFinite(w)&&c>=0&&w>=0&&c<w;
 public static RoamingAssessment Assess(RoamingObservation o,RoamingCandidate c,float? sharedValue=null)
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
  {if(!(c.Kind==RoamingOptionKind.SideCamp||c.Kind==RoamingOptionKind.OtherSafeCamp&&c.OtherCampApproach)||c.Target!=0)return No("PublicApproachMustNotNameHiddenTarget");}
  else if(c.EncounterDamageUpper is not{} knownDamage||!float.IsFinite(knownDamage)||knownDamage<0||o.OwnHealth<=knownDamage)return No("CannotFinishAlive");
  else damage=knownDamage;
  if(!double.IsFinite(c.TravelSeconds)||c.TravelSeconds<0||!float.IsFinite(c.Opportunity)||c.Opportunity<=0||!float.IsFinite(c.Destination.X)||!float.IsFinite(c.Destination.Y)||!float.IsFinite(c.Destination.Z))return No("InvalidCandidate");
  // Other safe camps under N5_OTHER_CAMP_APPROACH: 10, below other-lane waves (11; FAB: waves still beat camps).
  float basis=c.Kind==RoamingOptionKind.SideCamp?14:c.OtherCampApproach?OtherCampBasis:4; // Development calibration: a quiet-wave side trip can beat passive stand, other-lane wave stays above optional camps.
  // F-b N5_CAMP_ONE_VALUE: the income and travel part is the one value unit (remaining travel, sourced camp souls);
  // the encounter and health terms are unchanged.
  float income=sharedValue is{} v&&float.IsFinite(v)?v*Math.Clamp(c.Opportunity,0,1):basis*Math.Clamp(c.Opportunity,0,1)-MathF.Log(1+(float)c.TravelSeconds)*.65f;
  float score=income-damage/o.OwnHealth*5-(1-o.OwnHealth/o.MaximumHealth)*3;
  return new(c,true,score,c.CampApproach?"PublicCampApproach;OccupancyUnknown;NoFire":c.VisibleCampMemberAttack?"VisibleCampMemberAttack;UnknownOccupantsNotClear":"SharedCampIncomeMinusTravelAndSurvival");
 }
}
// FAB: "take my side camp (the camp next to my lane)". A camp on our side of the map that is not
// next to the lane is not a side camp, so in LANING that lane has none (run 88: Sapphire lane 1
// was sent to nw_utility_south_neutrals near mid, about 5,400 u from its lane).
public static class SideCampSelection
{
 public const float MaximumLateralDistance=2000;
 public static int Choose(ReadOnlySpan<(bool OwnSide,float LateralDistance)> camps)
 {
  int best=-1;float distance=float.PositiveInfinity;
  for(int c=0;c<camps.Length;c++)
  {
   var (own,lateral)=camps[c];float d=MathF.Abs(lateral);
   if(!own||!float.IsFinite(d)||d>MaximumLateralDistance)continue;
   if(d<distance){best=c;distance=d;}
  }
  return best;
 }
}
public sealed class CampTripState
{
 public const float ReturnWaveScore=12;
 public const double MaximumTripSeconds=45,MissingRosterSeconds=2,ReturnTimeoutSeconds=30,RetrySeconds=8;
 public const double InspectionSeconds=8,CommittedMissingRosterSeconds=6; // B2: was 4 (run 92 sight gaps)
 // Approach guard (n2 J14): an approach that gains under 300 u toward its point in 6 s is a route failure.
 public const double NoProgressSeconds=6;public const float NoProgressDistance=300,ArrivalDistance=150;
 private double progressAt=double.NaN;private float progressDistance;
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
 {Own(actor,now);if(camp==selected)lostSince=double.NaN;if(phase!=CampTripPhase.Idle||now<notBefore)return;phase=CampTripPhase.Approaching;camp=selected;started=lastFresh=now;inspectionAt=double.NaN;progressAt=double.NaN;}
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
   if(o.DistanceToCamp is{} d&&float.IsFinite(d)&&d<=ArrivalDistance&&!double.IsFinite(inspectionAt))inspectionAt=o.Now;
   bool stalled=false;
   if(o.ProgressGuard&&!double.IsFinite(inspectionAt)&&o.DistanceToCamp is{} g&&float.IsFinite(g)&&g>ArrivalDistance)
   {
    if(double.IsNaN(progressAt)){progressAt=o.Now;progressDistance=g;}
    else if(o.Now-progressAt>=(o.NoProgressSeconds??NoProgressSeconds)){stalled=progressDistance-g<(o.NoProgressDistance??NoProgressDistance);progressAt=o.Now;progressDistance=g;}
   }
   reason=o.Emergency?"EmergencyReturn":o.UrgentWave&&!o.ApproachCommitted?"CatchWaveReturn":o.CampCleared?"ObservedClearReturn":o.Now-started>=MaximumTripSeconds?"ApproachTripBudgetReturn":stalled?"NoProgressReturn":double.IsFinite(inspectionAt)&&o.Now-inspectionAt>=InspectionSeconds?"InspectionUnknownReturn":"ApproachPublicCamp;OccupancyUnknown";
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
