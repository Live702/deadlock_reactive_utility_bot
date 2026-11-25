using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
public sealed class LaningController : N5PluginBase
{
    public override string Name=>"LaningController";
    private sealed class State
    {
        public LanePositioning Position=new();public CombatCommandOwnership Ownership=new();
        public NavPathFollower? Route;public Vector3 Goal;public bool HasGoal;public float RepathAt,LogAt;public string? LastReason;public int Lane=-1,Team=-1;
    }
    private static readonly Dictionary<uint,State> Actors=new();
    private static CBaseEntity[] Context=[];private static float _contextAt=-1;
    internal static bool Enabled(uint actor)=>Actors.ContainsKey(actor);
    internal static void Remove(uint actor)=>Actors.Remove(actor);
    internal static void Clear(){Actors.Clear();Context=[];_contextAt=-1;}
    [Command("meta_lane",Description="Opt in an owned initialized bot to admitted wave positioning")]
    public void Configure(Caller caller,uint actor,bool enabled=true)
    {
        using var callbackCost=PluginFrameCosts.Measure(Name,"Configure");
        if(caller.Player!=null || !BotOwnership.IsInitialized(actor)) throw new CommandException("Dedicated console and owned initialized bot required.");
        if(enabled) Actors[actor]=new();else {Remove(actor);CombatController.DisableLane(actor);SoulActuator.Withdraw(actor);}
        Log("configured",new{actor,enabled,LanePositioning.HoldBehind,LanePositioning.FallbackBehindLast,LanePositioning.StructureMargin,
            source="developer positioning defaults; not completed SME policy; structures use native VData range plus 100 margin; shared minimap perception provisional"});
    }
    private static readonly JsonSerializerOptions Json=new(){IncludeFields=true};
    private static readonly List<object> BoundDecisions=new();private static float _nextBoundLog;
    private static void Log(string kind,object value)=>Console.WriteLine("N5_LANING "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,kind,value},Json));
    private static void RecordBounds(uint actor,long frame,LaneEnvelope envelope,LanePositionPlan plan)
    {
        var decisions=envelope.BoundExclusions.Concat(plan.BoundExclusions??[]).Distinct().ToArray();
        if(decisions.Length>0) BoundDecisions.Add(new{time=GlobalVars.CurTime,actor,frame,decisions,
            envelope.UnknownRangeBound,sources=envelope.UnknownBoundSources});
        if(BoundDecisions.Count>0 && (GlobalVars.CurTime>=_nextBoundLog || BoundDecisions.Count>=256))
        {_nextBoundLog=GlobalVars.CurTime+1;Log("unsourced-range-exclusions",new{records=BoundDecisions.ToArray(),truncated=false});BoundDecisions.Clear();}
    }
    internal static IEnumerable<CBaseEntity> Candidates(CCitadelPlayerPawn pawn)
    {
        if(GlobalVars.CurTime<_contextAt || GlobalVars.CurTime-_contextAt>.2f)
        {
            Context=Entities.ByClass<CNPC_Trooper>().Cast<CBaseEntity>()
                .Concat(Entities.ByClass<CCitadelPlayerPawn>())
                .Concat(GameEntities.OfType<Schema.CNPC_TrooperBoss>().Select(s=>s.Entity).OfType<CBaseEntity>())
                .Concat(GameEntities.OfType<Schema.CNPC_Boss_Tier2>().Select(s=>s.Entity).OfType<CBaseEntity>())
                .Concat(GameEntities.OfType<Schema.CNPC_BarrackBoss>().Select(s=>s.Entity).OfType<CBaseEntity>())
                .Concat(Entities.ByDesignerName("destroyable_building"))
                .Concat(GameEntities.OfType<Schema.CNPC_Boss_Tier3>().Select(s=>s.Entity).OfType<CBaseEntity>())
                .Concat(GameEntities.OfType<Schema.CNPC_TrooperNeutral>().Select(s=>s.Entity).OfType<CBaseEntity>())
                .Concat(Entities.ByDesignerName("citadel_item_punchable_gold")).Concat(Entities.ByDesignerName("citadel_pickup_gold"))
                .DistinctBy(e=>e.EntityHandle).ToArray();_contextAt=GlobalVars.CurTime;
        }
        return Context.Where(e=>e.IsValid && (e.TeamNum==pawn.TeamNum || e.Schema is Schema.CNPC_TrooperBoss or Schema.CNPC_Boss_Tier2 or Schema.CNPC_Boss_Tier3 or Schema.CNPC_BarrackBoss || e.DesignerName=="destroyable_building" ||
            Vector3.DistanceSquared(e.Position,pawn.Position)<=2500*2500));
    }
    internal static bool Apply(CCitadelPlayerPawn pawn,CCitadelUserCmdPB command)
    {
        if(!BotOwnership.IsInitialized(pawn.EntityHandle) || !Actors.TryGetValue(pawn.EntityHandle,out var state)) return false;
        var ownership=state.Ownership.Evaluate(Bots.AiEnabled);
        if(!ownership.Controls)
        {
            CombatController.Apply(pawn,command,true); // one release, then yield; no movement write
            SoulActuator.ReleaseOwned(pawn,command);
            if(ownership.LogYield) Log("yields",new{actor=pawn.EntityHandle,reason="native AI on; lane controller yields"});
            return false;
        }
        try
        {
            if(Server.MapName!="dl_midtown") throw new InvalidOperationException("River geometry is not sourced for this map.");
            var configuredRiver=Environment.GetEnvironmentVariable("N5_RIVER_Y");
            float riverY=0;
            if(configuredRiver!=null && (!float.TryParse(configuredRiver,System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out riverY) || !float.IsFinite(riverY)))
                throw new InvalidOperationException("Invalid developer river configuration.");
            var frame=PolicyPerception.Capture(pawn,Candidates(pawn),"lane-command");
            int lane=frame.Self.Lane??-1;
            if(!LaneGeometryCatalog.Current.TryGetValue(lane,out var geometry))
            {Bots.SetMoveInput(command,pawn,pawn.Position);CombatController.DisableLane(pawn.EntityHandle);SoulActuator.Withdraw(pawn.EntityHandle);CombatController.ReleaseLane(pawn,command);SoulActuator.Apply(pawn,command,true);return true;}
            if(state.Lane!=lane || state.Team!=frame.Self.Team)
            {state.Lane=lane;state.Team=frame.Self.Team;state.Position=new();state.Route=null;state.HasGoal=false;state.LastReason=null;}
            var phase=PhaseController.Observe(frame);
            var plan=state.Position.Plan(frame,lane,LaneGeometryCatalog.Current,riverY);
            var envelope=LanePositioning.Envelope(frame,lane,LaneGeometryCatalog.Current,riverY);
            ProactiveExitObserver.Evaluate(frame,phase,envelope);
            bool rotateFarm=phase.Phase=="roaming" && (phase.Cause?.Team==frame.Self.Team || phase.ExitKind=="proactive last-standing guardian");
            var farm=rotateFarm?frame.AdmittedEntities.Where(e=>e.Kind=="NeutralUnit" && e.Alive==true && envelope.FarmSafe(e.Position))
                .OrderBy(e=>Vector3.DistanceSquared(e.Position,frame.Self.Position)).FirstOrDefault():null;
            var proactiveTarget=phase.ExitKind=="proactive last-standing guardian"?frame.AdmittedEntities.SingleOrDefault(e=>e.Handle==phase.OpportunityTarget && e.Alive==true &&
                envelope.FarmSafe(e.Position) && (e.Kind=="NeutralUnit" || e.Kind=="EnemyHero" && EngagementObserver.Decision(pawn.EntityHandle,e.Handle)?.Decision.Action=="accept")):null;
            var rotateTarget=proactiveTarget??farm;
            Vector3 destination=rotateTarget?.Position??plan.Destination;
            var actorPoint=frame.Self.Position;
            bool Gate(Vector3 point)=>rotateFarm?envelope.FarmSafe(actorPoint) && envelope.FarmSafe(point):envelope.Opportunity(point);
            if(SoulActuator.RequestedGroundTarget(pawn.EntityHandle) is {} ground && frame.AdmittedEntities.SingleOrDefault(e=>e.Handle==ground) is {} soul && Gate(soul.Position))
                destination=soul.Position;
            if(!state.HasGoal || Vector3.Distance(destination,state.Goal)>=50 || !envelope.Safe(state.Goal) && envelope.Safe(destination))
            {state.Goal=destination;state.HasGoal=true;state.Route=null;}
            else destination=state.Goal; // developer 50-unit hold-goal deadband; changed exclusions override it
            if(state.Route==null || GlobalVars.CurTime>=state.RepathAt)
            {
                state.RepathAt=GlobalVars.CurTime+1;state.Goal=destination;
                var start=Nav.GetNearestPoint(frame.Self.Position);var goal=Nav.GetNearestPoint(destination);
                var route=start==null || goal==null?null:Nav.FindPath(start.Value,goal.Value,hull:0,allowPartial:false);
                state.Route=route!=null && Vector3.Distance(route.End,goal!.Value)<=40?new(route,arriveRadius:25):null;
            }
            var next=state.Route?.Update(frame.Self.Position)??destination;
            bool move=state.Route!=null && (rotateFarm?rotateTarget!=null && envelope.FarmSafe(next):envelope.Safe(next) || envelope.RetreatStep(next));
            if(rotateTarget!=null && Vector3.Distance(frame.Self.Position,rotateTarget.Position)<=350) move=false;
            Bots.SetMoveInput(command,pawn,move?next:frame.Self.Position,lookAt:destination);
            var trooper=frame.AdmittedEntities.Where(e=>e.Kind=="Trooper" && e.Team!=frame.Self.Team && e.Lane==lane && e.Alive==true && envelope.Opportunity(e.Position))
                .OrderBy(e=>Vector3.DistanceSquared(e.Position,frame.Self.Position)).FirstOrDefault();
            var acceptedHero=frame.AdmittedEntities.Where(e=>e.Kind=="EnemyHero" && e.Alive==true && Gate(e.Position) && EngagementObserver.Decision(pawn.EntityHandle,e.Handle)?.Decision.Action=="accept")
                .OrderByDescending(e=>EngagementObserver.Decision(pawn.EntityHandle,e.Handle)!.Decision.PostureAdvantage??0).FirstOrDefault();
            var attackTarget=rotateFarm?rotateTarget:acceptedHero??trooper;
            if(attackTarget!=null && command.Base is {} baseCmd)
            {
                var aimed=Aim.At(pawn.EyePosition,attackTarget.Position,baseCmd.Viewangles?.Y??0,baseCmd.Forwardmove,baseCmd.Leftmove);
                baseCmd.Viewangles=new CMsgQAngle{X=aimed.Pitch,Y=aimed.Yaw};baseCmd.Forwardmove=aimed.Forward;baseCmd.Leftmove=aimed.Left;
                var buttons=baseCmd.ButtonsPb??=new CInButtonStatePB();
                const ulong movement=(ulong)(InputButton.Forward|InputButton.Back|InputButton.MoveLeft|InputButton.MoveRight);
                ulong direction=(MathF.Abs(aimed.Forward)>.01f?(ulong)(aimed.Forward>0?InputButton.Forward:InputButton.Back):0)|
                    (MathF.Abs(aimed.Left)>.01f?(ulong)(aimed.Left>0?InputButton.MoveLeft:InputButton.MoveRight):0);
                buttons.Buttonstate1=(buttons.Buttonstate1&~movement)|direction;buttons.Buttonstate2=(buttons.Buttonstate2&~movement)|direction;
            }
            CombatController.OfferLaneTarget(pawn.EntityHandle,attackTarget?.Handle,attackTarget?.Kind??"Trooper");
            if(SoulActuator.HasRequest(pawn.EntityHandle))
            {
                CombatController.ReleaseLane(pawn,command);
                SoulActuator.Apply(pawn,command,true,Gate);
            }
            else CombatController.Apply(pawn,command,true,(_,target)=>Gate(target.Position));
            if(GlobalVars.CurTime>=state.LogAt || state.LastReason!=plan.Reason)
            {
                state.LogAt=GlobalVars.CurTime+1;state.LastReason=plan.Reason;
                Log("movement-source",new{actor=pawn.EntityHandle,lane,move,
                    laneGoalSource=geometry.Provenance,nativeHull=0,nativeRouteLength=state.Route?.Path.Length,
                    routeComplete=state.Route!=null,movementSource=state.Route==null?"hold; no complete native movement route":"native complete path follower",
                    nativeBrainUsed=false});
                Log("position",new{actor=pawn.EntityHandle,lane,sourceFrame=frame.AuditId,riverY,phase.Phase,phase.ExitKind,phase.NextAction,phase.Cause,phase.OpportunityTarget,rotateFarm,farmTarget=farm?.Handle,plan.Reason,plan.FriendlyFront,plan.EnemyFront,
                    goalDeadband=50,state.Position.LastFrontObservedAt,plan.EnemyCoverageKnown,plan.UnknownEnemyCandidates,
                    enemyCoverageScope="withheld local enemy-lane candidate count; no raw identity/position disclosure or global absence claim",plan.WavePresent,plan.FrontComplete,plan.ThreatCoverageKnown,move,routeComplete=state.Route!=null,
                    laneGoalGeometrySource=geometry.Provenance,
                    movementRouteSource=state.Route==null?"none; complete native route unavailable":"native Nav.FindPath hull0, complete endpoint, NavPathFollower steering",
                    movementRouteLength=state.Route?.Path.Length,
                    movementRouteAuthority="fitted lines define lane-scale goals; this field records the actual native movement route and length, not a claim that a fitted polyline is walkable",
                    destination=new{x=destination.X,y=destination.Y,z=destination.Z},target=attackTarget?.Handle,engagementDecision=acceptedHero==null?null:EngagementObserver.Decision(pawn.EntityHandle,acceptedHero.Handle),
                    structureExclusion=envelope.Structures,envelope.UnknownRangeBound,envelope.UnknownBoundSources,structureRangeSource="guardian/barrack VData player-autoattack range; walker/patron max authored weapon range; unsourced structures use logged bound; not exhaustive ability reach",
                    nextActionLimit=rotateFarm && rotateTarget==null?"no admitted safe farm; hold/fallback pending opportunity":null,
                opportunities="admitted target and actor inside assigned-lane front/structure envelope; ordinary attack opportunity, no hidden HP last-hit timing",
                    fallback=plan.WavePresent?null:"developer 400 behind last admitted front, else native lane start; unknown is not safe"});
            }
            RecordBounds(pawn.EntityHandle,frame.AuditId,envelope,plan);
            return true;
        }
        catch(Exception ex)
        {Bots.SetMoveInput(command,pawn,pawn.Position);CombatController.DisableLane(pawn.EntityHandle);SoulActuator.Withdraw(pawn.EntityHandle);CombatController.ReleaseLane(pawn,command);SoulActuator.Apply(pawn,command,true);Log("error",new{actor=pawn.EntityHandle,error=ex.GetType().Name,ex.Message});return true;}
    }
    protected override void OnGameFrameCore(bool simulating,bool firstTick,bool lastTick)
    {
        if(!simulating || Environment.GetEnvironmentVariable("N5_LANE_AUTOSTART")!="1") return;
        foreach(uint actor in BotOwnership.Snapshot()) if(BotOwnership.IsInitialized(actor) && !Actors.ContainsKey(actor))
        {Actors[actor]=new();Log("autostart",new{actor,source="N5_LANE_AUTOSTART=1; owned initialized bot only"});}
    }
    protected override void OnStartupServerCore()=>Clear();
    protected override void OnEntityDeletedCore(EntityDeletedEvent e)=>Remove(e.Entity.EntityHandle);
}
