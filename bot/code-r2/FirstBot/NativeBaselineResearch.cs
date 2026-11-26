using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Decision.Fixtures;
using MetaBot.Model;
using MetaBot.Decision.Trace;
// Pure native-AI research. This component never registers policy actors or writes usercmds.
public sealed class NativeBaselineResearch:N5PluginBase
{
    public override string Name=>"NativeBaselineResearch";
    private static bool Enabled=>Environment.GetEnvironmentVariable("N5_NATIVE_BASELINE")=="1";
    private sealed class Actor {public uint Pawn,Controller,Life=1;public int Slot=-1,Team,Lane;public bool Alive=true;public int NextContextTick;public int CommandTick=-1;public ulong Buttons;}
    private readonly List<Actor> actors=new(6);
    private readonly NativeMovementCapture movement=new();
    private readonly Dictionary<(int,int),List<Vector3>> waves=new();
    private DecisionTraceWriter? trace;private string path="";private bool started,ended,previousAi;private bool? previousSolo;private float start;
    private static readonly string[] Queries=["citadel_solo_bot_match","citadel_bot_brain_disable_movement","citadel_bot_brain_disable_attacks","citadel_bot_brain_disable_gun_attacks","citadel_bot_brain_stop_shooting_los_time","citadel_bot_brain_aim_inaccuracy","citadel_bot_brain_enemy_reaction_time","citadel_bot_brain_override_calc_movement_task_target","citadel_bot_brain_force_schedule","citadel_bot_safety_distance_behind_ally_creeps","citadel_bot_safety_distance_behind_enemy_creeps","citadel_default_bot_difficulty","bot_puppet","citadel_bot_attack_enemies"];
    private void Record(string kind,object data)=>EvidenceJournalWorker.Enqueue(path+".events.jsonl",JsonSerializer.Serialize(new{kind,time=GlobalVars.CurTime,scope="OMNISCIENT NATIVE RESEARCH ONLY; NEVER POLICY/FIT INPUT",data}),"N5_NATIVE_RESEARCH "+kind);
    protected override void OnGameFrameCore(bool simulating,bool firstTick,bool lastTick)
    {
        if(!Enabled||!simulating||ended)return;
        try
        {
            if(LeashingNativeController.Enabled||BotOwnership.Snapshot().Length!=0)throw new InvalidOperationException("Research requires no policy actors/controller");
            if(!started){if(!GameRules.IsValid||GlobalVars.CurTime<1)return;Start();}
            if(!Bots.AiEnabled)throw new InvalidOperationException("Native research AI byte went off");
            float duration=float.Parse(Environment.GetEnvironmentVariable("N5_NATIVE_BASELINE_SECONDS")??"600",System.Globalization.CultureInfo.InvariantCulture);
            if(GlobalVars.CurTime-start>=duration){Finish();Server.ExecuteCommand("quit");return;}
            foreach(var list in waves.Values)list.Clear();
            foreach(var entity in NativeCandidateInventory.For(NativeCandidateInventory.Trooper))
                if(CBaseEntity.FromHandle<CNPC_Trooper>(entity.EntityHandle) is{IsValid:true,IsAlive:true} troop)
                {var key=(troop.TeamNum,troop.Lane);if(!waves.TryGetValue(key,out var points))waves[key]=points=new();points.Add(troop.Position);}
            Span<float> v=stackalloc float[23];
            foreach(var a in actors)
            {
                if(GlobalVars.TickCount<a.NextContextTick)continue;
                a.NextContextTick=GlobalVars.TickCount+13; // same ~0.2s own-pose cadence as run14; outcome events unchanged.
                var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(a.Pawn);if(pawn is not{IsValid:true})continue;
                if(pawn.Controller is{} controller){a.Controller=controller.EntityHandle;a.Slot=controller.Slot;}
                if(!pawn.IsAlive&&a.Alive){a.Alive=false;Append(a,TraceRowType.Death,[]);}
                if(pawn.IsAlive&&!a.Alive){a.Alive=true;a.Life++;}
                var position=pawn.Position;var eye=pawn.EyeAngles;var brain=pawn.BotBrain;var enemy=brain?.Enemy;
                v.Clear();uint valid=0;
                v[0]=position.X;v[1]=position.Y;v[2]=position.Z;v[3]=eye.X;v[4]=eye.Y;v[5]=pawn.Health;v[6]=pawn.GetMaxHealth();valid=127;
                if(pawn.PlayerData is{} data){v[7]=data.LastHits;v[8]=data.Denies;valid|=3u<<7;}
                if(ApprovedGroundMovement.ClassifierReference.Guardian(a.Lane,a.Team) is{} own){v[9]=Vector3.Distance(position,own);valid|=1u<<9;}
                if(ApprovedGroundMovement.ClassifierReference.Guardian(a.Lane,a.Team==2?3:2) is{} tower){v[10]=Vector3.Distance(position,tower);valid|=1u<<10;}
                if(waves.TryGetValue((a.Team,a.Lane),out var points)&&points.Count!=0){float nearest=float.PositiveInfinity;foreach(var point in points)nearest=MathF.Min(nearest,Vector3.Distance(position,point));v[11]=nearest;valid|=1u<<11;}
                if(enemy is{IsValid:true}){var e=enemy.Position;v[12]=e.X;v[13]=e.Y;v[14]=e.Z;v[15]=Vector3.Distance(position,e);valid|=15u<<12;}
                var primary=pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.WeaponPrimary);
                if(primary?.Schema is Schema.CCitadel_Ability_PrimaryWeapon weapon){v[16]=weapon.m_iClip;v[17]=weapon.m_bInReload?1:0;valid|=3u<<16;}
                if(a.CommandTick==GlobalVars.TickCount){v[18]=(a.Buttons&(ulong)InputButton.Attack)!=0?1:0;valid|=1u<<18;}
                v[19]=pawn.IsAlive?1:0;v[20]=pawn.AbsVelocity.Length();v[21]=a.Team;v[22]=a.Lane;valid|=15u<<19;
                Append(a,TraceRowType.Context,v,valid,enemy?.EntityHandle??0);
                movement.Capture(pawn,a.Controller,a.Slot,a.Life,a.Team,a.Lane,"gameframe",simulating:simulating,firstTick:firstTick,lastTick:lastTick);
            }
            trace?.Flush();
        }
        catch(Exception error){Console.WriteLine("N5_NATIVE_RESEARCH_STOP "+error.GetType().Name+": "+error.Message);Finish();Server.ExecuteCommand("quit");}
    }
    // Read-only snapshots; a missing callback is Unknown, never no-fire.
    protected override void OnProcessUsercmdsCore(ProcessUsercmdsEvent e)
    {
        if(!Enabled||!started||ended)return;var a=actors.Find(a=>a.Slot==e.PlayerSlot);if(a==null)return;
        for(int i=0;i<e.Usercmds.Count;i++)
        {
            var command=e.Usercmds[i];
            if(command.Base?.ButtonsPb is{} buttons){a.CommandTick=PluginFrameCosts.MeasuredTick;a.Buttons=buttons.Buttonstate1;}
            if(NativeMovementCapture.Enabled&&CBaseEntity.FromHandle<CCitadelPlayerPawn>(a.Pawn) is{IsValid:true} pawn)
                movement.Capture(pawn,a.Controller,a.Slot,a.Life,a.Team,a.Lane,"usercmd_pre",NativeMovementCapture.Incoming(command),i,e.Usercmds.Count);
        }
    }
    protected override void OnAbilityAttemptCore(AbilityAttemptEvent e)
    {
        if(!Enabled||!started||ended||!NativeMovementCapture.Enabled)return;
        var a=actors.Find(a=>a.Slot==e.PlayerSlot);if(a==null)return;
        if(CBaseEntity.FromHandle<CCitadelPlayerPawn>(a.Pawn) is{IsValid:true} pawn)
            movement.Capture(pawn,a.Controller,a.Slot,a.Life,a.Team,a.Lane,"ability_pre",new{held=(ulong)e.HeldButtons,changed=(ulong)e.ChangedButtons,scroll=(ulong)e.ScrollButtons});
    }
    protected override void OnPawnHeroInitializedCore(CCitadelPlayerPawn pawn)
    {
        if(!Enabled||pawn.Controller is not{} controller)return;
        var a=actors.Find(a=>a.Controller!=0&&a.Controller==controller.EntityHandle);
        if(a!=null&&a.Pawn!=pawn.EntityHandle){a.Pawn=pawn.EntityHandle;a.Life++;a.Alive=true;}
    }
    private void Start()
    {
        if(Environment.GetEnvironmentVariable("N5_PROBE_AUTOSTART")!="0"||Environment.GetEnvironmentVariable("N5_LEASHING_SLICE")=="1")throw new InvalidOperationException("Research env must disable our autostart/controller");
        if(NativeMovementCapture.Enabled)throw new InvalidOperationException("Native C forbids heavy movement capture");
        if(NativeMovementCapture.Enabled&&string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("N5_NATIVE_MOVEMENT_FILE")))throw new InvalidOperationException("Movement capture output required");
        path=Environment.GetEnvironmentVariable("N5_NATIVE_BASELINE_FILE")??throw new InvalidOperationException("Research output required");trace=new(new NativeDecisionTraceSink(path));
        previousAi=Bots.AiEnabled;previousSolo=ConVar.Find("citadel_solo_bot_match")?.GetBool();
        Record("initial-ai-state",new{previousAi,previousSolo,policyActors=BotOwnership.Snapshot().Length});
        var variables=Server.EnumerateConVars();
        foreach(var name in Queries){var entry=variables.FirstOrDefault(v=>v.Name==name);Record("cvar-query",new{name,available=entry!=null,entry});}
        var births=new List<(LeashingSeat Seat,Vector3 Point)>();
        LaneGeometryCatalog.Update();
        if(!new[]{1,4,6}.All(LaneGeometryCatalog.Current.ContainsKey))throw new InvalidOperationException("Matched lane geometry missing");
        foreach(var seat in LeashingFixture.Seats)
        {
            var lane=LaneGeometryCatalog.Current[seat.Lane];
            var guardian=ApprovedGroundMovement.ClassifierReference.Guardian(seat.Lane,seat.Team)??throw new InvalidOperationException("Matched own guardian missing");
            var seed=LeashingFixture.LaneSpawn(lane,seat.Team,ApprovedGroundMovement.Pinned(seat.Lane),guardian);
            var point=Nav.GetNearestPoint(seed,maxDistance:500,hull:0);
            bool accepted=point.HasValue&&Vector3.Distance(point.Value,seed)<=50&&GroundHoldPolicy.Valid(lane.ProjectXY(point.Value,seat.Team).Progress,lane.ProjectXY(guardian,seat.Team).Progress);
            Record("matched-lane-snap",new{seat.Team,seat.Lane,seed,snapped=point,accepted,maximumPinnedSnapDisplacement=50,nativeSnapLimit=500,fixtureReference="run14 91e74d7 LeashingFixture lane birth; no subsequent utility orders"});
            if(!accepted)throw new InvalidOperationException("Matched lane snap/ground/own-side guard refused");
            births.Add((seat,point!.Value));
        }
        started=true;start=GlobalVars.CurTime;
        if(!Bots.SetAiEnabled(true)||!Bots.AiEnabled)throw new InvalidOperationException("Native AI enable refused");
        foreach(var birth in births)
        {
            var pawn=Bots.Add(Heroes.Inferno,birth.Seat.Team,birth.Point,BotDifficulty.Easy,assignLane:false)??throw new InvalidOperationException("Native birth failed");
            bool assigned=pawn.SetBotLane((LaneColor)birth.Seat.Lane);if(!assigned||pawn.TeamNum!=birth.Seat.Team)throw new InvalidOperationException("Native lane/team mismatch");
            actors.Add(new(){Pawn=pawn.EntityHandle,Controller=pawn.Controller?.EntityHandle??0,Slot=pawn.Controller?.Slot??-1,Team=birth.Seat.Team,Lane=birth.Seat.Lane});
            Record("native-fixture",new{handle=pawn.EntityHandle,birth.Seat.Team,birth.Seat.Lane,assigned,birth.Point,hero="Infernus",difficulty="Easy",policyInput=false});
        }
        started=true;start=GlobalVars.CurTime;
        Record("READY",new{actors=actors.Count,aiByte=Bots.AiEnabled,soloBotMatch=ConVar.Find("citadel_solo_bot_match")?.GetBool(),ourControl=false,scope="native-only research; no SetEnemy/SetSchedule/MoveTo/ApplyMovement/usercmd writes"});
    }
    protected override void OnModifierEventCore(ModifierEvent e)
    {
        if(!Enabled||!started||ended)return;
        if(e.Event is EModifierEvent.GunFired or EModifierEvent.BulletCreated or EModifierEvent.BulletHit)
        {var a=actors.Find(a=>a.Pawn==e.Caster?.EntityHandle);if(a!=null){Span<float> v=stackalloc float[1]{(float)e.Event};Append(a,TraceRowType.Shot,v,1,e.Target?.EntityHandle??0);}}
        if(e.Damage is{} damage&&damage.HealthLost>0)
        {Span<float> v=stackalloc float[3];foreach(var a in actors)if(a.Pawn==damage.Attacker?.EntityHandle||a.Pawn==damage.Victim?.EntityHandle){v[0]=damage.HealthLost;v[1]=damage.HealthBefore;v[2]=a.Pawn==damage.Attacker?.EntityHandle?1:0;Append(a,TraceRowType.Damage,v,7,damage.Victim?.EntityHandle??0);}}
    }
    private void Append(Actor a,TraceRowType type,ReadOnlySpan<float> values,uint valid=0,uint target=0)
    {
        var h=new TraceHeader(type,0,0,GlobalVars.TickCount,a.Pawn,a.Controller,a.Life,0,GameRules.GameClock,(uint)Math.Max(0,(GlobalVars.CurTime-start)*1000),target,0,0,0,0,0,0,valid,0,0,0,default,0,0,(uint)a.Team,0,0x80000000);
        trace?.Append(in h,values);
    }
    private void Finish()
    {
        if(ended)return;ended=true;if(trace==null)return;PluginFrameCosts.EndWindow();trace.Flush();Record("final",new{final=true,counters=trace.Counters,aiByte=Bots.AiEnabled,soloBotMatch=ConVar.Find("citadel_solo_bot_match")?.GetBool(),ourPolicyActors=BotOwnership.Snapshot().Length});
        Restore();EvidenceJournalWorker.DrainForQuit();
    }
    protected override void OnUnloadCore(){if(Enabled&&started&&!ended)Restore();}
    private void Restore()
    {
        if(!started||!GameRules.IsValid)return;
        // Restore only process-local native state; server exit never changes USER/live settings.
        try{Bots.SetAiEnabled(previousAi);if(previousSolo is{} solo&&ConVar.Find("citadel_solo_bot_match") is{} cvar&&cvar.GetBool()!=solo)cvar.SetBool(solo);Record("restored-ai-state",new{aiByte=Bots.AiEnabled,soloBotMatch=ConVar.Find("citadel_solo_bot_match")?.GetBool()});Console.WriteLine("N5_NATIVE_RESEARCH_RESTORE "+JsonSerializer.Serialize(new{aiByte=Bots.AiEnabled,soloBotMatch=ConVar.Find("citadel_solo_bot_match")?.GetBool()}));}catch(Exception error){Console.WriteLine("N5_NATIVE_RESEARCH_RESTORE_UNAVAILABLE "+error.GetType().Name);}
    }
}
