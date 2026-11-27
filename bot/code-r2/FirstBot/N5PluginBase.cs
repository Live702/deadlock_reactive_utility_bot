using DeadworksManaged.Api;

// All native override entry points are sealed and measured; helpers are charged to their outer callback.
public abstract class N5PluginBase : DeadworksPluginBase
{
    protected virtual void OnCheckTransmitCore(CheckTransmitEvent e) {}
    public sealed override void OnCheckTransmit(CheckTransmitEvent e)
    {
        using var cost=PluginFrameCosts.Measure(Name,"OnCheckTransmit");
        OnCheckTransmitCore(e);
    }
    protected virtual void OnEntityCreatedCore(EntityCreatedEvent e) {}
    public sealed override void OnEntityCreated(EntityCreatedEvent e)
    {
        using var cost=PluginFrameCosts.Measure(Name,"OnEntityCreated");
        OnEntityCreatedCore(e);
    }
    protected virtual void OnEntityDeletedCore(EntityDeletedEvent e) {}
    public sealed override void OnEntityDeleted(EntityDeletedEvent e)
    {
        using var cost=PluginFrameCosts.Measure(Name,"OnEntityDeleted");
        OnEntityDeletedCore(e);
    }
    protected virtual void OnGameFrameCore(bool simulating, bool firstTick, bool lastTick) {}
    public sealed override void OnGameFrame(bool simulating, bool firstTick, bool lastTick)
    {
        if(PluginFrameCosts.WindowEnded)return;
        using var cost=PluginFrameCosts.Measure(Name,"OnGameFrame");
        OnGameFrameCore(simulating,firstTick,lastTick);
    }
    protected virtual void OnLoadCore(bool isReload) {}
    public sealed override void OnLoad(bool isReload)
    {
        using var cost=PluginFrameCosts.Measure(Name,"OnLoad");
        EvidenceJournalWorker.Attach();
        OnLoadCore(isReload);
    }
    protected virtual void OnModifierEventCore(ModifierEvent e) {}
    public sealed override void OnModifierEvent(ModifierEvent e)
    {
        using var cost=PluginFrameCosts.Measure(Name,"OnModifierEvent");
        OnModifierEventCore(e);
    }
    protected virtual void OnPawnHeroInitializedCore(CCitadelPlayerPawn pawn) {}
    public sealed override void OnPawnHeroInitialized(CCitadelPlayerPawn pawn)
    {
        using var cost=PluginFrameCosts.Measure(Name,"OnPawnHeroInitialized");
        OnPawnHeroInitializedCore(pawn);
    }
    protected virtual void OnProcessUsercmdsCore(ProcessUsercmdsEvent e) {}
    public sealed override void OnProcessUsercmds(ProcessUsercmdsEvent e)
    {
        using var cost=PluginFrameCosts.Measure(Name,"OnProcessUsercmds");
        OnProcessUsercmdsCore(e);
    }
    protected virtual void OnStartupServerCore() {}
    public sealed override void OnStartupServer()
    {
        using var cost=PluginFrameCosts.Measure(Name,"OnStartupServer");
        try{OnStartupServerCore();}
        catch(Exception error)
        {
            EvidenceJournalWorker.EnqueueDiagnostic("N5_STARTUP_FAULT",new{plugin=Name,stage="OnStartupServer",error=error.GetType().Name,error.Message,error.StackTrace,
                scope="producer startup failed; no empty catalogue or missing phase facts may be credited as success"});
            throw;
        }
    }
    protected virtual HookResult OnTakeDamageCore(TakeDamageEvent e) =>HookResult.Continue;
    public sealed override HookResult OnTakeDamage(TakeDamageEvent e)
    {
        using var cost=PluginFrameCosts.Measure(Name,"OnTakeDamage");
        return OnTakeDamageCore(e);
    }
    protected virtual void OnUnloadCore() {}
    public sealed override void OnUnload()
    {
        using(var cost=PluginFrameCosts.Measure(Name,"OnUnload")){OnUnloadCore();}
        // Flush after each teardown callback. Final-tick deltas are merged by tick by the checker.
        PluginFrameCosts.Flush(true);
        // Authorized post-window drain; its duration is reported in the completion journal.
        EvidenceJournalWorker.Detach();
    }
}
