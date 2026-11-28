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
internal static partial class LeashingNativeController
{
    private static long EscapeStandReplacements;private static readonly Dictionary<uint,float> EscapeStandNextReceipt=new();
    internal static readonly bool EscapeRealStandEnabled=Environment.GetEnvironmentVariable("N5_ESCAPE_REAL_STAND")=="1";
    // n7 04:59 jank: a retreat stand at the bot's own position is a standing flee. Replace it with one escape step
    // toward home and away from the seen threats (plan combatants: admitted, with expected DPS), snapped to nav.
    private static PositionChoice EnsureEscapeMoves(Actor a,CCitadelPlayerPawn pawn,PositionChoice choice)
    {
        Vector3 self=pawn.Position;
        if(!Bot.Utility.EscapeStandPolicy.NeedsReplacement(self,choice.HasChoice&&choice.Point.HasValue?choice.Point.Value:null,choice.HoldOnly))return choice;
        Span<(Vector3,float)> threats=stackalloc (Vector3,float)[Math.Min(a.Combatants.Count,64)];int n=0;
        foreach(var c in a.Combatants)
        {
            if(n>=threats.Length)break;
            if(c.Team==a.Team||!c.Position.HasValue||!c.Dps.TryValue(out float dps))continue;
            threats[n++]=(c.Position.Value,dps);
        }
        var centre=Bot.Utility.EscapeStandPolicy.ThreatCentre(threats[..n]);
        var raw=Bot.Utility.EscapeStandPolicy.Stand(self,a.Home.HasValue?a.Home.Value:null,centre,a.DangerProfile.EscapeStep);
        string result;var replaced=choice;
        if(raw is{} target)
        {
            a.Snaps++;var snapped=Nav.GetNearestPoint(target,maxDistance:250,hull:0);
            var point=snapped is{} s&&!Bot.Utility.EscapeStandPolicy.NeedsReplacement(self,s,false)?s:target;
            bool ok=snapped is{} s2&&!Bot.Utility.EscapeStandPolicy.NeedsReplacement(self,s2,false);
            result=ok?"EscapeStepSnapped":"EscapeStepEstimated;NativeRouteUnverified";
            replaced=new(true,98,PositionEstimate.From(point,ok?SourceId.NativeRouteSample:SourceId.DeveloperPrior,estimated:true),RetreatFallbackScore(a,self,point),false,EstimateStatus.Estimated,HoldOnly:false);
        }
        else result="NoDirection_HomeAndThreatUnknown";
        EscapeStandReplacements++;
        if(GlobalVars.CurTime>=(EscapeStandNextReceipt.TryGetValue(a.Handle,out var next)?next:0)){EscapeStandNextReceipt[a.Handle]=GlobalVars.CurTime+1;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_ESCAPE_REAL_STAND",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,activity=a.Activity.ToString(),result,
            originalId=choice.Id,originalHold=choice.HoldOnly,originalDistance=choice.Point.HasValue?Vector3.Distance(self,choice.Point.Value):(float?)null,
            threats=n,home=a.Home.HasValue,stand=replaced.Point.HasValue?new{replaced.Point.Value.X,replaced.Point.Value.Y,replaced.Point.Value.Z}:null,
            replacementsTotal=EscapeStandReplacements,scope="retreat stand under the executor minimum travel replaced by one escape step toward home and away from seen threats; receipt at most 1 Hz per actor, replacementsTotal counts all"});}
        return replaced;
    }
}
internal static partial class LeashingNativeController
{
    // N5_ESCAPE_NO_PROGRESS (n1 09:01 GO): an escape goal that makes no progress for 2 s is retired for 10 s, so the
    // scorer takes another reachable stand; with none left, Escape is unscored and the next-best option wins.
    internal static readonly bool EscapeNoProgressEnabled=Environment.GetEnvironmentVariable("N5_ESCAPE_NO_PROGRESS")=="1";
    public const double EscapeRetireSeconds=10;public const float EscapeRetireRadius=300f;
    private sealed class EscapeProgressState{internal readonly Bot.Utility.GoalProgressWatch Watch=new();internal readonly List<(Vector3 At,double Until)> Retired=new();internal uint Life;internal bool AllRetired;}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,EscapeProgressState> EscapeProgress=new();
    private static void ObserveEscapeProgress(Actor a,CCitadelPlayerPawn pawn,bool escaping)
    {
        var s=EscapeProgress.GetValue(a,_=>new());double now=GlobalVars.CurTime;
        if(s.Life!=a.Life){s.Life=a.Life;s.Retired.Clear();s.Watch.Reset();}
        s.Retired.RemoveAll(r=>now>=r.Until||now<r.Until-EscapeRetireSeconds-1);
        // All candidate stands this plan retired? (recomputed from the positions the scorer saw)
        int live=0,known=0;
        for(int i=0;i<a.PositionCount;i++)if(a.Positions[i].Point.HasValue){known++;if(!EscapeStandRetired(a,a.Positions[i].Point.Value))live++;}
        s.AllRetired=known>0&&live==0;
        if(!escaping||!a.Scene.RetreatPoint.Point.HasValue){s.Watch.Reset();return;}
        var goal=a.Scene.RetreatPoint.Point.Value;
        if(s.Watch.Observe(now,Vector3.Distance(pawn.Position,goal),goal.X,goal.Y,goal.Z))
        {
            s.Retired.Add((goal,now+EscapeRetireSeconds));s.Watch.Reset();
            EvidenceJournalWorker.EnqueueDiagnostic("N5_ESCAPE_NO_PROGRESS",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,kind="Escape",goal=new{goal.X,goal.Y,goal.Z},
                self=new{pawn.Position.X,pawn.Position.Y,pawn.Position.Z},retired=s.Retired.Count,
                scope="escape goal made < 100 u progress in 2 s: stands within 300 u retired for 10 s; Escape unscored if none remain (emergencies exempt)"});
        }
    }
    private static bool EscapeStandRetired(Actor a,Vector3 at)
        =>EscapeProgress.TryGetValue(a,out var s)&&s.Life==a.Life&&s.Retired.Any(r=>GlobalVars.CurTime<r.Until&&Vector3.Distance(r.At,at)<=EscapeRetireRadius);
    private static bool EscapeAllRetired(Actor a)=>EscapeProgress.TryGetValue(a,out var s)&&s.Life==a.Life&&s.AllRetired;
}
internal static partial class LeashingNativeController
{
    // N5_RETREAT_ROUTE_SAFE (n2 09:33): retreat never routes through, or lingers inside, an UNTANKED enemy tower's range.
    internal static readonly bool RetreatRouteSafeEnabled=Environment.GetEnvironmentVariable("N5_RETREAT_ROUTE_SAFE")=="1";
    private static float RetreatRouteNextReceipt;
    // (b) A towers we are already inside is handled by (a); the leg test applies to the others.
    private static bool RetreatLegCrossesUntanked(Actor a,Vector3 self,Vector3 at)
    {
        foreach(var hz in a.StructureHazards)
        {
            if(hz.Tanked)continue;float r=Bot.Utility.RetreatRouteSafety.PlayerRange(hz.Walker);
            if(Bot.Utility.RetreatRouteSafety.Inside(self,hz.Position,r))continue;
            if(Bot.Utility.RetreatRouteSafety.LegCrosses(self,at,hz.Position,r))return true;
        }
        return false;
    }
    // (a) Starting inside an untanked tower's range: the stand is straight away from it, just past its range.
    private static PositionChoice EnsureRetreatExitsTower(Actor a,CCitadelPlayerPawn pawn,PositionChoice choice)
    {
        Vector3 self=pawn.Position;StructureHazard? inside=null;float best=float.PositiveInfinity;
        foreach(var hz in a.StructureHazards)
        {
            if(hz.Tanked)continue;float r=Bot.Utility.RetreatRouteSafety.PlayerRange(hz.Walker);
            float d=Vector2.Distance(new(self.X,self.Y),new(hz.Position.X,hz.Position.Y));
            if(d<r&&d<best){best=d;inside=hz;}
        }
        if(inside is not{} t)return choice;
        if(Bot.Utility.RetreatRouteSafety.ExitStand(self,t.Position,Bot.Utility.RetreatRouteSafety.PlayerRange(t.Walker)) is not{} exit)return choice;
        a.Snaps++;var snapped=Nav.GetNearestPoint(exit,maxDistance:250,hull:0);var point=snapped is{} s&&PositionEstimate.Finite(s)?s:exit;
        var replaced=new PositionChoice(true,97,PositionEstimate.From(point,snapped!=null?SourceId.NativeRouteSample:SourceId.DeveloperPrior,estimated:true),RetreatFallbackScore(a,self,point),false,EstimateStatus.Estimated,HoldOnly:false);
        if(GlobalVars.CurTime>=RetreatRouteNextReceipt)
        {
            RetreatRouteNextReceipt=GlobalVars.CurTime+1;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_RETREAT_ROUTE_SAFE",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,tower=t.Handle,walker=t.Walker,distance=best,
                exit=new{point.X,point.Y,point.Z},snapped=snapped!=null,original=choice.Point.HasValue?new{choice.Point.Value.X,choice.Point.Value.Y}:null,
                scope="retreat started inside an untanked enemy tower's player range: stand straight away past it (a); legs crossing other untanked ranges retired (b)"});
        }
        return replaced;
    }
}
