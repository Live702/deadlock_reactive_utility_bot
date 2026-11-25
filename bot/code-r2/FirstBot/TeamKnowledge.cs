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
    private static SharedTraceBudget Budget=new();
    internal const float ObserverRange=2500,MaximumNativeAge=.25f;
    internal const int MaximumAlliesPerTarget=16;
    private static float _nextTransmitLog;
    internal static object Counters()=>new{globalLimit=SharedTraceBudget.GlobalLimit,Budget.GlobalUsed,sliceTime=float.IsFinite(Budget.SliceTime)?Budget.SliceTime:(float?)null,actorAllocation=Budget.ActorAllocation,actorLimit=SharedTraceBudget.ActorLimit,shares=Budget.Statistics(),MaximumAlliesPerTarget,ObserverRange,
        cache="per simulation tick by observer and target packed handles; diagnostic transmission never supplies visibility",
        nativeSignal="network-transmission evidence ONLY; never admits or hides; actual fog semantics and bot-slot delivery unverified"};
    internal static void Clear(){Transmit.Clear();Tracked.Clear();Allies=[];AllySamples=[];_observerTick=-1;_alliesAt=-1;Budget=new();}
    internal static void Remove(uint h)
    {_observerTick=-1;Tracked.Remove(h);foreach(var key in Transmit.Keys.Where(k=>k.Actor==h || k.Target==h).ToArray()) Transmit.Remove(key);}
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
    private static VisibilityEvidence Check(uint actor,string consumer,CBaseEntity observer,Vector3 eye,Vector3 angles,CBaseEntity target,string source)
    {
        float now=GlobalVars.CurTime;
        BeginBudget(now);
        if(!DeveloperPerception.Enabled) return new(Visibility.Unknown,now,"producer OFF; no policy admission");
        if(Vector3.DistanceSquared(eye,target.Position)>ObserverRange*ObserverRange)
            return new(Visibility.Hidden,now,source+"; outside developer observer range");
        if(!observer.IsValid || !observer.IsAlive) return new(Visibility.Unknown,now,"dead or invalid observer");
        VisibilityEvidence result;
        if(!Budget.TryCached(actor,consumer,observer.EntityHandle,target.EntityHandle,now,out result))
        {
            if(DeveloperPerception.FieldOfView is not {} fov) return new(Visibility.Unknown,now,"invalid developer FOV");
            if(!VisibilityRules.InFieldOfView(eye,target.Position,angles,fov))
                result=new(Visibility.Hidden,now,"outside developer FOV");
            else
            {
                if(!Budget.Spend(actor,consumer,now)) return new(Visibility.Unknown,now,"actor/consumer LOS trace share exhausted");
                result=DeveloperPerception.ObserveFrom(observer,eye,angles,target);
            }
            Budget.Store(observer.EntityHandle,target.EntityHandle,now,result);
        }
        bool self=source=="self-LOS";
        return result with {Source=source+": "+result.Source,Fields=PolicyFields.Seen|(self?PolicyField.SelfLineOfFire:PolicyField.None),
            Observer=observer.EntityHandle,SelfLineOfFire=self && result.State==Visibility.Visible,Range=ObserverRange,Fov=DeveloperPerception.FieldOfView};
    }
    internal static VisibilityEvidence ObserveAction(CCitadelPlayerPawn pawn,CBaseEntity target,string consumer)
        =>Check(pawn.EntityHandle,consumer,pawn,pawn.EyePosition,pawn.EyeAngles,target,"self-LOS");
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
        var self=Check(pawn.EntityHandle,consumer,pawn,pawn.EyePosition,pawn.EyeAngles,entity,"self-LOS");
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
        Vector3 targetPoint=entity.Position;int team=pawn.TeamNum;uint actor=pawn.EntityHandle;
        var possible=AllySamples.Where(a=>a.Entity.EntityHandle!=actor && a.Team==team &&
            Vector3.DistanceSquared(a.Position,targetPoint)<=ObserverRange*ObserverRange)
            .OrderBy(a=>Vector3.DistanceSquared(a.Position,targetPoint)).ToArray();
        foreach(var sample in possible.Take(MaximumAlliesPerTarget))
        {
            var ally=sample.Entity;
            var hero=ally.As<CCitadelPlayerPawn>();
            var result=Check(pawn.EntityHandle,consumer,ally,hero?.EyePosition??ally.Position+new Vector3(0,0,50),hero?.EyeAngles??ally.Rotation,entity,
                "ally-LOS: team-shared LOS union, developer default; NPC eye +50 and facing FOV provisional");
            if(result.State==Visibility.Visible) return result;
            unknown|=result.State==Visibility.Unknown;
        }
        if(possible.Length>MaximumAlliesPerTarget) unknown=true;
        return new(unknown?Visibility.Unknown:Visibility.Hidden,now,"team-shared LOS union, developer default; no admitting observer; coverage bounded");
    }
}
