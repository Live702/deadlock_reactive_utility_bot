using DeadworksManaged.Api;
using MetaBot.Model;

// n2 02.20.13: a native snapshot, not instantaneous maximum HP. The native
// producer samples GetMaxHealth; this reader never invokes that enemy getter.
// n1 04:0x (option B, 1/4 and 1/8 HP rules): the binding reads on every build whose fields were verified BY NAME.
// n7 6882 audit (static, no hashing): CBasePlayerPawn.m_hController 3384, CCitadelPlayerController.m_hHeroPawn 2460,
// CBaseEntity.m_lifeState 728, CCitadelPlayerPawn.m_flLastSpawnTime 1332/3776, m_iHealth 720, m_PlayerDataGlobal 2528
// (+ m_iHealthMax) present and identical on 6875, 6880 and 6882. Any other pin refuses, with a Critical receipt.
internal static class HeroHealthBinding
{
    internal static readonly int[] VerifiedBuilds=[6875,6880,6882];
    internal static readonly string? PinnedBuild=Environment.GetEnvironmentVariable("N5_TOWER_TRADE_GAME_BUILD");
    internal static readonly bool BuildVerified=int.TryParse(PinnedBuild,out int pinned)&&Array.IndexOf(VerifiedBuilds,pinned)>=0;
    private static int receipted;
    private static readonly SchemaAccessor<uint> ControllerHandle=new("CBasePlayerPawn"u8,"m_hController"u8);
    private static readonly SchemaAccessor<uint> HeroPawnHandle=new("CCitadelPlayerController"u8,"m_hHeroPawn"u8);
    private static readonly SchemaAccessor<byte> LifeState=new("CBaseEntity"u8,"m_lifeState"u8);
    private static readonly SchemaAccessor<float> LastSpawnTime=new("CCitadelPlayerPawn"u8,"m_flLastSpawnTime"u8);

    internal static HeroHealthSample? Read(CBaseEntity entity)
    {
        if(!HeroFinisherAdmission.Enabled)return null;
        if(System.Threading.Interlocked.Exchange(ref receipted,1)==0)Receipt();
        if(!BuildVerified)return null;
        var pawn=entity.As<CCitadelPlayerPawn>();
        if(pawn is not{IsValid:true}||LifeState.Get(pawn.Handle)!=0)return null;
        uint pawnHandle=pawn.EntityHandle,controllerHandle=ControllerHandle.Get(pawn.Handle);
        float lastSpawn=LastSpawnTime.Get(pawn.Handle);
        if(!float.IsFinite(lastSpawn)||controllerHandle==CBaseEntity.InvalidEntityHandle)return null;
        // Controller uses the existing schema-handle resolution path, not GetHeroPawn.
        var controller=pawn.Controller;
        if(controller is not{IsValid:true}||controller.EntityHandle!=controllerHandle||HeroPawnHandle.Get(controller.Handle)!=pawnHandle)return null;
        float readAt=GlobalVars.CurTime;int readTick=GlobalVars.TickCount;
        int max=controller.PlayerDataGlobal.HealthMax,hp=pawn.Health;
        if(!float.IsFinite(readAt)||hp<=0||max<=0||hp>max||pawn.EntityHandle!=pawnHandle||
            LifeState.Get(pawn.Handle)!=0||LastSpawnTime.Get(pawn.Handle)!=lastSpawn||
            ControllerHandle.Get(pawn.Handle)!=controllerHandle||HeroPawnHandle.Get(controller.Handle)!=pawnHandle)return null;
        return new(hp,max,readAt,readTick,pawnHandle,controllerHandle,lastSpawn);
    }

    // Once per process: whether exact enemy-hero HP can be read at all. A refusal leaves EVERY enemy hero without HP
    // (no exact value and no 10% bin: Enrich never falls back to an enemy GetMaxHealth), so it must not be silent.
    private static void Receipt()=>EvidenceJournalWorker.EnqueueDiagnostic("N5_HERO_HEALTH_BINDING",new{tick=GlobalVars.TickCount,pinnedBuild=PinnedBuild,verifiedBuilds=VerifiedBuilds,
        reading=BuildVerified,refusedReason=BuildVerified?null:"N5_TOWER_TRADE_GAME_BUILD is not a build whose hero-health fields were verified by name",
        scope="N5_HERO_FINISHER=1 schema read of enemy hero HP (pawn/controller identity checked); refusal = no enemy hero HP at all"});
}
