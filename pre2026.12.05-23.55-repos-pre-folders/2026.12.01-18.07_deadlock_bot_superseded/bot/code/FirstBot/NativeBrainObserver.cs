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
    internal static readonly bool ExactLanePaths=Environment.GetEnvironmentVariable("N7_VALVE_EXACT_LANE_PATHS")=="1";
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
    // n8 18:02: the CAPTURED enemy memory (handle, lastSeen) resolved to picker entries, structures included (n9 18:11).
    // Lane structure: type byte +0x2f1 in {1, 2}, state +0xc40 (entity-relative raw reads, read-only, version-guarded).
    private static IReadOnlyList<Bot.Utility.ValveReplica.ValveMemoryEntry>? ResolveMemory(ValveNativeFields native)
    {
        if(native.EnemyMemory is not{} raw||native.SeenGrace is not{} grace)return null;
        return Bot.Utility.ValveReplica.ValveMemoryResolve.Entries(raw.Select(m=>(m.Handle,m.LastSeen)).ToList(),GlobalVars.CurTime,grace,h=>
        {
            var e=CBaseEntity.FromHandle(h);if(e is not{IsValid:true})return null;
            bool hero=e.As<CCitadelPlayerPawn>() is not null;
            byte type=System.Runtime.InteropServices.Marshal.ReadByte(e.Handle,0x2f1);bool lane=type is 1 or 2;
            int? state=lane?System.Runtime.InteropServices.Marshal.ReadInt32(e.Handle,0xc40):null;
            var npc=e.As<CAI_BaseNPC>();
            return new Bot.Utility.ValveReplica.ValveMemoryEntry(h,e.TeamNum,e.Position,e.IsAlive,npc?.IsDormant??false,
                hero?Bot.Utility.ValveReplica.ValveUnitKind.Hero:Bot.Utility.ValveReplica.ValveUnitKind.Trooper,CandidateStates(e)){LaneStructure=lane,StructureState=state};
        });
    }
    // The trace result is STORED per handle (n2 18:28 store test): the picker and the row log read the same Detail.
    // The current enemy's facts for the retention gates (resolved like a memory entry; null if it no longer resolves).
    private static Bot.Utility.ValveReplica.ValveMemoryEntry? ResolveOne(uint h)
    {
        try
        {
            if(NativeFieldReader.Refusal is not null)return null;
            var e=CBaseEntity.FromHandle(h);if(e is not{IsValid:true})return null;
            bool hero=e.As<CCitadelPlayerPawn>() is not null;
            byte type=System.Runtime.InteropServices.Marshal.ReadByte(e.Handle,0x2f1);bool lane=type is 1 or 2;
            int? state=lane?System.Runtime.InteropServices.Marshal.ReadInt32(e.Handle,0xc40):null;
            return new Bot.Utility.ValveReplica.ValveMemoryEntry(h,e.TeamNum,e.Position,e.IsAlive,e.As<CAI_BaseNPC>()?.IsDormant??false,
                hero?Bot.Utility.ValveReplica.ValveUnitKind.Hero:Bot.Utility.ValveReplica.ValveUnitKind.Trooper,CandidateStates(e)){LaneStructure=lane,StructureState=state};
        }catch(Exception){return null;}
    }
    // N5_REPLICA_CONTROL enemy host (n6): builds the replica's perception from PUBLIC state only (entity positions, alive, team, dormant,
    // modifier states, lane-structure bytes) and our own LOS probe. The sightings map is the replica's own; Valve's enemy memory is never read.
    private void ReplicaEnemyStep(uint handle,uint life,int tick,CCitadelPlayerPawn pawn,CFrame c)
    {
        var d=ValveDifficulty.ForNativeNameOrNull(pawn.BotDifficulty?.ToString())??ValveDifficulty.Easy;
        float now=GlobalVars.CurTime;int team=pawn.TeamNum;
        Func<uint,bool?>? los=null;var losErrors=new List<string>();var store=new Dictionary<uint,NativePickLos.Detail>();bool losBuilt=false;
        Func<uint,bool?>? Los(){if(!losBuilt){losBuilt=true;try{los=PickLosFor(pawn,c.Native,losErrors,store);}catch{los=null;}}return los;}
        IReadOnlyList<Bot.Utility.ValveReplica.ValveMemoryEntry>? Perception()
        {
            var see=Los();if(see is null)return null;                                  // no probe: the picker cannot rank, so it fails closed (null = native free)
            var seen=ReplicaControl.Sightings(handle,life,now);var origin=pawn.Position;float range=c.Native.PickRange??float.MaxValue;
            foreach(var h in ReplicaCandidateHandles(tick,team))
            {
                var e=CBaseEntity.FromHandle(h);if(e is not{IsValid:true,IsAlive:true}||System.Numerics.Vector3.Distance(e.Position,origin)>range)continue;
                if(see(h)==true)seen[h]=now;
            }
            return Bot.Utility.ValveReplica.ValveMemoryResolve.Entries(seen.Select(kv=>(kv.Key,kv.Value)).ToList(),now,Bot.Utility.ValveReplica.ValveBrainData.SeenGracePeriod,ResolveOne);
        }
        ReplicaControl.StepEnemy(handle,life,now,c.Alive,pawn.EyePosition,team,d,c.Obscured,Perception,ResolveOne,h=>Los() is{} f?f(h):null,pawn.Position);   // the probe context is built lazily, only at a re-pick
    }
    // Enemy-team handles the replica may perceive: the public trooper and hero census plus the lane structures.
    private IEnumerable<uint> ReplicaCandidateHandles(int tick,int team)
    {
        foreach(var u in TroopersAt(tick))if(u.Team!=team&&!u.Dormant)yield return u.Handle;
        foreach(int category in HostStructureCategories)
        foreach(var entity in category==NativeCandidateInventory.Guardian
            ?NativeCandidateInventory.For(category).Concat(NativeCandidateInventory.For(NativeCandidateInventory.Trooper).Where(e=>e.Schema is Schema.CNPC_TrooperBoss)).DistinctBy(e=>e.EntityHandle)
            :NativeCandidateInventory.For(category))
            if(entity.IsValid&&entity.TeamNum is 2 or 3&&entity.TeamNum!=team)yield return entity.EntityHandle;
    }
    private static Func<uint,bool?>? PickLosFor(CCitadelPlayerPawn pawn,ValveNativeFields native,List<string> errors,Dictionary<uint,NativePickLos.Detail> store)
    {
        var c=NativePickLos.Build(pawn,native.PickRange,errors);if(c is null)return null;
        return h=>
        {
            if(store.TryGetValue(h,out var d))return d.Pass;
            var e=CBaseEntity.FromHandle(h);if(e is not{IsValid:true}){store[h]=new(null,"Unresolved",null,null,null,null,null,"NoEntity");return null;}
            byte type=System.Runtime.InteropServices.Marshal.ReadByte(e.Handle,0x2f1);
            d=NativePickLos.Test(c,e,type is 1 or 2);store[h]=d;NativePickLos.NoteStored(d,pawn.EntityHandle);return d.Pass;
        };
    }
    private static Bot.Utility.ValveReplica.ValveCandidateStates? CandidateStates(CBaseEntity e)
    {
        var m=e.ModifierProp;if(m is null)return null;
        return new(m.HasModifierState(EModifierState.NoTarget),m.HasModifierState(EModifierState.InvisibleToEnemy),m.HasModifierState(EModifierState.Invulnerable),
            m.HasModifierState(EModifierState.NpcTargetableWhileInvulnerable),m.HasModifierState(EModifierState.IgnoredByNpcTargeting),
            m.HasModifierState(EModifierState.IsAsleep),m.HasModifierState(EModifierState.Obscured));
    }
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
        // n7 (n1 18:4x / n8 19:28): N7_VALVE_EXACT_LANE_PATHS=1 (default OFF) hosts the EXACT lane_marker_path table (6883 map copy)
        // in place of the lane-selected centerline SUBSTITUTE.
        if(ExactLanePaths)return _host=Bot.Utility.ValveReplica.ValveReplayHost.FromExactLaneTable();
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
        foreach(var h in BotOwnership.Snapshot().Concat(ObserveFixture.Handles).Concat(ObserveFixture.ReferenceSeats).Distinct())
        {
            var p=CBaseEntity.FromHandle<CCitadelPlayerPawn>(h);if(p is not{IsValid:true})continue;
            list.Add(new(h,p.TeamNum,p.IsAlive,p.Position,p.Controller is{} c?(int)c.AssignedLane:null));
        }
        _hostHeroesTick=tick;return _hostHeroes=list;
    }
    // n6 (n2 16:52): in EXACT mode the live HOST also uses Valve's own base points (GameRules +0x100 / +0x104 entity, n4's
    // NativeFieldReader.ValveBase) for the DEFEND_BASE census and the Director front, not only the attack leash. A team whose
    // read fails keeps the host's Patron (the error is in exactInputs.errors). FAIR mode passes none (unchanged).
    static float[]? A(System.Numerics.Vector3? v)=>v is{} x?new[]{x.X,x.Y,x.Z}:null;
    internal static float[]? AlongFront(System.Numerics.Vector3? p,System.Numerics.Vector3? front)
    {
        if(p is not{} a||front is not{} f)return null;
        float dx=f.X-a.X,dy=f.Y-a.Y,l=MathF.Sqrt(dx*dx+dy*dy);
        return l>0&&float.IsFinite(l)?new[]{dx/l,dy/l,0f}:null;
    }
    // Rules 02 / 14 (n2 17:46): hosted from the takeover byte (m_pBot +0x4ba0). Only the safe direction is decoded: NOT taken
    // over -> brain not disabled and no support-ally takeover (false). Taken over -> Unknown (0x841270's other terms are undecoded).
    static bool? NotTakenOver(ValveNativeFields n)=>n.Skipped is null&&n.Takeover==false?false:null;
    // RULE 17 DERIVED (n8 18:55): not late AND the Director's idol assignment (derived: each alive idol's nearest candidate within
    // 4500 u) is this pawn AND the idol projects on the nav mesh. No alive idol -> FALSE exactly. Idols = CCitadelItemPickupIdol
    // entities (public); candidates = the observed bots (all players in observe runs); late = game time > late-game ConVar x 360.
    // RULE 13 hosted (n8 I-3): holding (class C, t-1) + the CCitadelIdolReturnTrigger sites (m_bDisabled; public) + ONE nav
    // projection of the nearest site's origin + 32 u.
    private bool? ReturnIdolHosted(CCitadelPlayerPawn pawn,CFrame cu)
    {
        try
        {
            var sites=new List<Bot.Utility.ValveReplica.ValveReturnSite>();
            foreach(var t in GameEntities.OfType<Schema.CCitadelIdolReturnTrigger>()){var e=t.Entity;if(e is{IsValid:true})sites.Add(new(e.EntityHandle,e.Position,t.m_bDisabled));}
            return Bot.Utility.ValveReplica.ValveReturnIdol.Decide(cu.HoldingIdol,sites,cu.Position,p=>NavProjection.Projects(p,pawn,Bot.Utility.ValveReplica.ValveZiplineFinder.ReachMaxDistance));
        }
        catch{return null;}
    }
    // RULE 17 map (n8 19:41 / 19:43): the Director's idol assignment, cleared and rebuilt at tick % interval == 6
    // (citadel_bot_team_sensing_tick_interval), held between rebuilds.
    private Bot.Utility.ValveReplica.ValveIdolAssignmentMap? _idolMap;private bool _idolMapBroken;
    private List<Bot.Utility.ValveReplica.ValveIdol> _idolsNow=new();
    // tip19f (n1 / n5 157: GameStateIdol 1.45 ms per frame): the map reads players and idols ONLY on a rebuild tick
    // (ValveIdolAssignmentMap.Observe returns before using them otherwise), so they are built only then; the idol list is built
    // on demand once per tick for the rows that need it. Same map, same rows. IdentityCheck runs the OLD every-frame path on a
    // shadow map and compares the decisions for every player.
    private List<Bot.Utility.ValveReplica.ValveIdol> IdolsNow(int tick)
    {
        if(_idolsTick==tick)return _idolsNow;
        var list=new List<Bot.Utility.ValveReplica.ValveIdol>();
        foreach(var i in GameEntities.OfType<Schema.CCitadelItemPickupIdol>()){var e=i.Entity;if(e is{IsValid:true})list.Add(new(e.EntityHandle,e.Position,true));}
        _idolsTick=tick;return _idolsNow=list;
    }
    private int _idolsTick=-1;
    private static readonly Bot.Utility.ValveReplica.ValveIdolPlayer[] NoPlayers=[];
    private static readonly Bot.Utility.ValveReplica.ValveIdol[] NoIdols=[];
    private Bot.Utility.ValveReplica.ValveIdolAssignmentMap? _idolMapOld;
    private List<Bot.Utility.ValveReplica.ValveIdolPlayer> IdolPlayers()
    {
        var players=new List<Bot.Utility.ValveReplica.ValveIdolPlayer>();
        foreach(var c in Players.GetAllControllers())
        {
            if(c is not CCitadelPlayerController cc)continue;
            var hp=cc.GetHeroPawn();if(hp is not{IsValid:true})continue;
            players.Add(new(cc.Slot,hp.EntityHandle,cc.TeamNum,hp.IsAlive,hp.Position));   // controller team (n8: pawn's only if no controller)
        }
        return players;
    }
    private void IdolMapObserve(int tick)
    {
        if(_idolMapBroken)return;
        _idolMap??=new();
        int? iv=CV("citadel_bot_team_sensing_tick_interval");
        bool rebuild=iv is int v&&Bot.Utility.ValveReplica.ValveIdolAssignmentMap.IsRebuildTick(tick,v);
        IReadOnlyList<Bot.Utility.ValveReplica.ValveIdolPlayer> players=rebuild?IdolPlayers():NoPlayers;
        IReadOnlyList<Bot.Utility.ValveReplica.ValveIdol> idols=rebuild?IdolsNow(tick):NoIdols;
        _idolMap.Observe(tick,iv,players,idols);
        if(IdentityCheck)
        {
            _idolMapOld??=new();var allPlayers=IdolPlayers();
            _idolMapOld.Observe(tick,iv,allPlayers,IdolsNow(tick));
            bool same=_idolMapOld.Reason==_idolMap.Reason;
            foreach(var p in allPlayers)same&=_idolMapOld.Decide(p.Pawn)==_idolMap.Decide(p.Pawn)&&_idolMapOld.Entry(p.Pawn)==_idolMap.Entry(p.Pawn);
            ObserverProfile.Identity(same);
        }
    }
    // SAFESPOT unit world (n8 19:51 / 19:53), EXACT inputs only (the queries read true positions = ORACLE for unseen enemies,
    // so FAIR keeps the tagged substitute). Heroes, troopers, neutrals, bosses (guardians / walkers / barracks / patron) and
    // buildings, with health, world AABB, NO_INVIS (enemy InvisibleToEnemy) and NO_DORMANT_NEUTRALS. Cached per tick.
    private List<Bot.Utility.ValveReplica.ValveThreatUnit>? _spotUnits;private int _spotUnitsTick=-1;
    static Bot.Utility.ValveReplica.ValveThreatUnit Threat(CBaseEntity e,Bot.Utility.ValveReplica.ValveSpotKind k,bool? invisible=false,bool? dormant=false)
    {
        var c=e.Collision;
        return new(e.EntityHandle,e.TeamNum,e.Health,e.Position,c?.WorldMins,c?.WorldMaxs,k,e.IsAlive&&e.Health>0,invisible,dormant);
    }
    private IReadOnlyList<Bot.Utility.ValveReplica.ValveThreatUnit> SpotUnits(int tick)
    {
        if(tick==_spotUnitsTick&&_spotUnits is not null)return _spotUnits;
        var l=new List<Bot.Utility.ValveReplica.ValveThreatUnit>();
        foreach(var h in Entities.ByClass<CCitadelPlayerPawn>())if(h is{IsValid:true})l.Add(Threat(h,Bot.Utility.ValveReplica.ValveSpotKind.Hero,NativeObserveExtras.ModState(h,EModifierState.InvisibleToEnemy)));
        foreach(var t in Entities.ByClass<CNPC_Trooper>())if(t is{IsValid:true})l.Add(Threat(t,Bot.Utility.ValveReplica.ValveSpotKind.Trooper));
        foreach(var n in GameEntities.OfType<Schema.CNPC_TrooperNeutral>()){var e=n.Entity;if(e is{IsValid:true})l.Add(Threat(e,Bot.Utility.ValveReplica.ValveSpotKind.Neutral,false,CBaseEntity.FromHandle<CNPC_Trooper>(e.EntityHandle)?.IsDormant));}
        foreach(int k in new[]{0,1,2,3})foreach(var e in StructureIdentityInventory.For(k))if(e is{IsValid:true})l.Add(Threat(e,Bot.Utility.ValveReplica.ValveSpotKind.Boss));
        foreach(var e in Entities.ByDesignerName("destroyable_building"))if(e is{IsValid:true})l.Add(Threat(e,Bot.Utility.ValveReplica.ValveSpotKind.Building));
        _spotUnitsTick=tick;return _spotUnits=l;
    }
    private Bot.Utility.ValveReplica.ValveSafeSpotWorld? SpotWorld(CCitadelPlayerPawn pawn,int tick,Bot.Utility.ValveReplica.ValveInputMode mode,ValveNativeFields n)
    {
        if(mode!=Bot.Utility.ValveReplica.ValveInputMode.Exact)return null;
        try
        {
            bool? orb=n.OrbTargetHandle is{} oh?oh!=0xffffffffu&&oh!=0&&CBaseEntity.FromHandle(oh) is{IsValid:true}:null;
            return new(pawn.TeamNum,pawn.GetMaxHealth(),SpotUnits(tick)){OrbTargetResolves=orb};
        }
        catch{return null;}
    }
    private bool? RetrieveIdolDerived(CCitadelPlayerPawn pawn,uint self,int tick)
    {
        try
        {
            // n8 19:41 / 19:43: the map as of the last rebuild tick, not the current nearest.
            // Three-valued AND: late (x 360, n8 13:48) decides FALSE even while the assignment is Unknown.
            bool? notLate=CV("citadel_bot_director_late_game_time_minutes") is{} lateMin?GameRules.GameClock<=lateMin*360f:null;
            if(notLate==false)return false;
            if(_idolMap is null)return null;
            var assigned=_idolMap.Decide(self);
            if(assigned!=true)return assigned;
            if(notLate is null)return null;
            var idols=IdolsNow(GlobalVars.TickCount);
            if(_idolMap.Entry(self) is not{} id||idols.FirstOrDefault(i=>i.Id==id) is not{Alive:true} mine)return null;   // the entry's idol must still be known
            return NavProjection.Projects(mine.Position,pawn,Bot.Utility.ValveReplica.ValveZiplineFinder.ReachMaxDistance);
        }
        catch{return null;}
    }
    // D1 HOSTING (n8 17:58): the zipline-node registry = the CCitadelZipLineNode entities (team, m_iPrimaryLane, position:
    // public map data), cached 5 s; reachability = a nearest-nav projection (Nav.GetNearestPoint, pawn hull, <= 10000 u).
    private List<Bot.Utility.ValveReplica.ValveZipNode>? _zipNodes;private float _zipNodesAt=-1;
    private IReadOnlyList<Bot.Utility.ValveReplica.ValveZipNode>? ZipNodes()
    {
        if(_zipNodes is not null&&GlobalVars.CurTime-_zipNodesAt<1f)return _zipNodes;   // 1 s: node +0x946 can change
        try
        {
            var list=new List<Bot.Utility.ValveReplica.ValveZipNode>();
            foreach(var n in GameEntities.OfType<Schema.CCitadelZipLineNode>())
            {var e=n.Entity;if(e is not{IsValid:true})continue;   // n8 19:34: the gate's node byte IS the schema field m_bDisableZippingToByPlayers
             list.Add(new(e.EntityHandle,e.TeamNum,n.m_iPrimaryLane,e.Position){DisabledForPlayers=n.m_bDisableZippingToByPlayers});}
            _zipNodesAt=GlobalVars.CurTime;return _zipNodes=list.Count==0?null:list;
        }
        catch{_zipNodesAt=GlobalVars.CurTime;return _zipNodes=null;}   // registry unread -> Unknown (not "no node")
    }
    private object ZipFinderReceipt(CCitadelPlayerPawn pawn,ValveNativeFields n)
    {
        var f=ZipFinding(pawn,n);
        return new{node=f.Node?.Id,nodePosition=A(f.Node?.Position),nodeLane=f.Node?.Lane,workingLane=n.WorkingLane,reachable=f.Reachable,f.Note,registry=_zipNodes?.Count};
    }
    static bool? NavProjects(System.Numerics.Vector3 p,CCitadelPlayerPawn pawn)=>NavProjection.Projects(p,pawn,Bot.Utility.ValveReplica.ValveZiplineFinder.ReachMaxDistance);
    // The decoded lane gate (n8 18:47): citadel_active_lane (ConVar.Find), node +0x946, and the pawn's ZiplineIntro (108, OR-mask read).
    private Bot.Utility.ValveReplica.ValveZipFinding ZipFinding(CCitadelPlayerPawn pawn,ValveNativeFields n,System.Numerics.Vector3? at=null)
        =>Bot.Utility.ValveReplica.ValveZiplineFinder.FindGated(ZipNodes(),at??pawn.Position,pawn.TeamNum,n.Skipped is null?n.WorkingLane:null,
            CV("citadel_active_lane"),NativeObserveExtras.ModState(pawn,(EModifierState)108),p=>NavProjects(p,pawn));
    // RULE 11 diagnostic (n2 18:30; n9 discriminator): Deadworks' HasModifierState(UsingZipline = 89) was FALSE on every
    // native ZIPLINING row of 150 / 152 (attach state 3). The enum maps correctly (89). Deadworks reads m_bvEnabledStateMask;
    // Valve's 0xe3cbc0 may read another of the three masks. Log state 89's bit in ALL three (schema, read-only); n8 / the next
    // run decide which one rule 11 uses. Word 89 / 32 = 2, bit 89 % 32 = 25.
    static object? StateBits(CCitadelPlayerPawn pawn,int state)
    {
        try
        {
            if((pawn.Schema as Schema.CBaseEntity)?.m_pModifierProp is not{} mp)return null;
            int w=state/32;uint bit=1u<<(state%32);
            return new{enabled=(mp.m_bvEnabledStateMask[w]&bit)!=0,enabledPredicted=(mp.m_bvEnabledPredictedStateMask[w]&bit)!=0,disabled=(mp.m_bvDisabledStateMask[w]&bit)!=0,
                api=pawn.ModifierProp?.HasModifierState((EModifierState)state)};
        }
        catch(Exception e){return new{error=e.GetType().Name};}
    }
    // Rule 02 EXACT (n8 18:14): the gate 0x841270 from READ values - ConVars through the existing ConVar.Find (null = not
    // registered), the m_pBot gate fields, the takeover byte, and IsBotMatch = Bots.AiEnabled (n8 14:27). The game-mode test
    // 0xa378e0 is true for GameRules +0x134 == 5 or map "start"; its mode ConVar is unnamed, so otherwise it is Unknown.
    static int? CV(string n){try{return ConVar.Find(n)?.GetInt();}catch{return null;}}
    static bool? BrainDisabledGate(ValveNativeFields n)
    {
        if(n.Skipped is not null)return null;
        bool? mode=Server.MapName=="start"||NativeFieldReader.GameRulesInt(0x134)==5?true:null;
        return Bot.Utility.ValveReplica.ValveBrainDisabledGate.Evaluate(new()
        {
            ForceSchedule=CV("citadel_bot_brain_force_schedule"),Takeover=n.Takeover,
            SlotDebugConVars=Bot.Utility.ValveReplica.ValveBrainDisabledGate.SlotDebugNames.ToDictionary(x=>x,x=>CV(x)),
            Field4ac0=n.Gate4ac0,Field4aa8=n.Gate4aa8,Field4be0=n.Gate4be0,
            Handle4940Resolves=n.Gate4940 is{} h?CBaseEntity.FromHandle(h) is{IsValid:true}:null,Counter4948=n.Gate4948,
            TestConVars=Bot.Utility.ValveReplica.ValveBrainDisabledGate.TestNames.ToDictionary(x=>x,x=>CV(x)),
            IsBotMatch=Bots.AiEnabled,GameModeTest=mode,OneOnOneMatch=CV("citadel_one_on_one_match"),
        });
    }
    // Rule 03 EXACT (n8 18:19): Valve's own m_eGameState (GameRules +0xfc) through the schema: the citadel_gamerules proxy's
    // m_pGameRules. Not Deadworks' GameRules.GameState enum (run 150: 7 where Valve was in PreGameWait = 6).
    // tip19f: the game state is global for the frame (nothing simulates inside our callback), so it is read ONCE per tick
    // (the designer-name search walked the entity list per bot). IdentityCheck re-reads it and compares.
    static int _gameStateTick=-1;static int? _gameState;
    static int? NativeGameState()
    {
        int t=GlobalVars.TickCount;
        if(t!=_gameStateTick){_gameState=NativeGameStateFresh();_gameStateTick=t;}
        else if(IdentityCheck)ObserverProfile.Identity(NativeGameStateFresh()==_gameState);
        return _gameState;
    }
    static int? NativeGameStateFresh()
    {
        try{return Entities.ByDesignerName("citadel_gamerules").FirstOrDefault(e=>e is{IsValid:true})?.Schema is Schema.CCitadelGameRulesProxy px&&px.m_pGameRules is{} gr?(int)gr.m_eGameState:null;}
        catch{return null;}
    }
    // Rule 01 (n2 17:46): the test-mode ConVar, read through the EXISTING ConVar.Find once n8 resolves its NAME. Unresolved -> Unknown.
    internal static readonly string? TestModeConVarName="citadel_bot_brain_force_schedule";   // n8 18:14: rule 01 (>= 0 -> test), default -1
    static int? TestModeConVarValue(){try{return TestModeConVarName is{} n&&ConVar.Find(n) is{} c?c.GetInt():null;}catch{return null;}}
    static readonly string? BuildTip=typeof(NativeBrainObserver).Assembly.GetCustomAttributes(typeof(System.Reflection.AssemblyMetadataAttribute),false)
        .Cast<System.Reflection.AssemblyMetadataAttribute>().FirstOrDefault(a=>a.Key=="N5BuildTip")?.Value;
    static object Merge(object row,Dictionary<string,object?> contract)
    {
        var o=System.Text.Json.JsonSerializer.SerializeToNode(row)!.AsObject();
        foreach(var kv in contract)o[kv.Key]=System.Text.Json.JsonSerializer.SerializeToNode(kv.Value);
        return o;
    }
    // Every ladder input with its HONEST provenance (n9's vocabulary). API reads of the live game = native-read; our own
    // computations = derived (from the inputs they use); our recorded lane polylines and every fallback = substitute.
    // n1 18:2x: a field READ but never STORED fails the row contract, and the FIRST such row is announced loudly once.
    private static bool _notStoredAnnounced;
    private static IReadOnlyList<string> NotStoredOnce(ValveNativeFields native)
    {
        var lost=native.NotStored();
        if(lost.Count>0&&!_notStoredAnnounced)
        {
            _notStoredAnnounced=true;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_ROW_CONTRACT_VIOLATION",new{tick=GlobalVars.TickCount,notStored=lost,
                scope="native fields read (no skip, no error) but null in the stored record: a lost store; every such row fails the contract"});
        }
        return lost;
    }
    private Dictionary<string,object?> RowContract(CCitadelPlayerPawn pawn,uint handle,int tick,int? brainLane,Bot.Utility.ValveReplica.ValveInputMode mode,
        ValveNativeFields native,System.Numerics.Vector3? exactHome,System.Numerics.Vector3? exactBase,List<string> exactErrors,ValveShadowResult shadow,
        Bot.Utility.ValveReplica.ValveReplayHosted? hosted,int? task,uint? enemy,CBaseEntity? e2,bool respawnFrame=false)
    {
        var N=Bot.Utility.ValveReplica.ValveProvenance.NativeRead;var D=Bot.Utility.ValveReplica.ValveProvenance.Derived;var S=Bot.Utility.ValveReplica.ValveProvenance.Substitute;var C=Bot.Utility.ValveReplica.ValveProvenance.CapturedRow;
        bool exact=mode==Bot.Utility.ValveReplica.ValveInputMode.Exact;
        (bool P,bool L,bool R) bwc=_bwChanged.TryGetValue(handle,out var bw0)?bw0:(true,true,true);   // brain words changed t-1 -> t (unknown t-1 counts as changed)
        var home=exact&&exactHome is not null?(exactHome,N,null as string):(HomeFor0(pawn.TeamNum),S,exact?"GameRules home read failed: "+string.Join(";",exactErrors):"FAIR mode: spawn centroid");
        var bse=exact&&exactBase is not null?(exactBase,N,null as string):(OwnPatron(pawn.TeamNum),S,exact?"GameRules base read failed: "+string.Join(";",exactErrors):"FAIR mode: own Patron");
        var mods=pawn.ModifierProp;
        var inputs=new List<Bot.Utility.ValveReplica.ValveInputRecord>
        {
            new("alive",pawn.IsAlive,N),new("health",pawn.Health,N),new("maxHealth",pawn.GetMaxHealth(),N),new("gameState",NativeGameState(),NativeGameState() is null?S:N,null,"schema CCitadelGameRules.m_eGameState via the citadel_gamerules proxy"),
            new("difficulty",pawn.BotDifficulty?.ToString(),N),new("position",A(pawn.Position),N),
            new("inFountain",NativeObserveExtras.ModState(pawn,EModifierState.InFountain),N),new("usingZipline",NativeObserveExtras.ModState(pawn,EModifierState.UsingZipline),N),
            new("holdingIdol",NativeObserveExtras.ModState(pawn,EModifierState.HoldingIdol),N),
            new("enemy",enemy,N),new("enemyAlive",e2 is{IsValid:true,IsAlive:true},N),new("enemyIsPlayer",e2!=null&&CBaseEntity.FromHandle<CCitadelPlayerPawn>(e2.EntityHandle)!=null,N),
            new("enemyPosition",A(e2?.Position),N),
            // n2 20:23: a respawn-frame row (dead at t-1, alive at t) is BASELINE-NOT-ESTABLISHED until the respawn order is decoded.
            respawnFrame?new("respawnFrame",true,S,null,"respawn frame: life-state read order not decoded (n2 20:23) -> BNE"):new("respawnFrame",false,N,null,"not a respawn frame"),
            native.PendingAbility is not null&&native.Skipped is null
                ?(bwc.P?new("pendingAbility",native.PendingAbility,S,null,"brain +0x1890 changed t-1 -> t (or t-1 unknown): BNE (n2 05:39, n8 P2 same-think write)")
                    :new("pendingAbility",native.PendingAbility,N,null,"brain +0x1890; unchanged from t-1"))
                :new("pendingAbility",null,S,null,"not read: "+(native.Skipped??string.Join(";",native.Errors))),
            new("home",A(home.Item1),home.Item2,null,home.Item3),new("base",A(bse.Item1),bse.Item2,null,bse.Item3),
            new("homeDistance2D",Bot.Utility.ValveReplica.ValveHomeSubstitute.DistanceToHome2D(pawn.Position,home.Item1),D,["home","position"]),
            native.Skipped is null&&native.Reevaluate is not null?(bwc.R?new("reevaluate",native.Reevaluate,S,null,"brain +0x1898 changed t-1 -> t (or t-1 unknown): BNE (n2 05:39)"):new("reevaluate",native.Reevaluate,N,null,"brain +0x1898 (rule 05); unchanged from t-1")):new("reevaluate",null,S,null,"not read: "+(native.Skipped??string.Join(";",native.Errors))),
            native.Skipped is null&&native.WorkingLane is not null?new("workingLane",native.WorkingLane,N,null,"m_pBot +0x4990"):new("workingLane",null,S,null,"not read: "+(native.Skipped??string.Join(";",native.Errors))),
            native.Skipped is null&&native.AssignedLane is not null?new("assignedLane",native.AssignedLane,N,null,"m_pBot +0x4994"):new("assignedLane",null,S,null,"not read: "+(native.Skipped??string.Join(";",native.Errors))),
            native.Skipped is null&&native.RecentDamage is not null?new("recentDamage",native.RecentDamage,N,null,"m_pBot +0x4a98"):new("recentDamage",null,S,null,"not read: "+(native.Skipped??string.Join(";",native.Errors))),
            native.Skipped is null&&native.NextRollTime is not null?new("nextRollTime",native.NextRollTime,N,null,"m_pBot +0x4a9c"):new("nextRollTime",null,S,null,"not read: "+(native.Skipped??string.Join(";",native.Errors))),
            native.Skipped is null&&native.UnseenA is not null?new("unseenA",native.UnseenA,N,null,"m_pBot +0x4aa0"):new("unseenA",null,S,null,"not read: "+(native.Skipped??string.Join(";",native.Errors))),
            native.Skipped is null&&native.UnseenB is not null?new("unseenB",native.UnseenB,N,null,"m_pBot +0x4aa1"):new("unseenB",null,S,null,"not read: "+(native.Skipped??string.Join(";",native.Errors))),
            native.Skipped is null&&native.Conditions is not null?new("conditions",native.Conditions,N,null,"schema CAI_BaseNPC.m_Conditions (4 x u32)"):new("conditions",null,S,null,"not read: "+(native.Skipped??string.Join(";",native.Errors))),
            native.Skipped is null&&native.SeeEnemy is not null?new("seeEnemy",native.SeeEnemy,D,["conditions"],"bit 5 of m_Conditions (current enemy only)"):new("seeEnemy",null,S,null,"conditions not read"),
            native.Skipped is null&&native.LaneObjective is not null?new("laneObjective",native.LaneObjective,N,null,"m_pBot +0x4998 (rule 16)"):new("laneObjective",null,S,null,"not read: "+(native.Skipped??string.Join(";",native.Errors))),
            native.Skipped is null&&native.LastLaneChangeTime is not null?new("lastLaneChangeTime",native.LastLaneChangeTime,N,null,"m_pBot +0x4988 (GameTime)"):new("lastLaneChangeTime",null,S,null,"not read: "+(native.Skipped??string.Join(";",native.Errors))),
            new("lane",brainLane??(pawn.Controller is{} c?(int)c.AssignedLane:null),N,null,brainLane is not null?"brain lane":"controller AssignedLane"),
            new("gameClock",GameRules.GameClock,N),
            // n4 2026.11.30 (run 158 abort): safeSpotTests names orbTarget in its FROM list, so the writer needs the input recorded. Without it
            // ValveRowContract.Write threw on EVERY re-selection row and the swallowed exception lost the row (run 158: 0 reselect rows).
            native.Skipped is null&&native.OrbTargetHandle is not null?new("orbTarget",native.OrbTargetHandle,N,null,"m_pBot +0x4af8 (raw handle; SafeSpot orb input)"):new("orbTarget",null,S,null,"not read: "+(native.Skipped??string.Join(";",native.Errors))),
            ZipNodes() is{} zn?new("ziplineNodes",zn.Count,N,null,"zipline node table (n6 D1 cache), rule 12 finder"):new("ziplineNodes",null,S,null,"zipline node table not read"),
            new("structureEntities",_hostStructures.Count,N,null,"WorldSnapshot categories via the API"),
            new("structures",_hostStructures.Count,D,["structureEntities"],"role = our NativeTargetFacts classifier"),
            new("heroes",_hostHeroes.Count,N),new("troopers",_troopers.Count,N),
            // n9 / n2 20:33: the label follows the geometry the host ACTUALLY uses; the agreement test (FlagRequires) checks it
            // against N7_VALVE_EXACT_LANE_PATHS.
            Host()?.LaneProvenance==Bot.Utility.ValveReplica.ValveLanePathTable.Provenance
                ?new("laneNodes",Bot.Utility.ValveReplica.ValveLanePathTable.Paths.Length,N,null,"EXACT lane_marker_path table from the 6883 map copy (n7 77f25c5 / 7377d39): "+Bot.Utility.ValveReplica.ValveLanePathTable.Provenance)
                :new("laneNodes",LaneGeometryCatalog.Current.Count,S,null,"lane-selected.json centerlines; Valve's lane node table (0xc3f1a0) is not read"),
            new("ownFront",A(hosted?.OwnFront),D,["structures","base","gameClock","laneNodes"]),
            new("enemyFront",A(hosted?.EnemyFront),D,["structures","base","gameClock","laneNodes"]),
            new("defendBase",hosted?.DefendBase,D,["heroes","troopers","base"]),
            hosted?.Note?.Contains("SafeSpotInterpreted")==true
                // n2 20:20 RELABEL: n8's 20:06 SafeSpot corrections are not in this build, so the tests are Interpreted, not Exact.
                ?new("safeSpotTests","Interpreted",D,["heroes","troopers","structures","ownFront","base","orbTarget"],"Interpreted: n8 19:51 / 19:53 score and masks WITHOUT the 20:06 corrections; z band, objective test and lane-structure count INTERPRETED (agreement)")
                :new("safeSpotTests","AllPass",S,null,"FAIR mode (the queries read true positions = ORACLE) or no unit world: the host passes every sample"),
            // Split (a): with the captured stand, LaneGoal depends ONLY on Valve's G1 and the position (no laneNodes / SafeSpot).
            // n2 05:33 ruling (b): G1 is Valve's OUTPUT of the same decision, never an input the replica read natively.
            new("stand",A(native.TargetSlot),native.TargetSlot is null?S:C,null,"valve-output: brain +0x1714 G1 (split-a conditional), read on the re-selection tick"),
            hosted?.Note?.Contains("StandCaptured")==true
                ?new("laneGoal",hosted?.LaneGoal,D,["stand","position"])
                :new("laneGoal",hosted?.LaneGoal,D,["ownFront","enemyFront","position","laneNodes","base","safeSpotTests"]),
            new("flagF",hosted?.FlagF,D,["enemyFront","structures"]),new("defendLane",hosted?.DefendLane,D,["flagF","heroes"]),
        };
        var picked=shadow.Strict.Schedule;
        float[]? goal=picked switch
        {
            Bot.Utility.ValveReplica.ValveSchedule.BotPushLane or Bot.Utility.ValveReplica.ValveSchedule.BotDefendObjective=>A(hosted?.Stand),
            Bot.Utility.ValveReplica.ValveSchedule.BotRetreatWalk or Bot.Utility.ValveReplica.ValveSchedule.BotRetreatZipline=>A(home.Item1),
            _=>null,
        };
        return Bot.Utility.ValveReplica.ValveRowContract.Write(new()
        {
            ReplicaCommit=BuildTip,ReplicaGameBuild=NativeFieldReader.ServerVersion,Mode=mode,ReplicaUnknown=shadow.Strict.UnknownSkipped,Inputs=inputs,
            ReplicaTask=Bot.Utility.ValveReplica.ValveRowContract.FirstTask(picked),ReplicaGoal=goal,ReplicaEnemy=shadow.ReplicaEnemy,
            NativeTask=task,NativeEnemy=enemy,NativeGoalSlot=A(native.TargetSlot),NotStored=NotStoredOnce(native),
            FlagRequires=new Dictionary<string,Bot.Utility.ValveReplica.ValveProvenance>{["laneNodes"]=ExactLanePaths?N:S},
        });
    }
    private System.Numerics.Vector3? HomeFor0(int team)=>Home(team);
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
        int tick=GlobalVars.TickCount;long f0=ObserverProfile.Now,t0=f0;
        GameStateProbe(tick);   // pre-registered frame-order probe (n2 19:14), one row per game-state change
        if(ValveReplicaFlag.Enabled){try{IdolMapObserve(tick);}catch{_idolMap=null;_idolMapBroken=true;}}
        ObserverProfile.Add(ObserverProfile.S.GameStateIdol,t0);
        _listsPrev=_listsCur;   // READ ORDER (n2 19:06): class-C census lists from the PREVIOUS frame
        t0=ObserverProfile.Now;try{CrateProbe(tick);}catch{}ObserverProfile.Add(ObserverProfile.S.CrateProbe,t0);   // n8 19:18 / n1: the post-entity-think read-order probe, EVERY frame
        foreach(var handle in BotOwnership.Snapshot().Concat(ObserveFixture.Handles).Concat(ObserveFixture.ReferenceSeats).Distinct()) // owned bots, plus the UNOWNED observe-fixture seats
        {
            long b0=ObserverProfile.Now;_emitStart=0;
            try{Observe(handle,tick);}catch{} // a read failure must never affect the game
            if(ValveAimObserve.Enabled){try{ValveAimObserve.Sample(handle,tick);}catch{}}   // N1_VALVE_AIM_OBSERVE: read-only aim geometry, <= 4 Hz per bot
            if(_emitStart!=0)ObserverProfile.Add(ObserverProfile.S.EmitPath,_emitStart);
            ObserverProfile.Add(ObserverProfile.S.BotTotal,b0);
        }
        t0=ObserverProfile.Now;
        if(ValveReplicaFlag.Enabled){try{_listsCur=(tick,HostHeroes(tick),HostTroopersLean(tick));}catch{_listsCur=null;}}
        ObserverProfile.Add(ObserverProfile.S.ListsCur,t0);
        if(IdentityCheck&&ValveReplicaFlag.Enabled&&_listsCur is{} lc)
        {
            t0=ObserverProfile.Now;
            try{ObserverProfile.Identity(lc.Item3.SequenceEqual(HostTroopers(tick)));}catch{ObserverProfile.Identity(false);}
            ObserverProfile.Add(ObserverProfile.S.IdentityCheck,t0);
        }
        ObserverProfile.Add(ObserverProfile.S.Frame,f0);ObserverProfile.EndFrame(tick);
    }
    // n2 19:47 step (3) PROOF: N4_SAMPLER_IDENTITY_CHECK=1 (default OFF) also builds the OLD list (HostTroopers over the full
    // TroopersAt census) every frame and compares it element by element with the lean one; the count is in sampler-profile.
    internal static readonly bool IdentityCheck=Environment.GetEnvironmentVariable("N4_SAMPLER_IDENTITY_CHECK")=="1";
    // The SAME list HostTroopers(tick) returns (n6 f373861's class-C census, t-1), built without the per-unit lane and the 7
    // CandidateStates modifier reads that HostTroopers discards. Same entities, same order, same filters (valid, alive, health
    // > 0, not dormant; heroes are never dormant), same fields (team, health > 0, position). Reuses this tick's full census
    // when an emitted row already built it.
    private IReadOnlyList<Bot.Utility.ValveReplica.ValveReplayTrooper> HostTroopersLean(int tick)
    {
        if(tick==_troopersTick)return HostTroopers(tick);
        var list=new List<Bot.Utility.ValveReplica.ValveReplayTrooper>(_leanCapacity);
        foreach(var identity in NativeCandidateInventory.For(NativeCandidateInventory.Trooper))
        {
            var t=CBaseEntity.FromHandle<CNPC_Trooper>(identity.EntityHandle);
            if(t is not{IsValid:true}||!t.IsAlive||t.Health<=0||t.IsDormant)continue;
            list.Add(new(t.TeamNum,true,t.Position));
        }
        foreach(var h in Entities.ByClass<CCitadelPlayerPawn>())
            if(h is{IsValid:true,IsAlive:true}&&h.Health>0)list.Add(new(h.TeamNum,true,h.Position));
        _leanCapacity=Math.Max(_leanCapacity,list.Count);return list;
    }
    private int _leanCapacity=64;private long _emitStart;
    // n2 19:13 (P2 / P3 test): the brain words are read EVERY frame; a "brain-words" row is written whenever any of the three
    // changes from the previous frame, carrying both frames' raw values, so the per-frame series is reconstructable exactly.
    private readonly Dictionary<uint,(int Tick,uint Life,int? P,float? L,int? R)> _brainWords=new();
    private readonly Dictionary<uint,(bool P,bool L,bool R)> _bwChanged=new();   // this frame: word differs from t-1 (or t-1 unknown) -> BNE for its readers
    private readonly List<string> _bwErrors=new();   // reused every frame; a row copies it (same JSON)
    private void BrainWordsFrame(uint handle,uint life,int tick,CCitadelPlayerPawn pawn)
    {
        var errors=_bwErrors;errors.Clear();var (p,l,r)=NativeFieldReader.BrainWords(pawn,errors);
        bool had=_brainWords.TryGetValue(handle,out var prev);
        _brainWords[handle]=(tick,life,p,l,r);
        // n2 05:39 (n8 P2): a P2 task write can land in the same think as Select, so a word that changed t-1 -> t cannot be trusted as
        // what Select saw: any decision that reads it is BNE. Only a same-life, adjacent-frame t-1 can show "unchanged".
        bool adj=had&&prev.Life==life&&prev.Tick==tick-1;   // n2 05:55: an equal value across a skipped frame proves nothing
        _bwChanged[handle]=(!adj||prev.P!=p,!adj||prev.L!=l,!adj||prev.R!=r);
        if(had&&prev.Life==life&&prev.P==p&&prev.L==l&&prev.R==r&&errors.Count==0)return;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_BRAIN_OBSERVE",new{@event="brain-words",actor=handle,life,tick,time=GlobalVars.CurTime,
            pendingAbility=p,pendingAbilityRaw=p is{} pv?$"0x{pv:x4}":null,lastAbilityTime=l,reevaluate=r,
            prevTick=had?prev.Tick:(int?)null,prevPendingAbility=had?prev.P:null,prevLastAbilityTime=had?prev.L:null,prevReevaluate=had?prev.R:null,
            errors=errors.Count>0?errors.ToList():null,source="brain +0x1890 / +0x1880 / +0x1898, raw, every frame (written on change)",
            observeOnly=true,policyInput=false,commands=0});
    }
    // READ-ORDER PROBE (n8 19:18, accepted by n2; n1): CCitadelGameRules.m_timeLastSpawnCrates (+0x32c, float GameTime) and
    // m_bNotifiedClientsOfNextCrateSpawn (+0x364, byte), both written in the post-entity-think slot. Read through the existing
    // GameRules.Pointer, version-guarded, read-only, on EVERY simulated frame; null + error on failure, never a default.
    private static readonly List<string> _crateErrors=new();   // reused every frame; a row copies it (same JSON)
    private static void CrateProbe(int tick)
    {
        var errors=_crateErrors;errors.Clear();
        float? last=NativeFieldReader.GameRulesFloat(ValveNativeOffsets.GameRulesTimeLastSpawnCrates,errors);
        int? notified=NativeFieldReader.GameRulesByte(ValveNativeOffsets.GameRulesNotifiedNextCrateSpawn,errors);
        float? idleTimer=NativeFieldReader.GameRulesFloat(ValveNativeOffsets.GameRulesCheckIdleTimerTimestamp,errors);
        float? idleDuration=NativeFieldReader.GameRulesFloat(ValveNativeOffsets.GameRulesCheckIdleTimerDuration,errors);   // n2 19:26   // n8 19:24: 1 Hz restart in GameRules::Think
        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_BRAIN_OBSERVE",new{@event="frame-probe",tick,time=GlobalVars.CurTime,
            curTime=GlobalVars.CurTime,timeLastSpawnCrates=last,notifiedClientsOfNextCrateSpawn=notified,checkIdleTimerTimestamp=idleTimer,checkIdleTimerDuration=idleDuration,errors=errors.Count>0?errors.ToList():null,
            source="CCitadelGameRules +0x32c m_timeLastSpawnCrates / +0x364 m_bNotifiedClientsOfNextCrateSpawn / +0x15f0 m_CheckIdleTimer.m_duration / +0x15f4 m_timestamp via NativeFieldReader (the existing GameRules accessor; n8 19:18)",
            observeOnly=true,policyInput=false,commands=0});
    }
    // The brain entity's own modifier count (n2 19:09; n8 19:08: s = the brain's BONUS_ATTACK_RANGE_PERCENT, else 1.0), through
    // the schema m_pModifierProp and the API's read-only Modifiers enumeration. null when unreadable.
    private static int? BrainModifierCount(CCitadelPlayerPawn pawn)
    {
        try{return pawn.BotBrain is{IsValid:true} b&&b.ModifierProp is{} mp?mp.Modifiers.Count():null;}catch{return null;}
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
            if(!BotOwnership.Contains(handle)&&!ObserveFixture.Lanes.ContainsKey(handle)&&!ObserveFixture.ReferenceSeats.Contains(handle))return;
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
    // READ ORDER (n2 19:04 / 19:06; ValveInputClasses): class B / C inputs come from the PREVIOUS frame (post-think t-1 =
    // the state this tick's think started from), class A from the current one. One buffer per bot.
    private sealed record CFrame(int Tick,bool Alive,float Health,float MaxHealth,System.Numerics.Vector3 Position,int? GameState,
        bool? InFountain,bool? UsingZipline,bool? HoldingIdol,bool? ZipUsable,ValveNativeFields Native,bool? InFriendlyBase=null,bool? Obscured=null);   // n4: D2 Obscured is class C too
    private readonly Dictionary<uint,CFrame> _cPrev=new();
    private (int Tick,IReadOnlyList<Bot.Utility.ValveReplica.ValveReplayHero> Heroes,IReadOnlyList<Bot.Utility.ValveReplica.ValveReplayTrooper> Troopers)? _listsPrev,_listsCur;
    // tip19f: the same reads in the same order, timed per part (n1: profile INSIDE CaptureC).
    private static CFrame CaptureC(CCitadelPlayerPawn pawn,int tick,bool alive)
    {
        long t=ObserverProfile.Now;
        float health=alive?pawn.Health:0;float maxHealth=pawn.GetMaxHealth();var position=pawn.Position;
        ObserverProfile.Add(ObserverProfile.S.C_Basic,t);t=ObserverProfile.Now;
        var gs=NativeGameState();
        ObserverProfile.Add(ObserverProfile.S.C_GameState,t);t=ObserverProfile.Now;
        var inFountain=NativeObserveExtras.ModState(pawn,EModifierState.InFountain);var usingZip=NativeObserveExtras.ModState(pawn,EModifierState.UsingZipline);
        var holding=NativeObserveExtras.ModState(pawn,EModifierState.HoldingIdol);
        ObserverProfile.Add(ObserverProfile.S.C_ModStates,t);t=ObserverProfile.Now;
        var zipUsable=NativeObserveExtras.ZipFacts(pawn).Usable;
        ObserverProfile.Add(ObserverProfile.S.C_ZipFacts,t);t=ObserverProfile.Now;
        var nat=NativeFieldReader.Read(pawn);
        ObserverProfile.Add(ObserverProfile.S.C_Read,t);t=ObserverProfile.Now;
        var friendly=NativeObserveExtras.ModState(pawn,(EModifierState)54);var obscured=NativeObserveExtras.ModState(pawn,EModifierState.Obscured);   // InFriendlyBase 54 (rule 12)
        ObserverProfile.Add(ObserverProfile.S.C_ModStates,t);
        return new(tick,alive,health,maxHealth,position,gs,inFountain,usingZip,holding,zipUsable,nat,friendly,obscured);
    }
    static object CView(CFrame c)=>new{c.Tick,c.Alive,c.Health,c.MaxHealth,position=new[]{c.Position.X,c.Position.Y,c.Position.Z},c.GameState,c.InFountain,c.UsingZipline,c.HoldingIdol,c.ZipUsable,c.InFriendlyBase,
        pendingAbility=c.Native.PendingAbility,reevaluate=c.Native.Reevaluate,takeover=c.Native.TakeoverByte};
    // FRAME-ORDER PROBE (n2 19:14, criterion pre-registered BEFORE data): GameRules::Think (run from CGameRulesGameSystem
    // FrameUpdatePostEntityThink, which also runs Director::Think) writes m_eGameState and its start time. On the FIRST frame
    // our hook sees the state change: lag = readCurTime - stateStartTime. lag 0 = our read is AFTER post-entity think on that
    // frame (Director outputs in row t are post-write; B-prev from row t-1 is proven); lag = 1 tick = BEFORE it; no change
    // frame observed = inconclusive. INTERPRETED: the start time is stamped with that frame's CurTime at the change.
    private int? _lastGameState;
    private void GameStateProbe(int tick)
    {
        var gs=NativeGameState();
        if(gs is null||gs==_lastGameState)return;
        var prev=_lastGameState;_lastGameState=gs;
        if(prev is null)return;   // the first observation is not a change
        float? start=null;try{start=GameRules.GameStateStartTime;}catch{}
        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_BRAIN_OBSERVE",new{@event="gamestate-change",tick,readCurTime=GlobalVars.CurTime,tickInterval=GlobalVars.IntervalPerTick,
            from=prev,to=gs,stateStartTime=start,lag=start is{} st?GlobalVars.CurTime-st:(float?)null,apiState=GameRules.GameState.ToString(),clock=GameRules.GameClock,
            criterion="lag 0 = read AFTER FrameUpdatePostEntityThink (GameRules::Think / Director::Think) on the frame; lag 1 tick = BEFORE",observeOnly=true,commands=0});
    }
    private sealed record PrevFrame(string? Schedule,int? Task,int? TaskStatus,bool? Reevaluate,double ScheduleStart);
    private readonly Dictionary<uint,PrevFrame> _prevFrame=new();
    // TASK_STATUS 4 = TASKSTATUS_COMPLETE (Source CAI TaskStatus_e; INTERPRETED: the enum order is the public SDK's).
    const int TaskStatusComplete=4;
    static string ReselectCause(PrevFrame? p,string? schedule,int? task,double now)
    {
        if(p is null||p.Schedule is null)return "firstObservation";
        if(p.Reevaluate==true)return "reevaluateFlag";                                    // +0x1898 -> COND_BOT_REEVALUATE
        if(p.Schedule=="SCHED_BOT_IDLE"&&now-p.ScheduleStart>=Bot.Utility.ValveReplica.ValveScheduler.IdleWaitSeconds-0.02)return "idleWait2s";
        int last=ValveSchedules.Tasks.TryGetValue(ValveSchedules.FromNative(p.Schedule),out var t)?t.Length-1:-1;
        if(p.Task==last&&p.TaskStatus==TaskStatusComplete)return "scheduleCompleted";
        if(p.Task==last)return "lastTaskEnded";                                            // the last task ended between frames
        return "unknown:interruptOrFailure";                                               // condition bits / failure codes are not read
    }
    private sealed record GoalFollowUp(int Tick,uint Life,string? Schedule,int? Task,uint? Enemy,Bot.Utility.ValveReplica.ValveDifficulty Difficulty,
        Bot.Utility.ValveReplica.ValveShadowObservation Obs,Bot.Utility.ValveReplica.ValveHostInputs Inputs,System.Numerics.Vector3? SameTickStand,
        Bot.Utility.ValveReplica.ValveReplayHost? Host,Bot.Utility.ValveReplica.ValveRandom? Rng);
    private readonly Dictionary<uint,GoalFollowUp> _goalFollowUp=new();
    // The navigator's current path goal (the same read as ReadDelegationState): where Valve's movement is actually headed.
    static System.Numerics.Vector3? PathGoal(CCitadelPlayerPawn pawn)
    {
        try
        {
            if(pawn.BotBrain is{IsValid:true} b&&b.Schema is Schema.CAI_BaseNPC sc&&sc.m_pNavigator?.m_pPath is{} path)
            {var g=path.m_goal.m_goalLocation.m_vWorldSpacePos;if(float.IsFinite(g.X)&&MathF.Abs(g.X)<1e6f&&MathF.Abs(g.Y)<1e6f)return g;}
        }catch{}
        return null;
    }
    // The first frame AFTER a re-selection tick: read +0x1714 again and decide rules 18 / 19 on that G1 with the re-selection
    // tick's other inputs unchanged. Emitted as event="goal-followup" (the reselect row keeps the same-tick read).
    private void GoalFollowUpRow(uint handle,int tick,CCitadelPlayerPawn pawn,bool aliveNow,uint lifeNow)
    {
        if(!_goalFollowUp.TryGetValue(handle,out var f)||tick<=f.Tick)return;
        _goalFollowUp.Remove(handle);
        var next=NativeFieldReader.Read(pawn).TargetSlot;var g1=next is{} n&&n!=System.Numerics.Vector3.Zero?n:(System.Numerics.Vector3?)null;
        var r=Bot.Utility.ValveReplica.ValveHostedThink.Think(f.Difficulty,f.Obs,f.Host,f.Rng,f.Inputs with{CapturedStand=g1},out var h);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_BRAIN_OBSERVE",new{@event="goal-followup",actor=handle,life=f.Life,reselectTick=f.Tick,tick,
            schedule=f.Schedule,task=f.Task,enemy=f.Enemy,goalSlotSameTick=A(f.SameTickStand),goalSlotNextTick=A(g1),
            // PROOF fields (n2 18:04): did +0x1714 change between the two reads, and what is the navigator's path goal now; a
            // death / respawn in between makes the follow-up stale (BASELINE-NOT-ESTABLISHED, never FAIL).
            goalSlotChanged=f.SameTickStand is{} s0&&g1 is{} s1?System.Numerics.Vector3.Distance(s0,s1)>0.01f:(bool?)null,
            pathGoalNextTick=A(PathGoal(pawn)),aliveNext=aliveNow,lifeNext=lifeNow,staleAfterDeath=!aliveNow||lifeNow!=f.Life,
            ticksAfterReselect=tick-f.Tick,
            replicaScheduleCapturedNext=ValveSchedules.NativeName(r.Strict.Schedule),replicaRuleCapturedNext=r.Strict.Rule,replicaUnknownCapturedNext=r.Strict.UnknownSkipped,
            hostedLaneVerdictNext=h?.Verdict?.ToString(),standDistanceNext2D=h?.StandDistance2D,standSource="captured-G1 (+0x1714) read one tick after the re-selection",
            observeOnly=true,policyInput=false,commands=0});
    }
    // n1 / n9 20:32 (157: D2 circular), n2 05:36 break-look: retention's inputs come from the PREVIOUS frame (tick - 1, same life):
    // Valve's enemy and the re-pick deadline / dirty flag as the brain think left them, never row t's enemy (an OUTPUT of this
    // tick's decision). Fed on EVERY frame above ShouldEmit (rows are coalesced); a gap or a new life -> Unknown (BNE).
    private readonly Bot.Utility.ValveReplica.ValveRetentionPrev _retentionPrev=new();
    private void Observe(uint handle,int tick)
    {
        var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(handle);
        if(pawn is not{IsValid:true})return;
        bool alive=pawn.IsAlive;uint life=_sampler.Life(handle,alive);
        if(ValveReplicaFlag.CapturedStand)GoalFollowUpRow(handle,tick,pawn,alive,life);
        string? schedule=null;int? task=null,taskStatus=null;uint? enemy=null;string read="UNKNOWN: native brain unavailable";float? scheduleTimeStarted=null;
        if(pawn.BotBrain is{IsValid:true} brain)
        {
            schedule=brain.Schedule;enemy=brain.Enemy?.EntityHandle;read="OBSERVED: native brain schedule/enemy";
            if(brain.Schema is Schema.CAI_BaseNPC schema)
            {var state=schema.m_Scheduler.m_ScheduleState;task=state.m_nCurTask;taskStatus=(int)state.m_nTaskStatus;read="OBSERVED: native brain schedule/task/enemy";
             try{scheduleTimeStarted=state.m_flTimeStarted.Value;}catch{scheduleTimeStarted=null;}}   // n8: brain +0xe58, schema read-only
        }
        bool reselect=_sampler.Reselected(handle,life,schedule,task,scheduleTimeStarted);
        // RE-SELECTION CAUSE (n2 18:22; n8 18:23): from Valve's state on the PREVIOUS frame (kept every frame).
        _prevFrame.TryGetValue(handle,out var pf);
        string? reselectCause=reselect?ReselectCause(pf,schedule,task,GlobalVars.CurTime):null;
        var pfNow=new PrevFrame(schedule,task,taskStatus,NativeFieldReader.ReevaluateFlag(pawn),
            pf is not null&&pf.Schedule==schedule&&!(task==0&&pf.Task is>0)?pf.ScheduleStart:GlobalVars.CurTime);
        _prevFrame[handle]=pfNow;   // Valve re-selected: the ONLY instants the replica pick is scored
        // ABILITY CHOOSER INPUTS (n1/n8 15:11): at the START of a native USE_ABILITY (its re-selection instant), one row with
        // what the chooser could see: the enemy kind and distance, and per signature slot whether it is ready plus its range.
        if(reselect&&schedule=="SCHED_BOT_USE_ABILITY")AbilityInputs(handle,life,tick,pawn,enemy,schedule,task);
        int? brainLane=NativeBotLane.Read(pawn);
        NativeObserveExtras.Path(handle,life,tick,pawn,schedule,task,brainLane);   // N5_NATIVE_OBSERVE_EXTRA (default OFF; n7)
        NativeObserveExtras.CaptureLaneMarkers();   // once per map (n7 188950d, N5_NATIVE_LANE_MARKERS)
        long w0=ObserverProfile.Now;BrainWordsFrame(handle,life,tick,pawn);ObserverProfile.Add(ObserverProfile.S.BrainWords,w0);   // n2 19:13: every frame, lossless (a row on every change, with t-1 beside it)
        // READ ORDER: capture this frame's class-C state every frame (it is the NEXT tick's t-1), keep the previous one.
        CFrame? cPrevious=null,cNow=null;
        long c0=ObserverProfile.Now;
        if(ValveReplicaFlag.Enabled){_cPrev.TryGetValue(handle,out cPrevious);cNow=CaptureC(pawn,tick,alive);_cPrev[handle]=cNow;}
        ObserverProfile.Add(ObserverProfile.S.CaptureC,c0);
        // RETENTION t-1 (n2 05:36): every frame, BEFORE the emit decision; the source is this frame's post-think capture (cNow.Native).
        Bot.Utility.ValveReplica.ValveRetentionPrev.Entry? prevPick=cNow is null?null:_retentionPrev.Step(handle,tick,life,enemy,cNow.Native.RepickDeadline,cNow.Native.EnemyChoiceDirty);
        // N5_REPLICA_CONTROL (n6): the replica's own scheduler ends its schedule on THIS frame, so the think must run and select
        // even when Valve's brain did not re-select. A cheap peek per frame; the row is written like any think row.
        bool controlDue=ReplicaControlFlag.Enabled&&cNow is{} cc&&ReplicaControl.Due(handle,life,GlobalVars.CurTime,cc.Position,cc.Alive,cc.ZipUsable,cc.HoldingIdol,schedule);
        // n2 R3/R4: the replica's own enemy, stepped on EVERY think frame from its own retention (never Valve's m_hEnemy, +0x1564 or +0x78).
        if(ReplicaControlFlag.Enabled&&cNow is{} cenemy)ReplicaEnemyStep(handle,life,tick,pawn,cenemy);
        // C3: totals are tallied AFTER the replica's enemy for this frame is known.
        if(ReplicaControlFlag.Enabled)ReplicaControl.Tally(handle,life,GlobalVars.CurTime,cNow?.Position??default,schedule,enemy);   // n2 C3: measured control, every frame
        bool emitRow=_sampler.ShouldEmit(handle,tick,new(life,schedule,task,enemy),out bool changed,out long coalesced);
        if(!emitRow&&!controlDue)return;
        _emitStart=ObserverProfile.Now;
        // n8 16:41 native fields, read-only and version-guarded (NativeFieldReader); logged on native re-selection rows.
        // n4 tip19d (same capture, cheaper): on an emitted row the class-C capture of THIS frame (cNow) already holds this exact
        // read: same pawn, same frame, nothing simulated in between. Reused instead of reading twice. IdentityCheck re-reads and
        // compares the two serialised records.
        var native=cNow?.Native??NativeFieldReader.Read(pawn);
        if(IdentityCheck&&cNow is not null)
            ObserverProfile.Identity(System.Text.Json.JsonSerializer.Serialize(native)==System.Text.Json.JsonSerializer.Serialize(NativeFieldReader.Read(pawn,resolvePerGroup:true)));   // tip19f: against the OLD per-group resolution
        var pickLosErrors=new List<string>();
        // n2 18:14: the LIVE enemy-memory read, resolved once per row and shared by the shadow and the log.
        IReadOnlyList<Bot.Utility.ValveReplica.ValveMemoryEntry>? memEntries=null;Func<uint,bool?>? pickLos=null;var losStore=new Dictionary<uint,NativePickLos.Detail>();
        try{memEntries=NativeFieldReader.Refusal is null?ResolveMemory(native):null;pickLos=PickLosFor(pawn,native,pickLosErrors,losStore);}
        catch(Exception ex){pickLosErrors.Add("MemoryResolve:"+ex.GetType().Name);memEntries=null;pickLos=null;}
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
        ValveShadowResult? shadow=null;Bot.Utility.ValveReplica.ValveReplayHosted? hosted=null;string? readOrderSource=null,readOrderLists=null;bool respawnFrameLogged=false;
        if(ValveReplicaFlag.Enabled)
        {
            var e=enemy is{} eh?CBaseEntity.FromHandle(eh):null;
            var mods=pawn.ModifierProp;
            // n2 17:46: an unknown difficulty is Unknown, not Easy: no hosting (the profile-dependent facts stay Unknown).
            var known=ValveDifficulty.ForNativeNameOrNull(pawn.BotDifficulty?.ToString());var difficulty=known??ValveDifficulty.Easy;
            var host=known is null?null:Host();Bot.Utility.ValveReplica.ValveRandom? rng=null;
            if(host is not null&&!_hostRng.TryGetValue(handle,out rng))_hostRng[handle]=rng=new Bot.Utility.ValveReplica.ValveRandom(unchecked((int)handle));
            // class B / C from the previous frame when it IS the previous tick; else the current frame, flagged (readOrderSource).
            var cu=cPrevious is not null&&cPrevious.Tick==tick-1?cPrevious:cNow!;readOrderSource=ReferenceEquals(cu,cPrevious)?"t-1":"noPrevFrame:t";
            // n9 154 interim (44 / 44, P2 < P3 refuted): pendingAbility +0x1890 reproduces Valve from ROW t, so it is held as class A
            // (current frame) until n8 re-reads its writer; every other native field stays class C (t-1).
            // n2 20:04 (n9 156: 612 rows): reevaluate +0x1898 and lastAbilityTime +0x1880 are ALSO class A (row t).
            var cn=cu.Native with{PendingAbility=native.PendingAbility,Reevaluate=native.Reevaluate,LastAbilityTime=native.LastAbilityTime};
            var homeDistUsed=ExactOr(Bot.Utility.ValveReplica.ValveHomeSubstitute.DistanceToHome2D(cu.Position,Home(pawn.TeamNum)),
                mode==Bot.Utility.ValveReplica.ValveInputMode.Exact?Bot.Utility.ValveReplica.ValveHomeSubstitute.DistanceToHome2D(cu.Position,exactHome):null);
            // n6 156 audit (19e): the life / health / modifier / zipline-usable state the think used is ROW t (agrees with Valve:
            // HP thresholds 14 / 14, zip usable 5 / 5, alive 5 / 7, riding 26 / 29), EXCEPT on a respawn frame (dead at t-1, alive
            // at t: Valve still picked IDLE, 2 / 2), where the respawn lands AFTER the think and the whole t-1 state applies.
            bool respawnFrame=cPrevious is{Alive:false}&&cNow is{Alive:true}&&ReferenceEquals(cu,cPrevious);
            // n2 20:23: the respawn exception is NOT a rule until decoded: row t is used, and the row is BNE (respawnFrame substitute).
            var cl=cNow!;respawnFrameLogged=respawnFrame;
            var zfind=ZipFinding(pawn,native,cu.Position);var zf=Bot.Utility.ValveReplica.ValveZiplineFinder.Facts(cl.ZipUsable,zfind);
            Bot.Utility.ValveReplica.ValveShadowObservation obs=new(cl.Alive,cl.Health,cl.MaxHealth,cu.GameState,   // rule 03 EXACT (schema m_eGameState), class C
                cl.InFountain,cl.UsingZipline,cl.HoldingIdol,
                homeDistUsed,e is{IsValid:true},e is{IsValid:true,IsAlive:true},e!=null&&CBaseEntity.FromHandle<CCitadelPlayerPawn>(e.EntityHandle)!=null,e?.Position,
                Bot.Utility.ValveReplica.ValveInputSelect.Pick(mode,exactBase,Bot.Utility.ValveReplica.ValveHomeSubstitute.BaseFor(OwnPatron(pawn.TeamNum))),null)
                {Units=TroopersAt(tick),Native=cn,InputMode=mode,TestModeConVar=TestModeConVarValue(),BrainDisabled=BrainDisabledGate(cn),SupportAlly=NotTakenOver(cn),ZiplineUsable=cl.ZipUsable,Assumed20Zipline=ReplicaControlFlag.Assumed20Zipline,ZiplineNodeFound=zf.NodeFound,ZiplineReachable=zf.Reachable,RetrieveIdol=RetrieveIdolDerived(pawn,handle,tick),ReturnIdolHosted=ReturnIdolHosted(pawn,cu),InFriendlyBase=cl.InFriendlyBase,ZipFromBaseNodeFound=zf.NodeFound,ZipFromBaseEnemyClear=Bot.Utility.ValveReplica.ValveZipFromBase.EnemyClear(e is{IsValid:true},e is{IsValid:true,IsAlive:true},e?.Position,cu.Position),
                    ZipFromBaseProjects=zfind.Node is{} zbn?NavProjection.Projects(new System.Numerics.Vector3(zbn.Position.X,zbn.Position.Y,cu.Position.Z),pawn,Bot.Utility.ValveReplica.ValveZiplineFinder.ReachMaxDistance):null,Eye=pawn.EyePosition,Team=pawn.TeamNum,BotObscured=cl.Obscured,
                 EnemyMemory=memEntries,PickLos=pickLos,BotOrigin=pawn.Position,
                 RetentionPrevFrame=prevPick is not null,
                 CurrentEnemy=prevPick?.Enemy,CurrentEnemyFacts=prevPick?.Enemy is{} cur?ResolveOne(cur):null,RepickDeadline=prevPick?.Deadline,EnemyChoiceDirty=prevPick?.Dirty,Now=GlobalVars.CurTime};   // n7 c5e25ac retention (class A); Obscured: modifier state, class A per n6 ef28372   // D2: the replica's own enemy pick (n7)
            var lp=_listsPrev is{} l0&&l0.Tick==tick-1?l0:(ValueTuple<int,IReadOnlyList<Bot.Utility.ValveReplica.ValveReplayHero>,IReadOnlyList<Bot.Utility.ValveReplica.ValveReplayTrooper>>?)null;
            // N5_REPLICA_CONTROL (n1 06:3x, n9 WorkingLane!=Assigned on 1,151 rows): under control the lane is OUR controller's AssignedLane only; Valve's WorkingLane/LaneObjective/brain lane never feed it.
            bool ctlLane=MetaBot.ReplicaControlFlag.Enabled;
            var hin=new Bot.Utility.ValveReplica.ValveHostInputs(pawn.TeamNum,Bot.Utility.ValveReplica.ValveLaneInput.Choose(ctlLane,MetaBot.ReplicaControlFlag.NativeLaneInput,native.Skipped is null?native.WorkingLane:null,brainLane,pawn.Controller is{} oc0?(int)oc0.AssignedLane:null),cu.Position,GameRules.GameClock,host is null?null:HostStructures(),
                    host is null?null:lp?.Item2??HostHeroes(tick),handle,host is null?null:lp?.Item3??HostTroopers(tick))
                {PendingAbility=native.PendingAbilitySet,   // +0x1890 PROVISIONAL class A (row t), n6 30f2f3d
                 LaneObjective=!ctlLane&&native.Skipped is null?native.LaneObjective:null,BasePoints=ExactBasePoints(mode,exactErrors),
                 SpotWorld=SpotWorld(pawn,tick,mode,native),Reachable=p=>NavProjection.Projects(p,pawn,Bot.Utility.ValveReplica.ValveZiplineFinder.ReachMaxDistance)==true,
                 FrontDrop=ValveReplicaFlag.NativeFrontDrop?NativeFrontDrop.Drop:null};   // objective and working lane = class A (pre-pass): current; rule 12 = n6 ValveZipFromBase (one implementation)
            readOrderLists=lp is null?"noPrevFrame:t":"t-1";
            // Split (a): same-tick captured G1 (+0x1714 read on THIS frame) when the flag is on.
            var standNow=ValveReplicaFlag.CapturedStand&&native.TargetSlot is{} g1&&g1!=System.Numerics.Vector3.Zero?g1:(System.Numerics.Vector3?)null;
            shadow=Bot.Utility.ValveReplica.ValveHostedThink.Think(difficulty,obs,host,rng,hin with{CapturedStand=standNow},out hosted);
            if(controlDue)ReplicaControl.Select(handle,life,tick,GlobalVars.CurTime,pawn.Position,shadow.Value,hosted,Home(pawn.TeamNum),schedule,cl.ZipUsable,cl.HoldingIdol);   // N5_REPLICA_CONTROL: same conditions as the Due peek
            // TIMING (n9 18:03: 112 stale-G1 rows): on a native re-selection, keep these inputs and re-read +0x1714 on the NEXT
            // tick, after Valve's SelectSchedule has written it; the follow-up row carries the captured-stand decision on that G1.
            if(reselect&&ValveReplicaFlag.CapturedStand)_goalFollowUp[handle]=new(tick,life,schedule,task,enemy,difficulty,obs,hin,standNow,host,rng);
        }
        string? replicaSchedule=shadow is{} sh?ValveSchedules.NativeName(sh.Strict.Schedule):null;
        string? replicaScheduleAssumed=shadow is{} sa?ValveSchedules.NativeName(sa.Assumed.Schedule):null;
        var p=pawn.Position;var zx=NativeObserveExtras.ZipFacts(pawn);
        object row=new{@event="think",actor=handle,life,tick,time=GlobalVars.CurTime,clock=GameRules.GameClock,
            team=(int)pawn.TeamNum,lane=pawn.Controller?.AssignedLane,brainLane,alive,schedule,task,taskName=TaskName(schedule,task),taskStatus,enemy,
            hp=alive?pawn.Health:0,maxHp=pawn.GetMaxHealth(),x=p.X,y=p.Y,z=p.Z,changed,coalesced,read,
            reselect,reselectCause,
            reselectEvidence=reselect&&pf is not null?new{prevSchedule=pf.Schedule,prevTask=pf.Task,prevTaskStatus=pf.TaskStatus,prevReevaluate=pf.Reevaluate,prevScheduleAge=GlobalVars.CurTime-pf.ScheduleStart}:null,
            inputMode=Bot.Utility.ValveReplica.ValveInputSelect.Tag(mode),
            exactInputs=mode==Bot.Utility.ValveReplica.ValveInputMode.Exact?new{home=exactHome is{} xh?new[]{xh.X,xh.Y,xh.Z}:null,baseEntityPosition=exactBase is{} xb?new[]{xb.X,xb.Y,xb.Z}:null,
                errors=exactErrors,sources=new{home="offset:GameRules+0x16b8/+0x16c4",baseHandle="offset:GameRules+0x100/+0x104"}}:null,
            // n7: the full condition words on EVERY row (version-guarded via NativeFieldReader), so n9 can confirm the bits.
            conditions=native.Conditions,seeEnemy=native.SeeEnemy,haveEnemyLos=native.HaveEnemyLos,enemyOccluded=native.EnemyOccluded,
            // n8 19:09: the senses' seen list on EVERY row, and whether Valve's enemy is in it (bit 5 is then checked directly).
            seenUnits=native.SeenUnits,timeLastLook=native.TimeLastLook,enemyInSeen=enemy is{} se&&native.SeenUnits is{} su?su.Contains(se):(bool?)null,
            // n2 18:38: hitIsSelf must be 0 on 154. The CUMULATIVE self-hit count is on EVERY row, so a first-row abort check can read it.
            pickLosSelfHits=NativePickLos.SelfHits,
            laneNodesProvenance=reselect?_host?.LaneProvenance:null,
            pickLos=reselect?new{enabled=NativePickLos.Enabled,errors=pickLosErrors,source=NativePickLos.Source}:null,
            // n2 18:14 condition 4: Valve's current enemy must be in the raw list (null when either is absent).
            enemyInMemory=enemy is{} ce&&native.EnemyMemory is{} rm?rm.Any(m=>m.Handle==ce):(bool?)null,enemyMemoryCount=native.EnemyMemory?.Count,
            // Condition 6: the raw list, logged with the replica's filters per entry (gate result and LOS) at re-selection rows.
            // n2 18:31 pick-order test: each entry's rank in the replica's order (dist^2 from the eye, stable; all priorities 0).
            enemyMemory=reselect?native.EnemyMemory?.Select(m=>{var r=memEntries?.FirstOrDefault(x=>x.Handle==m.Handle);
                int? rank=memEntries is{} me&&r is{Position:{} rp}?me.Where(x=>x.Position is not null).Select((x,i)=>(x,i)).OrderBy(z=>System.Numerics.Vector3.DistanceSquared(z.x.Position!.Value,pawn.Position)).ThenBy(z=>z.i).Select(z=>z.x.Handle).ToList().IndexOf(m.Handle):null;
                return new{handle=m.Handle,rank,lastSeen=m.LastSeen,resolved=r is{Handle:not 0},laneStructure=r?.LaneStructure,structureState=r?.StructureState,
                    valid=r is{} rv&&rv.Handle!=0?Bot.Utility.ValveReplica.ValveEnemyPicker.Valid(rv,pawn.TeamNum,NativeObserveExtras.ModState(pawn,EModifierState.Obscured)):null,
                    los=r is{Handle:not 0}?pickLos?.Invoke(m.Handle):null,
                    trace=losStore.TryGetValue(m.Handle,out var td)?new{aim=td.Aim,fraction=td.Fraction,startSolid=td.StartSolid,hit=td.HitHandle,hitClass=td.HitClass,hitIsSelf=td.HitHandle is{} hh?hh==pawn.EntityHandle:(bool?)null,hitToCentre=td.HitDistanceToCentre,boundingRadius=td.BoundingRadius,why=td.Why}:null};}).ToArray():null,
            seenGrace=native.SeenGrace,pickRange=native.PickRange,
            nativeFields=reselect?new{native.ServerVersion,native.Skipped,targetSlot=native.TargetSlot is{} ts?new[]{ts.X,ts.Y,ts.Z}:null,native.PendingAbility,native.Reevaluate,
                native.LastAbilityTime,native.HeldMask,native.PressedMask,native.ZiplineDamagedTime,native.ZiplineAttachState,native.LaneObjective,native.LastLaneChangeTime,native.WorkingLane,native.AssignedLane,native.RecentDamage,native.NextRollTime,native.UnseenA,native.UnseenB,
                conditions=native.Conditions,seeEnemy=native.SeeEnemy,native.Errors,sources=ValveNativeFields.Sources}:null,
            // Scored fields: present ONLY at Valve's re-selection instants (null otherwise).
            replicaSchedule=reselect?replicaSchedule:null,replicaRule=reselect?shadow?.Strict.Rule:null,replicaUnknown=reselect?shadow?.Strict.UnknownSkipped:null,
            replicaScheduleAssumed=reselect?replicaScheduleAssumed:null,replicaRuleAssumed=reselect?shadow?.Assumed.Rule:null,
            // Information only: the replica's pick on this row whether or not Valve re-selected.
            replicaScheduleThink=replicaSchedule,replicaScheduleAssumedThink=replicaScheduleAssumed,
            replicaAssumptions=shadow is null?null:"ValveShadow.AssumptionTable",
            replicaEnemy=shadow?.ReplicaEnemy,replicaEnemyReason=shadow?.ReplicaEnemyReason,
            retentionPrevFrame=reselect?prevPick is not null:(bool?)null,retentionPrevEnemy=reselect?prevPick?.Enemy:null,retentionPrevDeadline=reselect?prevPick?.Deadline:null,retentionPrevDirty=reselect?prevPick?.Dirty:null,
            repickDeadline=reselect?native.RepickDeadline:null,enemyChoiceDirty=reselect?native.EnemyChoiceDirty:null,
            // n2 18:47: the replica's sort key per candidate on every pick (sorted order): priority, dist^2 from the bot, memory index.
            replicaEnemyOrder=reselect?shadow?.EnemyOrder?.Select(k=>new{handle=k.Handle,priority=k.Priority,dist2=k.Dist2,memoryIndex=k.MemoryIndex}).ToArray():null,
            replicaRetreat=shadow is{} sr?new{sr.Retreat.Retreat,sr.Retreat.Reason,sr.Retreat.HealthPercent,sr.Retreat.Threshold}:null,
            // Live hosting, the replay's field names (ValveReplayRow): what the shared host computed for this row.
            hostedLaneGoal=hosted?.LaneGoal,hostedLaneVerdict=hosted?.Verdict?.ToString(),hostedDefendBase=hosted?.DefendBase,hostNote=hosted?.Note,
            // D3 (n7 941f88c): the replica's PRE-snap chooser goal, from the SAME shared host value the replay row writes
            // (run 152: absent on live rows because only ValveReplay wrote it).
            replicaGoalPreSnap=reselect&&hosted?.GoalPreSnap is{} gps?new[]{gps.X,gps.Y,gps.Z}:null,
            // n1 / n8 19:39 (SafeSpot "kept S'" check): the stand centre P (LaneFront, before the lateral and SafeSpot) and the
            // along-front direction d = horizontal unit(enemy front - P). Kept <=> dot(G1 - P, d) == 0 on non-leg rows.
            standP=reselect?A(hosted?.LaneFrontP):null,
            standAlongFrontDir=reselect?AlongFront(hosted?.LaneFrontP,hosted?.EnemyFront):null,
            hostedStandDistance2D=hosted?.StandDistance2D,
            // MWG pair (run 150, 680 rows): Valve's own stand / goal slot (+0x1714, written before LaneGoal's 250 u arrival test)
            // as a DIAGNOSTIC next to the hosted stand. Not fed to STRICT (it is Valve's intermediate, not an input we host).
            valveStandDistance2D=reselect&&native.TargetSlot is{} vs?MathF.Sqrt((vs.X-pawn.Position.X)*(vs.X-pawn.Position.X)+(vs.Y-pawn.Position.Y)*(vs.Y-pawn.Position.Y)):(float?)null,
            pathGoalSameTick=reselect?A(PathGoal(pawn)):null,
            // G1 on EVERY emitted row (not only re-selections), so its write time is visible in the row history (n2 18:04 proof).
            goalSlotRow=A(native.TargetSlot),
            gameStateNative=NativeGameState(),
            // n1 / n2 18:39: Valve's own schedule start (m_ScheduleState.m_flTimeStarted). The true instant is the tick on which it
            // CHANGES. READ-ORDER PROOF: on that row, lag 0 (TimeStarted == CurTime) means we read AFTER Valve's think this tick;
            // a lag of one tick interval means we read before it, on the following tick.
            scheduleTimeStarted,readCurTime=GlobalVars.CurTime,tickInterval=GlobalVars.IntervalPerTick,
            scheduleStartLag=scheduleTimeStarted is{} st?GlobalVars.CurTime-st:(float?)null,
            state89=StateBits(pawn,89),
            frontDrop=ValveReplicaFlag.NativeFrontDrop?NativeFrontDrop.Take():null,   // n1 178: per-drop diagnostics
            zipFinder=ValveReplicaFlag.Enabled?ZipFinderReceipt(pawn,native):null,   // D1 inputs (n8 17:58)   // UsingZipline in each modifier mask (rule 11 diagnostic)   // Valve's m_eGameState (schema; 6 = PreGameWait), rule 03's input
            laneGoalIfValveStand=reselect&&native.TargetSlot is{} vs2?MathF.Sqrt((vs2.X-pawn.Position.X)*(vs2.X-pawn.Position.X)+(vs2.Y-pawn.Position.Y)*(vs2.Y-pawn.Position.Y))>=Bot.Utility.ValveReplica.ValveBrainData.MinLanePathDistance:(bool?)null,hostedFlagF=hosted?.FlagF,hostedDefendLane=hosted?.DefendLane,liveHosted=hosted is not null,
            // DIFFERENTIAL (USER 16:38): at Valve's re-selection, the EXACT captured facts the replica ladder evaluated (after
            // hosting), beside Valve's decision (schedule) and the replica's (replicaSchedule / replicaRule). Unknown inputs are
            // null here and listed in replicaUnknown, so a mismatch can be classed (unavailable input / semantics / defect / draw).
            replicaFacts=reselect?shadow?.StrictFacts:null,idolMap=reselect&&_idolMap is{} im?new{im.Reason,entry=im.Entry(handle),broken=_idolMapBroken}:null,
            // READ ORDER (n2 19:06): which frame each class came from, and the class-C values USED beside the CURRENT raw ones.
            readOrder=reselect&&shadow is not null?new{classBC=readOrderSource,lifeState=respawnFrameLogged?"t:respawnFrame-BNE":"t",lists=readOrderLists,classA="t",used=cPrevious is not null&&readOrderSource=="t-1"?CView(cPrevious):null,current=cNow is null?null:CView(cNow)}:null,
            // N5_NATIVE_OBSERVE_EXTRA (null when OFF): zipline usable / attached and modifier states, by schema name.
            zipAttachState=zx.AttachState,zipDamagedTime=zx.DamagedTime,zipCooldownEnd=zx.CooldownEnd,zipUsable=zx.Usable,
            inFountain=zx.InFountain,usingZipline=zx.UsingZipline,holdingIdol=zx.HoldingIdol,
            // n2 19:13 (tip19c): the three brain words on EVERY emitted think row, not only re-selection rows (P2 / P3 test),
            // with the raw pending word in hex; and the brain entity's modifier count (sight scale s: 0 -> s = 1.0 proven).
            brainWords=new{pendingAbility=native.PendingAbility,pendingAbilityRaw=native.PendingAbility is{} pa?$"0x{pa:x4}":null,lastAbilityTime=native.LastAbilityTime,
                reevaluate=native.Reevaluate,skipped=native.Skipped,errors=native.Errors.Count>0?native.Errors:null,source="brain +0x1890 / +0x1880 / +0x1898 (NativeFieldReader, version-guarded)"},
            brainModifierCount=BrainModifierCount(pawn),
            observeOnly=!ReplicaControlFlag.Enabled,policyInput=ReplicaControlFlag.Enabled,controlSelect=controlDue,commands=0,
            scope="OBSERVE-ONLY native-brain read for the true-Valve reference; no hooks, writes or commands. Field names match N5_ZIPLINE_NATIVE.schedule / N5_NATIVE_TARGET_RECEIPT.enemy."};
        // TIP16 ROW CONTRACT (n2 16:56 / 17:06): on re-selection rows the ONE writer adds n9's required fields + provenance.
        if(reselect&&shadow is{} cs)
        {
            // A writer fault must never lose the re-selection row silently (run 158): the row goes out with the fault named, and step 0 of
            // the comparator fails it through contractViolations.
            try{row=Merge(row,RowContract(pawn,handle,tick,brainLane,mode,native,exactHome,exactBase,exactErrors,cs,hosted,task,enemy,e2:enemy is{} eh2?CBaseEntity.FromHandle(eh2):null,respawnFrame:respawnFrameLogged));}
            catch(Exception ex){row=Merge(row,new Dictionary<string,object?>{["rowContractError"]=ex.GetType().Name+": "+ex.Message,["contractViolations"]=new[]{"RowContractWriterThrew"}});}
        }
        // N1_VALVE_AIM_OBSERVE: Valve's aim output and geometry on the think row (read-only; absent when the flag is off).
        if(ValveAimObserve.Enabled)
        {
            try{row=Merge(row,new Dictionary<string,object?>{["valveAim"]=ValveAimObserve.Read(pawn,enemy)});}
            catch(Exception ex){row=Merge(row,new Dictionary<string,object?>{["valveAimError"]=ex.GetType().Name});}
        }
        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_BRAIN_OBSERVE",row);
    }
}
