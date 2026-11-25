using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.Model;

// Explicit n2 06.29.13 authority: owned health and map-public structure geometry;
// attacker bindings are native event evidence, never a grant of private enemy facts.
public sealed class StructureSafetyObserver:N5PluginBase
{
    public override string Name=>"StructureSafetyObserver";
    private sealed class State
    {
        internal bool Emergency,WasPositive;internal float Until,SampleAt;internal int Health,LossSeconds;
        internal readonly HashSet<uint> Inside=new();
    }
    private static readonly Dictionary<uint,State> Actors=new();private float _next;
    protected override void OnLoadCore(bool isReload)=>Log("load",new{isReload,rule="n2 06.29.13: three closer grounded allies plus half-health; any owned death invalidates counted004",unknownRange=1100});
    private static State Get(uint actor){if(!Actors.TryGetValue(actor,out var s))Actors[actor]=s=new();return s;}
    private static void Log(string kind,object value)=>Console.WriteLine("N5_STRUCTURE_SAFETY "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,kind,value}));
    internal static bool Emergency(uint actor)=>Actors.TryGetValue(actor,out var s) && s.Emergency;
    private static void Escape(uint actor,string reason)
    {var s=Get(actor);s.Emergency=true;s.Until=GlobalVars.CurTime+2;LaningController.UrgentRetreat(actor);GlobalNav.SetRetreat(actor,true);Log("retreat-required",new{actor,reason});}
    internal static float? Observe(CCitadelPlayerPawn pawn,IReadOnlyList<LaneStructure> structures,bool fightDecision)
    {
        uint actor=pawn.EntityHandle;var s=Get(actor);float now=GlobalVars.CurTime;int health=pawn.Health;float max=pawn.GetMaxHealth();
        float? fraction=max>0 && float.IsFinite(max)?health/max:null;
        var inside=structures.Where(t=>Vector3.Distance(pawn.Position,t.Position)<=StructureSafetyRules.Range(t)).Select(t=>t.Handle).ToHashSet();
        foreach(uint structure in inside.Except(s.Inside))Log("entry",new{actor,structure,attacker=(uint?)null,health,fraction,source="owned self health and admitted map-public geometry; entry is not a damage attribution"});
        foreach(uint structure in s.Inside.Except(inside))Log("exit",new{actor,structure,attacker=(uint?)null,health,fraction});
        s.Inside.Clear();s.Inside.UnionWith(inside);
        if(now>=s.SampleAt)
        {
            if(s.SampleAt>0 && health<s.Health)
            {
                s.LossSeconds++;Log("health-loss",new{actor,previous=s.Health,health,attacker=(uint?)null,inside=inside.ToArray(),s.LossSeconds,fightDecision,source="self health delta; attacker unknown without native damage hook"});
                if(inside.Count>0 || s.LossSeconds>=2 && !fightDecision)Escape(actor,inside.Count>0?"health loss while inside enemy structure range; attacker unknown":"two consecutive health-loss seconds without fight decision");
            }
            else s.LossSeconds=0;
            s.Health=health;s.SampleAt=now+1;
        }
        if(s.Emergency && inside.Count==0 && now>=s.Until){s.Emergency=false;GlobalNav.SetRetreat(actor,false);Log("escape-complete",new{actor,health,fraction});}
        return fraction;
    }
    protected override HookResult OnTakeDamageCore(TakeDamageEvent e)
    {
        uint victim=e.Entity.EntityHandle;if(!BotOwnership.Contains(victim))return HookResult.Continue;
        var attacker=e.Info.Attacker;bool structure=attacker is{IsValid:true} && attacker.TeamNum!=e.Entity.TeamNum && NativeTargetFacts.Observe(attacker,e.Entity.TeamNum).Kind=="Structure";
        Log("damage-request",new{actor=victim,attacker=attacker?.EntityHandle,structure,damage=e.Info.Damage,healthBefore=e.Entity.Health,source="native pre-damage hook; request not applied-damage proof"});
        if(structure && e.Info.Damage>0)Escape(victim,"native structure damage request; conservative immediate retreat");
        return HookResult.Continue;
    }
    protected override void OnModifierEventCore(ModifierEvent e)
    {
        if(e.EventData==0 || e.Event!=EModifierEvent.DamageTaken || e.Damage is not{} d || d.Victim is not{} victim || !BotOwnership.Contains(victim.EntityHandle))return;
        var attacker=d.Attacker;bool structure=attacker is{IsValid:true} && attacker.TeamNum!=victim.TeamNum && NativeTargetFacts.Observe(attacker,victim.TeamNum).Kind=="Structure";
        Log("damage-applied",new{actor=victim.EntityHandle,attacker=attacker?.EntityHandle,structure,d.HealthBefore,d.HealthLost,d.DamageDealt,source="native DamageTaken result; delivery independently checked against self health deltas"});
        if(structure && d.HealthLost>0)Escape(victim.EntityHandle,"native applied structure damage");
    }
    protected override void OnGameFrameCore(bool simulating,bool firstTick,bool lastTick)
    {
        if(!simulating || !GlobalVars.IsValid || GlobalVars.CurTime<_next)return;_next=PeriodicWorkSchedule.Next(GlobalVars.CurTime,.2f,.109375f);
        foreach(uint actor in BotOwnership.Snapshot())
        {
            if(!BotOwnership.IsInitialized(actor))continue;var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(actor);if(pawn is not{IsValid:true})continue;
            var s=Get(actor);bool positive=pawn.Health>0;
            if(s.WasPositive && !positive){GlobalNav.SetRetreat(actor,false);Log("owned-death",new{actor,health=pawn.Health,source="owned health positive-to-zero transition; counted004 failure, no respawn exemption"});}
            s.WasPositive=positive;
        }
    }
    protected override void OnStartupServerCore(){Actors.Clear();_next=0;}
    protected override void OnEntityDeletedCore(EntityDeletedEvent e)=>Actors.Remove(e.Entity.EntityHandle);
}
