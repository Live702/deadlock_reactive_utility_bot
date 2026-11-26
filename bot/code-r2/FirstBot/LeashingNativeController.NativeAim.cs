using System.Diagnostics;
using ActivityKind=MetaBot.Decision.Selection.ActivityKind;
using System.Numerics;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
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
        a.Scene.Tick=tick;a.Scene.SetTargets([]);
        if(a.Activity==ActivityKind.RetreatHeal||a.Focus==0||CBaseEntity.FromHandle(a.Focus) is not{IsValid:true} target)return;
        a.NativeCandidate[0]=target;
        var frame=PolicyPerception.Capture(pawn,a.NativeCandidate,"native-aim-utility-target");
        var seen=frame.AdmittedEntities.FirstOrDefault(e=>e.Handle==a.Focus&&e.Alive==true);
        if(seen==null)return;
        a.NativeChosen=seen.Handle;
        var cls=seen.Kind=="Structure"?LeashTargetClass.Tower:seen.Kind=="Trooper"?LeashTargetClass.Minion:LeashTargetClass.Hero;
        Span<LeashTarget> targets=stackalloc LeashTarget[1];
        targets[0]=new(seen.Handle,cls,PositionEstimate.From(seen.Position,SourceId.Admission),PolicyFields.VisibleHealthIfAdmitted(seen) is{} hp?K(hp):default,
            tick,LeashExecutionRules.InRange(pawn.EyePosition,seen.Position,a.Range),default,true);
        a.Scene.SetTargets(targets);
    }
    private static readonly ValveAimResearchAdapter NativeAdapter=new();
    private static void SetNativeEnemy(Actor a,CCitadelPlayerPawn pawn,int tick,string phase)
    {
        RefreshNativeTarget(a,pawn,tick);
        var chosen=a.NativeChosen==0?null:CBaseEntity.FromHandle(a.NativeChosen);
        if(chosen==null)
        {
            a.NativeChosen=0;
            uint? enemy=pawn.BotBrain is{IsValid:true} brain?brain.Enemy?.EntityHandle:null;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_TARGET_RECEIPT",new{actor=a.Handle,command=a.NativeInputCalls,tick,phase,status="no-choice -> native free",enemy,policyInput=false,scope="USER-approved F17 research exception; no SetEnemy correction"});
            return;
        }
        var receipt=NativeAdapter.TickTarget(pawn,chosen);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_TARGET_RECEIPT",new{actor=a.Handle,command=a.NativeInputCalls,tick,phase,receipt});
        if(receipt.DisagreesBefore==true||receipt.DisagreesAfter==true)
        {
            Span<float> values=stackalloc float[3]{a.NativeChosen&65535,a.NativeChosen>>16,receipt.DisagreesAfter==true?1:0};
            var h=Header(a,TraceRowType.Parameter,120,0x80000000) with {Target=receipt.EnemyBefore??0,Valid=7};Trace?.Append(in h,values);
        }
    }
    private static bool ApplyNativeAim(Actor a,CCitadelPlayerPawn pawn,CCitadelUserCmdPB scratch)
    {
        SetNativeEnemy(a,pawn,GlobalVars.TickCount,"frame");a.Runner.Tick(Context(a),Channel.None);var intent=a.Port.Command;
        Vector3 destination=intent.Stand.HasValue?intent.Stand.Value:pawn.Position;Vector3 move=pawn.Position;
        long started=Stopwatch.GetTimestamp();var brain=pawn.BotBrain;
        if(intent.MoveRequested&&intent.Stand.HasValue&&!LeashAiGuard.Stopped)
        {
            uint identity=a.Executor==LeashMovementExecutor.Valve?brain?.EntityHandle??0:a.Handle;
            var reason=a.NativeOrder.Update(a.Life,identity,pawn.Position,destination,GlobalVars.CurTime);
            if(a.Executor==LeashMovementExecutor.Ours)
            {
                if(reason!=MoveOrderReason.None){a.Follower=null;a.BootstrapActive=false;a.NextPath=0;}
                move=Walk(a,pawn,destination);
                // Hint Valve's OWN navigation/facing with our route point. Our final
                // usercmd axes stay authoritative; this never writes native view.
                Vector3 facingGoal=Vector3.DistanceSquared(move,pawn.Position)>1?move:destination;
                if(brain is{IsValid:true}&&PositionEstimate.Finite(facingGoal))
                {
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
            {var receipt=ValveAimResearchAdapter.RequestValveMove(pawn,destination,run:true,tolerance:40);
                EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_MOVE_RECEIPT",new{actor=a.Handle,command=a.NativeInputCalls,tick=GlobalVars.TickCount,phase="frame",goal=new{x=destination.X,y=destination.Y,z=destination.Z},receipt});}
            if(reason!=MoveOrderReason.None)
            {Span<float> values=stackalloc float[4]{Vector3.Distance(pawn.Position,destination),(float)a.Executor,0,(float)Stopwatch.GetElapsedTime(started).TotalMilliseconds};Emit(a,TraceRowType.Parameter,values,(ushort)reason,0x80000000);}
        }
        else
        {
            bool nativeGoalActive=a.Executor==LeashMovementExecutor.Valve?a.NativeOrder.Active:a.NativeFacingOrder.Active;
            if(nativeGoalActive&&brain is{IsValid:true})brain.Stop();
            a.NativeFacingOrder.Clear();a.NativeOrder.Clear();a.Follower=null;a.BootstrapActive=false;a.NeedsJump=false;
        }
        var delta=new Vector2(move.X-pawn.Position.X,move.Y-pawn.Position.Y);float length=delta.Length();
        a.NativeWorldMove=intent.MoveRequested&&length>1?delta/length*Math.Clamp(length/80,0,1):Vector2.Zero;
        a.ExecutorMs=Stopwatch.GetElapsedTime(started).TotalMilliseconds;a.ExecutorCalls++;a.ExecutorTotalMs+=a.ExecutorMs;a.ExecutorMaxMs=Math.Max(a.ExecutorMaxMs,a.ExecutorMs);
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
        if(running)SetNativeEnemy(a,pawn!,tick,"command");
        Vector2? world=a.Executor==LeashMovementExecutor.Ours
            ?running&&intent.Fresh(tick)?new Vector2(intent.Forward,intent.Left):Vector2.Zero:null;
        bool ownKeys=ValveAimResearchAdapter.NeedsDirectionKeys(command,world);
        var service=world.HasValue&&running?ReadServiceButtons(pawn):null;
        bool? grounded=a.Executor==LeashMovementExecutor.Ours&&running?pawn!.IsOnGround:null;
        var waypoint=a.Follower?.Target;
        Vector3? jumpPosition=a.Executor==LeashMovementExecutor.Ours&&running?pawn!.Position:null;
        bool jumpForward=ownKeys&&running&&intent.Fresh(tick)&&world is{} worldMove&&jumpPosition is{} self&&waypoint is{} ahead
            &&RouteJumpPulse.TowardWaypoint(worldMove,self,ahead.Position);
        // Forward means along OUR route, even when native aim makes that a
        // camera-relative strafe/backward move. No timer-based stuck jump.
        var jumpDecision=a.JumpPulse.Decide(a.Life,waypoint?.Position,
            jumpPosition is{} jumpAt&&a.Follower?.ShouldJump(jumpAt)==true,jumpForward,grounded==true);
        bool jump=jumpDecision.Press;
        var receipt=ValveAimResearchAdapter.ComposeNative(command,world,service,jump);
        if(a.DirectionFrameTick!=tick){a.DirectionFrameTick=tick;a.DirectionFrameKinds=0;}
        a.DirectionFrameKinds|=(byte)(receipt.DirectionKeysWritten?1:receipt.PartialTraversalClearWritten?4:2);
        if(!running)
        {b.Forwardmove=0;b.Leftmove=0;if(b.ButtonsPb is{} stopped)stopped.Buttonstate1=stopped.Buttonstate2=stopped.Buttonstate3=0;}
        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_COMMAND_RECEIPT",new{actor=a.Handle,command=a.NativeInputCalls,tick,phase="command",running,receipt,finalForward=b.Forwardmove,finalLeft=b.Leftmove,
            jumpRequested=jump,jumpReason=jumpDecision.Reason,jumpForwardRouteIntent=jumpForward,grounded,
            jumpWaypoint=waypoint is{} jumpPoint?new{x=jumpPoint.Position.X,y=jumpPoint.Position.Y,z=jumpPoint.Position.Z,traverse=jumpPoint.Traverse}:null,
            jumpScope="OUR obstacle pulse plus snapshot-fire-only partial clear; raw native Jump/Mantle and snapshot age UNKNOWN",
            finalHeld=b.ButtonsPb?.Buttonstate1,finalChanged=b.ButtonsPb?.Buttonstate2,finalScroll=b.ButtonsPb?.Buttonstate3,
            finalDirectionHeld=b.ButtonsPb is{} heldBits?(ulong?)(heldBits.Buttonstate1&DirectionalInput.Mask):null,
            finalDirectionChanged=b.ButtonsPb is{} changedBits?(ulong?)(changedBits.Buttonstate2&DirectionalInput.Mask):null});
        a.NativeInputCalls++;a.NativeInputTick=tick;
        float attack=b.ButtonsPb is{} knownButtons?(knownButtons.Buttonstate1&(ulong)InputButton.Attack)!=0?1:0:float.NaN;
        Span<float> values=stackalloc float[4]{attack,b.Forwardmove,b.Leftmove,(float)a.Executor};
        Emit(a,TraceRowType.Parameter,values,123,0x80000000);
        // NO view write, ApplyMovement, custom aim or firing-proof veto in this USER-approved F17 exception.
    }
    private static ValveAimResearchAdapter.ServiceButtons ReadServiceButtons(CCitadelPlayerPawn? pawn)
    {
        try
        {
            if(pawn is not{IsValid:true}||pawn.Schema is not Schema.CBasePlayerPawn schema||schema.m_pMovementServices is not{} services)
                return new(null,null,null,"UNKNOWN: pawn/movement services unavailable");
            var states=services.m_nButtons.m_pButtonStates;
            return new(states[0],states[1],states[2],"live movement-service snapshot; age relative to incoming command UNKNOWN, potentially prior processed input");
        }
        catch(Exception error){return new(null,null,null,"UNKNOWN: movement-service schema read "+error.GetType().Name);}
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
                byte frameKind=a.DirectionFrameTick==GlobalVars.TickCount?a.DirectionFrameKinds:(byte)0;
                Span<float> values=stackalloc float[4]{(float)e.Event,a.NativeChosen&65535,a.NativeChosen>>16,frameKind};
                var h=Header(a,TraceRowType.Parameter,121,0x80000000) with {Target=recipient,Valid=15};Trace?.Append(in h,values);
                if(e.Event==EModifierEvent.GunFired)EvidenceJournalWorker.EnqueueDiagnostic("N5_GUN_COMMAND_FRAME",new{actor=a.Handle,tick=GlobalVars.TickCount,
                    frameKind,frameType=frameKind==1?"key-write":frameKind==2?"button-pass-through":frameKind==4?"traversal-clear":frameKind>0?"mixed":"UNKNOWN: no same-tick command receipt yet",
                    scope="same actor/tick association only; event has no command identity; never use previous tick as current"});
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
