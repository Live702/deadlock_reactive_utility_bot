using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;

// Emits real observations and a plan. It does not invent a verified melee mapping or pickup event.
public sealed class RuneObserver : DeadworksPluginBase
{
    public override string Name=>"RuneObserver";
    private float _next;
    private static RuneObserver? Active;
    internal static void RemoveOwned(uint actor){Active?._plans.Remove(actor);Active?._confirmed.Remove(actor);}
    internal static void RemoveAllOwned(){Active?._plans.Clear();Active?._confirmed.Clear();}
    private readonly Dictionary<uint,RuneRotation> _plans=new();
    private readonly Dictionary<uint,(uint Actor,string Source,float Time)> _confirmed=new();
    private static void Log(string kind,object value)=>Console.WriteLine("N5_RUNE "+JsonSerializer.Serialize(new {time=GlobalVars.CurTime,clock=GameRules.GameClock,kind,value}));
    public override void OnLoad(bool isReload)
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
    public override void OnUnload(){if(Active==this) Active=null;}
    public override void OnEntityDeleted(EntityDeletedEvent e){_plans.Remove(e.Entity.EntityHandle);_confirmed.Remove(e.Entity.EntityHandle);}
    public override void OnStartupServer(){_next=0;_plans.Clear();_confirmed.Clear();}
    public override void OnGameFrame(bool simulating,bool firstTick,bool lastTick)
    {
        if(!simulating || !GameRules.IsValid || !GlobalVars.IsValid || GlobalVars.CurTime<_next) return;
        _next=GlobalVars.CurTime+1;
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
            if(!_plans.ContainsKey(actor) && GameRules.GameClock<RuneRotation.DepartureSeconds) continue;
            if(!_plans.TryGetValue(actor,out var plan))
            {
                var candidates=new List<(RuneSite Site,float Cost)>();
                var start=Nav.GetNearestPoint(pawn.Position);
                if(start!=null) foreach(var site in NativeRuneFacts.Sites)
                {
                    var goal=Nav.GetNearestPoint(site.Position);
                    var route=goal==null?null:Nav.FindPath(start.Value,goal.Value,hull:0,allowPartial:false);
                    if(route!=null && Vector3.Distance(route.End,goal!.Value)<=40) candidates.Add((site,route.Length));
                }
                if(candidates.Count==0){Log("plan-unknown",new{actor,reason="no complete route to either sourced rune site"});continue;}
                var chosen=candidates.MinBy(c=>c.Cost);
                plan=new(actor,chosen.Site);_plans[actor]=plan;
                Log("site-selection",new{actor,site=chosen.Site.Id,routeLength=chosen.Cost,authority="developer nearest complete native route"});
            }
            var near=pickups.Where(e=>e.IsValid && Vector3.Distance(e.Position,plan.Site.Position)<=200).ToArray();
            var evidence=near.ToDictionary(e=>e.EntityHandle,e=>DeveloperPerception.Observe(pawn,e));
            var rawFrame=new DiagnosticFrame(GlobalVars.CurTime,new[]{new ObservedEntity(actor,pawn.TeamNum,pawn.Position)}
                .Concat(near.Select(e=>new ObservedEntity(e.EntityHandle,e.TeamNum,e.Position,"rune-pickup"))).ToArray());
            var admitted=PerceptionBoundary.Project(rawFrame,actor,evidence,0);
            var pickup=admitted.VisibleEntities.OrderBy(e=>Vector3.Distance(e.Position,pawn.Position)).FirstOrDefault();
            var destination=plan.State=="returning" && plan.ReturnPoint is {} returning?returning:plan.Site.Position;
            var currentStart=Nav.GetNearestPoint(pawn.Position);
            var currentGoal=Nav.GetNearestPoint(destination);
            var currentRoute=currentStart==null || currentGoal==null?null:Nav.FindPath(currentStart.Value,currentGoal.Value,hull:0,allowPartial:false);
            bool routeAvailable=currentRoute!=null && Vector3.Distance(currentRoute.End,currentGoal!.Value)<=40;
            _confirmed.TryGetValue(actor,out var confirmation);
            bool confirmed=confirmation.Actor==actor && confirmation.Time>=NativeRuneFacts.InitialSpawnSeconds;
            bool inLane=LaneGeometryCatalog.Current.TryGetValue(lane,out var geometry) && geometry.Project(pawn.Position,pawn.TeamNum).LateralDistance<=new LaneThresholds().CorridorWidth;
            var intent=plan.Tick(new(GameRules.GameClock,pawn.Position,routeAvailable,pickup==null?(bool?)null:true,pickup?.Handle,
                NativeTargetFacts.NativePunchBindingKnown(pawn),inLane,confirmed?actor:null,confirmed?confirmation.Source:null));
            Log("rotation-plan",new {actor,lane,intent.State,intent.Action,
                destination=intent.Destination is {} p?new{x=p.X,y=p.Y,z=p.Z}:null,
                intent.Reason,intent.Authority,plan.PickupConfirmed,plan.Abandoned,
                perception=DeveloperPerception.Authority,unknownOrHiddenOrOffMeans="wait-unknown",
                execution="not actuated until integrated movement controller is validated; punch input candidate is sourced but runtime-unverified"});
            }
            catch(Exception ex){Log("actor-plan-error",new{actor,error=ex.GetType().Name,ex.Message});}
        }
    }
    [GameEventHandler("item_pickup")]
    public HookResult PickupEvent(GameEvent e)
    {
        string item=e.GetString("item","");
        if(!NativeRuneFacts.Pickups.Contains(item)) return HookResult.Continue;
        var pawn=e.GetPlayerController("userid")?.As<CCitadelPlayerController>()?.GetHeroPawn();
        if(pawn==null || !BotOwnership.Contains(pawn.EntityHandle) || !_plans.TryGetValue(pawn.EntityHandle,out var plan)) return HookResult.Continue;
        bool close=Vector3.Distance(pawn.Position,plan.Site.Position)<=RuneRotation.ArrivalRadius;
        Log("native-pickup-event-candidate",new {actor=pawn.EntityHandle,item,close,
            source="native item_pickup named rune; generic catalog's actual rune delivery remains unverified"});
        if(close) _confirmed[pawn.EntityHandle]=(pawn.EntityHandle,"native item_pickup with exact rune subclass near planned site; independent review required",GameRules.GameClock);
        return HookResult.Continue;
    }
}
