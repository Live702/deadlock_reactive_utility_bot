using DeadworksManaged.Api;
using MetaBot.Decision.Selection;

internal static partial class LeashingNativeController
{
    // Called only after RuneObserver resolves the exact native rune subclass,
    // userid and current owned pawn. Read-only; independent of the trip filter.
    private static void ObserveUnfilteredOwnedRunePickup(CCitadelPlayerPawn pawn,string item)
    {
        try
        {
            bool registered=Actors.TryGetValue(pawn.EntityHandle,out var actor);
            RuneHost? trip=null;
            if(registered&&Runes.TryGetValue(actor!,out var current)&&current.Life==actor!.Life)trip=current;
            var controller=pawn.Controller;var position=pawn.Position;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_RUNE_NATIVE_PICKUP",new{
                actor=pawn.EntityHandle,controller=controller?.EntityHandle,slot=controller?.Slot,team=pawn.TeamNum,
                lane=registered?(int?)actor!.Lane:null,life=registered?(uint?)actor!.Life:null,
                tick=GlobalVars.TickCount,time=GlobalVars.CurTime,clock=GameRules.GameClock,item,
                position=new{x=position.X,y=position.Y,z=position.Z},
                activity=registered?actor!.Activity.ToString():null,
                tripContext=trip==null?null:new{site=trip.Site,selectedPickup=trip.Pickup.Id.Value,
                    attempts=trip.Sites[trip.Site].Attempts,selected=actor!.Activity==ActivityKind.TakeRune},
                nativePickupHandle=(uint?)null,
                scope="native item_pickup exact rune subclass and resolved owned userid pawn: actor is the activator; event has no pickup entity handle; trip context does not filter this receipt; not a heavy-hit join"});
        }
        catch(Exception ex)
        {
            EvidenceJournalWorker.EnqueueDiagnostic("N5_RUNE_NATIVE_PICKUP_ERROR",new{
                item,tick=GlobalVars.TickCount,error=ex.GetType().Name,
                scope="unfiltered rune event telemetry unavailable; original trip observer still executes"});
        }
    }
}
