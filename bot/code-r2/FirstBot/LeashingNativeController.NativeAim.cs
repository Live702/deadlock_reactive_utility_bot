using MetaBot.Perception.Legacy;
using System.Diagnostics;
using ActivityKind=MetaBot.Decision.Selection.ActivityKind;
using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Fixtures;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Selection;
using MetaBot.Decision.Trace;

internal static partial class LeashingNativeController
{
    private static void RefreshNativeTarget(Actor a,CCitadelPlayerPawn pawn,int tick)
    {
        if(a.NativeAdmissionTick==tick)return;a.NativeAdmissionTick=tick;a.NativeChosen=0;
        var context=new NativeFocusContext(pawn,a.NativeCandidate,a.Range,tick);
        a.Perception.RefreshFocus(a.Scene,a.Activity,a.Focus,tick,in context,LegacyNativeFocusReader.Instance,ref a.NativeChosen);
        if(TargetChoiceEnabled&&a.Scene.UtilityFocusEnabled&&!UtilityTargetDelivery.Choose(a.Scene,a.Activity).HasTarget)a.NativeChosen=0;
    }
    private static readonly ValveAimResearchAdapter NativeAdapter=new();
    private static readonly NativeTargetReceiptSampler TargetReceiptSampler=new();
    private static readonly NativeTargetReceiptSampler CommandReceiptSampler=new();
    // Perf S2 N5_SKIP_COMMAND_ENEMY_REASSERT (n4 22:32; n2 22:33, own flag). Within one tick the chosen target is fixed
    // (RefreshNativeTarget, the soul census and the expiries are per tick), so when the frame path already set a chosen
    // target this tick the per-command call only re-asserts the same target. Skipping it delays the re-assert by up to
    // 1 tick in the cases where the native brain changed its enemy in between (run 103: ~100 per run).
    internal static readonly bool SkipCommandEnemyReassertEnabled=Environment.GetEnvironmentVariable("N5_SKIP_COMMAND_ENEMY_REASSERT")=="1";
    private static long CommandEnemySkipped,CommandEnemyReasserted;private static int CommandEnemyReceiptTick=-1;
    private static void SetNativeEnemy(Actor a,CCitadelPlayerPawn pawn,int tick,string phase)
    {
        if(phase=="command")
        {
            if(SkipCommandEnemyReassertEnabled&&a.FrameEnemyTick==tick&&a.FrameEnemyLife==a.Life&&a.FrameEnemyChosen!=0){CommandEnemySkipped++;EmitCommandEnemyReceipt(tick);return;}
            CommandEnemyReasserted++;EmitCommandEnemyReceipt(tick);
        }
        ExpireUtilityTarget(a);ExpireHeroIntent(a);
        RefreshNativeTarget(a,pawn,tick);
        bool runeFacing=TryRuneFacingTarget(a,pawn,tick,out var runeTarget);
        ObserveSoulOrbsTick(); // N5_SOUL_ORBS census, independent of rune facing and HINT
        CBaseEntity? soulTarget=null;bool soulFacing=!runeFacing&&TrySoulOrbTarget(a,pawn,tick,out soulTarget); // N5_SOUL_HINT: orb window only
        var chosen=runeFacing?runeTarget:soulFacing?soulTarget:a.NativeChosen==0?null:CBaseEntity.FromHandle(a.NativeChosen);
        if(chosen==null)
        {
            a.NativeChosen=0;if(phase=="frame"){a.FrameEnemyTick=tick;a.FrameEnemyLife=a.Life;a.FrameEnemyChosen=0;}
            uint? enemy=pawn.BotBrain is{IsValid:true} brain?brain.Enemy?.EntityHandle:null;
            if(TargetReceiptSampler.ShouldEmit(a.Handle,phase,tick,new(a.Life,null,enemy,enemy,"no-choice -> native free"),false,out long freeCoalesced))
                EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_TARGET_RECEIPT",new{actor=a.Handle,life=a.Life,command=a.NativeInputCalls,tick,phase,status="no-choice -> native free",enemy,coalesced=freeCoalesced,policyInput=false,scope="USER-approved F17 research exception; unchanged target receipts sampled per64ticks; no SetEnemy correction"});
            return;
        }
        var receipt=NativeAdapter.TickTarget(pawn,chosen);
        if(phase=="frame"){a.FrameEnemyTick=tick;a.FrameEnemyLife=a.Life;a.FrameEnemyChosen=chosen.EntityHandle;}
        bool exceptional=receipt.DisagreesBefore==true||receipt.DisagreesAfter==true||receipt.EnemyChangedBetweenSamples==true;
        if(TargetReceiptSampler.ShouldEmit(a.Handle,phase,tick,new(a.Life,receipt.Chosen,receipt.EnemyBefore,receipt.EnemyAfter,receipt.Status),exceptional,out long coalesced))
            EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_TARGET_RECEIPT",new{actor=a.Handle,life=a.Life,command=a.NativeInputCalls,tick,phase,runeFacing,soulFacing,receipt,coalesced,scope="unchanged target receipts sampled per64ticks; changes/disagreements immediate; command receipts unchanged"});
        if(receipt.DisagreesBefore==true||receipt.DisagreesAfter==true)
        {
            Span<float> values=stackalloc float[3]{a.NativeChosen&65535,a.NativeChosen>>16,receipt.DisagreesAfter==true?1:0};
            var h=Header(a,TraceRowType.Parameter,120,0x80000000) with {Target=receipt.EnemyBefore??0,Valid=7};Trace?.Append(in h,values);
        }
    }
    private static void EmitCommandEnemyReceipt(int tick)
    {
        if(tick%640!=0||CommandEnemyReceiptTick==tick)return;CommandEnemyReceiptTick=tick;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_COMMAND_ENEMY_REASSERT",new{tick,flag=SkipCommandEnemyReassertEnabled,skipped=CommandEnemySkipped,reasserted=CommandEnemyReasserted,
            scope="cumulative per-command SetNativeEnemy calls skipped (frame path set a chosen target this tick, same life) against run; every 640 ticks"});
    }
    // Default OFF pending native arrival/jump and fidelity confirmation (n2 20.54.12).
    private static readonly bool OwnArrivalInhibitEnabled=Environment.GetEnvironmentVariable("N5_OWN_ARRIVAL_INHIBIT")=="1";
    private static bool ApplyNativeAim(Actor a,CCitadelPlayerPawn pawn,CCitadelUserCmdPB scratch)
    {
        PlanRuneMelee(a,pawn);PlanMidBossFire(a,pawn);PlanAbility(a,pawn);
        PlanLevelUp(a,pawn);
        bool hotOrderCancelled=false;
        bool utilityCancellation=a.AppliedUtilityUrgency!=a.UtilityGoals.UrgentRevision;
        if(utilityCancellation)
        {
            // OFF preserves L5's original pre-runner cancellation. With the seam
            // ON the Stop waits for current-frame authority and its shared owner.
            if(!StopSeamEnabled&&pawn.BotBrain is{IsValid:true}){StopNative(pawn);hotOrderCancelled=true;}
            a.NativeOrder.Clear();a.NativeFacingOrder.Clear();a.Follower=null;a.BootstrapActive=false;a.NeedsJump=false;a.NextPath=GlobalVars.CurTime;
            if(!StopSeamEnabled)a.AppliedUtilityUrgency=a.UtilityGoals.UrgentRevision;
        }
        if(a.HotCancelNative&&!StopSeamEnabled)
        {
            if(!hotOrderCancelled&&pawn.BotBrain is{IsValid:true}){StopNative(pawn);hotOrderCancelled=true;}
            a.NativeOrder.Clear();a.NativeFacingOrder.Clear();a.HotCancelNative=false;
            Emit(a,TraceRowType.Parameter,stackalloc float[1]{GlobalVars.TickCount-a.HotTriggerTick},1424);
        }
        ReactHotStoveFromCopiedPoints(a,pawn);
        SetNativeEnemy(a,pawn,GlobalVars.TickCount,"frame");a.Runner.Tick(Context(a),Channel.None);var intent=a.Port.Command;
        if(StopSeamEnabled||OwnNullLegDelegationEnabled)
        {
            if(a.OwnArrivalIntentLife!=a.Life)a.OwnArrivalLifeStartedTick=GlobalVars.TickCount;
            a.OwnArrivalIntentLife=a.Life;
        }
        if(OwnNullLegDelegationEnabled&&(intent.HoldOnly||!intent.MoveRequested||intent.Actor!=a.Handle||intent.Tick!=GlobalVars.TickCount
            ||intent.Epoch!=a.Port.Parameters.Epoch||LeashAiGuard.Stopped||PluginFrameCosts.WindowEnded))
            EndNullLegDelegation(a,"HoldArrivalOrStale");
        if(!utilityCancellation&&!a.HotCancelNative&&RunePlatformOwnsClimb(a))
        {
            ReleaseCommonStop(a,MetaBot.Movement.Legacy.StopIntervalRelease.Translation);
            // Current native climb physics owns locomotion. Do not re-path
            // it back down to the entry stand while ordinary ascent is delivered.
            ObserveNativeActions(a,pawn);ConfirmNativeKills();return true;
        }
        if(!utilityCancellation&&!a.HotCancelNative&&UrnOwnsLocomotion(a,pawn))
        {
            ReleaseCommonStop(a,MetaBot.Movement.Legacy.StopIntervalRelease.Translation);
            // FAB Urn: Valve's native idol schedule owns pickup, carry and cash-in while Urn is our activity.
            ObserveNativeActions(a,pawn);ConfirmNativeKills();return true;
        }
        if(ApplyHoldFrame(a,pawn,scratch,intent,hotOrderCancelled))
        {
            if(a.HoldDelivery.StopOwner.EntryReturned)
            {a.HotCancelNative=false;if(utilityCancellation)a.AppliedUtilityUrgency=a.UtilityGoals.UrgentRevision;}
            StampHoldArrivalObservation(a);ObserveNativeActions(a,pawn);ConfirmNativeKills();return true;
        }
        if(StopSeamEnabled&&(intent.Actor!=a.Handle||intent.Tick!=GlobalVars.TickCount
            ||intent.Epoch!=a.Port.Parameters.Epoch||LeashAiGuard.Stopped||PluginFrameCosts.WindowEnded))
        {
            ReleaseCommonStop(a,MetaBot.Movement.Legacy.StopIntervalRelease.Stale);
            a.OwnArrivalFreshness.Observe(a.Life,GlobalVars.CurTime,false);
            ObserveNativeActions(a,pawn);ConfirmNativeKills();return true;
        }
        if(StopSeamEnabled&&(a.HotCancelNative||utilityCancellation))
        {
            if(pawn.BotBrain is{IsValid:true})hotOrderCancelled=CancelNativeOrder(a,pawn);
            // A stale/missing-brain request remains pending. A shared interval
            // owns deferred cancellation until a genuine travel handoff.
            if(hotOrderCancelled||a.PendingIntervalCancellation)
            {
                a.NativeOrder.Clear();a.NativeFacingOrder.Clear();
                if(a.HotCancelNative)Emit(a,TraceRowType.Parameter,stackalloc float[1]{GlobalVars.TickCount-a.HotTriggerTick},1424);
                a.HotCancelNative=false;if(utilityCancellation)a.AppliedUtilityUrgency=a.UtilityGoals.UrgentRevision;
            }
        }
        if(TryZiplineTravel(a,pawn,intent,out var routedIntent))
        {
            // Native zipline task owns actual locomotion. No MoveTo/Stop, axes or view override during this interval.
            scratch.Base!.Forwardmove=0;scratch.Base.Leftmove=0;
            ObserveNativeActions(a,pawn);ConfirmNativeKills();return true;
        }
        intent=routedIntent;
        if(a.Executor==LeashMovementExecutor.Delegation)
        {
            EndNullLegDelegation(a,"ExecutorChanged");
            return ApplyDelegatedMovement(a,pawn,scratch,intent,hotOrderCancelled);
        }
        Vector3 destination=intent.Stand.HasValue?intent.Stand.Value:pawn.Position;Vector3 move=pawn.Position;
        long started=Stopwatch.GetTimestamp();var brain=pawn.BotBrain;
        Vector3 executionSelf=move;
        bool ownArrivalEnabled=OwnArrivalInhibitEnabled&&a.Executor==LeashMovementExecutor.Ours;
        bool ownExecutionFresh=!LeashAiGuard.Stopped&&!PluginFrameCosts.WindowEnded&&pawn.IsValid&&pawn.IsAlive&&intent.Actor==a.Handle&&intent.Tick==GlobalVars.TickCount&&a.OwnArrivalIntentLife==a.Life&&a.SelfPoseKnown
            &&PositionEstimate.Finite(executionSelf)&&(!intent.Stand.HasValue||PositionEstimate.Finite(destination));
        bool releaseOwnArrival=ownArrivalEnabled&&a.OwnArrivalFreshness.Observe(a.Life,GlobalVars.CurTime,ownExecutionFresh);
        bool inhibitOwnArrival=ownArrivalEnabled
            &&MetaBot.Movement.Legacy.OwnArrivalInhibit.MustStop(intent.Actor==a.Handle&&intent.Tick==GlobalVars.TickCount&&a.OwnArrivalIntentLife==a.Life,
                a.SelfPoseKnown,intent.Stand.HasValue,intent.MoveRequested,intent.HoldOnly,executionSelf,destination,
                MetaBot.Movement.Legacy.OwnArrivalInhibit.MechanicalRadius,Bot.Contracts.DistanceMetric.SpatialXYZ);
        if(intent.MoveRequested&&intent.Stand.HasValue&&!LeashAiGuard.Stopped&&!inhibitOwnArrival&&!releaseOwnArrival)
        {
            uint identity=a.Executor==LeashMovementExecutor.Valve?brain?.EntityHandle??0:a.Handle;
            destination=RouteValveGoal(a,pawn,destination);
            var reason=StableValveHandover(a,a.NativeOrder.Update(a.Life,identity,pawn.Position,destination,GlobalVars.CurTime,
                retryOutsideArrivalRadius:a.Executor==LeashMovementExecutor.Ours?a.Follower?.ArriveRadius??25:null));
            if(a.Executor==LeashMovementExecutor.Ours)
            {
                if(reason!=MoveOrderReason.None){a.Follower=null;a.BootstrapActive=false;a.NextPath=0;}
                move=Walk(a,pawn,destination);
                // Hint Valve's OWN navigation/facing with our route point. Our final
                // usercmd axes stay authoritative; this never writes native view.
                Vector3 facingGoal=Vector3.DistanceSquared(move,pawn.Position)>1?move:destination;
                bool nullLegDelegated=DelegateNullLeg(a,pawn,intent,ownExecutionFresh,ref hotOrderCancelled);
                bool noOwnPropulsion=OwnArrivalInhibitEnabled
                    &&!MetaBot.Movement.Legacy.OwnArrivalInhibit.HasHorizontalMove(executionSelf,move);
                if(nullLegDelegated) { /* Valve owns locomotion for this fresh missing-leg request. */ }
                else if(noOwnPropulsion)
                {
                    // A finished/unavailable route is not a request for Valve to navigate
                    // to the stand as a facing fallback. Preserve path retry/backoff state.
                    if(a.NativeFacingOrder.Active&&brain is{IsValid:true})
                        RequestNoTranslationStop(a,pawn,MetaBot.Movement.Legacy.NoTranslationReason.NoPropulsion,ownExecutionFresh,hotOrderCancelled);
                    a.NativeFacingOrder.Clear();a.NeedsJump=false;
                }
                else if(brain is{IsValid:true}&&PositionEstimate.Finite(facingGoal))
                {
                    hotOrderCancelled|=ReleaseStopForReplacement(a,pawn,intent,move);
                    var facingReason=a.NativeFacingOrder.Update(a.Life,brain.EntityHandle,pawn.Position,facingGoal,GlobalVars.CurTime);
                    if(facingReason!=MoveOrderReason.None)
                    {
                        var receipt=ValveAimResearchAdapter.RequestValveMove(pawn,facingGoal,run:true,tolerance:40);
                        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_FACING_GOAL_RECEIPT",new{actor=a.Handle,team=a.Team,lane=a.Lane,life=a.Life,
                            command=a.NativeInputCalls,tick=GlobalVars.TickCount,phase="frame",reason=facingReason.ToString(),
                            goal=new{x=facingGoal.X,y=facingGoal.Y,z=facingGoal.Z},source="OUR004 waypoint, or OUR stand while route unavailable",
                            movementExecutor="ours",viewOwner="native",receipt});
                    }
                }
                else a.NativeFacingOrder.Clear();
            }
            else if(reason!=MoveOrderReason.None)
            {hotOrderCancelled|=ReleaseStopForReplacement(a,pawn,intent);var receipt=ValveAimResearchAdapter.RequestValveMove(pawn,destination,run:true,tolerance:40);
                EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_MOVE_RECEIPT",new{actor=a.Handle,command=a.NativeInputCalls,tick=GlobalVars.TickCount,phase="frame",goal=new{x=destination.X,y=destination.Y,z=destination.Z},receipt});}
            if(reason!=MoveOrderReason.None)
            {Span<float> values=stackalloc float[4]{Vector3.Distance(pawn.Position,destination),(float)a.Executor,0,(float)Stopwatch.GetElapsedTime(started).TotalMilliseconds};Emit(a,TraceRowType.Parameter,values,(ushort)reason,0x80000000);}
        }
        else if(DebounceValveRelease(a,intent.Actor,intent.Tick)) { /* keep the active Valve order through a transient non-move tick */ }
        else
        {
            ValveOrderReleased(a);
            EndNullLegDelegation(a,"HoldArrivalOrStale");
            bool nativeGoalActive=a.Executor==LeashMovementExecutor.Valve?a.NativeOrder.Active:a.NativeFacingOrder.Active;
            if(!releaseOwnArrival&&(nativeGoalActive||ownArrivalEnabled&&inhibitOwnArrival)&&brain is{IsValid:true})
            {
                if(StopSeamEnabled)
                    RequestNoTranslationStop(a,pawn,MetaBot.Movement.Legacy.NoTranslationReason.Arrival,ownExecutionFresh,hotOrderCancelled);
                else if(!hotOrderCancelled)StopNative(pawn);
            }
            a.NativeFacingOrder.Clear();a.NativeOrder.Clear();a.Follower=null;a.BootstrapActive=false;a.NeedsJump=false;
        }
        if(ownArrivalEnabled&&releaseOwnArrival)ReleaseCommonStop(a,MetaBot.Movement.Legacy.StopIntervalRelease.Stale);
        a.OwnArrivalInhibited=ownArrivalEnabled&&!releaseOwnArrival&&!a.OwnNullLegDelegated&&(inhibitOwnArrival
            ||!MetaBot.Movement.Legacy.OwnArrivalInhibit.HasHorizontalMove(executionSelf,move));
        a.OwnArrivalLeaseLife=a.Life;a.OwnArrivalLeaseEpoch=intent.Epoch;
        a.OwnArrivalObservedTick=GlobalVars.TickCount;
        a.OwnArrivalVerticalOffset=intent.Stand.HasValue?destination.Z-executionSelf.Z:0;
        var delta=new Vector2(move.X-pawn.Position.X,move.Y-pawn.Position.Y);float length=delta.Length();
        a.NativeWorldMove=intent.MoveRequested&&length>1?delta/length*Math.Clamp(length/80,0,1):Vector2.Zero;
        a.ExecutorMs=Stopwatch.GetElapsedTime(started).TotalMilliseconds;a.ExecutorCalls++;a.ExecutorTotalMs+=a.ExecutorMs;a.ExecutorMaxMs=Math.Max(a.ExecutorMaxMs,a.ExecutorMs);
        RecordOwnArrivalFrame(a);
        // Cached movement only. In research the actual native command retains view/Attack/Reload.
        scratch.Base!.Forwardmove=a.NativeWorldMove.X;scratch.Base.Leftmove=a.NativeWorldMove.Y;
        if(GlobalVars.CurTime>=a.NextContext)
        {
            a.NextContext=GlobalVars.CurTime+.2f;var angles=pawn.EyeAngles;
            EmitContext(a,pawn,new(0,0,angles.X,angles.Y,false,false,"native-research"),intent);
        }
        ObserveNativeActions(a,pawn);ConfirmNativeKills();return true;
    }
    internal static void ApplyNativeInput(uint actor,ScalarCommandIntent intent,CCitadelUserCmdPB command,int tick)
    {
        if(!Actors.TryGetValue(actor,out var a))return;
        tick=GlobalVars.TickCount; // research callback: actual engine tick, not an inferred command timestamp
        var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(actor);
        var b=command.Base;if(b==null)return;
        bool running=!LeashAiGuard.Stopped&&!PluginFrameCosts.WindowEnded&&pawn is{IsValid:true,IsAlive:true};
        long perfCmd=PerfStages.Start();
        if(running)SetNativeEnemy(a,pawn!,tick,"command");
        PerfStages.Mark(PerfStages.Stage.CmdSetEnemy,ref perfCmd);
        bool ownCommandGuard=OwnArrivalInhibitEnabled&&a.Executor==LeashMovementExecutor.Ours;
        bool ownCommandFresh=MetaBot.Movement.Legacy.OwnArrivalInhibit.CommandIsFresh(intent.Fresh(tick),intent.DecisionTick,
            a.OwnArrivalLifeStartedTick,a.OwnArrivalIntentLife,a.Life);
        bool commandReleased=ownCommandGuard&&running&&a.OwnArrivalCommandFreshness.Observe(a.Life,GlobalVars.CurTime,ownCommandFresh);
        bool frameReleased=ownCommandGuard&&a.OwnArrivalFreshness.CurrentLife==a.Life&&a.OwnArrivalFreshness.Released;
        bool holdObserved=HoldDeliveryEnabled&&a.HoldDelivery.Requested;
        bool holdJoined=holdObserved&&HoldCommandJoined(a,intent,tick,running);
        float nativeHoldForward=b.Forwardmove,nativeHoldLeft=b.Leftmove;
        if(holdObserved&&!holdJoined)ReleaseCommonStop(a,MetaBot.Movement.Legacy.StopIntervalRelease.Stale);
        if(ownCommandGuard&&(frameReleased||commandReleased))ReleaseCommonStop(a,MetaBot.Movement.Legacy.StopIntervalRelease.Stale);
        Vector2? world=a.Executor==LeashMovementExecutor.Ours
            ?ownCommandGuard?MetaBot.Movement.Legacy.OwnArrivalInhibit.CommandOverride(running,frameReleased||commandReleased,
                ownCommandFresh,new Vector2(intent.Forward,intent.Left))
                :running&&intent.Fresh(tick)?new Vector2(intent.Forward,intent.Left):Vector2.Zero:null;
        bool nullLegDelegated=NullLegCommandCurrent(a,intent,tick,running);
        if(nullLegDelegated)world=null; // Same native-axis ownership as the Valve executor.
        if(holdObserved&&a.Executor==LeashMovementExecutor.Ours)world=holdJoined?Vector2.Zero:null;
        var receipt=a.Executor==LeashMovementExecutor.Delegation
            ?ValveAimResearchAdapter.ObserveCommand(command):ValveAimResearchAdapter.ComposeNative(command,world);
        if(holdJoined&&a.Executor==LeashMovementExecutor.Ours)ZeroHoldTranslation(command);
        PerfStages.Mark(PerfStages.Stage.CmdCompose,ref perfCmd);
        if(!running)
        {b.Forwardmove=0;b.Leftmove=0;if(b.ButtonsPb is{} stopped)stopped.Buttonstate1=stopped.Buttonstate2=stopped.Buttonstate3=0;}
        if(holdObserved)ObserveHoldNativeIntent(a,pawn,tick,holdJoined,nativeHoldForward,nativeHoldLeft,b.Forwardmove,b.Leftmove);
        if(holdObserved)RecordHoldDelivery(a,pawn,"command",!holdJoined,b.Forwardmove,b.Leftmove,command);
        if(CommandReceiptSampler.ShouldEmit(a.Handle,"command-diagnostic",tick,new(a.Life,null,null,null,$"{running}:{receipt.Status}"),false,out long omittedCommands))
            EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_COMMAND_RECEIPT",new{actor=a.Handle,command=a.NativeInputCalls,tick,phase="command",running,receipt,
                nullLegDelegated,ownArrivalGuard=ownCommandGuard,ownAxesReleased=running&&(frameReleased||commandReleased),
                ownCommandFresh,commandStaleCalls=a.OwnArrivalCommandFreshness.StaleCalls,
                commandStaleSeconds=a.OwnArrivalCommandFreshness.StaleSeconds,commandReleaseTransitions=a.OwnArrivalCommandFreshness.ReleaseTransitions,
                finalForward=b.Forwardmove,finalLeft=b.Leftmove,omittedCommands,sampling="stable running/status1Hz; changed status/life immediate; intervening PB/yaw UNKNOWN; full-rate123 trace retained"});
        PerfStages.Mark(PerfStages.Stage.CmdReceipt,ref perfCmd);
        if(pawn is{IsValid:true})ApplyRunePlatformCommand(a,pawn,command,tick,running);
        PerfStages.Mark(PerfStages.Stage.CmdRunePlatform,ref perfCmd);
        ulong observedCounter=(ulong)a.NativeInputCalls; // same pre-increment counter as JSON, not a native command-number claim
        a.NativeInputCalls++;a.NativeInputTick=tick;
        var finalButtons=b.ButtonsPb;var finalView=b.Viewangles;
        Span<float> values=stackalloc float[NativeCommandRow.Features];
        NativeCommandRow.Encode(values,finalButtons is{} fb?(fb.Buttonstate1&(ulong)InputButton.Attack)!=0?1:0:null,
            b.Forwardmove,b.Leftmove,(int)a.Executor,finalView is{} vy&&float.IsFinite(vy.Y)?vy.Y:null,finalView is{} vp&&float.IsFinite(vp.X)?vp.X:null,
            finalButtons?.Buttonstate1,finalButtons?.Buttonstate2,finalButtons?.Buttonstate3,observedCounter,running);
        Emit(a,TraceRowType.Parameter,values,123,0x80000000);
        PerfStages.Mark(PerfStages.Stage.CmdRowEmit,ref perfCmd);
        // NO view write, ApplyMovement, custom aim or firing-proof veto in this USER-approved F17 exception.
    }
    private static void ObserveNativeActions(Actor a,CCitadelPlayerPawn pawn)
    {
        if(GlobalVars.CurTime<a.NextNativeActions)return;a.NextNativeActions=GlobalVars.CurTime+1;
        if(pawn.AbilityComponent is not{} component)return;
        var abilities=component.Abilities;
        foreach(var ability in abilities)
        {
            var value=(ability.AbilityName,ability.UpgradeBits);
            if(a.NativeAbilities.TryGetValue(ability.EntityHandle,out var old)&&old==value)continue;
            a.NativeAbilities[ability.EntityHandle]=value;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_ACTION_OBSERVED",new{actor=a.Handle,time=GlobalVars.CurTime,gameTime=GameRules.GameClock,wallUTC=DateTime.UtcNow,wallet=pawn.GetCurrency(ECurrencyType.EGold),ability=ability.EntityHandle,name=value.AbilityName,upgrades=value.UpgradeBits,isItem=ability.IsItem,
                policyInput=false,scope="native item/upgrade inventory change; polling can miss transient states; baseline/new inventory is not proof of purchase causality; no proven buy-disable API used"});
        }
        foreach(uint removed in a.NativeAbilities.Keys.ToArray())if(!abilities.Any(ability=>ability.EntityHandle==removed))
        {a.NativeAbilities.Remove(removed);EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_ACTION_OBSERVED",new{actor=a.Handle,time=GlobalVars.CurTime,ability=removed,change="removed from inventory",policyInput=false});}
    }
    private sealed record PendingKill(uint Attacker,uint Victim,int Tick,float Time,float Before,float Lost);
    private static readonly Dictionary<uint,PendingKill> NativeLethals=new();private static int ConfirmTick=-1;
    private static void ObserveNativeEvent(ModifierEvent e)
    {
        if(!Enabled)return;
        if(e.Event is EModifierEvent.GunFired or EModifierEvent.BulletCreated or EModifierEvent.BulletHit)
        {
            if(e.Caster is{} caster&&Actors.TryGetValue(caster.EntityHandle,out var a))
            {
                if(e.Event==EModifierEvent.GunFired){a.NativeGunFired++;ObserveTowerShot(a);ObserveMidBossShot(a);}
                uint recipient=e.Target?.EntityHandle??0;
                Span<float> values=stackalloc float[3]{(float)e.Event,a.NativeChosen&65535,a.NativeChosen>>16};
                var h=Header(a,TraceRowType.Parameter,121,0x80000000) with {Target=recipient,Valid=7};Trace?.Append(in h,values);
            }
        }
        if(e.Event==EModifierEvent.DamageTaken&&e.Damage is{} newer&&newer.Victim is{} changed&&NativeLethals.TryGetValue(changed.EntityHandle,out var prior)&&GlobalVars.TickCount>prior.Tick&&newer.HealthBefore>0)NativeLethals.Remove(changed.EntityHandle);
        if(e.Event==EModifierEvent.DamageTaken&&e.Damage is{} d&&d.HealthBefore>0&&d.HealthLost>=d.HealthBefore&&d.Attacker is{} attacker&&Actors.ContainsKey(attacker.EntityHandle)&&d.Victim is CNPC_Trooper victim)
            if(NativeLethals.Count<64)NativeLethals[victim.EntityHandle]=new(attacker.EntityHandle,victim.EntityHandle,GlobalVars.TickCount,GlobalVars.CurTime,d.HealthBefore,d.HealthLost);
        ObserveNativeAbilityEvent(e);
    }
    private static void ObserveNativeAbilityEvent(ModifierEvent e)
    {
        if(e.Event is not (EModifierEvent.AbilityCastStarted or EModifierEvent.AbilityPreExecuted or EModifierEvent.AbilityExecuted))return;
        uint owner=0;uint? abilityHandle=null;string? name=null;
        string casterSource="event caster fallback",nameStatus="UNKNOWN: native ability payload absent";
        try
        {
            // The typed payload dereferences EventData. Never read it at zero.
            if(e.EventData!=0&&e.Ability is{} cast)
            {
                owner=cast.Caster?.EntityHandle??0;casterSource="native payload caster";
                if(cast.Ability is{IsValid:true} ability)
                {abilityHandle=ability.EntityHandle;name=ability.AbilityName;nameStatus=string.IsNullOrWhiteSpace(name)?"UNKNOWN: native ability name empty":"KNOWN: native AbilityName";}
                else nameStatus="UNKNOWN: native ability handle unresolved";
            }
        }
        catch(Exception error){nameStatus="UNKNOWN: native ability read "+error.GetType().Name;}
        if(owner==0){owner=e.Caster?.EntityHandle??0;casterSource="event caster fallback";}
        if(!Actors.TryGetValue(owner,out var actorData))return;
        string abilityName=string.IsNullOrWhiteSpace(name)?"UNKNOWN":name;
        string eventType=e.Event==EModifierEvent.AbilityCastStarted?"AbilityCastStarted":e.Event==EModifierEvent.AbilityExecuted?"AbilityExecuted":"AbilityPreExecuted";
        if(PriorityEvidence){CountNativeAbility(actorData,eventType,abilityName,abilityHandle,nameStatus);return;}
        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_ABILITY_OBSERVED",new{actor=actorData.Handle,life=actorData.Life,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,gameTime=GameRules.GameClock,wallUTC=DateTime.UtcNow,
            eventType,ability=abilityName,abilityName,abilityHandle,nameStatus,casterSource,policyInput=false,
            scope="every delivered owned cast-start/execute event; missing name UNKNOWN; abilities possible while bridge zero-mask gap remains; not a policy input"});
    }
    private static void ConfirmNativeKills()
    {
        if(ConfirmTick==GlobalVars.TickCount||NativeLethals.Count==0)return;ConfirmTick=GlobalVars.TickCount;
        Span<uint> remove=stackalloc uint[64];Span<float> values=stackalloc float[2];int count=0;
        foreach(var pair in NativeLethals)
        {
            var p=pair.Value;if(GlobalVars.TickCount<=p.Tick)continue;
            var victim=CBaseEntity.FromHandle(p.Victim);
            if(victim is{IsValid:true,IsAlive:false}&&Actors.TryGetValue(p.Attacker,out var a))
            {a.NativeConfirmedTrooperKills++;values[0]=p.Before;values[1]=p.Lost;var h=Header(a,TraceRowType.Parameter,124,0x80000000) with {Target=p.Victim,Valid=3};Trace?.Append(in h,values);remove[count++]=pair.Key;}
            else if(victim==null||victim.IsAlive&&victim.Health>0||GlobalVars.CurTime-p.Time>1)remove[count++]=pair.Key;
        }
        for(int i=0;i<count;i++)NativeLethals.Remove(remove[i]);
    }
}
