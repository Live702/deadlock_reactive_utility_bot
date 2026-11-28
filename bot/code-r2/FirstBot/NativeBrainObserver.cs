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
    private float? HomeDistance2D(CCitadelPlayerPawn pawn)=>Bot.Utility.ValveReplica.ValveHomeSubstitute.DistanceToHome2D(pawn.Position,OwnPatron(pawn.TeamNum));
    private int _troopersTick=-1;private IReadOnlyList<Bot.Utility.ValveReplica.ValveUnitFact> _troopers=[];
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
                {Units=TroopersAt(tick)});
        }
        string? replicaSchedule=shadow is{} sh?ValveSchedules.NativeName(sh.Strict.Schedule):null;
        string? replicaScheduleAssumed=shadow is{} sa?ValveSchedules.NativeName(sa.Assumed.Schedule):null;
        bool reselect=_sampler.Reselected(handle,life,schedule,task);   // Valve re-selected: the ONLY instants the replica pick is scored
        if(!_sampler.ShouldEmit(handle,tick,new(life,schedule,task,enemy),out bool changed,out long coalesced))return;
        var p=pawn.Position;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_BRAIN_OBSERVE",new{actor=handle,life,tick,time=GlobalVars.CurTime,clock=GameRules.GameClock,
            team=(int)pawn.TeamNum,lane=pawn.Controller?.AssignedLane,alive,schedule,task,taskStatus,enemy,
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
            observeOnly=true,policyInput=false,commands=0,
            scope="OBSERVE-ONLY native-brain read for the true-Valve reference; no hooks, writes or commands. Field names match N5_ZIPLINE_NATIVE.schedule / N5_NATIVE_TARGET_RECEIPT.enemy."});
    }
}
