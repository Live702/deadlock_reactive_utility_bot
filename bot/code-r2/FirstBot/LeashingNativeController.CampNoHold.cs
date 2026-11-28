using Bot.Contracts;
using DeadworksManaged.Api;
using Bot.Perception;
using Bot.Utility;
using MetaBot.Decision.Selection;
using MetaBot.Model;
using System.Numerics;
// N5_CAMP_APPROACH_NO_HOLD (n2 GO 10:00; 10:05 hold; 10:01 amendment), for run 126: a camp approach that holds the bot in
// place first gets a real target (the camp's public inspection point, nav-snapped, no FindPath); a second hold, or no
// snappable inspection point, ends the trip as a return and refuses the camp for 60 s.
internal static partial class LeashingNativeController
{
    internal static readonly bool CampApproachNoHoldEnabled=Environment.GetEnvironmentVariable("N5_CAMP_APPROACH_NO_HOLD")=="1";
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,CampApproachHoldWatch> CampHoldWatches=new();
    private static void CampApproachNoHoldWatch(Actor a,CampTripState trip,CampTripMemory memory,BotSession actor,double now,int activeCamp,Vector3 self,float? toApproachPoint)
    {
        if(!CampApproachNoHoldEnabled)return;
        var w=CampHoldWatches.GetValue(a,_=>new());
        var verdict=w.Observe(a.Life,activeCamp,trip.Phase==CampTripPhase.Approaching,now,self.X,self.Y,toApproachPoint);
        if(verdict==CampApproachHoldWatch.Verdict.None)return;
        Vector3? inspection=null;
        if(verdict==CampApproachHoldWatch.Verdict.Retarget&&activeCamp>=0&&activeCamp<PhaseCampProducer.Camps.Length)
        {
            var centre=PhaseCampProducer.Camps[activeCamp].Centre;
            if(PublicCampApproach.Stand(World(self),World(centre)) is{} raw)
            {a.Snaps++;var snap=Nav.GetNearestPoint(Vector(raw),maxDistance:400,hull:0);if(snap is{} g&&MetaBot.Decision.PositionEstimate.Finite(g))inspection=g;}
            if(inspection is{} p){memory.Camp=activeCamp;memory.ApproachPoint=p;memory.Inner=false;}
            else{w.End(activeCamp,now);verdict=CampApproachHoldWatch.Verdict.End;}
        }
        if(verdict==CampApproachHoldWatch.Verdict.End){trip.NotSelected(actor,now,0);trip.NotSelected(actor,now,0);}
        EvidenceJournalWorker.EnqueueDiagnostic("N5_CAMP_APPROACH_NO_HOLD",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,tick=GlobalVars.TickCount,camp=activeCamp,
            verdict=verdict.ToString(),holds=w.Holds,toApproachPoint,approachPointKnown=toApproachPoint.HasValue,inspection=inspection is{} q?new{q.X,q.Y,q.Z}:null,
            position=new{self.X,self.Y,self.Z},backoffSeconds=verdict==CampApproachHoldWatch.Verdict.End?CampApproachHoldWatch.BackoffSeconds:(double?)null,
            scope="camp approach held the bot in place (< 100 u in 8 s, not at a known approach point; unknown distance counts): first hold -> public inspection point, second -> end + 60 s backoff"});
    }
    private static bool CampApproachNoHoldBlocked(Actor a,int camp,double now)
        =>CampApproachNoHoldEnabled&&CampHoldWatches.TryGetValue(a,out var w)&&w.Blocked(camp,now);
}
