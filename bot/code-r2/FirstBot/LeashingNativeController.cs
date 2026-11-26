using System.Diagnostics;
using ActivityContext=MetaBot.Decision.Activities.ActivityContext;
using ActivityKind=MetaBot.Decision.Selection.ActivityKind;
using System.Numerics;
using System.Reflection;
using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Assessments;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Parameters;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Scheduling;
using MetaBot.Decision.Selection;
using MetaBot.Decision.Trace;
using MetaBot.Decision.Fixtures;
internal static partial class LeashingNativeController
{
    internal static readonly bool Enabled=Environment.GetEnvironmentVariable("N5_LEASHING_SLICE")=="1";
    internal static bool SimpleNativeAim=>Environment.GetEnvironmentVariable("N5_RUN6_NATIVE_AIM")=="1";
    internal static LeashCommand SimpleNativeAimTick(CCitadelPlayerPawn pawn)
    {
        if(!SimpleNativeAim)throw new InvalidOperationException("Explicit run6 research mode required");
        Register(pawn,4);var a=Actors[pawn.EntityHandle];Plan(a,pawn);a.Runner.Tick(Context(a),Channel.None);return a.Port.Command;
    }
    private const int ActivityTraceTermCount=LeashActivityScoring.TermCount+3; // Structure damage, wind-up and hot-stove responses.
    private sealed class Actor
    {
        internal readonly RouteJumpPulse JumpPulse=new();
        internal bool? LastFireReady;internal uint Handle,Controller,Life=1;internal int Team,Lane;internal JsonDocument Profile;
        internal readonly LeashScene Scene=new();internal readonly Belief Belief=new();internal readonly ActivityRunner Runner;
        internal readonly UtilitySelector Selector=new();internal readonly ParameterState Preview=new();
        internal readonly Dictionary<uint,ObservedEntity> Admitted=new(256);
        internal readonly List<CBaseEntity> Candidates=new(256);internal readonly List<Combatant> Combatants=new(256);internal readonly List<LeashTarget> Targets=new(64);
        internal readonly Vector3[] Proposals=new Vector3[8];internal readonly PositionCandidate[] Positions=new PositionCandidate[8];internal readonly PositionScore[] PositionTrace=new PositionScore[8];
        internal readonly float[] ActivityTerms=new float[3*ActivityTraceTermCount]; // schema IDs1001..1009
        internal readonly uint[] ActivityApproximate=new uint[3];
        internal readonly LeashHealthProfile HealthProfile;
        internal readonly StructureDangerProfile DangerProfile;
        internal readonly HotStoveProfile HotProfile;internal readonly HotStoveState HotStove;internal HotStoveView HotView;
        internal bool HotPending;internal uint HotLife=1;internal int HotTriggerTick=-1,HotResponseTick=-1;
        internal readonly List<StructureHazard> StructureHazards=new(32);
        internal readonly Dictionary<uint,float> SeenStompUntil=new(),VisibleWalkerAt=new();
        internal readonly StructureDangerTerms[] DangerTerms=new StructureDangerTerms[8];
        internal float LastStructureDamage=float.NegativeInfinity,StructureRetreatBonus,StructureIncomingBonus,StructureWindupBonus,StructureRouteCost;

        internal readonly ScoredOption[] Options=new ScoredOption[3];internal readonly OptionAssessment[] OptionTrace=new OptionAssessment[3];
        internal readonly LeashExecutionPort Port;internal readonly IActivity[] Activities;internal readonly CoupledMotor Motor;
        internal double LastPlanMs;internal long Snaps;
        internal uint NavLife;internal int BootstrapAttempts;internal bool BootstrapDone,BootstrapActive,NeedsJump;internal ActivityKind RouteActivity;
        internal float NextPlan,NextContext,NextPath,TargetAt,EnteredAt;internal uint Focus,LookFocus;internal PositionEstimate LastFace;internal NavPathFollower? Follower;internal Vector3 PathGoal;
        internal ActivityKind Activity=ActivityKind.LanePresence;internal ulong Decision;internal bool WasAlive=true;
        internal PositionEstimate OwnGuardian,EnemyGuardian,Wave,Home;internal Estimate Front;internal float Range=1100,Dps=80,Bullet=20;internal bool WeaponBound;
        internal Actor(JsonDocument profile,uint handle,string faultPath)
        {
            Profile=profile;Handle=handle;Scene.Actor=handle;var root=profile.RootElement;
            float Read(string key)=>root.GetProperty(key).GetSingle();
            var tw=root.GetProperty("targets");Scene.TargetWeights=new(tw.GetProperty("minion").GetSingle(),tw.GetProperty("tower").GetSingle(),tw.GetProperty("hero").GetSingle(),tw.GetProperty("lastHit").GetSingle(),tw.GetProperty("distancePenalty").GetSingle());
            Scene.TargetUtility=TargetUtilityProfile.Read(root.GetProperty("targetUtility"));
            HealthProfile=LeashHealthProfile.Read(root.GetProperty("activityHealth"));
            DangerProfile=StructureDangerProfile.Read(root.GetProperty("structureDanger"));
            HotProfile=HotStoveProfile.Read(root.GetProperty("hotStove"));HotStove=new(HotProfile);
            LinearParameterModel[] models=[new(LeashParameterSpecs.Standoff,Read("standoff"),0,0,0),new(LeashParameterSpecs.StepForwardDepth,Read("stepForwardDepth"),0,0,0),new(LeashParameterSpecs.Aggression,Read("aggression"),0,0,0),new(LeashParameterSpecs.DamageBudget(Read("damageOverrunScale")),0,0,0,Read("damageBudgetFraction"))];
            Port=new(Scene,models);Activities=[new LanePresence(Port),new PressureStructure(Port),new RetreatHeal(Port)];Runner=new(new ActivityFaultJournal(faultPath));
            using var bytes=new MemoryStream(System.Text.Encoding.UTF8.GetBytes(root.GetProperty("motor").GetRawText()));Motor=new(MotorProfile.Read(bytes),handle);
        }
    }
    private static readonly Dictionary<uint,Actor> Actors=new();
    private static readonly Dictionary<uint,(int Team,int Lane,uint Life)> Controllers=new();private static readonly WorkScheduler Scheduler=new(6);
    private static DecisionTraceWriter? Trace;private static string TracePath="";private static long Started;private static ulong Receipt;private static int PumpTick=-1;
    internal static void Register(CCitadelPlayerPawn pawn,int lane)
    {
        if(Actors.ContainsKey(pawn.EntityHandle))return;
        string name=pawn.TeamNum==2?"leash-cautious":"leash-aggressive";
        using var input=Assembly.GetExecutingAssembly().GetManifestResourceStream("MetaBot.Persona."+name)??throw new InvalidOperationException("Missing persona");
        TracePath=Environment.GetEnvironmentVariable("N5_LEASH_TRACE_FILE")??throw new InvalidOperationException("Leash trace path required");
        Trace??=new(new NativeDecisionTraceSink(TracePath));Started=Started==0?Stopwatch.GetTimestamp():Started;
        var actor=new Actor(JsonDocument.Parse(input),pawn.EntityHandle,TracePath+".faults.jsonl"){Team=pawn.TeamNum,Lane=lane,NextPlan=GlobalVars.CurTime+Actors.Count/32f,Home=PositionEstimate.From(new LeashingSeat(pawn.TeamNum,lane).BirthPoint,SourceId.PublicMap)};actor.Controller=pawn.Controller?.EntityHandle??0;
        if(Controllers.TryGetValue(actor.Controller,out var prior))actor.Life=prior.Life+1;
        Controllers[actor.Controller]=(actor.Team,lane,actor.Life);Actors.Add(pawn.EntityHandle,actor);
        Emit(actor,TraceRowType.Parameter,stackalloc float[1]{1},150); // Typed owned GunFired/BulletCreated observer enabled.
        Console.WriteLine("N5_LEASH_REGISTER "+JsonSerializer.Serialize(new{actor.Handle,actor.Team,actor.Lane,persona=name,hero="existing Infernus fixture",nativeAI=Bots.AiEnabled,scope="USER leashing, own policy on both teams; no ability/melee/buy execution"}));
        EmitStructureProfile(actor);
    }
    internal static bool TryControllerLane(uint controller,out int lane)
    {if(Controllers.TryGetValue(controller,out var known)){lane=known.Lane;return true;}lane=0;return false;}
    internal static void Deleted(uint handle)
    {
        if(Actors.Remove(handle,out var actor)){actor.Runner.Yield(Context(actor));Scheduler.Remove(handle);actor.Profile.Dispose();}
        Controllers.Remove(handle);
    }
    internal static void Reset()
    {foreach(var actor in Actors.Values){Scheduler.Remove(actor.Handle);actor.Profile.Dispose();}Actors.Clear();Controllers.Clear();Trace=null;Started=0;PumpTick=-1;LeashAiGuard.Reset();}
    private static Estimate K(float x)=>Estimate.From(x,SourceId.OwnNative);
    private static Estimate Prior(float x,float fraction=.25f)=>Estimate.From(x,SourceId.DeveloperPrior,MathF.Abs(x)*fraction,estimated:true);
    private static PositionEstimate OwnPosition(CCitadelPlayerPawn p)=>PositionEstimate.From(p.Position,SourceId.OwnNative);
    private static ActivityContext Context(Actor a)=>new(a.Handle,GlobalVars.TickCount,GlobalVars.CurTime,0,new(a.Activity,a.Focus,0),Channel.None);
    internal static void Pump()
    {
        if(!Enabled||!GlobalVars.IsValid||PumpTick==GlobalVars.TickCount)return;PumpTick=GlobalVars.TickCount;
        if(Bots.AiEnabled){foreach(var a in Actors.Values)a.Runner.Yield(Context(a));return;}
        foreach(var a in Actors.Values)
        {
            var current=CBaseEntity.FromHandle<CCitadelPlayerPawn>(a.Handle);
            if(current is{IsValid:true}&&!current.IsAlive&&a.WasAlive){Emit(a,TraceRowType.Death,[],reason:0);a.WasAlive=false;a.Runner.Yield(Context(a));}
            if(current is{IsValid:true,IsAlive:true}&&!a.WasAlive){a.WasAlive=true;a.Life++;Controllers[a.Controller]=(a.Team,a.Lane,a.Life);}
            if(GlobalVars.CurTime>=a.NextPlan){Scheduler.MarkDirty(a.Handle,DirtyReason.Scheduled,GlobalVars.TickCount);a.NextPlan=GlobalVars.CurTime+.2f;}
        }
        if(Scheduler.TryRun(GlobalVars.TickCount,true,out var work)&&Actors.TryGetValue(work.Actor,out var actor))
        {
            var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(actor.Handle);
            if(pawn is{IsValid:true,IsAlive:true}&&BotOwnership.IsInitialized(actor.Handle))try{long at=Stopwatch.GetTimestamp();Plan(actor,pawn);actor.LastPlanMs=Stopwatch.GetElapsedTime(at).TotalMilliseconds;}catch(Exception error){EvidenceJournalWorker.Invalidate("leash plan: "+error.GetType().Name);actor.Follower=null;}
        }
    }
    private static void Own(Actor a,CCitadelPlayerPawn pawn)
    {
        if(a.HotLife!=a.Life){a.HotLife=a.Life;a.HotStove.Clear();a.HotPending=false;a.HotTriggerTick=a.HotResponseTick=-1;}
        a.HotView=a.HotStove.Read(GlobalVars.CurTime,pawn.GetMaxHealth());
        a.Scene.Tick=GlobalVars.TickCount;a.Scene.Alive=pawn.IsAlive;a.Scene.Self=OwnPosition(pawn);a.Scene.Health=K(pawn.Health);a.Scene.MaximumHealth=K(pawn.GetMaxHealth());
        var primary=pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.WeaponPrimary);
        if(!a.WeaponBound&&primary is{IsValid:true}&&primary.Schema is Schema.CCitadel_Ability_PrimaryWeapon weapon&&weapon.VData is{} data)
            foreach(var pair in data.m_mapWeaponInfos)if(pair.Key=="primary")
            {var w=pair.Value;if(float.IsFinite(w.m_flRange)&&w.m_flRange>0)a.Range=w.m_flRange;if(float.IsFinite(w.m_flBulletDamage)&&w.m_flBulletDamage>0)a.Bullet=w.m_flBulletDamage;if(w.m_flCycleTime>0)a.Dps=a.Bullet*Math.Max(1,w.m_iBullets)/w.m_flCycleTime;a.WeaponBound=true;break;}
        a.Scene.WeaponDamage=Prior(a.Bullet);
    }
    private static void Plan(Actor a,CCitadelPlayerPawn pawn)
    {
        Own(a,pawn);a.Candidates.Clear();Vector3 self=pawn.Position;
        foreach(int category in new[]{NativeCandidateInventory.Guardian,NativeCandidateInventory.Walker,NativeCandidateInventory.Hero,NativeCandidateInventory.Trooper})
            foreach(var e in NativeCandidateInventory.For(category))if(e.IsValid&&e.EntityHandle!=a.Handle&&(category is NativeCandidateInventory.Guardian or NativeCandidateInventory.Walker||e.TeamNum==a.Team||Vector3.DistanceSquared(self,e.Position)<=2500*2500))a.Candidates.Add(e);
        var frame=PolicyPerception.Capture(pawn,a.Candidates,"leash-plan");var ownState=new OwnState(a.Scene.Health,a.Scene.MaximumHealth,default,default,default,Estimate.Divide(a.Scene.Health,a.Scene.MaximumHealth));
        var lease=a.Belief.Capture(frame,GlobalVars.TickCount,ownState);if(!lease.TryEntities(GlobalVars.TickCount,out var facts))return;
        var lane=LaneGeometryCatalog.Current[a.Lane];a.Front=default;a.Wave=default;a.Combatants.Clear();a.Targets.Clear();
        var admittedTroops=LanePositioning.Troops(frame);var grounded=WaveFrontDefinition.Grounded(admittedTroops,ApprovedGroundMovement.ClassifierReference).ToArray();var groundedHandles=grounded.Select(t=>t.Handle).ToHashSet();float front=float.NegativeInfinity;
        foreach(var t in grounded)if(t.Team==a.Team&&t.Lane==a.Lane)
        {float troopProgress=lane.ProjectXY(t.Position,a.Team).Progress;if(troopProgress>front){front=troopProgress;a.Wave=PositionEstimate.From(t.Position,SourceId.Admission);}}
        if(float.IsFinite(front))a.Front=Estimate.From(front,SourceId.Admission);
        foreach(var e in frame.AdmittedEntities)if(e.Kind=="Structure"&&e.Lane==a.Lane&&e.StructureRole=="guardian")
        {if(e.Team==a.Team)a.OwnGuardian=PositionEstimate.From(e.Position,SourceId.PublicMap);else a.EnemyGuardian=PositionEstimate.From(e.Position,SourceId.PublicMap);}
        a.Admitted.Clear();foreach(var e in frame.AdmittedEntities)a.Admitted[e.Handle]=e;
        RefreshStructureHazards(a,frame,pawn);
        foreach(ref readonly var fact in facts)
        {
            if(!fact.Position.HasValue||fact.Alive.TryValue(out float alive)&&alive==0)continue;
            var original=a.Admitted[fact.Handle];
            bool tower=fact.Kind==EntityKind.Structure,hero=fact.Kind==EntityKind.Hero,trooper=fact.Kind==EntityKind.Trooper;
            if(!tower&&!hero&&!trooper)continue;if(trooper&&!groundedHandles.Contains(fact.Handle))continue;if(tower&&original.StructureRole!="guardian"&&!(SimpleNativeAim&&original.StructureRole=="walker"))continue;
            float dps=tower?116:hero?a.Dps:25,range=tower?MathF.Max(1300,MathF.Max(original.StructureRange??0,StructureSafetyObserver.RuntimeGuardianRange()??0))+100:hero?a.Range:700;
            bool targetAdmitted=original.Fields.HasFlag(PolicyField.VisibleStructureTarget);
            bool? tanked=targetAdmitted?original.StructureTankedByFriendly:null,targetsSelf=targetAdmitted?original.StructureTargetsSelf:null;
            Estimate targetProbability=tower?tanked==true?K(0):targetsSelf==true?K(1):Prior(1,.5f):Prior(1,.25f); // conservative untanked guardian exposure prior; public range/DPS never become zero when aggro is withheld
            Estimate health=fact.Health.HasValue?fact.Health:fact.HealthFraction.TryValue(out float fraction)?Estimate.From(fraction*1000,SourceId.Assessment,fact.HealthFraction.Spread*1000,age:fact.HealthFraction.Age,estimated:true):Prior(hero?1000:200,.5f);
            a.Combatants.Add(new(fact.Handle,fact.Team,fact.Position,health,Prior(dps),Prior(range,.1f),hero?default:Estimate.From(1,SourceId.Admission),targetProbability));
            if(fact.Team!=a.Team&&a.Targets.Count<64&&(!SimpleNativeAim||trooper||tower&&original.StructureRole=="walker")&&LeashExecutionRules.InRange(pawn.EyePosition,fact.Position.Value,TeamKnowledge.ObserverRange))
            {
                var cls=tower?LeashTargetClass.Tower:hero?LeashTargetClass.Hero:LeashTargetClass.Minion;
                Estimate tank=tower?tanked==true?K(1):targetsSelf==true?K(0):default:default;
                var ttk=hero?Fields.RelativeTtk(a.Scene.Health,Prior(a.Dps),health,Prior(dps)):default;
                var individualThreat=Fields.At(self,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants).Slice(a.Combatants.Count-1,1),1,500).ExpectedDamage;
                a.Targets.Add(new(fact.Handle,cls,fact.Position,fact.Health,GlobalVars.TickCount,LeashExecutionRules.InRange(pawn.EyePosition,fact.Position.Value,a.Range),tank,true,RelativeTtk:ttk,LookThreat:individualThreat,SeenForLook:original.Fields.HasFlag(PolicyField.VisibleResources)));
            }
        }
        a.Scene.SetTargets(System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Targets));
        RefreshHotStove(a,pawn);
        var currentField=Fields.At(self,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
        a.Scene.Threat=currentField.UnknownThreats==0?currentField.ExpectedDamage:default; // partial admitted sums are not complete exposure
        var p=a.Profile.RootElement;float standoff=p.GetProperty("standoff").GetSingle();
        var behind=PositionAttractors.BehindFront(lane,a.Team,a.Front,K(standoff));
        if(behind.HasValue&&a.Wave.HasValue)behind=behind with {Value=new Vector3(behind.Value.X,behind.Value.Y,a.Wave.Value.Z)}; // admitted ground-wave level, not fitted transport height
        PositionEstimate reference=behind.HasValue?behind:a.OwnGuardian.HasValue?a.OwnGuardian:a.Scene.Self;
        Estimate progress=behind.HasValue?Estimate.From(lane.ProjectXY(behind.Value,a.Team).Progress,SourceId.Assessment):default;
        PositionAttractors.LaneCandidates(lane,a.Team,progress,self,200,a.Proposals);
        AddStructureEscapeProposals(a,self);AddHotStoveEscapeProposals(a,self);
        PreparePoints(a,pawn);a.Scene.LanePoint=ChoosePoint(a,pawn,reference);a.Scene.TowerPoint=ChoosePoint(a,pawn,a.EnemyGuardian.HasValue?a.EnemyGuardian:reference);
        float hp=Estimate.Divide(a.Scene.Health,a.Scene.MaximumHealth).TryValue(out float h)?h:0;
        a.Scene.RetreatPoint=ChoosePoint(a,pawn,a.Home.HasValue?a.Home:a.OwnGuardian.HasValue?a.OwnGuardian:a.Scene.Self,(1-hp)*(1-hp));
        var choices=new[]{ActivityKind.LanePresence,ActivityKind.PressureStructure,ActivityKind.RetreatHeal};
        // Health affects desirability and exposure cost, never candidate eligibility.
        for(int i=0;i<3;i++)
        {
            var point=i==0?a.Scene.LanePoint:i==1?a.Scene.TowerPoint:a.Scene.RetreatPoint;
            float value=point.Score.TryValue(out float v)?v:0;
            var target=LeashTargetSelection.Choose(a.Scene,choices[i]);
            // Target utility ranks shots; an unattractive distant shot is not a tax on walking to lane.
            float opportunity=i==1&&target.HasTarget&&target.Target.InPrimaryRange?target.Score:0; // Pressure only; local target ranking/fire remains unchanged
            var score=LeashActivityScoring.Score(value,opportunity,i==1&&a.Activity==ActivityKind.PressureStructure?a.Port.OverBudgetCost:K(0),
                a.Scene.Health,a.Scene.MaximumHealth,a.Scene.Threat,a.HealthProfile,new(choices[i],target.HasTarget?target.Target.Handle:0,0),
                a.Runner.Running?new(a.Activity,a.Focus,0):null,a.ActivityTerms.AsSpan(i*ActivityTraceTermCount,LeashActivityScoring.TermCount),out a.ActivityApproximate[i]);
            score=ScoreHotStoveResponse(a,i,ScoreStructureResponse(a,i,score));
            a.Options[i]=new(new(choices[i],target.HasTarget?target.Target.Handle:0,0),score);
        }
        var selected=a.Selector.Select(a.Options,a.OptionTrace,a.Runner.Running?new(a.Activity,a.Focus,0):null);
        bool changed=selected.Key.Kind!=a.Activity||!a.Runner.Running; a.Activity=selected.Key.Kind;
        // LOOK may follow a planning-admitted/last-seen point before self FOV is
        // acquired. It is never firing authority. Refresh from this actor's frame.
        a.Focus=selected.Key.Target; // Preserve activity identity/hysteresis; LOOK does not own the firing target.
        uint lookTarget=a.Activity==ActivityKind.RetreatHeal?LeashTargetSelection.ThreatToLookAt(a.Scene).Target.Handle:a.Focus;
        if(lookTarget!=0&&a.Admitted.TryGetValue(lookTarget,out var look)&&look.Fields.HasFlag(PolicyField.Position))
        {a.LookFocus=lookTarget;a.LastFace=PositionEstimate.From(look.Position,SourceId.Admission);a.TargetAt=frame.Time;}
        else{a.LookFocus=0;a.LastFace=default;}
        int index=a.Activity==ActivityKind.PressureStructure?1:a.Activity==ActivityKind.RetreatHeal?2:0;
        if(changed)a.EnteredAt=GlobalVars.CurTime;
        a.Runner.Select(a.Activities[index],selected.Key,Context(a),Channel.None);a.Decision++;
        EmitDecision(a,selected,changed);
        var selectedPoint=index==0?a.Scene.LanePoint:index==1?a.Scene.TowerPoint:a.Scene.RetreatPoint;
        Span<float> chain=stackalloc float[20]{a.Front.TryValue(out float fp)?1:0,fp,a.Wave.HasValue?1:0,a.Wave.Value.X,a.Wave.Value.Y,a.Wave.Value.Z,a.OwnGuardian.HasValue?1:0,a.OwnGuardian.Value.X,a.OwnGuardian.Value.Y,a.OwnGuardian.Value.Z,selectedPoint.Id,selectedPoint.Point.Value.X,selectedPoint.Point.Value.Y,selectedPoint.Point.Value.Z,behind.HasValue?1:0,behind.Value.X,behind.Value.Y,behind.Value.Z,a.HotView.Active?1:0,a.Follower!=null?1:0};
        Emit(a,TraceRowType.Parameter,chain,1431);
    }
    private static void PreparePoints(Actor a,CCitadelPlayerPawn pawn)
    {
        Span<float> snapDiagnostic=stackalloc float[8];
        for(int i=0;i<a.Proposals.Length;i++)
        {
            var proposed=a.Proposals[i];
            // Current point retains its native level; lane proposals use admitted ground-wave/public guardian Z.
            proposed.Z=i==0?pawn.Position.Z:a.Wave.HasValue?a.Wave.Value.Z:a.OwnGuardian.HasValue?a.OwnGuardian.Value.Z:proposed.Z;a.Snaps++;var snap=Nav.GetNearestPoint(proposed,maxDistance:250,hull:0);
            var point=snap is{} native?PositionEstimate.From(native,SourceId.NativeRouteSample,estimated:true):default;Vector3 at=point.HasValue?point.Value:proposed;
            if(snap is{} rawSnap&&Vector3.Distance(rawSnap,proposed)>250)
            {snapDiagnostic[0]=i;snapDiagnostic[1]=proposed.X;snapDiagnostic[2]=proposed.Y;snapDiagnostic[3]=proposed.Z;snapDiagnostic[4]=rawSnap.X;snapDiagnostic[5]=rawSnap.Y;snapDiagnostic[6]=rawSnap.Z;snapDiagnostic[7]=Vector3.Distance(rawSnap,proposed);Emit(a,TraceRowType.Parameter,snapDiagnostic,1432);}
            var fields=Fields.At(at,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
            a.DangerTerms[i]=ScoreStructurePoint(a,pawn.Position,at);
            a.Positions[i]=new(i,point,snap!=null,fields,default,Estimate.From(Vector3.Distance(pawn.Position,at),SourceId.Assessment));
            EmitStructurePoint(a,i,at);
        }
    }
    private static PositionChoice ChoosePoint(Actor a,CCitadelPlayerPawn pawn,PositionEstimate reference,float attractionWeight=1)
    {
        var p=a.Profile.RootElement.GetProperty("position");var weights=new PositionWeights(p.GetProperty("threat").GetSingle(),p.GetProperty("safety").GetSingle(),p.GetProperty("travel").GetSingle(),p.GetProperty("safetyFloor").GetSingle(),p.GetProperty("hysteresis").GetSingle());
        for(int i=0;i<a.Positions.Length;i++)
        {
            var candidate=a.Positions[i];Vector3 at=candidate.Point.HasValue?candidate.Point.Value:a.Proposals[i];
            Estimate attractor=reference.HasValue?Estimate.From(attractionWeight*(2*MathF.Exp(-Vector3.Distance(at,reference.Value)/500)+(Vector3.Distance(pawn.Position,reference.Value)-Vector3.Distance(at,reference.Value))*.002f),SourceId.DeveloperPrior,estimated:true):default;
            float structureCost=a.DangerTerms[i].Total+HotStoveCost.At(pawn.Position,at,a.HotView,a.HotProfile);
            attractor=attractor.TryValue(out float attraction)?Estimate.From(attraction-structureCost,SourceId.DeveloperPrior,estimated:true):Estimate.From(-structureCost,SourceId.DeveloperPrior,estimated:true);
            a.Positions[i]=candidate with {Attractor=attractor};
        }
        return PositionalScorer.Choose(a.Positions,a.PositionTrace,weights,new(UncertainPolicy.Neutral,100,50,0),new(UncertainPolicy.Neutral,0,1,2),currentPosition:a.Scene.Self);
    }
    internal static bool? FireReadyAtComposition(uint actor)=>Actors.TryGetValue(actor,out var a)?a.LastFireReady:null;
    internal static bool Apply(CCitadelPlayerPawn pawn,CCitadelUserCmdPB cmd)
    {
        if(!Enabled)return false;if(!Actors.TryGetValue(pawn.EntityHandle,out var a))return true;Own(a,pawn);
        if(!pawn.IsAlive){if(a.WasAlive){Emit(a,TraceRowType.Death,[],reason:0);a.WasAlive=false;}a.Runner.Yield(Context(a));return true;}a.WasAlive=true;
        a.LastFireReady=null;
        FiringLease proof=new(){AdmissionDenial=FireDenial.Invalid};
        if(a.LookFocus!=0&&CBaseEntity.FromHandle(a.LookFocus) is{IsValid:true} target)
        {
            var visible=PolicyPerception.CaptureFiring(pawn,target,out proof);
            a.LastFireReady=proof.AdmissionDenial is FireDenial.Invalid or FireDenial.OutsideObserverRange or FireDenial.OutsideFov or FireDenial.Deferred?null:proof.NativeReady;var seen=visible.AdmittedEntities.FirstOrDefault(e=>e.Handle==a.LookFocus);
            if(seen is{Alive:true})
            {
                var cls=seen.Kind=="Structure"?LeashTargetClass.Tower:seen.Kind=="Trooper"?LeashTargetClass.Minion:LeashTargetClass.Hero;
                var hp=seen.VisibleHealth is{} raw?Estimate.From(raw,SourceId.Admission):default;
                Span<LeashTarget> current=stackalloc LeashTarget[1];current[0]=new(a.LookFocus,cls,PositionEstimate.From(seen.Position,SourceId.Admission),hp,GlobalVars.TickCount,LeashExecutionRules.InRange(proof.Origin,proof.Endpoint,a.Range),seen.Fields.HasFlag(PolicyField.VisibleStructureTarget)?seen.StructureTankedByFriendly==true?K(1):seen.StructureTargetsSelf==true?K(0):default:default,true,SeenForLook:true);
                a.Scene.SetTargets(current);
                // The endpoint is native producer geometry, exposed for LOOK only
                // after its matching target passes this frame's perception boundary.
                a.LastFace=PositionEstimate.From(proof.Endpoint,SourceId.Admission);a.TargetAt=GlobalVars.CurTime;
            }
            else a.Scene.SetTargets([]);
        }
        else a.Scene.SetTargets([]);
        ReactHotStoveFromCopiedPoints(a,pawn);
        a.Runner.Tick(Context(a),Channel.None);var intent=a.Port.Command;
        // Losing self LOS revokes attacks immediately, but must not redirect the
        // motor to the stand point before reaction/turning can acquire the target.
        var face=a.LookFocus!=0&&a.LastFace.HasValue?PositionEstimate.From(a.LastFace.Value,SourceId.LastSeen,
            age:MathF.Max(0,GlobalVars.CurTime-a.TargetAt),precision:a.LastFace.Precision,estimated:true):intent.Face;
        // Run7 uses the retained 004 route follower on BOTH teams, never native MoveTo.
        Vector3 move=pawn.Position;
        if(intent.MoveRequested&&intent.Stand.HasValue&&!LeashAiGuard.Stopped)move=Walk(a,pawn,intent.Stand.Value);
        else{a.Follower=null;a.BootstrapActive=false;a.NeedsJump=false;}
        var motor=a.Motor.Apply(new(pawn.EntityHandle,a.LookFocus,GlobalVars.TickCount,GlobalVars.CurTime,GlobalVars.FrameTime,pawn.Position,pawn.EyePosition,pawn.EyeAngles.X,pawn.EyeAngles.Y,
            PositionEstimate.From(move,SourceId.OwnNative),face,intent.MoveRequested,intent.FireRequested));
        var b=cmd.Base!;b.Forwardmove=0;b.Leftmove=0;b.ButtonsPb!.Buttonstate1=0;b.ButtonsPb.Buttonstate2=0;b.ButtonsPb.Buttonstate3=0;
        // Projected axes and view come from the same custom motor output.
        b.Forwardmove=LeashAiGuard.Stopped?0:motor.Forward;b.Leftmove=LeashAiGuard.Stopped?0:motor.Left;
        b.Viewangles!.X=motor.Pitch;b.Viewangles.Y=motor.Yaw;
        var encoded=DirectionalInput.Encode(b.Forwardmove,b.Leftmove);
        b.Forwardmove=encoded.Forward;b.Leftmove=encoded.Left;
        bool currentIntent=intent.Actor==a.Handle&&intent.Tick==GlobalVars.TickCount;
        float routeYaw=motor.Yaw*MathF.PI/180;
        var worldMove=new Vector2(encoded.Forward*MathF.Cos(routeYaw)-encoded.Left*MathF.Sin(routeYaw),encoded.Forward*MathF.Sin(routeYaw)+encoded.Left*MathF.Cos(routeYaw));
        var waypoint=a.Follower?.Target;bool grounded=pawn.IsOnGround;
        bool toward=currentIntent&&intent.MoveRequested&&waypoint is{} next&&RouteJumpPulse.TowardWaypoint(worldMove,pawn.Position,next.Position);
        var jump=a.JumpPulse.Decide(a.Life,waypoint?.Position,a.NeedsJump,toward,grounded);
        ulong movement=encoded.Buttons|(jump.Press?(ulong)InputButton.Jump:0);
        Emit(a,TraceRowType.Parameter,stackalloc float[5]{jump.Press?1:0,(float)jump.Reason,grounded?1:0,toward?1:0,a.NeedsJump?1:0},153);
        var denial=proof.Denial(a.Handle,a.Focus,GlobalVars.TickCount,pawn.EyePosition,face.Value,currentIntent,
            intent.FireRequested&&intent.Target==a.Focus,motor.ReactionReady,aligned:true);
        // An angular tolerance does not establish a hit. Trace the exact outgoing view,
        // after our route movement and custom motor have finished composing it.
        if(denial==FireDenial.None)
            denial=CBaseEntity.FromHandle(a.Focus) is{IsValid:true} rayTarget
                ?LeashFiringAuthority.ValidateView(pawn,rayTarget,proof,new(b.Viewangles.X,b.Viewangles.Y,0),a.Range):FireDenial.Invalid;
        bool fire=!LeashAiGuard.Stopped&&intent.FireRequested&&denial==FireDenial.None&&proof.Allows(a.Handle,intent.Target,GlobalVars.TickCount,pawn.EyePosition,face.Value);
        ulong buttons=movement|(fire?(ulong)InputButton.Attack:0);
        b.ButtonsPb.Buttonstate1=buttons;b.ButtonsPb.Buttonstate2=buttons;b.ButtonsPb.Buttonstate3=0;
        // Cached planning range is a diagnostic proposal ONLY. Every Attack still
        // needs the fresh intent + exact current proof above, including on FOV loss.
        bool proposed=false;
        if(a.Activity!=ActivityKind.RetreatHeal&&a.Focus!=0&&proof.AdmissionDenial!=FireDenial.OutsideObserverRange)foreach(var plannedTarget in a.Targets)
            if(plannedTarget.Handle==a.Focus&&plannedTarget.InPrimaryRange&&LeashExecutionRules.InRange(pawn.EyePosition,plannedTarget.Position.Value,TeamKnowledge.ObserverRange)){proposed=true;break;}
        if(proposed||intent.FireRequested)Emit(a,TraceRowType.Shot,[],reason:(ushort)denial,flags:fire?1u:0);
        if(GlobalVars.CurTime>=a.NextContext){a.NextContext=GlobalVars.CurTime+.2f;EmitContext(a,pawn,motor,intent);}
        return true;
    }
    // Retained 004 bounded route follower, active for both teams in run7.
    private static Vector3 Walk(Actor a,CCitadelPlayerPawn pawn,Vector3 destination)
    {
        Vector3 self=pawn.Position;
        if(a.NavLife!=a.Life){a.NavLife=a.Life;a.BootstrapAttempts=0;a.BootstrapDone=false;a.BootstrapActive=false;a.Follower=null;a.NextPath=0;}
        bool changedActivity=a.RouteActivity!=a.Activity;
        bool changedGoal=Vector3.Distance(a.PathGoal,destination)>200;
        if(changedActivity||changedGoal)
        {
            if(a.Follower!=null)Emit(a,TraceRowType.Parameter,stackalloc float[9]{a.PathGoal.X,a.PathGoal.Y,a.PathGoal.Z,destination.X,destination.Y,destination.Z,a.BootstrapActive?1:0,changedActivity?1:0,changedGoal?1:0},1434);
            a.Follower=null;a.BootstrapActive=false;
        }
        a.RouteActivity=a.Activity;
        if(a.Follower?.IsFinished==true){a.Follower=null;a.BootstrapActive=false;}
        if(a.Follower==null&&GlobalVars.CurTime>=a.NextPath)
        {
            bool bootstrap=!a.BootstrapDone&&a.BootstrapAttempts<5&&Vector3.Distance(self,destination)>1000;
            var resolved=ApprovedGroundMovement.Resolve(a.Lane,destination);
            // Do not replace a team3 or home goal with the team2-only fallback pin.
            if(resolved.PinnedRetreat)resolved=new(destination,"policy-selected snapped goal; no team2 pin substitution",false);
            var leg=bootstrap?new ApprovedGroundMovement.Target(destination,"n2 23.24.28 per-life native bootstrap",false):ApprovedGroundMovement.ShortLeg(a.Lane,self,resolved);
            Vector3? from=Nav.GetNearestPoint(self,maxDistance:500,hull:0);
            Vector3? goal=leg is{} selected?Nav.GetNearestPoint(selected.Point,maxDistance:200,hull:0):null;
            int shortened=0;
            while(!bootstrap&&from is{} begin&&goal is{} finish&&!SnappedLegPolicy.WithinCap(begin,finish)&&shortened<3)
                goal=Nav.GetNearestPoint(SnappedLegPolicy.Shorten(begin,leg!.Value.Point,shortened++),maxDistance:200,hull:0);
            long at=Stopwatch.GetTimestamp();NavPath? path=null;string status="snap-fail";
            if(from is{} origin&&goal is{} endpoint)
            {
                try
                {
                    path=GlobalNav.FindPath(origin,endpoint,hull:0,allowPartial:false,bootstrap:bootstrap);
                    status=path!=null?"ok":GlobalNav.LastStatus=="admitted"?"path-fail":GlobalNav.LastStatus;
                }
                catch(Exception){status="path-fail";} // bounded failure/backoff; never abort other actors' composition
            }
            bool deferred=status is "frame-token-busy" or "retreat-priority-pending";
            if(!deferred){a.NextPath=GlobalVars.CurTime+(bootstrap?2:1);if(bootstrap)a.BootstrapAttempts++;}
            if(path!=null)
            {a.Follower=new(path,arriveRadius:25);a.PathGoal=destination;a.BootstrapActive=bootstrap;if(bootstrap)a.BootstrapDone=true;}
            int legs=0;
            if(path!=null)for(int i=1;i<path.Waypoints.Count;i++)legs+=(int)MathF.Ceiling(Vector3.Distance(path.Waypoints[i-1].Position,path.Waypoints[i].Position)/1000);
            if(!deferred)
            {
                // Existing typed trace channel; reason IDs documented in schema, no additional logging system.
                ushort reason=status=="ok"?(ushort)110:status=="snap-fail"?(ushort)111:status=="path-fail"?(ushort)112:(ushort)113;
                Span<float> values=stackalloc float[5]{a.BootstrapAttempts,legs,(float)Stopwatch.GetElapsedTime(at).TotalMilliseconds,bootstrap?1:0,path?.Length??0};
                Emit(a,TraceRowType.Parameter,values,reason);
            }
        }
        if(a.Follower?.Update(self) is not{} waypoint){a.NeedsJump=false;return self;}
        a.NeedsJump=a.Follower.ShouldJump(self);
        // Split long native straight segments into <=1000 movement legs; preserve native route order.
        var delta=waypoint-self;float distance=delta.Length();return distance>1000?self+delta/distance*1000:waypoint;
    }
    private static TraceHeader Header(Actor a,TraceRowType type,ushort reason=0,uint flags=0)=>new(type,a.Decision,0,GlobalVars.TickCount,a.Handle,a.Controller,a.Life,(uint)a.Port.Parameters.Epoch,GameRules.GameClock,(uint)Math.Max(0,Stopwatch.GetElapsedTime(Started).TotalMilliseconds),a.Focus,(ushort)a.Activity,0,0,0,0,reason,0,0,0,0,a.Port.Command.Stand.Value,0,0,(uint)a.Team,1,flags);
    private static void Emit(Actor a,TraceRowType type,ReadOnlySpan<float> values,ushort reason=0,uint flags=0)
    {var header=Header(a,type,reason,flags) with {Valid=values.Length==32?uint.MaxValue:(1u<<values.Length)-1};Trace?.Append(in header,values);}
    private static void EmitDecision(Actor a,SelectionResult choice,bool changed)
    {
        var begin=Header(a,TraceRowType.Begin) with {Total=3};Trace?.Append(in begin,[]);int recorded=0;
        for(int i=0;i<3;i++){var option=a.Options[i];var h=Header(a,TraceRowType.Candidate) with {Kind=(ushort)option.Key.Kind,Candidate=(ushort)i,Total=3,Score=option.Score.TryValue(out float value)?value:0,Flags=a.OptionTrace[i].Scored?1u:0,Reason=(ushort)a.OptionTrace[i].Reason,Valid=(1u<<ActivityTraceTermCount)-1,Approximate=a.ActivityApproximate[i]};if(Trace?.Append(in h,a.ActivityTerms.AsSpan(i*ActivityTraceTermCount,ActivityTraceTermCount))==true)recorded++;}
        ushort selected=0;for(ushort i=0;i<3;i++)if(a.Options[i].Key==choice.Key){selected=i;break;}
        var end=Header(a,TraceRowType.End) with {Selected=selected,Total=3,Recorded=(ushort)recorded,Kind=(ushort)choice.Key.Kind,Score=choice.Score,Flags=choice.Degraded?2u:0};Trace?.Append(in end,[]);
        if(changed)
        {
            var values=a.ActivityTerms.AsSpan(selected*ActivityTraceTermCount,ActivityTraceTermCount);Span<int> order=stackalloc int[10]{0,1,2,3,4,5,6,7,8,9};
            for(int i=0;i<3;i++)for(int j=i+1;j<order.Length;j++)if(MathF.Abs(values[order[j]])>MathF.Abs(values[order[i]]))(order[i],order[j])=(order[j],order[i]);
            Span<float> terms=stackalloc float[6]{values[order[0]],values[order[1]],values[order[2]],1001+order[0],1001+order[1],1001+order[2]};Emit(a,TraceRowType.Terms,terms);
        }
    }
    private static void EmitContext(Actor a,CCitadelPlayerPawn pawn,MotorOutput motor,LeashCommand intent)
    {
        Vector3 position=pawn.Position;
        Span<float> values=stackalloc float[32];uint valid=0;
        values[0]=pawn.Health;values[1]=pawn.GetMaxHealth();valid|=3;
        if(a.OwnGuardian.HasValue){values[2]=Vector3.Distance(position,a.OwnGuardian.Value);valid|=1u<<2;}if(a.Wave.HasValue){values[3]=Vector3.Distance(position,a.Wave.Value);valid|=1u<<3;}
        float closest=float.PositiveInfinity;foreach(var t in a.Targets)if(t.Class is LeashTargetClass.Hero or LeashTargetClass.Minion)closest=MathF.Min(closest,Vector3.Distance(position,t.Position.Value));if(float.IsFinite(closest)){values[4]=closest;valid|=1u<<4;}
        values[5]=pawn.EyeAngles.Y;valid|=1u<<5;
        if(intent.Face.HasValue){var d=intent.Face.Value-pawn.EyePosition;float yaw=MathF.Atan2(d.Y,d.X)*180/MathF.PI;float angle=(yaw-pawn.EyeAngles.Y+540)%360-180;values[6]=angle;valid|=1u<<6;}
        if(pawn.PlayerData is{} data){values[7]=data.LastHits;values[8]=data.Denies;valid|=3u<<7;SoulOriginTracker.LogLeashCounters(pawn.EntityHandle,position,data.LastHits,data.Denies);}
        if(a.Port.Parameters.TryRead((ushort)LeashParameterId.DamageBudget,GlobalVars.CurTime,out var budget))
        {if(budget.ConfirmedSpendLowerBound.TryValue(out float spent)){values[9]=spent;valid|=1u<<9;}if(budget.OverrunCost.TryValue(out float over)){values[10]=over;valid|=1u<<10;}}
        values[11]=GlobalVars.CurTime-a.EnteredAt;values[13]=(float)a.LastPlanMs;values[14]=500;valid|=(1u<<11)|(1u<<13)|(1u<<14);
        if(a.Scene.Threat.TryValue(out float expectedDamage)){values[12]=expectedDamage;valid|=1u<<12;}
        if(PositionEstimate.Finite(position)){values[15]=position.X;values[16]=position.Y;values[17]=position.Z;valid|=7u<<15;}
        if(intent.Stand.HasValue){values[18]=Vector3.Distance(position,intent.Stand.Value);valid|=1u<<18;}
        values[19]=a.Team;values[20]=motor.Forward;values[21]=motor.Left;values[22]=intent.MoveRequested?1:0;valid|=15u<<19;
        if(a.Follower?.Target is{} waypoint){values[23]=waypoint.Position.X;values[24]=waypoint.Position.Y;values[25]=waypoint.Position.Z;valid|=7u<<23;}
        values[26]=a.BootstrapActive?1:0;values[27]=a.HotView.DamageFractionPerSecond;values[28]=a.HotView.Active?1:0;values[29]=a.HotView.Overflow?1:0;valid|=15u<<26;
        if(float.IsFinite(a.HotView.TriggerAt)){values[30]=GlobalVars.CurTime-a.HotView.TriggerAt;valid|=1u<<30;}
        if(a.HotTriggerTick>=0&&a.HotResponseTick>=a.HotTriggerTick){values[31]=a.HotResponseTick-a.HotTriggerTick;valid|=1u<<31;}
        var h=Header(a,TraceRowType.Context,flags:(uint)intent.TargetClass<<8) with {Valid=valid,Approximate=a.Scene.Threat.Status==EstimateStatus.Estimated?1u<<12:0,Goal=intent.Stand.Value,Target=intent.Target};Trace?.Append(in h,values);
    }
    internal static void EndFrame()=>Trace?.Flush();
    internal static void Finish(){Trace?.Flush();if(Trace!=null)EvidenceJournalWorker.EnqueueTraceSummary(TracePath,Trace.Counters,true);}
    internal static void Damage(ModifierEvent e)
    {
        if(Enabled&&(e.Event is EModifierEvent.GunFired or EModifierEvent.BulletCreated)&&e.Caster is{} caster&&Actors.TryGetValue(caster.EntityHandle,out var shooter))
            Emit(shooter,TraceRowType.Parameter,[],e.Event==EModifierEvent.GunFired?(ushort)151:(ushort)152);
        ObserveStructureSignal(e);
        if(!Enabled||e.Event!=EModifierEvent.DamageTaken||e.Damage is not{} damage||damage.HealthLost<=0)return;
        uint victim=damage.Victim?.EntityHandle??0,attacker=damage.Attacker?.EntityHandle??0;
        if(Actors.TryGetValue(victim,out var own))
        {
            RecordStructureDamage(own,damage.Attacker);
            if(damage.Victim is CCitadelPlayerPawn hitPawn)RecordHotStoveDamage(own,hitPawn,damage.HealthLost);
            own.Port.Parameters.Consume(new(++Receipt,own.Port.Parameters.Epoch,victim,K(damage.HealthLost),DamageAttribution.UniqueCompatible));
            Span<float> incoming=stackalloc float[2]{damage.HealthLost,damage.HealthBefore};
            var h=Header(own,TraceRowType.Damage,flags:4) with {Target=attacker,Valid=3};Trace?.Append(in h,incoming);
        }
        if(Actors.TryGetValue(attacker,out var actor))
        {bool tower=damage.Victim?.Schema is Schema.CNPC_TrooperBoss;Span<float> values=stackalloc float[2]{damage.HealthLost,damage.HealthBefore};var h=Header(actor,TraceRowType.Damage,flags:tower?2u:0) with {Target=victim,Valid=3};Trace?.Append(in h,values);}
    }
}
