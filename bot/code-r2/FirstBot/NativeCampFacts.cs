using System.Numerics;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
internal static class NativeCampFacts
{
    // Diagnostic join only: native spawn origin to unique spawn entity. No proximity clustering invented.
    internal static object Observe(CBaseEntity entity)
    {
        if(entity.Schema is not Schema.CNPC_TrooperNeutral neutral) return new{camp=(string?)null,reason="not a native neutral unit"};
        var matches=GameEntities.OfType<Schema.CInfoTrooperNeutralSpawn>()
            .Where(s=>s.Entity is {IsValid:true} && Vector3.DistanceSquared(s.Entity.Position,neutral.m_vecSpawnOrigin)<=64).ToArray();
        return new{spawnOrigin=new{x=neutral.m_vecSpawnOrigin.X,y=neutral.m_vecSpawnOrigin.Y,z=neutral.m_vecSpawnOrigin.Z},
            camp=matches.Length==1?matches[0].m_iszSquadName:null,spawn=matches.Length==1?matches[0].Entity?.EntityHandle:null,
            matchingSpawns=matches.Length,joinTolerance=8,
            source="native CNPC_TrooperNeutral spawn origin and unique CInfoTrooperNeutralSpawn squad name; 8-unit developer tolerance; empty or ambiguous remains unknown"};
    }
}
