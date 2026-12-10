using Bot.Contracts;
using Bot.Utility;
using MetaBot.Decision;
using MetaBot.Decision.Selection;
using Xunit;
public class RuneCollectionTests
{
    static readonly BotSession Actor=new(new(1),new(2),new(1),new(1));
    static readonly MessageEnvelope Env=new(Actor,new(new(100),new(10),default),new(116),new(1),new(1),new(6875));
    static readonly EntityRef Target=new(new(7),new(1),new(1));
    static RuneObservation O()=>new(Env,true,600,new(0,0,0),1000,1000,PhaseSafetyState.Unknown,5,0,new([new(Target,1,new(1000,0,0),true,true,true)]));
    static RuneMeleeObservation Gate()=>new(Actor,100,10,Target,true,true,true,true,true,true,true,true);
    [Fact]public void OffReturnsLegacyExactlyAndKnownPickupAddsOnlyDeclaredValue()
    {var o=O();var legacy=RunePolicy.Choose(true,o);Assert.Equal(legacy,RuneCollectionPolicy.Choose(false,o));var c=RuneCollectionPolicy.Choose(true,o);Assert.Equal(legacy.Score+12,c.Score);Assert.Equal(legacy.Pickup,c.Pickup);Assert.Equal(legacy.Destination,c.Destination);}
    [Fact]public void KnownPickupCanNowWinReactiveSelectorInsteadOfWaveWithoutForcedCommitment()
    {
        var o=O();var old=RuneCollectionPolicy.Choose(false,o);var changed=RuneCollectionPolicy.Choose(true,o);var selector=new UtilitySelector();var wave=new OptionKey(ActivityKind.LanePresence,0,0);var rune=new OptionKey(ActivityKind.TakeRune,0,1);
        SelectionResult Pick(float score)=>selector.Select([new(wave,Estimate.From(5,SourceId.Utility)),new(rune,Estimate.From(score,SourceId.Utility))],new OptionAssessment[2]);
        Assert.Equal(wave,Pick(old.Score).Key);Assert.Equal(rune,Pick(changed.Score).Key);
        Assert.Equal(wave,selector.Select([new(wave,Estimate.From(changed.Score+1,SourceId.Utility)),new(rune,Estimate.From(changed.Score,SourceId.Utility))],new OptionAssessment[2]).Key);
    }
    [Theory][InlineData(false,true,true)][InlineData(true,false,true)][InlineData(true,true,false)][InlineData(true,null,true)][InlineData(true,true,null)]
    public void MissingSightActiveOrInteractiveNeverEarnsValueOrInventsTarget(bool sight,bool? active,bool? interactive)
    {var o=O() with{Pickups=new([new(Target,1,new(1000,0,0),sight,active,interactive)])};Assert.False(RuneCollectionPolicy.Choose(true,o).Offer);}
    [Fact]public void PublicUnidentifiedCandidateDoesNotEnterCollectionChoice()
    {Assert.False(RuneCollectionPolicy.Choose(true,O() with{Pickups=new([new(default,1,new(1000,0,0),true,true,true)])}).Offer);}
    [Fact]public void AllExistingCostsRemainAndDangerCanStillBeatTheNewValue()
    {
        foreach(var o in new[]{O(),O() with{Safety=PhaseSafetyState.Dangerous},O() with{Health=200},O() with{WaveOpportunityCost=30},O() with{ExpectedDamage=1000}})
        {var legacy=RunePolicy.Choose(true,o);Assert.Equal(legacy.Score+12,RuneCollectionPolicy.Choose(true,o).Score);}
        Assert.True(RuneCollectionPolicy.Choose(true,O() with{WaveOpportunityCost=100,ExpectedDamage=1000}).Score<0);
        Assert.False(RuneCollectionPolicy.Choose(true,O() with{MatchSeconds=299}).Offer);
        Assert.False(RuneCollectionPolicy.Choose(true,O() with{Unlocked=false}).Offer);
    }
    [Fact]public void WitnessSeparatesEveryPreMeleeGateWithoutChangingMeleeState()
    {
        var gate=Gate();Assert.Equal("QualifiedExistingHeavyStateMachine",RuneCollectionPolicy.GateBlocker(gate));
        Assert.Equal("NotSelectedKnownPickup",RuneCollectionPolicy.GateBlocker(gate with{Selected=false}));
        Assert.Equal("OwnSightMissing",RuneCollectionPolicy.GateBlocker(gate with{FreshOwnSight=false}));
        Assert.Equal("ActiveNotTrue",RuneCollectionPolicy.GateBlocker(gate with{Active=null}));
        Assert.Equal("InteractiveNotTrue",RuneCollectionPolicy.GateBlocker(gate with{Interactive=false}));
        Assert.Equal("Outside85u",RuneCollectionPolicy.GateBlocker(gate with{InRadius=false}));
        Assert.Equal("OutsideFacingCone",RuneCollectionPolicy.GateBlocker(gate with{Facing=false}));
        Assert.Equal("MeleeBindingUnknown",RuneCollectionPolicy.GateBlocker(gate with{BindingKnown=false}));
        Assert.Equal("MeleeNotReady",RuneCollectionPolicy.GateBlocker(gate with{Ready=null}));
        var state=new RuneMeleeState();state.Selected(Actor,Target,10);Assert.Equal(RuneMeleeAction.HoldHeavy,state.Tick(gate).Action);
    }
    [Fact]public void EmpiricalSnapRequiresRealSurfaceWithin100VerticalAndExistingRadius()
    {
        var target=new WorldPoint(3936,-128,912);
        Assert.False(RuneCollectionPolicy.GroundAtPickupElevation(target,default,200));
        Assert.False(RuneCollectionPolicy.GroundAtPickupElevation(target,new(true,new(3936,-128,336)),200));
        Assert.False(RuneCollectionPolicy.GroundAtPickupElevation(target,new(true,new(3936,-128,811)),200));
        Assert.True(RuneCollectionPolicy.GroundAtPickupElevation(target,new(true,new(3936,-128,812)),200));
        Assert.True(RuneCollectionPolicy.GroundAtPickupElevation(target,new(true,target),100));
        Assert.False(RuneCollectionPolicy.GroundAtPickupElevation(target,new(true,new(4137,-128,912)),200));
        Assert.False(RuneCollectionPolicy.GroundAtPickupElevation(target,new(true,new(float.NaN,0,912)),200));
    }
    [Fact]public void SelectedLowTripAbortsAt20sAndCannotRenew300sSiteBackoff()
    {
        var c=new RuneClimbProgress();c.Selected(Actor,0,336);c.Selected(Actor,19,400);
        Assert.False(c.Observe(Actor,19.999,true,599));Assert.True(c.Observe(Actor,20,true,600));
        Assert.False(c.Active);Assert.Equal("NoClimbProgress",c.Reason);Assert.Equal(320,c.RetryAfter);
        Assert.False(c.CanOffer(Actor,300));c.Selected(Actor,310,912);Assert.False(c.Active);Assert.False(c.CanOffer(Actor,319.999));Assert.True(c.CanOffer(Actor,320));
    }
    [Fact]public void ActualOwnHeightAbove600AvoidsClimbAbortButDoesNotGrantPickup()
    {
        var c=new RuneClimbProgress();c.Selected(Actor,0,336);c.Observe(Actor,10,true,601);Assert.False(c.Observe(Actor,20,true,336));Assert.True(c.EverAbove600);Assert.Equal(601,c.HighestObservedZ);Assert.True(c.Active);
    }
    [Fact]public void InterruptedTripAndOtherLifeDoNotInheritOldClimbOrBackoff()
    {
        var c=new RuneClimbProgress();c.Selected(Actor,0,336);Assert.False(c.Observe(Actor,1,false,336));Assert.False(c.Active);
        c.Selected(Actor,10,336);Assert.True(c.Observe(Actor,30,true,336));Assert.False(c.CanOffer(Actor,31));
        var next=Actor with{Life=new(2)};Assert.True(c.CanOffer(next,32));c.Selected(next,32,912);Assert.True(c.EverAbove600);
    }
}
