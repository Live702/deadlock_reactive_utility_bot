using Bot.Contracts;
using Bot.Utility;
using System.Numerics;
using System.Text.Json;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Selection;
using Xunit;
using K=Bot.Contracts.EntityKind;
public sealed class TradeTests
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
        var applied=TowerTradeCompatibility.PressureScore(true,result,E(-100));Assert.True(applied.TryValue(out float activityValue));Assert.Equal(result.Score,activityValue);
        var chosen=new UtilitySelector().Select([new(new(ActivityKind.LanePresence,0,0),E(2)),new(new(ActivityKind.PressureStructure,2,0),applied),new(new(ActivityKind.RetreatHeal,0,0),E(0))],new OptionAssessment[3],null);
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
    [Fact] public void ModuleHasNoGameFrameworkOrPerceptionImplementationReference()
    {
        Assert.DoesNotContain(typeof(TowerTradePolicy).Assembly.GetReferencedAssemblies(),a=>a.Name!.Contains("Deadworks")||a.Name.Contains("Bot.Perception")||a.Name.Contains("Bot.Host"));
    }
    private static Estimate E(float value)=>Estimate.From(value,SourceId.Admission);
}
