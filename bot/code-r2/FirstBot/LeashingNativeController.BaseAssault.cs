using Bot.Contracts;
using Bot.Utility;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using System.Numerics;
// Fix H (USER base assault order + pit rules). Default OFF; N5_BASE_ASSAULT_ORDER=1.
// In: shrines before the Patron (both destroyed), shrine attack from the plinth (radius proxy),
// step off the plinth / exit the pit while the Patron's aoe_wave is in its cast delay plus a hold,
// focus pit defenders while the Patron is invulnerable with two defenders inferred in the pit,
// and two of our bots holding our own Patron's pit during ENDING.
internal static partial class LeashingNativeController
{
    internal static readonly bool BaseAssaultOrderEnabled=Environment.GetEnvironmentVariable("N5_BASE_ASSAULT_ORDER")=="1";
    internal const double CurseWaveHoldSeconds=1.5; // after the cast delay ends: developer prior for the expanding wave
    private static readonly HashSet<uint> DestroyedEnemyShrines=[];
    private static readonly Dictionary<int,double> CurseWaveUntil=new();
    private static float BaseAssaultLastClock=float.NegativeInfinity;
    private static readonly Dictionary<int,OwnBaseThreat> OwnBaseThreats=new(); // per team, shared
    private static readonly PitDwellTracker PitDwell=new(); // H3: enemy hero handle -> continuous dwell inside its own Patron pit volume
    private static BaseAssaultFacts AssessBaseAssault(Actor a,PolicyFrame frame)
    {
        float clock=GameRules.GameClock;double now=GlobalVars.CurTime;
        if(clock<BaseAssaultLastClock){DestroyedEnemyShrines.Clear();CurseWaveUntil.Clear();}BaseAssaultLastClock=clock;
        int alive=0;Vector3? patron=null;int enemy=a.Team==2?3:2;
        foreach(var e in frame.AdmittedEntities)
        {
            if(e.Kind!="Structure"&&e.Kind!="NeutralUnit"||e.Team==a.Team||!e.Fields.HasFlag(PolicyField.StructureIdentity))continue;
            if(e.StructureRole=="shrine"){if(e.Alive==false)DestroyedEnemyShrines.Add(e.Handle);else if(e.Alive==true&&!DestroyedEnemyShrines.Contains(e.Handle))alive++;}
            else if(e.StructureRole=="patron")
            {
                if(e.Fields.HasFlag(PolicyField.Position))patron=e.Position;
                if(e.Fields.HasFlag(PolicyField.EndingObjective)&&e.EndingObjective?.CurseWaveCasting==true)CurseWaveUntil[enemy]=now+CurseWaveHoldSeconds;
            }
        }
        int defenders=0;uint focus=0;float nearest=float.PositiveInfinity;bool inRange=false;
        if(a.Scene.Self.HasValue)
            foreach(var e in frame.AdmittedEntities)
            {
                if(e.Kind!="EnemyHero"||!e.Fields.HasFlag(PolicyField.Position))continue;
                bool inside=e.Alive==true&&e.Dormant!=true&&PatronPitVolume.Inside(enemy,e.Position.X,e.Position.Y,e.Position.Z);
                PitDwell.Observe(e.Handle,inside,now);
                if(inside&&PitDwell.Qualified(e.Handle,now))
                {
                    defenders++;float d=Vector3.Distance(a.Scene.Self.Value,e.Position);
                    if(d<nearest){nearest=d;focus=e.Handle;inRange=d<=a.Range&&e.Fields.HasFlag(PolicyField.SelfLineOfFire)&&e.SelfLineOfFire;}
                }
            }
        var troopers=frame.AdmittedEntities.Where(e=>e.Kind=="Trooper"&&e.Team==a.Team&&e.Alive==true&&e.Dormant!=true&&e.Fields.HasFlag(PolicyField.Position)).Select(e=>World(e.Position)).ToArray();
        return new(alive,DestroyedEnemyShrines.Count,CurseWaveUntil.TryGetValue(enemy,out var until)&&now<until,defenders,
            focus!=0?new(true,new(new(focus),new(1),a.UtilityMatch)):default,inRange){FriendlyTroopers=troopers,EnemyPatron=patron is{} pp?World(pp):null};
    }
    private sealed class BaseAssaultReceipt {internal uint Life;internal readonly Dictionary<ulong,(string? Reason,double Next)> Last=new();}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,BaseAssaultReceipt> BaseAssaultReceipts=new();
    private static EndingCandidate ApplyBaseAssault(Actor a,in BaseAssaultFacts facts,in EndingCandidate candidate,in EndingObjective objective)
    {
        // J20 F1 (N5_ENDING_PER_SIDE): an enemy shrine is a candidate only through an open route (public state): an enemy
        // lane with its Walker dead and its T3 dead or at half HP or lower. Run 109: 4,416 unreachable shrine offers.
        if(EndingPerSideEnabled&&objective.Kind==EndingObjectiveKind.Shrine&&!ShrineRouteOpen(a.Team))
            return candidate with{Available=false,Reason="ShrineRouteClosed_WalkerAndT3OnALaneRequired"};
        if(!BaseAssaultOrderEnabled||!a.Scene.Self.HasValue)return candidate;
        var result=BaseAssaultPolicy.Apply(candidate,objective,World(a.Scene.Self.Value),facts,ShrinePlinth3DEnabled,
            ShrinePlinth3DEnabled&&objective.Kind==EndingObjectiveKind.Shrine?ShrineLimitFor((uint)objective.Entity.Id.Value).DamageCap:float.PositiveInfinity,ShrineFire3DEnabled,FireStandEnabled); // n8 23:10: live 450 u 3-D limit
        if(candidate.Available&&result.Reason!=candidate.Reason)EmitBaseAssault(a,result,objective,facts);
        if(objective.Kind==EndingObjectiveKind.Shrine)TrackShrineFireWindow(a,result,objective,facts);
        if(ShrineFire3DEnabled&&ShrinePlinth3DEnabled&&objective.Kind==EndingObjectiveKind.Shrine)ReceiptShrineFire3D(a,candidate,result,objective);
        return result;
    }
    // H receipt (H6): one row when H rewrites a candidate, on change of (objective, reason) or once a second.
    private static void EmitBaseAssault(Actor a,in EndingCandidate c,in EndingObjective objective,in BaseAssaultFacts f)
    {
        var r=BaseAssaultReceipts.GetValue(a,_=>new());double now=GlobalVars.CurTime;ulong id=objective.Entity.Id.Value;
        if(r.Life!=a.Life){r.Life=a.Life;r.Last.Clear();}
        if(r.Last.TryGetValue(id,out var last)&&last.Reason==c.Reason&&now<last.Next)return; // per objective: on change or 1 Hz
        r.Last[id]=(c.Reason,now+1);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_BASE_ASSAULT",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,tick=GlobalVars.TickCount,objective=id,kind=objective.Kind.ToString(),
            reason=c.Reason,available=c.Available,action=c.Action.ToString(),fire=c.RequestFire,focus=c.Focus.HasValue?c.Focus.Value.Id.Value:0,score=c.Score,
            destination=new{c.Destination.X,c.Destination.Y,c.Destination.Z},qualifiedPitDefenders=f.PitDefenders,curseWave=f.CurseWave,shrinesAlive=f.ShrinesAlive,shrinesDestroyed=f.ShrinesDestroyed,
            troopersNearObjective=BaseAssaultPolicy.TroopersWithin(f.FriendlyTroopers,objective.Position,BaseAssaultPolicy.BackdoorRange),
            scope="H rewrote this ending candidate (offer, not selection); see N5_BASE_ASSAULT_SELECTED / N5_ENDING_SELECTED"});
    }
    // H-owned destination (plinth, curse-wave exit): snapped and offered without lane-wave staging.
    private static bool OfferBaseAssaultDirect(Actor a,in EndingCandidate candidate)
    {
        if(!candidate.Available||!a.Scene.Self.HasValue)return false;
        var self=a.Scene.Self.Value;var proposed=Vector(candidate.Destination);
        bool top=ShrinePlinth3DEnabled&&candidate.Reason is BaseAssaultPolicy.OntoPlinthTop or BaseAssaultPolicy.HoldPlinthTop;
        if(!top)proposed.Z=self.Z; // plinth top: snap at the plinth z, not at our own (ground) z
        a.Snaps++;if(Nav.GetNearestPoint(proposed,maxDistance:400,hull:0) is not{} ground||!PositionEstimate.Finite(ground))
        {if(top)EmitPlinthSnap(a,candidate,proposed,null);return false;}
        if(top)EmitPlinthSnap(a,candidate,proposed,ground);
        if(top&&PlinthRouteEnabled&&ResolvePlinthStand(a,candidate,self,ground) is var route)
        {
            if(route is null)return false;          // no reachable stand within the cap: do not stall below the plinth
            ground=route.Value;
        }
        // n1 10:1x N5_PLINTH_STAGING: far out, a ground staging point at the plinth's foot first; the top only inside 1,000 u.
        if(top&&PlinthStagingEnabled&&Bot.Utility.PlinthStaging.Query(World(self),World(ground)) is{} q)
        {
            a.Snaps++;var stage=Nav.GetNearestPoint(Vector(q),maxDistance:400,hull:0);
            bool ok=stage is{} sg&&PositionEstimate.Finite(sg)&&Bot.Utility.PlinthStaging.Accept(World(sg),World(ground));
            EmitPlinthStaging(a,candidate,self,ground,stage,ok);
            if(ok)ground=stage!.Value;
        }
        else if(PatronStagingEnabled&&candidate.Kind==EndingObjectiveKind.Patron&&Bot.Utility.PlinthStaging.QueryPatron(World(self),World(ground)) is{} pq)
        {
            a.Snaps++;var stage=Nav.GetNearestPoint(Vector(pq),maxDistance:400,hull:0);
            bool ok=stage is{} sg&&PositionEstimate.Finite(sg)&&Bot.Utility.PlinthStaging.AcceptPatron(World(sg),World(ground));
            EmitPlinthStaging(a,candidate,self,ground,stage,ok);
            if(ok)ground=stage!.Value;
        }
        // N5_FIRE_STAND (n1 12:3x; run 132: staging reached, closest 615 u 3-D, 0 Admitted): the final step to a fire stand.
        bool patronKind=candidate.Kind is EndingObjectiveKind.Patron or EndingObjectiveKind.PatronPit;
        if(FireStandEnabled&&(top||patronKind)&&CBaseEntity.FromHandle((uint)candidate.Objective.Id.Value) is{IsValid:true} objectiveEntity)
        {
            var op=objectiveEntity.Position;var fs=FireStands.GetValue(a,_=>new());
            var v=fs.Policy.Observe(GlobalVars.CurTime,a.Life,candidate.Objective.Id.Value,World(self),World(op),patronKind);
            Vector3? snapped=null;bool accepted=false;
            if(v.Stage==Bot.Utility.FireStandPolicy.Stage.Withdrawn){EmitFireStand(a,fs,candidate,v,self,null,false);return false;}
            if(v.Stage==Bot.Utility.FireStandPolicy.Stage.Ground&&v.Stand is{} gs)
            {
                a.Snaps++;snapped=Nav.GetNearestPoint(Vector(gs),maxDistance:120,hull:0);
                accepted=snapped is{} sn&&PositionEstimate.Finite(sn)&&Bot.Utility.FireStandPolicy.AcceptGround(World(sn),World(op),patronKind);
                if(accepted)ground=snapped!.Value;
            }
            else if(v.Stage==Bot.Utility.FireStandPolicy.Stage.AtFireStand&&v.Stand is{} hold){ground=Vector(hold);accepted=true;}
            EmitFireStand(a,fs,candidate,v,self,snapped,accepted);
        }
        // N5_ENDING_STRUCTURE_VALUE (n7 cause 1, run 125: shrine Approach about 5.6 against camps at 35 and 24, so 2 of 6
        // attackers picked it). A base structure is priced in the ONE unit (ChooserPriority.StructureValue: its souls x our
        // damage share per second, as the camps are), not a flat candidate score. The stand danger is still subtracted.
        float basis=candidate.Score;
        if(EndingStructureValueEnabled&&EndingStructureRole(candidate.Kind) is{} role)
        {
            float? hp=candidate.Focus.HasValue&&a.Admitted.TryGetValue((uint)candidate.Focus.Value.Id.Value,out var target)&&target.VisibleHealth is int h&&h>0?h:null;
            basis=Bot.Utility.ChooserPriority.StructureValue(role,a.Dps,hp);
        }
        float score=basis-ScoreStructurePoint(a,self,ground).Total;
        var point=new PositionChoice(true,0,PositionEstimate.From(ground,SourceId.NativeRouteSample,estimated:true),Estimate.From(score,SourceId.Utility,estimated:true),false,EstimateStatus.Estimated);
        uint focus=candidate.Focus.HasValue?(uint)candidate.Focus.Value.Id.Value:0;
        var c=candidate;
        return OfferPhasePlan(a,new(PhaseOption.BaseAssault,ActivityKind.BaseAttack,point,focus,candidate.RequestFire,score,candidate.Reason,(int)candidate.Kind),
            ()=>EmitBaseAssaultSelected(a,c,ground,score),UtilityWinnerLabel.End(candidate.Action,candidate.Kind));
    }
    private sealed class BaseAssaultSelection {internal string? Reason;internal ulong Objective;internal double Next;}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,BaseAssaultSelection> BaseAssaultSelections=new();
    private static void EmitBaseAssaultSelected(Actor a,EndingCandidate c,Vector3 ground,float score)
    {
        var s=BaseAssaultSelections.GetValue(a,_=>new());double now=GlobalVars.CurTime;ulong id=c.Objective.Id.Value;
        if(s.Reason==c.Reason&&s.Objective==id&&now<s.Next)return;
        s.Reason=c.Reason;s.Objective=id;s.Next=now+1;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_BASE_ASSAULT_SELECTED",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,tick=GlobalVars.TickCount,objective=id,kind=c.Kind.ToString(),
            reason=c.Reason,fire=c.RequestFire,score,point=new{ground.X,ground.Y,ground.Z},scope="H direct offer won the utility selection (escort / plinth / curse exit); not movement or damage proof"});
    }
    // H8: ENDING wave escort candidate (N5_ENDING_WAVE_ESCORT, default OFF). Candidate set only; shared formula.
    internal static readonly bool EndingWaveEscortEnabled=Environment.GetEnvironmentVariable("N5_ENDING_WAVE_ESCORT")=="1";
    private static void OfferWaveEscort(Actor a,PolicyFrame frame,PhaseGateDecision gate,in BaseAssaultFacts facts)
    {
        if(!EndingWaveEscortEnabled||gate.Phase!=GamePhase.ENDING||!gate.CanOffer(PhaseOption.BaseAssault)||!a.Scene.Self.HasValue||!BaseAssaultPolicy.PatronBackdoorBlocked(facts))return;
        var self=a.Scene.Self.Value;var grounded=WaveFrontDefinition.Grounded(LanePositioning.Troops(frame),ApprovedGroundMovement.ClassifierReference).ToArray();
        float hpNow=a.Scene.Health.TryValue(out float ownHp)&&ownHp>0?ownHp:1;float health=OwnHealthFraction(a)??1;
        (int Lane,Vector3 Point,float Score)? best=null;
        foreach(var (lane,path) in LaneGeometryCatalog.Current)
        {
            var own=grounded.Where(t=>t.Team==a.Team&&t.Lane==lane&&t.Alive&&!t.Dormant).ToArray();if(own.Length==0)continue;
            var front=own.OrderByDescending(t=>path.ProjectXY(t.Position,a.Team).Progress).First();float progress=path.ProjectXY(front.Position,a.Team).Progress;
            if(!BaseAssaultPolicy.EscortLane(progress,path.Length))continue;
            var stand=path.AtProgress(MathF.Max(0,progress-300),a.Team);stand.Z=front.Position.Z;
            var field=MetaBot.Decision.Assessments.Fields.At(stand,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
            float risk=field.UnknownThreats==0&&field.ExpectedDamage.TryValue(out float incoming)?Math.Max(0,incoming)/hpNow:0;
            float score=BaseAssaultPolicy.EscortScore(EndingPolicy.BaseValue,Vector3.Distance(self,stand)/RoamingSpeedPrior,risk,health)-ScoreStructurePoint(a,self,stand).Total;
            if(best is null||score>best.Value.Score)best=(lane,stand,score);
        }
        if(best is not{} b)return;
        a.Snaps++;if(Nav.GetNearestPoint(b.Point,maxDistance:250,hull:0) is not{} ground||!PositionEstimate.Finite(ground))return;
        var point=new PositionChoice(true,0,PositionEstimate.From(ground,SourceId.NativeRouteSample,estimated:true),Estimate.From(b.Score,SourceId.Utility,estimated:true),false,EstimateStatus.Estimated);
        var c=new EndingCandidate(true,EndingObjectiveKind.Patron,EndingAction.Approach,default,World(ground),default,false,b.Score,"EscortWaveToEnemyBase",false,0,0,0);
        OfferPhasePlan(a,new(PhaseOption.BaseAssault,ActivityKind.CatchWave,point,0,false,b.Score,c.Reason,0){StableSubject=b.Lane},
            ()=>EmitBaseAssaultSelected(a,c,ground,b.Score),UtilityWinnerLabel.Phase(PhaseOption.BaseAssault,"EndingWaveEscort"));
    }
    // Defenders: during ENDING two of our bots strongly want to be in our own Patron's pit
    // (USER: two defenders in the pit make the Patron invulnerable). Pit membership is inferred by distance.
    private static void OfferPitDefence(Actor a,PolicyFrame frame,PhaseGateDecision gate)
    {
        // Per side: our own pit is held under the BASE-DEFENCE posture (our structures met the trigger), not the attack one.
        if(!BaseAssaultOrderEnabled||gate.Phase!=GamePhase.ENDING||(EndingPerSideEnabled?!gate.DefenceOpen:!gate.CanOffer(PhaseOption.BaseAssault))||!a.Scene.Self.HasValue)return;
        var self=a.Scene.Self.Value;
        var own=frame.AdmittedEntities.FirstOrDefault(e=>e.Kind is "Structure" or "NeutralUnit"&&e.Team==a.Team&&e.Alive!=false&&e.Fields.HasFlag(PolicyField.StructureIdentity)&&e.StructureRole=="patron"&&e.Fields.HasFlag(PolicyField.Position));
        if(own is null)return;var (pitX,pitY)=PatronPitVolume.Centre(a.Team);var pit=new Vector3(pitX,pitY,own.Position.Z);
        // H2: only when OUR base is actually threatened; G also latches ENDING on the enemy's T3.
        if(!OwnBaseThreats.TryGetValue(a.Team,out var threat))OwnBaseThreats[a.Team]=threat=new();
        double now=GlobalVars.CurTime;
        foreach(var e in frame.AdmittedEntities)
            if(e.Kind is "Structure" or "NeutralUnit"&&e.Team==a.Team&&e.Fields.HasFlag(PolicyField.StructureIdentity)&&e.StructureRole is "shrine" or "barrack" or "patron"&&e.Fields.HasFlag(PolicyField.VisibleResources)&&e.VisibleHealth is{} h)
                threat.Observe(e.Handle,h,now);
        int intruders=frame.AdmittedEntities.Count(e=>e.Kind=="EnemyHero"&&e.Alive==true&&e.Fields.HasFlag(PolicyField.Position)&&Vector3.Distance(e.Position,pit)<=OwnBaseThreat.BaseRadius);
        if(!threat.Threatened(now,intruders))return;
        float Flat(Vector3 p)=>Vector2.Distance(new(p.X,p.Y),new(pit.X,pit.Y));
        bool In(Vector3 p)=>PatronPitVolume.Inside(a.Team,p.X,p.Y,p.Z);
        var allies=frame.AdmittedEntities.Where(e=>e.Kind=="AlliedHero"&&e.Team==a.Team&&e.Alive==true&&e.Handle!=a.Handle&&e.Fields.HasFlag(PolicyField.Position)).Select(e=>(In:In(e.Position),D:Flat(e.Position))).ToArray();
        bool selfIn=In(self);
        int inPit=allies.Count(x=>x.In)+(selfIn?1:0);
        int rank=selfIn?-1:allies.Count(x=>!x.In&&x.D<Flat(self));
        bool defend=BaseAssaultPolicy.ShouldDefendPit(inPit,selfIn,rank);
        if(GlobalVars.TickCount>=a.Ending.NextReceipt-32||defend)
            EvidenceJournalWorker.EnqueueDiagnostic("N5_BASE_PIT_DEFENCE",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,inPit,selfIn,rank,defend,intruders,ownStructureDamaged=threat.Damaged(now),baseRadius=OwnBaseThreat.BaseRadius,
                pitVolumeRadius=PatronPitVolume.Radius,scope="pit membership from the trigger_tier3phase2_shield hull approximation (n8); defenders stay to pass the AllyPitTimeMin dwell (default Unknown)"});
        if(!defend)return;
        var proposed=new Vector3(pit.X,pit.Y,self.Z);a.Snaps++;
        if(Nav.GetNearestPoint(proposed,maxDistance:600,hull:0) is not{} ground||!PositionEstimate.Finite(ground))return;
        var pitField=MetaBot.Decision.Assessments.Fields.At(ground,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
        float hpNow=a.Scene.Health.TryValue(out float ownHp)&&ownHp>0?ownHp:1;
        float risk=pitField.UnknownThreats==0&&pitField.ExpectedDamage.TryValue(out float incoming)?Math.Max(0,incoming)/hpNow:0;
        float score=BaseAssaultPolicy.PitDefenceScore(Vector3.Distance(self,ground)/RoamingSpeedPrior,risk,OwnHealthFraction(a)??1)-ScoreStructurePoint(a,self,ground).Total;
        var point=new PositionChoice(true,0,PositionEstimate.From(ground,SourceId.NativeRouteSample,estimated:true),Estimate.From(score,SourceId.Utility,estimated:true),false,EstimateStatus.Estimated,HoldOnly:selfIn);
        OfferPhasePlan(a,new(PhaseOption.BaseAssault,ActivityKind.BaseDefense,point,0,false,score,selfIn?"HoldOwnPatronPit":"EnterOwnPatronPit",0){StableSubject=1},
            null,UtilityWinnerLabel.Phase(PhaseOption.BaseAssault,"DefendPatronPit"));
    }
    // J16 receipt (n2 21:35 item 5): one row when a shrine FIRE offer opens and one when it closes (no fire offer
    // for that shrine on this actor's next evaluation, or 2 s without one). Offer window, not selection or hit proof;
    // utility-named damage stays in N5_ENDING_APPLIED_DAMAGE.
    private sealed class ShrineFireWindow{public double Start,Last;public float? HpBefore;public float? HpLast;public uint Life;}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,Dictionary<ulong,ShrineFireWindow>> ShrineFireWindows=new();
    private static void TrackShrineFireWindow(Actor a,in EndingCandidate c,in EndingObjective objective,in BaseAssaultFacts f)
    {
        var windows=ShrineFireWindows.GetValue(a,_=>new());double now=GlobalVars.CurTime;ulong id=objective.Entity.Id.Value;
        bool fire=c.Available&&c.Action==EndingAction.Attack&&c.RequestFire;
        windows.TryGetValue(id,out var w);
        if(w!=null&&(w.Life!=a.Life||!fire||now-w.Last>2))
        {
            EvidenceJournalWorker.EnqueueDiagnostic("N5_SHRINE_FIRE_WINDOW",new{actor=a.Handle,life=w.Life,team=a.Team,tick=GlobalVars.TickCount,shrine=id,status="closed",
                seconds=w.Last-w.Start,hpBefore=w.HpBefore,hpAfter=objective.Health??w.HpLast,scope="shrine fire OFFER window; HP is the admitted visible health at open and close"});
            windows.Remove(id);w=null;
        }
        if(!fire)return;
        if(w==null)
        {
            var self=a.Scene.Self.Value;var p=objective.Position;
            float dx=self.X-p.X,dy=self.Y-p.Y,dz=self.Z-p.Z;
            windows[id]=w=new(){Start=now,Last=now,HpBefore=objective.Health,HpLast=objective.Health,Life=a.Life};
            EvidenceJournalWorker.EnqueueDiagnostic("N5_SHRINE_FIRE_WINDOW",new{actor=a.Handle,life=a.Life,team=a.Team,tick=GlobalVars.TickCount,shrine=id,status="opened",
                distance3d=MathF.Sqrt(dx*dx+dy*dy+dz*dz),zDelta=dz,shrineFireCap=ShrinePlinth3DEnabled?ShrineLimitFor((uint)objective.Entity.Id.Value).DamageCap:(float?)null,lineOfFire=objective.SeenNow,damageable=objective.Damageable,hpBefore=objective.Health,
                backdoor=BaseAssaultPolicy.TroopersWithin(f.FriendlyTroopers,objective.Position,BaseAssaultPolicy.BackdoorRange)==0,reason=c.Reason,
                scope="shrine fire OFFER window opened (EndingPolicy admission: own LOF, Damageable, not transitioning, within weapon range)"});
        }
        w.Last=now;w.HpLast=objective.Health;
    }
    internal static readonly bool ShrineFire3DEnabled=Environment.GetEnvironmentVariable("N5_SHRINE_FIRE_3D")=="1";
    private static readonly Dictionary<uint,(double Next,string Last)> ShrineFire3DLast=new();
    // Mandatory refusal receipt (n2): per actor, on a change of verdict or at most 1 Hz.
    private static void ReceiptShrineFire3D(Actor a,in EndingCandidate before,in EndingCandidate after,in EndingObjective o)
    {
        float cap=MathF.Min(ShrineLimitFor((uint)o.Entity.Id.Value).DamageCap,Bot.Utility.BaseAssaultPolicy.ShrineFireCap3D);
        var self=World(a.Scene.Self!.Value);
        string verdict=after.RequestFire?"Admitted":Bot.Utility.BaseAssaultPolicy.ShrineFire3DRefusal(self,o,cap,before.Action==EndingAction.Attack&&before.RequestFire)??"RefusedUpstream";
        double now=GlobalVars.CurTime;
        // Run 132: the verdict text carries the distance, so comparing it whole let every frame through (65 rows/s).
        // De-duplicate on the verdict kind only; the distance is still in the row.
        int paren=verdict.IndexOf('(');string kind=paren<0?verdict:verdict[..paren];
        if(ShrineFire3DLast.TryGetValue(a.Handle,out var last)&&last.Last==kind&&now<last.Next)return;
        ShrineFire3DLast[a.Handle]=(now+1,kind);
        float d3=MathF.Sqrt((self.X-o.Position.X)*(self.X-o.Position.X)+(self.Y-o.Position.Y)*(self.Y-o.Position.Y)+(self.Z-o.Position.Z)*(self.Z-o.Position.Z));
        EvidenceJournalWorker.EnqueueDiagnostic("N5_SHRINE_FIRE_3D",new{actor=a.Handle,life=a.Life,team=a.Team,tick=GlobalVars.TickCount,shrine=o.Entity.Id.Value,verdict,
            distance3d=d3,zDelta=self.Z-o.Position.Z,cap3d=cap,upstreamAction=before.Action.ToString(),upstreamFire=before.RequestFire,seenNow=o.SeenNow,damageable=o.Damageable,alive=o.Alive,
            reason=after.Reason,scope="shrine fire admission in 3-D (cap min(live,430); close fire within 400 u); refusal names the gate; every shot still needs the firing proof's line of fire"});
    }
    internal static readonly bool PlinthStagingEnabled=Environment.GetEnvironmentVariable("N5_PLINTH_STAGING")=="1";
    // n1 10:2x (run 125: closest hero to the Patron 2,254 u): the same two-stage approach for the Patron pit.
    internal static readonly bool PatronStagingEnabled=Environment.GetEnvironmentVariable("N5_PATRON_STAGING")=="1";
    private static readonly Dictionary<(uint,ulong),bool> PlinthStagingLast=new();
    private static void EmitPlinthStaging(Actor a,in EndingCandidate c,Vector3 self,Vector3 top,Vector3? stage,bool ok)
    {
        var key=(a.Handle,c.Objective.Id.Value);if(PlinthStagingLast.TryGetValue(key,out var last)&&last==ok)return;PlinthStagingLast[key]=ok;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_PLINTH_STAGING",new{actor=a.Handle,life=a.Life,team=a.Team,tick=GlobalVars.TickCount,kind=c.Kind.ToString(),shrine=c.Objective.Id.Value,staged=ok,
            stage=stage is{} s?new{s.X,s.Y,s.Z}:null,top=new{top.X,top.Y,top.Z},self=new{self.X,self.Y,self.Z},
            distanceToTop=Vector2.Distance(new(self.X,self.Y),new(top.X,top.Y)),
            scope="two-stage shrine approach: beyond 1,000 u the goal is a ground staging point 700 u from the shrine at pit-floor z (nav-snapped, >= 150 u below the top); inside 1,000 u the top (route check, climbs)"});
    }
    internal static readonly bool ShrinePlinth3DEnabled=Environment.GetEnvironmentVariable("N5_SHRINE_PLINTH_3D")=="1";
    // Receipt per actor/shrine on change: did the nav snap at the plinth z land ON the top (within tolerance)?
    private static readonly Dictionary<(uint,ulong),string> PlinthSnapLast=new();
    private static void EmitPlinthSnap(Actor a,in EndingCandidate c,Vector3 proposed,Vector3? ground)
    {
        string status=ground is not{} g?"NoNavPointWithin400":MathF.Abs(g.Z-proposed.Z)<=BaseAssaultPolicy.PlinthHeightTolerance?"SnappedOnTop":"SnappedOffTop";
        var key=(a.Handle,c.Objective.Id.Value);if(PlinthSnapLast.TryGetValue(key,out var last)&&last==status)return;PlinthSnapLast[key]=status;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_SHRINE_PLINTH_SNAP",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,shrine=c.Objective.Id.Value,status,
            proposed=new{proposed.X,proposed.Y,proposed.Z},ground=ground is{} p?new{p.X,p.Y,p.Z}:null,dz=ground is{} q?q.Z-proposed.Z:(float?)null,fire=c.RequestFire,
            self=a.Scene.Self.HasValue?new{a.Scene.Self.Value.X,a.Scene.Self.Value.Y,a.Scene.Self.Value.Z}:null,
            scope="plinth-top stand snap (N5_SHRINE_PLINTH_3D); SnappedOffTop = the nav mesh nearest point is not on the top"});
    }
}
internal static partial class LeashingNativeController
{
    internal static readonly bool FireStandEnabled=Environment.GetEnvironmentVariable("N5_FIRE_STAND")=="1";
    private sealed class FireStandState{internal readonly Bot.Utility.FireStandPolicy Policy=new();internal string? Last;internal double Next;}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,FireStandState> FireStands=new();
    // Mandatory receipt: on a change of (stage, reason, accepted) or at most 1 Hz per actor.
    private static void EmitFireStand(Actor a,FireStandState s,in EndingCandidate c,in Bot.Utility.FireStandPolicy.Verdict v,Vector3 self,Vector3? snapped,bool accepted)
    {
        string key=$"{c.Objective.Id.Value}|{v.Stage}|{v.Reason}|{accepted}";double now=GlobalVars.CurTime;
        if(key==s.Last&&now<s.Next)return;s.Last=key;s.Next=now+1;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_FIRE_STAND",new{actor=a.Handle,life=a.Life,team=a.Team,tick=GlobalVars.TickCount,kind=c.Kind.ToString(),objective=c.Objective.Id.Value,
            stage=v.Stage.ToString(),reason=v.Reason,distance3d=v.Distance3D,best3d=v.Best,sinceProgress=v.SinceProgress,fireRange=Bot.Utility.FireStandPolicy.FireRange(c.Kind is EndingObjectiveKind.Patron or EndingObjectiveKind.PatronPit),
            stand=v.Stand is{} st?new{st.X,st.Y,st.Z}:null,snapped=snapped is{} sn?new{sn.X,sn.Y,sn.Z}:null,accepted,self=new{self.X,self.Y,self.Z},fire=c.RequestFire,candidateReason=c.Reason,
            scope="final step from the staging point to a fire stand (shrine 400 u 3-D: top preferred, else a ground stand <= 330 u horizontal; Patron 700 u 3-D); no 100 u 3-D progress in 5 s switches top->ground, a stalled ground stand withdraws the offer 20 s"});
    }
    internal static readonly bool PlinthRouteEnabled=Environment.GetEnvironmentVariable("N5_PLINTH_ROUTE")=="1";
    private sealed class PlinthRouteState{internal ulong Shrine;internal bool? TopReachable;internal Vector3? Top;internal Vector3? Stand;internal bool NoStand;internal double At=double.NegativeInfinity;
        internal Queue<Vector3> Pending=new();internal uint Life;}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,PlinthRouteState> PlinthRoutes=new();
    // Returns: the stand to use (top or alternative). null = unreachable within the cap (offer withdrawn).
    // Until we are within 1000 u (the path endpoint bound) or while a check is still running, the snapped top is kept.
    private static Vector3? ResolvePlinthStand(Actor a,in EndingCandidate c,Vector3 self,Vector3 top)
    {
        var s=PlinthRoutes.GetValue(a,_=>new());double now=GlobalVars.CurTime;ulong id=c.Objective.Id.Value;
        if(s.Shrine!=id||s.Life!=a.Life||now-s.At>Bot.Utility.PlinthRoute.RecheckSeconds&&s.Pending.Count==0)
        {s.Shrine=id;s.Life=a.Life;s.TopReachable=null;s.Stand=null;s.NoStand=false;s.Pending.Clear();s.At=now;}
        s.Top=top;   // n7 R2b: the dash climb aims at the top when no full path reaches it
        if(Vector3.Distance(self,top)>Bot.Utility.PlinthRoute.CheckRadius)return top;
        if(s.TopReachable==true)return top;
        if(s.Stand is{} known)return known;
        if(s.NoStand)return null;
        if(s.TopReachable is null)
        {
            var path=GlobalNav.FindPath(self,top,hull:0,allowPartial:false);if(GlobalNav.LastStatus!="admitted")return top; // budget: try next plan
            s.TopReachable=path!=null;
            if(path!=null){EmitPlinthRoute(a,id,"TopReachable",top,self);return top;}
            if(CBaseEntity.FromHandle((uint)id) is not{IsValid:true} shrine){s.NoStand=true;return null;}
            float cap=ShrineLimitFor((uint)id).DamageCap;if(ShrineFire3DEnabled)cap=MathF.Min(cap,Bot.Utility.BaseAssaultPolicy.ShrineTarget3D);var sp=shrine.Position;   // N5_SHRINE_FIRE_3D: ring stands within 400 u 3-D
            foreach(var (x,y,z) in Bot.Utility.PlinthRoute.Ring(sp.X,sp.Y,top.Z,self.Z,cap)
                .OrderBy(p=>Vector3.DistanceSquared(new(p.X,p.Y,p.Z),self)))
            {
                a.Snaps++;if(Nav.GetNearestPoint(new(x,y,z),maxDistance:120,hull:0) is{} g&&PositionEstimate.Finite(g)&&Bot.Utility.PlinthRoute.WithinCap(g.X,g.Y,g.Z,sp.X,sp.Y,sp.Z,cap))s.Pending.Enqueue(g);
                if(s.Pending.Count>=8)break;
            }
            EmitPlinthRoute(a,id,"TopUnreachable_SearchingStands",top,self,s.Pending.Count);
            if(s.Pending.Count==0){s.NoStand=true;EmitPlinthRoute(a,id,"NoStandWithinCap",top,self);return null;}
            return top;
        }
        // One candidate per plan (shared FindPath budget).
        var next=s.Pending.Peek();
        var p2=GlobalNav.FindPath(self,next,hull:0,allowPartial:false);if(GlobalNav.LastStatus!="admitted")return top;
        s.Pending.Dequeue();
        if(p2!=null){s.Stand=next;EmitPlinthRoute(a,id,"AlternativeStandReachable",next,self);return next;}
        if(s.Pending.Count==0){s.NoStand=true;EmitPlinthRoute(a,id,"NoReachableStandWithinCap",top,self);return null;}
        return top;
    }
    private static void EmitPlinthRoute(Actor a,ulong shrine,string result,Vector3 stand,Vector3 self,int? candidates=null)
        =>EvidenceJournalWorker.EnqueueDiagnostic("N5_PLINTH_ROUTE",new{actor=a.Handle,life=a.Life,team=a.Team,tick=GlobalVars.TickCount,clock=GameRules.GameClock,shrine,result,candidates,
            stand=new{stand.X,stand.Y,stand.Z},self=new{self.X,self.Y,self.Z},
            scope="full nav path to the plinth top, else nearest path-reachable stand within the live 3-D shrine cap, else no offer (N5_PLINTH_ROUTE)"});
    internal static readonly bool EndingStructureValueEnabled=Environment.GetEnvironmentVariable("N5_ENDING_STRUCTURE_VALUE")=="1";
    internal static string? EndingStructureRole(EndingObjectiveKind kind)=>kind switch{EndingObjectiveKind.Shrine=>"shrine",EndingObjectiveKind.BaseGuardian=>"barrack",EndingObjectiveKind.Patron or EndingObjectiveKind.PatronPit=>"patron",_=>null};
    // N5_ENDING_NARROW (n2 10:17/10:18): phases may narrow options. In ENDING, while a base structure is attackable (a
    // BaseAttack plan is offered on this plan), jungle camps, other waves and sinners are closed; CatchOwnWave stays.
    internal static readonly bool EndingNarrowEnabled=Environment.GetEnvironmentVariable("N5_ENDING_NARROW")=="1";
    private static readonly PhaseOption[] EndingNarrowClosed=[PhaseOption.SideCamp,PhaseOption.OtherSafeCamp,PhaseOption.CatchOtherWave,PhaseOption.Sinners];
    private static void ApplyEndingNarrow(Actor a)
    {
        if(!EndingNarrowEnabled||a.PhaseDecision is not{Phase:GamePhase.ENDING})return;
        bool attackable=false;
        for(int i=3;i<a.PhaseOptionCount;i++)if(a.Options[i].Key.Kind==ActivityKind.BaseAttack&&a.Options[i].Score.HasValue){attackable=true;break;}
        if(!attackable)return;
        int closed=0;
        for(int i=3;i<a.PhaseOptionCount;i++)
            if(Array.IndexOf(EndingNarrowClosed,(PhaseOption)(a.Options[i].Key.Goal/1000))>=0&&a.Options[i].Score.HasValue)
            {a.Options[i]=a.Options[i] with{Score=default,Reason=UnscoredReason.MechanicallyUnavailable};closed++;}
        if(closed>0&&GlobalVars.CurTime>=a.EndingNarrowReceiptAt){a.EndingNarrowReceiptAt=GlobalVars.CurTime+1;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_ENDING_NARROW",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,closed,
                scope="ENDING with a base structure attackable: camps, other waves and sinners closed; CatchOwnWave kept"});}
    }
}
