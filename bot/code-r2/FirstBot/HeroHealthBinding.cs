using DeadworksManaged.Api;
using MetaBot.Model;

// n2 02.20.13: a native snapshot, not instantaneous maximum HP. The native
// producer samples GetMaxHealth; this reader never invokes that enemy getter.
internal static class HeroHealthBinding
{
    internal const int SupportedBuild=6875;
    private static readonly SchemaAccessor<uint> ControllerHandle=new("CBasePlayerPawn"u8,"m_hController"u8);
    private static readonly SchemaAccessor<uint> HeroPawnHandle=new("CCitadelPlayerController"u8,"m_hHeroPawn"u8);
    private static readonly SchemaAccessor<byte> LifeState=new("CBaseEntity"u8,"m_lifeState"u8);
    private static readonly SchemaAccessor<float> LastSpawnTime=new("CCitadelPlayerPawn"u8,"m_flLastSpawnTime"u8);

    internal static HeroHealthSample? Read(CBaseEntity entity)
    {
        if(!HeroFinisherAdmission.Enabled||Environment.GetEnvironmentVariable("N5_TOWER_TRADE_GAME_BUILD")!="6875")return null;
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
}
