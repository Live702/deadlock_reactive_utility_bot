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
    private static Vector3 TargetPoint(CBaseEntity target)
    {int tick=GlobalVars.TickCount;if(!Targets.TryGet(tick,target.EntityHandle,out var point)){point=target.Position;Targets.Store(tick,target.EntityHandle,point);}return point;}
    private static SharedTraceBudget Budget=new();
    internal const float ObserverRange=2500,MaximumNativeAge=.25f;
    internal const int MaximumAlliesPerTarget=16;
    private static float _nextTransmitLog;
    internal static object Counters()=>new{observerViewCache=new{Views.Hits,Views.Misses,scope="exact simulation tick native producer facts; no admission lease reuse"},targetPointCache=new{Targets.Hits,Targets.Misses},globalLimit=SharedTraceBudget.GlobalLimit,Budget.GlobalUsed,sliceTime=float.IsFinite(Budget.SliceTime)?Budget.SliceTime:(float?)null,actorAllocation=Budget.ActorAllocation,actorLimit=SharedTraceBudget.ActorLimit,shares=Budget.Statistics(),MaximumAlliesPerTarget,ObserverRange,
        cache="per simulation tick by observer and target packed handles; diagnostic transmission never supplies visibility",
        nativeSignal="network-transmission evidence ONLY; never admits or hides; actual fog semantics and bot-slot delivery unverified"};
    internal static void Clear(){Views.Clear();Targets.Clear();Transmit.Clear();Tracked.Clear();Allies=[];AllySamples=[];_observerTick=-1;_alliesAt=-1;Budget=new();}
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
    private static VisibilityEvidence Check(uint actor,string consumer,CBaseEntity observer,CBaseEntity target,string source,bool recordNear=false)
    {
        float now=GlobalVars.CurTime;
        BeginBudget(now);
        if(!DeveloperPerception.Enabled) return new(Visibility.Unknown,now,"producer OFF; no policy admission");
        var view=View(observer);var eye=view.Eye;var angles=view.Angles;var targetPoint=TargetPoint(target);
        VisibilityEvidence Finish(VisibilityEvidence result,bool peripheral=false,bool cached=false)
        {
            if(recordNear)PolicyPerception.RecordNearObserver(actor,consumer,observer.EntityHandle,target.EntityHandle,eye,angles,targetPoint,result,peripheral,cached);
            return result;
        }
        if(Vector3.DistanceSquared(eye,targetPoint)>ObserverRange*ObserverRange)
            return Finish(new(Visibility.Hidden,now,source+"; outside developer observer range"));
        if(!view.Alive) return Finish(new(Visibility.Unknown,now,"dead or invalid observer"));
        var trooper=target.As<CNPC_Trooper>();
        bool? dormant=trooper?.IsDormant;
        if(dormant==true)return Finish(new(Visibility.Hidden,now,"native dormant trooper; no admission"));
        // Observer-based rule, independent of consumer/actor, preserves the
        // exact-tick observer/target LOS cache semantics across allied callers.
        bool peripheral=BotOwnership.IsInitialized(observer.EntityHandle) &&
            NearEnemyAwareness.Candidate(trooper!=null && NativeTargetFacts.Classify(target,observer.TeamNum)==TargetKind.Trooper && target.TeamNum!=observer.TeamNum,
                dormant,Vector3.DistanceSquared(observer.Position,targetPoint));
        VisibilityEvidence result;
        bool cached=Budget.TryCached(actor,consumer,observer.EntityHandle,target.EntityHandle,now,out result);
        if(!cached)
        {
            if(DeveloperPerception.FieldOfView is not {} fov) return Finish(new(Visibility.Unknown,now,"invalid developer FOV"));
            if(!peripheral && !VisibilityRules.InFieldOfView(eye,targetPoint,angles,fov))
                result=new(Visibility.Hidden,now,"outside developer FOV");
            else
            {
                if(!Budget.Spend(actor,consumer,now)) return Finish(new(Visibility.Unknown,now,"actor/consumer LOS trace share exhausted"),peripheral);
                result=DeveloperPerception.ObserveFrom(observer,eye,angles,target,targetPoint,peripheral);
            }
            Budget.Store(observer.EntityHandle,target.EntityHandle,now,result);
        }
        bool self=source=="self-LOS";
        return Finish(result with {Source=source+": "+result.Source,Fields=PolicyFields.Seen|(self?PolicyField.SelfLineOfFire:PolicyField.None),
            Observer=observer.EntityHandle,SelfLineOfFire=self && result.State==Visibility.Visible,Range=ObserverRange,Fov=peripheral?360:DeveloperPerception.FieldOfView},peripheral,cached);
    }
    internal static VisibilityEvidence ObserveAction(CCitadelPlayerPawn pawn,CBaseEntity target,string consumer)
        =>Check(pawn.EntityHandle,consumer,pawn,target,"self-LOS");
    internal static VisibilityEvidence Observe(CCitadelPlayerPawn pawn,CBaseEntity entity,ObservedEntity facts,string consumer)
    {
        float now=GlobalVars.CurTime;
        BeginBudget(now);
        if(!DeveloperPerception.Enabled) return new(Visibility.Unknown,now,"producer OFF; no policy admission");
        if(facts.Kind=="Structure") return new(Visibility.Visible,now,"map-public: public map/HUD knowledge, developer default; static range from boss VData",PolicyFields.MapPublic);
        if(entity.TeamNum==pawn.TeamNum && (entity.Is<CCitadelPlayerPawn>() || entity.Is<CNPC_Trooper>()))
            return new(Visibility.Visible,now,"team-known: minimap allies, USER-confirmed policy 2026.11.25",PolicyFields.TeamKnown);
        Tracked[entity.EntityHandle]=now;
        bool unknown=false;
        bool recordNear=consumer=="lane-command" && facts.Kind=="Trooper" && facts.Team!=pawn.TeamNum && Vector3.DistanceSquared(pawn.Position,facts.Position)<=600*600;
        var self=Check(pawn.EntityHandle,consumer,pawn,entity,"self-LOS",recordNear);
        if(self.State==Visibility.Visible) return self;
        unknown=self.State==Visibility.Unknown;
        if(now<_alliesAt || now-_alliesAt>.2f)
        {
            Allies=Entities.ByClass<CCitadelPlayerPawn>().Cast<CBaseEntity>().Concat(Entities.ByClass<CNPC_Trooper>()).ToArray();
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
                "ally-LOS: team-shared LOS union, developer default; NPC eye +50 and facing FOV provisional",recordNear);
            if(result.State==Visibility.Visible) return result;
            unknown|=result.State==Visibility.Unknown;
        }
        if(possible.Length>MaximumAlliesPerTarget) unknown=true;
        return new(unknown?Visibility.Unknown:Visibility.Hidden,now,"team-shared LOS union, developer default; no admitting observer; coverage bounded");
    }
}
