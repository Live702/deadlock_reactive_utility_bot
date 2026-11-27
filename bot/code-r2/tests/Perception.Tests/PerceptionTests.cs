using Bot.Contracts;
using Bot.Perception;
using Xunit;
public sealed class PerceptionTests
{
    private static FireRayQuery Query(long tick=1)=>new(new(1),
        new(2),new(tick),new(0,0,0),new(10,0,0));
    [Fact] public void SameTickSameGeometryCachesWithoutSpendingTwice()
    {
        var io=new Io();var service=new SynchronousFireRay(io,io);var q=Query();
        var a=service.Check(q,new(1),10,90);var b=service.Check(q,new(1),11,80);
        Assert.Equal(a,b);Assert.True(a.Clear);Assert.Equal(1,io.Spends);Assert.Equal(1,io.Traces);
        service.Check(Query(2),new(2),12,90);Assert.Equal(2,io.Traces);
    }
    [Fact] public void StaleRequestNeverSpendsOrTraces()
    {
        var io=new Io();var result=new SynchronousFireRay(io,io).Check(Query(),new(2),10,90);
        Assert.Equal(KnowledgeState.Unknown,result.State);Assert.False(result.Clear);
        Assert.Equal(0,io.Spends);Assert.Equal(0,io.Traces);
    }
    [Fact] public void DeniedBudgetDoesNotCachePermissionOrCallTrace()
    {
        var io=new Io{Available=false};var service=new SynchronousFireRay(io,io);
        Assert.True(service.Check(Query(),new(1),10,90).BudgetDenied);Assert.Equal(0,io.Traces);
        io.Available=true;Assert.True(service.Check(Query(),new(1),10,90).Clear);Assert.Equal(2,io.Spends);
    }
    [Theory]
    [InlineData(.999f,false,false,true,KnowledgeState.Known)]
    [InlineData(.5f,false,true,true,KnowledgeState.Known)]
    [InlineData(1f,true,true,false,KnowledgeState.Known)]
    [InlineData(.5f,false,false,false,KnowledgeState.Known)]
    [InlineData(float.NaN,false,true,false,KnowledgeState.Unknown)]
    [InlineData(1.1f,false,true,false,KnowledgeState.Unknown)]
    public void TraceSemantics(float fraction,bool solid,bool target,bool clear,KnowledgeState state)
    {
        var io=new Io{Sample=new(fraction,solid,target)};
        var value=new SynchronousFireRay(io,io).Check(Query(),new(1),10,90);
        Assert.Equal(clear,value.Clear);Assert.Equal(state,value.State);
    }
    [Fact] public void GeometryAndTargetChangesNeverReuseCachedRay()
    {
        var io=new Io();var service=new SynchronousFireRay(io,io);var q=Query();
        service.Check(q,new(1),10,90);
        service.Check(q with {Endpoint=new(11,0,0)},new(1),10,90);
        service.Check(q with {Target=new(3)},new(1),10,90);
        Assert.Equal(3,io.Traces);
    }
    [Fact] public void RangePreservesLegacyFormulaAcrossBoundariesAndInvalidInputs()
    {
        var service=new PointRangeAssessmentService();
        float[] values=[-1,0,1,5,float.NaN,float.PositiveInfinity,float.MaxValue];
        foreach(float range in values)foreach(float x in values)
        {
            bool expected=float.IsFinite(x)&&float.IsFinite(range)&&range>=0&&
                System.Numerics.Vector3.DistanceSquared(default,new(x,0,0))<=range*range;
            Assert.Equal(expected,service.Assess(new(0,0,0),new(x,0,0),new(range)).InRange);
        }
        Assert.True(service.Assess(new(0,0,0),new(3,4,0),new(5)).InRange);
        Assert.False(service.Assess(new(0,0,0),new(3,4,.1f),new(5)).InRange);
    }
    private sealed class Io : ISynchronousFireRayBudget,IFireRayBinding
    {
        public int Spends,Traces;public bool Available=true;
        public FireRaySample Sample=new(1,false,false);
        public bool TrySpend(RaySubjectKey actor,EngineTick tick){Spends++;return Available;}
        public FireRaySample Trace(in FireRayQuery query){Traces++;return Sample;}
    }
}
