using System.Numerics;
using System.Reflection;
using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision.Motor;
// Labelled single-bot proof only. No item/currency/stack/charge/cooldown setters and no usercmd writes.
public sealed class LocketOneResearch:N5PluginBase
{
    public override string Name=>"LocketOneResearch";
    internal static bool Enabled=>Environment.GetEnvironmentVariable("N5_LOCKET1")=="1";
    private const string Item="upgrade_restorative_locket";
    private readonly HashSet<uint> initialized=new();private NativeMovementOrder movement=new();
    private JsonDocument? configuration;private JsonElement P=>configuration!.RootElement;
    private float F(string name)=>P.GetProperty(name).GetSingle();
    private string path="";private bool started,ended,settingsSaved,previousAi,purchased,castVerified,castPending,castEvent;
    private bool? previousSolo;private uint pawnHandle,itemHandle;private int slot=-1,startingWallet,otherItemsAtStart,buyAttempts,castAttempts,incomeSinceBuy;
    private int team,lane,cost,castCharges;private float start,nextPlan,nextSample,nextGuard,buyAt,castAt,cooldownBefore,retryAt,lastDamage;
    private long farmDamage;private LocketPurchase? purchase;private CBaseEntity[] shops=[];private Vector3 farmGoal,shopGoal;
    private bool shopKnown,farmVerified,shopMoveRequested,shopEntered;private string? lastIntent,pendingFailure;
    private void Record(string kind,object data)=>EvidenceJournalWorker.Enqueue(path,JsonSerializer.Serialize(new{kind,time=GlobalVars.CurTime,actor=pawnHandle,proof="LOCKET-1; earned souls; request is not success",data}),kind is "READY" or "final"?"N5_LOCKET1 "+kind:"");
    protected override void OnPawnHeroInitializedCore(CCitadelPlayerPawn pawn)
    {if(!Enabled)return;initialized.Add(pawn.EntityHandle);if(pawn.EntityHandle==pawnHandle)BotOwnership.MarkInitialized(pawnHandle);}
    protected override void OnGameFrameCore(bool simulating,bool firstTick,bool lastTick)
    {
        if(!Enabled||!simulating||ended)return;
        try
        {
            if(!started){if(!GameRules.IsValid||GlobalVars.CurTime<1)return;Start();if(ended)return;}
            float now=GlobalVars.CurTime;
            if(pendingFailure is{} failure){Finish(failure,false);return;}
            if(now-start>=RunLimit()){Finish("TIMEBOX_INCOMPLETE",false);return;}
            if(now>=nextGuard){Guard();nextGuard=now+1;}
            var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(pawnHandle);
            if(pawn is not{IsValid:true,IsAlive:true}){Finish("ACTOR_DEAD_OR_REMOVED",false);return;}
            if(!BotOwnership.IsInitialized(pawnHandle)||pawn.AbilityComponent==null)return;
            if(now<nextPlan)return;nextPlan=now+F("planSeconds");
            var inventory=pawn.AbilityComponent.Abilities.Where(a=>a.IsValid&&a.IsItem).ToArray();
            var lockets=inventory.Where(a=>a.AbilityName==Item).ToArray();int others=inventory.Length-lockets.Length;
            if(others!=otherItemsAtStart){Record("scope-violation",new{reason="another native item acquired/lost",inventory=inventory.Select(a=>a.AbilityName)});Finish("UNRELATED_INVENTORY_CHANGE",false);return;}
            int wallet=pawn.GetCurrency(ECurrencyType.EGold);bool inShop=pawn.Schema.m_bInItemShopZone;
            if(!farmVerified&&farmDamage>0&&wallet>startingWallet){farmVerified=true;Record("farm-verified",new{farmDamage,startingWallet,wallet,evidence="own trooper damage and actual earned wallet growth; no last-hit attribution"});}
            if(inShop&&shopMoveRequested&&!shopEntered){shopEntered=true;Record("shop-entered",new{position=Point(pawn.Position),nativeInShop=true});}
            if(purchase is{} before)
            {
                if(LocketEvidence.Purchase(before,wallet,lockets.Length,others,incomeSinceBuy,true))
                {purchased=true;purchase=null;Record("purchase-verified",new{before,afterWallet=wallet,count=lockets.Length,incomeRequests=incomeSinceBuy,item=Describe(lockets.Single()),evidence="owned item plus reconciled actual wallet"});}
                else if(now-buyAt>=F("requestTimeout"))
                {Record("purchase-unresolved",new{before,wallet,count=lockets.Length,others,incomeRequests=incomeSinceBuy});Finish("PURCHASE_REFUSED_OR_CONFOUNDED",false);return;}
            }
            if(!purchased&&purchase==null&&lockets.Length>0){Finish("UNCOMMANDED_LOCKET_ACQUISITION",false);return;}
            if(lockets.Length>1){Finish("DUPLICATE_LOCKET",false);return;}
            var item=lockets.SingleOrDefault();bool ready=item!=null&&EligibleCast(pawn,item);
            if(castPending&&item!=null)
            {
                castVerified=LocketEvidence.Cast(itemHandle,item.EntityHandle,castAt,now,cooldownBefore,item.CooldownEnd,castCharges,item.RemainingCharges,castEvent);
                if(castVerified){Record("cast-verified",new{item=Describe(item),castAt,cooldownBefore,castEvent,health=pawn.Health,evidence="exact owned item AbilityExecuted AND cooldown started"});Finish("PASS",true);return;}
                if(now-castAt>=F("requestTimeout"))
                {Record("cast-unresolved",new{castEvent,item=Describe(item),castAt,cooldownBefore});Finish(castEvent?"EXECUTED_WITHOUT_COOLDOWN_STOP":"CAST_EVENT_OR_COOLDOWN_UNPROVEN",false);return;}
            }
            farmGoal=FarmGoal(pawn);
            if(wallet>=cost&&!shopKnown){ResolveShop(pawn);if(!shopKnown){Finish("BLOCKED_PUBLIC_SHOP_NAV",false);return;}}
            float health=pawn.GetMaxHealth()>0?(float)pawn.Health/pawn.GetMaxHealth():1;
            var choice=LocketOnePolicy.Choose(new(true,wallet,cost,inShop,lockets.Length,purchased,castVerified,ready,shopKnown,shopKnown?Vector3.Distance(pawn.Position,shopGoal):0,health,lastDamage,farmVerified),F("farmWeight"),F("shopWeight"),F("buyWeight"),F("castWeight"),F("travelWeight"),F("healthWeight"),F("incomingWeight"));
            lastDamage*=.5f;
            if(lastIntent!=choice.Intent.ToString()){lastIntent=choice.Intent.ToString();Record("utility-intent",new{choice,wallet,cost,inShop,health,purchased,farmDamage,slot,bindings="normal registered buyitem; typed active-item execution flags0"});}
            if(purchase==null&&!castPending&&now>=retryAt)
            {
                if(choice.Intent==LocketIntent.Farm)Move(pawn,farmGoal);
                else if(choice.Intent==LocketIntent.GoShop)Move(pawn,shopGoal,"shop");
                else if(choice.Intent==LocketIntent.Buy)Buy(pawn,wallet,lockets.Length,others);
                else if(choice.Intent==LocketIntent.Cast&&item!=null)Cast(pawn,item,choice);
            }
            if(now>=nextSample){nextSample=now+F("sampleSeconds");float rate=now>start?(float)(wallet-startingWallet)/((now-start)/60):0;Record("sample",new{wallet,cost,startingWallet,netSoulsPerMinute=rate,etaMinutes=rate>0?(float?)MathF.Max(0,cost-wallet)/rate:null,inShop,position=Point(pawn.Position),goal=Point(choice.Intent==LocketIntent.Farm?farmGoal:shopGoal),farmDamage,inventory=inventory.Select(Describe),ready,purchased,castPending,castEvent});}
        }
        catch(Exception error){if(path.Length>0)Record("error",new{error=error.GetType().Name,error.Message});Finish("ERROR",false);}
    }
    private float RunLimit()=>float.TryParse(Environment.GetEnvironmentVariable("N5_RUN_SECONDS"),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var limit)&&float.IsFinite(limit)&&limit>=10?MathF.Min(limit,F("maximumRunSeconds")):F("maximumRunSeconds");
    private void Start()
    {
        path=Environment.GetEnvironmentVariable("N5_LOCKET1_FILE")??throw new InvalidOperationException("LOCKET-1 journal required");
        using var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("MetaBot.LocketOne")??throw new InvalidOperationException("LOCKET profile missing");
        configuration=JsonDocument.Parse(stream);team=P.GetProperty("team").GetInt32();lane=P.GetProperty("lane").GetInt32();
        if(P.GetProperty("item").GetString()!=Item||team!=2||lane!=4)throw new InvalidOperationException("Only declared one-bot Infernus mid fixture supported");
        foreach(string key in new[]{"N5_PROBE_AUTOSTART","N5_LANE_AUTOSTART","N5_LEASHING_SLICE","N5_NATIVE_BASELINE","N5_RUN6_NATIVE_AIM","N5_PROTO"})
            if(Environment.GetEnvironmentVariable(key)!="0")throw new InvalidOperationException(key+" must be0; other controller/fixture prohibited");
        if(Server.MapName!="dl_midtown"||Entities.ByClass<CCitadelPlayerPawn>().Any(e=>e.IsValid)||BotOwnership.Snapshot().Length!=0)throw new InvalidOperationException("Empty isolated sourced map required");
        var registered=Server.EnumerateConCommands().Any(c=>c.Name.Equals("buyitem",StringComparison.OrdinalIgnoreCase));
        cost=NativePrices.Authored(Item)??0;
        Record("purchase-preflight",new{registered,itemExists=ItemInfo.Exists(Item),item=Item,cost,priceSource=NativePrices.Source,nativePurchaseObserved=false,castEligibilityRecheckUnproven=true});
        if(!registered||!ItemInfo.Exists(Item)||cost<=0){Finish("BLOCKED_NORMAL_PURCHASE_ROUTE",false);return;}
        shops=Entities.ByDesignerName("trigger_item_shop").Where(e=>e.IsValid&&e.TeamNum==team).ToArray();
        if(shops.Length==0){Finish("BLOCKED_PUBLIC_SHOP_DISCOVERY",false);return;}
        if(ConVars.citadel_allow_purchasing_anywhere.Value)throw new InvalidOperationException("Purchase-anywhere must already be off");
        previousAi=Bots.AiEnabled;previousSolo=ConVar.Find("citadel_solo_bot_match")?.GetBool();settingsSaved=true;
        if(previousSolo!=false)throw new InvalidOperationException("Solo match must already be off");
        LaneGeometryCatalog.Update();StructureIdentityInventory.Prime();NativeCandidateInventory.Prime();
        var pin=ApprovedGroundMovement.Pinned(lane);var spawn=Nav.GetNearestPoint(pin,maxDistance:500,hull:0);
        if(spawn is not{} point||Vector3.Distance(point,pin)>50)throw new InvalidOperationException("Approved lane birth snap refused");
        if(!Bots.SetAiEnabled(true)||!Bots.AiEnabled)throw new InvalidOperationException("Native AI enable refused");
        var pawn=Bots.Add(Heroes.Inferno,team,point,BotDifficulty.Easy,assignLane:false)??throw new InvalidOperationException("Single bot creation failed");
        pawnHandle=pawn.EntityHandle;slot=pawn.Controller?.Slot??-1;if(slot<0||!pawn.SetBotLane((LaneColor)lane))throw new InvalidOperationException("Owned controller/lane unavailable");
        BotOwnership.Register(pawnHandle,initialized.Contains(pawnHandle));startingWallet=pawn.GetCurrency(ECurrencyType.EGold);
        otherItemsAtStart=pawn.AbilityComponent?.Abilities.Count(a=>a.IsValid&&a.IsItem)??0;
        if(otherItemsAtStart!=0)throw new InvalidOperationException("Fresh actor already owns an item; normal no-grant proof refused");
        started=true;start=GlobalVars.CurTime;Guard();
        Record("READY",new{oneBot=true,team,lane,slot,spawn=Point(point),hero="Infernus",aim="Valve native",movement="Valve MoveTo",startingWallet,cost,normalIncomeOnly=true,shopCandidates=shops.Select(s=>new{s.EntityHandle,position=Point(s.Position)}),profile=P.Clone(),scope="one hero; trooper farm only; map structures remain environmental hazards; native non-gun actions monitored, no false mask claim"});
    }
    private void Guard()
    {
        var heroes=Entities.ByClass<CCitadelPlayerPawn>().Where(e=>e.IsValid).ToArray();
        if(heroes.Length!=1||heroes[0].EntityHandle!=pawnHandle||heroes[0].TeamNum!=team||!Bots.AiEnabled||ConVar.Find("citadel_solo_bot_match")?.GetBool()!=false||ConVars.citadel_allow_purchasing_anywhere.Value)
            throw new InvalidOperationException("Single owned hero / no enemy heroes / native AI guard failed");
    }
    private Vector3 FarmGoal(CCitadelPlayerPawn pawn)
    {
        var frame=PolicyPerception.Capture(pawn,NativeCandidateInventory.For(NativeCandidateInventory.Trooper).Where(e=>e.IsValid&&e.TeamNum==team),"locket1-friendly-wave");
        var geometry=LaneGeometryCatalog.Current[lane];var troops=WaveFrontDefinition.Grounded(LanePositioning.Troops(frame),ApprovedGroundMovement.ClassifierReference).Where(t=>t.Team==team&&t.Lane==lane).ToArray();
        if(troops.Length==0)return ApprovedGroundMovement.Pinned(lane);
        var front=troops.MaxBy(t=>geometry.ProjectXY(t.Position,team).Progress);if(front is null)return ApprovedGroundMovement.Pinned(lane);float progress=geometry.ProjectXY(front.Position,team).Progress-F("waveStandoff");
        if(ApprovedGroundMovement.ClassifierReference.Guardian(lane,3) is{} guardian)progress=MathF.Min(progress,geometry.ProjectXY(guardian,team).Progress-F("guardianStandoff"));
        var goal=geometry.AtProgress(Math.Clamp(progress,0,geometry.Length),team);goal.Z=front.Position.Z;return goal;
    }
    private void ResolveShop(CCitadelPlayerPawn pawn)
    {
        foreach(var shop in shops.Where(e=>e.IsValid).OrderBy(e=>Vector3.DistanceSquared(pawn.Position,e.Position)))
        {
            var candidate=shop.Position;if(shop.Collision is{IsValid:true} bounds)candidate+=(bounds.Mins+bounds.Maxs)*.5f;
            var snap=Nav.GetNearestPoint(candidate,maxDistance:300,hull:0);if(snap is not{} point)continue;
            shopGoal=point;shopKnown=true;Record("shop-goal",new{shop.EntityHandle,origin=Point(shop.Position),snappedCandidate=Point(point),authority="public map volume; native in-shop readback required; arrival not yet proved"});return;
        }
        Record("shop-unavailable",new{reason="no native snap for public shop candidates"});
    }
    private void Move(CCitadelPlayerPawn pawn,Vector3 goal,string purpose="farm")
    {
        var brain=pawn.BotBrain;if(brain is not{IsValid:true})return;
        var reason=movement.Update(1,brain.EntityHandle,pawn.Position,goal,GlobalVars.CurTime);
        if(reason==MoveOrderReason.None)return;
        var result=ValveAimResearchAdapter.RequestValveMove(pawn,goal,run:true,tolerance:F("moveTolerance"));
        if(purpose=="shop"&&result.StartsWith("REQUESTED",StringComparison.Ordinal))shopMoveRequested=true;
        Record("move-request",new{reason,purpose,goal=Point(goal),result,scope="request, not arrival; native view/axes/buttons untouched"});
    }
    private void Buy(CCitadelPlayerPawn pawn,int wallet,int count,int others)
    {
        if(!farmVerified||!shopEntered){Finish("FARM_OR_SHOP_WALK_UNPROVEN",false);return;}
        if(!pawn.IsAlive||!pawn.Schema.m_bInItemShopZone||count!=0||wallet<cost||pawn.Controller==null)return;
        if(++buyAttempts>P.GetProperty("maximumAttempts").GetInt32()){Finish("BUY_ATTEMPTS_EXHAUSTED",false);return;}
        purchase=new(wallet,count,others,cost);incomeSinceBuy=0;buyAt=GlobalVars.CurTime;retryAt=buyAt+F("retrySeconds");
        Record("buy-request",new{intent="Buy Restorative Locket",purchase,buyAt,slot,normalCommand="buyitem "+Item});
        bool dispatched=Server.ExecuteCommandAsPlayer(slot,"buyitem "+Item);
        Record("buy-dispatch",new{dispatched,success=false});if(!dispatched){purchase=null;Finish("NORMAL_PURCHASE_DISPATCH_REFUSED",false);}
    }
    private static bool EligibleCast(CCitadelPlayerPawn pawn,CCitadelBaseAbility item)
    {
        if(!pawn.IsAlive||!item.IsValid||item.AbilityName!=Item||!item.IsUnlocked||item.IsChanneling||!float.IsFinite(item.CooldownEnd)||item.CooldownEnd>GlobalVars.CurTime||
            item.AbilitySlot is <EAbilitySlot.ActiveItem1 or >EAbilitySlot.ActiveItem4||pawn.AbilityComponent?.GetAbilityBySlot(item.AbilitySlot)?.EntityHandle!=item.EntityHandle)return false;
        var state=pawn.ModifierProp;if(state==null||state.HasModifierState(EModifierState.Stunned)||state.HasModifierState(EModifierState.Silenced)||state.HasModifierState(EModifierState.CommandRestricted)||state.HasModifierState(EModifierState.ItemsDisabled))return false;
        return item.MaxCharges==0||item.RemainingCharges>0;
    }
    private void Cast(CCitadelPlayerPawn pawn,CCitadelBaseAbility item,LocketChoice choice)
    {
        if(!purchased||!EligibleCast(pawn,item))return;
        if(++castAttempts>P.GetProperty("maximumAttempts").GetInt32()){Finish("CAST_ATTEMPTS_EXHAUSTED",false);return;}
        castAt=GlobalVars.CurTime;itemHandle=item.EntityHandle;cooldownBefore=item.CooldownEnd;castCharges=item.RemainingCharges;castPending=true;castEvent=false;
        Record("cast-request",new{choice,item=Describe(item),castAt,eligibility=true,flags=0,health=pawn.Health,nativeEligibilityRecheckUnknown=true});
        int result=pawn.AbilityComponent!.ExecuteAbilityBySlot(item.AbilitySlot,false,0);
        Record("cast-dispatch",new{result,success=false});if(result<0){castPending=false;retryAt=castAt+F("retrySeconds");}
    }
    protected override HookResult OnModifyCurrencyCore(ModifyCurrencyEvent e)
    {
        if(Enabled&&started&&!ended&&e.Pawn.EntityHandle==pawnHandle&&e.CurrencyType==ECurrencyType.EGold)
        {if(purchase!=null&&e.Amount>0)incomeSinceBuy+=e.Amount;Record("currency-request-observed",new{e.Amount,e.Source,e.Silent,e.ForceGain,e.SpendOnly,scope="read-only requested amount; actual wallet must corroborate"});}
        return HookResult.Continue;
    }
    protected override void OnModifierEventCore(ModifierEvent e)
    {
        if(!Enabled||!started||ended)return;
        if(e.EventData==0)return;
        if(e.Event==EModifierEvent.AbilityExecuted&&e.Ability is{} payload&&payload.Caster?.EntityHandle==pawnHandle)
        {
            var typed=payload.Ability;
            // Public SDK-declared ability payload: caster handle0, ability handle4, target handle8.
            // Resolve only during this callback; exact full-handle join to owned wrappers avoids the SDK class-name gate.
            var untyped=e.ReadEntity(4);
            var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(pawnHandle);
            var owned=untyped is{IsValid:true}?pawn?.AbilityComponent?.Abilities.FirstOrDefault(a=>a.IsValid&&a.EntityHandle==untyped.EntityHandle):null;
            Record("ability-executed",new{typedAbility=typed?.EntityHandle,untypedAbility=untyped?.EntityHandle,nativeClass=untyped?.Classname,ownedAbility=owned?.EntityHandle,name=owned?.AbilityName,identityResolved=owned!=null,castPending,identitySource="SDK public ReadEntity(4), exact full-handle owned inventory join; payload caster"});
            if(castPending&&owned?.EntityHandle==itemHandle&&owned.AbilityName==Item)castEvent=true;
        }
        if(e.Damage is{} d&&d.HealthLost>0)
        {
            if(d.Victim?.EntityHandle==pawnHandle){lastDamage+=(float)d.HealthLost/Math.Max(1,d.Victim.GetMaxHealth());Record("incoming-damage",new{d.HealthLost,attacker=d.Attacker?.EntityHandle});}
            if(d.Attacker?.EntityHandle==pawnHandle)
            {
                if(d.Victim is CNPC_Trooper){farmDamage+=d.HealthLost;Record("farm-damage",new{d.HealthLost,target=d.Victim.EntityHandle,witness="own applied damage; not a native last-hit claim"});}
                else{Record("scope-violation",new{target=d.Victim?.DesignerName,reason="native attacked non-trooper"});pendingFailure="NON_TROOPER_COMBAT";}
            }
        }
    }
    private static object Point(Vector3 p)=>new{p.X,p.Y,p.Z};
    private static object Describe(CCitadelBaseAbility item)=>new{item.EntityHandle,item.AbilityName,slot=(int)item.AbilitySlot,item.IsUnlocked,item.CooldownStart,item.CooldownEnd,item.MaxCharges,item.RemainingCharges,healingStacks=item.Schema is Schema.CItem_RestorativeLocket l?(int?)l.m_nNumStacks:null};
    private void Finish(string result,bool passed)
    {
        if(ended)return;ended=true;
        if(path.Length>0)Record("final",new{result,passed,farmDamage,farmVerified,shopMoveRequested,shopEntered,purchased,castVerified,buyAttempts,castAttempts,normalPurchaseGate=cost>0,noCurrencyOrItemWrites=true});
        try{Restore();}catch(Exception error){Record("restore-failed",new{error.Message});}
        finally{if(pawnHandle!=0)BotOwnership.Remove(pawnHandle);PluginFrameCosts.EndWindow();EvidenceJournalWorker.DrainForQuit();Server.ExecuteCommand("quit");}
    }
    private void Restore()
    {
        if(!settingsSaved||!GameRules.IsValid)return;
        Bots.SetAiEnabled(previousAi);if(previousSolo is{} solo&&ConVar.Find("citadel_solo_bot_match") is{} c&&c.GetBool()!=solo)c.SetBool(solo);
        bool? observedSolo=ConVar.Find("citadel_solo_bot_match")?.GetBool();bool restored=Bots.AiEnabled==previousAi&&observedSolo==previousSolo;
        Record(restored?"restored":"restore-failed",new{restored,aiByte=Bots.AiEnabled,previousAi,solo=observedSolo,previousSolo});settingsSaved=false;
    }
    protected override void OnUnloadCore(){if(Enabled)Restore();configuration?.Dispose();}
}
