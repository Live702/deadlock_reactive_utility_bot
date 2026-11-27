using System.Reflection;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using System.Numerics;
using System.Text.Json;
using MetaBot.Model;
using MetaBot.Model.BoundaryRaw;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;

if(args.Length==1&&args[0]=="--off")
{Environment.SetEnvironmentVariable("N5_BOUNDARY_CAPTURE","0");Console.WriteLine(JsonSerializer.Serialize(LeashingNativeController.RunOfflineOffFixture()));return;}
Environment.SetEnvironmentVariable("N5_BOUNDARY_CAPTURE","1");
Environment.SetEnvironmentVariable("N5_LEASH_NATIVE_AIM","1");
string dir=args.Length==1?System.IO.Path.GetFullPath(args[0]):System.IO.Path.Combine(System.IO.Path.GetTempPath(),"n8-lr-host-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);
var report=LeashingNativeController.RunOfflineRecorderFixture(dir);File.WriteAllText(System.IO.Path.Combine(dir,"allocation-proof.json"),JsonSerializer.Serialize(report));Console.WriteLine(JsonSerializer.Serialize(report));

internal static partial class LeashingNativeController
{
    internal static object RunOfflineRecorderFixture(string directory)
    {
        var assembly=Assembly.GetExecutingAssembly();
        var laneCatalog=(Dictionary<int,LaneGeometry>)typeof(LaneGeometryCatalog).GetField("Lanes",BindingFlags.Static|BindingFlags.NonPublic)!.GetValue(null)!;
        laneCatalog[1]=new LaneGeometry(1,2,[Vector3.Zero,new(1000,0,0)],"constructed offline capture geometry; not live map evidence");
        var recorder=new LightRecorder(directory+"/capture.jsonl",UtilityBoundaryScope.Parse("2:1"),assembly,startWorker:false,capacity:64,bytes:1024*1024);
        Task.Run(()=>recorder.InitializeOnWorker()).GetAwaiter().GetResult();BoundaryRecorder=recorder;
        var originals=new Dictionary<long,string>();var legacyHashes=new Dictionary<long,(string Pre,string Planned)>();bool legacyEnabled=true;
        using var fullLogical=new StreamWriter(directory+"/logical-full.jsonl");int producerThread=Environment.CurrentManagedThreadId;
        recorder.FullObserverOnWorker=(sequence,logical)=>
        {if(Environment.CurrentManagedThreadId==producerThread)throw new InvalidDataException("serialization on producer fixture thread");originals.Add(sequence,Bot.Replay.LightRecorder.LrCanonical.Hash(logical));
            fullLogical.WriteLine(logical.GetRawText());
            var inputs=logical.GetProperty("inputs");string phase=logical.GetProperty("phase").GetString()!;int rank=phase=="Plan.End"?0:phase=="Apply.End"?1:2;int tick=logical.GetProperty("tick").GetInt32();
            var planned=inputs.GetProperty("plannedState").GetProperty("fields");
            if(planned.GetProperty("Proposals")[0].GetProperty("X").GetSingle()!=tick*3+rank)throw new InvalidDataException("stale planned-state source");
            var state=inputs.GetProperty("preState").GetProperty("fields");
            if(state.GetProperty("NativeChosen").GetUInt32()!=(tick%3==0?0u:50u)||state.GetProperty("Focus").GetUInt32()!=0)throw new InvalidDataException("native-free/chosen state lost");
            if(rank<2&&inputs.GetProperty("navSnaps").GetArrayLength()!=9)throw new InvalidDataException("ninth nav snap lost");
            if(legacyHashes.TryGetValue(sequence,out var expected)&&(expected.Pre!=Bot.Replay.LightRecorder.LrCanonical.Hash(inputs.GetProperty("preState"))||expected.Planned!=Bot.Replay.LightRecorder.LrCanonical.Hash(inputs.GetProperty("plannedState"))))throw new InvalidDataException("legacy/raw host field mismatch");};
        void Consume()=>Task.Run(()=>recorder.PumpOnWorker(seal:false)).GetAwaiter().GetResult();
        using var input=assembly.GetManifestResourceStream("MetaBot.Persona.leash-cautious")!;
        var actor=new Actor(JsonDocument.Parse(input),21,directory+"/actor-faults.jsonl"){Team=2,Lane=1};recorder.Bind(21,"leash-cautious");
        var self=new ObservedEntity(21,2,new(1,2,3),"Self",Alive:true,Lane:1,Fields:PolicyFields.Seen,EvidenceAt:0);
        var facts=new[]{new ObservedEntity(50,3,new(100,2,3),"Trooper",Alive:true,Lane:1,Fields:PolicyFields.Seen,EvidenceAt:0)};
        var frames=Enumerable.Range(0,1100).Select(t=>new PolicyFrame(t/60f,self,facts,"offline host")).ToArray();var frame=frames[0];
        var command=new CCitadelUserCmdPB{Base=new CBaseUserCmdPB{Viewangles=new CMsgQAngle(),ButtonsPb=new CInButtonStatePB()}};
        actor.Scene.Alive=true;actor.Scene.Actor=21;actor.CommittedGoal=PositionEstimate.From(Vector3.One,SourceId.PublicMap);
        actor.Belief.Capture(frame,0,default);
        var navPath=(NavPath)typeof(NavPath).GetConstructors(BindingFlags.Instance|BindingFlags.NonPublic).Single().Invoke(new object[]{new[]{new NavWaypoint(Vector3.Zero,NavTraverse.Ground),new NavWaypoint(new Vector3(1000,0,0),NavTraverse.Jump)}});
        actor.Follower=new NavPathFollower(navPath);actor.PathGoal=navPath.End;
#pragma warning disable CS0618
        var route=actor.RouteReports.Capture(actor.Handle,actor.Life,0,actor.Follower,actor.PathGoal);
        _=actor.Perception.AssessRoute(route,new(actor.Handle),new(actor.Life),new(0),Vector3.Zero,[],actor.DangerProfile);
#pragma warning restore CS0618

        var net=new PositionNetTerms[9];var hold=new HoldPositionTerms[9];
        void BeginCommon(UtilityBoundaryCapture.Session s)
        {
            s.BeginWeaponBinding(false);UtilityBoundaryCapture.Tap("own-primary-valid",false);CaptureOwnBoundary(actor);
            for(int i=0;i<9;i++){UtilityBoundaryCapture.TapNavQuery(40,0,new(i,0,0));UtilityBoundaryCapture.Tap("nav-snap",(Vector3?)new(i,1,0));}
        }
        void Source(int tick,int rank)
        {actor.Proposals[0]=new(tick*3+rank,-0f,rank);actor.NativeChosen=tick%3==0?0u:50u;actor.Focus=0;actor.NativeAdmissionTick=tick;
         actor.SeenStompUntil[77]=tick+rank+.5f;actor.LastStructureDamage=BitConverter.UInt32BitsToSingle(tick%7==0?0x7fc01234u:0x80000000u);}
        void Legacy(UtilityBoundaryCapture.Session session)
        {
            if(!legacyEnabled||!session.IsRecording)return;
            var inputs=LegacyInputsForFixture(actor);
            legacyHashes[session.CaptureSequence]=(Bot.Replay.LightRecorder.LrCanonical.Hash(inputs.GetProperty("preState")),Bot.Replay.LightRecorder.LrCanonical.Hash(inputs.GetProperty("plannedState")));
        }
        void Produce(int tick,bool omitCommand=false,bool repeatApply=false)
        {
            frame=frames[tick];actor.Scene.Tick=tick;Source(tick,0);
            var s=BeginBoundaryCaptureAt(actor,"Plan.End",tick,tick/60f,1/60f)!;
            Legacy(s);
            if(s.IsRecording)
            {
                BeginCommon(s);CaptureNavSnapPlanBoundary(actor.Proposals.Length,true,actor.CommittedGoal);
                for(int i=0;i<3;i++)CapturePositionInputs(actor,i,"plan",default,1,default,false,false,[],net,hold);
                CapturePlanUtilityBoundary();EndBoundaryCapture(actor,frame,s,default);
            }
            ClosePlanBoundary(actor,s);
            Source(tick,1);
            s=BeginBoundaryCaptureAt(actor,"Apply.End",tick,tick/60f,1/60f)!;
            Legacy(s);
            if(s.IsRecording){UtilityBoundaryCapture.ApplyHandle=21;CaptureApplyHandle(s);BeginCommon(s);UtilityBoundaryCapture.Tap("pawn.IsAlive",true);UtilityBoundaryCapture.Tap("pawn.IsAlive",true);CaptureRefreshStatus("Skipped","NotRunning");
                CaptureAdmission("native-aim-utility-target",frame);
                for(int i=0;i<3;i++)CapturePositionInputs(actor,i,"hot-stove",default,1,default,false,false,[],net,hold);
                CaptureRunnerBoundary(actor,"before");CaptureRunnerBoundary(actor,"after");}
            if(tick%17==0&&s.IsRecording)
            {
                Source(tick,2);var nested=BeginBoundaryCaptureAt(actor,"ApplyNativeInput.End",tick,tick/60f,1/60f)!;
                nested.Add("scalarCommandIntent",default(ScalarCommandIntent));UtilityBoundaryCapture.Tap("GlobalVars.TickCount",tick);CaptureCommandUtilityBoundary(false);
                CaptureCommandBoundary(command,"before");CaptureCommandBoundary(command,"after");CaptureRefreshStatus("Skipped","NotRunning");EndTickBoundary(actor,nested);Source(tick,1);
            }
            EndTickBoundary(actor,s);
            if(repeatApply)
            {
                s=BeginBoundaryCaptureAt(actor,"Apply.End",tick,tick/60f,1/60f)!;
                if(s.IsRecording){BeginCommon(s);CaptureRefreshStatus("Skipped","NotRunning");CaptureRunnerBoundary(actor,"before");CaptureRunnerBoundary(actor,"after");}EndTickBoundary(actor,s);
            }
            if(omitCommand)return;
            Source(tick,2);
            s=BeginBoundaryCaptureAt(actor,"ApplyNativeInput.End",tick,tick/60f,1/60f)!;
            Legacy(s);
            if(s.IsRecording)
            {
                s.Add("scalarCommandIntent",default(ScalarCommandIntent));
                UtilityBoundaryCapture.Tap("GlobalVars.TickCount",tick);CaptureCommandUtilityBoundary(false);
                CaptureCommandBoundary(command,"before");CaptureCommandBoundary(command,"after");CaptureRefreshStatus("Skipped","NotRunning");
            }
            EndTickBoundary(actor,s);
        }
        for(int i=0;i<16;i++)Produce(i);Consume();legacyEnabled=false;
        long allocated=0;int cycles=0;
        for(int batch=1;batch<=56;batch++)
        {
            if(batch is 20 or 40 or 56)actor.Life++;
            long before=GC.GetAllocatedBytesForCurrentThread();
            for(int i=0;i<16;i++)Produce(batch*16+i);
            allocated+=GC.GetAllocatedBytesForCurrentThread()-before;cycles+=16;if(batch==56)actor.Profile.Dispose();Consume();
        }
        if(allocated!=0)throw new InvalidDataException("host producer allocated "+allocated);
        bool drained=Task.Run(()=>recorder.Drain()).GetAwaiter().GetResult();
        if(!drained)throw new InvalidDataException(JsonSerializer.Serialize(recorder.ReceiptOnWorker()));
        using var manifest=JsonDocument.Parse(File.ReadAllText(directory+"/capture.jsonl.manifest.json"));
        int exact=0,summary=0;
        var importer=new Bot.Replay.LightRecorder.LrImporter(manifest.RootElement,System.IO.Path.Combine(AppContext.BaseDirectory,"lr-v1-codec-v1.contract.json"),row=>
        {
            if(row.Logical is{} logical)
            {long sequence=logical.GetProperty("captureSequence").GetInt64();if(originals[sequence]!=Bot.Replay.LightRecorder.LrCanonical.Hash(logical))throw new InvalidDataException("full/delta numeric or field mismatch");exact++;}
            else if(row.Kind=="summary")summary++;
            else throw new InvalidDataException(row.Reason);
        });
        foreach(string line in File.ReadLines(directory+"/capture.jsonl")){using var doc=JsonDocument.Parse(line);importer.Add(doc.RootElement);}
        var imported=JsonSerializer.SerializeToElement(importer.Finish());
        if(imported.GetProperty("Verdict").GetString()!="RECONSTRUCTED"||exact<640||exact!=originals.Count)throw new InvalidDataException(imported.GetRawText());
        fullLogical.Flush();
        // Finding A: two Apply deltas do NOT replace a missing command. The
        // independent producer ledger must fail before the next Plan is queued.
        recorder=new LightRecorder(directory+"/missing-command.jsonl",UtilityBoundaryScope.Parse("2:1"),assembly,startWorker:false,capacity:16,bytes:1024*1024);Task.Run(()=>recorder.InitializeOnWorker()).GetAwaiter().GetResult();BoundaryRecorder=recorder;recorder.Bind(21,"leash-cautious");
        actor.Life=100;Produce(1000,omitCommand:true,repeatApply:true);Produce(1001);
        var ledger=JsonSerializer.SerializeToElement(recorder.ReceiptOnWorker());
        if(ledger.GetProperty("producerLoss").GetInt64()!=1)throw new InvalidDataException("missing command did not invalidate preceding checkpoint");
        if(Task.Run(()=>recorder.Drain()).GetAwaiter().GetResult())throw new InvalidDataException("missing command certified complete");
        using var badManifest=JsonDocument.Parse(File.ReadAllText(directory+"/missing-command.jsonl.manifest.json"));
        if(badManifest.RootElement.GetProperty("complete").GetBoolean())throw new InvalidDataException("incomplete chain manifest certified");
        recorder=new LightRecorder(directory+"/real-worker.jsonl",UtilityBoundaryScope.Parse("2:1"),assembly);BoundaryRecorder=recorder;recorder.Bind(21,"leash-cautious");actor.Life=200;
        if(!File.Exists(directory+"/real-worker.jsonl.declaration.json"))throw new InvalidDataException("producer released before declaration");
        Produce(1002);if(!recorder.Drain()||!recorder.Drain())throw new InvalidDataException("actual worker/drain failed");
        BoundaryRecorder=null;
        return new{status="PASS",actualWorkerThreadPassed=true,directory,producerCycles=cycles,producerAllocatedBytes=allocated,legacyHostOraclePhases=legacyHashes.Count,missingCommandRejected=true,bitExactLogicalPhases=exact,uncoveredSummaries=summary,importer=imported,typedLayouts=TypedSnapshotCodec.Layouts.Count,
            scope="actual host capture writer and Plan/Apply/Command producer path; constructed managed inputs, native engine getters excluded; no runtime performance claim"};
    }
    internal static object RunOfflineOffFixture()
    {
        if(UtilityBoundaryCapture.Enabled)throw new InvalidDataException("OFF flag cached incorrectly");
        using var input=Assembly.GetExecutingAssembly().GetManifestResourceStream("MetaBot.Persona.leash-cautious")!;
        var actor=new Actor(JsonDocument.Parse(input),21,"unused-off-fixture");var identity=new object();IReadOnlyList<object> inventory=new[]{identity};
        WarmupBoundaryCapture();UtilityBoundaryCapture.ApplyHandle=123;
        void Cycle()
        {
            if(BeginBoundaryCaptureAt(actor,"Plan.End",1,0,0)!=null)throw new InvalidDataException("OFF opened recorder");
            if(UtilityBoundaryCapture.Tap("unused",-0f)!=-0f||UtilityBoundaryCapture.TapApplyHandle(21)!=21)throw new InvalidDataException("OFF scalar changed");
            if(!ReferenceEquals(UtilityBoundaryCapture.TapReference("unused",identity),identity)||!ReferenceEquals(UtilityBoundaryCapture.TapInventory(1,inventory),inventory)||!ReferenceEquals(UtilityBoundaryCapture.TapResolved("unused",21,identity),identity))throw new InvalidDataException("OFF reference changed");
            BindBoundaryProfile(actor,"leash-cautious");CaptureRefreshStatus("Captured");
        }
        for(int i=0;i<100;i++)Cycle();long before=GC.GetAllocatedBytesForCurrentThread();for(int i=0;i<10000;i++)Cycle();long allocated=GC.GetAllocatedBytesForCurrentThread()-before;
        if(allocated!=0||BoundaryRecorder!=null||UtilityBoundaryCapture.WorkerJsonInitializations!=0||UtilityBoundaryCapture.ApplyHandle!=123)throw new InvalidDataException("OFF was not neutral");
        actor.Profile.Dispose();return new{status="PASS",flag="OFF",producerCycles=10000,producerAllocatedBytes=allocated,workerJsonInitializations=0,recorderConstructed=false,nativeLoaded=false};
    }
    private static JsonElement LegacyInputsForFixture(Actor a)
    {
        var session=new UtilityBoundaryCapture.WorkerSession();
        session.Add("preState",new{
            a.Handle,a.Controller,a.Team,a.Lane,a.Life,a.Decision,a.Activity,a.Focus,a.LastFace,a.TargetAt,a.EnteredAt,
            a.CommittedGoal,a.CommittedLife,a.CommittedAt,a.SelfPoseKnown,a.WasAlive,a.NextPlan,
            a.Front,a.FrontObservedTick,a.FrontObservedTime,a.FrontAuditId,a.Wave,a.OwnGuardian,a.EnemyGuardian,a.Home,
            a.Range,a.Dps,a.Bullet,a.WeaponBound,a.WeaponRangeVerified,
            scene=a.Scene,parameters=a.Port.Parameters,preview=a.Preview,overBudget=a.Port.OverBudgetCost,
            previousCommand=a.Port.Command,previousTargetChoice=a.Port.TargetChoice,
            runner=a.Runner,runnerRunning=a.Runner.Running,runnerActivity=a.Activity,
            hold=a.HoldHistory,hot=a.HotStove,a.HotView,a.HotLife,a.HotPending,a.HotCancelNative,a.HotTriggerTick,a.HotResponseTick,
            a.SeenStompUntil,a.VisibleWalkerAt,a.LastStructureDamage,a.StructureRetreatBonus,a.StructureIncomingBonus,a.StructureWindupBonus,a.StructureRouteCost,
            a.Executor,a.DelegationUrgentRevision,a.DelegationThreatOverride,delegation=a.Delegation,
            a.NativeAdmissionTick,a.NativeChosen,a.NativeInputTick,a.NativeInputCalls,a.NativeWorldMove,a.NextContext,
            a.NativeOrder,a.NativeFacingOrder,a.PathGoal,a.RouteActivity,a.NavLife,a.BootstrapDone,a.BootstrapActive,a.BootstrapAttempts,a.NeedsJump,a.NextPath,
            nativeAim=LeashAiGuard.NativeAim,stopped=LeashAiGuard.Stopped,scheduler=Scheduler,perception=a.Perception,routeReports=a.RouteReports,routeReporterSharesFollowerPath=ReferenceEquals(typeof(MetaBot.Movement.Legacy.LegacyMovementRouteReporter).GetField("previousPath",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(a.RouteReports),a.Follower?.Path)});
        session.Add("plannedState",new{a.Admitted,a.Targets,a.Combatants,a.Positions,a.Proposals,a.PositionTrace,
            a.DangerTerms,a.CommitmentCosts,a.Options,a.ActivityTerms,a.ActivityApproximate,a.OptionTrace});
        var packet=session.Finish(a.Handle,a.Life,a.Decision,a.Scene.Tick,0);
        return JsonSerializer.SerializeToElement(packet.Payload,UtilityBoundaryCapture.JsonOptions).GetProperty("inputs");
    }

}
