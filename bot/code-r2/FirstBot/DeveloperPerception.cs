using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Model;

internal static class DeveloperPerception
{
    internal const string Authority="developer default LOS+FOV; USER perception rule pending";
    internal const float FieldOfView=120f;
    internal static bool Enabled => Environment.GetEnvironmentVariable("N5_DEV_VISIBILITY")!="off";
    internal static unsafe VisibilityEvidence Observe(CCitadelPlayerPawn pawn,CBaseEntity target)
    {
        if(!Enabled) return new(Visibility.Unknown,GlobalVars.CurTime,"disabled; USER perception rule pending");
        if(!VisibilityRules.InFieldOfView(pawn.EyePosition,target.Position,pawn.EyeAngles,FieldOfView))
            return new(Visibility.Hidden,GlobalVars.CurTime,Authority+"; outside developer FOV");
        var trace=CGameTrace.Create();
        trace.Fraction=float.NaN;
        Trace.SimpleTrace(pawn.EyePosition,target.Position,RayType_t.Line,RnQueryObjectSet.All,
            InteractionLayer.Solid|InteractionLayer.Hitbox,InteractionLayer.None,InteractionLayer.None,
            CollisionGroup.Always,ref trace,pawn);
        // SimpleTrace is a no-op before native physics is ready; a sentinel prevents false clear LOS.
        if(!float.IsFinite(trace.Fraction) || trace.Fraction<0 || trace.Fraction>1)
            return new(Visibility.Unknown,GlobalVars.CurTime,Authority+"; physics-unready-or-invalid");
        bool visible=!trace.StartInSolid && (trace.Fraction>=.999f || trace.HitEntity?.EntityHandle==target.EntityHandle);
        return new(visible?Visibility.Visible:Visibility.Hidden,GlobalVars.CurTime,Authority);
    }
}
