using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;

// n2 08:41:49: arrival never ended a PUSH_LANE (two tasks): WouldEnd is false on a non-last task, so Tick never ran and TaskIndex never advanced.
public class ArrivalCompletesTests
{
    static readonly ValveBrainFacts F=new(){LaneGoal=true};
    static readonly Vector3 G=new(100,200,30);
    static ValveScheduler Pushing(bool collapse)
    {
        var s=new ValveScheduler(ValveScheduleLadder.Decoded()){CollapseCompletedTasks=collapse};
        s.Tick(0,ValveTaskStatus.Running,ValveCondition.None,F);
        Assert.Equal(ValveSchedule.BotPushLane,s.Current);
        return s;
    }
    static ValveTaskInputs At(Vector3 pawn)=>new(G,pawn,null);

    [Fact]
    public void Off_PawnAtTheGoalNeverEndsThePushLane_TheFailingFirstPin()
    {
        var s=Pushing(false);
        // The host runs Tick only on frames WouldEnd says yes. At task 0 with the pawn on the goal it never does, however long the pawn stands there.
        for(int i=1;i<=500;i++)Assert.False(s.WouldEnd(i,ValveTaskStatus.Running,ValveCondition.None,At(G)));
        Assert.Equal(0,s.TaskIndex);Assert.Equal(ValveSchedule.BotPushLane,s.Current);
    }

    [Fact]
    public void On_ArrivalEndsThePushLaneInOneStepAndTheLadderReselects()
    {
        var s=Pushing(true);
        Assert.True(s.WouldEnd(1,ValveTaskStatus.Running,ValveCondition.None,At(G)));
        var r=s.Tick(1,ValveTaskStatus.Running,ValveCondition.None,F,At(G));
        Assert.Equal(ValveScheduleEnd.Completed,r.Ended);
        Assert.Equal("Completed",r.Cause);
        Assert.Equal(0,s.TaskIndex);        // a fresh schedule began
        Assert.Equal(ValveSchedule.BotPushLane,r.Previous);
    }

    [Fact]
    public void On_OutsideTheToleranceNothingChanges_AndPeekAgreesWithTick()
    {
        var far=G+new Vector3(150,0,0);
        var s=Pushing(true);
        Assert.False(s.WouldEnd(1,ValveTaskStatus.Running,ValveCondition.None,At(far)));
        Assert.Equal(ValveScheduleEnd.None,s.Tick(1,ValveTaskStatus.Running,ValveCondition.None,F,At(far)).Ended);
        Assert.Equal(0,s.TaskIndex);
        // inside 100 u, every status agrees between the peek and the tick
        foreach(var st in new[]{ValveTaskStatus.Running,ValveTaskStatus.Complete})
        {
            var t=Pushing(true);bool peek=t.WouldEnd(2,st,ValveCondition.None,At(G+new Vector3(99,0,0)));
            Assert.Equal(peek,t.Tick(2,st,ValveCondition.None,F,At(G+new Vector3(99,0,0))).Ended!=ValveScheduleEnd.None);
        }
    }

    [Fact]
    public void On_AHostFailedStillWins_AndNoInputsMeansNoCollapse()
    {
        var s=Pushing(true);
        Assert.True(s.WouldEnd(1,ValveTaskStatus.Failed,ValveCondition.None,At(G)));
        Assert.Equal(ValveScheduleEnd.Failed,s.Tick(1,ValveTaskStatus.Failed,ValveCondition.None,F,At(G)).Ended);
        var t=Pushing(true);
        Assert.False(t.WouldEnd(1,ValveTaskStatus.Complete,ValveCondition.None));   // no inputs: the host's Complete advances one task, never a guessed end
    }
}

// n1 08:55: why Resume fires at 250 u. After ARRIVE_RELEASE the adapter's Mode stays Hold and requestedMove=false; native then walks the pawn toward its OWN goal;
// beyond the 250 u radius the Resume suppression ends and the adapter restarts a Move to the same stand. 2bd3d3d does not cure that when the replica re-picks the same stand.
public class SameStandAfterArrivalTests
{
    static readonly Vector3 Stand=new(100,200,30);
    static ValveControlOrder Move(Vector3 g)=>ValveControlPlan.Plan(ValveSchedule.BotPushLane,"r",new ValveControlGoals(g,null),null);
    [Fact] public void SameStandAfterArrivalHoldsAndReleasesToNative()
    {
        var o=ValveControlPlan.AfterArrival(Move(Stand+new Vector3(20,0,0)),Stand);
        Assert.Equal(ValveControlAction.Hold,o.Action);Assert.Null(o.Goal);Assert.Equal("SameStandAfterArrival",o.Cause);Assert.Equal(ValveSchedule.BotPushLane,o.Schedule);
    }
    [Fact] public void ADifferentStandOrANonMoveOrderPassesThroughUnchanged()
    {
        var far=Move(Stand+new Vector3(400,0,0));Assert.Equal(far,ValveControlPlan.AfterArrival(far,Stand));
        var hold=ValveControlPlan.Plan(ValveSchedule.BotIdle,"r",new ValveControlGoals(Stand,null),null);Assert.Equal(hold,ValveControlPlan.AfterArrival(hold,Stand));
        var edge=Move(Stand+new Vector3(100,0,0));Assert.Equal(ValveControlAction.Move,ValveControlPlan.AfterArrival(edge,Stand).Action);   // not strictly inside the tolerance
    }
}
