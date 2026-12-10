using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// n7 for n2 05:49 R3/R4 + 05:53 conditions: the replica's own retention. No Valve value appears in Step's signature.
public class ReplicaEnemyStateTests
{
    static ValveCandidateStates Clean=>new(false,false,false,false,false,false,false);
    static ValveMemoryEntry M(uint h,float x,bool alive=true)=>new(h,3,new(x,0,0),alive,false,ValveUnitKind.Hero,Clean);
    static ValveEnemyPick Step(ReplicaEnemyState s,float now,ref int builds,params ValveMemoryEntry[] mem)
    {
        int n=0;var p=s.Step(now,Vector3.Zero,2,()=>{n++;return mem;},ValveDifficulty.Medium,h=>mem.Cast<ValveMemoryEntry?>().FirstOrDefault(e=>e!.Value.Handle==h),null,_=>true,Vector3.Zero);
        builds+=n;return p;
    }
    static ValveEnemyPick Step(ReplicaEnemyState s,float now,params ValveMemoryEntry[] mem){int b=0;return Step(s,now,ref b,mem);}
    [Fact] public void FirstStepPicksAndArmsTheDeadlineAtNowPlusTheDeclaredInterval()
    {
        var s=new ReplicaEnemyState(1);var p=Step(s,10f,M(7,100));
        Assert.Equal(7u,p.Handle);Assert.Equal(7u,s.Enemy);Assert.Equal(10f+ValveBrainData.RepickSeconds,s.Deadline);Assert.False(s.Dirty);
    }
    [Fact] public void TheEnemyIsKeptBeforeTheDeadlineAndPerceptionIsNotBuilt()
    {
        var s=new ReplicaEnemyState(1);int builds=0;Step(s,10f,ref builds,M(7,100));Assert.Equal(1,builds);
        var p=Step(s,10.1f,ref builds,M(7,100),M(8,10));
        Assert.Equal(7u,p.Handle);Assert.Equal(ValveEnemyRetention.Retained,p.Reason);Assert.Equal(1,builds);   // lazy: not built between deadlines
        Assert.Equal(8u,Step(s,10.2f,ref builds,M(7,100),M(8,10)).Handle);Assert.Equal(2,builds);               // deadline reached: re-pick, nearest wins
    }
    [Fact] public void ARepickAtTheDeadlineClearsDirty()
    {
        var s=new ReplicaEnemyState(1);Step(s,10f,M(7,100));s.Notify(ReplicaDirtyEvent.EnemyLostFromMemory);Assert.True(s.Dirty);
        Assert.Equal(8u,Step(s,10.05f,M(7,100),M(8,10)).Handle);Assert.False(s.Dirty);
    }
    [Fact] public void AnInvalidOrDeadHeldEnemyIsDroppedAtOnceNotAtTheDeadline()
    {
        var s=new ReplicaEnemyState(1);Step(s,10f,M(7,100));
        Assert.Equal(8u,Step(s,10.01f,M(7,100,alive:false),M(8,50)).Handle);
    }
    [Fact] public void OwnDeathForgetsTheHeldEnemy()
    {
        var s=new ReplicaEnemyState(1);Step(s,10f,M(7,100));s.Notify(ReplicaDirtyEvent.OwnDeath);
        Assert.Null(s.Enemy);Assert.Equal(float.NegativeInfinity,s.Deadline);
    }
    [Fact] public void ARepickWithNoCandidateHoldsNoEnemy()
    {
        var s=new ReplicaEnemyState(1);Step(s,10f,M(7,100));
        var p=Step(s,10.3f);Assert.Null(p.Handle);Assert.Null(s.Enemy);Assert.Equal(10.3f+ValveBrainData.RepickSeconds,s.Deadline);
    }
    [Fact] public void AnUnestablishedPickFailsClosedAndLeavesTheStateAlone()
    {
        var s=new ReplicaEnemyState(1);Step(s,10f,M(7,100));var before=s.Snapshot with{RecentDraws=[],LastChange=ReplicaEnemyChange.None};
        var p=s.Step(10.3f,Vector3.Zero,2,()=>null,ValveDifficulty.Medium,_=>M(7,100,alive:false));      // held enemy invalid, perception unavailable: BNE, nothing cleared
        Assert.False(p.BaselineEstablished);Assert.Equal(before,s.Snapshot with{RecentDraws=[]});Assert.Equal(ReplicaEnemyChange.None,s.LastChange);
    }
    [Fact] public void ASeedAndInputsGiveTheSameDeadlinesAndDraws()
    {
        var a=new ReplicaEnemyState(42,jitter:.05f);var b=new ReplicaEnemyState(42,jitter:.05f);var c=new ReplicaEnemyState(43,jitter:.05f);
        foreach(var t in new[]{10f,10.3f,10.6f,10.9f}){Step(a,t,M(7,100),M(8,10));Step(b,t,M(7,100),M(8,10));Step(c,t,M(7,100),M(8,10));}
        Assert.Equal(a.Snapshot.RecentDraws,b.Snapshot.RecentDraws);Assert.Equal(a.Deadline,b.Deadline);
        Assert.NotEqual(a.Snapshot.RecentDraws,c.Snapshot.RecentDraws);
        Assert.All(a.Snapshot.RecentDraws,x=>Assert.InRange(x.Value,0f,.05f));
    }
    [Fact] public void EveryRepickLogsOneDrawEvenWithNoJitterAndTheLogIsCapped()
    {
        var s=new ReplicaEnemyState(7);for(int i=0;i<40;i++)Step(s,10f+i,M(7,100));
        var sn=s.Snapshot;Assert.Equal(40,sn.DrawCount);Assert.Equal(ReplicaEnemyState.DrawLogCap,sn.RecentDraws.Count);Assert.All(sn.RecentDraws,x=>Assert.Equal(0f,x.Value));
        Assert.Equal(7,sn.Seed);Assert.Equal(ValveBrainData.RepickSeconds,sn.Interval);
    }
    [Fact] public void TheChangeTimeMovesOnlyOnARealChange()
    {
        var s=new ReplicaEnemyState(1);Step(s,10f,M(7,100));Assert.Equal(10f,s.Snapshot.TimeEnemyChanged);Assert.Equal(ReplicaEnemyChange.Changed,s.LastChange);
        Step(s,10.3f,M(7,100));Assert.Equal(10f,s.Snapshot.TimeEnemyChanged);Assert.Equal(ReplicaEnemyChange.None,s.LastChange);   // re-picked the same enemy: no stamp
        Step(s,10.6f,M(7,100),M(8,10));Assert.Equal(10.6f,s.Snapshot.TimeEnemyChanged);Assert.Equal(ReplicaEnemyChange.Changed,s.LastChange);
    }
    [Fact] public void AHeldEntityThatNoLongerResolvesIsClearedThenRepickedInTheSameStep()
    {
        var s=new ReplicaEnemyState(1);Step(s,10f,M(7,100));
        var p=Step(s,10.05f,M(8,50));   // 7 is gone from the world
        Assert.Equal(8u,p.Handle);Assert.Equal(10.05f,s.Snapshot.TimeEnemyChanged);Assert.Equal(ReplicaEnemyChange.Changed,s.LastChange);   // cleared, then set: the net change is Changed
        var q=Step(s,10.06f);Assert.Equal(ReplicaEnemyChange.Cleared,s.LastChange);Assert.Null(q.Handle);   // 8 gone and nothing else: cleared, no new enemy
    }
}
