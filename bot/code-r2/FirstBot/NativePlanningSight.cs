using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Model;
// Producer geometry only. No look/fire inputs are returned before PolicyPerception admission.
internal static class NativePlanningSight
{
    internal static bool TryBodyPoint(CBaseEntity target,out Vector3 point)
    {
        point=default;
        if(target.Collision is not{IsValid:true} bounds||target.BodyComponent?.SceneNode is not{} node)return false;
        return AimGeometry.TryBodyCenter(target.Position,node.AbsRotation,node.Scale,bounds.Mins,bounds.Maxs,out point);
    }
    internal static unsafe Visibility Observe(CBaseEntity observer,CBaseEntity target,Vector3 eye,Vector3 endpoint)
    {
        if(!observer.IsValid||!target.IsValid||observer.TeamNum is not(2 or 3)||!AimGeometry.Finite(eye)||!AimGeometry.Finite(endpoint))return Visibility.Unknown;
        var team=observer.TeamNum==2?InteractionLayer.CitadelTeamAmber:InteractionLayer.CitadelTeamSapphire;
        var trace=CGameTrace.Create();trace.Fraction=float.NaN;
        // Query exclusions, not a post-hit "clear" reinterpretation. Walls remain blockers.
        // Same simple bullet/team/trigger query as the validated learning sight path;
        // no custom filter, vtable, memory patch or physics bridge.
        Trace.SimpleTrace(eye,endpoint,RayType_t.Line,RnQueryObjectSet.All,
            InteractionLayer.Solid|InteractionLayer.Hitbox,team|InteractionLayer.Trigger,
            InteractionLayer.CitadelBullet|team,CollisionGroup.Always,ref trace,observer);
        var hit=trace.HitEntity;
        var kind=hit?.EntityHandle==target.EntityHandle?SightHit.Target:
            hit==null&&trace.Fraction==1?SightHit.None:SightHit.Other;
        return SightRules.Line(trace.Fraction,trace.StartInSolid,kind);
    }
}
