using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;

// Native adapter: admitted scalar copies -> utility -> one chosen native route.
// Legacy wave walls/anticipation are not executed in PROTO mode.
internal static class ProtoUtilityController
{
    internal static readonly bool Enabled=Environment.GetEnvironmentVariable("N5_PROTO")=="1";
    private static ProtoProfile? Loaded;
    private static ProtoProfile Profile=>Loaded??=LoadProfile();
    private sealed class State
    {
        internal readonly ProtoEntity[] Entities=new ProtoEntity[256],Memory=new ProtoEntity[64];
        internal readonly float[] SeenAt=new float[64];
        internal readonly ProtoCandidate[] Candidates=new ProtoCandidate[16];
        internal float NextPlan,RepathAt,NextLog,TargetSince;
        internal Vector3 Goal,Look;internal Vector3? FailedGoal,FailedFrom;internal string RouteStatus="not-requested";internal bool HasGoal;
        internal ProtoFacing Facing;internal bool HeldFire;internal uint? Target;internal NavPathFollower? Route;
        internal ProtoDecision Decision;internal string Phase="laning";
        internal int MemoryCount;
    }
    private static readonly Dictionary<uint,State> Actors=new();
    private static readonly EAbilitySlot[] Signatures=[EAbilitySlot.Signature1,EAbilitySlot.Signature2,EAbilitySlot.Signature3,EAbilitySlot.Signature4];
    internal static void Clear()=>Actors.Clear();
    internal static void Remove(uint actor)=>Actors.Remove(actor);
    private static ProtoProfile LoadProfile()
    {
        var p=ProtoProfile.Read(typeof(ProtoUtilityController).Assembly.GetManifestResourceStream("MetaBot.ProtoProfile")!);
        if(p.Planning.RadialSamples<1 || p.Planning.RadialSamples>10 || p.Model.OwnDps<=0 || p.Model.SafetyEpsilon<=0)throw new InvalidOperationException("Invalid prototype profile");
        Console.WriteLine("N5_PROTO_PROFILE "+JsonSerializer.Serialize(new{utc=DateTime.UtcNow,name=p.Name,p.Authority,p.NotInFirstCut}));
        return p;
    }
    private static float Readiness(CCitadelPlayerPawn pawn)
    {
        int available=0,ready=0;var component=pawn.AbilityComponent;
        if(component==null)return Profile.Model.UnknownReadiness;
        foreach(var slot in Signatures)
        {
            var a=component.GetAbilityBySlot(slot);if(a is not{IsValid:true,IsUnlocked:true})continue;
            available++;if(!a.IsOnCooldown && !a.IsChanneling && (a.MaxCharges<=0 || a.RemainingCharges>0))ready++;
        }
        return available==0?Profile.Model.UnknownReadiness:(float)ready/available;
    }
    private static object Point(Vector3 p)=>new{x=p.X,y=p.Y,z=p.Z};
    private static object Vector(Vector2 p)=>new{x=p.X,y=p.Y};
    private static void Report(CCitadelPlayerPawn pawn,State state,float now,string reason)
    {
        var d=state.Decision;
        var terms=new[]{new{name="near-wave/lane",value=d.LaneValue},new{name="attack opportunity",value=d.Opportunity},new{name="relative TTK threat/readiness risk",value=-d.ThreatCost},new{name="observed route failure",value=-d.ExecutionCost}};
        Array.Sort(terms,static(a,b)=>MathF.Abs(b.value).CompareTo(MathF.Abs(a.value)));
        string payload=JsonSerializer.Serialize(new{utc=DateTime.UtcNow,matchTime=GameRules.GameClock,simulationTime=now,tick=GlobalVars.TickCount,
            actor=pawn.EntityHandle,profile=Profile.Name,phase=state.Phase,reason,chosenPoint=Point(d.Point),d.Action,d.Target,d.Utility,
            threat=Vector(d.Threat),safety=Vector(d.Safety),d.Ratio,topTerms=terms[..3],routeComplete=state.Route!=null,routeStatus=state.RouteStatus,
            uncertainty=new{classDps="profile estimate",relativeFarm="unknown; multiplier1 in this cut",health="admitted live HP/max when available; profile prior otherwise"},
            scope="developer prototype utility; behaviour observed, SME acceptance; candidates native-snapped, chosen route validated separately"});
        string? path=Environment.GetEnvironmentVariable("N5_PROTO_LOG_FILE");
        if(path!=null)EvidenceJournalWorker.Enqueue(path,payload,"N5_PROTO_PLAN "+JsonSerializer.Serialize(new{tick=GlobalVars.TickCount,actor=pawn.EntityHandle}));
        else Console.WriteLine("N5_PROTO_PLAN "+payload);
    }
    private static void Plan(CCitadelPlayerPawn pawn,State state,int lane,LaneGeometry geometry,float now)
    {
        var frame=PolicyPerception.Capture(pawn,LaningController.Candidates(pawn),"lane-command");
        var phase=PhaseController.Observe(frame);state.Phase=phase.Phase;
        var self=frame.Self.Position;int team=frame.Self.Team,n=0;float front=float.NegativeInfinity;
        foreach(var e in frame.AdmittedEntities)
            if(e.Kind=="Trooper" && e.Team==team && e.Alive==true && e.Dormant==false && e.Lane==lane &&
                ApprovedGroundMovement.ClassifierReference.RailDistance(lane,e.Position)>Profile.Model.RailRadius)
                front=MathF.Max(front,geometry.ProjectXY(e.Position,team).Progress);
        float body=0;int bodyCount=0;
        foreach(var e in frame.AdmittedEntities)
        {
            if(n==state.Entities.Length)break;
            if(e.Alive!=true || e.Dormant==true || e.Handle==pawn.EntityHandle)continue;
            bool trooper=e.Kind=="Trooper";
            if(trooper && ApprovedGroundMovement.ClassifierReference.RailDistance(e.Lane??lane,e.Position)<=Profile.Model.RailRadius)continue;
            bool visibleHealth=e.Fields.HasFlag(PolicyField.VisibleHealth);
            state.Entities[n++]=new(e.Handle,e.Team,e.Kind,e.Position,visibleHealth?e.VisibleHealth:null,e.StructureRange,MaximumHealth:visibleHealth?e.VisibleMaximumHealth:null);
            if(trooper && e.Team==team && e.Lane==lane)
            {
                float progress=geometry.ProjectXY(e.Position,team).Progress;
                if(progress>=front-Profile.Model.WaveBodyBand){body+=progress;bodyCount++;}
            }
        }
        // Memory contains only copied previously admitted enemy-hero facts.
        for(int i=0;i<state.MemoryCount;i++)
        {
            var old=state.Memory[i];bool seen=false;
            for(int j=0;j<n;j++)if(state.Entities[j].Handle==old.Handle){seen=true;break;}
            float age=now-state.SeenAt[i];
            if(!seen && age>=0 && age<=Profile.Model.MemoryMaximumSeconds && n<state.Entities.Length)
                state.Entities[n++]=old with{Current=false,MemoryWeight=MathF.Exp(-age/Profile.Model.MemorySeconds)};
        }
        foreach(var e in frame.AdmittedEntities)
        {
            if(e.Kind!="EnemyHero" || e.Alive!=true)continue;
            int slot=-1;for(int i=0;i<state.MemoryCount;i++)if(state.Memory[i].Handle==e.Handle){slot=i;break;}
            if(slot<0 && state.MemoryCount<state.Memory.Length)slot=state.MemoryCount++;
            if(slot<0)continue;
            state.Memory[slot]=new(e.Handle,e.Team,e.Kind,e.Position,e.Fields.HasFlag(PolicyField.VisibleHealth)?e.VisibleHealth:null);
            state.SeenAt[slot]=now;
        }
        Vector3 wave=bodyCount>0?geometry.AtProgress(MathF.Max(0,body/bodyCount-Profile.Model.WaveBehind),team):ApprovedGroundMovement.Pinned(lane);
        int count=0,previous=-1;
        void Candidate(Vector3 seed,bool cached=false)
        {
            if(count>=state.Candidates.Length)return;
            var snap=Nav.GetNearestPoint(seed,maxDistance:Profile.Planning.NavSnapDistance,hull:0);if(snap==null)return;
            if(cached)previous=count;
            float penalty=state.FailedGoal is{} failed && state.FailedFrom is{} from &&
                Vector3.DistanceSquared(from,self)<Profile.Planning.GoalChangeDistance*Profile.Planning.GoalChangeDistance &&
                Vector3.DistanceSquared(failed,snap.Value)<Profile.Planning.GoalChangeDistance*Profile.Planning.GoalChangeDistance?Profile.Planning.FailedRoutePenalty:0;
            state.Candidates[count++]=new(snap.Value,geometry.ProjectXY(snap.Value,team).LateralDistance,penalty);
        }
        if(state.HasGoal)Candidate(state.Goal,true);
        Candidate(self);
        for(int i=0;i<Profile.Planning.RadialSamples;i++)
        {
            float angle=2*MathF.PI*i/Profile.Planning.RadialSamples;
            Candidate(self+new Vector3(MathF.Cos(angle),MathF.Sin(angle),0)*Profile.Planning.CandidateRadius);
        }
        float ownProgress=geometry.ProjectXY(self,team).Progress;
        Candidate(geometry.AtProgress(Math.Clamp(ownProgress+Profile.Planning.CandidateRadius,0,geometry.Length),team));
        Candidate(geometry.AtProgress(Math.Clamp(ownProgress-Profile.Planning.CandidateRadius,0,geometry.Length),team));
        Candidate(wave);
        if(count==0){state.Route=null;state.Target=null;return;}
        float? observedRange=CombatController.PrimaryRange(pawn);
        float range=observedRange??Profile.Planning.RangeFallback;
        Combat028Producer.FacingObservation(pawn,frame,observedRange,state.Phase,lane);
        var context=new ProtoContext(team,MathF.Max(0,GameRules.GameClock),state.Phase,pawn.Health,pawn.GetMaxHealth(),Readiness(pawn),range,wave);
        var decision=ProtoUtility.Choose(in context,state.Entities.AsSpan(0,n),state.Candidates.AsSpan(0,count),Profile,previous);
        bool changed=!state.HasGoal || Vector3.DistanceSquared(decision.Point,state.Goal)>Profile.Planning.GoalChangeDistance*Profile.Planning.GoalChangeDistance || decision.Target!=state.Target;
        if(decision.Target!=state.Target)state.TargetSince=now;
        state.Decision=decision;state.Goal=decision.Point;state.HasGoal=true;state.Target=decision.Target;
        state.Look=geometry.AtProgress(Math.Clamp(ownProgress+Profile.Planning.MaximumLeg,0,geometry.Length),team);
        float nearest=float.PositiveInfinity;
        foreach(var e in frame.AdmittedEntities)
        {
            if(e.Team==team || e.Alive!=true || e.Kind is not("Trooper" or "EnemyHero"))continue;
            float distance=Vector3.DistanceSquared(self,e.Position);
            if(e.Handle==state.Target){state.Look=e.Position;break;}
            if(distance<nearest){nearest=distance;state.Look=e.Position;}
        }
        if(changed || now>=state.RepathAt)
        {
            state.RepathAt=now+Profile.Planning.RepathSeconds;
            var delta=state.Goal-self;
            var end=Nav.GetNearestPoint(delta.Length()>Profile.Planning.MaximumLeg?self+Vector3.Normalize(delta)*Profile.Planning.MaximumLeg:state.Goal,maxDistance:Profile.Planning.NavSnapDistance,hull:0);
            var start=Nav.GetNearestPoint(self,maxDistance:Profile.Planning.NavSnapDistance,hull:0);
            if(start!=null && end!=null)
            {
                for(int attempt=0;attempt<3 && end is{} endpoint && !SnappedLegPolicy.WithinCap(start.Value,endpoint);attempt++)
                    end=end is{} point?Nav.GetNearestPoint(SnappedLegPolicy.Shorten(start.Value,point,attempt),maxDistance:Profile.Planning.NavSnapDistance,hull:0):null;
                var path=end==null || !SnappedLegPolicy.WithinCap(start.Value,end.Value)?null:GlobalNav.FindPath(start.Value,end.Value,hull:0,allowPartial:false);
                state.Route=path==null?null:new(path,arriveRadius:Profile.Planning.WaypointRadius);
                state.RouteStatus=path==null?GlobalNav.LastStatus:"complete";
                if(path==null){state.FailedGoal=state.Goal;state.FailedFrom=self;}
            }
            else state.Route=null;
        }
        if(changed || now>=state.NextLog){state.NextLog=now+Profile.Planning.ReportSeconds;Report(pawn,state,now,changed?"choice-changed":"periodic");}
    }
    internal static bool Apply(CCitadelPlayerPawn pawn,CCitadelUserCmdPB command)
    {
        if(!Enabled)return false;
        if(!Actors.TryGetValue(pawn.EntityHandle,out var state))Actors[pawn.EntityHandle]=state=new();
        if(Bots.AiEnabled || !pawn.IsAlive){Bots.SetMoveInput(command,pawn,pawn.Position);return true;}
        int lane=NativeBotLane.Read(pawn)??-1;
        if(!LaneGeometryCatalog.Current.TryGetValue(lane,out var geometry)){Bots.SetMoveInput(command,pawn,pawn.Position);return true;}
        float now=GlobalVars.CurTime;
        if(now>=state.NextPlan && PolicyPerception.TryPlanActor(pawn.EntityHandle))
        {
            state.NextPlan=now+Profile.Planning.PeriodSeconds;
            Plan(pawn,state,lane,geometry,now);
        }
        var next=state.Route?.Update(pawn.Position);
        Bots.SetMoveInput(command,pawn,next??pawn.Position,lookAt:state.Look);
        var cmd=command.Base!;var buttons=cmd.ButtonsPb!;buttons.Buttonstate1&=~(ulong)InputButton.Attack;
        bool firing=false;Vector3 aimPoint=state.Look;
        if(state.Target is{} target && CBaseEntity.FromHandle(target) is{IsValid:true} live)
        {
            var shot=PolicyPerception.Capture(pawn,[live],"combat-command",true);
            ObservedEntity? admitted=null;foreach(var e in shot.AdmittedEntities)if(e.Handle==target){admitted=e;break;}
            float range=CombatController.PrimaryRange(pawn)??Profile.Planning.RangeFallback;
            if(admitted is{Kind:"Trooper",Alive:true,SelfLineOfFire:true} && admitted.Team!=shot.Self.Team && PolicyPerception.Use(shot,"combat-command",target) &&
                Vector3.DistanceSquared(pawn.EyePosition,admitted.Position)<=range*range)
            {
                aimPoint=admitted.Position;
                if(pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.WeaponPrimary)?.Schema is Schema.CCitadel_Ability_PrimaryWeapon weapon)
                {
                    firing=weapon.m_iClip>0 && !weapon.m_bInReload && now-state.TargetSince>=Profile.Execution.ReactionDelaySeconds;
                    if(weapon.m_iClip<=0 && !weapon.m_bInReload)buttons.Buttonstate1|=(ulong)InputButton.Reload;
                    if(firing)Combat028Producer.PrepareAppliedInput(pawn,live,aimPoint,PluginFrameCosts.MeasuredTick,range);
                }
            }
        }
        if(firing)buttons.Buttonstate1|=(ulong)InputButton.Attack;
        var desired=Aim.At(pawn.EyePosition,aimPoint,cmd.Viewangles!.Y,cmd.Forwardmove,cmd.Leftmove);
        float desiredYaw=desired.Yaw+(firing?MathF.Sin(now)*Profile.Execution.AimErrorDegrees:0);
        var view=state.Facing.Apply(now,pawn.EyeAngles,firing?desired.Pitch:0,desiredYaw,cmd.Viewangles.Y,cmd.Forwardmove,cmd.Leftmove,Profile);
        cmd.Forwardmove=view.Forward;cmd.Leftmove=view.Left;cmd.Viewangles.X=view.Pitch;cmd.Viewangles.Y=view.Yaw;cmd.Viewangles.Z=0;
        if(firing && !state.HeldFire)buttons.Buttonstate2|=(ulong)InputButton.Attack;
        if(!firing && state.HeldFire)buttons.Buttonstate3|=(ulong)InputButton.Attack;
        state.HeldFire=firing;
        const ulong mask=(ulong)(InputButton.Forward|InputButton.Back|InputButton.MoveLeft|InputButton.MoveRight);
        ulong direction=(MathF.Abs(cmd.Forwardmove)>.01f?(ulong)(cmd.Forwardmove>0?InputButton.Forward:InputButton.Back):0)|
            (MathF.Abs(cmd.Leftmove)>.01f?(ulong)(cmd.Leftmove>0?InputButton.MoveLeft:InputButton.MoveRight):0);
        buttons.Buttonstate1=(buttons.Buttonstate1&~mask)|direction;
        buttons.Buttonstate2=(buttons.Buttonstate2&~mask)|direction;buttons.Buttonstate3&=~mask;
        return true;
    }
}
