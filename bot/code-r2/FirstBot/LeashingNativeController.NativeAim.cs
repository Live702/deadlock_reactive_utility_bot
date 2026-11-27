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
        UtilityBoundaryCapture.Current?.Add("refreshNativeTarget",new{requestedTick=tick,a.NativeAdmissionTick,a.Focus,a.Activity,cached=a.NativeAdmissionTick==tick}); // CAPTURE_ONLY
        if(a.NativeAdmissionTick==tick)/* CAPTURE_ONLY_BEGIN */{CaptureRefreshStatus("Skipped","SameTick");/* CAPTURE_ONLY_END */return;/* CAPTURE_ONLY_BEGIN */}/* CAPTURE_ONLY_END */a.NativeAdmissionTick=tick;a.NativeChosen=0;
        a.Scene.Tick=tick;a.Scene.SetTargets([]);
        if(a.Activity==ActivityKind.RetreatHeal||a.Focus==0||CaptureInvalidTarget("focus-resolve",a.Focus,CBaseEntity.FromHandle(a.Focus),out var target))/* CAPTURE_ONLY_BEGIN */{CaptureRefreshStatus("Skipped",a.Activity==ActivityKind.RetreatHeal?"RetreatHeal":a.Focus==0?"NoFocus":"InvalidTarget");/* CAPTURE_ONLY_END */return;/* CAPTURE_ONLY_BEGIN */}/* CAPTURE_ONLY_END */
        UtilityBoundaryCapture.Current?.Add("nativeTargetEligible",true); // CAPTURE_ONLY
        a.NativeCandidate[0]=target;
        var frame=PolicyPerception.Capture(pawn,a.NativeCandidate,"native-aim-utility-target",requireSelfShot:true);
        CaptureAdmission("native-aim-utility-target",frame); // CAPTURE_ONLY
        CaptureRefreshStatus("Captured"); // CAPTURE_ONLY
        var seen=frame.AdmittedEntities.FirstOrDefault(e=>e.Handle==a.Focus&&e.Alive==true);
        if(seen==null)return;
        a.NativeChosen=seen.Handle;
        var cls=seen.Kind=="Structure"?LeashTargetClass.Tower:seen.Kind=="Trooper"?LeashTargetClass.Minion:LeashTargetClass.Hero;
        Span<LeashTarget> targets=stackalloc LeashTarget[1];
        targets[0]=new(seen.Handle,cls,PositionEstimate.From(seen.Position,SourceId.Admission),PolicyFields.VisibleHealthIfAdmitted(seen) is{} hp?K(hp):default,
            tick,LeashExecutionRules.InRange(UtilityBoundaryCapture.Tap("pawn.EyePosition",pawn.EyePosition),seen.Position,a.Range),default,true);
        a.Scene.SetTargets(targets);
    }
    private static readonly ValveAimResearchAdapter NativeAdapter=new();
    private static readonly NativeTargetReceiptSampler TargetReceiptSampler=new();
    private static readonly NativeTargetReceiptSampler CommandReceiptSampler=new();
    private static void SetNativeEnemy(Actor a,CCitadelPlayerPawn pawn,int tick,string phase)
    {
        try { // CAPTURE_ONLY
        RefreshNativeTarget(a,pawn,tick);
        var chosen=a.NativeChosen==0?null:UtilityBoundaryCapture.TapResolved("chosen-resolve",a.NativeChosen,CBaseEntity.FromHandle(a.NativeChosen));
        PauseSetEnemyBoundary(a.NativeChosen==0); // CAPTURE_ONLY
        if(chosen==null)
        {
            a.NativeChosen=0;
            uint? enemy=pawn.BotBrain is{IsValid:true} brain?brain.Enemy?.EntityHandle:null;
            if(TargetReceiptSampler.ShouldEmit(a.Handle,phase,tick,new(a.Life,null,enemy,enemy,"no-choice -> native free"),false,out long freeCoalesced))
                EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_TARGET_RECEIPT",new{actor=a.Handle,life=a.Life,command=a.NativeInputCalls,tick,phase,status="no-choice -> native free",enemy,coalesced=freeCoalesced,policyInput=false,scope="USER-approved F17 research exception; unchanged target receipts sampled per64ticks; no SetEnemy correction"});
            return;
        }
        var receipt=UtilityBoundaryCapture.Tap("native-target-service",NativeAdapter.TickTarget(pawn,chosen));
        bool exceptional=receipt.DisagreesBefore==true||receipt.DisagreesAfter==true||receipt.EnemyChangedBetweenSamples==true;
        if(TargetReceiptSampler.ShouldEmit(a.Handle,phase,tick,new(a.Life,receipt.Chosen,receipt.EnemyBefore,receipt.EnemyAfter,receipt.Status),exceptional,out long coalesced))
            EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_TARGET_RECEIPT",new{actor=a.Handle,life=a.Life,command=a.NativeInputCalls,tick,phase,receipt,coalesced,scope="unchanged target receipts sampled per64ticks; changes/disagreements immediate; command receipts unchanged"});
        if(receipt.DisagreesBefore==true||receipt.DisagreesAfter==true)
        {
            Span<float> values=stackalloc float[3]{a.NativeChosen&65535,a.NativeChosen>>16,receipt.DisagreesAfter==true?1:0};
            var h=Header(a,TraceRowType.Parameter,120,0x80000000) with {Target=receipt.EnemyBefore??0,Valid=7};Trace?.Append(in h,values);
        }
        } finally { ResumeSetEnemyBoundary(); } // CAPTURE_ONLY
    }
    private static bool ApplyNativeAim(Actor a,CCitadelPlayerPawn pawn,CCitadelUserCmdPB scratch)
    {
        bool hotOrderCancelled=false;
        if(a.HotCancelNative)
        {
            if(pawn.BotBrain is{IsValid:true} hotBrain){hotBrain.Stop();hotOrderCancelled=true;}
            a.NativeOrder.Clear();a.NativeFacingOrder.Clear();a.HotCancelNative=false;
            Emit(a,TraceRowType.Parameter,stackalloc float[1]{UtilityBoundaryCapture.Tap("GlobalVars.TickCount",GlobalVars.TickCount)-a.HotTriggerTick},1424);
        }
        ReactHotStoveFromCopiedPoints(a,pawn);
        SetNativeEnemy(a,pawn,UtilityBoundaryCapture.Tap("GlobalVars.TickCount",GlobalVars.TickCount),"frame");/* CAPTURE_ONLY_BEGIN */CaptureRunnerBoundary(a,"before");/* CAPTURE_ONLY_END */a.Runner.Tick(Context(a),Channel.None);/* CAPTURE_ONLY_BEGIN */CaptureRunnerBoundary(a,"after");/* CAPTURE_ONLY_END */var intent=a.Port.Command;
        if(a.Executor==LeashMovementExecutor.Delegation)return ApplyDelegatedMovement(a,pawn,scratch,intent,hotOrderCancelled);
        Vector3 destination=intent.Stand.HasValue?intent.Stand.Value:UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position);Vector3 move=UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position);
        long started=Stopwatch.GetTimestamp();var brain=UtilityBoundaryCapture.TapReference("own-brain",pawn.BotBrain);
        if(intent.MoveRequested&&intent.Stand.HasValue&&!LeashAiGuard.Stopped)
        {
            uint identity=a.Executor==LeashMovementExecutor.Valve?brain?.EntityHandle??0:a.Handle;
            var reason=a.NativeOrder.Update(a.Life,identity,UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position),destination,UtilityBoundaryCapture.Tap("GlobalVars.CurTime",GlobalVars.CurTime),
                retryOutsideArrivalRadius:a.Executor==LeashMovementExecutor.Ours?a.Follower?.ArriveRadius??25:null);
            if(a.Executor==LeashMovementExecutor.Ours)
            {
                if(reason!=MoveOrderReason.None){a.Follower=null;a.BootstrapActive=false;a.NextPath=0;}
                move=Walk(a,pawn,destination);
                // Hint Valve's OWN navigation/facing with our route point. Our final
                // usercmd axes stay authoritative; this never writes native view.
                Vector3 facingGoal=Vector3.DistanceSquared(move,UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position))>1?move:destination;
                if(brain is{IsValid:true}&&PositionEstimate.Finite(facingGoal))
                {
                    var facingReason=a.NativeFacingOrder.Update(a.Life,brain.EntityHandle,UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position),facingGoal,UtilityBoundaryCapture.Tap("GlobalVars.CurTime",GlobalVars.CurTime));
                    if(facingReason!=MoveOrderReason.None)
                    {
                        var receipt=UtilityBoundaryCapture.Tap("native-move-service",ValveAimResearchAdapter.RequestValveMove(pawn,facingGoal,run:true,tolerance:40));
                        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_FACING_GOAL_RECEIPT",new{actor=a.Handle,team=a.Team,lane=a.Lane,life=a.Life,
                            command=a.NativeInputCalls,tick=UtilityBoundaryCapture.Tap("GlobalVars.TickCount",GlobalVars.TickCount),phase="frame",reason=facingReason.ToString(),
                            goal=new{x=facingGoal.X,y=facingGoal.Y,z=facingGoal.Z},source="OUR004 waypoint, or OUR stand while route unavailable",
                            movementExecutor="ours",viewOwner="native",receipt});
                    }
                }
                else a.NativeFacingOrder.Clear();
            }
            else if(reason!=MoveOrderReason.None)
            {var receipt=UtilityBoundaryCapture.Tap("native-move-service",ValveAimResearchAdapter.RequestValveMove(pawn,destination,run:true,tolerance:40));
                EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_MOVE_RECEIPT",new{actor=a.Handle,command=a.NativeInputCalls,tick=UtilityBoundaryCapture.Tap("GlobalVars.TickCount",GlobalVars.TickCount),phase="frame",goal=new{x=destination.X,y=destination.Y,z=destination.Z},receipt});}
            if(reason!=MoveOrderReason.None)
            {Span<float> values=stackalloc float[4]{Vector3.Distance(UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position),destination),(float)a.Executor,0,(float)Stopwatch.GetElapsedTime(started).TotalMilliseconds};Emit(a,TraceRowType.Parameter,values,(ushort)reason,0x80000000);}
        }
        else
        {
            bool nativeGoalActive=a.Executor==LeashMovementExecutor.Valve?a.NativeOrder.Active:a.NativeFacingOrder.Active;
            if(nativeGoalActive&&brain is{IsValid:true})brain.Stop();
            a.NativeFacingOrder.Clear();a.NativeOrder.Clear();a.Follower=null;a.BootstrapActive=false;a.NeedsJump=false;
        }
        var delta=new Vector2(move.X-UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position).X,move.Y-UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position).Y);float length=delta.Length();
        a.NativeWorldMove=intent.MoveRequested&&length>1?delta/length*Math.Clamp(length/80,0,1):Vector2.Zero;
        a.ExecutorMs=Stopwatch.GetElapsedTime(started).TotalMilliseconds;a.ExecutorCalls++;a.ExecutorTotalMs+=a.ExecutorMs;a.ExecutorMaxMs=Math.Max(a.ExecutorMaxMs,a.ExecutorMs);
        // Cached movement only. In research the actual native command retains view/Attack/Reload.
        scratch.Base!.Forwardmove=a.NativeWorldMove.X;scratch.Base.Leftmove=a.NativeWorldMove.Y;
        if(UtilityBoundaryCapture.Tap("GlobalVars.CurTime",GlobalVars.CurTime)>=a.NextContext)
        {
            a.NextContext=UtilityBoundaryCapture.Tap("GlobalVars.CurTime",GlobalVars.CurTime)+.2f;var angles=pawn.EyeAngles;
            EmitContext(a,pawn,new(0,0,angles.X,angles.Y,false,false,"native-research"),intent);
        }
        ObserveNativeActions(a,pawn);ConfirmNativeKills();return true;
    }
    internal static void ApplyNativeInput(uint actor,ScalarCommandIntent intent,CCitadelUserCmdPB command,int tick)
    {
        if(!Actors.TryGetValue(actor,out var a))return;
        var commandBoundary=UtilityBoundaryCapture.Enabled?BeginBoundaryCapture(a,phase:"ApplyNativeInput.End"):null;try { // CAPTURE_ONLY
        UtilityBoundaryCapture.Current?.Add("scalarCommandIntent",intent);CaptureCommandBoundary(command,"before"); // CAPTURE_ONLY
        tick=UtilityBoundaryCapture.Tap("GlobalVars.TickCount",GlobalVars.TickCount); // research callback: actual engine tick, not an inferred command timestamp
        var pawn=UtilityBoundaryCapture.TapResolved("owned-pawn-resolve",actor,CBaseEntity.FromHandle<CCitadelPlayerPawn>(actor));
        var b=command.Base;if(b==null)return;
        bool running=!LeashAiGuard.Stopped&&!UtilityBoundaryCapture.Tap("PluginFrameCosts.WindowEnded",PluginFrameCosts.WindowEnded)&&CapturePawnRunning(pawn);
        if(running)SetNativeEnemy(a,pawn!,tick,"command");
        Vector2? world=a.Executor==LeashMovementExecutor.Ours
            ?running&&intent.Fresh(tick)?new Vector2(intent.Forward,intent.Left):Vector2.Zero:null;
        CaptureCommandUtilityBoundary(running); // CAPTURE_ONLY
        var receipt=a.Executor==LeashMovementExecutor.Delegation
            ?UtilityBoundaryCapture.Tap("native-command-observe",ValveAimResearchAdapter.ObserveCommand(command)):UtilityBoundaryCapture.Tap("native-command-compose",ValveAimResearchAdapter.ComposeNative(command,world));
        if(!running)
        {b.Forwardmove=0;b.Leftmove=0;if(b.ButtonsPb is{} stopped)stopped.Buttonstate1=stopped.Buttonstate2=stopped.Buttonstate3=0;}
        if(CommandReceiptSampler.ShouldEmit(a.Handle,"command-diagnostic",tick,new(a.Life,null,null,null,$"{running}:{receipt.Status}"),false,out long omittedCommands))
            EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_COMMAND_RECEIPT",new{actor=a.Handle,command=a.NativeInputCalls,tick,phase="command",running,receipt,finalForward=b.Forwardmove,finalLeft=b.Leftmove,omittedCommands,sampling="stable running/status1Hz; changed status/life immediate; intervening PB/yaw UNKNOWN; full-rate123 trace retained"});
        ulong observedCounter=(ulong)a.NativeInputCalls; // same pre-increment counter as JSON, not a native command-number claim
        a.NativeInputCalls++;a.NativeInputTick=tick;
        var finalButtons=b.ButtonsPb;var finalView=b.Viewangles;
        Span<float> values=stackalloc float[NativeCommandRow.Features];
        NativeCommandRow.Encode(values,finalButtons is{} fb?(fb.Buttonstate1&(ulong)InputButton.Attack)!=0?1:0:null,
            b.Forwardmove,b.Leftmove,(int)a.Executor,finalView is{} vy&&float.IsFinite(vy.Y)?vy.Y:null,finalView is{} vp&&float.IsFinite(vp.X)?vp.X:null,
            finalButtons?.Buttonstate1,finalButtons?.Buttonstate2,finalButtons?.Buttonstate3,observedCounter,running);
        Emit(a,TraceRowType.Parameter,values,123,0x80000000);
        // NO view write, ApplyMovement, custom aim or firing-proof veto in this USER-approved F17 exception.
        } catch(Exception) { commandBoundary?.Missing("ApplyNativeInput body threw");throw; } finally { CaptureCommandBoundary(command,"after");EndTickBoundary(a,commandBoundary); } // CAPTURE_ONLY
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
            EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_ACTION_OBSERVED",new{actor=a.Handle,time=GlobalVars.CurTime,ability=ability.EntityHandle,name=value.AbilityName,upgrades=value.UpgradeBits,isItem=ability.IsItem,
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
                if(e.Event==EModifierEvent.GunFired)a.NativeGunFired++;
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
        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_ABILITY_OBSERVED",new{actor=actorData.Handle,life=actorData.Life,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,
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
