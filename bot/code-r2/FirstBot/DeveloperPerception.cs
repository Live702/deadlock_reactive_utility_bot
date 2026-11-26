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
    internal static unsafe VisibilityEvidence ObserveFrom(CBaseEntity observer,Vector3 eye,Vector3 angles,CBaseEntity target,Vector3? targetPoint=null)
    {
        if(!Enabled) return new(Visibility.Unknown,GlobalVars.CurTime,"disabled developer LOS producer; no visibility admission");
        if(FieldOfView is not {} fov) return new(Visibility.Unknown,GlobalVars.CurTime,Authority+"; invalid FOV configuration");
        Vector3 point;
        if(targetPoint is{} cached)point=cached;
        else if(!NativeAimGeometry.TryBodyPoint(target,out point))
            return new(Visibility.Unknown,GlobalVars.CurTime,Authority+"; unavailable body geometry");
        if(!AimGeometry.Finite(eye)||!AimGeometry.Finite(point))
            return new(Visibility.Unknown,GlobalVars.CurTime,Authority+"; invalid body geometry");
        if(!VisibilityRules.InFieldOfView(eye,point,angles,fov))
            return new(Visibility.Hidden,GlobalVars.CurTime,Authority+"; outside developer FOV");
        var hit=NativeSight.TraceLine(observer,target,eye,point,out var trace);
        PerceptionProducerDiagnostics.TraceResult(observer,target,eye,point,trace,hit);
        var state=SightRules.Line(trace.Fraction,trace.StartInSolid,hit);
        return new(state,GlobalVars.CurTime,Authority+"; shared body/friendly-excluded/structure-family sight");
    }
}
