using Bot.Contracts;
using DeadworksManaged.Api;
using Bot.Utility;
using MetaBot.Decision.Selection;
using MetaBot.Model;
using System.Numerics;
// N5_CAMP_APPROACH_NO_HOLD (n2 GO 10:00, for run 126): end a camp approach that holds the bot in place.
internal static partial class LeashingNativeController
{
    internal static readonly bool CampApproachNoHoldEnabled=Environment.GetEnvironmentVariable("N5_CAMP_APPROACH_NO_HOLD")=="1";
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,CampApproachHoldWatch> CampHoldWatches=new();
    private static void CampApproachNoHoldWatch(Actor a,CampTripState trip,BotSession actor,double now,int activeCamp,Vector3 self,float? toApproachPoint)
    {
        if(!CampApproachNoHoldEnabled)return;
        var w=CampHoldWatches.GetValue(a,_=>new());
        if(!w.Observe(a.Life,activeCamp,trip.Phase==CampTripPhase.Approaching,now,self.X,self.Y,toApproachPoint))return;
        // End the trip as a return (the selector-abandon path), so the ordinary utility resumes this frame.
        trip.NotSelected(actor,now,0);trip.NotSelected(actor,now,0);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_CAMP_APPROACH_NO_HOLD",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,tick=GlobalVars.TickCount,camp=activeCamp,
            toApproachPoint,position=new{self.X,self.Y,self.Z},backoffSeconds=CampApproachHoldWatch.BackoffSeconds,
            scope="camp approach held the bot in place (< 100 u in 8 s, > 150 u from its approach point): trip ended, camp not offered for 60 s"});
    }
    private static bool CampApproachNoHoldBlocked(Actor a,int camp,double now)
        =>CampApproachNoHoldEnabled&&CampHoldWatches.TryGetValue(a,out var w)&&w.Blocked(camp,now);
}
