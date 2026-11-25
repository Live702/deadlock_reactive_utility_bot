using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;

// Branch-only, opt-in producer. Every native pointer/value is read inside its
// callback; only managed immutable captured data goes to the existing worker.
// COST ESTIMATE ONLY: disabled callbacks do one null-path check. Enabled create/
// delete events archive one bounded identity; terminal hooks do O(1) joins and
// enqueue a closure. Closures allocate per event; JSON/hash work runs on worker.
// Camp catalog is explicit initialization only, <=128x128 spawn joins, no nav.
// No runtime cost/GC acceptance or increase to the shared 028 frame bar claimed.
public sealed class Combat028Producer : N5PluginBase
{
    public override string Name=>"Combat028Producer";
    private static string? Path;
    private static int Sequence,OpponentSequence,CatalogSequence;
    private static Combat028IdentityArchive Archive=new();
    private static readonly Dictionary<uint,string> Roles=new();
    private static readonly HashSet<Combat028Identity> Structures=new(),Combatants=new();
    private static readonly Dictionary<(Combat028Identity Actor,Combat028Identity Target),(string Episode,string? Execution)> Links=new();
    internal static void Register(uint actor,string role){Capture(CBaseEntity.FromHandle(actor));Roles[actor]=role;}
    internal static void BindEpisode(Combat028Identity actor,Combat028Identity target,string episode,string? nativeExecution)
        =>Links[(actor,target)]=(episode,nativeExecution); // explicit producer context, never target inference
    private static (string? Episode,string? Execution) Link(Combat028Identity? a,Combat028Identity? b)
        =>a is {} actor && b is {} target && Links.TryGetValue((actor,target),out var found)?found:(null,null);
    private static string Role(Combat028Identity? id)=>id is {} v?Roles.GetValueOrDefault((uint)(v.index|(v.generation<<14)),"unknown"):"unknown";
    private static Combat028Identity? Capture(CBaseEntity? entity)
    {if(entity is not {IsValid:true})return null;var id=Combat028Identity.FromPacked(entity.EntityHandle);Archive.Observe(id);
        if(entity.Schema is Schema.CNPC_TrooperBoss or Schema.CNPC_Boss_Tier2 or Schema.CNPC_BarrackBoss or Schema.CNPC_Boss_Tier3)Structures.Add(id);
        else if(entity is CCitadelPlayerPawn or CNPC_Trooper || entity.Schema is Schema.CNPC_TrooperNeutral)Combatants.Add(id);
        return id;}
    private static void Emit(Func<int,JsonObject> factory,string channel="episode")
    {
        if(Path==null)return;
        int sequence=channel=="opponent"?++OpponentSequence:channel=="catalog"?++CatalogSequence:++Sequence;string path=Path+(channel=="episode"?"":"-"+channel);
        EvidenceJournalWorker.EnqueueDeferred(path,()=>{
            var record=factory(sequence);record["runtimeProof"]=false;
            string payload=JsonSerializer.Serialize(new{sequence,records=new[]{record}});
            string sha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();
            return (JsonSerializer.Serialize(new{sequence,sha256,payload}),(channel=="episode"?"N5_028_EPISODE_MARKER ":"N5_028_"+channel.ToUpperInvariant()+"_MARKER ")+JsonSerializer.Serialize(new{sequence,sha256}));});
    }
    internal static void OpponentDecision(uint actor,int tick,OpponentDecision decision)
    {
        if(Path==null)return;
        var identity=Combat028Identity.FromPacked(actor);
        Emit(sequence=>new JsonObject{["id"]=$"opponent-{tick}-{actor}",["tick"]=tick,["kind"]="opponent-decision",["channel"]="N5_OPPONENT",
            ["role"]="opponent",["actor"]=Combat028Adapter.Identity(identity),["decision"]=JsonSerializer.SerializeToNode(decision)},"opponent");
    }
    protected override void OnLoadCore(bool reload)
    {
        Path=Environment.GetEnvironmentVariable("N5_028_RECORD_FILE");
        if(string.IsNullOrWhiteSpace(Path))Path=null;
        Sequence=OpponentSequence=CatalogSequence=0;Archive=new();Roles.Clear();Links.Clear();Structures.Clear();Combatants.Clear();
        if(Path!=null)
        {
            var warm=Combat028Warmup.Run();
            if(!warm.FirstFrameEqual)throw new InvalidOperationException("028 model warmup state leak");
            Console.WriteLine("N5_028_PREWARM "+JsonSerializer.Serialize(new{role="unknown",warm.Branches,warm.FirstFrameEqual,runtimeProof=false}));
        }
    }
    [Command("meta_028_subject",Description="Tag an already initialized team2 owned subject for capture")]
    public void Subject(Caller caller,uint actor)
    {
        using var cost=PluginFrameCosts.Measure(Name,"Subject");
        if(caller.Player!=null)throw new CommandException("Dedicated console only");
        var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(actor);
        if(pawn is not {IsValid:true} || pawn.TeamNum!=2 || !BotOwnership.IsInitialized(actor))throw new CommandException("Initialized team2 subject required");
        Capture(pawn);Register(actor,"subject");
    }
    protected override void OnEntityCreatedCore(EntityCreatedEvent e){if(Path!=null)Capture(e.Entity);}
    protected override void OnEntityDeletedCore(EntityDeletedEvent e)
    {if(Path!=null)Archive.Deleted(Combat028Identity.FromPacked(e.Entity.EntityHandle));}
    protected override void OnModifierEventCore(ModifierEvent e)
    {
        if(Path==null || e.EventData==0 || e.Event!=EModifierEvent.DamageTaken || e.Damage is not{} damage)return;
        var actor=Capture(damage.Attacker);var target=Capture(damage.Victim);
        if(Role(actor)=="unknown" && Role(target)=="unknown")return;
        int lost=damage.HealthLost,tick=GlobalVars.TickCount;var link=Link(actor,target);string role=Role(actor);
        // No ability handle does not establish "bullet"; preserve unknown unless
        // native CitadelDamageType explicitly identifies the source.
        string nativeType=damage.Info?.CitadelDamageType.ToString()??"unknown";
        string source=nativeType.Equals("Bullet",StringComparison.OrdinalIgnoreCase)?"bullet":
            nativeType.Equals("Ability",StringComparison.OrdinalIgnoreCase)?"ability":"unknown";
        Emit(sequence=>Combat028Adapter.Damage($"damage-{tick}-{sequence}",tick,role,actor,target,link.Episode,lost,source,link.Execution));
    }
    [GameEventHandler("entity_killed")]
    public HookResult Killed(GameEvent e)
    {
        using var cost=PluginFrameCosts.Measure(Name,"Killed");
        if(Path==null)return HookResult.Continue;
        // Intentionally no FromIndex fallback after deletion or reuse.
        var actor=Archive.Resolve(e.GetInt("entindex_attacker",-1));var target=Archive.Resolve(e.GetInt("entindex_killed",-1));
        if(Role(actor)=="unknown" && Role(target)=="unknown")return HookResult.Continue;
        int tick=GlobalVars.TickCount;var link=Link(actor,target);string role=Role(actor);
        string cause=actor is {} attacker && Structures.Contains(attacker)?"structure":actor is {} combatant && Combatants.Contains(combatant)?"combat":"unknown";
        Emit(sequence=>Combat028Adapter.KillRecord($"kill-{tick}-{sequence}",tick,role,actor,target,link.Episode,cause));
        return HookResult.Continue;
    }
    [Command("meta_028_camp",Description="Capture sourced native camp membership before its encounter")]
    public void Membership(Caller caller,string camp)
    {
        using var cost=PluginFrameCosts.Measure(Name,"Membership");
        if(caller.Player!=null || Path==null)throw new CommandException("Dedicated enabled capture required");
        var spawns=GameEntities.OfType<Schema.CInfoTrooperNeutralSpawn>().Where(s=>s.Entity is {IsValid:true}).Take(129).ToArray();
        var neutrals=GameEntities.OfType<Schema.CNPC_TrooperNeutral>().Where(n=>n.Entity is {IsValid:true}).Take(129).ToArray();
        if(spawns.Length>128 || neutrals.Length>128)throw new CommandException("Camp catalog budget exceeded; no partial membership claim");
        var members=new List<Combat028Identity>();
        foreach(var neutral in neutrals)
        {
            var matches=spawns.Where(s=>System.Numerics.Vector3.DistanceSquared(s.Entity!.Position,neutral.m_vecSpawnOrigin)<=64).ToArray();
            if(matches.Any(s=>s.m_iszSquadName==camp) && matches.Length!=1)throw new CommandException("Ambiguous native spawn membership");
            if(matches.Length==1 && matches[0].m_iszSquadName==camp && Capture(neutral.Entity) is {} member)members.Add(member);
        }
        if(members.Count==0)throw new CommandException("Unknown/empty native camp membership");
        var saved=members.ToArray();
        Emit(sequence=>{var row=Combat028Adapter.CampMembership(camp,saved,"native spawn origin to unique CInfoTrooperNeutralSpawn squad;8-unit tolerance");row["role"]="unknown";return row;},"catalog");
    }
    [EntityOutputHook("*","OnCampCleared",HookMode.Post)]
    public void CampCleared(EntityOutputEvent e)
    {
        using var cost=PluginFrameCosts.Measure(Name,"CampCleared");
        if(Path==null)return;var actor=Capture(e.Activator);string role=Role(actor);int tick=GlobalVars.TickCount;
        string? camp=(e.Caller?.Schema as Schema.CInfoTrooperNeutralCamp)?.m_iszCampName;
        Emit(sequence=>Combat028Adapter.CampClear($"camp-{tick}-{sequence}",tick,role,actor,camp));
    }
    [EntityOutputHook("*","OnBreak",HookMode.Post)]
    public void Broken(EntityOutputEvent e)
    {
        using var cost=PluginFrameCosts.Measure(Name,"Broken");
        if(Path==null || e.Caller?.Schema is not Schema.CCitadel_BreakableProp box)return;
        var target=Capture(e.Caller);var actor=Capture(box.m_hBreaker?.Entity);bool heavy=box.VData?.m_bHeavyMeleeOnly==true;
        int tick=GlobalVars.TickCount;string role=Role(actor);var link=Link(actor,target);
        Emit(sequence=>Combat028Adapter.Break($"break-{tick}-{sequence}",tick,role,actor,target,link.Episode,heavy,link.Execution));
    }
    [GameEventHandler("currency_claimed_display")]
    public HookResult Currency(GameEvent e)
    {
        using var cost=PluginFrameCosts.Measure(Name,"Currency");
        if(Path==null)return HookResult.Continue;
        var actor=Archive.Resolve(e.GetInt("entindex_player",-1));int tick=GlobalVars.TickCount;string role=Role(actor);
        // No amount/originating box/break event in this native event schema.
        int orb=e.GetInt("entindex_orb",-1);var pickup=orb>=0?CBaseEntity.FromIndex(orb):null;
        var gold=pickup?.Schema as Schema.CCitadel_Pickup_Gold;
        int? diagnosticReward=gold?.m_iGoldReward;
        var owner=Capture(gold?.m_hOwnerEntity?.Entity);var claimer=Capture(gold?.m_hAssignedClaimer?.Entity);var collected=Capture(pickup);
        Emit(sequence=>{var row=Combat028Adapter.Reward($"reward-{tick}-{sequence}",tick,role,actor,null,null,null,null,null);
            row["pickupDiagnostics"]=new JsonObject{["policyInput"]=false,["proof"]=false,["m_iGoldReward"]=diagnosticReward,
                ["m_hOwnerEntity"]=owner==null?null:Combat028Adapter.Identity(owner),["m_hAssignedClaimer"]=claimer==null?null:Combat028Adapter.Identity(claimer),
                ["collection"]=collected==null?null:Combat028Adapter.Identity(collected)};return row;});
        return HookResult.Continue;
    }
}
