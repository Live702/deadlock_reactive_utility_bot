using System.Numerics;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
// One native query/filter/hit classifier for planning sight, firing sight and final-view alignment.
// Callers retain their own exact-tick caches and spend their existing consumer quota before calling.
internal static class NativeSight
{
    internal static unsafe SightHit TraceLine(CBaseEntity observer,CBaseEntity target,Vector3 eye,Vector3 endpoint,out CGameTrace trace,bool viewRay=false)
    {
        NativeSightFilter.LastUsed=false;
        trace=CGameTrace.Create();trace.Fraction=float.NaN;
        if(!observer.IsValid||!target.IsValid||observer.TeamNum is not(2 or 3)||!AimGeometry.Finite(eye)||!AimGeometry.Finite(endpoint))return SightHit.Other;
        var team=observer.TeamNum==2?InteractionLayer.CitadelTeamAmber:InteractionLayer.CitadelTeamSapphire;
        // Exclude trigger volumes in the query itself; never reinterpret a trigger hit as a clear wall-free line.
        if(NativeSightFilter.Enabled&&NativeSightFilter.Supported)
        {
            var filter=new CTraceFilter(true){IterateEntities=true,QueryShapeAttributes=new RnQueryShapeAttr_t{
                ObjectSetMask=RnQueryObjectSet.All,InteractsWith=InteractionLayer.Solid|InteractionLayer.Hitbox,
                InteractsExclude=team|InteractionLayer.Trigger,InteractsAs=InteractionLayer.CitadelBullet|team,CollisionGroup=CollisionGroup.Always,HitSolid=true}};
            NativeSightFilter.LastUsed=true;
            NativeSightFilter.Run(observer,viewRay,ref filter,eye,endpoint,ref trace);
        }
        else Trace.SimpleTrace(eye,endpoint,RayType_t.Line,RnQueryObjectSet.All,InteractionLayer.Solid|InteractionLayer.Hitbox,
            team|InteractionLayer.Trigger,InteractionLayer.CitadelBullet|team,CollisionGroup.Always,ref trace,observer);
        var hit=trace.HitEntity;
        if(NativeAimGeometry.HitBelongsTo(hit,target,trace.ShapeAttributes.EntityId))return SightHit.Target;
        return trace.Fraction==1&&!trace.StartInSolid&&hit==null?SightHit.None:SightHit.Other;
    }
}
