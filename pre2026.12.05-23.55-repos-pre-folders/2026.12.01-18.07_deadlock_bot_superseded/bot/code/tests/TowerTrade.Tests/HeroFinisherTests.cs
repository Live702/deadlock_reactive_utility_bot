using System.Numerics;
using System.Text.Json;
using Bot.Contracts;
using Bot.Perception;
using Bot.Utility;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using Xunit;
using K=Bot.Contracts.EntityKind;

public sealed partial class TradeTests
{
    private static HeroFinisherPolicy Heroes(bool enabled=true)=>new(new(Enabled:enabled));
    private static TradeTargetObservation Hero(float hp=5,float max=1000)=>Target(hp:hp,wave:0,tank:0) with{
        Kind=Known(K.Hero),AttackLatency=Known(new Seconds(.1)),TargetMaximumHealth=Known(new Hp(max)),InWeaponRange=Known(true),
        ApproachTime=Known(new Seconds(0)),TargetAvailableFor=Known(new Seconds(.25)),
        EffectiveDpsLower=Known(new HpPerSecond(100)),DamageModelConfidence=Known(new Fraction(.95f)),
        StructureDps=Known(new HpPerSecond(0)),DefenderDps=Known(new HpPerSecond(0)),EscapeTime=Known(new Seconds(.2)),
        SafeExit=Known(true),KillModelComplete=Known(true),HitProbability=Missing<Fraction>()};
    [Fact] public void HeroDefaultOffAndPositiveProjectedFinisher()
    {
        Assert.False(new HeroFinisherPolicy(new()).Choose(Frame(Hero())).Applied);
        var d=Heroes().Choose(Frame(Hero()));Assert.True(d.Target.HasValue);Assert.True(d.KillProjected);Assert.True(d.DiveAuthorized);Assert.True(d.ProjectedExitHp>=100);
        Assert.False(Policy().ChoosePressure(Frame(Hero())).Target.HasValue); // tower selector remains tower-only
    }
    [Theory][InlineData(0)][InlineData(-1)][InlineData(float.NaN)][InlineData(float.PositiveInfinity)]
    public void InvalidHeroMaxHpRefuses(float max)=>Assert.False(Heroes().Choose(Frame(Hero(max:max))).Target.HasValue);
    [Fact] public void MissingBinnedAndStaleHeroResourcesRefuse()
    {
        foreach(var t in new[]{Hero() with{TargetMaximumHealth=null},Hero() with{TargetMaximumHealth=Missing<Hp>()},Hero() with{TargetMaximumHealth=Known(new Hp(1000),9)},
            Hero() with{Health=Hero().Health with{State=KnowledgeState.Estimated}},Hero() with{Health=Missing<Hp>()},Hero() with{TargetMaximumHealth=Hero().TargetMaximumHealth! with{State=KnowledgeState.Estimated}},Hero(5,10),Hero(hp:251),Hero(hp:1001)})
            Assert.False(Heroes().Choose(Frame(t)).Target.HasValue);
    }
    [Theory][InlineData(.251)][InlineData(5)][InlineData(double.NaN)]
    public void HeroCannotBorrowStaticFiveSecondAvailability(double seconds)=>Assert.False(Heroes().Choose(Frame(Hero() with{TargetAvailableFor=Known(new Seconds(seconds))})).Target.HasValue);
    [Fact] public void HeroUnknownsAndChaseRefuseRatherThanUsePriors()
    {
        foreach(var t in new[]{Hero() with{InWeaponRange=Known(false)},Hero() with{InWeaponRange=Missing<bool>()},Hero() with{ApproachTime=Known(new Seconds(.01))},
            Hero() with{ApproachTime=Missing<Seconds>()},Hero() with{AttackLatency=null},Hero() with{AttackLatency=Missing<Seconds>()},Hero() with{EffectiveDpsLower=null},Hero() with{DamageModelConfidence=null},
            Hero() with{SafeExit=Missing<bool>()},Hero() with{SafeExit=Known(false)},Hero() with{EscapeTime=Missing<Seconds>()},
            Hero() with{DefenderDps=Missing<HpPerSecond>()},Hero() with{TargetAvailableFor=Missing<Seconds>()},Hero() with{KillModelComplete=Missing<bool>()}})
            Assert.False(Heroes().Choose(Frame(t)).Target.HasValue);
    }
    [Fact] public void HeroTenPercentExitFloorNeverSacrificesTheActor()
    {
        var t=Hero() with{DefenderDps=Known(new HpPerSecond(1000)),EscapeTime=Known(new Seconds(.76))};
        Assert.False(Heroes().Choose(Frame(t,hp:1000,max:1000)).Target.HasValue);
        Assert.True(Heroes().Choose(Frame(t with{EscapeTime=Known(new Seconds(.7))},hp:1000,max:1000)).DiveAuthorized);
        Assert.False(Heroes().Choose(Frame(Hero(),hp:0,max:1000)).Target.HasValue);
    }
    [Fact] public void HeroContactRequiresThreeFreshMotionSamplesMarginAndNoDash()
    {
        var m=new HeroMotionPerception();var id=Hero().Entity;var actor=Actor();
        Assert.False(m.Observe(actor,id,1,new(150,0,0),Vector3.Zero,1000).Supported);
        Assert.False(m.Observe(actor,id,1.1,new(150,0,0),Vector3.Zero,1000).Supported);
        var good=m.Observe(actor,id,1.2,new(150,0,0),Vector3.Zero,1000);Assert.True(good.Supported);Assert.Equal(.25,good.Seconds);
        Assert.False(m.Observe(actor,id,1.6,new(150,0,0),Vector3.Zero,1000).Supported);
        Assert.False(m.Observe(actor,id,1.7,new(150,0,0),Vector3.Zero,1000).Supported);
        Assert.False(m.Observe(actor,id,1.8,new(1001,0,0),Vector3.Zero,1000).Supported);
        Assert.False(m.Observe(actor,id,1.9,new(950,0,0),Vector3.Zero,1000).Supported);
        Assert.False(m.Observe(actor,id,2,new(150,0,0),new(500,0,0),1000).Supported);
        Assert.False(m.Observe(Actor(2),id,2.1,new(150,0,0),Vector3.Zero,1000).Supported);
    }
    private static HeroKillConfirmation HeroLethal(out EntityRef id)
    {
        var k=new HeroKillConfirmation();id=Hero().Entity;k.AppliedDamage(Actor(),id,Known(0).Evidence.Validity.Captured,5,5);return k;
    }
    [Fact] public void HeroOwnLethalNeedsActualPublicDeathAndDeduplicates()
    {
        var k=HeroLethal(out var id);var at=Known(0).Evidence.Validity.Captured;
        Assert.False(k.PublicDeath(Actor(),id,at,at,false,true,true));
        Assert.True(k.PublicDeath(Actor(),id,at,at,true,true,true));
        Assert.False(k.PublicDeath(Actor(),id,at,at,true,true,true));
        Assert.False(new HeroKillConfirmation().PublicDeath(Actor(),id,at,at,true,true,true));
    }
    [Fact] public void HeroDeathBeforeLethalIncludingSameTickDuplicateNeverCredits()
    {
        var k=new HeroKillConfirmation();var id=Hero().Entity;var at=Known(0).Evidence.Validity.Captured;
        Assert.False(k.PublicDeath(Actor(),id,at,at,true,true,true));
        k.AppliedDamage(Actor(),id,at,5,5);
        Assert.False(k.PublicDeath(Actor(),id,at,at,true,true,true));
        k=HeroLethal(out id);var earlier=at with{Simulation=new(at.Simulation.Value-.01)};
        Assert.False(k.PublicDeath(Actor(),id,earlier,at,true,true,true));
    }
    [Fact] public void HeroWrongIdentityLifeAttackerOrCurrentPawnNeverCredits()
    {
        var at=Known(0).Evidence.Validity.Captured;
        foreach(var (unique,ours) in new[]{(false,true),(true,false)})
        {var k=HeroLethal(out var id);Assert.False(k.PublicDeath(Actor(),id,at,at,true,unique,ours));}
        var life=HeroLethal(out var victim);Assert.False(life.PublicDeath(Actor(2),victim,at,at,true,true,true));
        var generation=HeroLethal(out victim);Assert.False(generation.PublicDeath(Actor(),victim with{Generation=new(2)},at,at,true,true,true));
    }
    [Fact] public void HeroRespawnRequiresFreshAliveThenAnotherOwnLethal()
    {
        var k=HeroLethal(out var id);var at=Known(0).Evidence.Validity.Captured;
        Assert.True(k.PublicDeath(Actor(),id,at,at,true,true,true));
        var next=Known(0,11).Evidence.Validity.Captured;k.ObserveAlive(Actor(),id,next,true);
        Assert.False(k.PublicDeath(Actor(),id,next,next,true,true,true));
        var third=Known(0,12).Evidence.Validity.Captured;k.ObserveAlive(Actor(),id,third,true);k.AppliedDamage(Actor(),id,third,5,5);
        Assert.True(k.PublicDeath(Actor(),id,third,third,true,true,true));
    }
    [Fact] public void HeroExactHpGrantNeverRelaxesTheDefaultBinnedPolicy()
    {
        var sample=new MetaBot.Model.HeroHealthSample(7,1000,10,640,7,19,2);
        var raw=new MetaBot.Model.ObservedEntity(7,3,Vector3.Zero,"EnemyHero") with{VisibleHealth=7,VisibleMaximumHealth=1000,HeroHealthSample=sample};
        var sight=new MetaBot.Model.VisibilityEvidence(MetaBot.Model.Visibility.Visible,10,"constructed current self sight",MetaBot.Model.PolicyFields.Seen,1,true);
        Assert.Null(MetaBot.Model.PolicyFields.Scope(raw,sight).VisibleHealth);
        Assert.Null(MetaBot.Model.PolicyFields.Scope(raw,sight).HeroHealthSample);
        var granted=sight with{Fields=sight.Fields|MetaBot.Model.PolicyField.ExactHeroResources};
        Assert.Equal(7,MetaBot.Model.PolicyFields.Scope(raw,granted).VisibleHealth);
        Assert.Equal(1000,MetaBot.Model.PolicyFields.Scope(raw,granted).VisibleMaximumHealth);
        Assert.Equal(sample,MetaBot.Model.PolicyFields.Scope(raw,granted).HeroHealthSample);
        Assert.Null(sample.ProducerAgeSeconds);
        Assert.Null(MetaBot.Model.PolicyFields.Scope(raw,granted with{SelfLineOfFire=false}).VisibleHealth);
        Assert.Null(MetaBot.Model.PolicyFields.Scope(raw,granted with{SelfLineOfFire=false}).HeroHealthSample);
        Assert.Null(MetaBot.Model.PolicyFields.Scope(raw,granted with{State=MetaBot.Model.Visibility.Hidden}).VisibleHealth);
        Assert.Null(MetaBot.Model.PolicyFields.Scope(raw,granted with{State=MetaBot.Model.Visibility.Hidden}).HeroHealthSample);
    }
    [Fact] public void HeroFinisherBridgeUsesCurrentPoseAndPreservesAtomicTargetFireAdmission()
    {
        using var json=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"profiles","leash-cautious.json")));
        var scene=new LeashScene{Actor=1,Tick=640,Alive=true,Self=PositionEstimate.From(new(150,0,0),SourceId.Admission),
            TargetUtility=TargetUtilityProfile.Read(json.RootElement.GetProperty("targetUtility"))};
        var d=Heroes().Choose(Frame(Hero()));Assert.True(d.Target.HasValue);
        var target=new LeashTarget(7,LeashTargetClass.Hero,PositionEstimate.From(Vector3.Zero,SourceId.Admission),E(5),640,true,default,true);
        scene.LanePoint=scene.LanePoint with{Score=E(8)};
        scene.SetTargets([target]);Assert.True(HeroFinisherCompatibility.Apply(scene,true,d,7,10,.25,E(1)));
        TargetChoiceCandidate Candidate(uint packed,K kind)=>new(new(new(packed),new(1),new(1)),Known(kind),Known(true),Known(true),Known(true),Known(true),Known(-.1f),
            Missing<Hp>(),Missing<HpPerSecond>(),Missing<Seconds>(),Missing<Seconds>(),Missing<HpPerSecond>(),kind==K.Trooper?Known(new Fraction(.8f)):Missing<Fraction>());
        var common=new TargetChoiceObservation(Frame().Envelope,Known(true),Known(true),new(new[]{Candidate(7,K.Hero),Candidate(8,K.Trooper)}));
        var ordinary=new TargetChoicePolicy(new(Enabled:true)).Choose(common);
        Assert.Equal(8UL,ordinary.Focus.Target.Value.Id.Value);
        var promoted=HeroFinisherCompatibility.PromoteCommonFocus(scene,common,ordinary,d);
        Assert.Equal(TargetChoiceTier.ProjectedHeroFinisher,promoted.Tier);Assert.Equal(7UL,promoted.Focus.Target.Value.Id.Value);Assert.Equal(FireDisposition.Request,promoted.Fire);
        Assert.Equal(ordinary,HeroFinisherCompatibility.PromoteCommonFocus(scene,common with{WeaponReady=Known(false)},ordinary,d));
        Assert.Equal(ordinary,HeroFinisherCompatibility.PromoteCommonFocus(scene,common with{Candidates=new(new[]{Candidate(7,K.Hero) with{InRange=Known(false)}})},ordinary,d));
        Assert.True(scene.LanePoint.HoldOnly);Assert.Equal(scene.Self,scene.LanePoint.Point);Assert.Equal(E(1),scene.LanePoint.Score);
        Assert.Equal(7u,LeashTargetSelection.Choose(scene,ActivityKind.LanePresence).Target.Handle);
        scene.SetTargets([target with{InPrimaryRange=false}]);Assert.False(LeashTargetSelection.Choose(scene,ActivityKind.LanePresence).HasTarget);
        scene.SetTargets([target with{AdmittedTick=639}]);Assert.False(LeashTargetSelection.Choose(scene,ActivityKind.LanePresence).HasTarget);
        scene.SetTargets([target with{Alive=false}]);Assert.False(LeashTargetSelection.Choose(scene,ActivityKind.LanePresence).HasTarget);
        scene.SetTargets([target]);scene.Time=10.251;
        Assert.False(LeashTargetSelection.Choose(scene,ActivityKind.LanePresence).HasTarget);
        Assert.Equal(7u,HeroFinisherCompatibility.Expire(scene,10.251));Assert.False(scene.HeroFinisherOverrideEnabled);
        Assert.False(HeroFinisherCompatibility.Apply(scene,true,d,7,10,.5,E(1)));
        Assert.False(HeroFinisherCompatibility.Apply(scene,true,d with{DiveAuthorized=false},7,10,.25,E(1)));
        Assert.False(HeroFinisherCompatibility.Apply(scene,true,d,7,10,.25,default));
        Assert.False(HeroFinisherCompatibility.Apply(scene,false,d,7,10,.25,E(1)));
    }
    private static (HeroFinisherPerception Sensor,double At,float Hp) HeroTrained(int windows,float efficiency=.9f,float remaining=5)
    {
        var sensor=new HeroFinisherPerception();var id=Hero().Entity;
        for(int i=0;i<4;i++)sensor.Pose(Actor(),i*.125,new(75+i*25,0,0));
        float hp=remaining+windows*100*efficiency;
        sensor.Observe(Actor(),id,.5,hp,10000,200,0,true);
        for(int i=1;i<=windows*4;i++)
        {
            double at=.5+i*.125;sensor.Pose(Actor(),at,new(150,0,0));sensor.Shot(Actor(),25);
            float lost=25*efficiency;hp-=lost;sensor.Damage(Actor(),id,lost);sensor.Observe(Actor(),id,at,hp,10000,200,0,true);
        }
        return(sensor,.5+windows*.5,hp);
    }
    private static TowerTradeDecision HeroPipeline(int windows,float efficiency,out TowerKillForecast forecast,float hp=5)
    {
        var c=HeroTrained(windows,efficiency,hp);
        forecast=c.Sensor.Forecast(Actor(),Hero().Entity,c.At,new(150,0,0),Vector3.Zero,200,[new(Vector3.Zero,200,100)],(a,b)=>new([a,b],Vector3.Distance(a,b),true),true,.25,c.Hp,.1);
        var t=RefreshTarget(Hero(c.Hp,10000),c.At) with{TargetMaximumHealth=Known(new Hp(10000),c.At),AttackLatency=Known(new Seconds(.1),c.At),EffectiveDpsLower=null,DamageModelConfidence=null,SafeExit=Missing<bool>(),EscapeTime=Missing<Seconds>(),KillModelComplete=Missing<bool>()};
        t=HeroFinisherPerception.Apply(t,forecast,Known(0,c.At).Evidence,Known(new Seconds(.25),c.At));
        return Heroes().Choose(Frame(t,time:c.At,hp:1500,max:1500));
    }
    [Fact] public void HeroUsesActualSharedHoeffdingAndEscapeFactsNotAnOptimisticMean()
    {
        var few=HeroPipeline(8,.45f,out var low);var many=HeroPipeline(64,.45f,out var good);
        Assert.False(low.Complete);Assert.Equal("HeroDamageRateBelowContactNeed",low.Reason);Assert.True(good.Complete);
        Assert.False(few.Target.HasValue);Assert.True(many.DiveAuthorized);
        Assert.True(low.EfficiencyLower<low.AppliedMean);Assert.Equal(8,low.Samples);
        Assert.True(good.EscapeSeconds>0);Assert.True(many.ProjectedExitHp>=150);
    }
    [Fact] public void HeroCoverageContactAndCompletePathCannotBeInvented()
    {
        var c=HeroTrained(8);var id=Hero().Entity;int calls=0;
        EscapeRoute? Query(Vector3 a,Vector3 b){calls++;return new([a,b],Vector3.Distance(a,b),true);}
        Assert.False(c.Sensor.Forecast(Actor(),id,c.At,new(150,0,0),Vector3.Zero,200,[],Query,false,.25,c.Hp,.1).Complete);
        Assert.False(c.Sensor.Forecast(Actor(),id,c.At,new(150,0,0),Vector3.Zero,200,[],Query,true,.5,c.Hp,.1).Complete);
        Assert.False(c.Sensor.Forecast(Actor(),id,c.At,new(150,0,0),Vector3.Zero,200,[],Query,true,null,c.Hp,.1).Complete);Assert.Equal(0,calls);
        Assert.False(c.Sensor.Forecast(Actor(),id,c.At,new(150,0,0),Vector3.Zero,200,[],(a,b)=>new([a,b],0,false),true,.25,c.Hp,.1).Complete);
        Assert.True(c.Sensor.Forecast(Actor(),id,c.At,new(150,0,0),Vector3.Zero,200,[],Query,true,.25,c.Hp,.1).Complete);
        c.Sensor.Forget(Actor(),id,c.At);
        Assert.False(c.Sensor.Forecast(Actor(),id,c.At,new(150,0,0),Vector3.Zero,200,[],Query,true,.25,c.Hp,.1).Complete);
    }
    [Fact] public void HeroNecessaryHpThresholdTableIsNotTheTowerFiveSecondTable()
    {
        var rows=new List<object>();
        foreach(float fraction in new[]{.9f,.7f,.5f})foreach(int n in new[]{8,16,64})
        {
            HeroPipeline(n,fraction,out var f,hp:1);
            Assert.True(f.Complete);double ceiling=(.25-.1)*f.EffectiveDpsLower;
            Assert.True(ceiling<50);rows.Add(new{appliedFraction=fraction,samples=n,lower=f.EfficiencyLower,necessaryHeroHpStrictlyBelow=ceiling});
        }
        output.WriteLine("HERO_FINISHER_HP_CEILINGS "+JsonSerializer.Serialize(new{nominalDps=200,contactSeconds=.25,attackLatency=.1,rows,
            scope="necessary conditional thresholds only; exitHP/currentDPS/net value/selector can still refuse; no native rate"}));
    }
    [Fact] public void ReportConditionalHeroOpportunityAcrossAllThirteenPlanPhases()
    {
        var rows=new List<object>();int positivePhases=0,totalProposals=0;
        for(int phase=0;phase<13;phase++)
        {
            var sensor=new HeroFinisherPerception();var motion=new HeroMotionPerception();var id=Hero().Entity;var actor=Actor();
            for(int i=0;i<4;i++)sensor.Pose(actor,-.375+i*.125,new(75+i*25,0,0));
            float hp=1000;int attempts=0,complete=0,proposals=0;double lastQuery=double.NegativeInfinity;double? first=null;
            var policy=Heroes();
            for(int tick=0;tick<=360;tick++)
            {
                double at=tick/64d;
                if(tick>0&&tick%8==0){sensor.Shot(actor,25);float lost=Math.Min(hp,22.5f);hp-=lost;sensor.Damage(actor,id,lost);}
                if(hp<=0)break;if(tick%13!=phase)continue;attempts++;
                sensor.Pose(actor,at,new(150,0,0));sensor.Observe(actor,id,at,hp,1000,200,0,true);
                var contact=motion.Observe(actor,id,at,new(150,0,0),Vector3.Zero,1000);
                var f=sensor.Forecast(actor,id,at,new(150,0,0),Vector3.Zero,200,[new(Vector3.Zero,200,232)],(a,b)=>
                {if(at-lastQuery<.5)return null;lastQuery=at;return new([a,b],Vector3.Distance(a,b),true);},true,contact.Supported?contact.Seconds:null,hp,.125);
                if(!f.Complete)continue;complete++;
                var t=RefreshTarget(Hero(hp),at) with{TargetMaximumHealth=Known(new Hp(1000),at),AttackLatency=Known(new Seconds(.125),at),DefenderDps=Known(new HpPerSecond(50),at)};
                t=HeroFinisherPerception.Apply(t,f,Known(0,at).Evidence,Known(new Seconds(contact.Seconds),at));
                if(policy.Choose(Frame(t,time:at,hp:2000,max:2000)).Target.HasValue){proposals++;first??=at;}
            }
            if(proposals>0)positivePhases++;totalProposals+=proposals;Assert.InRange(proposals,0,1);
            rows.Add(new{phase,attempts,complete,proposals,firstProposalSeconds=first});
        }
        Assert.Equal(8,positivePhases);Assert.Equal(8,totalProposals);
        output.WriteLine("HERO_FINISHER_PHASE_RATE "+JsonSerializer.Serialize(new{maxTargetHp=1000,nominalDps=200,declaredShotEventsHz=8,appliedFraction=.9,
            ownHp=2000,coverDps=232,defenderDps=50,planTicks=13,queryMinSeconds=.5,motion="stationary target; unmodelled abilities Unsupported",rows,
            scope="synthetic phase coverage, not a probability/native fire/success rate; binding Unknown currently yields zero live eligibility"}));
    }

    [Fact] public void HeroProjectionPaysForNextShotLatencyNotJustContinuousDps()
    {
        Assert.False(Heroes().Choose(Frame(Hero(hp:20))).Target.HasValue);
        Assert.True(Heroes().Choose(Frame(Hero(hp:20) with{AttackLatency=Known(new Seconds(0))})).Target.HasValue);
    }

}
