using System.Numerics;
using System.Text.Json;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Selection;
using MetaBot.Model;
using Xunit;
using Kind=MetaBot.Decision.EntityKind;

public sealed class TowerTests
{
    private static Estimate K(float x)=>Estimate.From(x,SourceId.Admission);
    private static PositionEstimate P(float x)=>PositionEstimate.From(new(x,0,0),SourceId.Admission);
    private static LeashScene Scene(string persona="cautious",bool enabled=false)
    {
        using var json=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"profiles","leash-"+persona+".json")));
        var t=json.RootElement.GetProperty("targets");
        return new(){Actor=1,Tick=10,Alive=true,Self=P(0),Threat=K(0),WeaponDamage=K(50),
            TargetUtility=TargetUtilityProfile.Read(json.RootElement.GetProperty("targetUtility")),
            TargetWeights=new(t.GetProperty("minion").GetSingle(),t.GetProperty("tower").GetSingle(),t.GetProperty("hero").GetSingle(),t.GetProperty("lastHit").GetSingle(),t.GetProperty("distancePenalty").GetSingle()),TowerTargetingFix=enabled};
    }
    private static LeashTarget Tower(uint id=2,float distance=1000,Estimate health=default,Estimate tank=default)
        =>new(id,LeashTargetClass.Tower,P(distance),health,10,true,tank,true);
    [Fact] public void N8RetainedCohortHasZeroPositiveOf29302AndMeasuredExamplesReproduceGate()
    {
        using var json=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"n8-retained-summary.json")));
        int total=0,positive=0,examples=0;
        foreach(var row in json.RootElement.GetProperty("cohorts").EnumerateArray())
        {
            Assert.NotEqual("47",row.GetProperty("run").GetString());
            total+=row.GetProperty("count").GetInt32();positive+=row.GetProperty("positive").GetInt32();
            Assert.True(row.GetProperty("maximum").GetSingle()<0);
            foreach(var sample in row.GetProperty("examples").EnumerateArray())
            {
                var scene=Scene(row.GetProperty("persona").GetString()!);
                float distance=-sample.GetProperty("distance").GetSingle()/scene.TargetWeights.DistancePenalty;
                float damage=-sample.GetProperty("damage").GetSingle()/scene.TargetUtility!.DamageWeight;
                scene.Threat=K(damage);
                // Run46's retained eligible cohort had admitted friendly tank probability1.
                Estimate tank=row.GetProperty("run").GetString()=="46"?K(1):default;
                scene.SetTargets([Tower(distance:distance,tank:tank)]);
                var legacy=LeashTargetSelection.Choose(scene,ActivityKind.PressureStructure);
                Assert.False(legacy.HasTarget);
                Assert.True(MathF.Abs(legacy.RunnerUpScore!.Value-sample.GetProperty("score").GetSingle())<.0001f);
                scene.TowerTargetingFix=true;
                Assert.True(LeashTargetSelection.Choose(scene,ActivityKind.PressureStructure).HasTarget);
                examples++;
            }
        }
        Assert.Equal(29302,total);Assert.Equal(0,positive);Assert.True(examples>0);
    }
    [Theory][InlineData("cautious")][InlineData("aggressive")]
    public void WaveTankedTowerIsSelectedEvenWithKnownHighHpNegativeRank(string persona)
    {
        var scene=Scene(persona);scene.SetTargets([Tower(health:K(5000),tank:K(1))]);
        Assert.False(LeashTargetSelection.Choose(scene,ActivityKind.PressureStructure).HasTarget);
        scene.TowerTargetingFix=true;
        var choice=LeashTargetSelection.Choose(scene,ActivityKind.PressureStructure);
        Assert.True(choice.HasTarget);Assert.True(choice.Score<0);
        Assert.False(choice.RunnerUpScore.HasValue); // no phantom NoOverride runner0
    }
    [Fact] public void UnknownTankIsNeutralButKnownUntankedRiskStillCosts()
    {
        var scene=Scene(enabled:true);scene.SetTargets([Tower()]);
        var unknown=LeashTargetSelection.Choose(scene,ActivityKind.PressureStructure);
        scene.SetTargets([Tower(tank:K(1))]);var tanked=LeashTargetSelection.Choose(scene,ActivityKind.PressureStructure);
        scene.SetTargets([Tower(tank:K(0))]);var untanked=LeashTargetSelection.Choose(scene,ActivityKind.PressureStructure);
        Assert.Equal(tanked.Score,unknown.Score,5);Assert.True(unknown.UsedPrior);
        Assert.True(MathF.Abs(tanked.Score-untanked.Score-scene.TargetUtility!.TowerDps*scene.TargetUtility.EngageHorizon*scene.TargetUtility.TowerExposureWeight)<.0001f);
    }
    [Fact] public void MissingHpIsNeutralAndAdmittedHpChangesOutcome()
    {
        var scene=Scene(enabled:true);scene.SetTargets([Tower(tank:K(1))]);
        var missing=LeashTargetSelection.Choose(scene,ActivityKind.PressureStructure);
        scene.SetTargets([Tower(health:K(50),tank:K(1))]);var low=LeashTargetSelection.Choose(scene,ActivityKind.PressureStructure);
        scene.SetTargets([Tower(health:K(5000),tank:K(1))]);var high=LeashTargetSelection.Choose(scene,ActivityKind.PressureStructure);
        Assert.Equal(low.Score,missing.Score,5);Assert.True(high.Score<low.Score);
    }
    [Fact] public void PublicOrStaleHealthNeverEntersTargetOutcome()
    {
        var source=new ObservedEntity(2,3,new(1000,0,0),"Structure",Alive:true)
            {Fields=PolicyFields.MapPublic,VisibleHealth=5000,EvidenceAt=10};
        Assert.False(AdmittedTowerHealth.Read(source,10).HasValue);
        var seen=source with{Fields=PolicyFields.Seen|PolicyFields.MapPublic};
        Assert.Equal(5000,AdmittedTowerHealth.Read(seen,10).TryValue(out var hp)?hp:-1);
        Assert.False(AdmittedTowerHealth.Read(seen,10.251f).HasValue);
        Assert.False(AdmittedTowerHealth.Read(seen,9).HasValue);
        var fact=new BeliefEntity(2,default,3,Kind.Structure,P(1000),K(1),K(1),default,default);
        var projected=AdmittedTowerHealth.Project(fact,seen,10);
        var target=LeashTargetProducer.Create(projected,2,Vector3.Zero,2500,7000,10,K(1));
        Assert.True(target.HasValue);Assert.True(target.Value.Health.TryValue(out hp));Assert.Equal(5000,hp);
        Assert.False(AdmittedTowerHealth.Project(fact,seen with{Handle=3},10).Health.HasValue);
    }
    [Fact] public void NoTargetIsInventedAndTiesAndRunnerUpAreStable()
    {
        var scene=Scene(enabled:true);
        Assert.False(LeashTargetSelection.Choose(scene,ActivityKind.PressureStructure).HasTarget);
        scene.SetTargets([Tower(3,health:K(5000)),Tower(2,health:K(5000)),Tower(4,health:K(5000))]);
        var best=LeashTargetSelection.Choose(scene,ActivityKind.PressureStructure);
        Assert.Equal(2u,best.Target.Handle);Assert.Equal(3u,best.RunnerUpTarget);
        Assert.False(LeashTargetSelection.Choose(scene,ActivityKind.RetreatHeal).HasTarget);
        scene.SetTargets([Tower() with{AdmittedTick=9},Tower(3) with{Alive=false}]);
        Assert.False(LeashTargetSelection.Choose(scene,ActivityKind.PressureStructure).HasTarget);
    }
}
