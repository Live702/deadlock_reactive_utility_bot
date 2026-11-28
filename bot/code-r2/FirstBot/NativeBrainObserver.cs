using DeadworksManaged.Api;
using DeadworksManaged.Game;
using Bot.Utility;

// N5_NATIVE_BRAIN_OBSERVE (default OFF; n2 12:58, field names per n2 13:17 option (a)). OBSERVE ONLY: per owned bot, each
// frame, it READS Valve's own brain (current schedule name, current task index and status, the CAI enemy handle) and the
// bot's own position / HP / team / lane, and writes a diagnostic row. It attaches nothing, hooks nothing, writes no
// field and issues no command: no MoveTo, no movement or usercmd input, no target set, no DIRECTION_COMMAND. Runs in
// any mode; the true-Valve reference is snapshot mode (leash off). Rows coalesce: immediate on change, else ~1 Hz.
public sealed class NativeBrainObserver : N5PluginBase
{
    public override string Name => "NativeBrainObserver";
    internal static readonly bool Enabled=Environment.GetEnvironmentVariable("N5_NATIVE_BRAIN_OBSERVE")=="1";
    private readonly NativeBrainObserveSampler _sampler=new();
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
        if(!_sampler.ShouldEmit(handle,tick,new(life,schedule,task,enemy),out bool changed,out long coalesced))return;
        var p=pawn.Position;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_BRAIN_OBSERVE",new{actor=handle,life,tick,time=GlobalVars.CurTime,clock=GameRules.GameClock,
            team=(int)pawn.TeamNum,lane=pawn.Controller?.AssignedLane,alive,schedule,task,taskStatus,enemy,
            hp=alive?pawn.Health:0,maxHp=pawn.GetMaxHealth(),x=p.X,y=p.Y,z=p.Z,changed,coalesced,read,
            observeOnly=true,policyInput=false,commands=0,
            scope="OBSERVE-ONLY native-brain read for the true-Valve reference; no hooks, writes or commands. Field names match N5_ZIPLINE_NATIVE.schedule / N5_NATIVE_TARGET_RECEIPT.enemy."});
    }
}
