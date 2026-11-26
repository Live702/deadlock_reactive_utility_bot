using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Model;

internal static class DeveloperPerception
{
    internal const string Authority="developer LOS+FOV approximation; USER-confirmed team-shared vision policy; native fog delivery unverified";
    private static bool? _enabledOverride;
    private static readonly float? ConfiguredFov=ReadFov();
    private static readonly bool InitiallyEnabled=Environment.GetEnvironmentVariable("N5_DEV_VISIBILITY")!="off";
    internal static float? FieldOfView=>ConfiguredFov;
    private static float? ReadFov()
    {
        var configured=Environment.GetEnvironmentVariable("N5_DEV_FOV");
        if(configured==null)return 120f;
        return float.TryParse(configured,System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var value) && float.IsFinite(value) && value>0 && value<=360?value:null;
    }
    internal static bool Enabled=>_enabledOverride??InitiallyEnabled;
    internal static void SetEnabled(bool enabled)
    {
        _enabledOverride=enabled;
        if(!enabled) SoulActuator.RevokeTargets();
    }
    internal static VisibilityEvidence Observe(CCitadelPlayerPawn pawn,CBaseEntity target)
        =>ObserveFrom(pawn,pawn.EyePosition,pawn.EyeAngles,target);
    internal static unsafe VisibilityEvidence ObserveFrom(CBaseEntity observer,Vector3 eye,Vector3 angles,CBaseEntity target,Vector3? targetPoint=null,bool peripheral=false)
    {
        if(!Enabled) return new(Visibility.Unknown,GlobalVars.CurTime,"disabled developer LOS producer; no visibility admission");
        if(FieldOfView is not {} fov) return new(Visibility.Unknown,GlobalVars.CurTime,Authority+"; invalid FOV configuration");
        var point=targetPoint??target.Position;
        if(!peripheral && !VisibilityRules.InFieldOfView(eye,point,angles,fov))
            return new(Visibility.Hidden,GlobalVars.CurTime,Authority+"; outside developer FOV");
        var trace=CGameTrace.Create();
        trace.Fraction=float.NaN;
        Trace.SimpleTrace(eye,point,RayType_t.Line,RnQueryObjectSet.All,
            InteractionLayer.Solid|InteractionLayer.Hitbox,InteractionLayer.None,InteractionLayer.None,
            CollisionGroup.Always,ref trace,observer);
        // SimpleTrace is a no-op before native physics is ready; a sentinel prevents false clear LOS.
        if(!float.IsFinite(trace.Fraction) || trace.Fraction<0 || trace.Fraction>1)
            return new(Visibility.Unknown,GlobalVars.CurTime,Authority+"; physics-unready-or-invalid");
        uint? hit=trace.HitEntity?.EntityHandle;
        bool visible=!trace.StartInSolid && (trace.Fraction>=.999f || hit==target.EntityHandle);
        return new(visible?Visibility.Visible:Visibility.Hidden,GlobalVars.CurTime,peripheral?Authority+"; F1f near enemy trooper peripheral LOS, developer600 radius":Authority,
            NativeClearLOS:visible,NativeTraceFraction:trace.Fraction,NativeStartInSolid:trace.StartInSolid,NativeTraceHit:hit);
    }
}
