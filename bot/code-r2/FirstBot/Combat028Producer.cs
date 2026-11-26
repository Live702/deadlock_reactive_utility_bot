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
public sealed partial class Combat028Producer : N5PluginBase
{
    public override string Name=>"Combat028Producer";
    private static string? Path,OpponentPath,CatalogPath;
    private static readonly Schema.CInfoTrooperNeutralSpawn?[] CampSpawns=new Schema.CInfoTrooperNeutralSpawn?[128];
    private static readonly Schema.CNPC_TrooperNeutral?[] CampNeutrals=new Schema.CNPC_TrooperNeutral?[128];
    private static Combat028CampEpochs CampEpochs=new();
    private readonly record struct PendingDeath(Combat028Identity Target,long DamageCallback,string? NativeClass,int LifeEpoch);
    private static readonly List<PendingDeath> PendingDeaths=new(128);
    private static readonly HashSet<Combat028Identity> TrackedTargets=new(4096),DeathWitnessed=new(4096);
    private static readonly string?[] NativeClasses=new string?[16384];
    private static readonly bool[] TrackedIndices=new bool[16384],ObservedDeadState=new bool[16384];
    private static readonly int[] LifeEpochs=new int[16384];
    private static readonly Dictionary<Combat028Identity,int> NativeLives=new(16384);
    private static int UnattributedGunSamples;
    private static long NativeCallbackSequence;private static int LivenessCursor;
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
        Links[key]=(episode,nativeExecution);TrackedTargets.Add(target);TrackedIndices[target.index]=true;
    } // explicit producer context, never target inference
    private static (string? Episode,string? Execution) Link(Combat028Identity? a,Combat028Identity? b)
        =>a is {} actor && b is {} target && Links.TryGetValue((actor,target),out var found)?found:(null,null);
    private static string Role(Combat028Identity? id)=>id is {} v?Roles.GetValueOrDefault((uint)(v.index|(v.generation<<14)),"unknown"):"unknown";
    private static Combat028Identity? Capture(CBaseEntity? entity)
    {if(entity is not {IsValid:true})return null;var id=Combat028Identity.FromPacked(entity.EntityHandle);Archive.Observe(id);
        var schema=entity.Schema;
        if(ClassGeneration[id.index]!=id.generation){ObservedDeadState[id.index]=false;LifeEpochs[id.index]=0;}
        bool dead=!entity.IsAlive || entity.Health<=0;
        if(dead)ObservedDeadState[id.index]=true;
        else if(ObservedDeadState[id.index])
        {
            LifeEpochs[id.index]++;ObservedDeadState[id.index]=false;DeathWitnessed.Remove(id);
            if(Path!=null){var boundary=new Combat028Packet(Combat028PacketKind.LifeBoundary,++Sequence,GlobalVars.TickCount,Role(id),id,null,
                CallbackSequence:NativeCallbackSequence,LifeEpoch:LifeEpochs[id.index]);EvidenceJournalWorker.Enqueue028(Path,in boundary);}
        }
        if(NativeLives.Count>=16384 && !NativeLives.ContainsKey(id))throw new InvalidOperationException("028 native life archive capacity exhausted");
        NativeLives[id]=LifeEpochs[id.index];
        ClassGeneration[id.index]=id.generation;NativeClasses[id.index]=entity.Classname;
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
        CampEpochs=new();PendingDeaths.Clear();TrackedTargets.Clear();DeathWitnessed.Clear();Array.Clear(NativeClasses);Array.Clear(TrackedIndices);Array.Clear(ObservedDeadState);Array.Clear(LifeEpochs);NativeLives.Clear();NativeCallbackSequence=0;LivenessCursor=0;UnattributedGunSamples=0;
        Roles.EnsureCapacity(16384);Links.EnsureCapacity(4096);
        AppliedInputs.Clear();AppliedLinks.Clear();HeavyInputs.Clear();HeavyExecutions.Clear();Array.Clear(NextAimSample);Array.Clear(AimWindows);Array.Clear(LatestAim);Array.Clear(SampleActors);Array.Clear(SampleTargets);Array.Clear(CompletePathEpisodes);Array.Clear(NextPathTry);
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
    protected override void OnEntityCreatedCore(EntityCreatedEvent e)
    {
        if(Path==null)return;NativeCallbackSequence++;
        var schema=e.Entity.Schema;
        if(schema is Schema.CCitadelPlayerPawn or Schema.CNPC_Trooper or Schema.CNPC_TrooperNeutral or Schema.CNPC_TrooperBoss or Schema.CNPC_Boss_Tier2 or Schema.CNPC_BarrackBoss or Schema.CNPC_Boss_Tier3 or Schema.CCitadel_BreakableProp)Capture(e.Entity);
    }
    protected override void OnEntityDeletedCore(EntityDeletedEvent e)
    {if(Path!=null){NativeCallbackSequence++;Archive.Deleted(Combat028Identity.FromPacked(e.Entity.EntityHandle));}}
    protected override void OnModifierEventCore(ModifierEvent e)
    {
        if(Path==null)return;
        long callback=++NativeCallbackSequence;
        string? gun=e.Event switch {EModifierEvent.GunFired=>"GunFired",EModifierEvent.BulletCreated=>"BulletCreated",EModifierEvent.BulletHit=>"BulletHit",_=>null};
        if(gun!=null)
        {
            Combat028Identity? Id(CBaseEntity? entity)=>entity is{IsValid:true}?Combat028Identity.FromPacked(entity.EntityHandle):null;
            var caster=Id(e.Caster);var genericTarget=Id(e.Target);var created=Id(e.CastEntity);
            bool controlled=Role(caster)!="unknown" || Role(genericTarget)!="unknown";
            if(controlled || UnattributedGunSamples++<16)
            {
                var observation=new Combat028Packet(Combat028PacketKind.ModifierDiagnostic,++Sequence,GlobalVars.TickCount,"unknown",caster,genericTarget,
                    Source:gun,CallbackSequence:callback,GenericCastEntity:created,DiagnosticOnly:true);
                EvidenceJournalWorker.Enqueue028(Path,in observation);
            }
            return; // No EventData layout guessed; generic arguments are not a shot/target join.
        }
        if(e.EventData==0 || e.Event!=EModifierEvent.DamageTaken || e.Damage is not{} damage)return;
        var actor=Capture(damage.Attacker);var target=Capture(damage.Victim);
        // Validated DamageTaken layout carries packed native handles even when a wrapper cannot resolve.
        uint rawVictim=e.Read<uint>(0),rawAttacker=e.Read<uint>(4);
        if(rawVictim!=uint.MaxValue)target=Combat028Identity.FromPacked(rawVictim);
        if(rawAttacker!=uint.MaxValue)actor=Combat028Identity.FromPacked(rawAttacker);
        bool tracked=target is{} known && (TrackedTargets.Contains(known) || CampEpochs.ForMember(known)!=null);
        if(Role(actor)=="unknown" && Role(target)=="unknown" && !tracked)return;
        int lost=damage.HealthLost,before=damage.HealthBefore,tick=GlobalVars.TickCount;var link=Link(actor,target);string role=Role(actor);
        var info=damage.Info;
        int rawPayloadDamageType=e.Read<int>(24);
        int? sourceBits=info?.DamageType,citadelType=info==null?null:(int)info.CitadelDamageType;
        ulong? nativeDamageFlags=info==null?null:(ulong)info.DamageFlags;
        var ability=info?.Ability;var inflictor=info?.Inflictor;
        bool afterburn=(ability?.DesignerName.Contains("afterburn",StringComparison.OrdinalIgnoreCase)==true || inflictor?.DesignerName.Contains("afterburn",StringComparison.OrdinalIgnoreCase)==true);
        string source=Combat028DamageMechanism.Classify(citadelType,sourceBits,afterburn);
        var appliedLink=AppliedLink(actor,target);
        var heavyExecution=ObserveHeavyExecution(actor,target,tick,lost,nativeDamageFlags);
        if(heavyExecution.Execution!=0)appliedLink=heavyExecution;
        if(target is{} full && before>0 && lost>=before && !DeathWitnessed.Contains(full))
        {
            bool pending=false;foreach(var value in PendingDeaths)if(value.Target==full){pending=true;break;}
            if(!pending){if(PendingDeaths.Count==128)throw new InvalidOperationException("028 pending liveness capacity exhausted");
                PendingDeaths.Add(new(full,callback,ClassGeneration[full.index]==full.generation?NativeClasses[full.index]:null,LifeEpochs[full.index]));}
        }
        var packet=new Combat028Packet(Combat028PacketKind.Damage,++Sequence,tick,role,actor,target,link.Episode,link.Execution,lost,source,
            HealthBefore:before,CallbackSequence:callback,NativeClass:target is{} captured && ClassGeneration[captured.index]==captured.generation?NativeClasses[captured.index]:null,LifeEpoch:target is{} scoped?NativeLives.GetValueOrDefault(scoped,-1):-1,ActorCategory:actor is{} sourceActor?Class(sourceActor) switch{2=>"structure",1=>"combat",_=>"unknown"}:"unknown",
            RawPayloadDamageType:rawPayloadDamageType,SourceDamageBits:sourceBits,NativeDamageFlags:nativeDamageFlags,CitadelDamageType:citadelType,DamageAbility:ability is{IsValid:true}?Combat028Identity.FromPacked(ability.EntityHandle):null,DamageInflictor:inflictor is{IsValid:true}?Combat028Identity.FromPacked(inflictor.EntityHandle):null,IdentifiedAfterburn:afterburn,EpisodeNumber:appliedLink.Episode,ExecutionNumber:appliedLink.Execution);
        EvidenceJournalWorker.Enqueue028(Path,in packet);
    }
    [GameEventHandler("entity_killed")]
    public HookResult Killed(GameEvent e)
    {
        using var cost=PluginFrameCosts.Measure(Name,"Killed");
        if(Path==null)return HookResult.Continue;
        long callback=++NativeCallbackSequence;
        // Intentionally no FromIndex fallback after deletion or reuse.
        var actor=Archive.Resolve(e.GetInt("entindex_attacker",-1));var target=Archive.Resolve(e.GetInt("entindex_killed",-1));
        bool campMember=target is{} killed && CampEpochs.ForMember(killed)!=null;
        if(Role(actor)=="unknown" && Role(target)=="unknown" && !campMember && !TrackedIndices[Math.Clamp(e.GetInt("entindex_killed",-1),0,16383)])return HookResult.Continue;
        int tick=GlobalVars.TickCount;var link=Link(actor,target);string role=Role(actor);
        string cause=actor is {} attacker && Class(attacker)==2?"structure":actor is {} combatant && Class(combatant)==1?"combat":"unknown";
        var packet=new Combat028Packet(Combat028PacketKind.Kill,++Sequence,tick,role,actor,target,link.Episode,Source:cause,CallbackSequence:callback,RawAttackerIndex:e.GetInt("entindex_attacker",-1),RawTargetIndex:e.GetInt("entindex_killed",-1));
        EvidenceJournalWorker.Enqueue028(Path,in packet);
        return HookResult.Continue;
    }
    [EntityOutputHook("*","OnKilled",HookMode.Pre)]
    public HookResult KilledWitness(EntityOutputEvent e)=>ObserveDeath(e,"OnKilled-pre");
    [EntityOutputHook("*","OnDeath",HookMode.Pre)]
    public HookResult DeathWitness(EntityOutputEvent e)=>ObserveDeath(e,"OnDeath-pre");
    private static HookResult ObserveDeath(EntityOutputEvent e,string witness)
    {
        if(Path==null)return HookResult.Continue;
        long callback=++NativeCallbackSequence;var caller=e.Caller;
        if(caller is not{IsValid:true})return HookResult.Continue;
        var schema=caller.Schema;
        if(schema is not(Schema.CNPC_Trooper or Schema.CNPC_TrooperNeutral or Schema.CCitadelPlayerPawn))return HookResult.Continue;
        if(Capture(caller) is not{} target)return HookResult.Continue;
        RecordDeath(target,witness,callback,false,!caller.IsAlive || caller.Health<=0,caller.Classname,!TrackedTargets.Contains(target) && Role(target)=="unknown" && CampEpochs.ForMember(target)==null);
        return HookResult.Continue; // Observe only; never block or fire any output/input.
    }
    private static void RecordDeath(Combat028Identity target,string witness,long callback,bool serialChecked,bool notAliveOrInvalid,string? nativeClass,bool diagnosticOnly,int? lifeEpoch=null)
    {
        if(!diagnosticOnly){DeathWitnessed.Add(target);if(notAliveOrInvalid && serialChecked && ClassGeneration[target.index]==target.generation)ObservedDeadState[target.index]=true;CampEpochs.WitnessedDead(target);}
        var packet=new Combat028Packet(Combat028PacketKind.DeathWitness,++Sequence,GlobalVars.TickCount,"unknown",null,target,
            CallbackSequence:callback,Witness:witness,SerialChecked:serialChecked,NotAliveOrInvalid:notAliveOrInvalid,DiagnosticOnly:diagnosticOnly,NativeClass:nativeClass,LifeEpoch:lifeEpoch??NativeLives.GetValueOrDefault(target,-1));
        EvidenceJournalWorker.Enqueue028(Path!,in packet);
    }
    protected override void OnGameFrameCore(bool simulating,bool firstTick,bool lastTick)
    {
        if(Path==null || !simulating || PendingDeaths.Count==0)return;
        long callback=++NativeCallbackSequence;
        for(int read=0;read<8 && PendingDeaths.Count>0;read++)
        {
            if(LivenessCursor>=PendingDeaths.Count)LivenessCursor=0;
            var pending=PendingDeaths[LivenessCursor];
            var entity=DeathWitnessed.Contains(pending.Target)?null:CBaseEntity.FromHandle((uint)(pending.Target.index|(pending.Target.generation<<14)));
            bool witnessed=DeathWitnessed.Contains(pending.Target) || LifeEpochs[pending.Target.index]!=pending.LifeEpoch;
            if(!witnessed && callback>pending.DamageCallback && (entity is not{IsValid:true} || !entity.IsAlive || entity.Health<=0))
            {RecordDeath(pending.Target,"developer-liveness",callback,true,true,pending.NativeClass,false,pending.LifeEpoch);witnessed=true;}
            if(witnessed){PendingDeaths[LivenessCursor]=PendingDeaths[^1];PendingDeaths.RemoveAt(PendingDeaths.Count-1);}
            else LivenessCursor++;
        }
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
        Span<int> memberLives=stackalloc int[128];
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
                    usedSpawns[matched]=true;members[memberCount]=member;memberLives[memberCount++]=NativeLives.GetValueOrDefault(member,-1);
                }
            }
            if(memberCount!=3)throw new CommandException("Expected complete3-member live utility roster before encounter");
            var epoch=CampEpochs.Capture(controllerIdentity,camp,nativeName,targetName,members[..memberCount],memberLives[..memberCount]);
            var packet=new Combat028Packet(Combat028PacketKind.CampMembership,++CatalogSequence,GlobalVars.TickCount,"unknown",null,null,
                Source:"native exact controller name + spawn squad/subclass/team + unique live neutral spawn-origin within8; developer epoch",Camp:camp,CampMembers:epoch.Members,
                CampController:epoch.Controller,CampEpoch:epoch.Number,CampNativeName:epoch.NativeName,CampTargetName:epoch.TargetName,CampResolution:epoch.Resolution,CampMemberLives:epoch.MemberLives);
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
        var heavyLink=HeavyLink(actor,target);
        var packet=new Combat028Packet(Combat028PacketKind.Break,++Sequence,tick,role,actor,target,link.Episode,link.Execution,Flag:heavy,
            EpisodeNumber:heavyLink.Episode,ExecutionNumber:heavyLink.Execution,LifeEpoch:target is{} broken?NativeLives.GetValueOrDefault(broken,-1):-1);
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
