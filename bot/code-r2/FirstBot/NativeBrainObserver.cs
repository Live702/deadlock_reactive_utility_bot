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
    // n8 17:57: the picker's validity gates, from the candidate's modifier states through the existing accessor (read-only).
    // null when the modifier component is absent (the gate is then Unknown in the replica, never a default).
    private static Bot.Utility.ValveReplica.ValveCandidateStates? CandidateStates(CBaseEntity e)
    {
        var m=e.ModifierProp;if(m is null)return null;
        return new(m.HasModifierState(EModifierState.NoTarget),m.HasModifierState(EModifierState.InvisibleToEnemy),m.HasModifierState(EModifierState.Invulnerable),
            m.HasModifierState(EModifierState.NpcTargetableWhileInvulnerable),m.HasModifierState(EModifierState.IgnoredByNpcTargeting),
            m.HasModifierState(EModifierState.IsAsleep),m.HasModifierState(EModifierState.Obscured));
    }
    private IReadOnlyList<Bot.Utility.ValveReplica.ValveUnitFact> TroopersAt(int tick)
    {
        if(tick==_troopersTick)return _troopers;
        var list=new List<Bot.Utility.ValveReplica.ValveUnitFact>();
        foreach(var identity in NativeCandidateInventory.For(NativeCandidateInventory.Trooper))
        {
            var t=CBaseEntity.FromHandle<CNPC_Trooper>(identity.EntityHandle);
            if(t is not{IsValid:true}||!t.IsAlive||t.Health<=0)continue;
            list.Add(Bot.Utility.ValveReplica.ValveUnits.Trooper(t.EntityHandle,t.TeamNum,t.Lane,t.Position,t.Health,t.IsDormant) with{States=CandidateStates(t)});
        }
        // D2 (n7): heroes are enemy candidates too (the existing pawn accessor; the per-bot pick skips its own handle by team).
        foreach(var h in Entities.ByClass<CCitadelPlayerPawn>())
            if(h is{IsValid:true,IsAlive:true}&&h.Health>0)list.Add(Bot.Utility.ValveReplica.ValveUnits.Hero(h.EntityHandle,h.TeamNum,null,h.Position,h.Health) with{States=CandidateStates(h)});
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
        // N5_VALVE_REPLICA shadow (log only): the replica's own schedule from the same observed inputs.
        ValveShadowResult? shadow=null;
        if(ValveReplicaFlag.Enabled)
        {
            var e=enemy is{} eh?CBaseEntity.FromHandle(eh):null;
            var mods=pawn.ModifierProp;
            shadow=ValveShadow.Think(ValveDifficulty.ForNativeName(pawn.BotDifficulty?.ToString()),new(alive,alive?pawn.Health:0,pawn.GetMaxHealth(),(int)GameRules.GameState,
                mods?.HasModifierState(EModifierState.InFountain),mods?.HasModifierState(EModifierState.UsingZipline),mods?.HasModifierState(EModifierState.HoldingIdol),
                HomeDistance2D(pawn),e is{IsValid:true},e is{IsValid:true,IsAlive:true},e!=null&&CBaseEntity.FromHandle<CCitadelPlayerPawn>(e.EntityHandle)!=null,e?.Position,
                Bot.Utility.ValveReplica.ValveHomeSubstitute.BaseFor(OwnPatron(pawn.TeamNum)),null)
                {Units=TroopersAt(tick),ZiplineUsable=NativeObserveExtras.ZipFacts(pawn).Usable,Eye=pawn.EyePosition,Team=pawn.TeamNum,BotObscured=pawn.ModifierProp?.HasModifierState(EModifierState.Obscured)});   // D2: the replica's own enemy pick   // RETREAT_ZIPLINE upgrade input (null when OFF)
        }
        string? replicaSchedule=shadow is{} sh?ValveSchedules.NativeName(sh.Strict.Schedule):null;
        string? replicaScheduleAssumed=shadow is{} sa?ValveSchedules.NativeName(sa.Assumed.Schedule):null;
        int? brainLane=NativeBotLane.Read(pawn);
        NativeObserveExtras.Path(handle,life,tick,pawn,schedule,task,brainLane);   // N5_NATIVE_OBSERVE_EXTRA (default OFF)
        NativeObserveExtras.CaptureLaneMarkers();   // once per map
        bool reselect=_sampler.Reselected(handle,life,schedule,task);   // Valve re-selected: the ONLY instants the replica pick is scored
        if(!_sampler.ShouldEmit(handle,tick,new(life,schedule,task,enemy),out bool changed,out long coalesced))return;
        var p=pawn.Position;var zx=NativeObserveExtras.ZipFacts(pawn);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_BRAIN_OBSERVE",new{@event="think",actor=handle,life,tick,time=GlobalVars.CurTime,clock=GameRules.GameClock,
            team=(int)pawn.TeamNum,lane=pawn.Controller?.AssignedLane,brainLane,alive,schedule,task,taskName=TaskName(schedule,task),taskStatus,enemy,
            hp=alive?pawn.Health:0,maxHp=pawn.GetMaxHealth(),x=p.X,y=p.Y,z=p.Z,changed,coalesced,read,
            reselect,
            // Scored fields: present ONLY at Valve's re-selection instants (null otherwise).
            replicaSchedule=reselect?replicaSchedule:null,replicaRule=reselect?shadow?.Strict.Rule:null,replicaUnknown=reselect?shadow?.Strict.UnknownSkipped:null,
            replicaScheduleAssumed=reselect?replicaScheduleAssumed:null,replicaRuleAssumed=reselect?shadow?.Assumed.Rule:null,
            // Information only: the replica's pick on this row whether or not Valve re-selected.
            replicaScheduleThink=replicaSchedule,replicaScheduleAssumedThink=replicaScheduleAssumed,
            replicaAssumptions=shadow is null?null:"ValveShadow.AssumptionTable",
            replicaEnemy=shadow?.ReplicaEnemy,replicaEnemyReason=shadow?.ReplicaEnemyReason,
            replicaRetreat=shadow is{} sr?new{sr.Retreat.Retreat,sr.Retreat.Reason,sr.Retreat.HealthPercent,sr.Retreat.Threshold}:null,
            // N5_NATIVE_OBSERVE_EXTRA (null when OFF): zipline usable / attached and modifier states, by schema name.
            zipAttachState=zx.AttachState,zipDamagedTime=zx.DamagedTime,zipCooldownEnd=zx.CooldownEnd,zipUsable=zx.Usable,
            inFountain=zx.InFountain,usingZipline=zx.UsingZipline,holdingIdol=zx.HoldingIdol,
            observeOnly=true,policyInput=false,commands=0,
            scope="OBSERVE-ONLY native-brain read for the true-Valve reference; no hooks, writes or commands. Field names match N5_ZIPLINE_NATIVE.schedule / N5_NATIVE_TARGET_RECEIPT.enemy."});
    }
}
