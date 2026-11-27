#if N5_NATIVE_PURCHASE_PATCH
using DeadworksManaged.Api;
public sealed partial class PurchasePortIntegration
{
    public override void OnNativePurchase(NativePurchaseEvent e)
    {
        using var cost=PluginFrameCosts.Measure(Name,"OnNativePurchase");
        if(!InterceptEnabled)return;
        if(!sawNative){sawNative=true;EvidenceJournalWorker.EnqueueDiagnostic("N5_PURCHASE_PORT",new{status="NativeCallbackObserved",request=e.RequestId});}
        LeashingNativeController.PurchasePre(e);
    }
    public override void OnNativePurchaseCompleted(NativePurchaseCompletedEvent e)
    {
        using var cost=PluginFrameCosts.Measure(Name,"OnNativePurchaseCompleted");
        LeashingNativeController.PurchasePost(e);
    }
}
#endif
