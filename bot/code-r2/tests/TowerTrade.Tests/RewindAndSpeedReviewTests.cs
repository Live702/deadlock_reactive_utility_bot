using System.Numerics;
using System.Text.Json;
using Bot.Perception;
using Xunit;

public sealed partial class TradeTests
{
    private static TowerCase FreshStationaryDamage(StaticTowerKillPerception sensor,double start,
        Action<TowerCase,int>? afterSample=null)
    {
        float hp=1000;var target=Target().Entity;
        sensor.ObserveTarget(Actor(),target,start,hp,200,0,true);
        for(int i=1;i<=32;i++)
        {
            double at=start+i*.125;
            sensor.Pose(Actor(),at,new(150,0,0));sensor.Shot(Actor(),25);
            hp-=22.5f;sensor.AppliedPrimaryDamage(Actor(),target,22.5f);
            sensor.ObserveTarget(Actor(),target,at,hp,200,0,true);
            afterSample?.Invoke(new(sensor,at,hp),i);
        }
        return new(sensor,start+4,hp);
    }

    [Fact] public void RewindInvalidatesSpeedUntilThreeNewMovingSamplesEvenWithFreshDamage()
    {
        var old=StationaryTower();Assert.True(ReviewForecast(old).Complete);
        double rewind=old.At-.125;
        old.Sensor.Pose(Actor(),rewind,new(150,0,0));
        // Seed and learn damage AFTER the rewind. Damage availability cannot hide
        // a missing speed reset, and stationary poses cannot add moving samples.
        var current=FreshStationaryDamage(old.Sensor,rewind);
        int queries=0;
        EscapeRoute? Query(Vector3 a,Vector3 b){queries++;return new([a,b],Vector3.Distance(a,b),true);}
        var noSpeed=ReviewForecast(current,Query);
        Assert.False(noSpeed.Complete);Assert.Equal("OwnSpeedUnavailable",noSpeed.Reason);Assert.Equal(0,queries);
        for(int i=1;i<=3;i++)
        {
            double at=current.At+i*.0625;
            var pose=new Vector3(i==3?150:150-i*25,0,0);
            current.Sensor.Pose(Actor(),at,pose);
            var forecast=current.Sensor.Forecast(Actor(),Target().Entity,at,pose,Vector3.Zero,200,
                [new(Vector3.Zero,200,232)],Query);
            if(i<3)
            {Assert.False(forecast.Complete);Assert.Equal("OwnSpeedUnavailable",forecast.Reason);Assert.Equal(0,queries);}
            else {Assert.True(forecast.Complete);Assert.Equal(1,queries);}
        }
    }

    [Fact] public void RewindDropsDamageWindowsEvenAfterThreeFreshSpeedSamples()
    {
        var old=StationaryTower();Assert.True(ReviewForecast(old).Complete);
        double rewind=old.At-.125;
        old.Sensor.Pose(Actor(),rewind,new(75,0,0));
        for(int i=1;i<=3;i++)old.Sensor.Pose(Actor(),rewind+i*.125,new(75+i*25,0,0));
        // Do not ObserveTarget yet: its independent target-time reset must not
        // conceal the missing clock-rewind damage reset. The old target stamp
        // is exactly0.25s old, not future/stale, and own pose/speed are fresh.
        var current=old with{At=rewind+3*.125};int queries=0;
        EscapeRoute? Query(Vector3 a,Vector3 b){queries++;return new([a,b],Vector3.Distance(a,b),true);}
        var reset=ReviewForecast(current,Query);
        Assert.False(reset.Complete);Assert.Equal("DamageSamplesInsufficient",reset.Reason);Assert.Equal(0,queries);
        var relearned=FreshStationaryDamage(old.Sensor,current.At,(c,sample)=>
        {
            if(sample==28)
            {
                var seven=ReviewForecast(c,Query);
                Assert.False(seven.Complete);Assert.Equal("DamageSamplesInsufficient",seven.Reason);Assert.Equal(0,queries);
            }
        });
        Assert.True(ReviewForecast(relearned,Query).Complete);Assert.Equal(1,queries);
    }

    [Theory][InlineData(1)][InlineData(2)]
    public void OneOrTwoDashLikeSpeedSamplesCannotAuthorizeAnEscape(int count)
    {
        var scenario=StationaryTower(velocities:Enumerable.Repeat(1000f,count).ToArray());int queries=0;
        var forecast=ReviewForecast(scenario,(a,b)=>{queries++;return new([a,b],Vector3.Distance(a,b),true);});
        Assert.False(forecast.Complete);Assert.Equal("OwnSpeedUnavailable",forecast.Reason);Assert.Equal(0,queries);
        Assert.True(ReviewForecast(StationaryTower(velocities:[1000,1000,1000])).Complete);
    }

    [Fact] public void ReportNecessaryFinisherHpCeilingsFromTheProductionLowerBound()
    {
        var rows=new List<object>();
        foreach(var (fraction,eight,sixteen) in new[]{(.9f,467,594),(.7f,267,394),(.5f,67,194)})
        foreach(var (samples,rounded) in new[]{(8,eight),(16,sixteen)})
        {
            var forecast=ReviewForecast(StationaryTower(windows:samples,efficiency:fraction),coverDps:100);
            Assert.True(forecast.Complete);Assert.Equal(samples,forecast.Samples);
            double ceiling=5*forecast.EffectiveDpsLower;
            Assert.InRange(ceiling,rounded,rounded+1);
            rows.Add(new{appliedFraction=fraction,samples,effectiveDpsLower=forecast.EffectiveDpsLower,
                necessaryHpCeilingStrictlyBelow=ceiling,reportedApproximateHp=rounded});
        }
        output.WriteLine("TOWER_FINISHER_CEILINGS "+JsonSerializer.Serialize(new{
            nominalDps=200,targetAvailableSeconds=5,rows,
            scope="necessary TTK ceilings only; exitHP, threat, net trade and activity selection may refuse below them; not measured hit fractions/native firing"}));
    }
}
