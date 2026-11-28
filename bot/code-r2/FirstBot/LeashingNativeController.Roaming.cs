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
    internal static readonly bool HeroEncounterCostEnabled=Environment.GetEnvironmentVariable("N5_HERO_ENCOUNTER_COST")=="1";
    internal static readonly bool SideCampWaveExceptionEnabled=Environment.GetEnvironmentVariable("N5_SIDE_CAMP_WAVE_EXCEPTION")=="1";
    internal static readonly bool WaveReactiveEnabled=Environment.GetEnvironmentVariable("N5_WAVE_REACTIVE")=="1";
    internal static readonly bool SideCampsEnabled=Environment.GetEnvironmentVariable("N5_SIDE_CAMP")=="1";
    internal static readonly bool RoamingOptionsEnabled=Environment.GetEnvironmentVariable("N5_PHASE_ROAMING")=="1";
    // n4 roaming tuning (default OFF): rule-6 score ramp, provable R2/R5, gank requirement, split-push geometry.
    internal static readonly bool RoamingTuningEnabled=Environment.GetEnvironmentVariable("N5_ROAMING_TUNING")=="1";
    // Separate sub-flag (default OFF; USER ruling pending via n1): rule 6 unlocks rotation options from 15:00 in LANING.
    internal static readonly bool RoamingRule6UnlockEnabled=Environment.GetEnvironmentVariable("N5_ROAMING_RULE6_UNLOCK")=="1";
    private sealed class RoamingTuningState{public int Tick=-1;public bool OwnLaneContested;}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,RoamingTuningState> RoamingTuningStates=new();
    private const float RoamingUnitsPerMetre=39.37f; // config/travel-reference-inputs.json sourced conversion.
    private const float RoamingSpeedPrior=280; // Conservative developer travel estimate, not a route guarantee.
    private static void AddRoamingProducerCandidates(Actor a,Vector3 self)
    {
        if(!PhaseGateEnabled||!(RoamingOptionsEnabled||SideCampsEnabled))return;
        // Identity discovery only, existing shared ray budget unchanged. Enemy heroes
        // outside own range may earn team sight; no raw position is passed to policy.
        foreach(var e in RoamingOptionsEnabled?NativeCandidateInventory.For(NativeCandidateInventory.Hero):[])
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
        if(!PhaseGateEnabled||!PhaseTransitionFixEnabled&&!RoamingOptionsEnabled)return;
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
            if(RoamingTuningEnabled)
            {
                // n2 ruling: bounded to our own Walker being admitted THIS frame (ownWalker came from this frame).
                noWave=RoamingTuningPolicy.WalkerQuiet(true,noWave==false);noHero=RoamingTuningPolicy.WalkerQuiet(true,noHero==false);
                ownSafe=noWave==true&&noHero==true;
            }
        }
        var threatened=frame.AdmittedEntities.Where(e=>e.Kind=="Structure"&&e.StructureRole=="walker"&&e.Team==a.Team&&e.Lane!=a.Lane&&e.Alive==true)
            .FirstOrDefault(w=>RoamingProgressionEnabled
                // Progression (USER: detected early, before damage): an approach inside 3500 u counts, not only weapon range.
                ?threats.Length>0&&EarlyWalkerThreatFor(a,w,threats)
                :threats.Any(t=>Vector3.Distance(t.Position,w.Position)<=Math.Max(w.StructureRange??1300,1300)));
        int defenders=threatened==null?0:frame.AdmittedEntities.Count(e=>e.Kind=="AlliedHero"&&e.Team==a.Team&&e.Alive==true&&Vector3.Distance(e.Position,threatened.Position)<=1300);
        bool? otherRoaming=null;
        var otherLanes=new[]{1,4,6}.Where(l=>l!=a.Lane).ToArray();
        if(otherLanes.All(l=>Actors.Values.Any(x=>x.Team==a.Team&&x.Lane==l&&x.PhaseDecision!=null)))
            otherRoaming=otherLanes.All(l=>Actors.Values.Where(x=>x.Team==a.Team&&x.Lane==l).All(x=>x.PhaseDecision?.Phase>=GamePhase.ROAMING));
        bool? nearTower=null,pastRiver=null;float? nextTowerProgress=null;
        if(a.Front.TryValue(out float front)&&paths.TryGetValue(a.Lane,out var path))
        {
            pastRiver=front>=path.ProjectXY(new(0,0,0),a.Team).Progress;
            var next=frame.AdmittedEntities.Where(e=>e.Kind=="Structure"&&e.Team!=a.Team&&e.Lane==a.Lane&&e.Alive==true&&e.StructureRole is "guardian" or "walker"&&(!PhaseTransitionFixEnabled||e.StructureRole!="guardian"||!PhaseFallenGuardians.Contains((e.Team,a.Lane))))
                .OrderBy(e=>path.ProjectXY(e.Position,a.Team).Progress).FirstOrDefault();
            nextTowerProgress=next==null?null:path.ProjectXY(next.Position,a.Team).Progress;
            nearTower=nextTowerProgress is{} tower?MathF.Abs(tower-front)<=30*RoamingUnitsPerMetre:null;
            // Concern is an assessed danger, not merely a time trigger.
            if(observation.Safety.State==PhaseSafetyState.Dangerous)nearTower=true;
        }
        if(PhaseTransitionFixEnabled)nearTower=RoamingLaneAssessment.NearTowerOrConcern(a.Front.TryValue(out float knownFront)?knownFront:null,nextTowerProgress,observation.Safety.State);
        observation=observation with{RoamingRules=new(Fallen(a.Team==2?3:2),nearTower,Fallen(a.Team),ownSafe,pastRiver,
            observation.Safety.State==PhaseSafetyState.Dangerous?true:null,otherRoaming,threatened!=null,threatened==null?null:defenders<2,noWave,noHero)};
    }
    private sealed record OptionRefusal(string Kind,int Lane,uint Target,int? Camp,string Stage,string Reason);
    static partial void CollectRoamingPhaseCandidates(Actor a,PolicyFrame frame,PhaseGateDecision gate)
    {
        if(!(RoamingOptionsEnabled||SideCampsEnabled)||a.PhaseObservation==null||!a.Scene.Health.TryValue(out float hp)||!a.Scene.MaximumHealth.TryValue(out float max))return;
        var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(a.Handle);if(pawn is not{IsValid:true})return;
        var troops=WaveFrontDefinition.Grounded(LanePositioning.Troops(frame),ApprovedGroundMovement.ClassifierReference).ToArray();
        var paths=LaneGeometryCatalog.Current;
        var enemies=frame.AdmittedEntities.Where(e=>e.Kind=="EnemyHero"&&e.Alive==true).ToArray();
        var allies=frame.AdmittedEntities.Where(e=>e.Kind=="AlliedHero"&&e.Team==a.Team&&e.Alive==true).ToArray();
        var structures=frame.AdmittedEntities.Where(e=>e.Kind=="Structure"&&e.Team!=a.Team&&e.Alive==true)
            .Select(e=>new LaneStructure(e.Handle,e.Position,e.StructureRange,e.Lane,e.StructureType,e.StructureRole)).ToArray();
        double roamClock=GameRules.GameClock;
        var obs=new RoamingObservation(true,gate.Phase>=GamePhase.ROAMING||RoamingTuningPolicy.Rule6OptionUnlock(RoamingRule6UnlockEnabled,roamClock),roamClock,hp,max,[]);
        int candidate=0;var assessedOptions=new List<(RoamingAssessment Assessment,PhaseOption Option,ActivityKind Activity,Action? Selected,long Subject)>(24);
        OwnStructureSnap[]? ownSnaps=null;
        bool Safe(Vector3 p,int lane)=>SafeFor(p,lane,false);
        bool SafeFor(Vector3 p,int lane,bool defendWalker)
        {
            float? lag=null,teamLag=null;
            if(paths.TryGetValue(lane,out var path))
            {
                var wave=troops.Where(t=>t.Team==a.Team&&t.Lane==lane).Select(t=>path.ProjectXY(t.Position,a.Team).Progress).ToArray();
                if(wave.Length>0)lag=wave.Max()-path.ProjectXY(p,a.Team).Progress;
                if(SafeTeamFactsEnabled)
                {
                    // Team-known own grounded troopers in that lane (minimap allies), not only this bot's local ones.
                    float best=float.NegativeInfinity;
                    foreach(var t in TeamKnownGroundedTroops())if(t.Team==a.Team&&t.Lane==lane)best=MathF.Max(best,path.ProjectXY(t.Position,a.Team).Progress);
                    if(float.IsFinite(best))teamLag=best-path.ProjectXY(p,a.Team).Progress;
                }
            }
            float? nearby=allies.Length==0?null:allies.Min(e=>Vector3.Distance(e.Position,p));
            int? ownFarm=frame.Self.Hero?.Farm.NetWorth;
            bool strong=enemies.Any(e=>Vector3.Distance(e.Position,p)<=a.Range&&ownFarm is>0&&e.Hero?.Farm.NetWorth is{} enemyFarm&&enemyFarm>ownFarm.Value*1.3f);
            float? cover=null,enemyHero=null;
            if(SafeTeamFactsEnabled)
            {
                // The existing LaningPlay own-structure Covers rule (Walker inside its range; Guardian / base just behind).
                ownSnaps??=OwnStructures(a,frame).Select(Snap).ToArray();
                foreach(var sp in SafePositions(a,ownSnaps,p))
                    if(sp.Kind!=SafePositionKind.Wave&&LaningPlayPolicy.Covers(sp)&&LaningPlayPolicy.HealthScale(sp.HealthFraction)>0)cover=MathF.Min(cover??float.PositiveInfinity,sp.Distance);
                enemyHero=enemies.Length==0?null:enemies.Min(e=>Vector3.Distance(e.Position,p));
            }
            var facts=new RoamingStandFacts(lag,teamLag,nearby,strong,cover,enemyHero);
            bool localState=RoamingStandSafety.Assess(false,facts).State==PhaseSafetyState.Safe;
            // Flag OFF: exactly the previous expression (MayOccupy only after a Safe state).
            if(!SafeTeamFactsEnabled)return localState&&StructureSafetyRules.MayOccupy(p,hp/max,a.Team,troops,structures);
            bool teamState=RoamingStandSafety.Assess(true,facts).State==PhaseSafetyState.Safe;
            bool occupy=(localState||teamState)&&StructureSafetyRules.MayOccupy(p,hp/max,a.Team,troops,structures);
            bool local=localState&&occupy,team=teamState&&occupy;
            CountSafeTeamFacts(a,defendWalker,facts,local,team);
            return team;
        }
        var ownFriendlyWave=troops.Where(t=>t.Team==a.Team&&t.Lane==a.Lane).OrderByDescending(t=>paths[a.Lane].ProjectXY(t.Position,a.Team).Progress).FirstOrDefault();
        var ownTower=frame.AdmittedEntities.Where(e=>e.Kind=="Structure"&&e.Team!=a.Team&&e.Lane==a.Lane&&e.Alive==true&&e.StructureRole is "guardian" or "walker")
            .OrderBy(e=>paths[a.Lane].ProjectXY(e.Position,a.Team).Progress).FirstOrDefault();
        bool? ownCatchable=ownFriendlyWave==null?null:WaveReactivity.EstimatedCatchable(
            troops.Any(t=>t.Team!=a.Team&&t.Lane==a.Lane&&Vector3.Distance(t.Position,ownFriendlyWave.Position)<=1800),
            Vector3.Distance(frame.Self.Position,ownFriendlyWave.Position)/RoamingSpeedPrior);
        bool? ownAtTower=ownFriendlyWave==null||ownTower==null?null:Vector3.Distance(ownFriendlyWave.Position,ownTower.Position)<=Math.Max(1300,ownTower.StructureRange??1300);
        bool? ownPushedSafe=ownAtTower is null?null:ownAtTower==true&&gate.CanOffer(PhaseOption.CatchOwnWave)&&
            paths[a.Lane].ProjectXY(ownFriendlyWave!.Position,a.Team).Progress>paths[a.Lane].ProjectXY(frame.Self.Position,a.Team).Progress+300;
        // Own-team coverage may be observed publicly, but missing teammate facts are NOT unattended proof.
        var teammateHandles=Actors.Values.Where(x=>x.Team==a.Team&&x.Handle!=a.Handle).Select(x=>x.Handle).ToArray();
        bool completeAllies=teammateHandles.Length>0&&teammateHandles.All(h=>frame.AdmittedEntities.Any(e=>e.Handle==h&&e.Team==a.Team&&e.Alive is not null));
        bool? Unattended(Vector3 point)
        {
            if(allies.Any(e=>Vector3.Distance(e.Position,point)<=1200))return false;
            return completeAllies?true:null;
        }
        bool? ownUncovered=ownAtTower==false?false:ownAtTower==true&&ownTower!=null?Unattended(ownTower.Position):null;
        var refusals=new List<OptionRefusal>();var heroCostReceipts=new List<object>();var oneValueReceipts=new List<object>();
        if(OneValueUnitEnabled)
        {
            var ov=OneValueStates.GetValue(a,_=>new());ov.Tick=GlobalVars.TickCount;ov.HasWave=ownFriendlyWave!=null;
            if(ownFriendlyWave!=null){ov.Travel=Vector3.Distance(frame.Self.Position,ownFriendlyWave.Position)/RoamingSpeedPrior;ov.Allies=allies.Count(e=>Vector3.Distance(e.Position,ownFriendlyWave.Position)<=OneValueUnitPolicy.Priors.ShareRadiusUnits);}
        }
        if(RoamingTuningEnabled||RoamingProgressionEnabled)
        {
            // Plain bool for AppendPhaseOptions this tick; no frame retained. Contested: an enemy unit near our lane
            // wave or near one of our structures in this lane.
            var tuning=RoamingTuningStates.GetValue(a,_=>new());tuning.Tick=GlobalVars.TickCount;
            var anchors=frame.AdmittedEntities.Where(e=>e.Kind=="Structure"&&e.Team==a.Team&&e.Lane==a.Lane&&e.Alive==true).Select(e=>e.Position).ToList();
            if(ownFriendlyWave!=null)anchors.Add(ownFriendlyWave.Position);
            tuning.OwnLaneContested=frame.AdmittedEntities.Any(e=>e.Team!=a.Team&&e.Alive==true&&e.Kind is "Trooper" or "EnemyHero"&&anchors.Any(p=>Vector3.Distance(p,e.Position)<=1300));
            RecordProgressionContested(a,tuning.OwnLaneContested);
        }
        void Offer(RoamingOptionKind kind,PhaseOption option,ActivityKind activity,Vector3 destination,int lane,uint focus=0,float opportunity=1,float? damage=null,bool complete=false,Action? selected=null,bool catchable=false,bool approach=false,bool visibleMember=false,long subject=0,MapWideConsideration consideration=MapWideConsideration.None,float? walkerHealth=null,float? oneValue=null,int alliesOnIt=0)
        {
            // F4 (n2 condition 5): an option the gate unlocked but removed ONLY by the safe-area test (CatchOwnWave,
            // CatchOtherWave, OtherSafeCamp) stays a candidate and pays the not-Safe stand danger, as in (i).
            bool safetyRemoved=OneValueUnitEnabled&&gate.IsUnlocked(option)&&!gate.CanOffer(option)&&option is PhaseOption.CatchOwnWave or PhaseOption.CatchOtherWave or PhaseOption.OtherSafeCamp;
            if(!gate.CanOffer(option)&&!safetyRemoved||!RoamingOptionsEnabled&&option is not(PhaseOption.SideCamp or PhaseOption.CatchOwnWave)){refusals.Add(new(kind.ToString(),lane,focus,null,"PhaseGate","OptionLockedOrIneligible"));return;}
            var c=new RoamingCandidate((ulong)++candidate,kind,World(destination),focus,lane,SafeFor(destination,lane,kind==RoamingOptionKind.DefendWalker),true,Vector3.Distance(frame.Self.Position,destination)/RoamingSpeedPrior,opportunity,damage,complete)
            {CampApproach=approach,OtherCampApproach=approach&&kind==RoamingOptionKind.OtherSafeCamp&&OtherCampApproachEnabled,VisibleCampMemberAttack=visibleMember,CatchableWave=catchable,OwnLaneWave=kind==RoamingOptionKind.OtherWave&&lane==a.Lane,UnattendedWave=kind==RoamingOptionKind.OtherWave?Unattended(destination):null,
             OwnWaveUncoveredAtEnemyTower=ownUncovered,OwnWavePushedSafe=ownPushedSafe,OwnWaveCatchable=ownCatchable};
            int? admittedHeroCount=null;double? engagementSeconds=null;
            if(HeroEncounterCostEnabled&&kind is RoamingOptionKind.JoinFight or RoamingOptionKind.Gank)
            {
                // Existing detached admitted frame only. No new visibility/health/native query.
                admittedHeroCount=enemies.Count(e=>e.Fields.HasFlag(PolicyField.SelfLineOfFire)&&e.SelfLineOfFire&&Vector3.Distance(e.Position,destination)<=1300);
                var target=enemies.FirstOrDefault(e=>e.Handle==focus);
                if(target is not null&&target.Fields.HasFlag(PolicyField.ExactHeroResources)&&target.Fields.HasFlag(PolicyField.VisibleResources)&&target.VisibleHealth is>0&&float.IsFinite(a.Dps)&&a.Dps>0)
                    engagementSeconds=target.VisibleHealth.Value/a.Dps;
                heroCostReceipts.Add(new{kind=kind.ToString(),target=focus,admittedHeroCount,expectedEngagementSeconds=engagementSeconds,
                    estimate=HeroEncounterCost.Assess(hp,max,admittedHeroCount,engagementSeconds,damage),source="existing admitted hero facts plus declared DPS/time prior; not measured incoming damage or safe-exit proof"});
            }
            var assessed=RoamingPolicy.Assess(obs,c,HeroEncounterCostEnabled,admittedHeroCount,engagementSeconds,RoamingTuningPolicy.BasisScale(RoamingTuningEnabled&&!RoamingProgressionEnabled,kind,roamClock),OneValueUnitEnabled?oneValue:null); // USER 18:45: no time score ramp under progression; F1 shared unit
            if(!assessed.Eligible){refusals.Add(new(kind.ToString(),lane,focus,null,"Policy",assessed.Reason));return;}
            // F2 (n2 condition 3): under the flag, danger = the real-threat rule at the DESTINATION stand from the plan's
            // admitted damage field. No chord in prior units and no new path query; a candidate has no planned route
            // yet, so this is destination-only (stated in the receipt).
            float danger=OneValueUnitEnabled?DestinationRealThreat(a,frame,destination,hp,safetyRemoved):ScoreStructurePoint(a,frame.Self.Position,destination).Total;
            float healthCost=(1-hp/max)*8;
            if(OneValueUnitEnabled)oneValueReceipts.Add(new{kind=kind.ToString(),lane,target=focus,value=oneValue,travel=c.TravelSeconds,clear=OneValueUnitPolicy.Priors.ClearSeconds,
                share=OneValueUnitPolicy.Share(alliesOnIt),heroesOnIt=1+alliesOnIt,danger,dangerSource="real-threat at destination only; no planned route for an unchosen candidate",healthCost});
            assessed=assessed with{Score=assessed.Score-danger-healthCost};
            if(RoamingProgressionEnabled)
            {
                // Receipt tag only (USER 18:45: one shared formula; no consideration-specific score).
                if(kind==RoamingOptionKind.OtherSafeCamp&&consideration==MapWideConsideration.None)consideration=MapWideConsideration.GlobalFarm;
                if(consideration!=MapWideConsideration.None)assessed=assessed with{Reason=assessed.Reason+";MapWide:"+consideration+(walkerHealth is{} wh?";walkerHealth="+wh.ToString("0.00"):"")};
            }
            assessedOptions.Add((assessed,option,activity,selected,subject));
        }
        if(WaveReactiveEnabled&&SideCampWaveExceptionEnabled&&ownFriendlyWave!=null&&ownCatchable==true&&ownUncovered==true)
        {
            var ownPoint=paths[a.Lane].AtProgress(Math.Max(0,paths[a.Lane].ProjectXY(ownFriendlyWave.Position,a.Team).Progress-300),a.Team);ownPoint.Z=ownFriendlyWave.Position.Z;
            int ownAllies=allies.Count(e=>Vector3.Distance(e.Position,ownFriendlyWave.Position)<=OneValueUnitPolicy.Priors.ShareRadiusUnits); // F3/A1: excluding this bot
            Offer(RoamingOptionKind.OtherWave,PhaseOption.CatchOwnWave,ActivityKind.CatchWave,ownPoint,a.Lane,catchable:true,
                oneValue:OneValueUnitPolicy.Wave(Vector3.Distance(frame.Self.Position,ownPoint)/RoamingSpeedPrior,ownAllies),alliesOnIt:ownAllies);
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
            Offer(RoamingOptionKind.OtherWave,PhaseOption.CatchOtherWave,ActivityKind.CatchWave,point,lane,opportunity:(useful?1:.8f)/(1+supported),catchable:WaveReactivity.EstimatedCatchable(useful,Vector3.Distance(frame.Self.Position,point)/RoamingSpeedPrior),
                consideration:useful?MapWideConsideration.PushOutLane:MapWideConsideration.None,
                // F1/F3: souls per second; no enemy wave there = the existing 0.8 prior on the souls.
                oneValue:OneValueUnitPolicy.Value(OneValueUnitPolicy.Priors.WaveSouls*(useful?1:.8f),Vector3.Distance(frame.Self.Position,point)/RoamingSpeedPrior,OneValueUnitPolicy.Priors.ClearSeconds,
                    allies.Count(e=>Vector3.Distance(e.Position,wave.Position)<=OneValueUnitPolicy.Priors.ShareRadiusUnits)),alliesOnIt:allies.Count(e=>Vector3.Distance(e.Position,wave.Position)<=OneValueUnitPolicy.Priors.ShareRadiusUnits));
            var tower=RoamingTuningEnabled
                // Public geometry: the enemy lane tower whose range holds our wave; aggro is not admitted that far away.
                ?frame.AdmittedEntities.Where(e=>e.Kind=="Structure"&&e.Team!=a.Team&&e.Lane==lane&&e.Alive==true&&e.StructureRole is "guardian" or "walker"
                    &&Vector3.Distance(e.Position,wave.Position)<=(e.StructureRange??1300))
                    .OrderBy(e=>Vector3.DistanceSquared(e.Position,wave.Position)).FirstOrDefault()
                :frame.AdmittedEntities.Where(e=>e.Kind=="Structure"&&e.Team!=a.Team&&e.Lane==lane&&e.Alive==true&&e.Fields.HasFlag(PolicyField.VisibleStructureTarget)&&e.StructureTankedByFriendly==true)
                .OrderBy(e=>Vector3.DistanceSquared(e.Position,wave.Position)).FirstOrDefault();
            if(RoamingTuningEnabled&&tower!=null&&!RoamingTuningPolicy.SplitPushEligible(true,useful,enemies.Any(e=>Vector3.Distance(e.Position,wave.Position)<=1300)))tower=null;
            if(!useful&&tower!=null)
            {
                bool walkerTarget=tower.StructureRole=="walker";
                float? walkerHealth=walkerTarget&&tower.Fields.HasFlag(PolicyField.VisibleResources)?tower.VisibleHealthFraction:null;
                float? towerHealth=tower.Fields.HasFlag(PolicyField.VisibleResources)?tower.VisibleHealth:null;
                Offer(RoamingOptionKind.SplitPush,PhaseOption.SplitPush,ActivityKind.PressureStructure,point,lane,tower.Handle,opportunity:1,
                    consideration:walkerTarget?MapWideConsideration.KillEnemyWalker:MapWideConsideration.PushOutLane,walkerHealth:walkerHealth,
                    oneValue:OneValueUnitPolicy.SplitPush(Vector3.Distance(frame.Self.Position,point)/RoamingSpeedPrior,a.Dps,towerHealth,tower.StructureRole));
            }
        }
        foreach(var walker in frame.AdmittedEntities.Where(e=>e.Kind=="Structure"&&e.StructureRole=="walker"&&e.Team==a.Team&&e.Alive==true))
        {
            var threat=frame.AdmittedEntities.Where(e=>e.Team!=a.Team&&e.Alive==true&&e.Kind is "Trooper" or "EnemyHero")
                .OrderBy(e=>Vector3.DistanceSquared(e.Position,walker.Position)).FirstOrDefault();
            if(threat==null||walker.Lane is not{} lane||!paths.TryGetValue(lane,out var path))continue;
            bool late=Vector3.Distance(threat.Position,walker.Position)<=Math.Max(1300,walker.StructureRange??1300);
            bool early=RoamingProgressionEnabled&&!late&&EarlyWalkerThreatFor(a,walker,[threat]);
            if(!late&&!early)continue;
            var point=path.AtProgress(MathF.Max(0,path.ProjectXY(walker.Position,a.Team).Progress-400),a.Team);point.Z=walker.Position.Z;
            // F6: priority through value only; with oneValue set the fixed basis 16 is unused under the flag.
            var defence=OneValueUnitEnabled?OneValueWalker(walker,frame.AdmittedEntities.ToArray(),a.Team,point,frame.Self.Position,a.Handle):(WalkerDefenceEstimate?)null;
            Offer(RoamingOptionKind.DefendWalker,PhaseOption.DefendWalker,ActivityKind.DefendStructure,point,lane,threat.Handle,
                consideration:RoamingProgressionEnabled?MapWideConsideration.ProtectWalkerEarly:MapWideConsideration.None,oneValue:defence?.Value,alliesOnIt:defence?.Defenders??0);
        }
        foreach(var enemy in enemies.Take(6))
        {
            var nearby=allies.Where(e=>Vector3.Distance(e.Position,enemy.Position)<=1300).ToArray();
            if(nearby.Length==0&&!RoamingTuningEnabled)continue;
            var offset=frame.Self.Position-enemy.Position;if(offset.LengthSquared()>.01f)offset=Vector3.Normalize(offset)*MathF.Min(a.Range*.8f,700);
            var point=enemy.Position+offset;
            bool beatable=RoamingTuningEnabled
                // Gank needs no ally already there (that is JoinFight): weaker by visible health, or outnumbered on our arrival.
                ?RoamingTuningPolicy.GankEligible(enemy.VisibleHealthFraction,hp/max,nearby.Length,enemies.Count(e=>Vector3.Distance(e.Position,enemy.Position)<=1300))
                :enemy.VisibleHealthFraction is{} fraction&&fraction<hp/max&&nearby.Length>=1;
            var consideration=MapWideConsideration.None;
            if(RoamingProgressionEnabled)
            {
                // Peel: a teammate near this enemy is outnumbered, and our arrival makes it at least even.
                var ganked=nearby.FirstOrDefault(ally=>RoamingProgressionPolicy.TeammateGanked(enemies.Count(e=>Vector3.Distance(e.Position,ally.Position)<=1300),allies.Count(e=>Vector3.Distance(e.Position,ally.Position)<=1300)));
                if(ganked!=null&&RoamingProgressionPolicy.PeelViable(enemies.Count(e=>Vector3.Distance(e.Position,ganked.Position)<=1300),allies.Count(e=>Vector3.Distance(e.Position,ganked.Position)<=1300)))
                {beatable=true;consideration=MapWideConsideration.PeelGankedTeammate;}
                else if(beatable&&RoamingProgressionPolicy.TeamFight(nearby.Length,enemies.Count(e=>Vector3.Distance(e.Position,enemy.Position)<=1300)))consideration=MapWideConsideration.PeelTeamFight;
            }
            if(!beatable)continue;
            bool fighting=nearby.Any(e=>Vector3.Distance(e.Position,enemy.Position)<800)||consideration==MapWideConsideration.PeelGankedTeammate;
            float? fightValue=OneValueUnitEnabled?OneValueFight(a,enemy,point,nearby,enemies,hp,max,roamClock,frame.Self.Position).Value:null; // F5
            Offer(fighting?RoamingOptionKind.JoinFight:RoamingOptionKind.Gank,fighting?PhaseOption.JoinFight:PhaseOption.Gank,fighting?ActivityKind.FightHero:ActivityKind.Gank,point,enemy.Lane??a.Lane,enemy.Handle,Math.Clamp(hp/max,0,1),consideration:consideration,oneValue:fightValue,alliesOnIt:nearby.Length);
        }
        int directSnaps=CollectPhaseCamps(a,frame,gate,RoamingOptionsEnabled,(kind,option,activity,destination,lane,focus,opportunity,damage,complete,selected,approach,visibleMember,camp)=>Offer(kind,option,activity,destination,lane,focus,opportunity,damage,complete,selected,approach:approach,visibleMember:visibleMember,subject:camp+1),Safe,(camp,reason)=>refusals.Add(new("Camp",a.Lane,0,camp,"Collector",reason)));
        var memory=CampMemories.GetValue(a,_=>new());
        var beforeWaveAdjustment=assessedOptions.Select(x=>x.Assessment).ToArray();
        for(int i=0;i<assessedOptions.Count;i++)
        {var item=assessedOptions[i];assessedOptions[i]=(WaveReactivity.Adjust(WaveReactiveEnabled&&SideCampWaveExceptionEnabled,item.Assessment,beforeWaveAdjustment,SideCampWaveExceptionEnabled),item.Option,item.Activity,item.Selected,item.Subject);}
        int snapAttempts=directSnaps,offered=0;
        foreach(var option in assessedOptions.OrderByDescending(x=>x.Assessment.Score).ThenBy(x=>x.Assessment.Candidate.Id))
        {
            if(snapAttempts++>=3){var denied=option.Assessment.Candidate;refusals.Add(new(denied.Kind.ToString(),denied.Lane,denied.Target,null,"Snap","SharedSnapBudgetExhausted"));break;}
            a.Snaps++;
            var assessed=option.Assessment;var c=assessed.Candidate;
            if(Nav.GetNearestPoint(Vector(c.Destination),maxDistance:250,hull:0) is not{} point){refusals.Add(new(c.Kind.ToString(),c.Lane,c.Target,null,"Snap","NoPointWithin250"));continue;}
            var choice=new PositionChoice(true,(int)c.Id,PositionEstimate.From(point,SourceId.NativeRouteSample,estimated:true),Estimate.From(assessed.Score,SourceId.Utility),false,EstimateStatus.Estimated);
            if(OfferPhasePlan(a,new(option.Option,option.Activity,choice,c.Target,c.Target!=0,assessed.Score,assessed.Reason,(int)c.Id){StableSubject=option.Subject},option.Selected,UtilityWinnerLabel.Roam(c.Kind)))offered++;
        }
        ReceiptSafeTeamFacts(a,frame.Time);
        if(frame.Time>=memory.NextReceipt)
        {
            memory.NextReceipt=frame.Time+1;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_ROAMING_OPTIONS",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,tick=GlobalVars.TickCount,phase=gate.Phase.ToString(),clock=GameRules.GameClock,
                roamingTuning=RoamingTuningEnabled,safeTeamFacts=SafeTeamFactsEnabled,rule6Unlock=RoamingRule6UnlockEnabled,oneValueUnit=OneValueUnitEnabled,oneValue=oneValueReceipts,oneValueW=OneValueUnitPolicy.W,progression=RoamingProgressionEnabled,progressionTargetShare=RoamingProgressionPolicy.TargetShare(roamClock),progressionMapWide=RoamingProgressionPolicy.MapWide(roamClock),progressionPromoted=ProgressionPromoted.Contains(a.Handle),rule6Ramp=RoamingTuningPolicy.Ramp(roamClock),ownLaneContested=RoamingTuningStates.TryGetValue(a,out var rt)&&rt.Tick==GlobalVars.TickCount?(bool?)rt.OwnLaneContested:null,heroEncounterCosts=heroCostReceipts,heroEncounterCost=HeroEncounterCostEnabled,heroDpsPrior=HeroEncounterCost.DpsPerEnemy,heroDefaultEngagementSeconds=HeroEncounterCost.DefaultEngagementSeconds,heroMaximumEngagementSeconds=HeroEncounterCost.MaximumEngagementSeconds,heroExitHealthFloor=SustainedRetreatPolicy.HealthFloor,waveReactive=WaveReactiveEnabled,sideCampException=SideCampWaveExceptionEnabled,ownPushedSafe,ownCatchable,ownUncovered,completeAllies,catchableEstimateSeconds=15,maximumCampDiscount=WaveReactivity.MaximumCampDiscount,scored=assessedOptions.Select(x=>new{campApproach=x.Assessment.Candidate.CampApproach,catchable=x.Assessment.Candidate.CatchableWave,unattended=x.Assessment.Candidate.UnattendedWave,kind=x.Assessment.Candidate.Kind.ToString(),x.Assessment.Candidate.Lane,x.Assessment.Candidate.Target,x.Assessment.Score,x.Assessment.Reason}).ToArray(),offered,refusals=refusals.ToArray(),snapBudget=3,
                campRosterAge=1.52,campCoverage="four weak map-public rosters; no hidden occupancy",rune=RuneOptionEnabled?"Separate flagged own-sight heavy-melee option; collection requires native evidence":"Disabled: N5_PHASE_RUNE=0",sinners="Excluded per n2: full encounter damage count Unknown",scope="declared utility priors; proposals/approval are not movement, hit or collection success"});
        }
    }
}
