using System.Numerics;
using MetaBot.Decision;
using MetaBot.Decision.Motor;
using Xunit;

namespace TargetChoice.Tests;

// n2 08:17:21 (run 172): arrival, leg, drift and progress were tested against the pre-snap goal while the
// pawn was steered to the snapped point, so arrival never fired and reason 17 re-sent the goal ~31/min/bot.
public sealed class GoalDelegationSnapTests
{
    const float Floor=384f;
    static PositionEstimate P(Vector3 v)=>PositionEstimate.From(v,SourceId.Utility);
    static PositionEstimate Own(Vector3 v)=>PositionEstimate.From(v,SourceId.OwnNative);
    // Fake nav: the floor is z=384 under every goal within 500 u.
    static Vector3? Floored(Vector3 g)=>Math.Abs(g.Z-Floor)<=500?new Vector3(g.X,g.Y,Floor):null;
    static GoalDelegationAdapter Make(bool snap)=>new(){GoalSnap=snap?Floored:null};
    static DelegationOrder Step(GoalDelegationAdapter a,float t,Vector3 self,Vector3 goal,bool forcedGo=true,int task=1)
        =>a.Update(1,2,1,(int)(t*64),t,Own(self),P(goal),true,false,0,false,
            new DelegationNativeReceipt(true,forcedGo,task,default,default,false));

    [Fact]
    public void PawnAtSnappedPointWithGoal256Above_ArrivesAndDoesNotReassert()
    {
        var a=Make(true);var goal=new Vector3(500,0,Floor+256);var snapped=new Vector3(500,0,Floor);
        var first=Step(a,0,new Vector3(0,0,Floor),goal);Assert.Equal(DelegationAction.MoveTo,first.Action);
        Assert.NotEqual(DelegationReason.ForcedGoEndedNativeReselect,first.Reason);
        // The pawn stands on the snapped point; FORCED_GO has completed.
        var o=Step(a,1.0f,snapped,goal,forcedGo:false);
        Assert.Equal(DelegationReason.Arrived,o.Reason);
        for(int i=2;i<20;i++)Assert.NotEqual(DelegationAction.MoveTo,Step(a,i*0.75f,snapped,goal,forcedGo:false).Action);
        Assert.Equal(0,a.Reassertions);
    }

    [Fact]
    public void SameScenarioWithSnapOff_KeepsTheLegacyPreSnapGeometry()
    {
        // The failing-first pin: OFF behaviour of df10e53 is unchanged, goal 256 above never counts as arrived.
        var a=Make(false);var goal=new Vector3(500,0,Floor+256);
        Step(a,0,new Vector3(0,0,Floor),goal);
        var o=Step(a,1.0f,new Vector3(500,0,Floor),goal,forcedGo:false);
        Assert.NotEqual(DelegationReason.Arrived,o.Reason);
        Assert.Equal(DelegationAction.MoveTo,o.Action);
    }

    [Fact]
    public void LongLegIsSnappedAndSentLegEqualsDriftAndReachGeometry()
    {
        var a=Make(true);var self=new Vector3(0,0,Floor);var goal=new Vector3(3000,0,Floor+200);
        var o=Step(a,0,self,goal);
        Assert.Equal(DelegationAction.MoveTo,o.Action);
        Assert.Equal(Floor,o.Goal.Z);
        Assert.Equal(1000f,o.Goal.X,1);
        Assert.Equal(DelegationReason.FirstGoal,o.Reason);
    }

    [Fact]
    public void SnapOffAndNullSnapAreBitIdenticalToNoSnap()
    {
        var goals=new[]{new Vector3(500,0,Floor+256),new Vector3(3000,200,Floor+100),new Vector3(10,10,10000)};
        foreach(var g in goals)
        {
            var off=Make(false);var nullSnap=new GoalDelegationAdapter(){GoalSnap=_=>null};var none=new GoalDelegationAdapter();
            for(int i=0;i<6;i++)
            {
                var self=new Vector3(i*50,0,Floor);float t=i*0.8f;
                var a=Step(off,t,self,g);var b=Step(nullSnap,t,self,g);var c=Step(none,t,self,g);
                Assert.Equal(c,a);Assert.Equal(c,b);
            }
        }
    }

    // N5_REPLICA_LEG_ONCE (n2 08:28:40).
    static (DelegationOrder first,DelegationOrder at1,DelegationOrder at2,DelegationOrder at35,DelegationOrder at41,GoalDelegationAdapter a) LegEnd(bool legOnce)
    {
        var a=new GoalDelegationAdapter(){LegOnce=legOnce};var self=new Vector3(0,0,Floor);var goal=new Vector3(800,0,Floor);
        var first=Step(a,0,self,goal);
        var o1=Step(a,1.0f,self,goal,forcedGo:false);
        var o2=Step(a,2.0f,self,goal,forcedGo:false);
        var o35=Step(a,3.5f,self,goal,forcedGo:false);
        var o41=Step(a,4.1f,self,goal,forcedGo:false);
        return (first,o1,o2,o35,o41,a);
    }

    [Fact]
    public void LegOnceOff_ReassertsAtOnceAfterForcedGoEnds()
    {
        var r=LegEnd(false);
        Assert.Equal(DelegationAction.MoveTo,r.at1.Action);
        Assert.Equal(DelegationReason.ForcedGoEndedNativeReselect,r.at1.Reason);
        Assert.Equal(0,r.a.LegHolds);
    }

    [Fact]
    public void LegOnceOn_ReportsTheEndOnceHoldsThenResumes()
    {
        var r=LegEnd(true);
        Assert.Equal(DelegationAction.None,r.at1.Action);
        Assert.Equal(DelegationReason.LegEndedHold,r.at1.Reason);
        Assert.Equal(DelegationAction.None,r.at2.Action);
        Assert.Equal(DelegationReason.None,r.at2.Reason);
        Assert.Equal(DelegationAction.None,r.at35.Action);
        Assert.Equal(DelegationAction.MoveTo,r.at41.Action);
        Assert.Equal(1,r.a.LegHolds);
    }

    [Fact]
    public void LegOnceOn_NeverStopsNative_AndGoalChangeStillMoves()
    {
        var a=new GoalDelegationAdapter(){LegOnce=true};var self=new Vector3(0,0,Floor);
        Step(a,0,self,new Vector3(800,0,Floor));
        Assert.NotEqual(DelegationAction.Stop,Step(a,1.0f,self,new Vector3(800,0,Floor),forcedGo:false).Action);
        var changed=Step(a,1.5f,self,new Vector3(0,900,Floor),forcedGo:false);
        Assert.Equal(DelegationAction.MoveTo,changed.Action);
        Assert.Equal(DelegationReason.GoalChanged,changed.Reason);
    }
}
