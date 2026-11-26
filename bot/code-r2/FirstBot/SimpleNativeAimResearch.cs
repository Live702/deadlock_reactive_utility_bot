using System.Diagnostics;
using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Trace;
using MetaBot.Model;
// USER-approved run6 ONLY: native perception exception; no claim of admission-compatible native shooting.
public sealed class SimpleNativeAimResearch:N5PluginBase
{
    public override string Name=>"SimpleNativeAimResearch";
    private static bool Enabled=>Environment.GetEnvironmentVariable("N5_RUN6_NATIVE_AIM")=="1";
    private readonly HashSet<uint> initialized=new();private uint pawnHandle,controller,life=1,chosen;private int slot=-1,commandTick=-1;
    private bool started,ended,settingsCaptured,previousAi,previousSolo;private float start,nextGuard,nextInventory,nextPath,nextContext;private string path="",inventory="";
    private readonly Dictionary<string,string> restore=new();private NavPathFollower? route;private Vector3 routeGoal;
    private Vector2 worldMove;private ulong commandCount,shots,kills,damageEvents;private readonly ValveAimResearchAdapter aim=new();private string targetStatus="";private long began;
    private DecisionTraceWriter? trace;private uint lastEnemy;private ulong requested,agreement,reselected,selectedTicks,selectedAgreement;private bool alive=true;
    private void Event(string kind,object data)=>EvidenceJournalWorker.Enqueue(path+".events.jsonl",JsonSerializer.Serialize(new{kind,time=GlobalVars.CurTime,scope="native-perception research run; USER-approved F17 exception; NEVER admission-compatible evidence",data}),"N5_RUN6 "+kind);
    protected override void OnPawnHeroInitializedCore(CCitadelPlayerPawn pawn)
    {if(!Enabled)return;initialized.Add(pawn.EntityHandle);if(pawn.Controller?.EntityHandle==controller&&controller!=0){if(pawnHandle!=pawn.EntityHandle){pawnHandle=pawn.EntityHandle;life++;}BotOwnership.Register(pawnHandle,true);}}
    protected override void OnGameFrameCore(bool simulating,bool firstTick,bool lastTick)
    {
        if(!Enabled||!simulating||ended)return;
        try
        {
            if(!started){if(!GameRules.IsValid||GlobalVars.CurTime<1)return;Start();}
            float duration=float.Parse(Environment.GetEnvironmentVariable("N5_RUN6_SECONDS")??"480",System.Globalization.CultureInfo.InvariantCulture);
            if(GlobalVars.CurTime-start>=duration){Finish();Server.ExecuteCommand("quit");return;}
            if(GlobalVars.CurTime>=nextGuard){Guard("periodic");nextGuard=GlobalVars.CurTime+30;}
            foreach(var e in NativeCandidateInventory.For(NativeCandidateInventory.Hero))if(e.IsValid&&e.TeamNum==3)throw new InvalidOperationException("Run6 forbids enemy heroes");
            var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(pawnHandle);if(pawn is not{IsValid:true}||!BotOwnership.IsInitialized(pawnHandle))return;
            if(pawn.Controller is{} c){slot=c.Slot;controller=c.EntityHandle;}
            if(!pawn.IsAlive){if(alive){alive=false;Append(TraceRowType.Death,[]);}worldMove=default;trace?.Flush();return;}alive=true;
            var intent=LeashingNativeController.SimpleNativeAimTick(pawn);chosen=intent.Target;
            var target=chosen==0?null:CBaseEntity.FromHandle(chosen);
            if(target!=null&&!AllowedTarget(target))throw new InvalidOperationException("Utility target outside trooper/Walker scope");
            // A missing utility choice grants native freedom in this F17 research probe.
            // Do not pass null to the original adapter: that explicitly clears Enemy.
            var brain=target==null?pawn.BotBrain:null;
            var freeEnemy=brain is{IsValid:true}?brain.Enemy?.EntityHandle:null;
            var receipt=target!=null?aim.TickTarget(pawn,target):new ValveAimResearchAdapter.TargetReceipt(
                "no-choice -> native free",GlobalVars.TickCount,GlobalVars.CurTime,pawnHandle,brain?.EntityHandle,
                null,freeEnemy,freeEnemy,null,null,null,false,null,"UNKNOWN: not read in native-free mode");
            uint before=receipt.EnemyBefore??0;lastEnemy=before;requested++;
            if(chosen!=0){selectedTicks++;if(receipt.DisagreesBefore==false)selectedAgreement++;}
            if(receipt.DisagreesBefore==false)agreement++;else if(receipt.DisagreesBefore==true){reselected++;Append(TraceRowType.Fault,[],reason:201,target:before);}
            Span<float> targetData=stackalloc float[5]{receipt.EnemyChangedTime??float.NaN,receipt.SetEnemyIssued?1:0,receipt.DisagreesBefore is{} db?db?1:0:float.NaN,receipt.DisagreesAfter is{} da?da?1:0:float.NaN,receipt.EnemyChangedBetweenSamples is{} dc?dc?1:0:float.NaN};
            Append(TraceRowType.Parameter,targetData,31,reason:210,target:receipt.EnemyAfter??0);
            if(targetStatus!=receipt.Status){targetStatus=receipt.Status;Event("target-receipt-status",receipt);}
            var self=pawn.Position;var desired=intent.Stand.HasValue?intent.Stand.Value:self;
            var next=Movement(pawn,desired,intent.MoveRequested);var delta=new Vector2(next.X-self.X,next.Y-self.Y);worldMove=delta.Length()>1?Vector2.Normalize(delta):default;
            commandTick=GlobalVars.TickCount;
            if(GlobalVars.CurTime>=nextInventory){nextInventory=GlobalVars.CurTime+1;Inventory(pawn);}
            if(GlobalVars.CurTime>=nextContext)
            {
                nextContext=GlobalVars.CurTime+.2f;var enemy=pawn.BotBrain?.Enemy;
                Span<float> v=stackalloc float[17]{self.X,self.Y,self.Z,pawn.EyeAngles.X,pawn.EyeAngles.Y,pawn.Health,pawn.GetMaxHealth(),Vector3.Distance(self,desired),worldMove.X,worldMove.Y,chosen,before,pawn.PlayerData?.LastHits??0,pawn.PlayerData?.Denies??0,(float)shots,(float)kills,(float)commandCount};
                Append(TraceRowType.Context,v,uint.MaxValue,target:chosen,goal:desired);
            }
            trace?.Flush();LeashingNativeController.EndFrame();
        }
        catch(Exception error){Console.WriteLine("N5_RUN6_STOP "+error.GetType().Name+": "+error.Message);Finish();Server.ExecuteCommand("quit");}
    }
    private static bool AllowedTarget(CBaseEntity? entity)
    {if(entity is not{IsValid:true}||entity.TeamNum!=3)return false;return entity.Schema is Schema.CNPC_Trooper or Schema.CNPC_Boss_Tier2;}
    private Vector3 Movement(CCitadelPlayerPawn pawn,Vector3 desired,bool requestedMove)
    {
        var self=pawn.Position;if(!requestedMove){route=null;return self;}
        if(route!=null&&Vector3.Distance(routeGoal,desired)>200)route=null;
        if((route==null||route.IsFinished)&&GlobalVars.CurTime>=nextPath)
        {
            nextPath=GlobalVars.CurTime+1;var destination=ApprovedGroundMovement.Resolve(4,desired);var leg=ApprovedGroundMovement.ShortLeg(4,self,destination);
            var from=Nav.GetNearestPoint(self,maxDistance:500,hull:0);var to=leg is{} l?Nav.GetNearestPoint(l.Point,maxDistance:200,hull:0):null;
            int shortened=0;while(from is{} a&&to is{} b&&!SnappedLegPolicy.WithinCap(a,b)&&shortened<3)to=Nav.GetNearestPoint(SnappedLegPolicy.Shorten(a,leg!.Value.Point,shortened++),maxDistance:200,hull:0);
            if(from is{} f&&to is{} t&&GlobalNav.FindPath(f,t,hull:0,allowPartial:false) is{} path){route=new(path,25);routeGoal=desired;}
        }
        return route?.Update(self)??self;
    }
    // Axes only, using THIS command's native yaw; preserve native view, never ApplyMovement.
    protected override void OnProcessUsercmdsCore(ProcessUsercmdsEvent e)
    {
        if(!Enabled||!started||ended||e.PlayerSlot!=slot||e.Paused)return;
        int tick=PluginFrameCosts.MeasuredTick;bool fresh=tick>=commandTick&&tick-commandTick<=2;
        Span<float> v=stackalloc float[6];
        foreach(var cmd in e.Usercmds)
        {
            commandCount++;var receipt=ValveAimResearchAdapter.ComposeNative(cmd,fresh?worldMove:Vector2.Zero);
            v[0]=receipt.NativeYaw??float.NaN;v[1]=receipt.ButtonsAfter1 is{} a1?a1:float.NaN;v[2]=receipt.ButtonsAfter2 is{} a2?a2:float.NaN;v[3]=receipt.ButtonsAfter3 is{} a3?a3:float.NaN;v[4]=receipt.MovementAxesWritten?1:0;v[5]=receipt.ButtonsBefore1.HasValue?1:0;
            // Preserve full-width native button states; the allowed after-mask fits exactly in float.
            ulong third=receipt.ButtonsBefore3??0;
            var h=new TraceHeader(TraceRowType.Parameter,receipt.ButtonsBefore1??0,receipt.ButtonsBefore2??0,tick,pawnHandle,controller,life,0,0,0,(uint)third,0,0,0,0,0,211,63,0,0,0,default,0,0,2,0,(uint)(third>>32));trace?.Append(in h,v);
        }
    }
    private void Start()
    {
        if(Environment.GetEnvironmentVariable("N5_PROBE_AUTOSTART")!="0"||LeashingNativeController.Enabled)throw new InvalidOperationException("Run6 must disable legacy autostart/controller");
        path=Environment.GetEnvironmentVariable("N5_RUN6_FILE")??throw new InvalidOperationException("Run6 journal required");trace=new(new NativeDecisionTraceSink(path));began=Stopwatch.GetTimestamp();
        SettingsReadback("originals");
        previousAi=Bots.AiEnabled;previousSolo=ConVar.Find("citadel_solo_bot_match")?.GetBool()??throw new InvalidOperationException("Solo cvar missing");
        settingsCaptured=true;
        if(previousSolo)throw new InvalidOperationException("Research requires solo off");
        foreach(string name in new[]{"citadel_bot_brain_stop_shooting_los_time"})
        {var c=ConVar.Find(name)??throw new InvalidOperationException(name+" missing");restore[name]=c.GetString();c.SetFloat(0);}
        if(ConVar.Find("citadel_bot_brain_disable_movement")?.GetBool()!=false)throw new InvalidOperationException("Global movement must remain enabled");
        Event("native-settings",new{previousAi,previousSolo,globalMovementDisabled=false,losGrace=0,scope="F17 exception; native retargeting disclosed"});
        Event("native-action-controls",new{matchingCvars=Server.EnumerateConVars().Where(c=>c.Name.Contains("bot")&&(c.Name.Contains("buy")||c.Name.Contains("purchas")||c.Name.Contains("upgrade"))).ToArray(),disableApplied=false,scope="inventory/UpgradeBits changes sampled and disclosed; no proven buying-disable control"});
        if(Server.MapName!="dl_midtown")throw new InvalidOperationException("Run6 requires sourced dl_midtown map");
        LaneGeometryCatalog.Update();StructureIdentityInventory.Prime();NativeCandidateInventory.Prime();
        var pin=ApprovedGroundMovement.Pinned(4);var spawn=Nav.GetNearestPoint(pin,maxDistance:500,hull:0);if(spawn==null||Vector3.Distance(pin,spawn.Value)>50)throw new InvalidOperationException("Approved mid birth snap refused");
        if(!Bots.SetAiEnabled(true)||!Bots.AiEnabled)throw new InvalidOperationException("Native AI enable refused");
        var pawn=Bots.Add(Heroes.Inferno,2,spawn.Value,BotDifficulty.Easy,assignLane:false)??throw new InvalidOperationException("Bot creation failed");pawnHandle=pawn.EntityHandle;controller=pawn.Controller?.EntityHandle??0;slot=pawn.Controller?.Slot??-1;
        if(!pawn.SetBotLane((LaneColor)4))throw new InvalidOperationException("Mid assignment refused");BotOwnership.Register(pawnHandle,initialized.Contains(pawnHandle));
        started=true;start=GlobalVars.CurTime;Guard("launch");SettingsReadback("READY");Event("READY",new{pawnHandle,controller,slot,actors=1,team=2,lane=4,spawn,hero="Infernus",movement="our ground-route executor",aimFire="Valve native; research exception"});
    }
    private void Guard(string stage)
    {
        bool ai=Bots.AiEnabled;bool? solo=ConVar.Find("citadel_solo_bot_match")?.GetBool();bool? disabled=ConVar.Find("citadel_bot_brain_disable_movement")?.GetBool();float? grace=ConVar.Find("citadel_bot_brain_stop_shooting_los_time")?.GetFloat();
        bool? attacks=ConVar.Find("citadel_bot_brain_disable_attacks")?.GetBool();int? gun=ConVar.Find("citadel_bot_brain_disable_gun_attacks")?.GetInt();int? schedule=ConVar.Find("citadel_bot_brain_force_schedule")?.GetInt();int? puppet=ConVar.Find("bot_puppet")?.GetInt();
        bool passed=GameRules.IsValid&&ai&&solo==false&&disabled==false&&grace==0&&attacks==false&&gun==0&&schedule==-1&&puppet==0;Event("research-guard",new{stage,aiByte=ai,soloBotMatch=solo,globalMovementDisabled=disabled,losGrace=grace,disableAttacks=attacks,disableGunAttacks=gun,forceSchedule=schedule,puppet,passed});if(!passed)throw new InvalidOperationException("Native-aim research guard refused");
    }
    private void SettingsReadback(string phase)
    {
        var names=new[]{"citadel_solo_bot_match","citadel_bot_brain_disable_movement","citadel_bot_brain_disable_attacks","citadel_bot_brain_disable_gun_attacks","citadel_bot_brain_stop_shooting_los_time","citadel_bot_brain_force_schedule","bot_puppet","citadel_bot_brain_enemy_reaction_time","citadel_bot_brain_aim_inaccuracy","citadel_default_bot_difficulty","bot_mimic","citadel_bot_attack_enemies","citadel_bot_shop","citadel_bot_use_ability","citadel_bot_use_item_ability","citadel_bot_melee","citadel_bot_parry","citadel_bot_shoot","citadel_bot_use_ability_rate","citadel_bot_use_ability_repeated","citadel_bot_team_sensing_tick_interval"};
        Event("settings-readback",new{phase,gameRulesValid=GameRules.IsValid,aiByte=Bots.AiEnabled,values=names.Select(name=>new{name,value=ConVar.Find(name)?.GetString(),status=ConVar.Find(name)==null?"UNKNOWN":"registered"}).ToArray()});
    }
    private void Inventory(CCitadelPlayerPawn pawn)
    {
        var data=pawn.AbilityComponent?.Abilities.Where(a=>a.IsValid).Select(a=>new{a.AbilityName,a.IsItem,a.UpgradeBits}).ToArray();string snapshot=JsonSerializer.Serialize(data);
        if(snapshot!=inventory){Event("native-inventory-upgrade-change",new{previous=inventory,current=snapshot,scope="observed state change, not complete purchase transaction attribution"});inventory=snapshot;}
    }
    protected override void OnModifierEventCore(ModifierEvent e)
    {
        if(!Enabled||!started||ended)return;
        if((e.Event is EModifierEvent.GunFired or EModifierEvent.BulletCreated or EModifierEvent.BulletHit) && e.Caster?.EntityHandle==pawnHandle)
        {if(e.Event==EModifierEvent.GunFired)shots++;var brain=CBaseEntity.FromHandle<CCitadelPlayerPawn>(pawnHandle)?.BotBrain;uint enemy=brain?.Enemy?.EntityHandle??0;lastEnemy=enemy;Span<float> v=stackalloc float[4]{(float)e.Event,enemy==chosen?1:0,e.Target?.EntityHandle==chosen?1:0,e.Target==null?0:1};Append(TraceRowType.Shot,v,15,target:e.Target?.EntityHandle??0);}
        if(e.Event==EModifierEvent.DamageTaken&&e.Damage is{} d&&d.HealthLost>0&&(d.Attacker?.EntityHandle==pawnHandle||d.Victim?.EntityHandle==pawnHandle))
        {damageEvents++;bool outgoing=d.Attacker?.EntityHandle==pawnHandle;bool kill=outgoing&&d.Victim?.Schema is Schema.CNPC_Trooper&&d.HealthBefore>0&&d.HealthLost>=d.HealthBefore;if(kill)kills++;Span<float> v=stackalloc float[4]{d.HealthLost,d.HealthBefore,outgoing?1:0,kill?1:0};Append(TraceRowType.Damage,v,15,target:d.Victim?.EntityHandle??0);}
    }
    private void Append(TraceRowType type,ReadOnlySpan<float> v,uint valid=0,ushort reason=0,uint target=0,Vector3 goal=default)
    {var h=new TraceHeader(type,chosen,lastEnemy,GlobalVars.TickCount,pawnHandle,controller,life,0,GameRules.GameClock,(uint)Math.Max(0,Stopwatch.GetElapsedTime(began).TotalMilliseconds),target,0,0,0,0,0,reason,valid,0,0,0,goal,0,0,2,0,0x80000000);trace?.Append(in h,v);}
    private void Finish()
    {
        if(ended)return;ended=true;if(trace==null)return;PluginFrameCosts.EndWindow();trace.Flush();LeashingNativeController.Finish();
        Event("final",new{final=true,counters=trace.Counters,requested,agreement,reselected,selectedTicks,selectedAgreement,shots,ourKills=kills,damageEvents,commandCount,scope="native LH counter separate from outgoing-damage kill attribution"});
        foreach(var pair in restore)ConVar.Find(pair.Key)?.SetString(pair.Value);if(settingsCaptured&&GameRules.IsValid)Bots.SetAiEnabled(previousAi);if(settingsCaptured)ConVar.Find("citadel_solo_bot_match")?.SetBool(previousSolo);SettingsReadback("restored");Event("restored",new{aiByte=Bots.AiEnabled,soloBotMatch=ConVar.Find("citadel_solo_bot_match")?.GetBool()});EvidenceJournalWorker.DrainForQuit();
    }
}
