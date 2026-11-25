using System.Text.Json;
using System.Text.RegularExpressions;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;

// Native command discovery/probe, not a grant or a claim that a working BuyItem binding exists.
public sealed class NativeShopProbe : DeadworksPluginBase
{
    public override string Name=>"NativeShopProbe";
    private readonly Dictionary<uint,BuildProgress> _builds=new();
    private sealed record Attempt(uint ItemId,string ItemName,string Command,int Wallet,int Inventory,float Started,bool Dispatched);
    private readonly Dictionary<uint,Attempt> _pending=new();
    private static void Log(string kind,object data)=>Console.WriteLine("N5_SHOP "+JsonSerializer.Serialize(new {time=GlobalVars.CurTime,kind,data}));
    private static void ServerConsole(Caller caller) {if(caller.Player!=null) throw new CommandException("Use the dedicated server console.");}
    public override void OnStartupServer(){_builds.Clear();_pending.Clear();}
    [Command("meta_shop_commands",Description="Enumerate actual registered buy/purchase/shop commands; does not buy")]
    public void Discover(Caller caller)
    {
        ServerConsole(caller);
        foreach(var command in Server.EnumerateConCommands().Where(c=>Regex.IsMatch(c.Name,"buy|purchase|shop",RegexOptions.IgnoreCase)))
            Log("registered-command-candidate",new {command.Name,command.Description,command.Flags,
                status="discovered only; player-context purchase semantics unverified"});
    }
    [Command("meta_build_load",Description="Load an extracted native per-hero build for an owned bot")]
    public void Load(Caller caller,uint actor,string hero,string nativeKv3Path)
    {
        ServerConsole(caller);
        var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(actor);
        if(!BotOwnership.IsInitialized(actor) || pawn?.PlayerData==null) throw new CommandException("Owned initialized bot required.");
        var build=NativeBuildReader.Read(nativeKv3Path,hero);
        if(pawn.PlayerData.HeroID!=build.HeroId) throw new CommandException("Native build hero does not match bot hero.");
        _builds[actor]=new(build);
        Log("native-build-loaded",new {actor,build,workingNativePurchaseBinding=(string?)null});
    }
    [Command("meta_buy_probe",Description="Try the NEXT native build item via a discovered buy command; never grants")]
    public void TryBuy(Caller caller,uint actor,string nativeCommand="buyitem",string argumentKind="name")
    {
        ServerConsole(caller);
        if(!BotOwnership.IsInitialized(actor) || !_builds.TryGetValue(actor,out var progress) || progress.Next is not {} step)
            throw new CommandException("Owned initialized bot with a next native build step required.");
        if(_pending.ContainsKey(actor)) throw new CommandException("A purchase observation is already pending.");
        if(!Regex.IsMatch(nativeCommand,"^[a-zA-Z0-9_]+$") || !Regex.IsMatch(nativeCommand,"buy|purchase",RegexOptions.IgnoreCase) ||
            Regex.IsMatch(nativeCommand,"give|grant|random|draft|spawn|quickbuy",RegexOptions.IgnoreCase))
            throw new CommandException("Select an item-argument buy candidate from discovery; grants/random/unknown quickbuy queue are excluded.");
        var registered=Server.EnumerateConCommands().FirstOrDefault(c=>c.Name==nativeCommand);
        bool clientCandidate=nativeCommand=="buyitem";
        if(registered==null && !clientCandidate) throw new CommandException("Command is neither the sourced buyitem candidate nor registered on this host.");
        if(clientCandidate && argumentKind!="name") throw new CommandException("The sourced buyitem candidate uses an upgrade name; ID form is not established.");
        if(step.ItemName==null || !ItemInfo.Exists(step.ItemName)) throw new CommandException("Build item name is unmapped or not in native definitions.");
        var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(actor);
        if(pawn?.Controller==null || pawn.AbilityComponent==null) throw new CommandException("Native pawn/controller/abilities unavailable.");
        if(argumentKind is not ("name" or "id")) throw new CommandException("Argument kind is name or id, per the actual native command contract.");
        if(step.ImbueTarget!=null)
        {Log("refused",new {actor,reason="imbue argument binding not established",step});return;}
        string argument=argumentKind=="name"?step.ItemName:step.AbilityId.ToString(System.Globalization.CultureInfo.InvariantCulture);
        string command=nativeCommand+" "+argument;
        int wallet=pawn.GetCurrency(ECurrencyType.EGold),inventory=Count(pawn,step.ItemName);
        bool inShop=pawn.Schema.m_bInItemShopZone;
        bool dispatched=Server.ExecuteCommandAsPlayer(pawn.Controller.Slot,command);
        _pending[actor]=new(step.AbilityId,step.ItemName,command,wallet,inventory,GlobalVars.CurTime,dispatched);
        Log("player-context-request",new {actor,step,command,dispatched,walletBefore=wallet,inventoryBefore=inventory,
            inShop,flags=registered?.Flags,description=registered?.Description,
            bindingSource=clientCandidate?"n2 21.55.46: copied server.dll buyitem/BuyItem strings + Modlock 4d1c31e pawn_observer.h:318-322; unregistered client-command candidate":"actual registered ConCommand candidate",
            scope="native client/player-context command probe; dispatch is not purchase success"});
    }
    private static int Count(CCitadelPlayerPawn pawn,string item)=>pawn.AbilityComponent?.Abilities.Count(a=>a.IsValid && a.IsItem && a.AbilityName==item)??0;
    public override void OnGameFrame(bool simulating,bool firstTick,bool lastTick)
    {
        if(!simulating) return;
        foreach(var actor in _pending.Keys.ToArray())
        {
            var request=_pending[actor];
            var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(actor);
            if(pawn==null || !pawn.IsValid)
            {Log("outcome-unknown",new {actor,reason="pawn removed during native purchase probe"});_pending.Remove(actor);continue;}
            int wallet=pawn.GetCurrency(ECurrencyType.EGold),inventory=Count(pawn,request.ItemName);
            bool observed=_builds[actor].ObservePurchase(request.ItemId,request.Wallet,wallet,request.Inventory,inventory,request.Dispatched);
            if(!observed && GlobalVars.CurTime-request.Started<2) continue;
            Log(observed?"purchase-state-delta-candidate":"refused-or-unknown",new {
                actor,request.ItemId,request.ItemName,request.Command,walletBefore=request.Wallet,walletAfter=wallet,
                observedNetSpend=request.Wallet-wallet,inventoryBefore=request.Inventory,inventoryAfter=inventory,
                advancedBuild=observed,nativeRefusalReason="not exposed by ExecuteCommandAsPlayer; inspect raw server console",
                evidenceLimit="wallet/inventory deltas are candidates; native transaction causality and eligibility require independent runtime review"
            });
            _pending.Remove(actor);
        }
    }
}
