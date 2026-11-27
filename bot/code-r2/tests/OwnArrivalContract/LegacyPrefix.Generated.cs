// GENERATED exact execution prefix; all engine/value providers inert. Not a live adapter.
using System.Numerics;
using System.Diagnostics;
using MetaBot.Decision.Motor;
internal static partial class LegacySubject
{
    private static readonly bool OwnArrivalInhibitEnabled=Environment.GetEnvironmentVariable("N5_OWN_ARRIVAL_INHIBIT")=="1";
internal static Vector2 Execute(Actor a,Pawn pawn,Intent intent,bool hotOrderCancelled=false)
{
        Vector3 destination=intent.Stand.HasValue?intent.Stand.Value:pawn.Position;Vector3 move=pawn.Position;
        long started=Stopwatch.GetTimestamp();var brain=pawn.BotBrain;
        Vector3 executionSelf=move;
        bool ownArrivalEnabled=OwnArrivalInhibitEnabled&&a.Executor==LeashMovementExecutor.Ours;
        bool ownExecutionFresh=intent.Actor==a.Handle&&intent.Tick==GlobalVars.TickCount&&a.OwnArrivalIntentLife==a.Life&&a.SelfPoseKnown
            &&PositionEstimate.Finite(executionSelf)&&(!intent.Stand.HasValue||PositionEstimate.Finite(destination));
        bool releaseOwnArrival=ownArrivalEnabled&&a.OwnArrivalFreshness.Observe(a.Life,GlobalVars.CurTime,ownExecutionFresh);
        bool inhibitOwnArrival=ownArrivalEnabled
            &&MetaBot.Movement.Legacy.OwnArrivalInhibit.MustStop(intent.Actor==a.Handle&&intent.Tick==GlobalVars.TickCount&&a.OwnArrivalIntentLife==a.Life,
                a.SelfPoseKnown,intent.Stand.HasValue,intent.MoveRequested,intent.HoldOnly,executionSelf,destination,
                MetaBot.Movement.Legacy.OwnArrivalInhibit.MechanicalRadius,Bot.Contracts.DistanceMetric.SpatialXYZ);
        if(intent.MoveRequested&&intent.Stand.HasValue&&!LeashAiGuard.Stopped&&!inhibitOwnArrival&&!releaseOwnArrival)
        {
            uint identity=a.Executor==LeashMovementExecutor.Valve?brain?.EntityHandle??0:a.Handle;
            var reason=a.NativeOrder.Update(a.Life,identity,pawn.Position,destination,GlobalVars.CurTime,
                retryOutsideArrivalRadius:a.Executor==LeashMovementExecutor.Ours?a.Follower?.ArriveRadius??25:null);
            if(a.Executor==LeashMovementExecutor.Ours)
            {
                if(reason!=MoveOrderReason.None){a.Follower=null;a.BootstrapActive=false;a.NextPath=0;}
                move=Walk(a,pawn,destination);
                // Hint Valve's OWN navigation/facing with our route point. Our final
                // usercmd axes stay authoritative; this never writes native view.
                Vector3 facingGoal=Vector3.DistanceSquared(move,pawn.Position)>1?move:destination;
                bool noOwnPropulsion=OwnArrivalInhibitEnabled
                    &&!MetaBot.Movement.Legacy.OwnArrivalInhibit.HasHorizontalMove(executionSelf,move);
                if(noOwnPropulsion)
                {
                    // A finished/unavailable route is not a request for Valve to navigate
                    // to the stand as a facing fallback. Preserve path retry/backoff state.
                    if(a.NativeFacingOrder.Active&&brain is{IsValid:true})brain.Stop();
                    a.NativeFacingOrder.Clear();a.NeedsJump=false;
                }
                else if(brain is{IsValid:true}&&PositionEstimate.Finite(facingGoal))
                {
                    var facingReason=a.NativeFacingOrder.Update(a.Life,brain.EntityHandle,pawn.Position,facingGoal,GlobalVars.CurTime);
                    if(facingReason!=MoveOrderReason.None)
                    {
                        var receipt=ValveAimResearchAdapter.RequestValveMove(pawn,facingGoal,run:true,tolerance:40);
                        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_FACING_GOAL_RECEIPT",new{actor=a.Handle,team=a.Team,lane=a.Lane,life=a.Life,
                            command=a.NativeInputCalls,tick=GlobalVars.TickCount,phase="frame",reason=facingReason.ToString(),
                            goal=new{x=facingGoal.X,y=facingGoal.Y,z=facingGoal.Z},source="OUR004 waypoint, or OUR stand while route unavailable",
                            movementExecutor="ours",viewOwner="native",receipt});
                    }
                }
                else a.NativeFacingOrder.Clear();
            }
            else if(reason!=MoveOrderReason.None)
            {var receipt=ValveAimResearchAdapter.RequestValveMove(pawn,destination,run:true,tolerance:40);
                EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_MOVE_RECEIPT",new{actor=a.Handle,command=a.NativeInputCalls,tick=GlobalVars.TickCount,phase="frame",goal=new{x=destination.X,y=destination.Y,z=destination.Z},receipt});}
            if(reason!=MoveOrderReason.None)
            {Span<float> values=stackalloc float[4]{Vector3.Distance(pawn.Position,destination),(float)a.Executor,0,(float)Stopwatch.GetElapsedTime(started).TotalMilliseconds};Emit(a,TraceRowType.Parameter,values,(ushort)reason,0x80000000);}
        }
        else
        {
            bool nativeGoalActive=a.Executor==LeashMovementExecutor.Valve?a.NativeOrder.Active:a.NativeFacingOrder.Active;
            bool ownLeaseEntry=ownArrivalEnabled&&inhibitOwnArrival&&!releaseOwnArrival&&(!a.OwnArrivalStopRequested
                ||a.OwnArrivalLeaseLife!=a.Life||a.OwnArrivalLeaseEpoch!=intent.Epoch);
            if(!releaseOwnArrival&&(nativeGoalActive||ownLeaseEntry)&&brain is{IsValid:true})
            {
                if(!hotOrderCancelled)brain.Stop();
                if(ownLeaseEntry)a.OwnArrivalStopRequested=true;
            }
            a.NativeFacingOrder.Clear();a.NativeOrder.Clear();a.Follower=null;a.BootstrapActive=false;a.NeedsJump=false;
        }
        if(!inhibitOwnArrival||releaseOwnArrival)a.OwnArrivalStopRequested=false;
        a.OwnArrivalInhibited=ownArrivalEnabled&&!releaseOwnArrival&&(inhibitOwnArrival
            ||!MetaBot.Movement.Legacy.OwnArrivalInhibit.HasHorizontalMove(executionSelf,move));
        a.OwnArrivalLeaseLife=a.Life;a.OwnArrivalLeaseEpoch=intent.Epoch;
        a.OwnArrivalObservedTick=GlobalVars.TickCount;
        a.OwnArrivalVerticalOffset=intent.Stand.HasValue?destination.Z-executionSelf.Z:0;
        var delta=new Vector2(move.X-pawn.Position.X,move.Y-pawn.Position.Y);float length=delta.Length();
        a.NativeWorldMove=intent.MoveRequested&&length>1?delta/length*Math.Clamp(length/80,0,1):Vector2.Zero;

return a.NativeWorldMove;
}
}

namespace MetaBot.Decision.Motor {

public enum MoveOrderReason : ushort { None=0, Goal=114, Stall=115 }
// Mechanical retry bookkeeping only; the utility policy supplies every goal.
public struct NativeMovementOrder
{
    public bool Active {get;private set;}
    private uint life,brain;private Vector3 goal,progress;private float progressAt;
    public void Clear()=>Active=false;
    public MoveOrderReason Update(uint currentLife,uint currentBrain,Vector3 self,Vector3 destination,float now,float? retryOutsideArrivalRadius=null)
    {
        bool changed=!Active||life!=currentLife||brain!=currentBrain||Vector3.Distance(goal,destination)>=150||now<progressAt;
        if(!changed&&Vector3.Distance(progress,self)>=100){progress=self;progressAt=now;}
        // OUR follower uses XY arrival at its declared radius. Its CURRENT goal
        // can move <150u without a new order, so do not test the cached goal.
        // Omitted radius preserves the existing native-executor/facing contract.
        bool stalled=false;
        if(!changed&&now-progressAt>=3)
        {
            float radius=retryOutsideArrivalRadius??300;
            float remaining=retryOutsideArrivalRadius.HasValue
                ?Vector2.Distance(new(self.X,self.Y),new(destination.X,destination.Y)):Vector3.Distance(self,goal);
            stalled=float.IsFinite(radius)&&radius>=0&&remaining>radius;
        }
        if(changed||stalled)
        {Active=true;life=currentLife;brain=currentBrain;goal=destination;progress=self;progressAt=now;return stalled?MoveOrderReason.Stall:MoveOrderReason.Goal;}
        return MoveOrderReason.None;
    }
}

}
