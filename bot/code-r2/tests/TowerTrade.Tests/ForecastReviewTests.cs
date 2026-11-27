using System.Numerics;
using System.Text.Json;
using Bot.Contracts;
using Bot.Perception;
using Xunit;
using Xunit.Abstractions;

public sealed partial class TradeTests
{
    private readonly ITestOutputHelper output;
    public TradeTests(ITestOutputHelper output)=>this.output=output;
    private sealed record TowerCase(StaticTowerKillPerception Sensor,double At,float Hp);
    private static TowerCase StationaryTower(int windows=8,float efficiency=.9f,float[]? velocities=null)
    {
        var sensor=new StaticTowerKillPerception();var actor=Actor();var target=Target().Entity;
        velocities??=[200,200,200];const float step=.125f;
        var pose=new Vector3(150-velocities.Sum()*step,0,0);sensor.Pose(actor,0,pose);
        for(int i=0;i<velocities.Length;i++)
        {pose.X+=velocities[i]*step;sensor.Pose(actor,(i+1)*step,pose);}
        float hp=120+windows*.5f*200*efficiency;
        sensor.Pose(actor,.5,new(150,0,0));sensor.ObserveTarget(actor,target,.5,hp,200,0,true);
        for(int i=1;i<=windows*4;i++)
        {
            double at=.5+i*step;sensor.Pose(actor,at,new(150,0,0));sensor.Shot(actor,25);
            float lost=25*efficiency;hp-=lost;sensor.AppliedPrimaryDamage(actor,target,lost);
            sensor.ObserveTarget(actor,target,at,hp,200,0,true);
        }
        return new(sensor,.5+windows*.5,hp);
    }
    private static TowerKillForecast ReviewForecast(TowerCase c,
        Func<Vector3,Vector3,EscapeRoute?>? query=null,float coverDps=232)
        =>c.Sensor.Forecast(Actor(),Target().Entity,c.At,new(150,0,0),Vector3.Zero,200,
            [new(Vector3.Zero,200,coverDps)],query??((a,b)=>new([a,b],Vector3.Distance(a,b),true)));
    private static TradeTargetObservation ReviewTarget(TowerCase c,TowerKillForecast forecast)
        =>StaticTowerKillPerception.Apply(RefreshTarget(Target(hp:c.Hp,wave:0,tank:0),c.At),forecast,Known(0,c.At).Evidence);

    [Fact] public void ComputedDefenderDpsAndUncertaintySurviveApplyAndCanRefuseTheKill()
    {
        var forecast=ForecastTower(TrainedTower());
        var defenders=Known(new HpPerSecond(400),error:25);
        var source=Target(hp:120,wave:0,tank:0) with{DefenderDps=defenders};
        var applied=StaticTowerKillPerception.Apply(source,forecast,Known(0).Evidence);
        Assert.Same(defenders,applied.DefenderDps);
        Assert.False(Policy().ChoosePressure(Frame(applied,hp:700)).Target.HasValue);
        var low=source with{DefenderDps=Known(new HpPerSecond(20),error:7)};
        var floor=StaticTowerKillPerception.Apply(low,forecast,Known(0).Evidence).DefenderDps;
        Assert.Equal(50,floor.Value.Value.Value);Assert.Equal(7,floor.AbsoluteError.Value);
        Assert.Equal(low.DefenderDps.Evidence,floor.Evidence);Assert.Equal(KnowledgeState.Estimated,floor.State);
        var unknown=Missing<HpPerSecond>();
        Assert.Same(unknown,StaticTowerKillPerception.Apply(source with{DefenderDps=unknown},forecast,Known(0).Evidence).DefenderDps);
        var stale=Known(new HpPerSecond(400),9);
        Assert.Same(stale,StaticTowerKillPerception.Apply(source with{DefenderDps=stale},forecast,Known(0).Evidence).DefenderDps);
    }

    [Fact] public void SlowestMeasuredSpeedFailsExitWhereFastSpeedWouldPass()
    {
        var slow=StationaryTower(velocities:[80,400,400]);var fast=StationaryTower(velocities:[400,400,400]);
        var slowForecast=ReviewForecast(slow);var fastForecast=ReviewForecast(fast);
        Assert.True(slowForecast.Complete);Assert.True(fastForecast.Complete);
        Assert.False(Policy().ChoosePressure(Frame(ReviewTarget(slow,slowForecast),time:slow.At)).Target.HasValue);
        Assert.True(Policy().ChoosePressure(Frame(ReviewTarget(fast,fastForecast),time:fast.At)).KillProjected);
        Assert.True(slowForecast.EscapeSeconds>fastForecast.EscapeSeconds);
    }

    [Fact] public void LongerThanTenSecondCompleteExitIsRefusedBeforeUtility()
    {
        var scenario=StationaryTower();
        var result=ReviewForecast(scenario,(a,b)=>
        {
            var via=a+new Vector3(0,800,0);
            return new([a,via,b],Vector3.Distance(a,via)+Vector3.Distance(via,b),true);
        });
        Assert.False(result.Complete);Assert.Equal("ExitForecastTooLong",result.Reason);
    }

    [Fact] public void StationaryCurrentPoseKeepsPerLifeSpeedButSixSecondPoseGapDoesNot()
    {
        var fresh=StationaryTower(windows:24);
        Assert.True(ReviewForecast(fresh).Complete); // stationary12s; old movement-age test refused it
        var stale=StationaryTower();float hp=5000;
        // Continue a valid damage feed while withholding OWN pose evidence for6s.
        for(int i=1;i<=48;i++)
        {
            double at=stale.At+i*.125;stale.Sensor.Shot(Actor(),25);
            stale.Sensor.AppliedPrimaryDamage(Actor(),Target().Entity,22.5f);hp-=22.5f;
            stale.Sensor.ObserveTarget(Actor(),Target().Entity,at,hp,200,0,true);
        }
        var result=ReviewForecast(stale with{At=stale.At+6});
        Assert.False(result.Complete);Assert.Equal("OwnSpeedUnavailable",result.Reason);
        stale.Sensor.Pose(Actor(),stale.At+6,new(150,0,0));
        Assert.False(ReviewForecast(stale with{At=stale.At+6}).Complete); // one fresh pose cannot revive pre-gap speed
        Assert.False(stale.Sensor.Forecast(Actor(2),Target().Entity,stale.At+6,new(150,0,0),Vector3.Zero,200,
            [new(Vector3.Zero,200,232)],(a,b)=>new([a,b],Vector3.Distance(a,b),true)).Complete);
    }

    [Fact] public void HoeffdingLowerBoundRefusesKillThatTheMeanWouldAuthorize()
    {
        var few=StationaryTower(windows:8,efficiency:.45f);
        var many=StationaryTower(windows:64,efficiency:.45f);
        var low=ReviewForecast(few,coverDps:100);var supported=ReviewForecast(many,coverDps:100);
        Assert.True(low.Complete);Assert.True(supported.Complete);
        Assert.False(Policy().ChoosePressure(Frame(ReviewTarget(few,low),time:few.At,hp:1500,max:1500)).KillProjected);
        Assert.True(Policy().ChoosePressure(Frame(ReviewTarget(many,supported),time:many.At,hp:1500,max:1500)).KillProjected);
    }

    [Fact] public void SevenDamageWindowsCannotStartAnExitQueryOrKillProjection()
    {
        var scenario=StationaryTower(windows:7);int queries=0;
        var result=ReviewForecast(scenario,(a,b)=>{queries++;return new([a,b],Vector3.Distance(a,b),true);});
        Assert.False(result.Complete);Assert.Equal("DamageSamplesInsufficient",result.Reason);Assert.Equal(0,queries);
        Assert.True(ReviewForecast(StationaryTower(windows:8)).Complete);
    }

    [Fact] public void InvalidAndRewoundPoseCannotRecycleAnOlderSpeedModel()
    {
        var scenario=StationaryTower();scenario.Sensor.Pose(Actor(),scenario.At,new(float.NaN,0,0));
        Assert.False(ReviewForecast(scenario).Complete);
        scenario=StationaryTower();scenario.Sensor.Pose(Actor(),scenario.At-1,new(150,0,0));
        Assert.False(ReviewForecast(scenario).Complete);
    }

    [Fact] public void ReportForecastEligibilityAndProjectedKillRateDuringStationaryFire()
    {
        var sensor=new StaticTowerKillPerception();var target=Target().Entity;
        for(int i=0;i<4;i++)sensor.Pose(Actor(),i*.125,new(75+i*25,0,0));
        const double start=.5,lastMoving=.375;float hp=2500;
        sensor.ObserveTarget(Actor(),target,start,hp,200,0,true);
        var reasons=new Dictionary<string,int>();int complete=0,oldEligible=0,kills=0,oldKills=0,completeAtTwelve=0,killsAtTwelve=0;
        double? first=null,firstKill=null;
        for(int i=0;i<=108;i++)
        {
            double at=start+i*.125;sensor.Pose(Actor(),at,new(150,0,0));
            if(i>0){sensor.Shot(Actor(),25);hp-=22.5f;sensor.AppliedPrimaryDamage(Actor(),target,22.5f);sensor.ObserveTarget(Actor(),target,at,hp,200,0,true);}
            var scenario=new TowerCase(sensor,at,hp);var forecast=ReviewForecast(scenario);
            reasons[forecast.Reason]=reasons.GetValueOrDefault(forecast.Reason)+1;
            if(!forecast.Complete)continue;
            complete++;if(i<=96)completeAtTwelve++;first??=at;bool old=at-lastMoving<=5;if(old)oldEligible++;
            var decision=Policy().ChoosePressure(Frame(ReviewTarget(scenario,forecast),time:at,hp:2000,max:2000));
            if(decision.KillProjected){kills++;if(i<=96)killsAtTwelve++;firstKill??=at;if(old)oldKills++;}
        }
        Assert.Equal(4,first!.Value-start);Assert.Equal(77,complete);Assert.Equal(8,oldEligible);Assert.Equal(65,completeAtTwelve);Assert.Equal(0,killsAtTwelve);
        Assert.True(kills>0);Assert.Equal(0,oldKills);
        output.WriteLine("TOWER_FORECAST_RATE "+JsonSerializer.Serialize(new{
            scope="constructed stationary fixture; eligibility is NOT native fire or measured live success",
            seconds=13.5,attempts=109,minimumDamageWindows=8,minimumWindowSeconds=.5,
            nominalShotDamage=25,nominalDps=200,declaredShotEventsPerSecond=8,
            firstCompleteAfterSeconds=first-start,complete,completeFraction=(double)complete/109,
            postWarmupCompleteFraction=1,oldMovementExpiryEligible=oldEligible,
            oldEligibilityWindowSeconds=lastMoving+5-first.Value,
            projectedKillDecisions=kills,firstProjectedKillAfterSeconds=firstKill-start,oldProjectedKillDecisions=oldKills,
            firstTwelveSeconds=new{attempts=97,complete=completeAtTwelve,projectedKills=killsAtTwelve},
            nativeForecastQueryCeilingPerActorHz=2,nativeActualFireRate=(double?)null,
            nativeGap="no runtime; existing N5_PROJECTED_TOWER_FORECAST and trade decisions must supply the live fractions",reasons}));
    }
}
