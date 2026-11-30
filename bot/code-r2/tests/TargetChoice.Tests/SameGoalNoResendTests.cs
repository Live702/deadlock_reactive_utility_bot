using System.Numerics;
using MetaBot.Decision;
using MetaBot.Decision.Motor;
using Xunit;

namespace TargetChoice.Tests;

// n7 10:28 (run180, tested): 753/988 GoalChanged MoveTos re-send a bit-identical goal. Code reading: with the utility owning the goal lifecycle, a changed
// utility goal IDENTITY (CommonGoalState mints a new id when its objective key flips or the point leaves its tolerance) sets `changed` even when the
// destination is the same point the pawn is already travelling to.
public sealed class SameGoalNoResendTests
{
    const float Z=384f;
    static readonly Vector3 Goal=new(2000,0,Z);
    static PositionEstimate P(Vector3 v)=>PositionEstimate.From(v,SourceId.Utility);
    static PositionEstimate Own(Vector3 v)=>PositionEstimate.From(v,SourceId.OwnNative);
    static DelegationOrder Step(GoalDelegationAdapter a,float t,float x,ulong id,Vector3? goal=null)
        =>a.Update(1,2,1,(int)(t*64),t,Own(new Vector3(x,0,Z)),P(goal??Goal),true,false,0,false,
            new DelegationNativeReceipt(true,true,1,default,default,false),true,id);
    static GoalDelegationAdapter Make(bool on)=>new(){SameGoalNoResend=on};

    [Fact] public void Off_ANewIdentityOnTheSameDestinationResendsGoalChanged()
    {
        var a=Make(false);Step(a,0,0,1);
        var o=Step(a,0.4f,40,2);
        Assert.Equal(DelegationAction.MoveTo,o.Action);Assert.Equal(DelegationReason.GoalChanged,o.Reason);
    }
    [Fact] public void On_ANewIdentityOnTheSameDestinationSendsNothing_EverySecondFrame()
    {
        var a=Make(true);Assert.Equal(DelegationAction.MoveTo,Step(a,0,0,1).Action);
        for(int i=1;i<=20;i++)Assert.Equal(DelegationAction.None,Step(a,i*0.4f,i*40,(ulong)(i+1)).Action);
    }
    [Fact] public void On_ADifferentDestinationStillSendsGoalChanged()
    {
        var a=Make(true);Step(a,0,0,1);
        var o=Step(a,0.4f,40,2,Goal+new Vector3(0,600,0));
        Assert.Equal(DelegationAction.MoveTo,o.Action);Assert.Equal(DelegationReason.GoalChanged,o.Reason);
    }
    [Fact] public void On_TheFirstGoalAndAnOwnerChangeAreUnaffected()
    {
        var a=Make(true);Assert.Equal(DelegationReason.FirstGoal,Step(a,0,0,1).Reason);
        var o=a.Update(2,2,1,64,1f,Own(new Vector3(40,0,Z)),P(Goal),true,false,0,false,new DelegationNativeReceipt(true,true,1,default,default,false),true,2);
        Assert.Equal(DelegationReason.OwnerChanged,o.Reason);
    }
    [Fact] public void FlagIsDefaultOffAndWired()
    {
        string R(string f)=>System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(Path.Combine(Root(),"FirstBot",f)),@"//[^\n]*","");
        Assert.Contains("SameGoalNoResend=Enabled&&Environment.GetEnvironmentVariable(\"N5_REPLICA_SAME_GOAL_NO_RESEND\")==\"1\"",R("ReplicaControl.cs"));
        Assert.Contains("SameGoalNoResend=MetaBot.ReplicaControlFlag.SameGoalNoResend",R("LeashingNativeController.cs"));
    }
    static string Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!.FullName;}
}
