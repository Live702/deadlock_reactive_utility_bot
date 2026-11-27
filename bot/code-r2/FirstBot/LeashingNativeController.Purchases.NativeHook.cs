#if N5_NATIVE_PURCHASE_PATCH
using Bot.Contracts;
using Bot.Utility;
using DeadworksManaged.Api;
internal static partial class LeashingNativeController
{
    internal static void PurchasePre(NativePurchaseEvent e)
    {
        if(!PurchasePortIntegration.InterceptEnabled||e.Pawn is not{} pawn||!Actors.TryGetValue(pawn.EntityHandle,out var a))return;
        var state=PurchaseFor(a);state.Calls++;
        var before=PurchaseRead(a,pawn,state.Policy.Next?.NativeName??"");
        if(!before.Alive||before.Controller==0||!BotOwnership.IsInitialized(a.Handle)||PurchasesInFlight.Contains(a.Handle))
        {e.Block=true;return;}
        var choice=state.Policy.Intercept(true,true,e.OriginalItem,before,GlobalVars.TickCount,GlobalVars.CurTime);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_PURCHASE_INTERCEPT",new{request=e.RequestId,actor=a.Handle,life=a.Life,original=e.OriginalItem,choice});
        if(choice.Disposition==PurchaseDisposition.Suppress){e.Block=true;return;}
        if(choice.Disposition==PurchaseDisposition.PassUnowned)return;
        if(choice.Item is not{} item||!PurchasePolicy.ValidName(item)){e.Block=true;return;}
        if(choice.Disposition==PurchaseDisposition.Substitute)e.ReplacementItem=item;
        PendingPurchases[e.RequestId]=new(a,state,choice,before);PurchasesInFlight.Add(a.Handle);
    }
    internal static void PurchasePost(NativePurchaseCompletedEvent e)
    {
        if(!PurchasePortIntegration.InterceptEnabled||!PendingPurchases.Remove(e.RequestId,out var pending))return;
        var a=pending.Actor;
        try
        {
            var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(pending.Before.Pawn);
            var after=pawn is{IsValid:true}&&e.Pawn?.EntityHandle==pending.Before.Pawn
                ?PurchaseRead(a,pawn,pending.Decision.Item!):pending.Before with{Alive=false,Controller=0};
            bool matched=e.EffectiveItem==pending.Decision.Item;
            PurchaseReceipt(a,pending.State,pending.State.Policy.Receive(pending.Decision,pending.Before,after,e.NativeReturned,e.Dispatched&&matched));
        }
        finally{PurchasesInFlight.Remove(a.Handle);}
    }
}
#endif
