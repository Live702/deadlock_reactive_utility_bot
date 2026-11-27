using Bot.Contracts;
using Bot.Utility;
using System.Numerics;
using System.Text.Json;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Selection;
using Xunit;
using K=Bot.Contracts.EntityKind;
public sealed partial class TradeTests
{
    private static BotSession Actor(uint life=1)=>new(new(1),new(1),new(1),new(life));
    private static Fact<T> Known<T>(T value,double time=10,double error=0)
    {
        var tick=new EngineTick((long)(time*64));var now=new TimePoint(tick,new(time),default);
        var stamp=new EvidenceStamp(new(now,new(tick.Value+32),new(1)),EvidenceSource.SharedAssessment,new(new(1),new(1),new(1)));
        return new(KnowledgeState.Known,new(true,value),error==0?default:new(true,error),stamp);
    }
    private static Fact<T> Missing<T>()=>new(KnowledgeState.Unknown,default,default,Known(0).Evidence);
    private static TradeTargetObservation Target(uint id=2,float hp=5000,int wave=1,float tank=1,K kind=K.Guardian)
        =>new(new(new(id),new(1),new(1)),Known(kind),Known(true),Known(true),Known(new Hp(hp)),Known(new Units(1000)),Known(true),
            Known(wave),Known(new Fraction(tank)),Known(new HpPerSecond(116)),Known(new HpPerSecond(0)),Known(new Seconds(0)),
            Known(new Seconds(0)),Known(false),Known(new Seconds(20)),Known(new Fraction(1)),Known(false));
    private static TowerTradeObservation Frame(TradeTargetObservation? target=null,double time=10,uint life=1,float hp=1000,float max=1000,float dps=200,TradeDamageObservation[]? damage=null)
    {
        var now=new TimePoint(new((long)(time*64)),new(time),default);
        return new(new(Actor(life),now,new(now.Tick.Value+32),new(1),new(1),new(6871)),Known(new Hp(hp),time),Known(new Hp(max),time),
            Known(new HpPerSecond(dps),time),Known(new Hp(50),time),Known(true,time),new(new[]{target??Target()}),new(damage??[]));
    }
    private static TowerTradePolicy Policy(bool enabled=true)=>new(new(Enabled:enabled));
    private static TradeDamageObservation Damage(float incoming,float outgoing=0,double time=9.35,ulong id=1,uint life=1)
        =>new(Actor(life),new(id),new(new((long)(time*64)),new(time),default),new(incoming),new(outgoing),new(0),false);
    [Fact] public void SupportedWaveSelectsPressureAtActivityLevelWithoutNegativeRankTax()
    {
        var result=Policy().ChoosePressure(Frame());Assert.True(result.Target.HasValue);Assert.True(result.Rank<0);
        var applied=TowerTradeCompatibility.PressureScore(true,result,E(-100));Assert.True(applied.TryValue(out float activityValue));Assert.InRange(activityValue,-100,-96);Assert.True(activityValue>-100);
        var chosen=new UtilitySelector().Select([new(new(ActivityKind.LanePresence,0,0),E(2)),new(new(ActivityKind.PressureStructure,2,0),TowerTradeCompatibility.PressureScore(true,result,E(1))),new(new(ActivityKind.RetreatHeal,0,0),E(0))],new OptionAssessment[3],null);
        Assert.Equal(ActivityKind.PressureStructure,chosen.Key.Kind);Assert.True(result.ProjectedOutgoing>result.ProjectedIncoming);
    }
    [Fact] public void TakingTowerDamageCanBeWorthwhileButLosingPokesAreRefused()
    {
        var target=Target(tank:0);var good=Policy().ChoosePressure(Frame(target,dps:600));
        Assert.True(good.Target.HasValue);Assert.True(good.ProjectedIncoming>0);Assert.True(good.ProjectedOutgoing>good.ProjectedIncoming);
        Assert.False(Policy().ChoosePressure(Frame(target,dps:100)).Target.HasValue);
    }
    [Fact] public void UnknownPriorsStayConservativeAndNeverBecomeLowHpOrFreeTanking()
    {
        var f=Frame();var low=Policy().ChoosePressure(f with{Targets=new(new[]{Target(hp:50)})});
        var unknown=Policy().ChoosePressure(f with{Targets=new(new[]{Target() with{Health=Missing<Hp>()}})});
        Assert.True(unknown.Rank<low.Rank);Assert.False(unknown.KillProjected);
        var tanked=Policy().ChoosePressure(f);var unknownTank=Policy().ChoosePressure(f with{Targets=new(new[]{Target() with{FriendlyTankProbability=Missing<Fraction>()}})});
        Assert.True(unknownTank.Target.HasValue);Assert.True(unknownTank.ProjectedIncoming>0);
        Assert.True(unknownTank.Score<tanked.Score);Assert.True(unknownTank.Rank<tanked.Rank);
        Assert.Equal(KnowledgeState.Unknown,(Target() with{Health=Missing<Hp>()}).Health.State);
    }
    [Fact] public void AggregateDeficitCannotBeLaunderedByProjectedTowerProgress()
    {
        var result=Policy().ChoosePressure(Frame(damage:[Damage(400,50)]));
        Assert.False(result.Target.HasValue);Assert.Equal("NegativeExchangeWithoutKill",result.Reason);
    }
    [Fact] public void CurrentDpsMattersBeyondTheSameAggregateLoss()
    {
        Assert.True(Policy().ChoosePressure(Frame(damage:[Damage(80,time:9.35)])).Target.HasValue);
        Assert.False(Policy().ChoosePressure(Frame(damage:[Damage(80,time:9.9)])).Target.HasValue);
    }
    [Fact] public void DuplicateOutcomeCannotBankGainAndLifeResetDropsOldExchange()
    {
        var policy=Policy();var f=Frame(damage:[Damage(400,50)]);Assert.False(policy.ChoosePressure(f).Target.HasValue);
        var again=policy.ChoosePressure(f);Assert.Equal(400,again.AggregateIncoming);Assert.Equal(50,again.AggregateOutgoing);
        Assert.True(policy.ChoosePressure(Frame(time:10.1,life:2)).Target.HasValue);
    }
    private static TradeTargetObservation Dive(float hp=50)=>Target(hp:hp,wave:0,kind:K.Hero) with{EscapeTime=Known(new Seconds(1)),SafeExit=Known(true),FriendlyTankProbability=Known(new Fraction(0)),KillModelComplete=Known(true)};
    [Fact] public void DiveNeedsProjectedKillAndConfirmedSafeExitModel()
    {
        var t=Dive();var p=Policy();var f=Frame(t);p.Observe(f);Assert.True(p.Assess(f,t).DiveAuthorized);
        Assert.False(p.Assess(f,t with{Health=Missing<Hp>()}).DiveAuthorized);
        Assert.False(p.Assess(f,t with{SafeExit=Missing<bool>()}).DiveAuthorized);
        Assert.False(p.Assess(f,t with{HitProbability=Missing<Fraction>()}).DiveAuthorized);
        Assert.False(p.Assess(f,t with{KillModelComplete=Missing<bool>()}).DiveAuthorized);
        Assert.False(p.Assess(f,t with{TargetAvailableFor=Known(new Seconds(.1))}).DiveAuthorized);
    }
    [Fact] public void TenPercentExitBoundaryAndUncertaintyNeverSacrificeLife()
    {
        var t=Dive(100) with{StructureDps=Known(new HpPerSecond(100))};
        var f=Frame(t,hp:300,dps:100);var p=Policy();p.Observe(f);Assert.True(p.Assess(f,t).DiveAuthorized);
        var below=Frame(t,hp:299.99f,dps:100);p=Policy();p.Observe(below);Assert.False(p.Assess(below,t).DiveAuthorized);
        var uncertain=f with{OwnHealth=Known(new Hp(300),error:1)};p=Policy();p.Observe(uncertain);Assert.False(p.Assess(uncertain,t).DiveAuthorized);
    }
    [Fact] public void SafeKillConfirmationIsPreferredButPressureNeverChoosesHeroFocus()
    {
        var kill=Target(hp:50) with{EscapeTime=Known(new Seconds(0)),SafeExit=Known(true),KillModelComplete=Known(true)};
        var f=Frame() with{Targets=new(new[]{Target(3),kill})};Assert.Equal(2ul,Policy().ChoosePressure(f).Target.Value.Id.Value);
        Assert.False(Policy().ChoosePressure(Frame(Dive())).Target.HasValue);
    }
    [Fact] public void UnknownFeedStaleOrFriendlyTargetsCannotAuthorizePressure()
    {
        Assert.False(Policy().ChoosePressure(Frame() with{DamageFeedComplete=Missing<bool>()}).Target.HasValue);
        Assert.False(Policy().ChoosePressure(Frame(Target() with{Enemy=Known(false)})).Target.HasValue);
        Assert.False(Policy().ChoosePressure(Frame(Target() with{Health=Known(new Hp(5000),9),Alive=Known(true,9)})).Target.HasValue);
    }
    [Fact] public void KillProjectionIncludesEntryTimeBeforeTargetEscapes()
    {
        var target=Dive(100) with{InWeaponRange=Known(false),ApproachTime=Known(new Seconds(3)),TargetAvailableFor=Known(new Seconds(2))};
        var f=Frame(target,dps:200);var policy=Policy();policy.Observe(f);
        var decision=policy.Assess(f,target);
        Assert.False(decision.DiveAuthorized);Assert.Equal("DiveNeedsKillAndSafeExit",decision.Reason);
    }
    [Fact] public void TowerWithoutWaveRequiresKillAndSafeExitEvenWhenRawTradeIsPositive()
    {
        var result=Policy().ChoosePressure(Frame(Target(wave:0,tank:0),dps:1000));
        Assert.False(result.Target.HasValue);Assert.Equal("DiveNeedsKillAndSafeExit",result.Reason);
    }
    private static TradeTargetObservation RefreshTarget(TradeTargetObservation t,double time)
    {
        Fact<T> Fresh<T>(Fact<T> f)=>f with{Evidence=Known(0,time).Evidence};
        return t with{Kind=Fresh(t.Kind),Enemy=Fresh(t.Enemy),Alive=Fresh(t.Alive),Health=Fresh(t.Health),Distance=Fresh(t.Distance),
            InWeaponRange=Fresh(t.InWeaponRange),FriendlyWaveCount=Fresh(t.FriendlyWaveCount),FriendlyTankProbability=Fresh(t.FriendlyTankProbability),
            StructureDps=Fresh(t.StructureDps),DefenderDps=Fresh(t.DefenderDps),ApproachTime=Fresh(t.ApproachTime),EscapeTime=Fresh(t.EscapeTime),
            SafeExit=Fresh(t.SafeExit),TargetAvailableFor=Fresh(t.TargetAvailableFor),HitProbability=Fresh(t.HitProbability),KillModelComplete=Fresh(t.KillModelComplete)};
    }
    [Fact] public void IncompleteFeedSuppressesUntilQuietRecoveryAndDiscardsOldCredits()
    {
        var policy=Policy();var good=Frame(damage:[Damage(0,1000)]);
        Assert.True(policy.ChoosePressure(good).Target.HasValue);
        var gap=good with{DamageFeedComplete=Known(false),Damage=new([])};
        Assert.Equal("IncompleteDamageEvidence",policy.ChoosePressure(gap).Reason);
        var still=Frame(RefreshTarget(Target(),14.99),time:14.99);
        Assert.Equal("IncompleteDamageEvidence",policy.ChoosePressure(still).Reason);
        var recovered=policy.ChoosePressure(Frame(RefreshTarget(Target(),15.01),time:15.01));
        Assert.True(recovered.Target.HasValue);Assert.Equal(0,recovered.AggregateOutgoing);
        var persistent=Frame(RefreshTarget(Target(),16),time:16) with{DamageFeedComplete=Known(false,16)};
        Assert.Equal("IncompleteDamageEvidence",policy.ChoosePressure(persistent).Reason);
        Assert.Equal("IncompleteDamageEvidence",policy.ChoosePressure(Frame(RefreshTarget(Target(),20),time:20)).Reason);
        Assert.True(policy.ChoosePressure(Frame(life:2)).Target.HasValue);
    }
    [Fact] public void PublicDeathPlusAppliedOwnedLethalConfirmsExactlyOncePerLife()
    {
        var observer=new Bot.Perception.TowerKillConfirmation();var victim=Target().Entity;var now=Frame().Envelope.Issued;
        Assert.False(observer.ConfirmPublicDeath(Actor(),victim,now,now));
        observer.AppliedDamage(Actor(),victim,now,100,50);
        Assert.False(observer.ConfirmPublicDeath(Actor(),victim,now,now));
        observer.AppliedDamage(Actor(),victim,now,100,100);
        Assert.False(observer.ConfirmPublicDeath(Actor(2),victim,now,now));
        observer.AppliedDamage(Actor(),victim,now,100,100);
        Assert.True(observer.ConfirmPublicDeath(Actor(),victim,now,now));
        Assert.False(observer.ConfirmPublicDeath(Actor(),victim,now,now));
        var p=Policy();var confirmed=Damage(0) with{ConfirmedOwnKill=true};
        var result=p.ChoosePressure(Frame(damage:[confirmed]));
        var duplicate=p.ChoosePressure(Frame(damage:[confirmed]));
        Assert.Equal(result.Score,duplicate.Score);Assert.True(result.Score>Policy().ChoosePressure(Frame()).Score);
    }
    [Fact] public void KillJoinRejectsStaleFutureAndWrongGenerationNotices()
    {
        var observer=new Bot.Perception.TowerKillConfirmation();var victim=Target().Entity;var now=Frame().Envelope.Issued;
        observer.AppliedDamage(Actor(),victim,now,100,100);
        var later=now with{Simulation=new(11.1)};
        Assert.False(observer.ConfirmPublicDeath(Actor(),victim,later,later));
        Assert.False(observer.ConfirmPublicDeath(Actor(),victim,now,now with{Simulation=new(10.3)}));
        Assert.False(observer.ConfirmPublicDeath(Actor(),victim,now with{Simulation=new(10.1)},now));
        Assert.False(observer.ConfirmPublicDeath(Actor(),victim with{Generation=new(2)},now,now));
    }
    [Fact] public void RejectedTradeLosesDespiteHigherTowerStandCommonValue()
    {
        var rejected=Policy().ChoosePressure(Frame(Target(wave:0),dps:1000));
        Assert.False(rejected.Target.HasValue);
        // Tower common4 exceeds Lane2 by2; zero rejection cost would wrongly win.
        var pressure=TowerTradeCompatibility.PressureScore(true,rejected,E(4));
        var choice=new UtilitySelector().Select([new(new(ActivityKind.LanePresence,0,0),E(2)),
            new(new(ActivityKind.PressureStructure,2,0),pressure),new(new(ActivityKind.RetreatHeal,0,0),E(0))],new OptionAssessment[3],null);
        Assert.Equal(ActivityKind.LanePresence,choice.Key.Kind);
        Assert.True(pressure.TryValue(out float value));Assert.Equal(-1,value);
    }
    [Fact] public void DeathBeforeOurLethalHitCannotConfirm()
    {
        var observer=new Bot.Perception.TowerKillConfirmation();var victim=Target().Entity;var death=Frame().Envelope.Issued;
        var hit=death with{Simulation=new(10.1)};
        observer.AppliedDamage(Actor(),victim,hit,100,100);
        Assert.False(observer.ConfirmPublicDeath(Actor(),victim,death,hit));
    }
    [Theory][InlineData("cautious")][InlineData("aggressive")]
    public void CalibratedReplayUsesCommonTermsAndTankedTradeBeatsLaneButUntankedLoses(string persona)
    {
        using var json=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"profiles","leash-"+persona+".json")));
        var hpProfile=LeashHealthProfile.Read(json.RootElement.GetProperty("activityHealth"));
        Estimate Common(ActivityKind kind,float position,float hp=1000)=>LeashActivityScoring.Score(position,0,E(0),E(hp),E(1000),E(0),hpProfile,new(kind,0,0),null,new float[7],out _);
        var selector=new UtilitySelector();var policy=Policy();
        for(int tick=0;tick<6;tick++)
        {
            double time=10+tick*.1;bool supported=tick%2==0;
            var target=RefreshTarget(Target(wave:1,tank:supported?1:0) with{EscapeTime=Known(new Seconds(2))},time);
            var trade=policy.ChoosePressure(Frame(target,time:time));
            if(!supported)Assert.Equal("NegativeExchangeWithoutKill",trade.Reason);
            var common=Common(ActivityKind.PressureStructure,1);
            var pressure=TowerTradeCompatibility.PressureScore(true,trade,common);
            var choice=selector.Select([new(new(ActivityKind.LanePresence,0,0),Common(ActivityKind.LanePresence,1)),
                new(new(ActivityKind.PressureStructure,2,0),pressure),new(new(ActivityKind.RetreatHeal,0,0),Common(ActivityKind.RetreatHeal,0))],new OptionAssessment[3],null);
            Assert.Equal(supported?ActivityKind.PressureStructure:ActivityKind.LanePresence,choice.Key.Kind);
            Assert.True(pressure.TryValue(out float actual));
            if(supported)Assert.InRange(actual,2,1+TowerTradeCompatibility.MaximumTradeOpportunity);
        }
        var positive=Policy().ChoosePressure(Frame());
        var penalized=TowerTradeCompatibility.PressureScore(true,positive,Common(ActivityKind.PressureStructure,-20));
        Assert.True(penalized.TryValue(out float score));Assert.True(score<0); // location penalty is not erased
        var low=selector.Select([new(new(ActivityKind.LanePresence,0,0),Common(ActivityKind.LanePresence,1,100)),
            new(new(ActivityKind.PressureStructure,2,0),TowerTradeCompatibility.PressureScore(true,positive,Common(ActivityKind.PressureStructure,1,100))),
            new(new(ActivityKind.RetreatHeal,0,0),Common(ActivityKind.RetreatHeal,0,100))],new OptionAssessment[3],null);
        Assert.Equal(ActivityKind.RetreatHeal,low.Key.Kind);
    }
    [Theory][InlineData("cautious")][InlineData("aggressive")]
    public void OffAndNonPressurePathsMatchPinnedLegacySideBySide(string persona)
    {
        using var json=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"profiles","leash-"+persona+".json")));
        var config=json.RootElement;var weights=config.GetProperty("targets");
        var scene=new LeashScene{Actor=1,Tick=1,Alive=true,Self=PositionEstimate.From(Vector3.Zero,SourceId.Admission),WeaponDamage=E(50),Threat=E(0),
            TargetUtility=TargetUtilityProfile.Read(config.GetProperty("targetUtility")),TargetWeights=new(weights.GetProperty("minion").GetSingle(),weights.GetProperty("tower").GetSingle(),weights.GetProperty("hero").GetSingle(),weights.GetProperty("lastHit").GetSingle(),weights.GetProperty("distancePenalty").GetSingle())};
        var disabled=Policy(false).ChoosePressure(Frame());Assert.False(disabled.Applied);
        for(int i=0;i<120;i++)
        {
            var cls=(LeashTargetClass)(1+i%3);var target=new LeashTarget(7,cls,PositionEstimate.From(new Vector3(100+i*10,0,0),SourceId.Admission),i%2==0?E(10+i*20):default,1,true,i%2==0?E(1):default,true);
            scene.SetTargets([target]);scene.PressureOverrideEnabled=false;
            foreach(var activity in new[]{ActivityKind.LanePresence,ActivityKind.PressureStructure,ActivityKind.RetreatHeal})
                Assert.Equal(PinnedLegacyTargetSelection.Choose(scene,activity),LeashTargetSelection.Choose(scene,activity));
            var legacy=LeashActivityScoring.Score(1,0,E(0),E(1000),E(1000),E(0),LeashHealthProfile.Read(config.GetProperty("activityHealth")),new(ActivityKind.PressureStructure,7,0),null,new float[7],out _);
            Assert.Equal(legacy,TowerTradeCompatibility.PressureScore(false,disabled,legacy));
            scene.PressureOverrideEnabled=true;scene.PressureOverrideTarget=7;scene.PressureOverrideRank=-10;
            Assert.Equal(PinnedLegacyTargetSelection.Choose(scene,ActivityKind.LanePresence),LeashTargetSelection.Choose(scene,ActivityKind.LanePresence));
            Assert.Equal(PinnedLegacyTargetSelection.Choose(scene,ActivityKind.RetreatHeal),LeashTargetSelection.Choose(scene,ActivityKind.RetreatHeal));
        }
    }
    private static Bot.Perception.StaticTowerKillPerception TrainedTower()
    {
        var sensor=new Bot.Perception.StaticTowerKillPerception();var target=Target().Entity;float hp=5000;
        for(int i=0;i<=80;i++)
        {
            double time=2+i*.1;
            sensor.Pose(Actor(),time,new Vector3(150+(i-80)*20,0,0));
            if(i>0){sensor.AppliedPrimaryDamage(Actor(),target,18);hp-=18;}
            sensor.ObserveTarget(Actor(),target,time,hp,200,0,true);
        }
        return sensor;
    }
    private static Bot.Perception.TowerKillForecast ForecastTower(Bot.Perception.StaticTowerKillPerception sensor,
        Func<Vector3,Vector3,Bot.Perception.EscapeRoute?>? query=null)
        =>sensor.Forecast(Actor(),Target().Entity,10,new(150,0,0),Vector3.Zero,200,
            new[]{new Bot.Perception.TowerCover(Vector3.Zero,200,100)},query??((from,to)=>new(new[]{from,to},Vector3.Distance(from,to),true)));
    [Fact] public void PerceptionRouteAndMeasuredDamageMakeProjectedTowerKillLiveBeforeDeath()
    {
        var forecast=ForecastTower(TrainedTower());Assert.True(forecast.Complete);Assert.True(forecast.EscapeSeconds>0);Assert.True(forecast.EffectiveDpsLower>0);
        var target=Bot.Perception.StaticTowerKillPerception.Apply(Target(hp:120,wave:0,tank:0),forecast,Known(0).Evidence);
        var good=Policy().ChoosePressure(Frame(target,hp:700));
        Assert.True(good.KillProjected);Assert.True(good.DiveAuthorized);Assert.True(good.ProjectedExitHp>=100);
        Assert.Equal(120/forecast.EffectiveDpsLower,good.TimeToKill!.Value,5);
        Assert.Equal(0,good.AggregateOutgoing); // no post-hoc credit needed
        var alternatives=Frame(target,hp:700) with{Targets=new(new[]{Target(3),target})};
        Assert.Equal(2ul,Policy().ChoosePressure(alternatives).Target.Value.Id.Value);
        var low=Policy().ChoosePressure(Frame(target,hp:500));Assert.False(low.Target.HasValue);
        Assert.True(target.EffectiveDpsLower!.Value.HasValue);Assert.Equal(KnowledgeState.Unknown,(target with{HitProbability=Missing<Fraction>()}).HitProbability.State);
        var unknownHit=target with{HitProbability=Missing<Fraction>()};Assert.True(Policy().ChoosePressure(Frame(unknownHit,hp:700)).KillProjected);
        var stale=target with{EffectiveDpsLower=Known(new HpPerSecond(100),9),HitProbability=Known(new Fraction(1))};
        Assert.False(Policy().ChoosePressure(Frame(stale,hp:700)).KillProjected);
    }
    [Fact] public void ForecastRequiresCompletePublicRouteAndOutsideExit()
    {
        Assert.False(ForecastTower(TrainedTower(),(a,b)=>null).Complete);
        Assert.False(ForecastTower(TrainedTower(),(a,b)=>new(new[]{a,b},Vector3.Distance(a,b),false)).Complete);
        Assert.False(ForecastTower(TrainedTower(),(a,b)=>new(new[]{a,Vector3.Zero},100,true)).Complete);
        var shifted=TrainedTower().Forecast(Actor(),Target().Entity,10,new(121,0,0),Vector3.Zero,200,
            new[]{new Bot.Perception.TowerCover(Vector3.Zero,200,100)},(a,b)=>new(new[]{a,b-new Vector3(40,0,0)},Vector3.Distance(a,b),true));
        Assert.False(shifted.Complete);Assert.Equal("ExitStillCovered",shifted.Reason);
        var sensor=TrainedTower();var multi=sensor.Forecast(Actor(),Target().Entity,10,new(150,0,0),Vector3.Zero,200,
            new[]{new Bot.Perception.TowerCover(Vector3.Zero,200,100),new Bot.Perception.TowerCover(new(1000,0,0),200,100)},(a,b)=>new(new[]{a,b},Vector3.Distance(a,b),true));
        Assert.True(multi.Complete);Assert.True(Vector3.Distance(multi.Exit,new(1000,0,0))>264);
    }
    [Fact] public void DamageBoundDoesNotBecomeAccuracyOrCreditUnattributedTargetLoss()
    {
        var sensor=new Bot.Perception.StaticTowerKillPerception();float hp=5000;
        for(int i=0;i<=80;i++)
        {
            double time=2+i*.1;sensor.Pose(Actor(),time,new(150+(i-80)*20,0,0));hp-=18;
            // Ally/proc/unattributed target loss, no primary receipt: never credit it.
            sensor.ObserveTarget(Actor(),Target().Entity,time,hp,200,0,true);
        }
        Assert.False(ForecastTower(sensor).Complete);
        var trained=TrainedTower();trained.ObserveTarget(Actor(),Target().Entity,10,100,200,0,false);
        Assert.False(ForecastTower(trained).Complete);
        Assert.False(trained.Forecast(Actor(2),Target().Entity,10,new(150,0,0),Vector3.Zero,200,
            new[]{new Bot.Perception.TowerCover(Vector3.Zero,200,100)},(a,b)=>new(new[]{a,b},Vector3.Distance(a,b),true)).Complete);
    }
    [Fact] public void ModuleHasNoGameFrameworkOrPerceptionImplementationReference()
    {
        Assert.DoesNotContain(typeof(TowerTradePolicy).Assembly.GetReferencedAssemblies(),a=>a.Name!.Contains("Deadworks")||a.Name.Contains("Bot.Perception")||a.Name.Contains("Bot.Host"));
    }
    private static Estimate E(float value)=>Estimate.From(value,SourceId.Admission);
}
