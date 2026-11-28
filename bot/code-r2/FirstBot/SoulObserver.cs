using MetaBot.Model;
using System.Text.Json;
using System.Diagnostics;
using DeadworksManaged.Api;
using DeadworksManaged.Game;

// Full-server diagnostic observer. None of these records is admitted to policy automatically.
public sealed partial class SoulObserver : N5PluginBase
{
    public override string Name => "SoulObserver";
    private float _next;private CBaseEntity[] _candidates=[];
    private HashSet<uint> _seen = new();
    private static readonly string[] Designers=["citadel_item_punchable_gold","citadel_pickup_gold"];
    private static void Log(string kind,object data) => Console.WriteLine("N5_SOUL " +
        JsonSerializer.Serialize(new {time=GlobalVars.CurTime,kind,data,source="full-server-diagnostic-only"}));
    protected override void OnLoadCore(bool isReload) => Log("load",new {
        isReload, candidates=Designers, targetSelection="developer-default nearest admitted soul candidate; USER perception and pickup semantics pending",
        admissionMaxAge=SoulActuator.MaximumAdmissionAge,
        developerVisibility=new {enabled=DeveloperPerception.Enabled,authority=DeveloperPerception.Authority,fov=DeveloperPerception.FieldOfView},
        developerPhase=Environment.GetEnvironmentVariable("N5_BOT_PHASE")??"laning",
        phaseAuthority="developer default until strategic phase integration; not USER phase classification",
        originCorrelation=new {maximumDelay=SoulOriginTracker.MaximumDelay,maximumDistance=SoulOriginTracker.MaximumSeparation,authority="developer default; causal mapping unverified"},
        eventSchemaSource="GameTracking-Deadlock/e835dad025d2d4ec7ef126aa13863d1df25d726d/game/citadel/pak01_dir/resource/game.gameevents"
    });
    protected override void OnStartupServerCore() { _next=0;_candidates=[];_seen.Clear();_attribution.Clear();_counters.Clear();_nextCounters=0;SoulOriginTracker.Clear();SoulSelector.Clear(); }
    [Command("meta_visibility",Description="Toggle provisional developer visibility; changing config invalidates a mixed evidence run")]
    public void SetVisibility(Caller caller,bool enabled)
    {
        using var callbackCost=PluginFrameCosts.Measure(Name,"SetVisibility");
        if(caller.Player!=null) throw new CommandException("Use the dedicated server console.");
        DeveloperPerception.SetEnabled(enabled);
        Log("developer-config-changed",new {enabled,authority=DeveloperPerception.Authority,
            mixedEvidenceRunInvalidated=true,admissionsWithdrawn=!enabled});
        caller.Reply("Developer perception changed; treat this as a new configuration candidate.");
    }
    protected override void OnGameFrameCore(bool simulating,bool firstTick,bool lastTick)
    {
        if(LeashingNativeController.Enabled)return;
        if(!simulating || !GameRules.IsValid)return;
        if(GlobalVars.CurTime>=_next)Sample();
        SoulSelector.Select(_candidates);
    }
    private void Sample()
    {
        _next=PeriodicWorkSchedule.Next(GlobalVars.CurTime,.2f,.05f);
        var pass=Stopwatch.StartNew();
        SoulCommandTelemetry.Flush();
        var candidates=new List<CBaseEntity>();
        SampleCounters();
        var current=new HashSet<uint>();
        foreach (var name in Designers)
        foreach (var entity in Entities.ByDesignerName(name))
        {
            if (!entity.IsValid) continue;
            current.Add(entity.EntityHandle);
            candidates.Add(entity);
            SoulSelector.Observe(entity,!_seen.Contains(entity.EntityHandle));
            try
            {
                var fields=new Dictionary<string,object?> {
                    ["handle"]=entity.EntityHandle,["designer"]=name,["nativeClass"]=entity.Classname,
                    ["team"]=entity.TeamNum,["position"]=new {x=entity.Position.X,y=entity.Position.Y,z=entity.Position.Z},
                    ["originTrooper"]=null,["eligibleActor"]=null,["visibility"]="unknown",
                    ["attribution"]="unknown; disappearance is not collection"
                };
                if (entity.Schema is Schema.CCitadelItemPickup pickup)
                {
                    fields["onGround"]=pickup.m_bOnGround;
                    fields["currencyValue"]=pickup.m_nCurrencyValue;
                    fields["killingTeamRaw"]=pickup.m_nKillingTeamNumber;
                    fields["targetPlayer"]=pickup.m_hTargetPlayer?.Entity?.EntityHandle;
                }
                if (entity.Schema is Schema.CCitadelItemPunchableNeutralGold punchable)
                    fields["victimPlayer"]=punchable.m_hVictimPlayer?.Entity?.EntityHandle;
                if (entity.Schema is Schema.CCitadel_Pickup_Gold gold) fields["goldReward"]=gold.m_iGoldReward;
                ObserveCandidate(entity);
                Log(_seen.Contains(entity.EntityHandle)?"opportunity-sample":"opportunity-created",fields);
            }
            catch(Exception ex) { Log("observation-error",new {handle=entity.EntityHandle,error=ex.GetType().Name,ex.Message}); }
        }
        foreach(var handle in _seen.Except(current))
        {
            Log("opportunity-disappeared",new {handle,outcome="unknown; no claim of collection or expiry"});
            SoulSelector.Remove(handle);
        }
        _candidates=candidates.ToArray();
        _seen=current;
        Log("observer-pass-cost",new {elapsedMs=pass.Elapsed.TotalMilliseconds,candidateCount=current.Count,
            scope="two entity scans, observations, counters, provisional perception and selection; excludes this final cost line"});
    }
    private static int? Integer(GameEvent e,string key)
    { int value=e.GetInt(key,int.MinValue);return value==int.MinValue?null:value; }
    private static bool? Boolean(GameEvent e,string key)
    { bool a=e.GetBool(key,false),b=e.GetBool(key,true);return a==b?a:null; }
    // N5_SOUL_ORBS: missed orbs (nobody shot it in its window). Field names per game.gameevents are not verified here,
    // so every candidate key is logged raw; a missing key reads null.
    [GameEventHandler("currency_missed")]
    public HookResult Missed(GameEvent e)
    {
        if(!LeashingNativeController.SoulOrbsEnabled)return HookResult.Continue;
        using var callbackCost=PluginFrameCosts.Measure(Name,"Missed");
        int? orbIndex=Integer(e,"entindex_orb");
        Log("missed-event",new{actor=e.GetPlayerPawn("userid")?.EntityHandle,orbIndex,orbHandleAtEvent=orbIndex is {} j?CBaseEntity.FromIndex(j)?.EntityHandle:null,
            amount=Integer(e,"amount"),type=Integer(e,"type"),scope="raw currency_missed; earner/team attribution not established"});
        return HookResult.Continue;
    }
    [GameEventHandler("currency_claimed_display")]
    public HookResult Claimed(GameEvent e)
    {
        using var callbackCost=PluginFrameCosts.Measure(Name,"Claimed");
        int? playerIndex=Integer(e,"entindex_player"),orbIndex=Integer(e,"entindex_orb");
        uint? actor=playerIndex is {} player?CBaseEntity.FromIndex(player)?.EntityHandle:null;
        uint? current=orbIndex is {} orb?CBaseEntity.FromIndex(orb)?.EntityHandle:null;
        var raw=new MetaBot.Model.CurrencyObservation(e.Name,GlobalVars.CurTime,actor,current,orbIndex,Integer(e,"type"),Boolean(e,"is_denier"),null);
        Log("claimed-attribution",new {raw,attribution=_attribution.Record(raw)});
        Log("claimed-event",new {
            playerIndex,orbIndex,actor=playerIndex is {} i?CBaseEntity.FromIndex(i)?.EntityHandle:null,
            orbHandleAtEvent=orbIndex is {} j?CBaseEntity.FromIndex(j)?.EntityHandle:null,
            type=Integer(e,"type"),isDenier=Boolean(e,"is_denier"),millisecondTime=Integer(e,"millisecondTime"),
            position=new {x=e.GetFloat("pos_x",float.NaN).ToString("R"),y=e.GetFloat("pos_y",float.NaN).ToString("R"),z=e.GetFloat("pos_z",float.NaN).ToString("R")},
            attribution="raw event; entity indices may be absent/reused, causal pairing unverified"
        });
        return HookResult.Continue;
    }
}
