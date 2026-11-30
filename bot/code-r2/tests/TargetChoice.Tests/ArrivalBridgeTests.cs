using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;

// 176 candidate helper (pre-built, default OFF, not wired). See ValveArrivalBridge.
public class ArrivalBridgeTests
{
    static readonly Vector3 G=new(100,200,30);
    static ValveControlOrder Yield()=>ValveControlPlan.Plan(ValveSchedule.MoveWithoutGoal,"19 MoveWithoutGoal",new ValveControlGoals(G,null),null);
    static ValveControlOrder Move()=>ValveControlPlan.Plan(ValveSchedule.BotPushLane,"18 PushLane",new ValveControlGoals(G,null),null);

    [Fact] public void TheYieldChosenOnArrivalIsBridgedInsideItsWaitOnly()
    {
        var y=Yield();Assert.Equal(ValveControlAction.Yield,y.Action);
        Assert.True(ValveArrivalBridge.Applies(y,true,10.0,10.0,1.5));
        Assert.True(ValveArrivalBridge.Applies(y,true,10.0,11.49,1.5));
        Assert.False(ValveArrivalBridge.Applies(y,true,10.0,11.5,1.5));   // the wait is over: the replica thinks again, the bridge ends
    }
    [Fact] public void ItNeverAppliesWithoutAnArrival_ToAMove_OrToAnotherYield()
    {
        Assert.False(ValveArrivalBridge.Applies(Yield(),false,10.0,10.5,1.5));                                   // a Yield not chosen on arrival is Valve's, released
        Assert.False(ValveArrivalBridge.Applies(Move(),true,10.0,10.5,1.5));
        var other=ValveControlPlan.Plan(ValveSchedule.BotUseAbility,"09",new ValveControlGoals(G,null),null);
        Assert.False(ValveArrivalBridge.Applies(other,true,10.0,10.5,1.5));                                       // NotHosted Yields stay native
    }
    [Fact] public void BadTimesNeverBridge()
    {
        var y=Yield();
        Assert.False(ValveArrivalBridge.Applies(y,true,double.NaN,1,1.5));Assert.False(ValveArrivalBridge.Applies(y,true,1,double.PositiveInfinity,1.5));
        Assert.False(ValveArrivalBridge.Applies(y,true,10,9,1.5));Assert.False(ValveArrivalBridge.Applies(y,true,10,10.1,0));
    }
}
