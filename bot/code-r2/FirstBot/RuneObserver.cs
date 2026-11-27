using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;

// Emits real observations and a plan. It does not invent a verified melee mapping or pickup event.
public sealed class RuneObserver : N5PluginBase
{
    public override string Name=>"RuneObserver";
    private float _next;
    private static RuneObserver? Active;
    internal static void RemoveOwned(uint actor){Active?._plans.Remove(actor);Active?._confirmed.Remove(actor);}
    internal static void RemoveAllOwned(){Active?._plans.Clear();Active?._confirmed.Clear();}
    private readonly Dictionary<uint,RuneRotation> _plans=new();
    private readonly Dictionary<uint,(uint Actor,string Source,float Time)> _confirmed=new();
    private static void Log(string kind,object value)=>Console.WriteLine("N5_RUNE "+JsonSerializer.Serialize(new {time=GlobalVars.CurTime,clock=GameRules.GameClock,kind,value}));
    protected override void OnLoadCore(bool isReload)
    {
        Active=this;
        Log("static-facts",new {
        isReload,NativeRuneFacts.InitialSpawnSeconds,NativeRuneFacts.SpawnIntervalSeconds,
        sites=NativeRuneFacts.Sites.Select(s=>new{s.Id,position=new{x=s.Position.X,y=s.Position.Y,z=s.Position.Z},s.Provenance}),
        pickupSubclasses=NativeRuneFacts.Pickups,collectionMethod="Punch (native misc.vdata)",
        nativeInputBinding=NativeTargetFacts.PunchSource,activeSpawnOverrides=(object?)null,
        eventCandidate="game.gameevents item_pickup(userid player_controller,item string); rune delivery unverified",
        scope="static facts plus plan/observation, not executed or validated rotation",
        abandonmentSecondsAfterExpectedSpawn=RuneRotation.AbandonAfterExpectedSpawn,
        abandonmentAuthority="developer bounded wait; no pickup credited on abandonment"
    });
    }
    protected override void OnUnloadCore(){if(Active==this) Active=null;}
    protected override void OnEntityDeletedCore(EntityDeletedEvent e){_plans.Remove(e.Entity.EntityHandle);_confirmed.Remove(e.Entity.EntityHandle);}
    protected override void OnStartupServerCore(){_next=0;_plans.Clear();_confirmed.Clear();}
    protected override void OnGameFrameCore(bool simulating,bool firstTick,bool lastTick)
    {
        if(LeashingNativeController.Enabled)return;
        if(!simulating || !GameRules.IsValid || !GlobalVars.IsValid || GlobalVars.CurTime<_next) return;
        _next=PeriodicWorkSchedule.Next(GlobalVars.CurTime,1,.375f);
        CBaseEntity[] pickups=[];
        try
        {
        foreach(var spawner in Entities.ByDesignerName("citadel_item_powerup_spawner").Where(e=>e.IsValid))
        {
            var view=spawner.Schema as Schema.CCitadel_PickupItemSpawner;
            Log("native-spawner-state",new {handle=spawner.EntityHandle,spawner.Classname,
                position=new{x=spawner.Position.X,y=spawner.Position.Y,z=spawner.Position.Z},
                active=view?.m_bPowerupActive,nextDropNativeGameTime=view?.m_tNextDropTime.ToString(),
                interpretation="raw native game-time value; game clock offset and effective test overrides require runtime reconciliation"});
        }
        pickups=Entities.ByDesignerName("citadel_pickup_modifier").Where(e=>e.IsValid &&
            NativeRuneFacts.Pickups.Contains(e.SubclassVData?.Name??"")).ToArray();
        foreach(var entity in pickups)
        {
            var view=entity.Schema as Schema.CCitadel_Pickup;
            Log("pickup-observation",new {handle=entity.EntityHandle,subclass=entity.SubclassVData?.Name,
                position=new{x=entity.Position.X,y=entity.Position.Y,z=entity.Position.Z},
                active=view?.m_bActive,assignedClaimer=view?.m_hAssignedClaimer?.Entity?.EntityHandle,
                vacuumTarget=view?.m_hVacuumTarget?.Entity?.EntityHandle,claimInterpretation="raw binding; not delivery proof"});
        }
        }
        catch(Exception ex){Log("observation-error",new{error=ex.GetType().Name,ex.Message});}
        foreach(var actor in BotOwnership.Snapshot())
        {
            try
            {
            if(!BotOwnership.IsInitialized(actor)){RemoveOwned(actor);continue;}
            var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(actor);
            if(pawn==null || !pawn.IsValid){RemoveOwned(actor);continue;}
            if(pawn.Controller==null) continue;
            int lane=(int)pawn.Controller.AssignedLane;
            if(!NativeLanes.EnumNames.ContainsKey(lane)) continue;
            var consumer=RuneSightConsumer.For(LeashingNativeController.RuneCollectionFixEnabled);
            var admitted=PolicyPerception.Capture(pawn,pickups,consumer);
            foreach(var site in NativeRuneFacts.Sites)
            {
                var observed=admitted.AdmittedEntities.Where(e=>Vector3.Distance(e.Position,site.Position)<=200).Select(e=>e.Handle).ToArray();
                Log("site-observation",new{actor,lane,site=site.Id,distance=Vector3.Distance(pawn.Position,site.Position),
                    distanceSource="straight-line 3D estimate; not a native route or travel-time guarantee",admittedPickups=observed,
                    presence=observed.Length==0?"unknown-or-no-admitted-pickup":"admitted-pickup-present",
                    execution="observation only; pathing deferred until an authorized roaming decision; no rune movement or pickup credited"});
            }
            }
            catch(Exception ex){Log("actor-plan-error",new{actor,error=ex.GetType().Name,ex.Message});}
        }
    }
    [GameEventHandler("item_pickup")]
    public HookResult PickupEvent(GameEvent e)
    {
        using var callbackCost=PluginFrameCosts.Measure(Name,"PickupEvent");
        string item=e.GetString("item","");
        if(!NativeRuneFacts.Pickups.Contains(item)) return HookResult.Continue;
        var pawn=e.GetPlayerController("userid")?.As<CCitadelPlayerController>()?.GetHeroPawn();
        if(pawn is{IsValid:true}&&BotOwnership.Contains(pawn.EntityHandle))LeashingNativeController.ObserveRunePickupEvent(pawn,item);
        if(pawn==null || !BotOwnership.Contains(pawn.EntityHandle) || !_plans.TryGetValue(pawn.EntityHandle,out var plan)) return HookResult.Continue;
        bool close=Vector3.Distance(pawn.Position,plan.Site.Position)<=RuneRotation.ArrivalRadius;
        Log("native-pickup-event-candidate",new {actor=pawn.EntityHandle,item,close,
            source="native item_pickup named rune; generic catalog's actual rune delivery remains unverified"});
        if(close) _confirmed[pawn.EntityHandle]=(pawn.EntityHandle,"native item_pickup with exact rune subclass near planned site; independent review required",GameRules.GameClock);
        return HookResult.Continue;
    }
}
