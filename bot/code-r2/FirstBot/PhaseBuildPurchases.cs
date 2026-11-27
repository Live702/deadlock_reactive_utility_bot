using Bot.Contracts;
using Bot.Utility;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;

// Interim prescribed guide: n1 ruling 2026-11-27 03:33; USER's list replaces it.
// Engine-thread reads of OWN inventory/wallet only. Never grants, skips, or sets money.
public sealed class PhaseBuildPurchases : N5PluginBase
{
    public override string Name=>"PhaseBuildPurchases";
    internal static readonly bool Enabled=Environment.GetEnvironmentVariable("N5_PHASE_BUY")=="1";
    private static StaticBuild? guide;
    private static bool commandAvailable;
    private static string unavailable="NotInitialized";
    private sealed class State(StaticBuild build)
    {
        internal readonly BuildProgress Progress=new(build);
        internal BuildPurchaseObservation? Pending;
        internal float RequestedAt,RetryAt;
        internal uint Life;
        internal string LastReason="";
        internal readonly Dictionary<string,int> NativeInventory=new();internal bool InventoryStarted;
    }
    private static readonly Dictionary<uint,State> states=new();
    private static void Log(object data)=>EvidenceJournalWorker.EnqueueDiagnostic("N5_PHASE_BUY",data);
    protected override void OnStartupServerCore()
    {
        states.Clear();guide=null;commandAvailable=false;unavailable="Disabled";
        if(!Enabled)return;
        try
        {
            string? path=Environment.GetEnvironmentVariable("N5_NATIVE_BUILD_KV3");
            if(path==null&&NativeProjectPaths.Root is{} root)path=Path.Combine(root,"downloads/native/cfg/valve_builds.kv3");
            if(path==null||!File.Exists(path)){unavailable="PrescribedGuideUnavailable";return;}
            guide=NativeBuildReader.Read(path,"hero_inferno",includeSourceHash:false) with
            {Interpretation="INTERIM prescribed Valve Infernus guide, n1 03:33 ruling; USER list supersedes; nonoptional stored order"};
            commandAvailable=Server.EnumerateConCommands().Any(c=>c.Name=="buyitem");
            unavailable=commandAvailable?"Ready":"NativeBuyitemCommandAbsent";
        }
        catch(Exception e){unavailable="GuideOrCommandUnavailable:"+e.GetType().Name;}
        finally{Log(new{enabled=Enabled,status=unavailable,guide=guide?.BuildId,interim=true,permission="normal player buyitem only; no setters or grants"});}
    }
    internal static (int? Wallet,int? NextCost,bool Ready) Observe(CCitadelPlayerPawn pawn,uint life,bool nativeBuying=false)
    {
        if(!Enabled||guide==null||pawn.Controller is not{} controller||!pawn.IsAlive||!BotOwnership.IsInitialized(pawn.EntityHandle))return(default,default,false);
        if(!states.TryGetValue(controller.EntityHandle,out var state))states[controller.EntityHandle]=state=new(guide);
        if(state.Life!=life){state.Pending=null;state.Life=life;}
        var step=state.Progress.Next;
        if(step?.ItemName is not{} name)return(pawn.GetCurrency(ECurrencyType.EGold),null,false);
        int? cost=NativePrices.Authored(name);
        int inventory=pawn.AbilityComponent?.Abilities.Count(a=>a.IsValid&&a.IsItem&&a.AbilityName==name)??0;
        int wallet=pawn.GetCurrency(ECurrencyType.EGold);
        if(nativeBuying)
        {
            if(pawn.AbilityComponent is{} abilities)
            {
                var counts=new Dictionary<string,int>();
                foreach(var item in abilities.Abilities)if(item.IsValid&&item.IsItem)counts[item.AbilityName]=counts.GetValueOrDefault(item.AbilityName)+1;
                foreach(var item in counts)
                {
                    int old=state.NativeInventory.GetValueOrDefault(item.Key);
                    if(state.InventoryStarted&&item.Value>old)
                    {
                        bool prescribed=state.Progress.Next?.ItemName==item.Key;
                        Log(new{actor=pawn.EntityHandle,life,item=item.Key,status="native-bought",inventoryBefore=old,inventoryAfter=item.Value,prescribedNext=prescribed,causality="native acquisition; no competing command issued",guideFidelity="native guide order not controlled"});
                        // Acquisition receipt suffices to observe the native guide step. Never credit our dispatch.
                        if(prescribed)state.Progress.ObserveNativeAcquisition(state.Progress.Next!.AbilityId,old,item.Value);
                    }
                }
                state.NativeInventory.Clear();foreach(var item in counts)state.NativeInventory[item.Key]=item.Value;
                state.InventoryStarted=true;
            }
            if(state.LastReason!="DeferToNativeBuying"){state.LastReason="DeferToNativeBuying";Log(new{actor=pawn.EntityHandle,life,status=state.LastReason,interimGuide=guide.BuildId,blocksFarm=false});}
            return(wallet,state.Progress.Next?.ItemName is{} next?NativePrices.Authored(next):null,false);
        }
        bool shop=pawn.Schema.m_bInItemShopZone||ConVars.citadel_allow_purchasing_anywhere.Value;
        var current=new BuildPurchaseObservation(pawn.EntityHandle,life,controller.EntityHandle,step.AbilityId,cost??0,wallet,inventory,pawn.IsAlive,shop,commandAvailable,step.ImbueTarget==null);
        if(state.Pending is{} pending)
        {
            // A matched own inventory+wallet receipt advances the guide; dispatch alone never does.
            // Autonomous Valve shopping can confound request causality; this is acquisition evidence.
            if(BuildPurchasePolicy.Received(new(pending,current,true)))
            {
                state.Progress.ObservePurchase(step.AbilityId,pending.Wallet,wallet,pending.Inventory,inventory,true);
                state.Pending=null;
                Log(new{actor=pawn.EntityHandle,life,item=name,status="InventoryReceiptAdvanced",walletBefore=pending.Wallet,walletAfter=wallet,inventoryBefore=pending.Inventory,inventoryAfter=inventory,causality="acquisition observed; autonomous native shopping not excluded"});
                return(wallet,state.Progress.Next?.ItemName is{} next?NativePrices.Authored(next):null,false);
            }
            if(GlobalVars.CurTime-state.RequestedAt>=2){state.Pending=null;state.RetryAt=GlobalVars.CurTime+5;Log(new{actor=pawn.EntityHandle,life,item=name,status="NoReceiptNoAdvance"});}
        }
        bool ready=state.Pending==null&&GlobalVars.CurTime>=state.RetryAt&&BuildPurchasePolicy.CanRequest(current);
        string reason=ready?"AffordableNativeShopBuy":!commandAvailable?unavailable:cost==null?"UnknownNextCost":wallet<cost?"BelowNextCost":!shop?"OutsideNativeShopZone":step.ImbueTarget!=null?"ImbueBindingUnsupported":"AwaitingReceiptOrRetry";
        if(state.LastReason!=reason){state.LastReason=reason;Log(new{actor=pawn.EntityHandle,life,item=name,cost,wallet,status=reason,blocksFarm=false});}
        return(wallet,cost,ready);
    }
    internal static void Request(CCitadelPlayerPawn pawn,uint life)
    {
        if(!Observe(pawn,life).Ready||pawn.Controller is not{} controller||!states.TryGetValue(controller.EntityHandle,out var state)||state.Progress.Next?.ItemName is not{} name)return;
        var step=state.Progress.Next;
        if(!System.Text.RegularExpressions.Regex.IsMatch(name,"^[a-z0-9_]+$")||!ItemInfo.Exists(name))return;
        int wallet=pawn.GetCurrency(ECurrencyType.EGold),count=pawn.AbilityComponent?.Abilities.Count(a=>a.IsValid&&a.IsItem&&a.AbilityName==name)??0;
        var before=new BuildPurchaseObservation(pawn.EntityHandle,life,controller.EntityHandle,step.AbilityId,NativePrices.Authored(name)??0,wallet,count,pawn.IsAlive,pawn.Schema.m_bInItemShopZone||ConVars.citadel_allow_purchasing_anywhere.Value,commandAvailable,step.ImbueTarget==null);
        if(!BuildPurchasePolicy.CanRequest(before))return;
        bool dispatched=Server.ExecuteCommandAsPlayer(controller.Slot,"buyitem "+name);
        state.RetryAt=GlobalVars.CurTime+5;state.RequestedAt=GlobalVars.CurTime;
        if(dispatched)state.Pending=before;
        Log(new{actor=pawn.EntityHandle,life,item=name,before.Cost,wallet,dispatched,status="RequestedNotPurchaseSuccess"});
    }
}
