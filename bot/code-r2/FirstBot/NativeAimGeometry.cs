using System.Numerics;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
// Producer-only geometry. Callers expose the endpoint to LOOK only after matching perception admission.
internal static class NativeAimGeometry
{
    internal static bool TryBodyPoint(CBaseEntity target,out Vector3 point)
    {
        point=default;if(target.Collision is not{IsValid:true} bounds||target.BodyComponent?.SceneNode is not{} node)return false;
        return AimGeometry.TryBodyCenter(target.Position,node.AbsRotation,node.Scale,bounds.Mins,bounds.Maxs,out point);
    }
    internal static bool IsStructure(CBaseEntity e)=>e.Schema is Schema.CNPC_TrooperBoss or Schema.CNPC_Boss_Tier2 or Schema.CNPC_BarrackBoss or Schema.CNPC_Boss_Tier3||e.DesignerName=="destroyable_building";
    internal static bool HitBelongsTo(CBaseEntity? hit,CBaseEntity target,uint shapeEntity)
    {
        uint hitHandle=hit is{IsValid:true}?hit.EntityHandle:uint.MaxValue;
        if(SightRules.IsTargetFamily(target.EntityHandle,hitHandle,shapeEntity,false,[]))return true;
        if(hit is not{IsValid:true}||!IsStructure(target))return false;
        // A matching class/team/proximity is NOT ownership. Bound explicit owner and scene ancestry reads.
        Span<uint> owners=stackalloc uint[16];int count=0;CBaseEntity? part=hit;
        for(int depth=0;depth<8&&count<owners.Length&&part is{IsValid:true};depth++)
        {
            if(part.Schema is not Schema.CBaseEntity schema)break;
            int hops=0;
            for(var node=schema.m_CBodyComponent?.m_pSceneNode;node is{IsValid:true}&&hops<8&&count<owners.Length;node=node.m_pParent,hops++)
                if(node.m_pOwner is{IsValid:true} owner)owners[count++]=owner.EntityHandle;
            var parent=schema.m_hOwnerEntity;
            if(parent is not{IsValid:true})break;
            if(count<owners.Length)owners[count++]=parent.EntityHandle;
            part=parent.Entity;
        }
        return SightRules.IsTargetFamily(target.EntityHandle,hitHandle,shapeEntity,true,owners[..count]);
    }
}
