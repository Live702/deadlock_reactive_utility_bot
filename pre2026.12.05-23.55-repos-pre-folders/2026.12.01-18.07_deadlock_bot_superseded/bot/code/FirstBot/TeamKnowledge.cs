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
    internal static (bool Alive,Vector3 Eye,Vector3 Angles) CopyOwnView(CCitadelPlayerPawn pawn)
    {return Views.TryGet(GlobalVars.TickCount,pawn.EntityHandle,out var v)?(v.Alive,v.Eye,v.Angles):(false,new Vector3(float.NaN),new Vector3(float.NaN));}
    private static Vector3 TargetPoint(CBaseEntity target)
    {int tick=GlobalVars.TickCount;if(!Targets.TryGet(tick,target.EntityHandle,out var point)){point=NativePlanningSight.TryBodyPoint(target,out var body)?body:new Vector3(float.NaN);Targets.Store(tick,target.EntityHandle,point);}return point;}
    // P5 (n2 21:55) diagnostic only: why the last Observe did not admit. Set by Check/Observe; never read by policy.
    [Flags] internal enum AdmissionReason { None=0,SelfRange=1,SelfFov=2,SelfBudget=4,SelfNoLos=8,SelfStale=16,AllyRange=32,AllyFov=64,AllyBudget=128,AllyNoLos=256,AllyStale=512,NoAllyInRange=1024,ObserverLimit=2048,Other=4096 }
    private enum CheckOutcome { Visible,Range,Fov,Budget,NoLos,Stale,Other }
    private static CheckOutcome _lastCheck;
    internal static AdmissionReason LastObserveReasons {get;private set;}
    private static AdmissionReason Bit(CheckOutcome o,bool self)=>o switch{
        CheckOutcome.Range=>self?AdmissionReason.SelfRange:AdmissionReason.AllyRange,CheckOutcome.Fov=>self?AdmissionReason.SelfFov:AdmissionReason.AllyFov,
        CheckOutcome.Budget=>self?AdmissionReason.SelfBudget:AdmissionReason.AllyBudget,CheckOutcome.NoLos=>self?AdmissionReason.SelfNoLos:AdmissionReason.AllyNoLos,
        CheckOutcome.Stale=>self?AdmissionReason.SelfStale:AdmissionReason.AllyStale,CheckOutcome.Visible=>AdmissionReason.None,_=>AdmissionReason.Other};
    internal static readonly bool AdmissionReceiptEnabled=Environment.GetEnvironmentVariable("N5_ADMISSION_RECEIPT")=="1";
    // P2 N5_TEAM_SIGHT_MEMORY (n2 22:01): positives only, per target per team, visibility only, <=16 ticks from observation.
    internal static readonly bool TeamSightMemoryEnabled=Environment.GetEnvironmentVariable("N5_TEAM_SIGHT_MEMORY")=="1";
    private static readonly TeamSightMemory Sight=new();
    internal static readonly bool TraceBudgetFollowsPlan=Environment.GetEnvironmentVariable("N5_TRACE_BUDGET_FOLLOWS_PLAN")=="1";
    private static SharedTraceBudget Budget=new(){FollowsPlan=TraceBudgetFollowsPlan};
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
    internal static object LeashPlanBudgetSummary()
    {
        var plan=Budget.Statistics().Where(s=>s.Consumer=="leash-plan").ToArray();
        long traces=plan.Sum(s=>s.NativeTraces),hits=plan.Sum(s=>s.CacheHits),capped=plan.Sum(s=>s.Capped);
        return new{consumer="leash-plan",traces,cacheHits=hits,capped,cappedShare=traces+hits+capped>0?(double)capped/(traces+hits+capped):(double?)null,
            followsPlan=Budget.FollowsPlan,teamSightMemory=TeamSightMemoryEnabled,teamSightStored=Sight.Stored,teamSightRecalls=Sight.Recalls,pooledPlanSlots=Budget.PooledSlots,planPoolEvents=Budget.PoolEvents,globalLimit=SharedTraceBudget.GlobalLimit,
            scope="per run; capped counts every refused Spend, including repeats on one target"};
    }
    internal static object Counters()=>new{targetIssues=Enum.GetValues<TargetIssue>().ToDictionary(x=>x.ToString(),x=>TargetIssues[(int)x]),policyInput=false,scope="target-dependent sensing workload diagnostics only",observerViewCache=new{Views.Hits,Views.Misses,scope="exact simulation tick native producer facts; no admission lease reuse"},targetPointCache=new{Targets.Hits,Targets.Misses},globalLimit=SharedTraceBudget.GlobalLimit,Budget.GlobalUsed,sliceTime=float.IsFinite(Budget.SliceTime)?Budget.SliceTime:(float?)null,actorAllocation=Budget.ActorAllocation,actorLimit=SharedTraceBudget.ActorLimit,traceBudgetFollowsPlan=Budget.FollowsPlan,teamSightMemory=TeamSightMemoryEnabled,teamSightStored=Sight.Stored,teamSightRecalls=Sight.Recalls,pooledPlanSlots=Budget.PooledSlots,planPoolEvents=Budget.PoolEvents,shares=Budget.Statistics(),MaximumAlliesPerTarget,ObserverRange,
        cache="per simulation tick by observer and target packed handles; diagnostic transmission never supplies visibility",
        nativeSignal="network-transmission evidence ONLY; never admits or hides; actual fog semantics and bot-slot delivery unverified"};
    internal static void Clear(){Array.Clear(TargetIssues);Views.Clear();Targets.Clear();Transmit.Clear();Tracked.Clear();Allies=[];AllySamples=[];_observerTick=-1;_alliesAt=-1;Budget=new(){FollowsPlan=TraceBudgetFollowsPlan};Sight.Clear();}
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
    // This tick's own-sight verdict for (observer, target), if one was traced or FOV-rejected; no trace is spent.
    internal static bool TryOwnSight(uint observer,uint target,out VisibilityEvidence result)
    {BeginBudget(GlobalVars.CurTime);return Budget.TryCached(observer,"leash-firing-reuse",observer,target,GlobalVars.CurTime,out result);}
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
        {_lastCheck=CheckOutcome.Range;return new(Visibility.Hidden,now,source+"; outside developer observer range");}
        if(!view.Alive){RecordTargetIssue(TargetIssue.NoObserver);return new(Visibility.Unknown,now,"dead or invalid observer");}
        VisibilityEvidence result;
        if(!Budget.TryCached(actor,consumer,observer.EntityHandle,target.EntityHandle,now,out result))
        {
            if(DeveloperPerception.FieldOfView is not {} fov){RecordTargetIssue(TargetIssue.InvalidObservation);return new(Visibility.Unknown,now,"invalid developer FOV");}
            if(!VisibilityRules.InFieldOfView(eye,targetPoint,angles,fov))
                result=new(Visibility.Hidden,now,"outside developer FOV");
            else
            {
                if(!Budget.Spend(actor,consumer,now)){RecordTargetIssue(TargetIssue.TraceBudgetExhausted);_lastCheck=CheckOutcome.Budget;return new(Visibility.Unknown,now,"actor/consumer LOS trace share exhausted");}
                result=DeveloperPerception.ObserveFrom(observer,eye,angles,target,targetPoint);
            }
            Budget.Store(observer.EntityHandle,target.EntityHandle,now,result);
        }
        if(!float.IsFinite(result.ObservedAt) || result.ObservedAt>now || now-result.ObservedAt>MaximumNativeAge)
        {
            RecordTargetIssue(TargetIssue.Stale);
            result=new(Visibility.Unknown,now,"stale sensing result; no policy admission");_lastCheck=CheckOutcome.Stale;
        }
        else if(AdmissionReceiptEnabled)_lastCheck=result.State==Visibility.Visible?CheckOutcome.Visible:result.State==Visibility.Hidden?(result.Source.Contains("outside developer FOV",StringComparison.Ordinal)?CheckOutcome.Fov:CheckOutcome.NoLos):CheckOutcome.Other;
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
        bool unknown=false;LastObserveReasons=AdmissionReason.None;
        _lastCheck=CheckOutcome.Other;var self=Check(pawn.EntityHandle,consumer,pawn,entity,"self-LOS");
        if(self.State==Visibility.Visible){if(TeamSightMemoryEnabled)Sight.Record(pawn.TeamNum,entity.EntityHandle,GlobalVars.TickCount,self);return self;}
        // P2: an own trace is always tried first (own line of fire stays fresh); a team positive <=16 ticks old then
        // stands in for the ally traces, as team visibility only.
        if(TeamSightMemoryEnabled&&Sight.TryRecall(pawn.TeamNum,entity.EntityHandle,GlobalVars.TickCount,out var recalled)){LastObserveReasons=AdmissionReason.None;return recalled;}
        LastObserveReasons|=Bit(_lastCheck,true);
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
        if(possible.Length==0)LastObserveReasons|=AdmissionReason.NoAllyInRange;
        foreach(var sample in possible.Take(MaximumAlliesPerTarget))
        {
            var ally=sample.Entity;_lastCheck=CheckOutcome.Other;
            var result=Check(pawn.EntityHandle,consumer,ally,entity,
                "ally-LOS: team-shared LOS union, developer default; NPC eye +50 and facing FOV provisional");
            if(result.State==Visibility.Visible){LastObserveReasons=AdmissionReason.None;if(TeamSightMemoryEnabled)Sight.Record(team,entity.EntityHandle,GlobalVars.TickCount,result);return result;}
            LastObserveReasons|=Bit(_lastCheck,false);
            unknown|=result.State==Visibility.Unknown;
        }
        if(possible.Length>MaximumAlliesPerTarget){unknown=true;RecordTargetIssue(TargetIssue.ObserverLimit);LastObserveReasons|=AdmissionReason.ObserverLimit;}
        return new(unknown?Visibility.Unknown:Visibility.Hidden,now,"team-shared LOS union, developer default; no admitting observer; coverage bounded");
    }
}
