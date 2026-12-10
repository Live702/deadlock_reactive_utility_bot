using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
// Objective-death events are public native facts, not visibility admissions or inferred despawns.
public sealed class PhaseController : N5PluginBase
{
    public override string Name=>"PhaseController";
    private sealed record GuardianIdentity(uint Handle,int Index,int Team,int Lane);
    private static readonly Dictionary<uint,GuardianIdentity> Guardians=new();
    private static readonly Dictionary<uint,(int Team,int Lane,HeroPhase State)> Heroes=new();
    private static readonly Dictionary<int,uint> LatestGeneration=new();
    private static readonly HashSet<(uint Handle,string Subclass)> UnknownSubclasses=new();
    private float _next;
    internal static void Remove(uint actor)=>Heroes.Remove(actor);
    internal static void ClearHeroes()=>Heroes.Clear();
    internal static void Clear(){Guardians.Clear();Heroes.Clear();LatestGeneration.Clear();PolicyPerception.ClearObjectives();UnknownSubclasses.Clear();}
    internal static HeroPhase Observe(PolicyFrame frame)
    {
        int lane=frame.Self.Lane??-1;
        if(!Heroes.TryGetValue(frame.Self.Handle,out var entry) || entry.Lane!=lane || entry.Team!=frame.Self.Team)
            Heroes[frame.Self.Handle]=entry=(frame.Self.Team,lane,new());
        foreach(var death in PolicyPerception.ObjectiveDeaths)
            if(entry.State.Observe(death,entry.Team,entry.Lane))
            {
                PolicyPerception.ReadObjective(frame.Self.Handle,death);
                Console.WriteLine("N5_PHASE_TRANSITION "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,actor=frame.Self.Handle,
                    lane=entry.Lane,entry.State.Phase,entry.State.NextAction,cause=death,sourceFrame=frame.AuditId,
                    authority="developer default: own OR opposing assigned-lane guardian loss exits laning; precise USER conditions pending",
                    nextActionScope="ordinary gated push or admitted neutral farm, not a completed roaming priority scorecard"}));
            }
        return entry.State;
    }
    internal static string? PhaseOf(uint actor)=>Heroes.TryGetValue(actor,out var e)?e.State.Phase:null;
    private static void Track(CBaseEntity entity)
    {
        if(entity.Schema is not Schema.CNPC_TrooperBoss boss) return;
        string subclass=entity.SubclassVData?.Name??"<missing>";
        if(subclass is not ("npc_boss_tier1" or "alt_npc_boss_tier1"))
        {
            if(UnknownSubclasses.Add((entity.EntityHandle,subclass))) Console.WriteLine("N5_PHASE_UNKNOWN_BOSS_SUBCLASS "+JsonSerializer.Serialize(new{handle=entity.EntityHandle,subclass,
                reason="TrooperBoss subclass not recognized as guardian; never infer loss or phase",policyInput=false}));
            return;
        }
        if(entity.TeamNum is not (2 or 3) || boss.m_iLane is not (1 or 4 or 6)) return;
        LatestGeneration[entity.EntityIndex]=entity.EntityHandle;
        Guardians[entity.EntityHandle]=new(entity.EntityHandle,entity.EntityIndex,entity.TeamNum,boss.m_iLane);
    }
    protected override void OnStartupServerCore(){Clear();_next=0;}
    protected override void OnEntityCreatedCore(EntityCreatedEvent e)
    {
        if(!e.Entity.IsValid) return;
        LatestGeneration[e.Entity.EntityIndex]=e.Entity.EntityHandle;
        try{Track(e.Entity);}catch(Exception ex){Console.WriteLine("N5_PHASE_UNKNOWN "+JsonSerializer.Serialize(new{source="entity-created",error=ex.GetType().Name,ex.Message}));}
    }
    protected override void OnEntityDeletedCore(EntityDeletedEvent e)=>Remove(e.Entity.EntityHandle); // disappearance is never a guardian death
    protected override void OnGameFrameCore(bool simulating,bool firstTick,bool lastTick)
    {
        if(!simulating || !GlobalVars.IsValid || !GameRules.IsValid || GlobalVars.CurTime<_next) return;
        _next=PeriodicWorkSchedule.Next(GlobalVars.CurTime,1,.5f);
        foreach(var boss in GameEntities.OfType<Schema.CNPC_TrooperBoss>()) if(boss.Entity is {IsValid:true} e) Track(e);
        foreach(uint actor in BotOwnership.Snapshot())
        {
            if(!BotOwnership.IsInitialized(actor)) continue;
            var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(actor);
            if(pawn is not {IsValid:true}) continue;
            try{Observe(PolicyPerception.Capture(pawn,[],"phase-state"));}
            catch(Exception ex){Console.WriteLine("N5_PHASE_UNKNOWN "+JsonSerializer.Serialize(new{actor,error=ex.GetType().Name,ex.Message}));}
        }
    }
    [GameEventHandler("entity_killed")]
    public HookResult Killed(GameEvent e)
    {
        using var callbackCost=PluginFrameCosts.Measure(Name,"Killed");
        int index=e.GetInt("entindex_killed",-1);if(index<0) return HookResult.Continue;
        var current=CBaseEntity.FromIndex(index);

        var matches=Guardians.Values.Where(g=>g.Index==index && LatestGeneration.GetValueOrDefault(index)==g.Handle && (current==null || current.EntityHandle==g.Handle)).ToArray();
        if(matches.Length!=1) return HookResult.Continue;
        var guardian=matches[0];
        if(PolicyPerception.ObjectiveDeaths.All(d=>d.Handle!=guardian.Handle))
        {
            var death=new GuardianDeath(guardian.Handle,guardian.Team,guardian.Lane,GlobalVars.CurTime,
                "native entity_killed joined to unique packed guardian identity and native m_iLane; map/HUD-public objective event");
            PolicyPerception.PublishObjective(death);
            Console.WriteLine("N5_PUBLIC_GUARDIAN_DEATH "+JsonSerializer.Serialize(death));
        }
        return HookResult.Continue;
    }
}
