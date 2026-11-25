using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Model;

internal static class DeveloperPerception
{
    internal const string Authority="developer default LOS+FOV; USER perception rule pending";
    private static bool? _enabledOverride;
    internal static float? FieldOfView
    {
        get
        {
            var configured=Environment.GetEnvironmentVariable("N5_DEV_FOV");
            if(configured==null) return 120f;
            return float.TryParse(configured,System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture,out var value) && float.IsFinite(value) &&
                value>0 && value<=360 ? value : null;
        }
    }
    internal static bool Enabled => _enabledOverride ?? Environment.GetEnvironmentVariable("N5_DEV_VISIBILITY")!="off";
    internal static void SetEnabled(bool enabled)
    {
        _enabledOverride=enabled;
        if(!enabled) SoulActuator.RevokeTargets();
    }
    internal static unsafe VisibilityEvidence Observe(CCitadelPlayerPawn pawn,CBaseEntity target)
    {
        if(!Enabled) return new(Visibility.Unknown,GlobalVars.CurTime,"disabled; USER perception rule pending");
        if(FieldOfView is not {} fov) return new(Visibility.Unknown,GlobalVars.CurTime,Authority+"; invalid FOV configuration");
        if(!VisibilityRules.InFieldOfView(pawn.EyePosition,target.Position,pawn.EyeAngles,fov))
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
