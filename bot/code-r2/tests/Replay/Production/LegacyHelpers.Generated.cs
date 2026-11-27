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


// Movement-side outcome producer. No scoring, perception query or policy choice.
#pragma warning disable CS0618
internal sealed class LegacyMovementRouteReporter
{
    private NavPath? previousPath;private int previousIndex=-1;
    private OwnedValues<WorldPoint> points=OwnedValues<WorldPoint>.Empty;
    internal LegacyRouteContribution Capture(uint actor,uint life,int tick,NavPathFollower? follower,Vector3 requestedGoal)
    {
        bool active=follower is{IsFinished:false};
        if(!active){previousPath=null;previousIndex=-1;points=OwnedValues<WorldPoint>.Empty;}
        else if(!ReferenceEquals(previousPath,follower!.Path)||previousIndex!=follower.Index||CoordinatesChanged(follower))
        {
            var path=follower.Path;int count=path.Waypoints.Count-follower.Index;
            Span<WorldPoint> copy=count<=128?stackalloc WorldPoint[count]:new WorldPoint[count];
            for(int i=0;i<count;i++){var p=path.Waypoints[follower.Index+i].Position;copy[i]=new(p.X,p.Y,p.Z);}
            points=new(copy);previousPath=path;previousIndex=follower.Index;
        }
        // Life/tick identify the current observation of the legacy cache. They do
        // not certify a current native execution lease or repair old route policy.
        return new(new(actor),new(life),new(tick),active,new(requestedGoal.X,requestedGoal.Y,requestedGoal.Z),points);
    }
    private bool CoordinatesChanged(NavPathFollower follower)
    {
        var source=follower.Path.Waypoints;int count=source.Count-follower.Index;
        if(points.Count!=count)return true;
        for(int i=0;i<count;i++)
        {
            var p=source[follower.Index+i].Position;var prior=points[i];
            if(BitConverter.SingleToInt32Bits(p.X)!=BitConverter.SingleToInt32Bits(prior.X)
                ||BitConverter.SingleToInt32Bits(p.Y)!=BitConverter.SingleToInt32Bits(prior.Y)
                ||BitConverter.SingleToInt32Bits(p.Z)!=BitConverter.SingleToInt32Bits(prior.Z))return true;
        }
        return false;
    }
}
#pragma warning restore CS0618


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
