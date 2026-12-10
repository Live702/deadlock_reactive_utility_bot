using EntityKind=Bot.Contracts.EntityKind;
using Bot.Contracts;
using Bot.Utility;
using Bot.Perception;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Perception.Legacy;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using System.Numerics;
internal static partial class LeashingNativeController
{
    private static readonly bool SustainedStructureFireEnabled=Environment.GetEnvironmentVariable("N5_SUSTAINED_STRUCTURE_FIRE")=="1";
    private static readonly bool SustainedSightPriorityEnabled=Environment.GetEnvironmentVariable("N5_SUSTAINED_SIGHT_PRIORITY")=="1";
    private static readonly bool SustainedWorkingRangeEnabled=Environment.GetEnvironmentVariable("N5_SUSTAINED_WORKING_RANGE")=="1";
    private static void PrioritizeSustainedStructureSensing(Actor a,Vector3 self)
    {
        if(!SustainedSightPriorityEnabled||!SustainedStructureFireEnabled||!PhaseGateEnabled||HasActiveCampInspection(a))return;
        // Exactly ONE existing candidate moves ahead of enemy LOS work. Same actor,
        // consumer, cache and global trace quotas; no extra query or admission lease.
        SustainedStructureSightPriority.Promote(a.Candidates,
            e=>e.TeamNum!=a.Team&&e.IsAlive&&(e.Schema is DeadworksManaged.Game.Schema.CNPC_TrooperBoss or DeadworksManaged.Game.Schema.CNPC_Boss_Tier2),
            e=>Vector3.DistanceSquared(self,e.Position),TeamKnowledge.ObserverRange);
    }
    private static readonly bool AbilityIntentEnabled=Environment.GetEnvironmentVariable("N5_UTILITY_ABILITY_INTENT")=="1"&&!MetaBot.ReplicaDisable.Abilities;
    private static MessageEnvelope DamageEnvelope(Actor a)
    {var now=UtilityNow();return new(a.UtilityGoals.Actor,now,new(now.Tick.Value+16),new(checked(++a.UtilityObservation)),new(1),new(0));}
    private static Fact<T> DamageFact<T>(MessageEnvelope e,T value)=>new(KnowledgeState.Known,new(true,value),default,
        new(new(e.Issued,e.ExpiresAfterTick,e.Observation),EvidenceSource.SharedAssessment,new(new(e.Observation.Value),new(e.Observation.Value),e.Observation)));
    private static void CollectSustainedPressure(Actor a,CCitadelPlayerPawn pawn,PolicyFrame frame,TrooperObservation[] grounded)
    {
        a.SustainedPressureCommit=false;a.SustainedHealthRetreatSuppressed=false;
        if(!SustainedStructureFireEnabled||!PhaseGateEnabled||!a.WeaponRangeVerified||a.PhaseDecision is null)return;
        var envelope=DamageEnvelope(a);var targets=new List<SustainedPressureTarget>();var points=new Dictionary<uint,PositionChoice>();var rallies=new HashSet<uint>();
        bool? heroDamage=CurrentSustainedHeroDamage(a,frame);
        float? healthFraction=Estimate.Divide(a.Scene.Health,a.Scene.MaximumHealth).TryValue(out float ownFraction)?ownFraction:null;
        float workingRange=SustainedFireGeometry.WorkingRange(a.Range,SustainedWorkingRangeEnabled);
        bool slam=a.StructureWindupBonus>0;var gates=new Dictionary<string,int>();
        // n2 22:13 refusal rows: per tower candidate, its handle, role and tank state with the reason (diagnostic only).
        var refusalRows=new List<object>(4);uint currentTower=0;
        void Refuse(string reason)
        {
            gates[reason]=gates.GetValueOrDefault(reason)+1;
            ObservedEntity? seen=a.Admitted.TryGetValue(currentTower,out var known)?known:null;
            bool sight=seen?.Fields.HasFlag(PolicyField.VisibleStructureTarget)==true;
            refusalRows.Add(new{target=currentTower,role=seen?.Fields.HasFlag(PolicyField.StructureIdentity)==true?seen.StructureRole:null,reason,
                tankedByFriendlyTrooper=sight?seen!.StructureTankedByFriendly:null,targetsSelf=sight?seen!.StructureTargetsSelf:null});
        }
        uint windowTarget=TankedTowerNotDiveEnabled&&TowerWindows.TryGetValue(a.Handle,out var openWindow)?openWindow.Target:0;bool windowTargetSeen=false;
        int towerCandidates=0;int tradeGateChecked=0,tradeGateUnknownAllowed=0;int snapQueries=0;const int maximumSnapQueries=2;
        foreach(var t in a.Scene.Targets)
        {
            if(t.Class!=LeashTargetClass.Tower)continue;
            towerCandidates++;currentTower=t.Handle;if(t.Handle==windowTarget)windowTargetSeen=true;
            TowerTradeDecision? sharedTrade=null;
            if(SustainTradeGateEnabled&&a.Trade is{} trade&&trade.SustainedAssessmentTick==GlobalVars.TickCount)
                trade.SustainedAssessments.TryGetValue(t.Handle,out sharedTrade);
            if(SustainTradeGateEnabled){tradeGateChecked++;if(sharedTrade is null||sharedTrade.Reason!="PositiveSupportedTrade"&&SustainedTradeGate.Allows(true,sharedTrade))tradeGateUnknownAllowed++;}
            var window=ActiveTowerWindow(a,t.Handle); // n2 22:13 (3): inside its bound, value gates do not release a valid window
            if(window is null&&!SustainedTradeGate.Allows(SustainTradeGateEnabled,sharedTrade))
            {Refuse("NetValue:"+sharedTrade!.Reason);continue;}
            if(a.HotView.Active||slam){Refuse("Emergency");if(window!=null)ReleaseTowerWindow(a,"Emergency");continue;}
            if(!t.Alive||t.AdmittedTick!=GlobalVars.TickCount||!t.Position.HasValue){Refuse("TargetNotCurrentAlivePosition");continue;}
            if(!a.Admitted.TryGetValue(t.Handle,out var e)||e.Team==a.Team||e.Alive!=true){Refuse("NotAdmittedAliveEnemy");continue;}
            if(window!=null&&TowerWindowInvalid(a,e,window,healthFraction,false) is{} invalid)
            {
                ReleaseTowerWindow(a,invalid);window=null;
                if(!SustainedTradeGate.Allows(SustainTradeGateEnabled,sharedTrade)){Refuse("NetValue:"+sharedTrade!.Reason);continue;} // released: the ordinary gate applies again
            }
            if(window!=null)TouchTowerWindow(a,window,e,pawn.Position);
            // An active window inside its 0.5 s unobserved-tank grace (TowerWindowInvalid owns that decision) keeps its offer.
            bool graced=window!=null&&!e.Fields.HasFlag(PolicyField.VisibleStructureTarget);
            if(!graced&&!e.Fields.HasFlag(PolicyField.VisibleStructureTarget)){Refuse("NoCurrentStructureSight");continue;}
            if(!graced&&e.StructureTankedByFriendly!=true){Refuse(e.StructureTargetsSelf==true?"StructureTargetsSelf":"NoObservedFriendlyTank");continue;}
            if(e.EvidenceAt is not{} seen||frame.Time<seen||frame.Time-seen>.25f){Refuse("StaleStructureSight");continue;}
            // Actual admitted grounded friendly wave inside the public range, not an allied hero tanking.
            bool wave=grounded.Any(g=>g.Team==a.Team&&g.Alive&&g.Lane==e.Lane&&Vector3.Distance(g.Position,e.Position)<=(e.StructureRange??1300));
            if(!wave&&window is null){Refuse("NoGroundedFriendlyWaveInRange");continue;}
            int allies=frame.AdmittedEntities.Count(ally=>ally.Handle!=a.Handle&&ally.Kind is "AlliedHero" or "AllyHero"&&ally.Team==a.Team&&ally.Alive==true&&Vector3.Distance(ally.Position,e.Position)<=(e.StructureRange??1300));
            bool rally=e.Lane!=a.Lane;
            if(rally&&!SustainedPressurePolicy.CanRally(a.PhaseDecision.CanOffer(PhaseOption.RallyStructure),allies,SustainedFireFacts.StructureHealthFraction(e))){Refuse("RallyNotEligible");continue;}
            // n8 20:37: cap the stand inside the native player-damage range of Guardians and Walkers.
            string? role=e.Fields.HasFlag(PolicyField.StructureIdentity)?e.StructureRole:null;var limit=TowerLimitFor(t.Handle,role);float towerRange=SustainedFireGeometry.CappedRange(workingRange,limit);
            var raw=window!=null?World(window.Stand):SustainedFireGeometry.Stand(World(pawn.Position),World(t.Position.Value),towerRange);if(raw is null){Refuse("InvalidStandGeometry");continue;}
            Vector3 proposed=Vector(raw.Value);bool holding=Vector3.Distance(proposed,pawn.Position)<=25;
            if(window is null&&!holding&&snapQueries>=maximumSnapQueries){Refuse("SnapBudget");continue;}
            // A persisted window reuses its already-snapped stand: no new nav query.
            Vector3? snap=window!=null?window.Stand:holding?pawn.Position:Nav.GetNearestPoint(proposed,maxDistance:250,hull:0);if(window is null&&!holding){a.Snaps++;snapQueries++;}
            if(snap is not{} stand||!PositionEstimate.Finite(stand)){Refuse("SnapFailed");continue;}
            if(window is null&&StandSnap3DEnabled&&!StandValid3D(stand,t.Position.Value,limit,workingRange)&&
                Snap3DAlternate(pawn.Position,t.Position.Value,towerRange,limit,workingRange,ref snapQueries,a) is{} alternate)stand=alternate;
            if(Vector3.Distance(stand,t.Position.Value)>workingRange*.95f){Refuse("SnappedStandOutsideWorkingRange");continue;}
            if(Vector3.Distance(stand,t.Position.Value)>limit.DamageCap){Refuse("SnappedStandOutsideNativeDamageRange");continue;}
            if(!SustainedFireGeometry.HeightAllowed(limit,stand.Z,t.Position.Value.Z)){Refuse("StandBelowGuardianHeight");continue;}
            var danger=ScoreStructurePoint(a,pawn.Position,stand);if(!float.IsFinite(danger.Total)){Refuse("InvalidDanger");continue;}
            var id=LegacyTargetChoiceCapture.Identity(t.Handle,a.UtilityMatch);
            targets.Add(new(id,DamageFact(envelope,true),DamageFact(envelope,true),DamageFact(envelope,World(stand)),DamageFact(envelope,true),DamageFact(envelope,new Units(Vector3.Distance(pawn.Position,t.Position.Value)))){NearbyAlliedHeroes=DamageFact(envelope,allies)});
            points[t.Handle]=new(true,91,PositionEstimate.From(stand,SourceId.NativeRouteSample),K(SustainedPressurePolicy.CommitmentScore+SustainedPressurePolicy.NearbyAllyBonus(allies)-danger.Total-(rally?Vector3.Distance(pawn.Position,t.Position.Value)*.003f:0)),false,EstimateStatus.Estimated,HoldOnly:holding);
            if(rally)rallies.Add(t.Handle);
        }
        var current=a.Focus!=0?new Optional<EntityRef>(true,LegacyTargetChoiceCapture.Identity(a.Focus,a.UtilityMatch)):default;
        var observation=new SustainedPressureObservation(envelope,DamageFact(envelope,a.HotView.Active),DamageFact(envelope,slam),current,new(targets.ToArray()));
        var decision=SustainedPressurePolicy.Choose(true,observation);
        if(decision.Commit&&decision.Target.HasValue&&points.TryGetValue((uint)decision.Target.Value.Id.Value,out var point))
        {
            uint target=(uint)decision.Target.Value.Id.Value;bool rally=rallies.Contains(target);
            // F7 (run 116: 10 windows, 0 arrived, 0 landed; the bot was 1,000-1,700 u away and walked elsewhere): the window
            // opened when the plan was OFFERED, so it ran while another option won. It now opens only when this plan is SELECTED.
            Action? onSelected=rally||!point.Point.HasValue?null:()=>{if(a.Admitted.TryGetValue(target,out var selectedTower))OpenTowerWindow(a,frame,selectedTower,point.Point!.Value);};
            bool offered=OfferPhasePlan(a,new(rally?PhaseOption.RallyStructure:PhaseOption.TankSupportedTower,ActivityKind.PressureStructure,point,target,true,
                point.Score.TryValue(out float score)?score:decision.Score,rally?"RallyDamagedTankedStructureWithAllies":decision.Reason,CandidateId:rally?92:91),onSelected,winnerLabel:rally?UtilityWinnerLabel.Phase(PhaseOption.RallyStructure,"SustainedStructureRally"):UtilityWinnerLabel.Phase(PhaseOption.TankSupportedTower,"SustainedStructurePressure"));
            a.SustainedPressureCommit=offered&&!rally;
            a.SustainedHealthRetreatSuppressed=a.SustainedPressureCommit&&SustainedRetreatPolicy.MaySuppressHealthRetreat(healthFraction,heroDamage);
        }
        if(windowTarget!=0&&!windowTargetSeen)ReleaseTowerWindow(a,"TargetNotCurrent");
        EvidenceJournalWorker.EnqueueDiagnostic("N5_SUSTAINED_PRESSURE",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,decision,a.SustainedPressureCommit,
            sustainTradeGate=SustainTradeGateEnabled,tradeGateChecked,tradeGateUnknownAllowed,tradeAssessmentTick=a.Trade?.SustainedAssessmentTick,weaponVDataRange=a.Range,tacticalWorkingRange=workingRange,workingRangeFlag=SustainedWorkingRangeEnabled,ordinaryRetreatSuppressed=a.SustainedHealthRetreatSuppressed,healthFraction,heroDamage,healthFloor=SustainedRetreatPolicy.HealthFloor,heroDamageMemory=SustainedRetreatPolicy.HeroDamageMemorySeconds,candidates=targets.Count,towerCandidates,refusals=gates,refusalRows,sightPriority=SustainedSightPriorityEnabled,firstSensingCandidate=a.Candidates.Count>0?a.Candidates[0].EntityHandle:0,snapQueries,maximumSnapQueries,scope="current admitted friendly-wave tank; hot stove/slam cancel; finite danger cost kept; native firing/damage unproven"});
    }
    private static void RecordSustainedHeroDamage(Actor a,uint attacker)
    {
        if(!SustainedStructureFireEnabled||attacker==0||!a.Admitted.TryGetValue(attacker,out var seen)
            ||seen.Kind!="EnemyHero"||seen.Team==a.Team||seen.EvidenceAt is not{} at
            ||GlobalVars.CurTime<at||GlobalVars.CurTime-at>.25f)return;
        // Owned health-loss callback + already-admitted identity; no native
        // attacker lookup, hidden position, or telemetry-queue dependence.
        a.SustainedHeroDamager=attacker;a.SustainedHeroDamageLife=a.Life;a.SustainedHeroDamageAt=GlobalVars.CurTime;
    }
    private static bool CurrentSustainedHeroDamage(Actor a,PolicyFrame frame)
    {
        float now=GlobalVars.CurTime;
        if(a.SustainedHeroDamageLife!=a.Life||now<a.SustainedHeroDamageAt
            ||now-a.SustainedHeroDamageAt>SustainedRetreatPolicy.HeroDamageMemorySeconds)return false;
        foreach(var seen in frame.AdmittedEntities)
            if(seen.Handle==a.SustainedHeroDamager&&seen.Kind=="EnemyHero"&&seen.Team!=a.Team
                &&seen.EvidenceAt is{} at&&frame.Time>=at&&frame.Time-at<=.25f)return true;
        return false;
    }
    private static readonly Dictionary<uint,(int Tick,AbilityUseIntentReceipt? Receipt,uint Life)> AbilityIntentReceipts=new();
    private static void PublishUtilityAbilityIntent(Actor a,PolicyFrame frame)
    {
        a.AbilityIntent=null;if(!AbilityIntentEnabled)return;
        var envelope=DamageEnvelope(a);
        foreach(var t in a.Scene.Targets)
        {
            if(t.Handle!=a.Focus||!t.Alive||t.AdmittedTick!=GlobalVars.TickCount||!a.Admitted.TryGetValue(t.Handle,out var admitted)||admitted.Team==a.Team||admitted.EvidenceAt is not{} seen||frame.Time<seen||frame.Time-seen>.25f)continue;
            var kind=t.Class==LeashTargetClass.Hero?EntityKind.Hero:t.Class==LeashTargetClass.Tower?EntityKind.OtherStructure:EntityKind.Trooper;
            var o=new AbilityOpportunityObservation(envelope,new(a.Decision),LegacyTargetChoiceCapture.Identity(t.Handle,a.UtilityMatch),DamageFact(envelope,kind),
                DamageFact(envelope,true),DamageFact(envelope,t.InPrimaryRange),DamageFact(envelope,a.Activity!=ActivityKind.RetreatHeal&&!a.HotView.Active&&a.StructureWindupBonus<=0));
            a.AbilityIntent=AbilityOpportunityPolicy.Choose(true,o);break;
        }
        var receipt=AbilityUseIntentReceipt.From(a.AbilityIntent);int nowTick=GlobalVars.TickCount;
        var last=AbilityIntentReceipts.TryGetValue(a.Handle,out var prior)?prior:(Tick:-1,Receipt:(AbilityUseIntentReceipt?)null,Life:a.Life);
        if(last.Life!=a.Life)last=(-1,null,a.Life);
        if(!AbilityUseIntentReceipt.ShouldEmit(receipt,last.Receipt,nowTick,last.Tick))return;
        AbilityIntentReceipts[a.Handle]=(nowTick,receipt,a.Life);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_UTILITY_ABILITY_INTENT",new{actor=a.Handle,life=a.Life,tick=nowTick,intent=receipt,
            scope="opportunity only; port must validate ability-specific target/range/LOS/readiness/resources; no cast proof"});
    }
    internal static AbilityUseIntent? ReadUtilityAbilityIntent(uint pawn,int tick)
    {
        if(!AbilityIntentEnabled||!Actors.TryGetValue(pawn,out var a)||!a.Scene.Alive||a.AbilityIntent is not{} intent||
            intent.Envelope.Actor.Life.Value!=a.Life||tick<intent.Envelope.Issued.Tick.Value||tick>intent.Envelope.ExpiresAfterTick.Value||
            !intent.Focus.Target.HasValue||intent.Focus.Target.Value.Id.Value!=a.Focus||a.HotView.Active||a.StructureWindupBonus>0)return null;
        foreach(var t in a.Scene.Targets)if(t.Handle==a.Focus&&t.Alive&&t.AdmittedTick==tick&&t.InPrimaryRange)return intent;
        return null;
    }
    // N5_STAND_SNAP_3D (J19 part C, n2 08:32): the planar stand is built at OUR Z and the 250 u Nav snap can drop it onto
    // lower lane ground or slide it sideways, so the snapped point failed the 3-D damage cap (run 120:
    // SnappedStandOutsideNativeDamageRange 28) or the Guardian height gate (StandBelowGuardianHeight 23). When the first
    // snap fails, try bounded alternates: at the TOWER's height, at 0.8 / 0.7 / 0.6 x the capped range, on the same bearing
    // and then +/-30 deg. Keep the first that passes the same three checks. At most StandSnap3DExtraQueries more snaps.
    internal static readonly bool StandSnap3DEnabled=Environment.GetEnvironmentVariable("N5_STAND_SNAP_3D")=="1";
    internal const int StandSnap3DExtraQueries=4;
    private static bool StandValid3D(Vector3 stand,Vector3 tower,TowerDamageLimit limit,float workingRange)
        =>Vector3.Distance(stand,tower)<=MathF.Min(workingRange*.95f,limit.DamageCap)&&SustainedFireGeometry.HeightAllowed(limit,stand.Z,tower.Z);
    private static Vector3? Snap3DAlternate(Vector3 self,Vector3 tower,float range,TowerDamageLimit limit,float workingRange,ref int snapQueries,Actor a)
    {
        var flat=new Vector2(self.X-tower.X,self.Y-tower.Y);if(flat.LengthSquared()<1||!float.IsFinite(range)||range<=0)return null;
        float bearing=MathF.Atan2(flat.Y,flat.X);int used=0;
        foreach(float turn in new[]{0f,30f,-30f})
        foreach(float fraction in new[]{.8f,.7f,.6f})
        {
            if(used>=StandSnap3DExtraQueries)return null;
            float b=bearing+turn*MathF.PI/180,r=range*fraction;
            var raw=new Vector3(tower.X+MathF.Cos(b)*r,tower.Y+MathF.Sin(b)*r,tower.Z); // the tower's height, not ours
            used++;snapQueries++;a.Snaps++;
            if(Nav.GetNearestPoint(raw,maxDistance:250,hull:0) is{} p&&PositionEstimate.Finite(p)&&StandValid3D(p,tower,limit,workingRange))return p;
        }
        return null;
    }
    // N5_PRESSURE_REAL_PLAN (J19, run 120: the targeted TankSupportedTower plan was offered 76 times and selected 0: the
    // legacy PressureStructure option won 64 of those plans at about 9-10). The two options are the same intent, priced on
    // two scales: the legacy option carries n4's one-value F7 tower value, the targeted plan the older 30 - stand-danger
    // scale. Only the targeted plan can deliver damage (focus, stand inside the native limits, window on selection). One
    // value: the targeted plan for tower T takes max(own, legacy), and the legacy option aimed at T (or at nothing) is
    // unscored.
    internal static readonly bool PressureRealPlanEnabled=Environment.GetEnvironmentVariable("N5_PRESSURE_REAL_PLAN")=="1";
    private static void ApplyPressureRealPlan(Actor a)
    {
        if(!PressureRealPlanEnabled||a.PhaseOptionCount<=3)return;
        var legacy=a.Options[1];
        if(legacy.Key.Kind!=ActivityKind.PressureStructure||!legacy.Score.TryValue(out float legacyScore))return;
        for(int i=3;i<a.PhaseOptionCount;i++)
        {
            var o=a.Options[i];
            if(o.Key.Kind!=ActivityKind.PressureStructure||o.Key.Goal/1000!=(int)PhaseOption.TankSupportedTower||!o.Score.TryValue(out float real))continue;
            if(legacy.Key.Target!=0&&legacy.Key.Target!=o.Key.Target)continue;
            float value=MathF.Max(real,legacyScore);
            a.Options[i]=o with{Score=Estimate.From(value,SourceId.Utility,estimated:true)};
            a.Options[1]=legacy with{Score=default,Reason=UnscoredReason.MechanicallyUnavailable};
            if(GlobalVars.CurTime>=a.PressureRealPlanReceiptAt){a.PressureRealPlanReceiptAt=GlobalVars.CurTime+1;
                EvidenceJournalWorker.EnqueueDiagnostic("N5_PRESSURE_REAL_PLAN",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,target=o.Key.Target,realScore=real,legacyScore,value,
                    scope="targeted tank-supported tower plan takes the one pressure value; the duplicate legacy pressure option is unscored"});}
            return;
        }
    }
}
public static class UtilityAbilityIntentSource
{
    // Game-thread consumer only. null means no current opportunity, never retain a previous request.
    public static AbilityUseIntent? Read(uint packedPawnHandle,int currentTick)=>LeashingNativeController.ReadUtilityAbilityIntent(packedPawnHandle,currentTick);

}
