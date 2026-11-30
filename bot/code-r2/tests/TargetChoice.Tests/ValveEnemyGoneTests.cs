using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// n8 05:58 + n2 06:02: a t-1 enemy whose handle POSITIVELY no longer resolves is cleared by UpdateEnemies before the pick (explained, re-pick);
// one the reader cannot read stays BNE.
public class ValveEnemyGoneTests
{
    static ValveMemoryEntry M(uint h,float x)=>new(h,3,new(x,0,0),true,false,ValveUnitKind.Hero,new(false,false,false,false,false,false,false));
    static ValveShadowObservation Base()=>new ValveShadowObservation(true,900,1000,null,false,false,false,9000,false,false,false,null,null,null)
        {Eye=Vector3.Zero,Team=2,EnemyMemory=[M(8,100)],PickLos=_=>true,BotOrigin=Vector3.Zero,Now=10.1f,RetentionPrevFrame=true,
         CurrentEnemy=7,RepickDeadline=10.2f,EnemyChoiceDirty=false};
    [Fact] public void APositivelyGoneHeldEnemyIsClearedAndRepicked()
    {
        var r=ValveShadow.Think(ValveDifficulty.Medium,Base() with{CurrentEnemyFacts=null,CurrentEnemyGone=true});
        Assert.Equal(8u,r.ReplicaEnemy);
    }
    [Fact] public void AnUnreadableHeldEnemyStaysBaselineNotEstablished()
    {
        foreach(var gone in new bool?[]{null,false})
        {
            var r=ValveShadow.Think(ValveDifficulty.Medium,Base() with{CurrentEnemyFacts=null,CurrentEnemyGone=gone});
            Assert.Null(r.ReplicaEnemy);Assert.Equal(ValveEnemyRetention.RetentionUnknown,r.ReplicaEnemyReason);
        }
    }
    [Fact] public void GoneNeverOverridesAMissingPreviousFrame()
    {
        var r=ValveShadow.Think(ValveDifficulty.Medium,Base() with{RetentionPrevFrame=false,CurrentEnemyGone=true});
        Assert.Equal(ValveEnemyRetention.PrevFrameMissing,r.ReplicaEnemyReason);
    }
    [Fact] public void TheObserverSendsGoneOnlyWhenTheHandlePositivelyFailsToResolve()
    {
        var d=new DirectoryInfo(AppContext.BaseDirectory);while(d is not null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;
        var o=File.ReadAllText(Path.Combine(d!.FullName,"FirstBot","NativeBrainObserver.cs"));
        Assert.Contains("retentionPrevEnemyGone=reselect&&prevPick?.Enemy is{} gone?EntityGone(gone):(bool?)null",o);   // the row logs it for n2's gone-vs-changed count
        Assert.Contains("CurrentEnemyGone=prevPick?.Enemy is{} cg?EntityGone(cg):null",o);
        int i=o.IndexOf("private static bool? EntityGone",StringComparison.Ordinal);var body=o.Substring(i,o.IndexOf("SimTime",i,StringComparison.Ordinal)-i);
        Assert.Contains("Refusal is not null)return null",body);      // a refusal is "cannot tell"
        Assert.Contains("catch(Exception){return null;}",body);       // an exception is "cannot tell"
    }
}
