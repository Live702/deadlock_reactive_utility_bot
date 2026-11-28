using System.Numerics;
using System.Diagnostics;
using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;

// Opt-in ordinary-input controller. Requests, pre-damage hooks and kills are distinct evidence.
public sealed class CombatController : N5PluginBase
{
    public override string Name=>"CombatController";
    private sealed class Intent(string kind)
    {
        public string Kind=kind;
        public bool LaneManaged;
        public uint? Target;
        public NavPathFollower? Route;
        public Vector3 RouteGoal;
        public float RepathAt,LogAt;
        public int? LastHealth;
        public MeleePulse Melee=new();
        public ulong Held;
        public string? LastAttackState;
        public CombatCommandOwnership Ownership=new();
    }
    private static readonly Dictionary<uint,Intent> Actors=new();
    private static float _next,_nextCost;
    private static readonly List<double> PassCosts=new();
    internal static void Log(string kind,object value)=>EvidenceJournalWorker.EnqueueDiagnostic("N5_COMBAT",new{time=GlobalVars.CurTime,kind,positioningPolicy="mechanics probe by default; LaneManaged requests carry N5_LANING front/structure gate for the same actor and command",value});
    internal static void Remove(uint actor){Actors.Remove(actor);CombatAbilities.Remove(actor);}
    internal static void Clear(){Actors.Clear();CombatAbilities.Clear();}
    [Command("meta_combat",Description="Opt in owned actor to ordinary-input combat: EnemyHero/Trooper/NeutralUnit/Breakable/HeavyBox/RunePickup or off")]
    public void Configure(Caller caller,uint actor,string kind)
    {
        using var callbackCost=PluginFrameCosts.Measure(Name,"Configure");
        if(caller.Player!=null) throw new CommandException("Dedicated server console only.");
        if(!BotOwnership.IsInitialized(actor)) throw new CommandException("Owned initialized bot required.");
        if(kind=="off") {if(Actors.TryGetValue(actor,out var current)) current.Kind="off";return;}
        if(!Enum.TryParse<TargetKind>(kind,out var parsed) || parsed==TargetKind.Unknown) throw new CommandException("Unknown target class.");
        ulong held=Actors.GetValueOrDefault(actor)?.Held??0;
        Actors[actor]=new(parsed.ToString()){Held=held};CombatAbilities.Remove(actor);
        Log("configured",new{actor,targetClass=parsed.ToString(),authority="developer probe selection; not aggression score",NativeTargetFacts.Source,
            NativeTargetFacts.PunchSource,MeleePulse.LightHoldSeconds,MeleePulse.HeavyHoldSeconds,MeleePulse.RecoverySeconds,
            candidateRange=2500,repathSeconds=1,meleeDistance=100,gunDistance=600,limits="developer defaults; no combat safety or kill proof"});
    }
    protected override void OnStartupServerCore(){Clear();_next=0;_nextCost=0;PassCosts.Clear();}
    protected override void OnEntityDeletedCore(EntityDeletedEvent e)
    {
        Remove(e.Entity.EntityHandle);
        foreach(var state in Actors.Values.Where(s=>s.Target==e.Entity.EntityHandle))
        {state.Target=null;state.Route=null;state.Melee.Reset();}
    }
    protected override void OnGameFrameCore(bool simulating,bool firstTick,bool lastTick)
    {
        if(!simulating || !GlobalVars.IsValid || Actors.Count==0 || GlobalVars.CurTime<_next) return;
        _next=GlobalVars.CurTime+.2f;
        var passCost=Stopwatch.StartNew();
        foreach(var actor in Actors.Keys.ToArray())
        {
            try
            {
                if(!BotOwnership.IsInitialized(actor)){Remove(actor);continue;}
                var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(actor);
                if(pawn==null || !pawn.IsValid){Remove(actor);continue;}
                var state=Actors[actor];
                if(state.Kind=="off" || state.LaneManaged) continue;
                if(Bots.AiEnabled || !pawn.IsAlive){state.Target=null;state.Route=null;continue;}
                var candidates=Candidates(state.Kind).Where(e=>e.IsValid && e.EntityHandle!=actor &&
                    Vector3.DistanceSquared(e.Position,pawn.Position)<=2500*2500 &&
                    NativeTargetFacts.Classify(e,pawn.TeamNum).ToString()==state.Kind).ToArray();
                var policy=PolicyPerception.Capture(pawn,candidates,"combat-select");
                var target=TargetCombat.Nearest(policy,state.Kind,2500);
                if(state.Target!=target?.Handle)
                {
                    Log("locate",new{actor,previous=state.Target,target=target?.Handle,targetClass=state.Kind,source=policy.Boundary,
                        sensingStatus=policy.Sensing.ToString(),camp=target==null?null:NativeCampFacts.Observe(CBaseEntity.FromHandle(target.Handle)!),aiEnabled=Bots.AiEnabled});
                    state.Target=target?.Handle;state.Route=null;state.LastHealth=null;state.Melee.Reset();state.RepathAt=0;
                }
                if(target==null) continue;
                if(GlobalVars.CurTime>=state.RepathAt)
                {
                    state.RepathAt=GlobalVars.CurTime+1;
                    var start=Nav.GetNearestPoint(policy.Self.Position);var end=Nav.GetNearestPoint(target.Position);
                    var path=start==null || end==null?null:GlobalNav.FindPath(start.Value,end.Value,hull:0,allowPartial:false);
                    state.Route=path!=null && Vector3.Distance(path.End,end!.Value)<=40?new(path,arriveRadius:25):null;
                    state.RouteGoal=target.Position;
                    Log("path",new{actor,target=target.Handle,complete=state.Route!=null,length=path?.Length,
                        targetClass=target.Kind,authority="fresh admitted target; complete native route required"});
                }
            }
            catch(Exception ex){Actors[actor].Target=null;Actors[actor].Route=null;Log("actor-error",new{actor,error=ex.GetType().Name,ex.Message});}
        }
        PassCosts.Add(passCost.Elapsed.TotalMilliseconds);
        if(GlobalVars.CurTime>=_nextCost)
        {
            _nextCost=GlobalVars.CurTime+1;
            Log("observation-pass-cost",new{distribution=CostStatistics.Summarize(PassCosts),actors=Actors.Count,
                scan="native class/designer-name query per requested kind; includes admission, routing and logs"});
            PassCosts.Clear();
        }
    }

    private static IEnumerable<CBaseEntity> Candidates(string kind)=>kind switch {
        "EnemyHero"=>Entities.ByClass<CCitadelPlayerPawn>(),
        "Trooper"=>Entities.ByClass<CNPC_Trooper>(),
        "NeutralUnit"=>GameEntities.OfType<Schema.CNPC_TrooperNeutral>().Select(n=>n.Entity).OfType<CBaseEntity>(),
        "Breakable" or "HeavyBox"=>Entities.ByDesignerName("citadel_breakable_prop")
            .Concat(Entities.ByDesignerName("citadel_breakable_prop_hideout"))
            .Concat(Entities.ByDesignerName("citadel_breakable_prop_punchable_troll")),
        "RunePickup"=>Entities.ByDesignerName("citadel_pickup_modifier"),
        _=>[]};
    internal static void OfferLaneTarget(uint actor,uint? target,string kind="Trooper")
    {
        if(!Actors.TryGetValue(actor,out var state) || !state.LaneManaged) Actors[actor]=state=new(kind){LaneManaged=true,Held=state?.Held??0};
        if(state.Target!=target){state.Target=target;state.Melee.Reset();state.LastAttackState=null;}
        state.Kind=kind;state.Route=null;
    }
    internal static void DisableLane(uint actor)
    {if(Actors.TryGetValue(actor,out var state) && state.LaneManaged){state.Target=null;state.Route=null;state.Kind="off";}}
    internal static void ReleaseLane(CCitadelPlayerPawn pawn,CCitadelUserCmdPB command)
    {
        if(!Actors.TryGetValue(pawn.EntityHandle,out var state) || !state.LaneManaged) return;
        var buttons=(command.Base??=new CBaseUserCmdPB()).ButtonsPb??=new CInButtonStatePB();
        buttons.Buttonstate1&=~state.Held;buttons.Buttonstate2|=state.Held;buttons.Buttonstate3&=~state.Held;
        state.Held=0;state.Target=null;state.Melee.Reset();CombatAbilities.Remove(pawn.EntityHandle);
    }
    // Called before movement probes and soul inputs, giving one owner of the command at a time.
    internal static bool Apply(CCitadelPlayerPawn pawn,CCitadelUserCmdPB command,bool preserveMovement=false,Func<PolicyFrame,ObservedEntity,bool>? gate=null)
    {
        if(!BotOwnership.IsInitialized(pawn.EntityHandle) || !Actors.TryGetValue(pawn.EntityHandle,out var state)) return false;
        var cmd=command.Base??=new CBaseUserCmdPB();var buttons=cmd.ButtonsPb??=new CInButtonStatePB();
        const ulong directions=(ulong)(InputButton.Forward|InputButton.Back|InputButton.MoveLeft|InputButton.MoveRight);
        const ulong attacks=(ulong)(InputButton.Attack|InputButton.Weapon1|InputButton.Duck|InputButton.DuckToggle|InputButton.Speed);
        var ownership=state.Ownership.Evaluate(Bots.AiEnabled);
        if(!ownership.Controls)
        {
            if(ownership.ReleaseHeld)
            {
                buttons.Buttonstate1&=~state.Held;buttons.Buttonstate2|=state.Held;buttons.Buttonstate3&=~state.Held;
                state.Held=0;state.Melee.Reset();CombatAbilities.Remove(pawn.EntityHandle);
            }
            if(ownership.LogYield) Log("controller-yields",new{actor=pawn.EntityHandle,reason="AI on; controller yields"});
            if(state.Kind=="off") Remove(pawn.EntityHandle);
            return false;
        }
        ulong previous=state.Held;ulong desired=0;
        string reason="no current admission";
        if(state.Kind!="off" && !Bots.AiEnabled && state.Target is {} handle && CBaseEntity.FromHandle(handle) is {IsValid:true} target)
        {
            var policy=PolicyPerception.Capture(pawn,[target],"combat-command",true);
            var admitted=policy.AdmittedEntities.SingleOrDefault(e=>e.Handle==handle && e.Kind==state.Kind);
            if(admitted is {Alive:true,SelfLineOfFire:true} && PolicyPerception.Use(policy,"combat-command",admitted.Handle) && (gate==null || gate(policy,admitted)))
            {
                float distance=Vector3.Distance(policy.Self.Position,admitted.Position);
                var attack=admitted.NativeAttack??AttackKind.None;
                bool permitted=Enum.TryParse<TargetKind>(admitted.Kind,out var kind) && TargetCombat.Allows(kind,attack);
                bool melee=attack is AttackKind.LightMelee or AttackKind.HeavyMelee;
                float stop=melee?100:600;
                var next=state.Route?.Update(policy.Self.Position);
                if(!preserveMovement) Bots.SetMoveInput(command,pawn,CombatReach.CanMove(true,state.Route!=null) && distance>stop?next??admitted.Position:policy.Self.Position,lookAt:admitted.Position);
                var aim=Aim.At(pawn.EyePosition,admitted.Position,cmd.Viewangles?.Y??0,cmd.Forwardmove,cmd.Leftmove);
                cmd.Viewangles=new CMsgQAngle{X=aim.Pitch,Y=aim.Yaw};cmd.Forwardmove=aim.Forward;cmd.Leftmove=aim.Left;
                ulong direction=(MathF.Abs(aim.Forward)>.01f?(ulong)(aim.Forward>0?InputButton.Forward:InputButton.Back):0)|
                    (MathF.Abs(aim.Left)>.01f?(ulong)(aim.Left>0?InputButton.MoveLeft:InputButton.MoveRight):0);
                buttons.Buttonstate1=(buttons.Buttonstate1&~directions)|direction;
                buttons.Buttonstate2=(buttons.Buttonstate2&~directions)|direction;
                if(CombatReach.CanAttack(true,admitted.Alive==true,permitted,distance,stop) && melee && NativeTargetFacts.NativePunchBindingKnown(pawn))
                {
                    bool heavy=attack==AttackKind.HeavyMelee;
                    if(state.Melee.Held(GlobalVars.CurTime,heavy)) desired|=(ulong)InputButton.Weapon1;
                }
                else if(CombatReach.CanAttack(true,admitted.Alive==true,permitted,distance,stop) && !melee && pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.WeaponPrimary)?.Schema is Schema.CCitadel_Ability_PrimaryWeapon weapon)
                {
                    if(weapon.m_iClip>0 && !weapon.m_bInReload) desired|=(ulong)InputButton.Attack;
                    else if(!weapon.m_bInReload) desired|=(ulong)InputButton.Reload;
                }
                if(permitted && !melee) desired|=CombatAbilities.Input(pawn,admitted,distance);
                reason=preserveMovement?"lane-controller movement preserved while aiming":distance>stop?(state.Route!=null?"path and aim":"route unavailable; stationary out of range"):"stationary fire, developer default";
                var meleeView=NativeTargetFacts.Melee(pawn)?.Schema as Schema.CCitadel_Ability_HoldMelee;
                string attackState=$"{handle}:{admitted.Kind}:{attack}:{desired}:{meleeView?.m_eCurrentAttackType}:{meleeView?.m_bAttackStartedWhileSliding}";
                if(state.LastAttackState!=attackState)
                {
                    state.LastAttackState=attackState;
                    Log("attack-state-change",new{actor=pawn.EntityHandle,target=handle,targetClass=admitted.Kind,
                        requestedAttack=attack.ToString(),laneManaged=state.LaneManaged,input=desired,observedMeleeType=meleeView?.m_eCurrentAttackType.ToString(),
                        sliding=meleeView?.m_bAttackStartedWhileSliding,evidence="input and native melee state transition; timings remain unproven"});
                }
                if(GlobalVars.CurTime>=state.LogAt)
                {
                    state.LogAt=GlobalVars.CurTime+1;
                    Log("aim-move-input",new{actor=pawn.EntityHandle,target=handle,targetClass=admitted.Kind,distance,
                        forward=cmd.Forwardmove,left=cmd.Leftmove,input=desired,requestedAttack=attack.ToString(),permitted,reason,
                        observedMeleeType=meleeView?.m_eCurrentAttackType.ToString(),sliding=meleeView?.m_bAttackStartedWhileSliding,
                        breakableMeleeHits=(target.Schema as Schema.CCitadel_BreakableProp)?.m_nMeleeHitsTaken,
                        breakableBreaker=(target.Schema as Schema.CCitadel_BreakableProp)?.m_hBreaker?.Entity?.EntityHandle,
                        healthObserved=target.Health,healthDelta=state.LastHealth is {} h?target.Health-h:(int?)null,
                        evidence="requests and diagnostic health delta; not hit attribution or kill proof",aiEnabled=Bots.AiEnabled});
                    state.LastHealth=target.Health;
                }
            }
        }
        if(reason=="no current admission")
        {if(!preserveMovement) Bots.SetMoveInput(command,pawn,pawn.Position);state.Melee.Reset();}
        const ulong managed=attacks|(ulong)(InputButton.Reload|InputButton.AllAbilities);
        buttons.Buttonstate1=(buttons.Buttonstate1&~managed)|desired;
        buttons.Buttonstate2=(buttons.Buttonstate2&~managed)|(previous^desired);
        buttons.Buttonstate3&=~managed;
        state.Held=desired;
        if(state.Kind=="off") {Actors.Remove(pawn.EntityHandle);return true;}
        return true;
    }
    // N5_COMBAT observe receipt (n2 allowed 14:5x): the receipts (never the control or the B-aim parity hook) also cover
    // the UNOWNED observe-fixture seats, so a Valve-reference run has Valve's own damage, kills and ability events. Read-only.
    static bool Receipted(uint h)=>BotOwnership.Contains(h)||ObserveFixture.Lanes.ContainsKey(h);
    protected override HookResult OnTakeDamageCore(TakeDamageEvent e)
    {
        if(ObserveFixture.Lanes.ContainsKey(e.Entity.EntityHandle))
            Log("native-damage-taken",new{actor=e.Entity.EntityHandle,observeSeat=true,attacker=e.Info.Attacker?.EntityHandle,
                attackerClass=e.Info.Attacker is{} at?NativeTargetFacts.Classify(at,e.Entity.TeamNum).ToString():"unknown",
                amount=e.Info.Damage,ability=e.Info.Ability?.DesignerName,damageType=e.Info.CitadelDamageType.ToString(),healthBefore=e.Entity.Health,
                evidence="native pre-damage hook on an observe seat (victim); observe-only"});
        uint? actor=e.Info.Attacker?.EntityHandle;
        if(actor is {} owned && BotOwnership.Contains(owned)) LeashingNativeController.BAimObserveDamage(e); // N5_B_AIM_PARITY hits
        if(actor is {} a && Receipted(a)) Log("native-damage-hook",new{actor=a,observeSeat=ObserveFixture.Lanes.ContainsKey(a),target=e.Entity.EntityHandle,
            targetClass=NativeTargetFacts.Classify(e.Entity,e.Info.Attacker!.TeamNum).ToString(),amount=e.Info.Damage,
            ability=e.Info.Ability?.DesignerName,damageType=e.Info.CitadelDamageType.ToString(),healthBefore=e.Entity.Health,
            evidence="native pre-damage hook; applied damage/kill requires subsequent native state/event"});
        return HookResult.Continue;
    }
    protected override void OnModifierEventCore(ModifierEvent e)
    {
        if(e.EventData==0) return;
        try
        {
            if(e.Event==EModifierEvent.DamageTaken && e.Damage is {} damage && damage.Attacker is {} attacker && Receipted(attacker.EntityHandle))
                Log("native-applied-damage",new{actor=attacker.EntityHandle,observeSeat=ObserveFixture.Lanes.ContainsKey(attacker.EntityHandle),target=damage.Victim?.EntityHandle,
                    targetClass=damage.Victim is {} victim?NativeTargetFacts.Classify(victim,attacker.TeamNum).ToString():"unknown",
                    damage.HealthBefore,damage.HealthLost,damage.DamageDealt,damage.PreModifiedDamage,
                    source="native DamageTaken modifier result; event delivery remains runtime-unverified"});
            if(e.Event is EModifierEvent.AbilityCastStarted or EModifierEvent.AbilityExecuted && e.Ability is {} cast && cast.Caster is {} caster && Receipted(caster.EntityHandle))
                Log("native-ability-event",new{actor=caster.EntityHandle,observeSeat=ObserveFixture.Lanes.ContainsKey(caster.EntityHandle),eventName=e.Event.ToString(),ability=cast.Ability?.AbilityName,
                    target=cast.Target?.EntityHandle,targetClass=cast.Target is {} victim?NativeTargetFacts.Classify(victim,caster.TeamNum).ToString():"unknown-no-native-target",
                    intendedTarget=Actors.GetValueOrDefault(caster.EntityHandle)?.Target,
                    intendedClass=Actors.GetValueOrDefault(caster.EntityHandle)?.Kind,
                    attribution="native target and intended target kept separate; untargeted cast does not prove a hit"});
        }
        catch(Exception ex){Log("modifier-observation-error",new{error=ex.GetType().Name,ex.Message});}
    }
    [EntityOutputHook("*","OnCampCleared",HookMode.Post)]
    public void CampCleared(EntityOutputEvent e)
    {
        using var callbackCost=PluginFrameCosts.Measure(Name,"CampCleared");
        Log("native-camp-cleared-output",new{campHandle=e.Caller?.EntityHandle,
            camp=(e.Caller?.Schema as Schema.CInfoTrooperNeutralCamp)?.m_iszCampName,
            activator=e.Activator?.EntityHandle,activatorOwned=e.Activator is {} actor && BotOwnership.Contains(actor.EntityHandle),
            source="native OnCampCleared output; absent activator attribution is unknown, never inferred from disappearance"});
    }
    [EntityOutputHook("*","OnBreak",HookMode.Post)]
    public void BreakOutput(EntityOutputEvent e)
    {
        using var callbackCost=PluginFrameCosts.Measure(Name,"BreakOutput");
        if(e.Caller?.Schema is not Schema.CCitadel_BreakableProp box) return;
        Log("native-break-output",new{target=e.Caller.EntityHandle,breaker=box.m_hBreaker?.Entity?.EntityHandle,
            heavyOnly=box.VData?.m_bHeavyMeleeOnly,hits=box.m_nMeleeHitsTaken,
            source="native OnBreak output and breaker handle; actual attack type checked separately"});
    }
    [GameEventHandler("entity_killed")]
    public HookResult Killed(GameEvent e)
    {
        using var callbackCost=PluginFrameCosts.Measure(Name,"Killed");
        int victimIndex=e.GetInt("entindex_killed",-1),attackerIndex=e.GetInt("entindex_attacker",-1);
        var attacker=attackerIndex>=0?CBaseEntity.FromIndex(attackerIndex):null;var victim=victimIndex>=0?CBaseEntity.FromIndex(victimIndex):null;
        if(attacker!=null && Receipted(attacker.EntityHandle)) Log("native-kill-event",new{actor=attacker.EntityHandle,observeSeat=ObserveFixture.Lanes.ContainsKey(attacker.EntityHandle),
            victimIndex,target=victim?.EntityHandle,targetClass=victim==null?"unknown-deleted":NativeTargetFacts.Classify(victim,attacker.TeamNum).ToString(),
            evidence="native event; no scripted death; camp completion unknown until all camp members are attributed"});
        return HookResult.Continue;
    }
}
