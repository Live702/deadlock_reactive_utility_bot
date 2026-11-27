using Bot.Contracts;
using Bot.Utility;
using Xunit;

public class EndingRouteLaneTests
{
    private static readonly MessageEnvelope Env=new(new(new(1),new(2),new(1),new(1)),new(new(100),new(10),default),new(116),new(1),new(1),new(6875));
    private static EndingSituation Self()=>new(Env,true,2,new(0,0,0),1000,1000,1200,80,0,1);
    private static EndingObjective Patron(EndingObjectiveKind kind)=>new(new(new(7),new(1),new(1)),3,kind,new(6000,0,0),true,true,false,null,false,null,4000,true);
    private static readonly int[] PhysicalLanes=[1,4,6];
    private static int Route(bool enabled,EndingObjectiveKind kind,int lane,int actorLane)
        =>EndingRouteLanePolicy.Resolve(enabled,kind,lane,actorLane,PhysicalLanes.Contains(lane),PhysicalLanes.Contains(actorLane));

    [Theory][InlineData(1)][InlineData(4)][InlineData(6)]
    public void PatronLaneThreeGetsActorsExistingPhysicalGeometry(int actorLane)
    {
        Assert.Equal(actorLane,Route(true,EndingObjectiveKind.Patron,3,actorLane));
        Assert.Equal(actorLane,Route(true,EndingObjectiveKind.PatronPit,3,actorLane));
        Assert.Equal(3,Route(false,EndingObjectiveKind.Patron,3,actorLane));
        Assert.Equal(3,Route(false,EndingObjectiveKind.PatronPit,3,actorLane));
    }

    [Theory][InlineData(EndingObjectiveKind.BaseGuardian)][InlineData(EndingObjectiveKind.Shrine)][InlineData(EndingObjectiveKind.MidBoss)]
    public void OtherObjectiveKindsKeepTheirOriginalRoute(EndingObjectiveKind kind)
    {
        Assert.Equal(3,Route(true,kind,3,1));
    }

    [Theory][InlineData(0)][InlineData(2)][InlineData(3)][InlineData(5)]
    public void InvalidPhysicalLaneCannotInventGeometry(int actorLane)
        =>Assert.Equal(3,EndingRouteLanePolicy.Resolve(true,EndingObjectiveKind.Patron,3,actorLane,false,true));

    [Fact] public void MissingActorGeometryAndExistingObjectiveGeometryArePreserved()
    {
        Assert.Equal(3,EndingRouteLanePolicy.Resolve(true,EndingObjectiveKind.Patron,3,1,false,false));
        Assert.Equal(3,EndingRouteLanePolicy.Resolve(true,EndingObjectiveKind.Patron,3,1,true,true));
        foreach(int lane in PhysicalLanes)Assert.Equal(lane,Route(true,EndingObjectiveKind.Patron,lane,6));
    }

    [Theory][InlineData(EndingObjectiveKind.Patron)][InlineData(EndingObjectiveKind.PatronPit)]
    public void LaneThreeReplayOffersBoundedStageOnlyWhenGroundedWaveIsSafe(EndingObjectiveKind kind)
    {
        var objective=Patron(kind);var candidate=EndingTuningPolicy.Evaluate(true,Self(),new(objective,3,null));
        EndingStageProposal Stage(bool enabled,bool waveKnown,bool? safe)
        {
            int lane=Route(enabled,kind,3,4);
            Optional<WorldPoint> wave=lane==4&&waveKnown?new(true,new(5000,0,0)):default;
            return EndingTuningPolicy.Stage(new(candidate,Self().Self,true,wave,safe));
        }
        Assert.False(Stage(false,true,true).Offer);
        var corrected=Stage(true,true,true);Assert.True(corrected.Offer);
        Assert.Equal(new WorldPoint(800,0,0),corrected.Point);Assert.False(corrected.RetainOwnStand);
        Assert.False(Stage(true,false,true).Offer);Assert.False(Stage(true,true,false).Offer);Assert.False(Stage(true,true,null).Offer);
        Assert.False(candidate.RequestFire);Assert.False(candidate.Focus.HasValue);
        Assert.False(EndingTuningPolicy.Evaluate(true,Self() with{Unlocked=false},new(objective,4,null)).Available);
    }

    [Fact] public void RoutingDoesNotGrantPitFireAndReadyStandDoesNotNeedRoute()
    {
        var objective=Patron(EndingObjectiveKind.PatronPit) with{Position=new(600,0,0),SeenNow=true,Damageable=true,OwnPitEligible=false};
        var blocked=EndingTuningPolicy.Evaluate(true,Self(),new(objective,Route(true,objective.Kind,3,4),null));
        Assert.False(blocked.RequestFire);Assert.False(blocked.Focus.HasValue);
        var ready=EndingTuningPolicy.Evaluate(true,Self(),new(objective with{OwnPitEligible=true},3,null));
        Assert.True(ready.RequestFire);var hold=EndingTuningPolicy.Stage(new(ready,Self().Self,true,default,null));
        Assert.True(hold.RetainOwnStand);Assert.Equal(Self().Self,hold.Point);
        Assert.True(EndingTuningPolicy.FinalScore(ready,.6f,10000,0)<0);
    }
}
