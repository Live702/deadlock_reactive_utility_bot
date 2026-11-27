using Bot.Contracts;
using Bot.Perception;
using Bot.Utility;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Fixtures;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using System.Numerics;
internal static partial class LeashingNativeController
{
    internal static readonly bool RoamingOptionsEnabled=Environment.GetEnvironmentVariable("N5_PHASE_ROAMING")=="1";
    private const float RoamingUnitsPerMetre=39.37f; // config/travel-reference-inputs.json sourced conversion.
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,PhaseCampProducer.Memory> CampMemories=new();
    private const float RoamingSpeedPrior=280; // Conservative developer travel estimate, not a route guarantee.
    private static void AddRoamingProducerCandidates(Actor a,Vector3 self)
    {
        if(!PhaseGateEnabled||!RoamingOptionsEnabled)return;
        // Identity discovery only, existing shared ray budget unchanged. Enemy heroes
        // outside own range may earn team sight; no raw position is passed to policy.
        foreach(var e in NativeCandidateInventory.For(NativeCandidateInventory.Hero))
            if(e.IsValid&&e.EntityHandle!=a.Handle&&!a.Candidates.Any(x=>x.EntityHandle==e.EntityHandle))a.Candidates.Add(e);
        if(GameRules.GameClock<120)return;
        a.RoamingProducerRanks.Clear();
        var neutrals=NativeCandidateInventory.For(NativeCandidateInventory.Neutral)
            .Where(e=>e.IsValid&&Vector3.DistanceSquared(self,e.Position)<=TeamKnowledge.ObserverRange*TeamKnowledge.ObserverRange&&e.SubclassVData?.Name is "neutral_specimen_weak" or "neutral_drain_creature_weak")
            .OrderBy(e=>Vector3.DistanceSquared(self,e.Position)).Take(12).ToArray();
        for(int i=0;i<neutrals.Length;i++)
        {
            var e=neutrals[i];a.RoamingProducerRanks[e.EntityHandle]=(i+(int)(a.Decision%(ulong)neutrals.Length))%neutrals.Length;
            a.Candidates.Add(e);
        }
    }
    static partial void PopulateRoamingPhaseFacts(Actor a,PolicyFrame frame,ref PhaseGateObservation observation)
    {
        if(!RoamingOptionsEnabled)return;
        var paths=LaneGeometryCatalog.Current;
        var troops=WaveFrontDefinition.Grounded(LanePositioning.Troops(frame),ApprovedGroundMovement.ClassifierReference).ToArray();
        var guardians=frame.AdmittedEntities.Where(e=>e.Kind=="Structure"&&e.StructureRole=="guardian"&&e.Lane==a.Lane).ToArray();
        bool? Fallen(int team)=>PhaseFallenGuardians.Contains((team,a.Lane))||PolicyPerception.ObjectiveDeaths.Any(d=>d.Team==team&&d.Lane==a.Lane)?true:guardians.Any(e=>e.Team==team&&e.Alive==true)?false:null;
        var ownWalker=frame.AdmittedEntities.FirstOrDefault(e=>e.Kind=="Structure"&&e.StructureRole=="walker"&&e.Team==a.Team&&e.Lane==a.Lane&&e.Alive==true);
        var threats=frame.AdmittedEntities.Where(e=>e.Team!=a.Team&&e.Alive==true&&e.Kind is "Trooper" or "EnemyHero").ToArray();
        bool? noWave=null,noHero=null,ownSafe=null;
        if(ownWalker!=null)
        {
            noWave=threats.Any(e=>e.Kind=="Trooper"&&Vector3.Distance(e.Position,ownWalker.Position)<=30*RoamingUnitsPerMetre)?false:null;
            // Admitted threats are positive evidence only; sensing readiness is not proof of absence.
            noHero=threats.Any(e=>e.Kind=="EnemyHero"&&Vector3.Distance(e.Position,ownWalker.Position)<=2500)?false:null;
            ownSafe=noWave==false||noHero==false?false:null;
        }
        var threatened=frame.AdmittedEntities.Where(e=>e.Kind=="Structure"&&e.StructureRole=="walker"&&e.Team==a.Team&&e.Lane!=a.Lane&&e.Alive==true)
            .FirstOrDefault(w=>threats.Any(t=>Vector3.Distance(t.Position,w.Position)<=Math.Max(w.StructureRange??1300,1300)));
        int defenders=threatened==null?0:frame.AdmittedEntities.Count(e=>e.Kind=="AlliedHero"&&e.Team==a.Team&&e.Alive==true&&Vector3.Distance(e.Position,threatened.Position)<=1300);
        bool? otherRoaming=null;
        var otherLanes=new[]{1,4,6}.Where(l=>l!=a.Lane).ToArray();
        if(otherLanes.All(l=>Actors.Values.Any(x=>x.Team==a.Team&&x.Lane==l&&x.PhaseDecision!=null)))
            otherRoaming=otherLanes.All(l=>Actors.Values.Where(x=>x.Team==a.Team&&x.Lane==l).All(x=>x.PhaseDecision?.Phase>=GamePhase.ROAMING));
        bool? nearTower=null,pastRiver=null;
        if(a.Front.TryValue(out float front)&&paths.TryGetValue(a.Lane,out var path))
        {
            pastRiver=front>=path.ProjectXY(new(0,0,0),a.Team).Progress;
            var next=frame.AdmittedEntities.Where(e=>e.Kind=="Structure"&&e.Team!=a.Team&&e.Lane==a.Lane&&e.Alive==true&&e.StructureRole is "guardian" or "walker")
                .OrderBy(e=>path.ProjectXY(e.Position,a.Team).Progress).FirstOrDefault();
            nearTower=next==null?null:MathF.Abs(path.ProjectXY(next.Position,a.Team).Progress-front)<=30*RoamingUnitsPerMetre;
            // Concern is an assessed danger, not merely a time trigger.
            if(observation.Safety.State==PhaseSafetyState.Dangerous)nearTower=true;
        }
        observation=observation with{RoamingRules=new(Fallen(a.Team==2?3:2),nearTower,Fallen(a.Team),ownSafe,pastRiver,
            observation.Safety.State==PhaseSafetyState.Dangerous?true:null,otherRoaming,threatened!=null,threatened==null?null:defenders<2,noWave,noHero)};
    }
    static partial void CollectRoamingPhaseCandidates(Actor a,PolicyFrame frame,PhaseGateDecision gate)
    {
        if(!RoamingOptionsEnabled||a.PhaseObservation==null||!a.Scene.Health.TryValue(out float hp)||!a.Scene.MaximumHealth.TryValue(out float max))return;
        var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(a.Handle);if(pawn is not{IsValid:true})return;
        var troops=WaveFrontDefinition.Grounded(LanePositioning.Troops(frame),ApprovedGroundMovement.ClassifierReference).ToArray();
        var paths=LaneGeometryCatalog.Current;
        var enemies=frame.AdmittedEntities.Where(e=>e.Kind=="EnemyHero"&&e.Alive==true).ToArray();
        var allies=frame.AdmittedEntities.Where(e=>e.Kind=="AlliedHero"&&e.Team==a.Team&&e.Alive==true).ToArray();
        var structures=frame.AdmittedEntities.Where(e=>e.Kind=="Structure"&&e.Team!=a.Team&&e.Alive==true)
            .Select(e=>new LaneStructure(e.Handle,e.Position,e.StructureRange,e.Lane,e.StructureType,e.StructureRole)).ToArray();
        var obs=new RoamingObservation(true,gate.Phase>=GamePhase.ROAMING,GameRules.GameClock,hp,max,[]);
        int candidate=0;var assessedOptions=new List<(RoamingAssessment Assessment,PhaseOption Option,ActivityKind Activity)>(24);
        bool Safe(Vector3 p,int lane)
        {
            float? lag=null;
            if(paths.TryGetValue(lane,out var path))
            {
                var wave=troops.Where(t=>t.Team==a.Team&&t.Lane==lane).Select(t=>path.ProjectXY(t.Position,a.Team).Progress).ToArray();
                if(wave.Length>0)lag=wave.Max()-path.ProjectXY(p,a.Team).Progress;
            }
            float? nearby=allies.Length==0?null:allies.Min(e=>Vector3.Distance(e.Position,p));
            int? ownFarm=frame.Self.Hero?.Farm.NetWorth;
            bool strong=enemies.Any(e=>Vector3.Distance(e.Position,p)<=a.Range&&ownFarm is>0&&e.Hero?.Farm.NetWorth is{} enemyFarm&&enemyFarm>ownFarm.Value*1.3f);
            var safety=PhaseSafeArea.Assess(new(lag,nearby,null,strong,null));
            return safety.State==PhaseSafetyState.Safe&&StructureSafetyRules.MayOccupy(p,hp/max,a.Team,troops,structures);
        }
        void Offer(RoamingOptionKind kind,PhaseOption option,ActivityKind activity,Vector3 destination,int lane,uint focus=0,float opportunity=1,float? damage=null,bool complete=false)
        {
            if(!gate.CanOffer(option))return;
            var c=new RoamingCandidate((ulong)++candidate,kind,World(destination),focus,lane,Safe(destination,lane),true,Vector3.Distance(frame.Self.Position,destination)/RoamingSpeedPrior,opportunity,damage,complete);
            var assessed=RoamingPolicy.Assess(obs,c);
            if(!assessed.Eligible)return;
            float danger=ScoreStructurePoint(a,frame.Self.Position,destination).Total;
            float healthCost=(1-hp/max)*8;
            assessed=assessed with{Score=assessed.Score-danger-healthCost};
            assessedOptions.Add((assessed,option,activity));
        }
        foreach(int lane in new[]{1,4,6})
        {
            if(lane==a.Lane||!paths.TryGetValue(lane,out var path))continue;
            var wave=troops.Where(t=>t.Team==a.Team&&t.Lane==lane).OrderByDescending(t=>path.ProjectXY(t.Position,a.Team).Progress).FirstOrDefault();
            if(wave==null)continue;
            float progress=path.ProjectXY(wave.Position,a.Team).Progress;
            var point=path.AtProgress(MathF.Max(0,progress-300),a.Team);point.Z=wave.Position.Z;
            bool useful=troops.Any(t=>t.Team!=a.Team&&t.Lane==lane&&Vector3.Distance(t.Position,wave.Position)<=1800);
            int supported=allies.Count(e=>Vector3.Distance(e.Position,wave.Position)<=1200);
            Offer(RoamingOptionKind.OtherWave,PhaseOption.CatchOtherWave,ActivityKind.CatchWave,point,lane,opportunity:(useful?1:.8f)/(1+supported));
            var tower=frame.AdmittedEntities.Where(e=>e.Kind=="Structure"&&e.Team!=a.Team&&e.Lane==lane&&e.Alive==true&&e.Fields.HasFlag(PolicyField.VisibleStructureTarget)&&e.StructureTankedByFriendly==true)
                .OrderBy(e=>Vector3.DistanceSquared(e.Position,wave.Position)).FirstOrDefault();
            if(!useful&&tower!=null)Offer(RoamingOptionKind.SplitPush,PhaseOption.SplitPush,ActivityKind.PressureStructure,point,lane,tower.Handle,opportunity:1);
        }
        foreach(var walker in frame.AdmittedEntities.Where(e=>e.Kind=="Structure"&&e.StructureRole=="walker"&&e.Team==a.Team&&e.Alive==true))
        {
            var threat=frame.AdmittedEntities.Where(e=>e.Team!=a.Team&&e.Alive==true&&e.Kind is "Trooper" or "EnemyHero")
                .OrderBy(e=>Vector3.DistanceSquared(e.Position,walker.Position)).FirstOrDefault();
            if(threat==null||Vector3.Distance(threat.Position,walker.Position)>Math.Max(1300,walker.StructureRange??1300)||walker.Lane is not{} lane||!paths.TryGetValue(lane,out var path))continue;
            var point=path.AtProgress(MathF.Max(0,path.ProjectXY(walker.Position,a.Team).Progress-400),a.Team);point.Z=walker.Position.Z;
            Offer(RoamingOptionKind.DefendWalker,PhaseOption.DefendWalker,ActivityKind.DefendStructure,point,lane,threat.Handle);
        }
        foreach(var enemy in enemies.Take(6))
        {
            var nearby=allies.Where(e=>Vector3.Distance(e.Position,enemy.Position)<=1300).ToArray();
            if(nearby.Length==0)continue;
            var offset=frame.Self.Position-enemy.Position;if(offset.LengthSquared()>.01f)offset=Vector3.Normalize(offset)*MathF.Min(a.Range*.8f,700);
            var point=enemy.Position+offset;
            bool beatable=enemy.VisibleHealthFraction is{} fraction&&fraction<hp/max&&nearby.Length>=1;
            if(!beatable)continue;
            bool fighting=nearby.Any(e=>Vector3.Distance(e.Position,enemy.Position)<800);
            Offer(fighting?RoamingOptionKind.JoinFight:RoamingOptionKind.Gank,fighting?PhaseOption.JoinFight:PhaseOption.Gank,fighting?ActivityKind.FightHero:ActivityKind.Gank,point,enemy.Lane??a.Lane,enemy.Handle,Math.Clamp(hp/max,0,1));
        }
        var memory=CampMemories.GetValue(a,_=>new());PhaseCampProducer.Observe(memory,a.Life,frame);
        for(int camp=0;camp<PhaseCampProducer.Camps.Length;camp++)
        {
            var definition=PhaseCampProducer.Camps[camp];
            if(!PhaseCampProducer.TryRoster(memory,camp,frame.Time,out var roster))continue;
            var live=roster.Where(m=>!m.Dead).ToArray();if(live.Length==0)continue;
            var first=live.OrderBy(m=>m.Hp).First();
            int nearestLane=paths.OrderBy(p=>p.Value.ProjectXY(definition.Centre,a.Team).LateralDistance).First().Key;
            var path=paths[nearestLane];
            float campProgress=path.ProjectXY(definition.Centre,a.Team).Progress;
            var friendly=troops.Where(t=>t.Team==a.Team&&t.Lane==nearestLane).Select(t=>path.ProjectXY(t.Position,a.Team).Progress).ToArray();
            // Do not leave an unpushed wave to farm. Full roster and a safe finish are eligibility.
            if(friendly.Length==0||friendly.Max()<campProgress+300)continue;
            float outgoing=MathF.Max(0,a.Dps*.65f-live.Length);if(outgoing<=0)continue;
            float incoming=live.Length*12+20; // Explicit developer conservative encounter prior plus unseen-threat reserve.
            float recent=a.HotView.DamageFractionPerSecond*max;
            incoming=MathF.Max(incoming,recent*1.5f);
            float encounter=incoming*(live.Sum(m=>m.Hp)/outgoing+3)+max*.3f;
            Vector3 stand=first.Position;var away=frame.Self.Position-first.Position;
            if(away.LengthSquared()>.01f)stand+=Vector3.Normalize(away)*MathF.Min(a.Range*.7f,450);
            bool ownSide=definition.Centre.Y*(a.Team==2?-1:1)>0;
            var kind=ownSide&&nearestLane==a.Lane?RoamingOptionKind.SideCamp:RoamingOptionKind.OtherSafeCamp;
            var option=kind==RoamingOptionKind.SideCamp?PhaseOption.SideCamp:PhaseOption.OtherSafeCamp;
            Offer(kind,option,ActivityKind.FarmCamp,stand,nearestLane,first.Handle,.8f,encounter,true);
        }
        int snapAttempts=0,offered=0;
        foreach(var option in assessedOptions.OrderByDescending(x=>x.Assessment.Score).ThenBy(x=>x.Assessment.Candidate.Id))
        {
            if(snapAttempts++>=3)break;
            var assessed=option.Assessment;var c=assessed.Candidate;
            if(Nav.GetNearestPoint(Vector(c.Destination),maxDistance:250,hull:0) is not{} point)continue;
            var choice=new PositionChoice(true,(int)c.Id,PositionEstimate.From(point,SourceId.NativeRouteSample,estimated:true),Estimate.From(assessed.Score,SourceId.Utility),false,EstimateStatus.Estimated);
            if(OfferPhasePlan(a,new(option.Option,option.Activity,choice,c.Target,c.Target!=0,assessed.Score,assessed.Reason,(int)c.Id)))offered++;
        }
        if(frame.Time>=memory.NextReceipt)
        {
            memory.NextReceipt=frame.Time+1;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_ROAMING_OPTIONS",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,tick=GlobalVars.TickCount,phase=gate.Phase.ToString(),clock=GameRules.GameClock,
                scored=assessedOptions.Select(x=>new{kind=x.Assessment.Candidate.Kind.ToString(),x.Assessment.Candidate.Lane,x.Assessment.Candidate.Target,x.Assessment.Score,x.Assessment.Reason}).ToArray(),offered,snapBudget=3,
                campRosterAge=1.52,campCoverage="four weak map-public rosters; no hidden occupancy",rune="Unavailable: punch consumer not yet validated",sinners="Excluded per n2: full encounter damage count Unknown",scope="declared utility priors; proposals/approval are not movement, hit or collection success"});
        }
    }
}
