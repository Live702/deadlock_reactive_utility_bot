using Bot.Contracts;
using Bot.Utility;
using Xunit;

public class RunePlatformAccessTests
{
    static readonly WorldPoint West=new(-3936,136,912),East=new(3936,-128,912);
    static readonly BotSession Owner=new(new(1),new(2),new(1),new(1));
    static readonly RunePlatformRoute Route=new(1,77,new(3944,-824,376),new(3936,-128,912),East);
    [Fact]public void PublicVisitIsNearestAndBoundedEvenIfOtherUtilityScoresAreNegative()
    {
        Assert.False(RunePlatformAccessPolicy.PublicVisitEligible(1,new(-7000,0,376),West,East));
        Assert.True(RunePlatformAccessPolicy.PublicVisitEligible(1,new(2800,0,376),West,East));
        Assert.False(RunePlatformAccessPolicy.PublicVisitEligible(0,new(2800,0,376),West,East));
        Assert.False(RunePlatformAccessPolicy.PublicVisitEligible(1,new(float.NaN,0,0),West,East));
    }
    [Fact]public void RuntimeObservedBoundsRespectRotationAndScale()
    {
        Assert.True(RunePlatformAccessPolicy.Bounds(new(3944,-824,680),new(-10,-20,-300),new(30,20,300),new(0,180,0),1,out var b));
        Assert.Equal(3944,b.Lower.X,2);Assert.Equal(-824,b.Lower.Y,2);Assert.Equal(380,b.Lower.Z);Assert.Equal(980,b.Upper.Z);
        Assert.True(RunePlatformAccessPolicy.Bounds(new(0,0,0),new(-10,-10,-50),new(10,10,50),new(0,0,0),2,out var scaled));
        Assert.Equal(-100,scaled.Lower.Z);Assert.Equal(100,scaled.Upper.Z);
    }
    [Theory][InlineData(10,0,1)][InlineData(0,10,1)][InlineData(0,0,0)]
    public void TiltedOrMissingScaleCannotCreateAClimbEndpoint(float pitch,float roll,float scale)
        =>Assert.False(RunePlatformAccessPolicy.Bounds(new(3944,-824,680),new(-10,-10,-300),new(10,10,300),new(pitch,0,roll),scale,out _));
    [Fact]public void LowerAndUpperSnapMustActuallyMatchObservedGeometry()
    {
        var bounds=new RuneRopeBounds(new(3944,-824,380),new(3944,-824,980));
        Assert.True(RunePlatformAccessPolicy.QualifiedRoute(bounds,Route.Entry,Route.Upper,East));
        Assert.False(RunePlatformAccessPolicy.QualifiedRoute(bounds,new(3944,-824,0),Route.Upper,East));
        Assert.False(RunePlatformAccessPolicy.QualifiedRoute(bounds,Route.Entry,new(3936,-128,336),East));
        Assert.False(RunePlatformAccessPolicy.QualifiedRoute(bounds,Route.Entry,new(4000,-128,912),East));
    }
    [Fact]public void LowerFloorDoesNotBecomePickupArrivalFromItsXYPosition()
    {
        var lower=RunePlatformAccessPolicy.Step(Route,new(3936,-128,336),true,false,0);
        Assert.Equal(RunePlatformStage.ApproachAccess,lower.Stage);Assert.Equal(Route.Entry,lower.Destination);
        var attach=RunePlatformAccessPolicy.Step(Route,Route.Entry,true,true,0);Assert.Equal(RunePlatformStage.Attach,attach.Stage);
        var climb=RunePlatformAccessPolicy.Step(Route,new(3944,-824,650),false,true,2);Assert.Equal(RunePlatformStage.Climb,climb.Stage);
        var upper=RunePlatformAccessPolicy.Step(Route,new(3944,-824,912),true,false,0);Assert.Equal(RunePlatformStage.ApproachPickup,upper.Stage);
        var close=RunePlatformAccessPolicy.Step(Route,new(3936,-178,912),true,false,0);Assert.Equal(RunePlatformStage.InMeleeRange,close.Stage);
    }
    [Fact]public void AirborneUpperElevationDoesNotSendBotBackToLowerAccessOrClaimMeleeArrival()
    {
        var step=RunePlatformAccessPolicy.Step(Route,East,false,false,0);
        Assert.Equal(Route.Upper,step.Destination);Assert.Equal(RunePlatformStage.ApproachPickup,step.Stage);
        Assert.Contains("Unconfirmed",step.Reason);
    }
    [Fact]public void ConstructedAccessToHeavyRequiresEveryNativeObservationToArriveInOrder()
    {
        var input=new RuneRopeInputPolicy();input.Begin(Owner,77,0);
        var step=RunePlatformAccessPolicy.Step(Route,Route.Entry,true,true,0);
        Assert.True(input.Tick(Owner,0,true,step.Stage,true,true,true,false).Attach);
        step=RunePlatformAccessPolicy.Step(Route,new(3944,-824,650),false,true,2);
        Assert.True(input.Tick(Owner,.5,true,step.Stage,true,false,true,true).Ascend);
        step=RunePlatformAccessPolicy.Step(Route,new(3944,-824,912),true,false,0);
        Assert.Equal(RunePlatformStage.ApproachPickup,step.Stage);
        var melee=new RuneMeleeState();var pickup=new EntityRef(new(99),new(1),Owner.Match);
        melee.Selected(Owner,pickup,1);
        Assert.Equal(RuneMeleeAction.None,melee.Tick(new(Owner,64,1,pickup,true,true,true,true,false,true,true,true)).Action);
        step=RunePlatformAccessPolicy.Step(Route,new(3936,-178,912),true,false,0);
        Assert.Equal(RunePlatformStage.InMeleeRange,step.Stage);
        Assert.Equal(RuneMeleeAction.None,melee.Tick(new(Owner,65,1.1,pickup,true,true,true,true,true,false,true,true)).Action);
        Assert.Equal(RuneMeleeAction.HoldHeavy,melee.Tick(new(Owner,66,1.2,pickup,true,true,true,true,true,true,true,true)).Action);
        Assert.Equal(RuneMeleeAction.Release,melee.Tick(new(Owner,118,2.02,pickup,true,true,true,true,true,true,true,false)).Action);
        // This is an inert constructed pipeline, not a native hit or pickup event.
    }
    [Fact]public void FacingLeaseRequiresCurrentOwnActiveInteractivePickupWithinExistingRadius()
    {
        Assert.True(RunePlatformAccessPolicy.MayFacePickup(true,true,true,true,85));
        Assert.False(RunePlatformAccessPolicy.MayFacePickup(true,true,true,true,86));
        Assert.False(RunePlatformAccessPolicy.MayFacePickup(false,true,true,true,40));
        Assert.False(RunePlatformAccessPolicy.MayFacePickup(true,false,true,true,40));
        Assert.False(RunePlatformAccessPolicy.MayFacePickup(true,true,null,true,40));
        Assert.False(RunePlatformAccessPolicy.MayFacePickup(true,true,true,false,40));
    }
    [Fact]public void ThreeOrdinaryAttachAttemptsAreBoundedAndRequireActualOwnRopeProximity()
    {
        var state=new RuneRopeInputPolicy();state.Begin(Owner,77,0);
        Assert.False(state.Tick(Owner,0,true,RunePlatformStage.Attach,true,true,null,false).Attach);
        Assert.True(state.Tick(Owner,0,true,RunePlatformStage.Attach,true,true,true,false).Attach);
        Assert.True(state.Tick(Owner,.2,true,RunePlatformStage.Attach,true,false,true,false).Attach);
        Assert.False(state.Tick(Owner,.3,true,RunePlatformStage.Attach,true,true,true,false).Attach);
        Assert.True(state.Tick(Owner,1,true,RunePlatformStage.Attach,true,true,true,false).Attach);
        Assert.True(state.Tick(Owner,2,true,RunePlatformStage.Attach,true,true,true,false).Attach);
        Assert.False(state.Tick(Owner,3,true,RunePlatformStage.Attach,true,true,true,false).Attach);Assert.Equal(3,state.Attempts);
    }
    [Fact]public void OwnMatchingNativeAttachmentIsRequiredForBoundedAscent()
    {
        var state=new RuneRopeInputPolicy();state.Begin(Owner,77,0);
        Assert.False(state.Tick(Owner,0,true,RunePlatformStage.Climb,false,true,true,true).Ascend);
        Assert.False(state.Tick(Owner,0,true,RunePlatformStage.Climb,true,true,true,false).Ascend);
        Assert.True(state.Tick(Owner,1,true,RunePlatformStage.Climb,true,false,false,true).Ascend);
        Assert.False(state.Tick(Owner,9,true,RunePlatformStage.Climb,true,true,true,true).Ascend);
        Assert.False(state.Tick(Owner,10,false,RunePlatformStage.Climb,true,true,true,true).Ascend);
    }
    [Fact]public void OrdinaryCommandsProduceOnePressThenThirtyContinuousHeldSamples()
    {
        ulong up=RuneRopeInputPolicy.UpHeld,attack=1;
        var first=RuneRopeInputPolicy.Compose(Owner,Owner,100,101,true,up,false,0,false,false,attack|RuneRopeInputPolicy.Down,attack|RuneRopeInputPolicy.Down,0);
        Assert.True(first.Applied);Assert.True(first.Owned);Assert.Equal(up|attack,first.Held);Assert.Equal(up|attack,first.Changed);
        var last=first;
        for(int i=0;i<30;i++)
        {
            last=RuneRopeInputPolicy.Compose(Owner,Owner,101+i,102+i,true,up,last.Owned,last.Delivered,true,false,attack,up,up);
            Assert.Equal(up|attack,last.Held);Assert.Equal(0UL,last.Changed&up);Assert.Equal(0UL,last.Scroll&up);
            Assert.Equal(0UL,last.Held&last.Changed&up); // native pressed decoder: no detach press
        }
        var released=RuneRopeInputPolicy.Compose(Owner,Owner,131,132,false,up,last.Owned,last.Delivered,true,false,attack|up,0,0);
        Assert.False(released.Owned);Assert.Equal(attack,released.Held);Assert.Equal(up,released.Changed);
        Assert.Equal(0UL,released.Held&released.Changed&up); // falling edges are not presses
    }
    [Fact]public void CommandStaleLifeChangeAttachRaceAndRoofCompletionCannotRepress()
    {
        ulong up=RuneRopeInputPolicy.UpHeld;
        Assert.False(RuneRopeInputPolicy.Compose(Owner,Owner,101,100,true,up,false,0,false,false,0,0,0).Applied);
        var stale=RuneRopeInputPolicy.Compose(Owner,Owner,100,102,true,up,true,up,true,false,up,0,0);
        Assert.Equal(0UL,stale.Held);Assert.False(stale.Owned);
        var next=Owner with{Life=new(2)};
        Assert.False(RuneRopeInputPolicy.Compose(Owner,next,100,101,true,up,true,up,false,false,0,0,0).Applied);
        var race=RuneRopeInputPolicy.Compose(Owner,Owner,100,101,true,up,false,0,true,false,0,0,0);
        Assert.False(race.Applied);Assert.Equal(0UL,race.Changed);
        var roof=RuneRopeInputPolicy.Compose(Owner,Owner,100,101,true,up,true,up,false,true,up,0,0);
        Assert.False(roof.Owned);Assert.Equal(0UL,roof.Held);Assert.Equal(up,roof.Changed);
        Assert.False(RuneRopeInputPolicy.Compose(Owner,Owner,100,102,true,up,false,0,false,false,1,0,0).Applied);
    }
    [Fact]public void HeavyMeleeOrdinaryHoldNeverRepressesAndInterruptReleasesOnlyWeaponOne()
    {
        ulong mask=1UL<<32;var step=RuneHeldButtonPolicy.Compose(Owner,Owner,10,11,true,true,false,mask,1,1,0);
        Assert.True(step.Owned);Assert.Equal(mask|1,step.Held);Assert.Equal(mask|1,step.Changed);
        for(int i=0;i<52;i++)
        {
            step=RuneHeldButtonPolicy.Compose(Owner,Owner,11+i,12+i,true,true,step.Owned,mask,1,mask,mask);
            Assert.Equal(mask|1,step.Held);Assert.Equal(0UL,step.Changed&mask);Assert.Equal(0UL,step.Scroll&mask);
        }
        var done=RuneHeldButtonPolicy.Compose(Owner,Owner,64,65,false,true,true,mask,mask|1,0,0);
        Assert.False(done.Owned);Assert.Equal(1UL,done.Held);Assert.Equal(mask,done.Changed);
        Assert.False(RuneHeldButtonPolicy.Compose(Owner,Owner with{Life=new(2)},64,65,true,true,true,mask,0,0,0).Applied);
    }
    [Fact]public void RouteRiskRetainsOriginalCostsAndAddsOnlyWorseExistingCosts()
    {
        Assert.Equal(10f,RunePlatformAccessPolicy.RouteScore(10,100,50,5,8));
        Assert.Equal(-100f,RunePlatformAccessPolicy.RouteScore(10,100,200,5,-5));
        Assert.Null(RunePlatformAccessPolicy.RouteScore(10,0,0,null,5));
        Assert.Null(RunePlatformAccessPolicy.RouteScore(10,0,float.NaN,5,5));
    }
    [Fact]public void LifeChangeCannotCarryAnOldClimbAttemptOrRenewTheSameTrip()
    {
        var state=new RuneRopeInputPolicy();state.Begin(Owner,77,0);
        state.Tick(Owner,0,true,RunePlatformStage.Attach,true,true,true,false);state.Begin(Owner,77,.1);
        Assert.Equal(1,state.Attempts);
        var next=Owner with{Life=new(2)};Assert.False(state.Tick(next,.2,true,RunePlatformStage.Climb,true,true,true,true).Ascend);
        state.Begin(next,77,1);Assert.Equal(0,state.Attempts);Assert.True(state.Tick(next,1,true,RunePlatformStage.Attach,true,true,true,false).Attach);
    }
}
