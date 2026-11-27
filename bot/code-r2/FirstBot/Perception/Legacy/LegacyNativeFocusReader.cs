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
        if(CBaseEntity.FromHandle(focus) is not{IsValid:true} target)return false;
        context.Candidates[0]=target;
        var frame=PolicyPerception.Capture(context.Pawn,context.Candidates,"native-aim-utility-target",requireSelfShot:true);
        var seen=frame.AdmittedEntities.FirstOrDefault(e=>e.Handle==focus&&e.Alive==true);
        if(seen==null)return false;
        if(NativeEndingObservation.Enabled&&seen.StructureRole is "barrack" or "shrine" or "patron" or "mid-boss")
        {
            var objective=seen.Fields.HasFlag(PolicyField.EndingObjective)?seen.EndingObjective:null;
            if(objective is not{Damageable:true,Transitioning:false}||objective.Phase==1&&objective.OwnPitEligible!=true)
            {chosen=0;return false;}
        }
        // Preserve the original chosen-before-mapping side-effect order, even
        // if a later getter throws. Do not reuse a previous positive admission.
        chosen=seen.Handle;
        var cls=seen.Kind=="Structure"||NativeEndingObservation.Enabled&&seen.StructureRole=="mid-boss"?LeashTargetClass.Tower:seen.Kind=="Trooper"?LeashTargetClass.Minion:LeashTargetClass.Hero;
        result=new(seen.Handle,cls,PositionEstimate.From(seen.Position,SourceId.Admission),
            PolicyFields.VisibleHealthIfAdmitted(seen) is{} hp?Estimate.From(hp,SourceId.OwnNative):default,
            context.Tick,LeashExecutionRules.InRange(PerceptionRange.AssessPoint(context.Pawn.EyePosition,seen.Position,context.Range)),default,true);
        return true;
    }
}
