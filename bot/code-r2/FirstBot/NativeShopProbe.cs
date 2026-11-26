using System.Text.Json;
using System.Text.RegularExpressions;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;

// Native command discovery/probe, not a grant or a claim that a working BuyItem binding exists.
public sealed class NativeShopProbe : N5PluginBase
{
    public override string Name=>"NativeShopProbe";
    private static NativeShopProbe? Active;
    internal static StaticBuild? Definition(uint actor)=>Active?._builds.GetValueOrDefault(actor)?.Build;
    protected override void OnLoadCore(bool isReload)=>Active=this;
    protected override void OnUnloadCore(){if(Active==this) Active=null;}
    private readonly Dictionary<uint,BuildProgress> _builds=new();
    private float _nextPolicy;
    private readonly Dictionary<uint,string> _lastPolicyState=new();
    private readonly HashSet<uint> _confoundedPurchases=new();
    private readonly Dictionary<uint,(int Index,int Attempts,float RetryAt)> _retries=new();
    private readonly List<object> _unresolvedEvidence=new();
    private sealed record Attempt(uint ItemId,string ItemName,string Command,int Wallet,int Inventory,float Started,bool Dispatched,int? AuthoredCost);
    private readonly Dictionary<uint,Attempt> _pending=new();
    private static void Log(string kind,object data)=>Console.WriteLine("N5_SHOP "+JsonSerializer.Serialize(new {time=GlobalVars.CurTime,kind,data}));
    private static void ServerConsole(Caller caller) {if(caller.Player!=null) throw new CommandException("Use the dedicated server console.");}
    protected override void OnStartupServerCore(){_builds.Clear();_pending.Clear();_lastPolicyState.Clear();_confoundedPurchases.Clear();_retries.Clear();_unresolvedEvidence.Clear();_nextPolicy=0;}
    [Command("meta_shop_commands",Description="Enumerate actual registered buy/purchase/shop commands; does not buy")]
    public void Discover(Caller caller)
    {
        using var callbackCost=PluginFrameCosts.Measure(Name,"Discover");
        ServerConsole(caller);
        foreach(var command in Server.EnumerateConCommands().Where(c=>Regex.IsMatch(c.Name,"buy|purchase|shop",RegexOptions.IgnoreCase)))
            Log("registered-command-candidate",new {command.Name,command.Description,command.Flags,
                status="discovered only; player-context purchase semantics unverified"});
    }
    [Command("meta_build_load",Description="Load an extracted native per-hero build for an owned bot")]
    public void Load(Caller caller,uint actor,string hero,string nativeKv3Path)
    {
        using var callbackCost=PluginFrameCosts.Measure(Name,"Load");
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
        using var callbackCost=PluginFrameCosts.Measure(Name,"TryBuy");
        ServerConsole(caller);
        Request(actor,nativeCommand,argumentKind);
    }
    private void Request(uint actor,string nativeCommand,string argumentKind)
    {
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
        if(!inShop && !ConVars.citadel_allow_purchasing_anywhere.Value) throw new CommandException("Native shop zone or live scenario anywhere rule required.");
        var retry=_retries.GetValueOrDefault(actor);
        if(retry.Index==progress.Index && GlobalVars.CurTime<retry.RetryAt) return;
        _retries[actor]=(progress.Index,retry.Index==progress.Index?retry.Attempts+1:1,GlobalVars.CurTime+5);
        bool dispatched=Server.ExecuteCommandAsPlayer(pawn.Controller.Slot,command);
        _pending[actor]=new(step.AbilityId,step.ItemName,command,wallet,inventory,GlobalVars.CurTime,dispatched,NativePrices.Authored(step.ItemName));
        Log("player-context-request",new {actor,step,command,dispatched,walletBefore=wallet,inventoryBefore=inventory,
            inShop,authoredCost=NativePrices.Authored(step.ItemName),costSource=NativePrices.Source,costScope=NativePrices.Scope,
            flags=registered?.Flags,description=registered?.Description,
            bindingSource=clientCandidate?"n2 21.55.46: copied server.dll buyitem/BuyItem strings + Modlock 4d1c31e pawn_observer.h:318-322; unregistered client-command candidate":"actual registered ConCommand candidate",
            scope="native client/player-context command probe; dispatch is not purchase success"});
    }
    private static int Count(CCitadelPlayerPawn pawn,string item)=>pawn.AbilityComponent?.Abilities.Count(a=>a.IsValid && a.IsItem && a.AbilityName==item)??0;
    protected override void OnGameFrameCore(bool simulating,bool firstTick,bool lastTick)
    {
        if(LocketOneResearch.Enabled)return;
        if(LeashingNativeController.Enabled)return;
        if(!simulating || !GameRules.IsValid) return;
        foreach(var actor in _pending.Keys.ToArray())
        {
            var request=_pending[actor];
            var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(actor);
            if(pawn==null || !pawn.IsValid)
            {Log("outcome-unknown",new {actor,reason="pawn removed during native purchase probe"});_pending.Remove(actor);continue;}
            int wallet=pawn.GetCurrency(ECurrencyType.EGold),inventory=Count(pawn,request.ItemName);
            int spend=request.Wallet-wallet;
            bool costMatches=request.AuthoredCost is >0 && spend>0 && spend<=request.AuthoredCost;
            bool observed=pawn.IsAlive && costMatches && _builds[actor].ObservePurchase(request.ItemId,request.Wallet,wallet,request.Inventory,inventory,request.Dispatched);
            if(!observed && GlobalVars.CurTime-request.Started<2) continue;
            Log(observed?"purchase-state-delta-candidate":"refused-or-unknown",new {
                actor,request.ItemId,request.ItemName,request.Command,walletBefore=request.Wallet,walletAfter=wallet,
                observedNetSpend=request.Wallet-wallet,inventoryBefore=request.Inventory,inventoryAfter=inventory,
                advancedBuild=observed,request.AuthoredCost,costMatches,
                observedDiscount=request.AuthoredCost is {} quoted && costMatches?quoted-spend:(int?)null,
                mismatchReason=!costMatches?"nonpositive spend, spend above authored price, or unknown quote; causality requires review":null,
                nativeRefusalReason="not exposed by ExecuteCommandAsPlayer; inspect raw server console",
                evidenceLimit="wallet/inventory deltas are candidates; native transaction causality and eligibility require independent runtime review"
            });
            bool confounded=spend>0 && inventory<=request.Inventory || inventory>request.Inventory && spend<=0 ||
                request.AuthoredCost is {} quote && spend>quote || !pawn.IsAlive && spend>0;
            if(observed) {_confoundedPurchases.Remove(actor);_retries.Remove(actor);}
            else
            {
                if(confounded) _confoundedPurchases.Add(actor);
                bool acquired=inventory>request.Inventory;
                if(acquired || _retries.GetValueOrDefault(actor).Attempts>=3)
                {
                    var entry=new {actor,stepIndex=_builds[actor].Index,request.ItemId,request.ItemName,
                        status=acquired?"acquired; cost proof unresolved":"deferred; not acquired",
                        spend,inventoryBefore=request.Inventory,inventoryAfter=inventory,request.AuthoredCost,provenPurchase=false};
                    _unresolvedEvidence.Add(entry);Log("unresolved-evidence-ledger",entry);
                    _builds[actor].DeferUnprovenStep();_retries.Remove(actor);
                }
            }
            _pending.Remove(actor);
        }
        if(GlobalVars.CurTime>=_nextPolicy)
        {
            _nextPolicy=PeriodicWorkSchedule.Next(GlobalVars.CurTime,1,.625f);
            foreach(var actor in BotOwnership.Snapshot())
            {
                if(!BotOwnership.IsInitialized(actor) || _pending.ContainsKey(actor)) continue;
                try {PolicyStep(actor,"ordinary-build-buy");}
                catch(Exception ex){Log("policy-error",new{actor,error=ex.GetType().Name,ex.Message});}
            }
        }
    }    private void PolicyStep(uint actor,string intent)
    {
        // Unresolved ledger survives a later clean purchase; operational hold applies only to the affected step.
        if(_retries.TryGetValue(actor,out var retry) && GlobalVars.CurTime<retry.RetryAt) return;
        var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(actor);
        if(pawn?.PlayerData==null || !pawn.IsAlive) return;
        if(!_builds.TryGetValue(actor,out var progress))
        {
            string? source=Environment.GetEnvironmentVariable("N5_NATIVE_BUILD_KV3");
            if(source==null && NativeProjectPaths.Root is {} root) source=Path.Combine(root,"downloads/native/cfg/valve_builds.kv3");
            if(source==null || !File.Exists(source)){PolicyState(actor,"native-build-source-unavailable",intent);return;}
            string hero=((Heroes)pawn.PlayerData.HeroID).ToHeroName();
            var build=NativeBuildReader.Read(source,hero);
            progress=new(build);_builds[actor]=progress;
            Log("policy-native-build-loaded",new{actor,build});
        }
        while(progress.Next?.ImbueTarget!=null)
        {
            var skipped=progress.Next;
            progress.SkipUnsupportedImbue();
            Log("build-step-skipped",new{actor,step=skipped,reason="n2 22.00.32: imbue argument form unverified; skip explicitly, never guess",completedPurchase=false});
        }
        var step=progress.Next;
        if(step==null){PolicyState(actor,"static-sequence-exhausted-with-any-skips-recorded",intent);return;}
        if(step.ItemName==null){PolicyState(actor,"unmapped-next-item",intent);return;}
        bool inShop=pawn.Schema.m_bInItemShopZone;
        bool anywhere=ConVars.citadel_allow_purchasing_anywhere.Value;
        var difficulty=BotOwnership.DifficultyAtCreation(actor);
        bool profileAnywhere=difficulty is {} d && (int)d is 1 or 2 or 3 or 5;
        string eligibility=inShop?"native pawn shop zone":anywhere?"live scenario purchase-anywhere cvar":"not in shop and scenario anywhere rule is off";
        int? cost=NativePrices.Authored(step.ItemName);
        int wallet=pawn.GetCurrency(ECurrencyType.EGold);
        if(!(inShop||anywhere) || cost==null || cost<=0 || wallet<cost)
        {PolicyState(actor,$"not-practical:{eligibility}:wallet={wallet}:authoredCost={cost}",intent);return;}
        Log("policy-purchase-choice",new{actor,intent,step,wallet,cost,eligibility,creationDifficulty=difficulty?.ToString(),
            costScope=NativePrices.Scope,authoredBotProfileAnywhere=profileAnywhere,
            botProfileContext="Valve bot-AI profile only; never policy purchase permission",gankBehavior="where practical; failed/inaffordable purchase never blocks a gank intent"});
        Request(actor,"buyitem","name");
    }
    private void PolicyState(uint actor,string state,string intent)
    {
        if(_lastPolicyState.GetValueOrDefault(actor)==state) return;
        _lastPolicyState[actor]=state;
        Log("policy-wait-or-refusal",new{actor,state,intent,blocksGankIntent=false});
    }

}
