using DeadworksManaged.Api;

// Uses only n8's separately revertible framework event patch; no plugin-side
// vtable, command layout, RVA or detour machinery. Both flags default OFF.
public sealed partial class PurchasePortIntegration : N5PluginBase
{
    public override string Name=>"PurchasePortIntegration";
    internal static readonly bool InterceptEnabled=Environment.GetEnvironmentVariable("N5_BUY_INTERCEPT")=="1"&&!MetaBot.ReplicaDisable.Buy;
    internal static readonly bool CommandEnabled=Environment.GetEnvironmentVariable("N5_BUY")=="1"&&!MetaBot.ReplicaDisable.Buy;
    internal static bool Enabled=>InterceptEnabled||CommandEnabled;
    #if N5_NATIVE_PURCHASE_PATCH
    internal const bool PatchedApi=true;
#else
    internal const bool PatchedApi=false;
#endif
    internal static bool HookRequested=>PatchedApi&&InterceptEnabled&&Environment.GetEnvironmentVariable("N5_NATIVE_PURCHASE_HOOK")=="1";
    internal static bool HookConfigured=>HookRequested; // Requested availability; installation is separately receipted by framework.
    internal static bool RegisteredCommand {get;private set;}
    // n1 05:4x (option B, brain off): the player route when buyitem is not a registered ConCommand (6882, run 110).
    // A player's shop sends "buyitem <item>" as a CLIENT command; for our fake-client bots Server.ClientCommand puts it
    // on that same client-command path (observed below through OnClientConCommand). N5_BUY_CLIENT_COMMAND, default OFF.
    internal static readonly bool ClientCommandRequested=Environment.GetEnvironmentVariable("N5_BUY_CLIENT_COMMAND")=="1";
    internal static bool ClientCommandRoute=>CommandEnabled&&ClientCommandRequested&&!RegisteredCommand;
    private static long clientBuySeen;
    private static bool sawNative;
    protected override void OnStartupServerCore()
    {
        LeashingNativeController.ResetPurchasePort();LeashingNativeController.PreparePurchaseShops();sawNative=false;
        RegisteredCommand=CommandEnabled&&Server.EnumerateConCommands().Any(c=>c.Name=="buyitem");
        if(Enabled)EvidenceJournalWorker.EnqueueDiagnostic("N5_PURCHASE_PORT",new{patchedApi=PatchedApi,status=InterceptEnabled&&!PatchedApi?"NativeHookNotCompiled":HookRequested?"NativeHookRequestedNotYetObserved":RegisteredCommand?"RegisteredCommandCandidate":ClientCommandRoute?"ClientCommandRouteCandidate":"NativePurchaseRouteUnavailable",nativeCallbackObserved=sawNative,intercept=InterceptEnabled,command=CommandEnabled,hookRequested=HookRequested,registeredBuyitem=RegisteredCommand,prescribedItems=19,nativeRandomBuyingControlled=(bool?)null,scope="configuration is not hook-install or purchase proof; observe framework install receipt and native callbacks"});
    }
    protected override void OnUnloadCore(){RegisteredCommand=false;LeashingNativeController.ResetPurchasePort();}
    // Proof that our buyitem reached the game's client-command path (the path a player's command takes). Observe only.
    public override HookResult OnClientConCommand(ClientConCommandEvent e)
    {
        if(ClientCommandRoute&&e.Command=="buyitem")
            EvidenceJournalWorker.EnqueueDiagnostic("N5_BUY_CLIENT_COMMAND_SEEN",new{tick=GlobalVars.TickCount,seen=++clientBuySeen,controller=e.Controller?.EntityHandle,
                args=e.Args,scope="our Server.ClientCommand buyitem observed on the engine's client-command path; observation, not purchase proof (see N5_PURCHASE_RECEIPT)"});
        return HookResult.Continue;
    }
}
