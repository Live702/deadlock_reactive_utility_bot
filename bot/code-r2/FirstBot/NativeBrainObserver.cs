using DeadworksManaged.Api;
using DeadworksManaged.Game;
using Bot.Utility;
using Bot.Utility.ValveReplica;
using MetaBot;

// N5_NATIVE_BRAIN_OBSERVE (default OFF; n2 12:58, field names per n2 13:17 option (a)). OBSERVE ONLY: per owned bot, each
// frame, it READS Valve's own brain (current schedule name, current task index and status, the CAI enemy handle) and the
// bot's own position / HP / team / lane, and writes a diagnostic row. It attaches nothing, hooks nothing, writes no
// field and issues no command: no MoveTo, no movement or usercmd input, no target set, no DIRECTION_COMMAND. Runs in
// any mode; the true-Valve reference is snapshot mode (leash off). Rows coalesce: immediate on change, else ~1 Hz.
// With N5_VALVE_REPLICA=1 the row also carries the replica SHADOW (ValveShadow). At Valve's re-selection instants only
// (reselect=true): replicaSchedule (strict, fail-closed),
// replicaScheduleAssumed (declared assumptions), replicaRule / replicaRuleAssumed, replicaUnknown. Every row: replicaScheduleThink /
// replicaScheduleAssumedThink (information only), replicaEnemy. Log only.
public sealed class NativeBrainObserver : N5PluginBase
{
    public override string Name => "NativeBrainObserver";
    internal static readonly bool Enabled=Environment.GetEnvironmentVariable("N5_NATIVE_BRAIN_OBSERVE")=="1";
    private readonly NativeBrainObserveSampler _sampler=new();
    // n4 (n8 14:40 checklist 12/32/41): trooper facts for the replica's inputs, read ONCE per tick through the existing
    // accessors WorldSnapshot already uses (NativeCandidateInventory + CNPC_Trooper TeamNum/Lane/Position/Health/IsDormant).
    // No new raw-offset read (n2 14:42). SeenByTeam stays null: the observe seats have no perception.
    // n4 (n8 points 17/25; n2/n1 14:5x: NO raw GameRules read): home and base = our own Patron, a SUBSTITUTE read through
    // the existing Patron inventory accessor (ValveHomeSubstitute). Valve's true points (GameRules +0x16b8/+0x16c4, +0x100)
    // are not read.
    private System.Numerics.Vector3? OwnPatron(int team)
    {
        foreach(var identity in NativeCandidateInventory.For(NativeCandidateInventory.Patron))
        {var e=CBaseEntity.FromHandle(identity.EntityHandle);if(e is{IsValid:true}&&e.TeamNum==team)return e.Position;}
        return null;
    }
    // Home (n8 spec 13): the centroid of our team's info_team_spawn entities, via the existing designer-name accessor.
    private readonly Dictionary<int,System.Numerics.Vector3?> _home=new();
    private System.Numerics.Vector3? Home(int team)
    {
        if(_home.TryGetValue(team,out var h)&&h is not null)return h;
        var spawns=Entities.ByDesignerName("info_team_spawn").Where(e=>e is{IsValid:true}&&e.TeamNum==team).Select(e=>e.Position).ToList();
        return _home[team]=Bot.Utility.ValveReplica.ValveHomeSubstitute.Centroid(spawns);
    }
    private float? HomeDistance2D(CCitadelPlayerPawn pawn)=>Bot.Utility.ValveReplica.ValveHomeSubstitute.DistanceToHome2D(pawn.Position,Home(pawn.TeamNum));
    private int _troopersTick=-1;private IReadOnlyList<Bot.Utility.ValveReplica.ValveUnitFact> _troopers=[];
    // LIVE HOSTING (tip14, n2 15:41 / 16:29): the live shadow is fed through the SAME ValveHostedThink + ValveReplayHost as the
    // offline replay. Live sources are the replay's own sources at the source: lane nodes = the selected lane geometry
    // (LaneGeometryCatalog, the same lane-selected data), ordered from team 2; structures = WorldSnapshot's categories and
    // role classifier (NativeTargetFacts), cached at 1 Hz; heroes = the observed bots with the controller lane, as the
    // replay frames; troopers = the live non-dormant census; per-bot RNG seeded by the handle, as the replay.
    static readonly int[] HostStructureCategories=[NativeCandidateInventory.Guardian,NativeCandidateInventory.Walker,NativeCandidateInventory.Barrack,NativeCandidateInventory.Patron,NativeCandidateInventory.Building];
    private Bot.Utility.ValveReplica.ValveReplayHost? _host;
    private readonly Dictionary<uint,Bot.Utility.ValveReplica.ValveRandom> _hostRng=new();
    private List<Bot.Utility.ValveReplica.ValveReplayStructure> _hostStructures=new();private float _hostStructuresAt=-1;
    private List<Bot.Utility.ValveReplica.ValveReplayHero> _hostHeroes=new();private int _hostHeroesTick=-1;
    private Bot.Utility.ValveReplica.ValveReplayHost? Host()
    {
        if(_host is not null)return _host;
        LaneGeometryCatalog.Update();
        var g=LaneGeometryCatalog.Current;
        if(!new[]{1,4,6}.All(g.ContainsKey))return null;
        return _host=new(Bot.Utility.ValveReplica.ValveHostedThink.Lanes(g.Select(kv=>(kv.Key,(IEnumerable<System.Numerics.Vector3>)kv.Value.FromStartTo(kv.Value.Length,2)))));
    }
    private IReadOnlyList<Bot.Utility.ValveReplica.ValveReplayStructure> HostStructures()
    {
        if(_hostStructuresAt>=0&&GlobalVars.CurTime-_hostStructuresAt<1f)return _hostStructures;
        var list=new List<Bot.Utility.ValveReplica.ValveReplayStructure>();
        foreach(int category in HostStructureCategories)
        foreach(var entity in category==NativeCandidateInventory.Guardian
            ?NativeCandidateInventory.For(category).Concat(NativeCandidateInventory.For(NativeCandidateInventory.Trooper).Where(e=>e.Schema is Schema.CNPC_TrooperBoss)).DistinctBy(e=>e.EntityHandle)
            :NativeCandidateInventory.For(category))
        {
            if(!entity.IsValid||entity.TeamNum is not(2 or 3))continue;
            var role=NativeTargetFacts.Observe(entity,2).StructureRole;if(role is null)continue;
            list.Add(new(entity.TeamNum,role,entity.IsAlive,entity.Position));
        }
        _hostStructuresAt=GlobalVars.CurTime;return _hostStructures=list;
    }
    private IReadOnlyList<Bot.Utility.ValveReplica.ValveReplayHero> HostHeroes(int tick)
    {
        if(tick==_hostHeroesTick)return _hostHeroes;
        var list=new List<Bot.Utility.ValveReplica.ValveReplayHero>();
        foreach(var h in BotOwnership.Snapshot().Concat(ObserveFixture.Handles).Distinct())
        {
            var p=CBaseEntity.FromHandle<CCitadelPlayerPawn>(h);if(p is not{IsValid:true})continue;
            list.Add(new(h,p.TeamNum,p.IsAlive,p.Position,p.Controller is{} c?(int)c.AssignedLane:null));
        }
        _hostHeroesTick=tick;return _hostHeroes=list;
    }
    // n6 (n2 16:52): in EXACT mode the live HOST also uses Valve's own base points (GameRules +0x100 / +0x104 entity, n4's
    // NativeFieldReader.ValveBase) for the DEFEND_BASE census and the Director front, not only the attack leash. A team whose
    // read fails keeps the host's Patron (the error is in exactInputs.errors). FAIR mode passes none (unchanged).
    private static IReadOnlyDictionary<int,System.Numerics.Vector3>? ExactBasePoints(Bot.Utility.ValveReplica.ValveInputMode mode,List<string> errors)
    {
        if(mode!=Bot.Utility.ValveReplica.ValveInputMode.Exact)return null;
        var d=new Dictionary<int,System.Numerics.Vector3>();
        foreach(int t in new[]{2,3})if(NativeFieldReader.ValveBase(t,errors) is{} b)d[t]=b;
        return d.Count==0?null:d;
    }
    private IReadOnlyList<Bot.Utility.ValveReplica.ValveReplayTrooper> HostTroopers(int tick)
        =>TroopersAt(tick).Where(u=>!u.Dormant).Select(u=>new Bot.Utility.ValveReplica.ValveReplayTrooper(u.Team,u.Health>0,u.Position)).ToList();
    private IReadOnlyList<Bot.Utility.ValveReplica.ValveUnitFact> TroopersAt(int tick)
    {
        if(tick==_troopersTick)return _troopers;
        var list=new List<Bot.Utility.ValveReplica.ValveUnitFact>();
        foreach(var identity in NativeCandidateInventory.For(NativeCandidateInventory.Trooper))
        {
            var t=CBaseEntity.FromHandle<CNPC_Trooper>(identity.EntityHandle);
            if(t is not{IsValid:true}||!t.IsAlive||t.Health<=0)continue;
            list.Add(Bot.Utility.ValveReplica.ValveUnits.Trooper(t.EntityHandle,t.TeamNum,t.Lane,t.Position,t.Health,t.IsDormant));
        }
        _troopersTick=tick;_troopers=list;return list;
    }
    protected override void OnGameFrameCore(bool simulating,bool firstTick,bool lastTick)
    {
        if(!Enabled||!simulating||!GameRules.IsValid||!GlobalVars.IsValid)return;
        int tick=GlobalVars.TickCount;
        foreach(var handle in BotOwnership.Snapshot().Concat(ObserveFixture.Handles).Distinct()) // owned bots, plus the UNOWNED observe-fixture seats
        {
            try{Observe(handle,tick);}catch{} // a read failure must never affect the game
        }
    }
    // The current task's name from the decoded task lists (ValveSchedules.Tasks; 6872 classification), e.g. BotAimAbility /
    // BotUseAbility inside SCHED_BOT_USE_ABILITY. null when the schedule or index is unknown.
    internal static string? TaskName(string? schedule,int? task)
        =>schedule is not null&&task is int i&&ValveSchedules.Tasks.TryGetValue(ValveSchedules.FromNative(schedule),out var list)&&i>=0&&i<list.Length?list[i].ToString():null;
    // ABILITY CAST receipt (n1 15:0x: the 401 USE_ABILITY disagreements were unobserved). On every native cast-started /
    // executed event by an observed bot, one row: the ability, its SLOT, its target, and the native schedule and task at
    // that moment. Read-only: the event is only read. event="ability-cast" separates it from the think rows.
    protected override void OnModifierEventCore(ModifierEvent e)
    {
        if(!Enabled)return;
        try
        {
            if(e.Event is not(EModifierEvent.AbilityCastStarted or EModifierEvent.AbilityExecuted)||e.Ability is not{} cast||cast.Caster is not{} caster)return;
            uint handle=caster.EntityHandle;
            if(!BotOwnership.Contains(handle)&&!ObserveFixture.Lanes.ContainsKey(handle))return;
            var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(handle);
            string? schedule=null;int? task=null;
            if(pawn?.BotBrain is{IsValid:true} brain){schedule=brain.Schedule;if(brain.Schema is Schema.CAI_BaseNPC schema)task=schema.m_Scheduler.m_ScheduleState.m_nCurTask;}
            var ability=cast.Ability;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_BRAIN_OBSERVE",new{@event="ability-cast",actor=handle,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,
                clock=GameRules.IsValid?GameRules.GameClock:(float?)null,castEvent=e.Event.ToString(),ability=ability?.AbilityName,
                slot=ability is null?(int?)null:(int)ability.AbilitySlot,slotName=ability?.AbilitySlot.ToString(),target=cast.Target?.EntityHandle,
                schedule,task,taskName=TaskName(schedule,task),observeOnly=true,policyInput=false,commands=0,
                scope="OBSERVE-ONLY native ability cast (modifier event read); scores the replica ability chooser offline"});
        }
        catch{} // a read failure must never affect the game
    }
    static readonly EAbilitySlot[] Signature={EAbilitySlot.Signature1,EAbilitySlot.Signature2,EAbilitySlot.Signature3,EAbilitySlot.Signature4};
    static void AbilityInputs(uint handle,uint life,int tick,CCitadelPlayerPawn pawn,uint? enemy,string? schedule,int? task)
    {
        try
        {
            var e=enemy is{} eh?CBaseEntity.FromHandle(eh):null;
            bool? enemyIsPlayer=e is null?null:CBaseEntity.FromHandle<CCitadelPlayerPawn>(e.EntityHandle)!=null;
            float? enemyDistance=e is{IsValid:true}?System.Numerics.Vector3.Distance(pawn.Position,e.Position):null;
            var component=pawn.AbilityComponent;
            var slots=Signature.Select(slot=>
            {
                var a=component?.GetAbilityBySlot(slot);
                if(a is not{IsValid:true})return (object)new{slot=(int)slot,slotName=slot.ToString(),present=false};
                // A missing value is a logged null WITH a reason (n2), never a null dereference.
                float? range=null;string? rangeReason=null;
                try
                {
                    if((a.Schema as Schema.CCitadelBaseAbility)?.VData is not{} v)rangeReason="NoVData";
                    else if(!v.m_mapAbilityProperties.Keys.Contains(AbilityProperties.AbilityCastRange))rangeReason="NoCastRangeProperty";
                    else if(v.m_mapAbilityProperties[AbilityProperties.AbilityCastRange] is not{} prop)rangeReason="CastRangePropertyNull";
                    else range=prop.InGameUnits;
                }catch(Exception x){rangeReason="Read:"+x.GetType().Name;}
                bool ready=a.IsUnlocked&&!a.IsOnCooldown&&!a.IsChanneling&&(a.MaxCharges<=0||a.RemainingCharges>0);
                return new{slot=(int)slot,slotName=slot.ToString(),present=true,ability=a.AbilityName,ready,unlocked=a.IsUnlocked,onCooldown=a.IsOnCooldown,
                    channeling=a.IsChanneling,charges=a.RemainingCharges,maxCharges=a.MaxCharges,range,rangeReason,inRange=range is{} r&&enemyDistance is{} dd&&r>0?dd<=r:(bool?)null};
            }).ToArray();
            EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_BRAIN_OBSERVE",new{@event="ability-inputs",actor=handle,life,tick,time=GlobalVars.CurTime,
                schedule,task,taskName=TaskName(schedule,task),enemy,enemyIsPlayer,enemyDistance,slots,
                rangeSource="ability VData AbilityCastRange base value (before upgrades / items)",observeOnly=true,policyInput=false,commands=0,
                scope="OBSERVE-ONLY ability chooser INPUTS at native USE_ABILITY start; pairs with ability-cast rows"});
        }
        catch{} // a read failure must never affect the game
    }
    private void Observe(uint handle,int tick)
    {
        var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(handle);
        if(pawn is not{IsValid:true})return;
        bool alive=pawn.IsAlive;uint life=_sampler.Life(handle,alive);
        string? schedule=null;int? task=null,taskStatus=null;uint? enemy=null;string read="UNKNOWN: native brain unavailable";
        if(pawn.BotBrain is{IsValid:true} brain)
        {
            schedule=brain.Schedule;enemy=brain.Enemy?.EntityHandle;read="OBSERVED: native brain schedule/enemy";
            if(brain.Schema is Schema.CAI_BaseNPC schema)
            {var state=schema.m_Scheduler.m_ScheduleState;task=state.m_nCurTask;taskStatus=(int)state.m_nTaskStatus;read="OBSERVED: native brain schedule/task/enemy";}
        }
        bool reselect=_sampler.Reselected(handle,life,schedule,task);   // Valve re-selected: the ONLY instants the replica pick is scored
        // ABILITY CHOOSER INPUTS (n1/n8 15:11): at the START of a native USE_ABILITY (its re-selection instant), one row with
        // what the chooser could see: the enemy kind and distance, and per signature slot whether it is ready plus its range.
        if(reselect&&schedule=="SCHED_BOT_USE_ABILITY")AbilityInputs(handle,life,tick,pawn,enemy,schedule,task);
        int? brainLane=NativeBotLane.Read(pawn);
        NativeObserveExtras.Path(handle,life,tick,pawn,schedule,task,brainLane);   // N5_NATIVE_OBSERVE_EXTRA (default OFF; n7)
        if(!_sampler.ShouldEmit(handle,tick,new(life,schedule,task,enemy),out bool changed,out long coalesced))return;
        // n8 16:41 native fields, read-only and version-guarded (NativeFieldReader); logged on native re-selection rows.
        var native=NativeFieldReader.Read(pawn);
        // N5_VALVE_REPLICA_EXACT_INPUTS: Valve's own home and base (GameRules via its existing accessor) replace the substitutes.
        var mode=ValveReplicaFlag.Mode;var exactErrors=new List<string>();
        System.Numerics.Vector3? exactHome=null,exactBase=null;float? exactHomeDistance=null;
        if(mode==Bot.Utility.ValveReplica.ValveInputMode.Exact)
        {
            exactHome=NativeFieldReader.ValveHome(pawn.TeamNum,exactErrors);exactBase=NativeFieldReader.ValveBase(pawn.TeamNum,exactErrors);
            exactHomeDistance=Bot.Utility.ValveReplica.ValveHomeSubstitute.DistanceToHome2D(pawn.Position,exactHome);
        }
        float? ExactOr(float? fair,float? exact)=>mode==Bot.Utility.ValveReplica.ValveInputMode.Exact?exact:fair;
        // The shadow (and its host) runs only for rows that are written: every re-selection emits (it changes the key).
        // N5_VALVE_REPLICA shadow (log only): the replica's own schedule from the same observed inputs.
        ValveShadowResult? shadow=null;Bot.Utility.ValveReplica.ValveReplayHosted? hosted=null;
        if(ValveReplicaFlag.Enabled)
        {
            var e=enemy is{} eh?CBaseEntity.FromHandle(eh):null;
            var mods=pawn.ModifierProp;
            var difficulty=ValveDifficulty.ForNativeName(pawn.BotDifficulty?.ToString());
            var host=Host();Bot.Utility.ValveReplica.ValveRandom? rng=null;
            if(host is not null&&!_hostRng.TryGetValue(handle,out rng))_hostRng[handle]=rng=new Bot.Utility.ValveReplica.ValveRandom(unchecked((int)handle));
            shadow=Bot.Utility.ValveReplica.ValveHostedThink.Think(difficulty,new(alive,alive?pawn.Health:0,pawn.GetMaxHealth(),(int)GameRules.GameState,
                mods?.HasModifierState(EModifierState.InFountain),mods?.HasModifierState(EModifierState.UsingZipline),mods?.HasModifierState(EModifierState.HoldingIdol),
                ExactOr(HomeDistance2D(pawn),exactHomeDistance),e is{IsValid:true},e is{IsValid:true,IsAlive:true},e!=null&&CBaseEntity.FromHandle<CCitadelPlayerPawn>(e.EntityHandle)!=null,e?.Position,
                Bot.Utility.ValveReplica.ValveInputSelect.Pick(mode,exactBase,Bot.Utility.ValveReplica.ValveHomeSubstitute.BaseFor(OwnPatron(pawn.TeamNum))),null)
                {Units=TroopersAt(tick),Native=native,InputMode=mode},host,rng,
                new(pawn.TeamNum,brainLane??(pawn.Controller is{} oc?(int)oc.AssignedLane:null),pawn.Position,GameRules.GameClock,host is null?null:HostStructures(),host is null?null:HostHeroes(tick),
                    handle,host is null?null:HostTroopers(tick)){PendingAbility=native.PendingAbilitySet,BasePoints=ExactBasePoints(mode,exactErrors)},out hosted);
        }
        string? replicaSchedule=shadow is{} sh?ValveSchedules.NativeName(sh.Strict.Schedule):null;
        string? replicaScheduleAssumed=shadow is{} sa?ValveSchedules.NativeName(sa.Assumed.Schedule):null;
        var p=pawn.Position;var zx=NativeObserveExtras.ZipFacts(pawn);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_BRAIN_OBSERVE",new{@event="think",actor=handle,life,tick,time=GlobalVars.CurTime,clock=GameRules.GameClock,
            team=(int)pawn.TeamNum,lane=pawn.Controller?.AssignedLane,brainLane,alive,schedule,task,taskName=TaskName(schedule,task),taskStatus,enemy,
            hp=alive?pawn.Health:0,maxHp=pawn.GetMaxHealth(),x=p.X,y=p.Y,z=p.Z,changed,coalesced,read,
            reselect,
            inputMode=Bot.Utility.ValveReplica.ValveInputSelect.Tag(mode),
            exactInputs=mode==Bot.Utility.ValveReplica.ValveInputMode.Exact?new{home=exactHome is{} xh?new[]{xh.X,xh.Y,xh.Z}:null,baseEntityPosition=exactBase is{} xb?new[]{xb.X,xb.Y,xb.Z}:null,
                errors=exactErrors,sources=new{home="offset:GameRules+0x16b8/+0x16c4",baseHandle="offset:GameRules+0x100/+0x104"}}:null,
            nativeFields=reselect?new{native.ServerVersion,native.Skipped,targetSlot=native.TargetSlot is{} ts?new[]{ts.X,ts.Y,ts.Z}:null,native.PendingAbility,native.Reevaluate,
                native.LastAbilityTime,native.HeldMask,native.PressedMask,native.ZiplineDamagedTime,native.ZiplineAttachState,native.Errors,sources=ValveNativeFields.Sources}:null,
            // Scored fields: present ONLY at Valve's re-selection instants (null otherwise).
            replicaSchedule=reselect?replicaSchedule:null,replicaRule=reselect?shadow?.Strict.Rule:null,replicaUnknown=reselect?shadow?.Strict.UnknownSkipped:null,
            replicaScheduleAssumed=reselect?replicaScheduleAssumed:null,replicaRuleAssumed=reselect?shadow?.Assumed.Rule:null,
            // Information only: the replica's pick on this row whether or not Valve re-selected.
            replicaScheduleThink=replicaSchedule,replicaScheduleAssumedThink=replicaScheduleAssumed,
            replicaAssumptions=shadow is null?null:"ValveShadow.AssumptionTable",
            replicaEnemy=shadow?.ReplicaEnemy,replicaEnemyReason=shadow?.ReplicaEnemyReason,
            replicaRetreat=shadow is{} sr?new{sr.Retreat.Retreat,sr.Retreat.Reason,sr.Retreat.HealthPercent,sr.Retreat.Threshold}:null,
            // Live hosting, the replay's field names (ValveReplayRow): what the shared host computed for this row.
            hostedLaneGoal=hosted?.LaneGoal,hostedLaneVerdict=hosted?.Verdict?.ToString(),hostedDefendBase=hosted?.DefendBase,hostNote=hosted?.Note,
            hostedStandDistance2D=hosted?.StandDistance2D,hostedFlagF=hosted?.FlagF,hostedDefendLane=hosted?.DefendLane,liveHosted=hosted is not null,
            // DIFFERENTIAL (USER 16:38): at Valve's re-selection, the EXACT captured facts the replica ladder evaluated (after
            // hosting), beside Valve's decision (schedule) and the replica's (replicaSchedule / replicaRule). Unknown inputs are
            // null here and listed in replicaUnknown, so a mismatch can be classed (unavailable input / semantics / defect / draw).
            replicaFacts=reselect?shadow?.StrictFacts:null,
            replicaHostInputs=reselect&&shadow is not null?new{lane=pawn.Controller is{} hc?(int)hc.AssignedLane:(int?)null,brainLane=NativeBotLane.Read(pawn),gameClock=GameRules.GameClock,
                structures=_hostStructures.Count,heroes=_hostHeroes.Count,troopers=_troopers.Count,homeDistance2D=HomeDistance2D(pawn),
                hostedOwnFront=hosted?.OwnFront is{} hf?new[]{hf.X,hf.Y,hf.Z}:null,hostedEnemyFront=hosted?.EnemyFront is{} ef?new[]{ef.X,ef.Y,ef.Z}:null}:null,
            // N5_NATIVE_OBSERVE_EXTRA (null when OFF): zipline usable / attached and modifier states, by schema name.
            zipAttachState=zx.AttachState,zipDamagedTime=zx.DamagedTime,zipCooldownEnd=zx.CooldownEnd,zipUsable=zx.Usable,
            inFountain=zx.InFountain,usingZipline=zx.UsingZipline,holdingIdol=zx.HoldingIdol,
            observeOnly=true,policyInput=false,commands=0,
            scope="OBSERVE-ONLY native-brain read for the true-Valve reference; no hooks, writes or commands. Field names match N5_ZIPLINE_NATIVE.schedule / N5_NATIVE_TARGET_RECEIPT.enemy."});
    }
}
