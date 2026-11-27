// GENERATED exact production methods/blocks. Provider stubs are separate.
#nullable enable
#pragma warning disable CS0649, CS0169, CS0414, CS0618
using System.Numerics;
using MetaBot.Perception.Legacy;
using Bot.Contracts;
using Bot.Utility;
using EntityKind=MetaBot.Decision.EntityKind;
using NavPath=Bot.Replay.Production.Route;
using System.Diagnostics;
using ActivityKind=MetaBot.Decision.Selection.ActivityKind;
using ActivityContext=MetaBot.Decision.Activities.ActivityContext;
using System.Text.Json;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Assessments;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Parameters;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using MetaBot.Decision.Scheduling;
using MetaBot.Decision.Trace;
using MetaBot.Decision.Fixtures;
namespace Bot.Replay.Production;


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
        // Preserve the original chosen-before-mapping side-effect order, even
        // if a later getter throws. Do not reuse a previous positive admission.
        chosen=seen.Handle;
        var cls=seen.Kind=="Structure"?LeashTargetClass.Tower:seen.Kind=="Trooper"?LeashTargetClass.Minion:LeashTargetClass.Hero;
        result=new(seen.Handle,cls,PositionEstimate.From(seen.Position,SourceId.Admission),
            PolicyFields.VisibleHealthIfAdmitted(seen) is{} hp?Estimate.From(hp,SourceId.OwnNative):default,
            context.Tick,LeashExecutionRules.InRange(PerceptionRange.AssessPoint(context.Pawn.EyePosition,seen.Position,context.Range)),default,true);
        return true;
    }
}
