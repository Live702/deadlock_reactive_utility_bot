using Bot.Contracts;
using Bot.Utility;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision.Fixtures;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using System.Numerics;
using System.Reflection;
using System.Text.Json;
internal static partial class LeashingNativeController
{
    private sealed class PurchaseState
    {
        internal readonly PurchasePolicy Policy=new(PrescribedBuild6875.Items);
        internal readonly PurchasePortAdapter Adapter=new();
        internal uint Life;
        internal float ApprovedAt=float.NegativeInfinity,Cooldown;
        internal int NoNativeCalls;internal ulong Calls=0;
        internal string Status="";
    }
    private static readonly Dictionary<uint,PurchaseState> PurchaseStates=new();
    private sealed record PurchaseShop(int Team,int Lane,Vector3 Point);
    private static PurchaseShop[] PurchaseShops=[];
    private sealed record PendingPurchase(Actor Actor,PurchaseState State,PurchaseInterception Decision,PurchaseSnapshot Before);
    private static readonly Dictionary<ulong,PendingPurchase> PendingPurchases=new();
    private static readonly HashSet<uint> PurchasesInFlight=[];
    private static readonly SchemaAccessor<uint> PurchaseHeroPawn=new("CCitadelPlayerController"u8,"m_hHeroPawn"u8);
    internal static void PreparePurchaseShops()
    {
        PurchaseShops=[];if(!PurchasePortIntegration.Enabled)return;
        using var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("MetaBot.TravelReferenceInputs");if(stream==null)return;
        using var doc=JsonDocument.Parse(stream);var shops=new List<PurchaseShop>();
        foreach(var n in doc.RootElement.GetProperty("native_origin_nodes").EnumerateArray())
        {
            if(n.GetProperty("kind").GetString()!="shop_trigger"||!int.TryParse(n.GetProperty("authored_team").GetString(),out int team)||team is not(2 or 3))continue;
            int.TryParse(n.GetProperty("authored_lane").GetString(),out int lane);var p=n.GetProperty("origin");
            shops.Add(new(team,lane,new(p[0].GetSingle(),p[1].GetSingle(),p[2].GetSingle())));
        }
        PurchaseShops=shops.ToArray();
    }
    internal static void ResetPurchasePort(){PurchaseStates.Clear();PendingPurchases.Clear();PurchasesInFlight.Clear();}
    private static PurchaseState PurchaseFor(Actor a)
    {
        if(!PurchaseStates.TryGetValue(a.Controller,out var state))PurchaseStates[a.Controller]=state=new();
        if(state.Life!=a.Life){state.Policy.ResetLife();state.Life=a.Life;state.ApprovedAt=float.NegativeInfinity;state.NoNativeCalls=0;}
        return state;
    }
    private static PurchaseSnapshot PurchaseRead(Actor a,CCitadelPlayerPawn pawn,string item)
    {
        // Resolve the full pawn handle and controller on EVERY boundary; never use
        // a different pawn at a reused entity index or a previous life's approval.
        var controller=pawn.Controller;
        bool joined=pawn.IsValid&&pawn.EntityHandle==a.Handle&&controller is{IsValid:true}&&controller.EntityHandle==a.Controller&&PurchaseHeroPawn.Get(controller.Handle)==pawn.EntityHandle;
        int count=joined?pawn.AbilityComponent?.Abilities.Count(x=>x.IsValid&&x.IsItem&&x.AbilityName==item)??0:0;
        return new(a.Handle,joined?a.Controller:0,a.Life,joined&&pawn.IsAlive,joined?pawn.GetCurrency(ECurrencyType.EGold):0,count,joined&&pawn.Schema.m_bInItemShopZone);
    }
    private static void PurchaseStatus(Actor a,PurchaseState state,string status)
    {
        if(state.Status==status)return;state.Status=status;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_PURCHASE_OPTION",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,index=state.Policy.Index,next=state.Policy.Next,status,blocksFarm=false});
    }
    static partial void PopulatePurchasePhaseFacts(Actor a,PolicyFrame frame,ref PhaseGateObservation observation)
    {
        if(!PurchasePortIntegration.Enabled)return;
        var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(a.Handle);if(pawn is not{IsValid:true})return;
        var state=PurchaseFor(a);var snapshot=PurchaseRead(a,pawn,state.Policy.Next?.NativeName??"");
        observation=observation with{UnspentSouls=PhaseFact(observation,snapshot.Wallet)};
        if(state.Policy.Next is{} next)observation=observation with{NextItemCost=PhaseFact(observation,next.Cost)};
    }
    // Client-command route: the engine may run a fake client's command after this frame, so the outcome is judged again
    // 0.5 s later from our own wallet and inventory (the adapter's immediate receipt can read "not yet").
    private static readonly Dictionary<uint,(float At,uint Life,string Item,PurchaseSnapshot Before)> ClientBuyPending=new();
    private static void ClientBuyOutcome(Actor a)
    {
        if(!ClientBuyPending.TryGetValue(a.Handle,out var p)||GlobalVars.CurTime-p.At<.5f)return;
        ClientBuyPending.Remove(a.Handle);
        var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(a.Handle);if(pawn is not{IsValid:true}||a.Life!=p.Life)return;
        var after=PurchaseRead(a,pawn,p.Item);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_BUY_CLIENT_COMMAND_OUTCOME",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,item=p.Item,
            walletBefore=p.Before.Wallet,walletAfter=after.Wallet,itemCountBefore=p.Before.ItemCount,itemCountAfter=after.ItemCount,inShop=after.InNativeShop,
            acquired=after.ItemCount>p.Before.ItemCount,soulsSpent=p.Before.Wallet-after.Wallet,
            scope="0.5 s after our client-command buyitem: own inventory count up = bought; wallet change can include income"});
    }
    static partial void CollectPurchasePhaseCandidates(Actor a,PolicyFrame frame,PhaseGateDecision gate)
    {
        if(!PurchasePortIntegration.Enabled)return;
        ClientBuyOutcome(a);
        var state=PurchaseFor(a);
        if(!PurchasePortIntegration.HookConfigured&&!PurchasePortIntegration.RegisteredCommand&&!PurchasePortIntegration.ClientCommandRoute){PurchaseStatus(a,state,"NativePurchaseRouteUnavailable;ValveBuyingUnchanged");return;}
        if(!gate.CanOffer(PhaseOption.BuyNextItem))return;
        if(state.Policy.Failed||state.NoNativeCalls>=3){PurchaseStatus(a,state,"BuyFailed;ContinueFarming");return;}
        var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(a.Handle);if(pawn is not{IsValid:true})return;
        var own=PurchaseRead(a,pawn,state.Policy.Next?.NativeName??"");
        if(!own.InNativeShop)
        {
            var shop=PurchaseShops.Where(s=>s.Team==a.Team&&(s.Lane==0||s.Lane==a.Lane)).OrderBy(s=>Vector3.DistanceSquared(frame.Self.Position,s.Point)).FirstOrDefault();
            if(shop==null){PurchaseStatus(a,state,"NoPublicOwnShop;ContinueFarming");return;}
            if(Nav.GetNearestPoint(shop.Point,maxDistance:250,hull:0) is not{} destination){PurchaseStatus(a,state,"OwnShopSnapUnavailable;ContinueFarming");return;}
            // This is a public route candidate, NOT shop eligibility. The native
            // in-zone bit is rechecked before any approved transaction.
            float travel=Vector3.Distance(frame.Self.Position,destination)/280;
            float value=8-MathF.Log(1+travel)*.65f-ScoreStructurePoint(a,frame.Self.Position,destination).Total;
            var point=new PositionChoice(true,0,PositionEstimate.From(destination,SourceId.PublicMap),Estimate.From(value,SourceId.Utility),false,EstimateStatus.Estimated);
            OfferPhasePlan(a,new(PhaseOption.BuyNextItem,ActivityKind.Buy,point,0,false,value,"AffordableNextItem;TravelToPublicOwnShop;NativeZoneRequired"));
            PurchaseStatus(a,state,"TravelToPublicOwnShop;NoPermissionBypass");return;
        }
        if(state.NoNativeCalls>=3||GlobalVars.CurTime<state.Cooldown){PurchaseStatus(a,state,"NativeShopDidNotCall;ContinueFarming");return;}
        if(float.IsFinite(state.ApprovedAt)&&GlobalVars.CurTime-state.ApprovedAt>=2)
        {state.NoNativeCalls++;state.Cooldown=GlobalVars.CurTime+2;state.ApprovedAt=float.NegativeInfinity;return;}
        var intent=state.Policy.Propose(true,own,GlobalVars.TickCount);
        if(intent==null){PurchaseStatus(a,state,state.Policy.Failed?"BuyFailedThreeAttempts":"NotCurrentlyEligible");return;}
        OfferPhaseCandidate(a,PhaseOption.BuyNextItem,8,"NextPrescribedItemAffordable;NativeShop;ReceiptRequired",()=>
        {
            if(!state.Policy.Approve(intent))return;
            if(!float.IsFinite(state.ApprovedAt))state.ApprovedAt=GlobalVars.CurTime;
            PurchaseStatus(a,state,"UtilityApprovedAwaitingNativePurchase");
            if((!PurchasePortIntegration.InterceptEnabled||!PurchasePortIntegration.HookRequested)&&PurchasePortIntegration.RegisteredCommand)
            {
                state.Adapter.Invoke(state.Policy,true,true,intent.Item,item=>PurchaseRead(a,pawn,item),GlobalVars.TickCount,GlobalVars.CurTime,
                    item=>Server.ExecuteCommandAsPlayer(pawn.Controller!.Slot,"buyitem "+item),receipt=>PurchaseReceipt(a,state,receipt));
            }
            else if((!PurchasePortIntegration.InterceptEnabled||!PurchasePortIntegration.HookRequested)&&PurchasePortIntegration.ClientCommandRoute)
            {
                // The player's own client-command route; dispatch is not success: the adapter joins wallet and inventory.
                state.Adapter.Invoke(state.Policy,true,true,intent.Item,item=>PurchaseRead(a,pawn,item),GlobalVars.TickCount,GlobalVars.CurTime,
                    item=>{ClientBuyPending[a.Handle]=(GlobalVars.CurTime,a.Life,item,PurchaseRead(a,pawn,item));Server.ClientCommand(pawn.Controller!.Slot,"buyitem "+item);return true;},
                    receipt=>PurchaseReceipt(a,state,receipt));
            }
        });
    }
    private static void PurchaseReceipt(Actor a,PurchaseState state,PurchaseReceipt receipt)
    {
        state.ApprovedAt=float.NegativeInfinity;state.NoNativeCalls=0;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_PURCHASE_RECEIPT",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,receipt,provenance="ordinary native transaction; inventory+wallet joined to this attempt; return alone is not success"});
    }
}
