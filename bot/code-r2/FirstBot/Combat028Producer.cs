using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;

// Branch-only, opt-in producer. Every native pointer/value is read inside its
// callback; only managed immutable captured data goes to the existing worker.
// COST ESTIMATE ONLY: disabled callbacks do one null-path check. Enabled create/
// delete events archive one bounded identity; terminal hooks do O(1) joins and
// enqueue a fixed value packet. JSON/hash work runs on worker; native SDK wrapper
// allocation is a separate unresolved gate, not covered by pure packet tests.
// Camp catalog is explicit initialization only, <=128x128 spawn joins, no nav.
// No runtime cost/GC acceptance or increase to the shared 028 frame bar claimed.
public sealed class Combat028Producer : N5PluginBase
{
    public override string Name=>"Combat028Producer";
    private static string? Path,OpponentPath,CatalogPath;
    private static readonly Schema.CInfoTrooperNeutralSpawn?[] CampSpawns=new Schema.CInfoTrooperNeutralSpawn?[128];
    private static readonly Schema.CNPC_TrooperNeutral?[] CampNeutrals=new Schema.CNPC_TrooperNeutral?[128];
    private static Combat028CampEpochs CampEpochs=new();
    private static int Sequence,OpponentSequence,CatalogSequence;
    private static Combat028IdentityArchive Archive=new();
    private static readonly Dictionary<uint,string> Roles=new();
    private static readonly int[] ClassGeneration=new int[16384];
    private static readonly byte[] ClassKinds=new byte[16384];
    private static byte Class(Combat028Identity id)=>ClassGeneration[id.index]==id.generation?ClassKinds[id.index]:(byte)0;
    private static readonly Dictionary<(Combat028Identity Actor,Combat028Identity Target),(string Episode,string? Execution)> Links=new();
    internal static void Register(uint actor,string role){Capture(CBaseEntity.FromHandle(actor));Roles[actor]=role;}
    internal static void BindEpisode(Combat028Identity actor,Combat028Identity target,string episode,string? nativeExecution)
    {
        var key=(actor,target);
        if(Links.Count>=4096 && !Links.ContainsKey(key))throw new InvalidOperationException("028 episode context capacity exhausted");
        Links[key]=(episode,nativeExecution);
    } // explicit producer context, never target inference
    private static (string? Episode,string? Execution) Link(Combat028Identity? a,Combat028Identity? b)
        =>a is {} actor && b is {} target && Links.TryGetValue((actor,target),out var found)?found:(null,null);
    private static string Role(Combat028Identity? id)=>id is {} v?Roles.GetValueOrDefault((uint)(v.index|(v.generation<<14)),"unknown"):"unknown";
    private static Combat028Identity? Capture(CBaseEntity? entity)
    {if(entity is not {IsValid:true})return null;var id=Combat028Identity.FromPacked(entity.EntityHandle);Archive.Observe(id);
        var schema=entity.Schema;
        ClassGeneration[id.index]=id.generation;
        ClassKinds[id.index]=schema is Schema.CNPC_TrooperBoss or Schema.CNPC_Boss_Tier2 or Schema.CNPC_BarrackBoss or Schema.CNPC_Boss_Tier3?(byte)2:
            entity is CCitadelPlayerPawn or CNPC_Trooper || schema is Schema.CCitadelPlayerPawn or Schema.CNPC_Trooper or Schema.CNPC_TrooperNeutral?(byte)1:(byte)0;
        return id;}
    internal static void OpponentDecision(uint actor,int tick,OpponentDecision decision)
    {
        if(OpponentPath==null)return;
        var packet=new Combat028Packet(Combat028PacketKind.Opponent,++OpponentSequence,tick,"opponent",Combat028Identity.FromPacked(actor),null,Decision:decision);
        EvidenceJournalWorker.Enqueue028(OpponentPath,in packet);
    }
    protected override void OnLoadCore(bool reload)
    {
        Path=Environment.GetEnvironmentVariable("N5_028_RECORD_FILE");
        if(string.IsNullOrWhiteSpace(Path))Path=null;
        OpponentPath=Path==null?null:Path+"-opponent";CatalogPath=Path==null?null:Path+"-catalog";
        CampEpochs=new();
        Roles.EnsureCapacity(16384);Links.EnsureCapacity(4096);
        Sequence=OpponentSequence=CatalogSequence=0;Archive=new();Roles.Clear();Links.Clear();Array.Clear(ClassKinds);Array.Clear(ClassGeneration);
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
        string source=damage.Info?.CitadelDamageType switch {ECitadelDamageType.Bullet=>"bullet",ECitadelDamageType.Ability=>"ability",_=>"unknown"};
        var packet=new Combat028Packet(Combat028PacketKind.Damage,++Sequence,tick,role,actor,target,link.Episode,link.Execution,lost,source);
        EvidenceJournalWorker.Enqueue028(Path,in packet);
    }
    [GameEventHandler("entity_killed")]
    public HookResult Killed(GameEvent e)
    {
        using var cost=PluginFrameCosts.Measure(Name,"Killed");
        if(Path==null)return HookResult.Continue;
        // Intentionally no FromIndex fallback after deletion or reuse.
        var actor=Archive.Resolve(e.GetInt("entindex_attacker",-1));var target=Archive.Resolve(e.GetInt("entindex_killed",-1));
        bool campMember=target is{} killed && CampEpochs.ForMember(killed)!=null;
        if(target is{} dead)CampEpochs.Killed(dead);
        if(Role(actor)=="unknown" && Role(target)=="unknown" && !campMember)return HookResult.Continue;
        int tick=GlobalVars.TickCount;var link=Link(actor,target);string role=Role(actor);
        string cause=actor is {} attacker && Class(attacker)==2?"structure":actor is {} combatant && Class(combatant)==1?"combat":"unknown";
        var packet=new Combat028Packet(Combat028PacketKind.Kill,++Sequence,tick,role,actor,target,link.Episode,Source:cause);
        EvidenceJournalWorker.Enqueue028(Path,in packet);
        return HookResult.Continue;
    }
    [Command("meta_028_camp",Description="Capture sourced native camp membership before its encounter")]
    public void Membership(Caller caller,string camp)
    {
        using var cost=PluginFrameCosts.Measure(Name,"Membership");
        if(caller.Player!=null || Path==null)throw new CommandException("Dedicated enabled capture required");
        Schema.CInfoTrooperNeutralCamp? controller=null;string nativeName="",targetName="";
        foreach(var candidate in GameEntities.OfType<Schema.CInfoTrooperNeutralCamp>())
        {
            if(candidate.Entity is not{IsValid:true})continue;
            string raw=candidate.m_iszCampName,name=candidate.Entity.Name;
            if((string.IsNullOrEmpty(raw)?name:raw)!=camp)continue;
            if(controller!=null)throw new CommandException("Ambiguous exact controller name");
            controller=candidate;nativeName=raw;targetName=name;
        }
        var controllerIdentity=Capture(controller?.Entity)??throw new CommandException("Resolved native controller required");
        int spawnCount=0,neutralCount=0,memberCount=0,expectedSpawns=0;
        Span<Combat028Identity> members=stackalloc Combat028Identity[128];
        Span<bool> usedSpawns=stackalloc bool[128];usedSpawns.Clear();
        try
        {
            foreach(var spawn in GameEntities.OfType<Schema.CInfoTrooperNeutralSpawn>())
            {if(spawn.Entity is not {IsValid:true})continue;if(spawnCount==128)throw new CommandException("Spawn catalog overflow");
                if(spawn.m_iszSquadName==camp){if(spawn.m_iszNeutralSubclass!="neutral_specimen_weak" || spawn.Entity.TeamNum!=4)throw new CommandException("Expected utility spawn subclass/team mismatch");expectedSpawns++;}
                CampSpawns[spawnCount++]=spawn;}
            foreach(var neutral in GameEntities.OfType<Schema.CNPC_TrooperNeutral>())
            {if(neutral.Entity is not {IsValid:true})continue;if(neutralCount==128)throw new CommandException("Neutral catalog overflow");CampNeutrals[neutralCount++]=neutral;}
            if(expectedSpawns!=3)throw new CommandException("Expected all3 authored utility spawn points");
            for(int i=0;i<neutralCount;i++)
            {
                var neutral=CampNeutrals[i]!;if(neutral.Entity is not{IsValid:true,IsAlive:true} || neutral.Entity.Health<=0)continue;int matches=0,matched=-1;bool requested=false;
                for(int j=0;j<spawnCount;j++)
                {
                    var spawn=CampSpawns[j]!;
                    if(System.Numerics.Vector3.DistanceSquared(spawn.Entity!.Position,neutral.m_vecSpawnOrigin)>64)continue;
                    matches++;if(spawn.m_iszSquadName==camp){requested=true;matched=j;}
                }
                if(requested && matches!=1)throw new CommandException("Ambiguous native spawn membership");
                if(requested && Capture(neutral.Entity) is {} member)
                {
                    if(usedSpawns[matched] || neutral.Entity.TeamNum!=4 || neutral.Entity.SubclassVData?.Name!="neutral_specimen_weak")throw new CommandException("Incomplete/ambiguous native utility member subclass/team/spawn");
                    usedSpawns[matched]=true;members[memberCount++]=member;
                }
            }
            if(memberCount!=3)throw new CommandException("Expected complete3-member live utility roster before encounter");
            var epoch=CampEpochs.Capture(controllerIdentity,camp,nativeName,targetName,members[..memberCount]);
            var packet=new Combat028Packet(Combat028PacketKind.CampMembership,++CatalogSequence,GlobalVars.TickCount,"unknown",null,null,
                Source:"native exact controller name + spawn squad/subclass/team + unique live neutral spawn-origin within8; developer epoch",Camp:camp,CampMembers:epoch.Members,
                CampController:epoch.Controller,CampEpoch:epoch.Number,CampNativeName:epoch.NativeName,CampTargetName:epoch.TargetName,CampResolution:epoch.Resolution);
            EvidenceJournalWorker.Enqueue028(CatalogPath!,in packet);
        }
        finally {Array.Clear(CampSpawns);Array.Clear(CampNeutrals);}
    }
    [EntityOutputHook("*","OnCampCleared",HookMode.Post)]
    public void CampCleared(EntityOutputEvent e)
    {
        using var cost=PluginFrameCosts.Measure(Name,"CampCleared");
        if(Path==null || e.Caller?.Schema is not Schema.CInfoTrooperNeutralCamp)return;var actor=Capture(e.Activator);string role=Role(actor);int tick=GlobalVars.TickCount;
        var controller=Capture(e.Caller);
        var epoch=controller is{} known?CampEpochs.Cleared(known):null;
        string? camp=epoch?.Camp??(e.Caller?.Schema as Schema.CInfoTrooperNeutralCamp)?.m_iszCampName;
        var packet=new Combat028Packet(Combat028PacketKind.CampClear,++Sequence,tick,role,actor,null,Camp:camp,CampController:controller,CampEpoch:epoch?.Number);
        EvidenceJournalWorker.Enqueue028(Path,in packet);
    }
    [EntityOutputHook("*","OnBreak",HookMode.Post)]
    public void Broken(EntityOutputEvent e)
    {
        using var cost=PluginFrameCosts.Measure(Name,"Broken");
        if(Path==null)return;var caller=e.Caller;
        if(caller?.Schema is not Schema.CCitadel_BreakableProp box)return;
        var target=Capture(caller);var actor=Capture(box.m_hBreaker?.Entity);bool heavy=box.VData?.m_bHeavyMeleeOnly==true;
        int tick=GlobalVars.TickCount;string role=Role(actor);var link=Link(actor,target);
        var packet=new Combat028Packet(Combat028PacketKind.Break,++Sequence,tick,role,actor,target,link.Episode,link.Execution,Flag:heavy);
        EvidenceJournalWorker.Enqueue028(Path,in packet);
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
        var packet=new Combat028Packet(Combat028PacketKind.Reward,++Sequence,tick,role,actor,null,
            DiagnosticReward:diagnosticReward,DiagnosticOwner:owner,DiagnosticClaimer:claimer,DiagnosticCollection:collected);
        EvidenceJournalWorker.Enqueue028(Path,in packet);
        return HookResult.Continue;
    }
}
