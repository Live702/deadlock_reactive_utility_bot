using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Assessments;
using MetaBot.Decision.Selection;
internal static partial class LeashingNativeController
{
 internal static readonly bool RetreatStructureSafeEnabled=Environment.GetEnvironmentVariable("N5_RETREAT_STRUCTURE_SAFE")=="1";
 private static Estimate RetreatFallbackScore(Actor a,Vector3 self,Vector3 point)
 {
  var fields=Fields.At(point,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
  var net=PositionNetValue.Score(self,point,CurrentPositionShots(a),a.Range,a.Dps,fields.ExpectedDamage,fields.UnknownThreats,a.NetProfile,
      a.OwnGuardian.HasValue?Vector3.Distance(point,a.OwnGuardian.Value):(float?)null);
  var p=a.Profile.RootElement.GetProperty("position");
  PositionalScorer.Resolve(fields.Safety,fields.UnknownSupports,new(UncertainPolicy.Neutral,0,1,2),out float support,out _,out _);
  float safety=p.GetProperty("safety").GetSingle()*MathF.Log(Math.Max(p.GetProperty("safetyFloor").GetSingle(),support));
  float costs=ScoreStructurePoint(a,self,point).Total+HotStoveCost.At(self,point,a.HotView,a.HotProfile)
      +a.HoldHistory.Cost(point,GlobalVars.CurTime,net.ShotAvailable).Total+p.GetProperty("travel").GetSingle()*Vector3.Distance(self,point);
  return Estimate.From(net.Score+safety-costs,SourceId.Utility,estimated:true); // Preserve existing net/incoming/recovery/structure/hot/travel/support costs.
 }
 private static PositionChoice EnsureRetreatStructureSafe(Actor a,CCitadelPlayerPawn pawn,PositionChoice choice)
 {
  Vector3 self=pawn.Position;
  if(a.RetreatStructures.Count==0)return choice; // No invented enemy range or admission.
  bool safe=choice.HasChoice&&!choice.HoldOnly&&choice.Point.HasValue&&RetreatStructureSafety.Allows(self,choice.Point.Value,a.RetreatStructures);
  string result="EligibleCandidate";Vector3? raw=null;bool snapAccepted=false;
  if(!safe)
  {
   raw=RetreatStructureSafety.Fallback(self,a.Home.HasValue?a.Home.Value:self,a.RetreatStructures,a.DangerProfile.EscapeStep);
   if(raw is{} fallback)
   {
    a.Snaps++;var snapped=Nav.GetNearestPoint(fallback,maxDistance:250,hull:0);
    var resolved=RetreatStructureSafety.ResolveFallback(self,fallback,snapped,a.RetreatStructures)!.Value;
    snapAccepted=resolved.Snapped;var point=resolved.Point;
    result=snapAccepted?"OutwardFallbackSnapped":"OutwardFallbackEstimated;NativeRouteUnverified";
    // A failed/unsafe snap never certifies terrain; preserve a geometric outward Move request, never self/Hold.
    choice=new(true,99,PositionEstimate.From(point,snapAccepted?SourceId.NativeRouteSample:SourceId.DeveloperPrior,estimated:true),RetreatFallbackScore(a,self,point),false,EstimateStatus.Estimated,HoldOnly:false);
   }
   else result="NoFiniteOutwardGeometry";
  }
  if(!safe||GlobalVars.CurTime>=a.NextRetreatSafetyReceipt)
  {
   a.NextRetreatSafetyReceipt=GlobalVars.CurTime+1;
   EvidenceJournalWorker.EnqueueDiagnostic("N5_RETREAT_STRUCTURE_SAFE",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,result,knownStructures=a.RetreatStructures.Count,
    admittedNativeSelfAggro=a.RetreatSelfAggro.ToArray(),aggroScope="positive admitted native enemy==self only; empty is Unknown, not false",margin=RetreatStructureSafety.Margin,rawFallback=raw is{} r?new{x=r.X,y=r.Y,z=r.Z}:null,snapAccepted,choice.HoldOnly,
    destination=choice.Point.HasValue?new{x=choice.Point.Value.X,y=choice.Point.Value.Y,z=choice.Point.Value.Z}:null,
    scope="RetreatHeal destination eligibility and outward intent only; existing admitted/public known ranges, no route/physical escape or aggro certificate"});
  }
  return choice;
 }
}
