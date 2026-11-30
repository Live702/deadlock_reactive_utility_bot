using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// n7 for n2 05:49 R3/R4: the replica's own retention. No Valve value appears in Step's signature.
public class ReplicaEnemyStateTests
{
    static ValveCandidateStates Clean=>new(false,false,false,false,false,false,false);
    static ValveMemoryEntry M(uint h,float x,bool alive=true)=>new(h,3,new(x,0,0),alive,false,ValveUnitKind.Hero,Clean);
    static ValveEnemyPick Step(ReplicaEnemyState s,float now,params ValveMemoryEntry[] mem)=>
        s.Step(now,Vector3.Zero,2,mem,ValveDifficulty.Medium,h=>mem.Cast<ValveMemoryEntry?>().FirstOrDefault(e=>e!.Value.Handle==h),null,_=>true,Vector3.Zero);
    [Fact] public void FirstStepPicksAndArmsTheDeadlineAtNowPlusPointTwo()
    {
        var s=new ReplicaEnemyState();var p=Step(s,10f,M(7,100));
        Assert.Equal(7u,p.Handle);Assert.Equal(7u,s.Enemy);Assert.Equal(10f+ValveBrainData.RepickSeconds,s.Deadline);Assert.False(s.Dirty);
    }
    [Fact] public void TheEnemyIsKeptUntilTheDeadlineEvenWhenACloserOneAppears()
    {
        var s=new ReplicaEnemyState();Step(s,10f,M(7,100));
        var p=Step(s,10.1f,M(7,100),M(8,10));
        Assert.Equal(7u,p.Handle);Assert.Equal(ValveEnemyRetention.Retained,p.Reason);
        Assert.Equal(8u,Step(s,10.2f,M(7,100),M(8,10)).Handle);        // deadline reached: re-pick, nearest wins
    }
    [Fact] public void DirtyForcesARepickAndTheRepickClearsIt()
    {
        var s=new ReplicaEnemyState();Step(s,10f,M(7,100));s.MarkDirty();
        Assert.Equal(8u,Step(s,10.05f,M(7,100),M(8,10)).Handle);Assert.False(s.Dirty);
    }
    [Fact] public void AnInvalidHeldEnemyIsDroppedAtOnceNotAtTheDeadline()
    {
        var s=new ReplicaEnemyState();Step(s,10f,M(7,100));
        var p=Step(s,10.01f,M(7,100,alive:false),M(8,50));
        Assert.Equal(8u,p.Handle);
    }
    [Fact] public void ARepickWithNoCandidateHoldsNoEnemy()
    {
        var s=new ReplicaEnemyState();Step(s,10f,M(7,100));
        var p=Step(s,10.3f);Assert.Null(p.Handle);Assert.Null(s.Enemy);Assert.Equal(10.3f+ValveBrainData.RepickSeconds,s.Deadline);
    }
    [Fact] public void AnUnestablishedPickFailsClosedAndLeavesTheStateAlone()
    {
        var s=new ReplicaEnemyState();Step(s,10f,M(7,100));var before=(s.Enemy,s.Deadline,s.Dirty);
        var p=s.Step(10.3f,Vector3.Zero,2,null,ValveDifficulty.Medium,_=>null);      // memory not captured: BNE
        Assert.False(p.BaselineEstablished);Assert.Equal(before,(s.Enemy,s.Deadline,s.Dirty));
    }
    [Fact] public void ItIsDeterministicAndResetStartsOver()
    {
        var a=new ReplicaEnemyState();var b=new ReplicaEnemyState();
        foreach(var t in new[]{10f,10.1f,10.2f,10.5f}){var x=Step(a,t,M(7,100),M(8,10));var y=Step(b,t,M(7,100),M(8,10));Assert.Equal((x.Handle,x.Reason),(y.Handle,y.Reason));}
        a.Reset();Assert.Null(a.Enemy);Assert.Equal(float.NegativeInfinity,a.Deadline);
    }
}
