using DeadworksManaged.Api;
using MetaBot.Model;

public sealed partial class SoulObserver
{
    private readonly SoulAttribution _attribution=new();
    private float _nextCounters;
    private sealed record Counters(int Wallet,int Air,int Ground,int DenyGold,int LastHits,int Denies);
    private readonly Dictionary<uint,Counters> _counters=new();
    private void ObserveCandidate(CBaseEntity entity) => _attribution.Observe(new(entity.EntityHandle,
        entity.EntityIndex,GlobalVars.CurTime,entity.DesignerName,null));
    private void SampleCounters()
    {
        if(GlobalVars.CurTime<_nextCounters) return;
        _nextCounters=GlobalVars.CurTime+1;
        foreach(var handle in BotOwnership.Snapshot())
        {
            var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(handle);
            if(pawn==null || !pawn.IsValid) { _counters.Remove(handle);continue; }
            try
            {
                var data=pawn.PlayerData ?? throw new InvalidOperationException("PlayerData is not ready.");
                var now=new Counters(pawn.GetCurrency(ECurrencyType.EGold),data.CreepGoldAirOrb,
                    data.CreepGoldGroundOrb,data.CreepGoldDeny,data.LastHits,data.Denies);
                _counters.TryGetValue(handle,out var before);
                Log("actor-counters",new {actor=handle,team=pawn.TeamNum,lane=pawn.Controller==null?(int?)null:(int)pawn.Controller.AssignedLane,
                    values=now,delta=before==null?null:new Counters(now.Wallet-before.Wallet,now.Air-before.Air,
                        now.Ground-before.Ground,now.DenyGold-before.DenyGold,now.LastHits-before.LastHits,now.Denies-before.Denies),
                    causality="counter deltas are aggregate evidence, not per-opportunity attribution"});
                _counters[handle]=now;
            }
            catch(Exception ex) { Log("counter-error",new {actor=handle,error=ex.GetType().Name,ex.Message}); }
        }
    }
    [GameEventHandler("entity_killed")]
    public HookResult EntityKilled(GameEvent e)
    {
        using var callbackCost=PluginFrameCosts.Measure(Name,"EntityKilled");
        int? index=Integer(e,"entindex_killed");
        if(index is {} i && CBaseEntity.FromIndex<CNPC_Trooper>(i) is { IsValid:true } victim)
            SoulOriginTracker.Record(victim);
        return HookResult.Continue;
    }
    [GameEventHandler("currency_denied")]
    public HookResult Denied(GameEvent e)
    {
        using var callbackCost=PluginFrameCosts.Measure(Name,"Denied");
        uint? actor=e.GetPlayerPawn("userid")?.EntityHandle;
        int? index=Integer(e,"entindex_orb");
        uint? current=index is {} i?CBaseEntity.FromIndex(i)?.EntityHandle:null;
        var raw=new CurrencyObservation(e.Name,GlobalVars.CurTime,actor,current,index,Integer(e,"type"),
            Boolean(e,"is_denier"),Integer(e,"amount"));
        Log("denied-event",new {raw,actorOwned=actor is {} h && BotOwnership.Contains(h),
            attribution=_attribution.Record(raw),eventDelivery="declared schema; server-side delivery unverified"});
        return HookResult.Continue;
    }
}
