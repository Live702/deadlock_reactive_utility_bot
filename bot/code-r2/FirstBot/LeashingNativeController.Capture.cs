using System.Numerics;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using MetaBot.Model;
using System.Reflection;
using System.Text.Json;
using System.Security.Cryptography;
using System.Runtime.CompilerServices;
using System.Text;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using System.Diagnostics.CodeAnalysis;

internal static partial class LeashingNativeController
{
    private static long BoundaryAttempted,BoundaryAccepted,BoundaryIncomplete;
    private static long BoundarySequence;
    private static bool BoundaryClosed;
    private static UtilityBoundaryScope BoundaryScope=UtilityBoundaryScope.Parse(null);
    private static UtilityBoundaryJournal? BoundaryJournal;
    private sealed class ScopeCounts(Actor actor,bool selected,int tick)
    {
        internal readonly uint Actor=actor.Handle,Life=actor.Life;internal readonly int Team=actor.Team,Lane=actor.Lane;
        internal readonly string Executor=actor.Executor.ToString(),Persona=actor.Profile.RootElement.GetProperty("name").GetString()??"UNKNOWN";
        internal readonly bool Selected=selected;internal readonly int FirstTick=tick;internal int LastTick=tick;
        internal readonly Dictionary<string,long> Phases=new(StringComparer.Ordinal);
        internal object Snapshot()=>new{actor=Actor,life=Life,team=Team,lane=Lane,seat=$"{(Team==2?"Amber":"Sapphire")}-L{Lane}",executor=Executor,persona=Persona,selected=Selected,firstTick=FirstTick,lastTick=LastTick,phases=new Dictionary<string,long>(Phases),
            fullInputs=Selected?"DECLARED_SCOPE":"EXCLUDED_SUMMARY_ONLY"};
    }
    private static readonly Dictionary<(uint Actor,uint Life),ScopeCounts> BoundaryScopeCounts=new();
    private static long BoundaryScopeOverflow;
    private static readonly Dictionary<string,long> BoundaryPhases=new(StringComparer.Ordinal);
    private static readonly Dictionary<string,long> BoundaryExpectedPhases=new(StringComparer.Ordinal);
    private static readonly Dictionary<(uint Actor,uint Life,string Phase),(int Tick,int Ordinal)> BoundaryOrdinals=new();
    private sealed record BoundaryEntry(long captureSequence,uint actor,uint life,string phase,int ordinal,int nativeTickCount,float curTime,float frameTime,ulong decisionBefore);
    private static readonly List<BoundaryEntry> BoundaryLedger=new(128);
    private static long BoundaryLedgerEntries,BoundaryLedgerAccepted,BoundaryLedgerLost;
    private sealed class BoundaryProfile(Actor actor)
    {
        internal readonly JsonElement Value=actor.Profile.RootElement.Clone();
        internal readonly string Hash=Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(actor.Profile.RootElement.GetRawText())));
        internal uint? EnqueuedLife;
        internal UtilityBoundaryCapture.FrozenValue? Planned;
    }
    private static readonly ConditionalWeakTable<Actor,BoundaryProfile> BoundaryProfiles=new();
    private static string BoundaryPath=>Environment.GetEnvironmentVariable("N5_UTILITY_BOUNDARY_FILE")
        ??(Environment.GetEnvironmentVariable("N5_LEASH_TRACE_FILE")??(TracePath.Length>0?TracePath:throw new InvalidOperationException("Boundary path configuration missing")))+".boundary.jsonl";
    private static bool EnqueueBoundary(string path,object value,string marker)=>BoundaryJournal?.TryEnqueue(path,value,marker)??false;
    private static void DiscloseBoundary(string marker,object? value)
    {try{Console.WriteLine(marker+" "+JsonSerializer.Serialize(value));}catch(Exception){}}
    internal static void WarmupBoundaryCapture()
    {
        if(!UtilityBoundaryCapture.Enabled)return;
        BoundaryAttempted=BoundaryAccepted=BoundaryIncomplete=BoundarySequence=0;BoundaryPhases.Clear();BoundaryExpectedPhases.Clear();BoundaryOrdinals.Clear();
        BoundaryClosed=false;
        BoundaryScope=UtilityBoundaryScope.Parse(Environment.GetEnvironmentVariable("N5_BOUNDARY_SEATS"));
        BoundaryScopeCounts.Clear();BoundaryScopeOverflow=0;
        if(!BoundaryScope.Valid){BoundaryClosed=true;DiscloseBoundary("N5_BOUNDARY_CONFIG_INVALID",BoundaryScope.Error);return;}
        BoundaryLedger.Clear();BoundaryLedgerEntries=BoundaryLedgerAccepted=BoundaryLedgerLost=0;
        try
        {
            using var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("MetaBot.Persona.leash-cautious")!;
            using var profile=JsonDocument.Parse(stream);
            var actor=new Actor(profile,1,"unused-capture-warmup");
            var session=BeginBoundaryCapture(actor,warmup:true)!;
            var facts=Enumerable.Range(2,128).Select(i=>new ObservedEntity((uint)i,2,new(i,0,0),"Trooper",Alive:true,Lane:1,Fields:PolicyFields.Seen,EvidenceAt:0)).ToArray();
            session.Add("policyFrame",new PolicyFrame(0,new(1,2,Vector3.Zero,"Self",Alive:true),facts,"capture warmup only"));
            actor.Belief.Capture(new(0,new(1,2,Vector3.Zero,"Self",Alive:true),facts,"warmup"),0,default);
            session.Add("belief",actor.Belief);session.Add("scene",actor.Scene);session.Add("targets",actor.Targets);session.Add("combatants",actor.Combatants);
            for(int i=0;i<3;i++)CapturePositionInputs(actor,i,"plan",default,1,default,false,false,[],new PositionNetTerms[9],new HoldPositionTerms[9]);
            session.Finish(1,1,0,0,0).FormatOnWorker(); // Pre-simulation metadata/JIT only; never queued as a real decision.
        }
        catch(Exception){ /* Actual records still disclose complete/missing; no policy fallback or state write. */ }
        finally{UtilityBoundaryCapture.Current=null;}
        try
        {
            BoundaryJournal=new(BoundaryPath+".worker.jsonl");BoundaryJournal.Start();
            EnqueueBoundary(BoundaryPath+".scope.jsonl",new{schema="utility-boundary-scope-v1",declaration=BoundaryScope.Declaration,seats=BoundaryScope.Seats,
                fullPhases=new[]{"Plan.End","Apply.End","ApplyNativeInput.End"},temporalSampling=false,
                outsideScope="per-actor/life/phase invocation summary only; no full input coverage claimed",
                certification="pointwise decisions for declared actors only; selected executor set must cover all observed owned executors",
                exclusions=new[]{"Plan timing","WorkScheduler","event re-dirtying/scheduling","rare-case coverage; use constructed scenarios"},
                transport="dedicated boundary-only bounded32-record queue and worker; no shared trace/evidence queue"},"N5_UTILITY_BOUNDARY_SCOPE");
        }
        catch(Exception error){BoundaryClosed=true;DiscloseBoundary("N5_BOUNDARY_START_FAILED",error.GetType().Name);}
    }
    internal static void FinishBoundaryCapture()
    {
        var journal=BoundaryJournal;if(!UtilityBoundaryCapture.Enabled||journal==null)return;
        BoundaryClosed=true;
        FlushBoundaryLedger();
        EnqueueBoundary(BoundaryPath+".summary.jsonl",new{
            schema="utility-boundary-summary-v1",final=true,attempted=BoundaryAttempted,accepted=BoundaryAccepted,
            producerIncomplete=BoundaryIncomplete,phases=new Dictionary<string,long>(BoundaryPhases),lastCaptureSequence=BoundarySequence,
            entered=BoundarySequence,expectedPhases=new Dictionary<string,long>(BoundaryExpectedPhases),
            ledgerEntries=BoundaryLedgerEntries,ledgerAccepted=BoundaryLedgerAccepted,ledgerLost=BoundaryLedgerLost,
            finalNativeTickCount=GlobalVars.TickCount,finalCurTime=GlobalVars.CurTime,captureClosed=true,
            declaredScope=BoundaryScope.Declaration,scopeActorSummaries=BoundaryScopeCounts.Values.Select(x=>x.Snapshot()).ToArray(),scopeSummaryOverflow=BoundaryScopeOverflow,
            scope="Plan.End, Apply.End and ApplyNativeInput.End; require actual row/profile counts, complete flags and existing worker drain/loss receipts"},"N5_UTILITY_BOUNDARY_SUMMARY");
        bool drained=journal.Drain();
        DiscloseBoundary("N5_BOUNDARY_DRAIN",new{complete=drained,summary=journal.Summary(),declaredScope=BoundaryScope.Declaration});
    }
    private static UtilityBoundaryCapture.Session? BeginBoundaryCapture(Actor a,bool warmup=false,string phase="Plan.End")
    {
        if(!UtilityBoundaryCapture.Enabled||BoundaryClosed)return null;
        int tick=warmup?0:GlobalVars.TickCount;float now=warmup?0:GlobalVars.CurTime,dt=warmup?0:GlobalVars.FrameTime;
        if(!warmup)
        {
            bool selected=BoundaryScope.Selects(a.Team,a.Lane);var actorKey=(a.Handle,a.Life);
            if(!BoundaryScopeCounts.TryGetValue(actorKey,out var counts))
            {
                if(BoundaryScopeCounts.Count<4096)BoundaryScopeCounts.Add(actorKey,counts=new(a,selected,tick));
                else BoundaryScopeOverflow++;
            }
            if(counts!=null){counts.LastTick=tick;counts.Phases[phase]=counts.Phases.GetValueOrDefault(phase)+1;}
            if(!selected)
            {
                var parent=UtilityBoundaryCapture.Current;UtilityBoundaryCapture.Current=null;
                return parent==null?null:new(phase){Parent=parent,IsRecording=false};
            }
        }
        long sequence=warmup?0:Interlocked.Increment(ref BoundarySequence);int ordinal=0;
        if(!warmup)
        {
            var key=(a.Handle,a.Life,phase);
            if(BoundaryOrdinals.TryGetValue(key,out var previous)&&previous.Tick==tick)ordinal=previous.Ordinal+1;
            BoundaryOrdinals[key]=(tick,ordinal);BoundaryExpectedPhases[phase]=BoundaryExpectedPhases.GetValueOrDefault(phase)+1;
            BoundaryLedger.Add(new(sequence,a.Handle,a.Life,phase,ordinal,tick,now,dt,a.Decision));BoundaryLedgerEntries++;
            if(BoundaryLedger.Count==128)FlushBoundaryLedger();
        }
        var session=new UtilityBoundaryCapture.Session(phase,sequence,ordinal){Parent=UtilityBoundaryCapture.Current};UtilityBoundaryCapture.Current=session;
        try
        {
        session.Add("clocks",new{nativeTickCount=tick,curTime=now,frameTime=dt});
        if(tick<0||!float.IsFinite(now)||!float.IsFinite(dt)||dt<0)session.Missing("invalid native clock");
        var profile=BoundaryProfiles.GetValue(a,static actor=>new(actor));
        if(!warmup&&profile.EnqueuedLife!=a.Life)
        {
            bool queued=EnqueueBoundary(BoundaryPath+".profiles.jsonl",new{
                schema="utility-boundary-profile-v1",actor=a.Handle,life=a.Life,profileId=profile.Hash,profileSHA256=profile.Hash,
                profileRawUtf8=profile.Value.GetRawText(),profile=profile.Value},"N5_UTILITY_BOUNDARY_PROFILE");
            if(queued)profile.EnqueuedLife=a.Life;
            else session.Missing("profile enqueue rejected; reference unavailable");
        }
        session.Add("profileRef",new{schema="utility-boundary-profile-v1",profileId=profile.Hash,sha256=profile.Hash,actor=a.Handle,life=a.Life});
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
            nativeAim=LeashAiGuard.NativeAim,stopped=LeashAiGuard.Stopped,scheduler=Scheduler});
        bool reuse=profile.Planned!=null;
        profile.Planned??=session.FreezeDetached(new{a.Admitted,a.Targets,a.Combatants,a.Positions,a.Proposals,a.PositionTrace,
            a.DangerTerms,a.CommitmentCosts,a.Options,a.ActivityTerms,a.ActivityApproximate,a.OptionTrace});
        if(profile.Planned is{} planned)session.AddFrozen("plannedState",planned,alreadyCounted:!reuse);
        // The original Plan is the only writer of admission/combat/score arrays.
        // ChoosePoint also mutates copied positions on the hot-stove Tick path.
        // A new snapshot is required before the next callback after either writer.
        if(phase=="Plan.End")profile.Planned=null;
        // These are managed SDK path values already owned by the executor. No native request.
        if(a.Follower is{} follower)
            session.Add("route",new{follower.Index,follower.IsFinished,follower.ArriveRadius,
                follower.Path.Length,follower.Path.End,waypoints=follower.Path.Waypoints.Select(w=>new{w.Position,Traverse=w.Traverse.ToString()}).ToArray()});
        else session.Add("route",null);
        if(LaneGeometryCatalog.Current.TryGetValue(a.Lane,out var geometry))session.Add("laneGeometry",geometry);
        else session.Missing("laneGeometry unavailable");
        }
        catch(Exception error){session.Missing("preState capture: "+error.GetType().Name);}
        return session;
    }
    private static void FlushBoundaryLedger()
    {
        if(BoundaryLedger.Count==0)return;
        var entries=BoundaryLedger.ToArray();BoundaryLedger.Clear();
        if(EnqueueBoundary(BoundaryPath+".ledger.jsonl",new{schema="utility-boundary-ledger-v1",entries},"N5_UTILITY_BOUNDARY_LEDGER"))BoundaryLedgerAccepted+=entries.Length;
        else BoundaryLedgerLost+=entries.Length;
    }
    private static void InvalidatePlannedBoundary(Actor a)
    {if(UtilityBoundaryCapture.Enabled&&BoundaryProfiles.TryGetValue(a,out var profile))profile.Planned=null;}
    private static void CaptureOwnBoundary(Actor a)
    {
        if(UtilityBoundaryCapture.Current is not{} session)return;
        session.EndWeaponBinding(a.WeaponBound);
        session.Add("ownPrepared",new{scene=a.Scene,a.SelfPoseKnown,a.CommittedGoal,a.CommittedLife,a.CommittedAt,
            a.Range,a.Dps,a.Bullet,a.WeaponBound,a.WeaponRangeVerified,a.HotLife,a.HotView,
            hot=a.HotStove,hold=a.HoldHistory,a.HotPending,a.HotCancelNative,a.HotTriggerTick,a.HotResponseTick});
    }
    private static T CapturePrimarySchema<T>(T schema)
    {
        UtilityBoundaryCapture.Current?.WeaponStep("PrimarySchema",schema is Schema.CCitadel_Ability_PrimaryWeapon);
        return schema;
    }
    private static bool CaptureInvalidTarget(string name,uint requestedHandle,CBaseEntity? value,[NotNullWhen(false)]out CBaseEntity? target)
    {
        target=UtilityBoundaryCapture.TapResolved(name,requestedHandle,value);
        return target==null||!UtilityBoundaryCapture.TapEntity("target.IsValid",target,target.IsValid);
    }
    private static bool CapturePawnRunning(CCitadelPlayerPawn? pawn)
    {
        if(pawn==null)return false;
        if(!UtilityBoundaryCapture.TapEntity("command-pawn.IsValid",pawn,pawn.IsValid))return false;
        return UtilityBoundaryCapture.TapEntity("command-pawn.IsAlive",pawn,pawn.IsAlive);
    }
    private static void CapturePositionInputs(Actor a,int purpose,string evaluation,PositionEstimate reference,float attractionWeight,
        PositionWeights weights,bool enabled,bool ongoing,PositionShot[] shots,ReadOnlySpan<PositionNetTerms> net,ReadOnlySpan<HoldPositionTerms> hold)
    {
        if(UtilityBoundaryCapture.Current is not{} session)return;
        session.Add("position:"+purpose+":"+evaluation,new{purpose,evaluation,reference,attractionWeight,weights,enabled,ongoing,
            self=a.Scene.Self,positions=a.Positions,proposals=a.Proposals,shots,net=net.ToArray(),hold=hold.ToArray(),
            a.DangerTerms,a.CommitmentCosts,a.CommittedGoal,a.StructureRouteCost,a.HotView,
            threatPrior=new UnknownContributionPrior(UncertainPolicy.Neutral,100,50,0),
            supportPrior=new UnknownContributionPrior(UncertainPolicy.Neutral,0,1,2),
            incumbent=ongoing&&a.Positions[8].Point.HasValue?(int?)8:null});
    }
    private static void EndBoundaryCapture(Actor a,PolicyFrame frame,UtilityBoundaryCapture.Session? session,SelectionResult selected)
    {
        if(session==null)return;
        if(!session.IsRecording){UtilityBoundaryCapture.Current=session.Parent;return;}
        try
        {
            session.Add("policyFrame",frame);
            session.Add("belief",a.Belief);
            session.Add("scene",a.Scene);
            session.Add("targets",a.Targets);
            session.Add("combatants",a.Combatants);
            session.Add("frontBundle",new{a.Front,a.FrontObservedTick,a.FrontObservedTime,a.FrontAuditId,a.Wave,a.OwnGuardian,a.EnemyGuardian,a.Home});
            session.Add("weapon",new{a.Range,a.Dps,a.Bullet,a.WeaponBound,a.WeaponRangeVerified,damage=a.Scene.WeaponDamage});
            session.Add("risk",new{a.StructureHazards,a.SeenStompUntil,a.VisibleWalkerAt,a.LastStructureDamage,
                a.StructureRetreatBonus,a.StructureIncomingBonus,a.StructureWindupBonus,a.StructureRouteCost,a.HotView,
                hotCheckpoint=a.HotStove,holdCheckpoint=a.HoldHistory});
            session.Add("output",new{selected,options=a.Options,optionTrace=a.OptionTrace,terms=a.ActivityTerms,approximate=a.ActivityApproximate,
                a.Activity,a.Focus,a.LastFace,a.TargetAt,a.EnteredAt,a.CommittedGoal,
                runner=a.Runner,parameters=a.Port.Parameters,command=a.Port.Command});
            session.Require("clocks","profileRef","preState","plannedState","ownPrepared","ownWeaponBind","utilityTapCount","route","laneGeometry","policyFrame","belief","scene","targets","combatants","frontBundle","weapon","risk","output",
                "position:0:plan","position:1:plan","position:2:plan");
            EmitBoundary(a,session,a.Scene.Tick,frame.Time);
        }
        catch(Exception error)
        {BoundaryIncomplete++;EnqueueBoundary(BoundaryPath+".faults.jsonl",new{actor=a.Handle,life=a.Life,decision=a.Decision,complete=false,error=error.GetType().Name},"N5_UTILITY_BOUNDARY_FAULT");}
        finally{UtilityBoundaryCapture.Current=session.Parent;}
    }
    private static void EmitBoundary(Actor a,UtilityBoundaryCapture.Session session,int tick,float time)
    {
        if(session.Emitted)return;session.Emitted=true;BoundaryAttempted++;
        BoundaryPhases[session.Phase]=BoundaryPhases.GetValueOrDefault(session.Phase)+1;
        if(!session.Complete)BoundaryIncomplete++;
        if(EnqueueBoundary(BoundaryPath,session.Finish(a.Handle,a.Life,a.Decision,tick,time),"N5_UTILITY_BOUNDARY"))BoundaryAccepted++;
    }
    private static void ClosePlanBoundary(Actor a,UtilityBoundaryCapture.Session? session)
    {
        if(session==null)return;
        if(!session.IsRecording){UtilityBoundaryCapture.Current=session.Parent;return;}
        try{if(!session.Emitted){session.Missing("Plan returned or failed before End");EmitBoundary(a,session,GlobalVars.TickCount,GlobalVars.CurTime);}}
        catch(Exception){BoundaryIncomplete++;}
        finally{UtilityBoundaryCapture.Current=session.Parent;}
    }
    private static void CaptureAdmission(string name,PolicyFrame frame)=>UtilityBoundaryCapture.Current?.Add("admission:"+name,frame);
    private static void CaptureRefreshStatus(string status,string? reason=null)=>UtilityBoundaryCapture.Current?.Add("nativeTargetRefresh",new{status,reason});
    private static void CaptureRouteAnswer(string name,NavPath? path)
    {
        if(UtilityBoundaryCapture.Current is not{TapsActive:true} session)return;
        if(path==null){session.Add(name,null);return;}
        if(path.Waypoints.Count>UtilityBoundaryCapture.Session.ElementLimit){session.Missing("path waypoint bound");return;}
        session.Add(name,new{path.Length,path.End,waypoints=path.Waypoints.Select(w=>new{w.Position,Traverse=w.Traverse.ToString()}).ToArray()});
    }
    private static void CaptureRunnerBoundary(Actor a,string phase)
    {
        if(UtilityBoundaryCapture.Current is not{} session)return;
        session.Add("runner:"+phase,new{scene=a.Scene,runner=a.Runner,runnerRunning=a.Runner.Running,
            parameters=a.Port.Parameters,command=a.Port.Command,a.Activity,a.Focus,a.LastFace,a.TargetAt,a.EnteredAt});
        if(phase=="after"){session.Add("utilityTapCount",session.TapCount);session.TapsClosed=true;}
    }
    private static void PauseSetEnemyBoundary(bool noChoice)
    {
        if(UtilityBoundaryCapture.Current is not{} session)return;
        if(noChoice)session.AddTap("chosen-resolve",new{requestedHandle=0u,resolverInvoked=false,resolved=false,status="NotInvoked.NoChoice",reference=(int?)null});
        session.Add("setNativeEnemyTapCount",session.TapCount);
        if(session.Phase=="ApplyNativeInput.End"){session.Add("utilityTapCount",session.TapCount);session.TapsClosed=true;}
        session.TapPause++;
    }
    private static void ResumeSetEnemyBoundary()
    {if(UtilityBoundaryCapture.Current is{} session&&session.TapPause>0)session.TapPause--;}
    private static void CapturePlanUtilityBoundary()
    {if(UtilityBoundaryCapture.Current is{} session){session.Add("utilityTapCount",session.TapCount);session.TapsClosed=true;}}
    private static void CaptureCommandUtilityBoundary(bool running)
    {
        if(UtilityBoundaryCapture.Current is not{} session)return;
        if(!session.Contains("utilityTapCount"))session.Add("utilityTapCount",session.TapCount);session.TapsClosed=true;
        session.Add("utilityPrefixRunning",running);
    }
    private static void CaptureCommandBoundary(CCitadelUserCmdPB command,string phase)
    {
        if(UtilityBoundaryCapture.Current is not{} session)return;
        var b=command.Base;var buttons=b?.ButtonsPb;var view=b?.Viewangles;
        session.Add("usercmd:"+phase,new{basePresent=b!=null,buttonsPresent=buttons!=null,viewPresent=view!=null,
            forward=b?.Forwardmove,left=b?.Leftmove,up=b?.Upmove,
            buttonstate1=buttons?.Buttonstate1,buttonstate2=buttons?.Buttonstate2,buttonstate3=buttons?.Buttonstate3,
            pitch=view?.X,yaw=view?.Y,roll=view?.Z});
    }
    private static void EndTickBoundary(Actor a,UtilityBoundaryCapture.Session? session)
    {
        if(session==null)return;
        if(!session.IsRecording){UtilityBoundaryCapture.Current=session.Parent;return;}
        try
        {
            session.Add("scene",a.Scene);
            if(!session.Contains("nativeTargetRefresh"))CaptureRefreshStatus("Skipped","NotRunning");
            if(session.Phase=="Apply.End"&&!session.Contains("runner:before"))session.Add("applySkipped",new{reason="actual Apply returned before Runner.Tick",a.WasAlive});
            if(!session.Contains("utilityTapCount"))session.Add("utilityTapCount",session.TapCount);
            session.Add("output",new{a.Activity,a.Focus,a.LastFace,a.TargetAt,a.EnteredAt,a.NativeAdmissionTick,a.NativeChosen,
                a.NativeInputTick,a.NativeInputCalls,a.NativeWorldMove,a.NativeOrder,a.NativeFacingOrder,
                a.CommittedGoal,a.CommittedLife,a.CommittedAt,a.PathGoal,a.RouteActivity,a.NavLife,
                a.BootstrapDone,a.BootstrapActive,a.BootstrapAttempts,a.NeedsJump,a.NextPath,
                a.HotView,a.HotPending,a.HotCancelNative,a.HotTriggerTick,a.HotResponseTick,
                runner=a.Runner,runnerRunning=a.Runner.Running,parameters=a.Port.Parameters,command=a.Port.Command,
                hot=a.HotStove,hold=a.HoldHistory,delegation=a.Delegation});
            session.Require("clocks","profileRef","preState","plannedState","route","laneGeometry","scene","output");
            if(session.Phase=="Apply.End")session.Require("ownPrepared","ownWeaponBind","nativeTargetRefresh");
            if(session.Phase=="ApplyNativeInput.End")session.Require("nativeTargetRefresh","usercmd:before","usercmd:after","scalarCommandIntent");
            EmitBoundary(a,session,GlobalVars.TickCount,GlobalVars.CurTime);
        }
        catch(Exception error){session.Missing("Tick capture: "+error.GetType().Name);if(!session.Emitted)EmitBoundary(a,session,GlobalVars.TickCount,GlobalVars.CurTime);}
        finally{UtilityBoundaryCapture.Current=session.Parent;}
    }
}
