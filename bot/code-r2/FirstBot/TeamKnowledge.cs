using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.Model;
internal static class TeamKnowledge
{
    private sealed record Transmission(bool Visible,float Time);
    private static readonly Dictionary<(uint Actor,uint Target),Transmission> Transmit=new();
    private static readonly Dictionary<uint,float> Tracked=new();
    private static CBaseEntity[] Allies=[];
    // N5_TEAM_VISION_NATIVE (default OFF): troopers do not reveal; structures sense at native radii; damage reveals.
    internal static readonly bool NativeVisionEnabled=Environment.GetEnvironmentVariable("N5_TEAM_VISION_NATIVE")=="1";
    private sealed record StructureSample(uint Handle,int Team,Vector3 Position,string Role,bool PatronPhase2=false);
    private static StructureSample[] StructureSamples=[];
    private static readonly Dictionary<(int Team,uint Attacker),float> DamageReveals=new();
    // Called from the native pre-damage hook: an enemy hero that hit one of team T's heroes or structures.
    // n8 D: hit our hero 1 s, our NPC (troopers included; n2 A2) 2 s, our objective 1 s. Stored as "revealed until".
    internal static void RecordDamageReveal(int victimTeam,CBaseEntity? attacker,Bot.Perception.RevealVictim victim)
    {
        if(!NativeVisionEnabled||attacker is not{IsValid:true}||!attacker.Is<CCitadelPlayerPawn>()||attacker.TeamNum==victimTeam||victimTeam is not(2 or 3))return;
        float until=GlobalVars.CurTime+Bot.Perception.NativeTeamVision.RevealSeconds(victim);
        var key=(victimTeam,attacker.EntityHandle);
        if(!DamageReveals.TryGetValue(key,out float current)||until>current)DamageReveals[key]=until;
    }
    private static float _alliesAt=-1;
    private sealed record AllySample(CBaseEntity Entity,int Team,Vector3 Position);
    private static AllySample[] AllySamples=[];private static int _observerTick=-1;
    private sealed record ObserverView(bool Alive,Vector3 Eye,Vector3 Angles);
    private static readonly ExactTickCache<uint,ObserverView> Views=new();
    private static readonly ExactTickCache<uint,Vector3> Targets=new();
    private static ObserverView View(CBaseEntity observer)
    {
        int tick=GlobalVars.TickCount;uint handle=observer.EntityHandle;
        if(Views.TryGet(tick,handle,out var view))return view;
        if(!observer.IsValid || !observer.IsAlive)view=new(false,default,default);
        else
        {
            var hero=observer.As<CCitadelPlayerPawn>();
            view=new(true,hero?.EyePosition??observer.Position+new Vector3(0,0,50),hero?.EyeAngles??observer.Rotation);
        }
        Views.Store(tick,handle,view);return view;
    }
    internal static (bool Alive,Vector3 Eye,Vector3 Angles) CopyOwnView(CCitadelPlayerPawn pawn)
    {return Views.TryGet(GlobalVars.TickCount,pawn.EntityHandle,out var v)?(v.Alive,v.Eye,v.Angles):(false,new Vector3(float.NaN),new Vector3(float.NaN));}
    private static Vector3 TargetPoint(CBaseEntity target)
    {int tick=GlobalVars.TickCount;if(!Targets.TryGet(tick,target.EntityHandle,out var point)){point=NativePlanningSight.TryBodyPoint(target,out var body)?body:new Vector3(float.NaN);Targets.Store(tick,target.EntityHandle,point);}return point;}
    private static SharedTraceBudget Budget=new();
    private enum TargetIssue { TraceBudgetExhausted, ObserverLimit, NoObserver, InvalidObservation, Stale }
    private static readonly long[] TargetIssues=new long[Enum.GetValues<TargetIssue>().Length];
    private static void RecordTargetIssue(TargetIssue issue)=>TargetIssues[(int)issue]++;
    internal static void RecordObservationFailure()=>RecordTargetIssue(TargetIssue.InvalidObservation);
    internal static SensingStatus Sensing(CCitadelPlayerPawn pawn)
    {
        // No candidates, trace results, quota demand or target-relative ally counts enter this projection.
        float now=GlobalVars.CurTime;
        if(!pawn.IsValid || !pawn.IsAlive)return ObserverSensing.Evaluate(false,DeveloperPerception.Enabled,DeveloperPerception.FieldOfView!=null,now,now,MaximumNativeAge);
        var own=View(pawn);
        bool finite=Finite(own.Eye) && Finite(own.Angles);
        return ObserverSensing.Evaluate(own.Alive,DeveloperPerception.Enabled,finite && DeveloperPerception.FieldOfView!=null,now,now,MaximumNativeAge);
    }
    private static bool Finite(Vector3 p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
    internal const float ObserverRange=2500,MaximumNativeAge=.25f;
    internal const int MaximumAlliesPerTarget=16;
    private static float _nextTransmitLog;
    internal static object Counters()=>new{targetIssues=Enum.GetValues<TargetIssue>().ToDictionary(x=>x.ToString(),x=>TargetIssues[(int)x]),policyInput=false,scope="target-dependent sensing workload diagnostics only",observerViewCache=new{Views.Hits,Views.Misses,scope="exact simulation tick native producer facts; no admission lease reuse"},targetPointCache=new{Targets.Hits,Targets.Misses},globalLimit=SharedTraceBudget.GlobalLimit,Budget.GlobalUsed,sliceTime=float.IsFinite(Budget.SliceTime)?Budget.SliceTime:(float?)null,actorAllocation=Budget.ActorAllocation,actorLimit=SharedTraceBudget.ActorLimit,shares=Budget.Statistics(),MaximumAlliesPerTarget,ObserverRange,
        cache="per simulation tick by observer and target packed handles; diagnostic transmission never supplies visibility",
        nativeSignal="network-transmission evidence ONLY; never admits or hides; actual fog semantics and bot-slot delivery unverified"};
    internal static void Clear(){Array.Clear(TargetIssues);Views.Clear();Targets.Clear();Transmit.Clear();Tracked.Clear();Allies=[];AllySamples=[];_observerTick=-1;_alliesAt=-1;Budget=new();}
    internal static void Remove(uint h)
    {Views.Remove(h);Targets.Remove(h);_observerTick=-1;Tracked.Remove(h);foreach(var key in Transmit.Keys.Where(k=>k.Actor==h || k.Target==h).ToArray()) Transmit.Remove(key);}
    internal static void RecordTransmit(CheckTransmitEvent e)
    {
        var pawn=e.Player?.GetHeroPawn();
        if(pawn==null || !BotOwnership.Contains(pawn.EntityHandle)) return;
        var records=new List<object>();
        foreach(var pair in Tracked.ToArray())
        {
            var entity=CBaseEntity.FromHandle(pair.Key);
            if(entity==null || !entity.IsValid || GlobalVars.CurTime-pair.Value>5){Remove(pair.Key);continue;}
            if(entity.EntityIndex is >=0 and <16384)
            {
                bool transmitting=e.IsTransmitting(entity);
                Transmit[(pawn.EntityHandle,pair.Key)]=new(transmitting,GlobalVars.CurTime);
                records.Add(new{target=pair.Key,generation=pair.Key,transmitting});
            }
        }
        if(GlobalVars.CurTime>=_nextTransmitLog && records.Count>0)
        {
            _nextTransmitLog=GlobalVars.CurTime+1;
            Console.WriteLine("N5_NETWORK_TRANSMISSION_DIAGNOSTIC "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,actor=pawn.EntityHandle,
                records,source="network-transmission evidence; not fog visibility; never a policy admission"}));
        }
    }
    private static void BeginBudget(float now)
    {if(Budget.SliceTime!=now)Budget.BeginTick(now,BotOwnership.Snapshot().Where(BotOwnership.IsInitialized));}
    internal static bool SpendFiringTrace(uint actor)
    {if(LeashAiGuard.NativeAim)return false;BeginBudget(GlobalVars.CurTime);return Budget.Spend(actor,"leash-firing",GlobalVars.CurTime);}
    private static VisibilityEvidence Check(uint actor,string consumer,CBaseEntity observer,CBaseEntity target,string source)
    {
        float now=GlobalVars.CurTime;
        BeginBudget(now);
        if(consumer=="native-aim-utility-target"&&!LeashAiGuard.NativeAim)return new(Visibility.Unknown,now,"native target refresh unavailable on custom-firing seats");
        if(!DeveloperPerception.Enabled){return new(Visibility.Unknown,now,"producer OFF; no policy admission");}
        var view=View(observer);var eye=view.Eye;var angles=view.Angles;var targetPoint=TargetPoint(target);
        if(!Finite(eye)||!Finite(angles)||!Finite(targetPoint)){RecordTargetIssue(TargetIssue.InvalidObservation);return new(Visibility.Unknown,now,"invalid body/observer geometry; no policy admission");}
        if(Vector3.DistanceSquared(eye,targetPoint)>ObserverRange*ObserverRange)
            return new(Visibility.Hidden,now,source+"; outside developer observer range");
        if(!view.Alive){RecordTargetIssue(TargetIssue.NoObserver);return new(Visibility.Unknown,now,"dead or invalid observer");}
        VisibilityEvidence result;
        if(!Budget.TryCached(actor,consumer,observer.EntityHandle,target.EntityHandle,now,out result))
        {
            if(DeveloperPerception.FieldOfView is not {} fov){RecordTargetIssue(TargetIssue.InvalidObservation);return new(Visibility.Unknown,now,"invalid developer FOV");}
            if(!(NativeVisionEnabled&&Bot.Perception.NativeTeamVision.AnyDirection(Vector3.Distance(eye,targetPoint)))&&!VisibilityRules.InFieldOfView(eye,targetPoint,angles,fov))
                result=new(Visibility.Hidden,now,"outside developer FOV");
            else
            {
                if(!Budget.Spend(actor,consumer,now)){RecordTargetIssue(TargetIssue.TraceBudgetExhausted);return new(Visibility.Unknown,now,"actor/consumer LOS trace share exhausted");}
                result=DeveloperPerception.ObserveFrom(observer,eye,angles,target,targetPoint);
            }
            Budget.Store(observer.EntityHandle,target.EntityHandle,now,result);
        }
        if(!float.IsFinite(result.ObservedAt) || result.ObservedAt>now || now-result.ObservedAt>MaximumNativeAge)
        {
            RecordTargetIssue(TargetIssue.Stale);
            result=new(Visibility.Unknown,now,"stale sensing result; no policy admission");
        }
        if(result.State==Visibility.Unknown)RecordTargetIssue(TargetIssue.InvalidObservation);
        bool self=source=="self-LOS";
        return result with {Source=source+": "+result.Source,Fields=PolicyFields.Seen|(self?PolicyField.SelfLineOfFire:PolicyField.None),
            Observer=observer.EntityHandle,SelfLineOfFire=self && result.State==Visibility.Visible,Range=ObserverRange,Fov=DeveloperPerception.FieldOfView};
    }
    internal static VisibilityEvidence ObserveAction(CCitadelPlayerPawn pawn,CBaseEntity target,string consumer)
        =>Check(pawn.EntityHandle,consumer,pawn,target,"self-LOS");
    internal static VisibilityEvidence Observe(CCitadelPlayerPawn pawn,CBaseEntity entity,ObservedEntity facts,string consumer)
    {
        float now=GlobalVars.CurTime;
        BeginBudget(now);
        if(!DeveloperPerception.Enabled){return new(Visibility.Unknown,now,"producer OFF; no policy admission");}
        if(facts.Kind=="Structure") return new(Visibility.Visible,now,"map-public: public map/HUD knowledge, developer default; static range from boss VData",PolicyFields.MapPublic);
        if(entity.TeamNum==pawn.TeamNum && (entity.Is<CCitadelPlayerPawn>() || entity.Is<CNPC_Trooper>()))
            return new(Visibility.Visible,now,"team-known: minimap allies, USER-confirmed policy 2026.11.25",PolicyFields.TeamKnown);
        Tracked[entity.EntityHandle]=now;
        if(NativeVisionEnabled&&entity.TeamNum!=pawn.TeamNum&&entity.Is<CCitadelPlayerPawn>()&&entity.ModifierProp is{} mods)
        {
            // n8 E.1: state 74 forces visible; 33 / 34 / 218 hide.
            var verdict=Bot.Perception.NativeTeamVision.StateVerdict(mods.HasModifierState(EModifierState.VisibleToEnemy),mods.HasModifierState(EModifierState.Obscured),
                mods.HasModifierState(EModifierState.InvisibleToEnemy),mods.HasModifierState(EModifierState.InvisibleOnMinimap));
            if(verdict==true)return new(Visibility.Visible,now,"native modifier state VisibleToEnemy",PolicyFields.Seen,Observer:null);
            if(verdict==false)return new(Visibility.Hidden,now,"native modifier state hides it (Obscured / InvisibleToEnemy / InvisibleOnMinimap)");
        }
        bool unknown=false;
        var self=Check(pawn.EntityHandle,consumer,pawn,entity,"self-LOS");
        if(self.State==Visibility.Visible) return self;
        unknown=self.State==Visibility.Unknown;
        if(now<_alliesAt || now-_alliesAt>.2f)
        {
            Allies=NativeVisionEnabled
                // n8 18:57: lane troopers do NOT reveal.
                ?Entities.ByClass<CCitadelPlayerPawn>().Cast<CBaseEntity>().ToArray()
                :Entities.ByClass<CCitadelPlayerPawn>().Cast<CBaseEntity>().Concat(Entities.ByClass<CNPC_Trooper>()).ToArray();
            if(NativeVisionEnabled)
            {
                var list=new List<StructureSample>();
                // Existing structure inventory (categories 0 Guardian, 1 Walker, 3 Patron); no new entity scan.
                foreach(var (category,role) in new[]{(0,"guardian"),(1,"walker"),(2,"barrack"),(3,"patron")})
                    foreach(var e in StructureIdentityInventory.For(category))if(e.IsValid&&e.IsAlive)
                        list.Add(new(e.EntityHandle,e.TeamNum,e.Position,role,e.Schema is DeadworksManaged.Game.Schema.CNPC_Boss_Tier3 t3&&t3.m_ePhase==DeadworksManaged.Game.Schema.ETier3Phase_t.ETier3Phase_Phase2));
                StructureSamples=list.ToArray();
                foreach(var stale in DamageReveals.Where(x=>now-x.Value>8).Select(x=>x.Key).ToArray())DamageReveals.Remove(stale);
            }
            _alliesAt=now;_observerTick=-1;
        }
        // Cache producer-side native ally facts only within this exact simulation tick.
        // This is not a PolicyFrame and never extends an admission lease.
        if(_observerTick!=GlobalVars.TickCount)
        {
            AllySamples=Allies.Where(a=>a.IsValid && a.IsAlive).Select(a=>new AllySample(a,a.TeamNum,a.Position)).ToArray();
            _observerTick=GlobalVars.TickCount;
        }
        Vector3 targetPoint=TargetPoint(entity);int team=pawn.TeamNum;uint actor=pawn.EntityHandle;
        var possible=AllySamples.Where(a=>a.Entity.EntityHandle!=actor && a.Team==team &&
            Vector3.DistanceSquared(a.Position,targetPoint)<=ObserverRange*ObserverRange)
            .OrderBy(a=>Vector3.DistanceSquared(a.Position,targetPoint)).ToArray();
        foreach(var sample in possible.Take(MaximumAlliesPerTarget))
        {
            var ally=sample.Entity;
            var result=Check(pawn.EntityHandle,consumer,ally,entity,
                "ally-LOS: team-shared LOS union, developer default; NPC eye +50 and facing FOV provisional");
            if(result.State==Visibility.Visible) return result;
            unknown|=result.State==Visibility.Unknown;
        }
        if(possible.Length>MaximumAlliesPerTarget){unknown=true;RecordTargetIssue(TargetIssue.ObserverLimit);}
        if(NativeVisionEnabled)
        {
            // Damage reveal (n8: 1-2 s), then structure sensing at native radii (radius-only; LOS not decoded).
            if(DamageReveals.TryGetValue((team,entity.EntityHandle),out float until)&&Bot.Perception.NativeTeamVision.DamageRevealed(until,now))
                return new(Visibility.Visible,now,"native damage reveal: hit our hero (1 s), NPC (2 s) or objective (1 s)",PolicyFields.Seen,Observer:null);
            foreach(var s in StructureSamples)
                if(s.Team==team&&Bot.Perception.NativeTeamVision.StructureSenses(s.Role,Vector3.Distance(s.Position,targetPoint),s.PatronPhase2))
                    return new(Visibility.Visible,now,"native structure sensing: our "+s.Role+" within its radius",PolicyFields.Seen,Observer:s.Handle);
        }
        return new(unknown?Visibility.Unknown:Visibility.Hidden,now,"team-shared LOS union, developer default; no admitting observer; coverage bounded");
    }
}
