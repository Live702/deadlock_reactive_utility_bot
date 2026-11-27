using System.Numerics;
using Bot.Contracts;
using DeadworksManaged.Api;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using MetaBot.Model;
using MetaBot.Perception.Legacy;
using MetaBot.Movement.Legacy;
using Xunit;
[assembly: CollectionBehavior(DisableTestParallelization = true)]

public sealed class LegacySensingTests
{
    private static readonly StructureDangerProfile Profile = new(32,40,250,.2f,150,300,1,.2f,1,1,1,1,.5f,2,1,1,5,50,100);
    private static NavPathFollower Follower(params Vector3[] points) => new(new(points.Select(p=>new NavWaypoint(p)).ToArray()));
    private static void EqualBits(float expected,float actual) => Assert.Equal(BitConverter.SingleToInt32Bits(expected),BitConverter.SingleToInt32Bits(actual));

    // Pinned old implementation: 76b03da, Structures.cs ScoreStructureRoute.
    // Deliberately separate from the new report/facade path; exact arithmetic order.
    private static float OldRoute(NavPathFollower? follower,Vector3 start,StructureHazard[] hazards)
    {
        float route=0;
        if(follower is not{IsFinished:false})return route;
        var from=start;
        for(int i=follower.Index;i<follower.Path.Waypoints.Count;i++)
        {
            var to=follower.Path.Waypoints[i].Position;float segment=0;
            foreach(var hazard in hazards)
            {var t=StructureDanger.Score(from,to,hazard,Profile);segment+=t.GuardianPath+t.StompPath+t.MeleePath+t.RangedPath;}
            route=MathF.Max(route,segment);from=to;
        }
        return route;
    }
    [Fact] public void RouteScoresAreBitExactAcrossPathsHazardsIndicesAndGoals()
    {
        var random=new Random(2802);var publisher=new LegacyMovementRouteReporter();var facade=new LegacyPerceptionFacade();
        for(int sample=0;sample<300;sample++)
        {
            Vector3 Point()=>new(random.Next(-4000,4000),random.Next(-4000,4000),random.Next(-500,1500));
            var path=Follower(Enumerable.Range(0,2+sample%20).Select(_=>Point()).ToArray());
            path.Index=sample%path.Path.Waypoints.Count;
            var hazards=Enumerable.Range(0,sample%8).Select(i=>new StructureHazard((uint)i,Point(),i%2==0,i%3==0,i%4==0)).ToArray();
            var start=Point();var goal=Point();var report=publisher.Capture(9,3,sample,path,goal);
            var expected=OldRoute(path,start,hazards);var actual=facade.AssessRoute(report,new(9),new(3),new(sample),start,hazards,Profile);
            EqualBits(expected,actual);
            foreach(var distance in new[]{0f,100f,100.01f})
            {
                var end=goal+new Vector3(distance,0,0);
                var old=path is{IsFinished:false}&&Vector3.Distance(end,goal)<=Profile.RouteMatchDistance?expected:0;
                EqualBits(old,facade.ContributionAt(end,Profile.RouteMatchDistance,actual));
            }
        }
    }
    [Fact] public void MissingAndFinishedRoutesHaveNoAdditionalLegacyTerm()
    {
        var publisher=new LegacyMovementRouteReporter();var facade=new LegacyPerceptionFacade();
        foreach(var path in new NavPathFollower?[]{null,Follower(),Follower(Vector3.Zero),new(new([]),0)})
        {
            var report=publisher.Capture(9,3,1,path,Vector3.Zero);
            EqualBits(OldRoute(path,default,[]),facade.AssessRoute(report,new(9),new(3),new(1),default,[],Profile));
            EqualBits(0,facade.ContributionAt(default,100,123));
        }
    }
    [Fact] public void ReportOwnsCoordinatesAndReusesOnlyUnchangedPathSuffix()
    {
        var source=new[]{new NavWaypoint(default),new NavWaypoint(new(1,2,3)),new NavWaypoint(new(4,5,6))};
        var path=new NavPathFollower(new(source));var publisher=new LegacyMovementRouteReporter();
        var first=publisher.Capture(9,3,1,path,new(7,8,9));
        var repeat=publisher.Capture(9,3,2,path,new(9,8,7));
        Assert.Same(first.RemainingWaypoints,repeat.RemainingWaypoints);
        Assert.Equal(new WorldPoint(9,8,7),repeat.RequestedGoal);Assert.Equal(new EngineTick(2),repeat.Captured);
        source[1]=new(new(99,99,99));Assert.Equal(new WorldPoint(1,2,3),first.RemainingWaypoints[0]);
        path.Index=2;var advanced=publisher.Capture(9,3,3,path,default);
        Assert.NotSame(first.RemainingWaypoints,advanced.RemainingWaypoints);Assert.Single(advanced.RemainingWaypoints.AsSpan().ToArray());
        var replacement=publisher.Capture(9,3,4,Follower(default,new(100,100,100)),default);
        Assert.NotSame(advanced.RemainingWaypoints,replacement.RemainingWaypoints);
        Assert.Equal(new WorldPoint(100,100,100),replacement.RemainingWaypoints[0]);
    }
    [Fact] public void ReportsDoNotAliasAnotherActorLifeOrTick()
    {
        var facade=new LegacyPerceptionFacade();var publisher=new LegacyMovementRouteReporter();
        var path=Follower(new(-1000,0,0),new(1000,0,0));
        var report=publisher.Capture(9,3,10,path,default);
        StructureHazard[] hazards=[new(5,default,false,false,false)];
        Assert.True(facade.AssessRoute(report,new(9),new(3),new(10),new(-1000,0,0),hazards,Profile)>0);
        foreach(var key in new[]{(10ul,3u,10L),(9ul,4u,10L),(9ul,3u,11L)})
            EqualBits(0,facade.AssessRoute(report,new(key.Item1),new(key.Item2),new(key.Item3),default,hazards,Profile));
    }
    [Fact] public void RoutePublicationNeverAdvancesTheFollowerOrChangesItsGoal()
    {
        var path=Follower(default,new(100,200,300),new(1000,1000,1000));
        var report=new LegacyMovementRouteReporter().Capture(9,3,1,path,new(500,600,700));
        Assert.Equal(1,path.Index);Assert.Equal(2,report.RemainingWaypoints.Count);
        Assert.Equal(new WorldPoint(500,600,700),report.RequestedGoal);
    }
    [Fact] public void LongRouteIsNotTruncatedToTheStackBufferSize()
    {
        var path=Follower(Enumerable.Range(0,256).Select(i=>new Vector3(i,0,0)).ToArray());
        var report=new LegacyMovementRouteReporter().Capture(9,3,1,path,default);
        Assert.Equal(255,report.RemainingWaypoints.Count);Assert.Equal(new WorldPoint(255,0,0),report.RemainingWaypoints[254]);
    }
    [Fact] public void FinishedReportDropsOldWaypointsAndCanRestartSamePath()
    {
        var path=Follower(default,new(100,0,0));var publisher=new LegacyMovementRouteReporter();
        var first=publisher.Capture(9,3,1,path,default);path.Index=2;
        var done=publisher.Capture(9,3,2,path,default);Assert.False(done.HasRemainingRoute);Assert.Equal(0,done.RemainingWaypoints.Count);
        path.Index=1;var next=publisher.Capture(9,3,3,path,default);Assert.NotSame(first.RemainingWaypoints,next.RemainingWaypoints);
    }

    [Fact] public void CurrentReportIsAssessedDirectlyAfterAPreviousPlan()
    {
        var facade=new LegacyPerceptionFacade();var publisher=new LegacyMovementRouteReporter();
        var path=Follower(new(-1000,0,0),new(1000,0,0));
        StructureHazard[] hazards=[new(5,default,false,false,false)];
        var previous=publisher.Capture(9,3,10,null,default);
        EqualBits(0,facade.AssessRoute(previous,new(9),new(3),new(10),default,hazards,Profile));
        var current=publisher.Capture(9,3,23,path,default);
        var expected=OldRoute(path,new(-1000,0,0),hazards);
        Assert.True(expected>0);
        EqualBits(expected,facade.AssessRoute(current,new(9),new(3),new(23),new(-1000,0,0),hazards,Profile));
        EqualBits(expected,facade.ContributionAt(default,Profile.RouteMatchDistance,expected));
    }
    [Fact] public void InPlaceWaypointMutationRefreshesOwnedSuffixEvenWithoutIndexChange()
    {
        var source=new[]{new NavWaypoint(new(-1000,0,0)),new NavWaypoint(new(1000,0,0))};
        var path=new NavPathFollower(new(source));var publisher=new LegacyMovementRouteReporter();var facade=new LegacyPerceptionFacade();
        var before=publisher.Capture(9,3,10,path,default);
        source[1]=new(new(-900,2000,0));
        var after=publisher.Capture(9,3,23,path,default);
        Assert.NotSame(before.RemainingWaypoints,after.RemainingWaypoints);
        Assert.Equal(new WorldPoint(1000,0,0),before.RemainingWaypoints[0]);
        Assert.Equal(new WorldPoint(-900,2000,0),after.RemainingWaypoints[0]);
        StructureHazard[] hazards=[new(5,default,false,false,false)];
        EqualBits(OldRoute(path,new(-1000,0,0),hazards),facade.AssessRoute(after,new(9),new(3),new(23),new(-1000,0,0),hazards,Profile));
        var unchanged=publisher.Capture(9,3,24,path,default);Assert.Same(after.RemainingWaypoints,unchanged.RemainingWaypoints);
        // Negative zero can affect exact arithmetic; compare raw coordinate bits.
        source[1]=new(new(-900,2000,BitConverter.Int32BitsToSingle(unchecked((int)0x80000000))));
        Assert.NotSame(unchanged.RemainingWaypoints,publisher.Capture(9,3,25,path,default).RemainingWaypoints);
    }
    private static ObservedEntity Seen(uint handle=7,string kind="Trooper",bool? alive=true,PolicyField fields=PolicyFields.Seen,int? health=30)
        =>new(handle,3,new(100,0,0),kind,Alive:alive,Fields:fields){VisibleHealth=health};
    // Pinned old RefreshNativeTarget after its once-per-tick guard/reset. Uses
    // actual model/PolicyFields/range code, with only native binding calls doubled.
    private static void OldFocus(LeashScene scene,ActivityKind activity,uint focus,int tick,
        in NativeFocusContext context,ref uint chosen)
    {
        scene.Tick=tick;scene.SetTargets([]);
        if(activity==ActivityKind.RetreatHeal||focus==0||CBaseEntity.FromHandle(focus) is not{IsValid:true} target)return;
        context.Candidates[0]=target;
        var frame=PolicyPerception.Capture(context.Pawn,context.Candidates,"native-aim-utility-target",requireSelfShot:true);
        var seen=frame.AdmittedEntities.FirstOrDefault(e=>e.Handle==focus&&e.Alive==true);
        if(seen==null)return;
        chosen=seen.Handle;
        var cls=seen.Kind=="Structure"?LeashTargetClass.Tower:seen.Kind=="Trooper"?LeashTargetClass.Minion:LeashTargetClass.Hero;
        Span<LeashTarget> targets=stackalloc LeashTarget[1];
        targets[0]=new(seen.Handle,cls,PositionEstimate.From(seen.Position,SourceId.Admission),
            PolicyFields.VisibleHealthIfAdmitted(seen) is{} hp?Estimate.From(hp,SourceId.OwnNative):default,
            tick,LegacyPrimaryRange(context.Pawn.EyePosition,seen.Position,context.Range),default,true);
        scene.SetTargets(targets);
    }
    // Frozen 76b03da predicate: never replace this oracle with the new service.
    private static bool LegacyPrimaryRange(Vector3 eye,Vector3 point,float range)=>PositionEstimate.Finite(eye)&&PositionEstimate.Finite(point)&&
        float.IsFinite(range)&&range>=0&&Vector3.DistanceSquared(eye,point)<=range*range;

    [Fact] public void CurrentFocusReaderPreservesPinnedPrimaryRangeAcrossGeometryBoundaries()
    {
        float[] values=[-1,0,1,100,1000,2500,float.NaN,float.NegativeInfinity,float.PositiveInfinity,float.MaxValue,-float.MaxValue];
        int compared=0;
        foreach(float eye in values)foreach(float target in values)foreach(float range in values)
        {
            var point=new Vector3(target,0,0);var eyes=new Vector3(eye,0,0);
            PolicyPerception.Reset(Seen() with{Position=point});CBaseEntity.Entities[7]=new();
            var pawn=new CCitadelPlayerPawn{Eye=eyes};var context=new NativeFocusContext(pawn,new CBaseEntity[1],range,123);
            var scene=new LeashScene();uint chosen=0;
            NewFocus(scene,ActivityKind.LanePresence,7,123,in context,ref chosen);
            Assert.Equal(LegacyPrimaryRange(eyes,point,range),scene.Targets[0].InPrimaryRange);
            Assert.Equal(7u,chosen);Assert.Equal(1,pawn.EyeReads);Assert.Single(PolicyPerception.Calls);compared++;
        }
        Assert.Equal(1331,compared);
    }

    private static void NewFocus(LeashScene scene,ActivityKind activity,uint focus,int tick,
        in NativeFocusContext context,ref uint chosen)
        =>new LegacyPerceptionFacade().RefreshFocus(scene,activity,focus,tick,in context,LegacyNativeFocusReader.Instance,ref chosen);
    [Theory]
    [InlineData("Trooper",30,true,100f,true)]
    [InlineData("Structure",0,true,99f,false)]
    [InlineData("EnemyHero",40,false,100f,true)]
    [InlineData("EnemyHero",-1,true,100f,true)]
    [InlineData("Other",40,true,float.NaN,false)]
    public void FocusMatchesPinnedMappingAndNativeReadSequence(string kind,int health,bool visibleResources,float range,bool inRange)
    {
        var admitted=Seen(kind:kind,health:health<0?null:health,fields:visibleResources?PolicyField.VisibleResources:PolicyField.None);
        var results=new List<(uint,LeashTarget[],string,int,int)>();
        for(int variant=0;variant<2;variant++)
        {
            PolicyPerception.Reset(admitted);var entity=new CBaseEntity();CBaseEntity.Entities[7]=entity;
            var pawn=new CCitadelPlayerPawn();var candidates=new CBaseEntity[1];var context=new NativeFocusContext(pawn,candidates,range,12);
            var scene=new LeashScene();uint chosen=0;
            if(variant==0)OldFocus(scene,ActivityKind.LanePresence,7,12,in context,ref chosen);
            else NewFocus(scene,ActivityKind.LanePresence,7,12,in context,ref chosen);
            Assert.Same(entity,candidates[0]);Assert.Same(pawn,PolicyPerception.Observer);Assert.Equal(12,scene.Tick);
            Assert.Same(candidates,PolicyPerception.Candidates);
            results.Add((chosen,scene.Targets.ToArray(),string.Join(",",PolicyPerception.Calls),CBaseEntity.Lookups,pawn.EyeReads));
        }
        Assert.Equal(results[0].Item1,results[1].Item1);Assert.Equal(results[0].Item2,results[1].Item2);
        Assert.Equal(results[0].Item3,results[1].Item3);Assert.Equal(results[0].Item4,results[1].Item4);Assert.Equal(results[0].Item5,results[1].Item5);
        Assert.Equal("native-aim-utility-target:True",results[1].Item3);Assert.Equal(1,results[1].Item4);Assert.Equal(1,results[1].Item5);
        Assert.Equal(inRange,results[1].Item2[0].InPrimaryRange);
        Assert.Equal(visibleResources&&health>=0,results[1].Item2[0].Health.HasValue);
    }
    [Theory]
    [InlineData(true,7u,true,0)]
    [InlineData(false,0u,true,0)]
    [InlineData(false,7u,false,1)]
    public void SuppressedOrInvalidFocusClearsTargetsWithoutCapture(bool retreat,uint focus,bool valid,int lookups)
    {
        PolicyPerception.Reset(Seen());CBaseEntity.Entities[7]=new(){IsValid=valid};
        var context=new NativeFocusContext(new(),new CBaseEntity[1],100,14);var scene=new LeashScene();
        scene.SetTargets([new(99,LeashTargetClass.Hero,default,default,13,false,default,true)]);uint chosen=0;
        NewFocus(scene,retreat?ActivityKind.RetreatHeal:ActivityKind.LanePresence,focus,14,in context,ref chosen);
        Assert.Empty(scene.Targets.ToArray());Assert.Equal(14,scene.Tick);Assert.Equal(0u,chosen);
        Assert.Empty(PolicyPerception.Calls);Assert.Equal(lookups,CBaseEntity.Lookups);
    }
    [Theory]
    [InlineData(8u,true)]
    [InlineData(7u,false)]
    [InlineData(7u,null)]
    public void UnadmittedDifferentGenerationOrDeadFocusCannotReusePreviousTarget(uint handle,bool? alive)
    {
        PolicyPerception.Reset(Seen(handle:handle,alive:alive));CBaseEntity.Entities[7]=new();
        var context=new NativeFocusContext(new(),new CBaseEntity[1],100,14);var scene=new LeashScene();uint chosen=0;
        scene.SetTargets([new(7,LeashTargetClass.Hero,default,default,13,true,default,true)]);
        NewFocus(scene,ActivityKind.LanePresence,7,14,in context,ref chosen);
        Assert.Empty(scene.Targets.ToArray());Assert.Equal(0u,chosen);Assert.Single(PolicyPerception.Calls);Assert.Equal(0,context.Pawn.EyeReads);
    }
    [Fact] public void NativeGetterFailurePreservesOldPartialSideEffectOrder()
    {
        foreach(bool throwingCapture in new[]{false,true})
        {
            var results=new List<(uint,int,int,int)>();
            for(int variant=0;variant<2;variant++)
            {
                PolicyPerception.Reset(Seen());PolicyPerception.Throw=throwingCapture;CBaseEntity.Entities[7]=new();
                var context=new NativeFocusContext(new(){ThrowOnEye=true},new CBaseEntity[1],100,14);
                var scene=new LeashScene();scene.SetTargets([new(99,LeashTargetClass.Hero,default,default,13,true,default,true)]);uint chosen=0;
                Assert.Throws<InvalidOperationException>(()=>{if(variant==0)OldFocus(scene,ActivityKind.LanePresence,7,14,in context,ref chosen);else NewFocus(scene,ActivityKind.LanePresence,7,14,in context,ref chosen);});
                results.Add((chosen,scene.Targets.Length,scene.Tick,context.Pawn.EyeReads));
            }
            Assert.Equal(results[0],results[1]);Assert.Equal(throwingCapture?0u:7u,results[1].Item1);Assert.Equal(0,results[1].Item2);
        }
    }
    [Fact] public void ConsecutiveObserversDoNotShareAdmissionOrTargets()
    {
        var facade=new LegacyPerceptionFacade();var scene=new LeashScene();uint chosen=0;
        PolicyPerception.Reset(Seen());CBaseEntity.Entities[7]=new();
        var first=new NativeFocusContext(new(),new CBaseEntity[1],100,14);
        facade.RefreshFocus(scene,ActivityKind.LanePresence,7,14,in first,LegacyNativeFocusReader.Instance,ref chosen);
        Assert.Equal(7u,chosen);Assert.Single(scene.Targets.ToArray());
        PolicyPerception.Reset();CBaseEntity.Entities[7]=new();chosen=0;
        var second=new NativeFocusContext(new(),new CBaseEntity[1],100,14);
        facade.RefreshFocus(scene,ActivityKind.LanePresence,7,14,in second,LegacyNativeFocusReader.Instance,ref chosen);
        Assert.Same(second.Pawn,PolicyPerception.Observer);Assert.Equal(0u,chosen);Assert.Empty(scene.Targets.ToArray());
    }
    [Fact] public void FormerLeakSitesHaveNoPrivateRouteOrFocusCaptureAccess()
    {
        var root=Path.Combine(AppContext.BaseDirectory,"Boundaries");
        var structures=File.ReadAllText(Path.Combine(root,"Structures.cs"));
        Assert.DoesNotContain(".Follower",structures);Assert.DoesNotContain(".PathGoal",structures);
        var aim=File.ReadAllText(Path.Combine(root,"NativeAim.cs"));
        Assert.DoesNotContain("PolicyPerception.Capture",aim);Assert.DoesNotContain(".Scene.SetTargets",aim);
        Assert.Contains("if(a.NativeAdmissionTick==tick)return;a.NativeAdmissionTick=tick;a.NativeChosen=0;",aim);
        Assert.Contains("a.Perception.RefreshFocus",aim);
        var host=File.ReadAllText(Path.Combine(root,"Controller.cs"));
        Assert.Contains("RefreshStructureHazards(a,frame,pawn);",host);
        Assert.DoesNotContain("PublishMovementRoute",host);
        Assert.Contains("a.Perception.AssessCandidateChord(",structures);
        Assert.DoesNotContain("CommonRouteDanger",structures);
        Assert.DoesNotContain("a.Perception.ContributionAt(",structures);
    }

}
