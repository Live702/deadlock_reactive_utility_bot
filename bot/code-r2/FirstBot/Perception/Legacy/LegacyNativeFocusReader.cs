using DeadworksManaged.Api;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Motor;
using MetaBot.Model;
namespace MetaBot.Perception.Legacy;

// Native binding inside the private migration facade, to be separated in step7.
internal readonly record struct NativeFocusContext(CCitadelPlayerPawn Pawn,CBaseEntity[] Candidates,float Range,int Tick);
internal sealed class LegacyNativeFocusReader:ILegacyFocusReader<NativeFocusContext>
{
    internal static readonly LegacyNativeFocusReader Instance=new();
    public bool TryRead(uint focus,in NativeFocusContext context,ref uint chosen,out LeashTarget result)
    {
        result=default;
        if(CaptureInvalidTarget("focus-resolve",focus,CBaseEntity.FromHandle(focus),out var target))/* CAPTURE_ONLY_BEGIN */{LeashingNativeController.CaptureRefreshStatus("Skipped","InvalidTarget");/* CAPTURE_ONLY_END */return false;/* CAPTURE_ONLY_BEGIN */}/* CAPTURE_ONLY_END */
        UtilityBoundaryCapture.Current?.Add("nativeTargetEligible",true); // CAPTURE_ONLY
        context.Candidates[0]=target;
        var frame=PolicyPerception.Capture(context.Pawn,context.Candidates,"native-aim-utility-target",requireSelfShot:true);
        LeashingNativeController.CaptureAdmission("native-aim-utility-target",frame);LeashingNativeController.CaptureRefreshStatus("Captured"); // CAPTURE_ONLY
        var seen=frame.AdmittedEntities.FirstOrDefault(e=>e.Handle==focus&&e.Alive==true);
        if(seen==null)return false;
        // Preserve the original chosen-before-mapping side-effect order, even
        // if a later getter throws. Do not reuse a previous positive admission.
        chosen=seen.Handle;
        var cls=seen.Kind=="Structure"?LeashTargetClass.Tower:seen.Kind=="Trooper"?LeashTargetClass.Minion:LeashTargetClass.Hero;
        result=new(seen.Handle,cls,PositionEstimate.From(seen.Position,SourceId.Admission),
            PolicyFields.VisibleHealthIfAdmitted(seen) is{} hp?Estimate.From(hp,SourceId.OwnNative):default,
            context.Tick,LeashExecutionRules.InRange(PerceptionRange.AssessPoint(UtilityBoundaryCapture.Tap("pawn.EyePosition",context.Pawn.EyePosition),seen.Position,context.Range)),default,true);
        return true;
    }/* CAPTURE_ONLY_BEGIN */
    private static bool CaptureInvalidTarget(string name,uint handle,CBaseEntity? value,[System.Diagnostics.CodeAnalysis.NotNullWhen(false)]out CBaseEntity? target)
    {target=UtilityBoundaryCapture.TapResolved(name,handle,value);return target==null||!UtilityBoundaryCapture.TapEntity("target.IsValid",target,target.IsValid);}
/* CAPTURE_ONLY_END */
}
