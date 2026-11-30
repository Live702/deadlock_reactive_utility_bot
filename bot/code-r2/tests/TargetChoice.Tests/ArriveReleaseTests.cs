using System.Numerics;
using MetaBot.Decision;
using MetaBot.Decision.Motor;
using Xunit;

namespace TargetChoice.Tests;

// n2 08:31:24 / 08:32:39: Arrived -> Stop at the 60 u hold boundary, then Resume restarts what the Stop ended.
public sealed class ArriveReleaseTests
{
    const float Z=384f;
    static readonly Vector3 Goal=new(500,0,Z);
    static PositionEstimate P(Vector3 v)=>PositionEstimate.From(v,SourceId.Utility);
    static PositionEstimate Own(Vector3 v)=>PositionEstimate.From(v,SourceId.OwnNative);
    static DelegationOrder Step(GoalDelegationAdapter a,float t,float x,Vector3? goal=null,bool forcedGo=true,ulong urgent=0)
        =>a.Update(1,2,1,(int)(t*64),t,Own(new Vector3(x,0,Z)),P(goal??Goal),true,false,urgent,false,
            new DelegationNativeReceipt(true,forcedGo,1,default,default,false),true,1);
    static GoalDelegationAdapter Make(bool on)=>new(){ArriveRelease=on};

    [Fact]
    public void Off_ArrivedStopsThenResumesAt61u_TheTugOfWar()
    {
        var a=Make(false);
        Assert.Equal(DelegationAction.MoveTo,Step(a,0,0).Action);
        var arrived=Step(a,1,460);
        Assert.Equal(DelegationReason.Arrived,arrived.Reason);Assert.Equal(DelegationAction.Stop,arrived.Action);
        var resume=Step(a,1.5f,439,forcedGo:false);
        Assert.Equal(DelegationAction.MoveTo,resume.Action);Assert.Equal(DelegationReason.Resume,resume.Reason);
    }

    [Fact]
    public void On_ArrivalSendsNoStopAndNoResumeInsideR_ForTenSeconds()
    {
        var a=Make(true);Step(a,0,0);
        var arrived=Step(a,1,460);
        Assert.Equal(DelegationReason.Arrived,arrived.Reason);Assert.Equal(DelegationAction.None,arrived.Action);
        for(int i=0;i<40;i++)
        {
            float x=i%2==0?439:455;   // flips across the 60 u boundary, 2D 45-61 u from the goal
            var o=Step(a,1.5f+i*0.25f,x,forcedGo:false);
            Assert.Equal(DelegationAction.None,o.Action);
        }
        Assert.Equal(1,a.ArriveReleases);Assert.True(a.ResumeSuppressed>=20);
    }

    [Fact]
    public void On_MovesAgainBeyondR_AndAtOnceOnAGoalOrUrgentChange()
    {
        var a=Make(true);Step(a,0,0);Step(a,1,460);
        Assert.Equal(DelegationAction.None,Step(a,2,500-250,forcedGo:false).Action);
        var far=Step(a,3,500-251,forcedGo:false);
        Assert.Equal(DelegationAction.MoveTo,far.Action);Assert.Equal(DelegationReason.Resume,far.Reason);

        var b=Make(true);Step(b,0,0);Step(b,1,460);
        var changed=Step(b,2,455,new Vector3(0,900,Z),forcedGo:false);
        Assert.Equal(DelegationAction.MoveTo,changed.Action);Assert.True(changed.Goal.Y>0);

        var c=Make(true);Step(c,0,0);Step(c,1,460);
        Assert.Equal(DelegationAction.MoveTo,Step(c,2,300,urgent:5,forcedGo:false).Action);
    }

    [Fact]
    public void OffAndOn_AreIdenticalUntilTheFirstArrival()
    {
        var off=Make(false);var on=Make(true);
        foreach(var (t,x) in new[]{(0f,0f),(0.8f,80f),(1.6f,160f),(2.4f,240f),(3.2f,330f)})
            Assert.Equal(Step(off,t,x),Step(on,t,x));
    }
}
