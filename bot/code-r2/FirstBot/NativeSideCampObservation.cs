using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Camps;
internal static class NativeSideCampObservation
{
    internal static bool Supported(CBaseEntity entity)
        =>entity.SubclassVData?.Name is "neutral_specimen_weak" or "neutral_drain_creature_weak"
            &&entity.Schema is Schema.CNPC_TrooperNeutral n&&n.VData is{} d&&d.m_bDamagedByBullets&&!d.m_bOnlyMelee;
    // AFTER the actual observer frame grants position/kind/alive/attack/resources.
    // HP comes from the scoped fact, not a raw entity fallback. Descriptor is static VData.
    internal static bool TryRead(uint observer,PolicyFrame frame,ObservedEntity fact,int tick,out CampObservation observation)
    {
        observation=default;
        const PolicyField fields=PolicyField.Team|PolicyField.Position|PolicyField.Kind|PolicyField.Alive|PolicyField.AttackEligibility|PolicyField.VisibleResources;
        if(!LeashingNativeController.SideCampsEnabled||fact.Kind!="NeutralUnit"||fact.Team==frame.Self.Team||!fact.Fields.HasFlag(fields)||fact.Observer!=observer||fact.EvidenceAt!=frame.Time||fact.VisibleHealth is not{} hp)return false;
        if(!PositionEstimate.Finite(fact.Position)||!float.IsFinite(System.Numerics.Vector3.DistanceSquared(fact.Position,System.Numerics.Vector3.Zero)))return false;
        var entity=CBaseEntity.FromHandle(fact.Handle);
        if(entity is not{IsValid:true}||!Supported(entity))return false;
        observation=new(observer,fact.Handle,tick,frame.Time,fact.Position,entity.SubclassVData!.Name,true,fact.Alive,Estimate.From(hp,SourceId.Admission));return true;
    }
}
