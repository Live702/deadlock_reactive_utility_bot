using Bot.Contracts;
using Bot.Utility;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using Xunit;
public class EndingFinishTests
{
    static readonly BotSession Actor=new(new(1),new(1),new(1),new(1));
    static readonly MessageEnvelope Env=new(Actor,new(new(100),new(10),default),new(116),new(1),new(1),new(6875));
    static EndingSituation Self()=>new(Env,true,2,new(0,0,0),1000,1000,1200,80,0,1);
    static EndingTuningObjective Target(EndingObjectiveKind kind,ulong handle=7)=>new(new(new(new(handle),new(1),new(1)),3,kind,new(600,0,0),true,true,true,true,false,true,4000,true),1,true);
    static EndingCandidate C(EndingTuningObjective target)=>EndingFinishPolicy.Evaluate(true,Self(),target);
    static EndingCandidate Best(params EndingCandidate[] candidates)=>candidates.Where(c=>c.Available).OrderByDescending(c=>c.Score).First();
    [Theory][InlineData(EndingObjectiveKind.BaseGuardian)][InlineData(EndingObjectiveKind.Shrine)][InlineData(EndingObjectiveKind.Patron)][InlineData(EndingObjectiveKind.PatronPit)][InlineData(EndingObjectiveKind.MidBoss)]
    public void DefaultOffEqualsExistingTuningExactly(EndingObjectiveKind kind)
    {var t=Target(kind);Assert.Equal(EndingTuningPolicy.Evaluate(true,Self(),t),EndingFinishPolicy.Evaluate(false,Self(),t));}
    [Fact]public void ShrineThenPatronThenPitKillIsFreshAtomicUtilityOutput()
    {
        var shrine=Target(EndingObjectiveKind.Shrine,21);var patron=Target(EndingObjectiveKind.Patron,22);
        var blocked=patron with{Objective=patron.Objective with{Damageable=false}};
        var t3=Target(EndingObjectiveKind.BaseGuardian,23) with{GroundedFriendlyWaveTanking=null};
        var first=Best(C(shrine),C(blocked),C(t3));Assert.Equal(21UL,first.Focus.Value.Id.Value);Assert.True(first.RequestFire);
        var second=Best(C(shrine with{Objective=shrine.Objective with{Alive=false}}),C(patron),C(t3));Assert.Equal(22UL,second.Focus.Value.Id.Value);Assert.True(second.RequestFire);
        var pit=patron with{Objective=patron.Objective with{Kind=EndingObjectiveKind.PatronPit,Health=120,OwnPitEligible=false}};
        var outside=C(pit);Assert.False(outside.RequestFire);Assert.False(outside.Focus.HasValue);
        var final=C(pit with{Objective=pit.Objective with{OwnPitEligible=true}});Assert.Equal(22UL,final.Focus.Value.Id.Value);Assert.True(final.RequestFire);Assert.Equal("CurrentQualifiedEndingKillWindow",final.Reason);
    }
    [Fact]public void CurrentShrineShotBeatsOldLaneValueButRealRetreatCanStillWin()
    {
        var target=Target(EndingObjectiveKind.Shrine);var old=EndingTuningPolicy.Evaluate(true,Self(),target);var current=C(target);
        var lane=new OptionKey(ActivityKind.LanePresence,0,0);var ending=new OptionKey(ActivityKind.BaseAttack,7,1);
        var selector=new UtilitySelector();SelectionResult Pick(float value,float competitor)=>selector.Select([new(lane,Estimate.From(competitor,SourceId.Utility)),new(ending,Estimate.From(value,SourceId.Utility))],new OptionAssessment[2]);
        Assert.Equal(lane,Pick(old.Score,13).Key);Assert.Equal(ending,Pick(current.Score,13).Key);Assert.Equal(lane,Pick(current.Score,1000).Key);
    }
    [Fact]public void UnknownUnseenShieldTransitionRangeAndPitCannotEarnReadyFocus()
    {
        var t=Target(EndingObjectiveKind.PatronPit);
        foreach(var objective in new[]{t.Objective with{SeenNow=false},t.Objective with{Damageable=null},t.Objective with{Damageable=false},t.Objective with{Transitioning=true},t.Objective with{Position=new(2000,0,0)},t.Objective with{OwnPitEligible=null}})
        {var c=C(t with{Objective=objective});Assert.False(c.RequestFire);Assert.False(c.Focus.HasValue);}
        Assert.False(EndingFinishPolicy.Evaluate(true,Self() with{Unlocked=false},t).Available);
    }
    [Fact]public void ReadyShrineAndPatronDisplaceUnknownT3sBeforeExistingTwoAlternativeLimit()
    {
        var unknown=Target(EndingObjectiveKind.BaseGuardian,1) with{Objective=Target(EndingObjectiveKind.BaseGuardian,1).Objective with{SeenNow=false},GroundedFriendlyWaveTanking=null};
        var ranked=new[]{C(unknown),C(unknown with{Objective=unknown.Objective with{Entity=new(new(2),new(1),new(1))}}),C(Target(EndingObjectiveKind.Shrine,21)),C(Target(EndingObjectiveKind.Patron,22))}.OrderByDescending(c=>c.Score).ToArray();
        var prepared=new List<ulong>();var budget=new EndingSnapBudget();
        Assert.True(EndingTuningPolicy.BestBaseAlternatives(ranked,c=>{prepared.Add(c.Objective.Id.Value);var stage=EndingTuningPolicy.Stage(new(c,Self().Self,true,default,null));Assert.True(stage.RetainOwnStand);return EndingTuningPolicy.FinalScore(c,.6f,0,0);},out var chosen));
        Assert.Equal(new ulong[]{21,22},prepared);Assert.Equal(21UL,chosen.Focus.Value.Id.Value);Assert.Equal(0,budget.Used);
    }
    [Fact]public void KillBonusRequiresPositiveCurrentHealthAndFiniteDpsWithinThreeSecondWindow()
    {
        var t=Target(EndingObjectiveKind.Patron);float baseline=C(t).Score;
        Assert.Equal(baseline+4,C(t with{Objective=t.Objective with{Health=240}}).Score);
        foreach(float? hp in new float?[]{null,0,241,float.NaN})Assert.Equal(baseline,C(t with{Objective=t.Objective with{Health=hp}}).Score);
        Assert.False(EndingFinishPolicy.Evaluate(true,Self() with{Dps=0},t).Available);
    }
    [Fact]public void AbsoluteHazardAndExposureCostsStillDefeatFinishingUtility()
    {
        var c=C(Target(EndingObjectiveKind.Shrine));float clear=EndingTuningPolicy.FinalScore(c,.6f,0,0)!.Value;
        Assert.Equal(clear-10000,EndingTuningPolicy.FinalScore(c,.6f,10000,0)!.Value,2);
        Assert.Equal(clear-10000,EndingTuningPolicy.FinalScore(c,.6f,0,10000)!.Value,2);
        Assert.True(EndingTuningPolicy.FinalScore(c,100,0,0)<0);
        Assert.True(EndingFinishPolicy.Evaluate(true,Self() with{Health=50,ExpectedIncomingDamage=10000},Target(EndingObjectiveKind.Shrine)).Score<0);
    }
    [Fact]public void EachReadinessReasonIsVisibleInsteadOfBeingMaskedByTanking()
    {
        var t=Target(EndingObjectiveKind.BaseGuardian) with{GroundedFriendlyWaveTanking=null};
        Assert.Equal("OwnSightMissing",EndingFinishPolicy.ReadinessBlocker(Self(),t with{Objective=t.Objective with{SeenNow=false}}));
        Assert.Equal("DamageabilityUnknown",EndingFinishPolicy.ReadinessBlocker(Self(),t with{Objective=t.Objective with{Damageable=null}}));
        Assert.Equal("KnownShieldOrInactive",EndingFinishPolicy.ReadinessBlocker(Self(),t with{Objective=t.Objective with{Damageable=false}}));
        Assert.Equal("OutsidePrimaryRange",EndingFinishPolicy.ReadinessBlocker(Self(),t with{Objective=t.Objective with{Position=new(2000,0,0)}}));
        Assert.Equal("FriendlyGroundedWaveTankNotObserved",EndingFinishPolicy.ReadinessBlocker(Self(),t));Assert.False(C(t).RequestFire);
        Assert.Equal("NativeTransition",EndingFinishPolicy.ReadinessBlocker(Self(),t with{Objective=t.Objective with{Transitioning=true}}));
    }
    [Fact]public void ExistingPortDeliversNamedShrineHoldAndFireThenClearsBothOnStaleTarget()
    {
        var c=C(Target(EndingObjectiveKind.Shrine));var scene=new LeashScene{Actor=11,Tick=100,Alive=true,Self=PositionEstimate.From(new(0,0,0),SourceId.OwnNative)};
        scene.SetTargets([new(7,LeashTargetClass.Tower,PositionEstimate.From(new(600,0,0),SourceId.Admission),default,100,true,default,true)]);
        var stage=EndingTuningPolicy.Stage(new(c,Self().Self,true,default,null));
        var point=new PositionChoice(true,0,scene.Self,Estimate.From(c.Score,SourceId.Utility),false,EstimateStatus.Known,HoldOnly:stage.RetainOwnStand);
        scene.PhasePlan=new(PhaseOption.BaseAssault,ActivityKind.BaseAttack,point,7,true,c.Score,c.Reason);
        var port=new LeashExecutionPort(scene,[]);var ctx=new ActivityContext(11,100,1,1,new(ActivityKind.BaseAttack,7,0),Channel.Move|Channel.Look|Channel.Fire);
        port.Enter(ctx);port.Tick(ActivityKind.BaseAttack,ctx);Assert.Equal(7u,port.Command.Target);Assert.True(port.Command.FireRequested);Assert.True(port.Command.HoldOnly);Assert.False(port.Command.MoveRequested);
        scene.Tick=101;scene.SetTargets([]);port.Tick(ActivityKind.BaseAttack,ctx with{Tick=101});Assert.Equal(0u,port.Command.Target);Assert.False(port.Command.FireRequested);
    }
    [Fact]public void MidBossPolicyAndStageScopeRemainUnchanged()
    {var mid=Target(EndingObjectiveKind.MidBoss);Assert.Equal(EndingTuningPolicy.Evaluate(true,Self(),mid),C(mid));}
}
