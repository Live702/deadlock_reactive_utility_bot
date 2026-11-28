using Bot.Contracts;
using Bot.Utility;
using Bot.Perception;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using System.Numerics;
internal static partial class LeashingNativeController
{
    internal static readonly bool PhaseTransitionFixEnabled=Environment.GetEnvironmentVariable("N5_PHASE_TRANSITION_FIX")=="1";
    // Perf: environment read once (no code sets it at runtime); was a P/Invoke + string per access, ~20-35 per plan.
    internal static readonly bool PhaseGateEnabled=Environment.GetEnvironmentVariable("N5_PHASE_GATE")=="1";
    private sealed record PhaseOffer(PhaseActivityPlan Plan,Action? OnSelected,UtilityWinnerLabel WinnerLabel);
    private static readonly HashSet<uint> PhaseFallenWalkers=[];
    // USER 14.45: any T3 (barrack boss) seen at half health or lower, or dead, opens ENDING. Latched, shared.
    private static readonly HashSet<uint> PhaseHalfBaseGuardians=[];
    private static readonly HashSet<(int Team,int Lane)> PhaseFallenGuardians=[];
    private static float PhaseLastClock=float.NegativeInfinity;
    static partial void PopulateRoamingPhaseFacts(Actor a,PolicyFrame frame,ref PhaseGateObservation observation);
    static partial void PopulatePurchasePhaseFacts(Actor a,PolicyFrame frame,ref PhaseGateObservation observation);
    static partial void CollectPurchasePhaseCandidates(Actor a,PolicyFrame frame,PhaseGateDecision gate);
    static partial void PopulateEndingPhaseFacts(Actor a,PolicyFrame frame,ref PhaseGateObservation observation);
    static partial void CollectRoamingPhaseCandidates(Actor a,PolicyFrame frame,PhaseGateDecision gate);
    static partial void CollectEndingPhaseCandidates(Actor a,PolicyFrame frame,PhaseGateDecision gate);
    private static Fact<T> PhaseFact<T>(PhaseGateObservation o,T value)=>new(KnowledgeState.Known,new(true,value),default,
        new(new(o.Envelope.Issued,o.Envelope.ExpiresAfterTick,o.Envelope.Observation),EvidenceSource.SharedAssessment,
            new(new(o.Envelope.Observation.Value),new(o.Envelope.Observation.Value),o.Envelope.Observation)));
    private static void RefreshPhaseGate(Actor a,CCitadelPlayerPawn pawn,PolicyFrame frame)
    {
        a.PhaseOffers.Clear();a.Scene.PhasePlan=null;a.PhaseOptionCount=3;
        if(!PhaseGateEnabled)return;
        float clock=GameRules.GameClock;
        if(clock<PhaseLastClock){PhaseFallenWalkers.Clear();PhaseFallenGuardians.Clear();PhaseHalfBaseGuardians.Clear();SideWalkersFallen.Clear();SideT3Half.Clear();}PhaseLastClock=clock;
        if(EndingPerSideEnabled)ObserveEndingSides(frame);
        foreach(var e in frame.AdmittedEntities)
            if(e.Kind=="Structure"&&e.Alive==false)
            {if(e.StructureRole=="walker")PhaseFallenWalkers.Add(e.Handle);else if(e.StructureRole=="barrack")PhaseHalfBaseGuardians.Add(e.Handle);else if(e.StructureRole=="guardian"&&e.Lane is{} lane)PhaseFallenGuardians.Add((e.Team,lane));}
        var laneGeometry=LaneGeometryCatalog.Current[a.Lane];
        float? lag=a.Front.TryValue(out float f)?f-laneGeometry.ProjectXY(pawn.Position,a.Team).Progress:null;
        var allies=frame.AdmittedEntities.Where(e=>e.Kind is "AlliedHero" or "AllyHero"&&e.Team==a.Team&&e.Alive==true).ToArray();
        float? near=allies.Length>0?allies.Min(e=>Vector3.Distance(pawn.Position,e.Position)):null;
        float? lead=null;int? ownFarm=AdmittedNetWorth(frame.Self);
        // (c) n8 22:13: per-player net worth (m_PlayerDataGlobal.m_iGoldNetWorth) is networked to every client, both
        // teams (the Tab scoreboard). Under the flag it is public knowledge: our own and each enemy's net worth.
        Dictionary<uint,int>? publicWorth=null;
        if(SafeAreaEvidenceEnabled)
        {
            publicWorth=new();
            foreach(var hero in Entities.ByClass<CCitadelPlayerPawn>())
                if(hero.IsValid&&hero.PlayerData is{} pd&&pd.GoldNetWorth>0)publicWorth[hero.EntityHandle]=pd.GoldNetWorth;
            if(publicWorth.TryGetValue(pawn.EntityHandle,out int own))ownFarm=own;
            foreach(var hero in Entities.ByClass<CCitadelPlayerPawn>())
                if(hero.IsValid&&hero.TeamNum!=a.Team&&hero.TeamNum is 2 or 3&&ownFarm is>0&&publicWorth.TryGetValue(hero.EntityHandle,out int theirs))
                    lead=Math.Max(lead??0,(float)theirs/ownFarm.Value-1);
        }
        bool? strong=false,unseen=SafeAreaEvidenceEnabled?false:null; // (b): no live belief = false, not "unknown"
        foreach(var e in frame.AdmittedEntities.Where(e=>e.Kind=="EnemyHero"&&e.Alive==true))
        {
            float distance=Vector3.Distance(pawn.Position,e.Position);
            int? enemyFarm=publicWorth is not null&&publicWorth.TryGetValue(e.Handle,out int pw)?pw:AdmittedNetWorth(e);
            float? ratio=ownFarm is>0&&enemyFarm is{} farm?(float)farm/ownFarm.Value-1:null;
            if(ratio is{} value)lead=Math.Max(lead??0,value);
            bool fresh=e.EvidenceAt is{} seen&&frame.Time>=seen&&frame.Time-seen<=.25f;
            if(ratio is>.3f&&distance<=a.Range)strong=true;
            if(SafeAreaEvidenceEnabled){if(Bot.Perception.PhaseSafeArea.UnseenBelief(e.EvidenceAt,frame.Time,distance))unseen=true;}
            else if(!fresh&&e.EvidenceAt is{} at&&frame.Time>=at&&distance<=a.Range+(frame.Time-at)*400)unseen=true;
        }
        var safety=PhaseSafeArea.Assess(new(lag,near,lead,strong,unseen,OwnStructureCover:LaningPlayEnabled&&CoveredByOwnStructure(a,frame,pawn.Position)?true:null){EvidenceMode=SafeAreaEvidenceEnabled}); // FIX F: behind our structure is safe
        EmitSafeAreaVerdict(a,safety,strong,unseen);
        var now=UtilityNow();var rev=new Revision(checked(++a.UtilityObservation));
        var envelope=new MessageEnvelope(a.UtilityGoals.Actor,now,new(now.Tick.Value+16),rev,new(1),new(0));
        var stamp=new EvidenceStamp(new(now,envelope.ExpiresAfterTick,rev),EvidenceSource.SharedAssessment,new(new(rev.Value),new(rev.Value),rev));
        Fact<T> K<T>(T v)=>new(KnowledgeState.Known,new(true,v),default,stamp);
        Fact<T> U<T>()=>new(KnowledgeState.Unknown,default,default,stamp);
        foreach(var death in PolicyPerception.ObjectiveDeaths)PhaseFallenGuardians.Add((death.Team,death.Lane));
        foreach(var e in frame.AdmittedEntities)
            if(e.Kind=="Structure"&&e.Alive==true&&e.Fields.HasFlag(PolicyField.StructureIdentity)&&e.StructureRole=="barrack"&&e.Fields.HasFlag(PolicyField.VisibleResources)&&
                PhaseGatePolicy.BaseGuardianAtOrBelowHalf(e.VisibleHealthFraction,e.VisibleHealth,e.VisibleMaximumHealth))
                PhaseHalfBaseGuardians.Add(e.Handle);
        var rules=new PhaseRoamingFacts(EnemyGuardianDefeated:PhaseFallenGuardians.Contains((a.Team==2?3:2,a.Lane))?true:null,
            OwnGuardianDefeated:PhaseFallenGuardians.Contains((a.Team,a.Lane))?true:null);
        var o=new PhaseGateObservation(envelope,K(PhaseFallenWalkers.Count),rules,K(new Seconds(clock)),safety,K(pawn.GetCurrency(ECurrencyType.EGold)),U<int>(),
            a.Scene.Health.TryValue(out float hp)?K(new Hp(hp)):U<Hp>(),U<Hp>()){BaseGuardiansAtOrBelowHalf=K(PhaseHalfBaseGuardians.Count)};
        PopulateRoamingPhaseFacts(a,frame,ref o);PopulatePurchasePhaseFacts(a,frame,ref o);PopulateEndingPhaseFacts(a,frame,ref o);
        if(RoamingProgressionEnabled)o=o with{ProgressionRoaming=ProgressionPromotedNow(a)};
        if(EndingPerSideEnabled)o=o with{Sides=EndingSidesFor(a.Team)};
        a.PhaseObservation=o;a.PhasePolicy??=new(new(Enabled:true,RetainQualifiedRoaming:PhaseTransitionFixEnabled,Rule6OptionUnlock:RoamingRule6UnlockEnabled,PerSideEnding:EndingPerSideEnabled));a.PhaseDecision=a.PhasePolicy.Choose(o);ReceiptEndingSide(a,a.PhaseDecision);
        CollectRoamingPhaseCandidates(a,frame,a.PhaseDecision);CollectPurchasePhaseCandidates(a,frame,a.PhaseDecision);CollectEndingPhaseCandidates(a,frame,a.PhaseDecision);CollectRunePhaseCandidates(a,frame,a.PhaseDecision);CollectLaningPlayCandidates(a,frame,a.PhaseDecision);CollectKillConfirmChase(a,frame,a.PhaseDecision);CollectUrnCandidates(a,pawn,frame,a.PhaseDecision);
        if(a.PhaseDecision.Changed||clock>=a.NextPhaseReceipt)
        {
            a.NextPhaseReceipt=clock+1;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_PHASE_GATE",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,tick=now.Tick.Value,clock,
                phase=a.PhaseDecision.Phase.ToString(),phaseTransitionFix=PhaseTransitionFixEnabled,roamingFacts=o.RoamingRules,a.PhaseDecision.Reason,a.PhaseDecision.Changed,walkers=PhaseFallenWalkers.Count,baseGuardiansT3AtOrBelowHalf=PhaseHalfBaseGuardians.Count,
                walkerDefault="two total across both teams",safety,unlocked=Enum.GetValues<PhaseOption>().Where(a.PhaseDecision.IsUnlocked).Select(x=>x.ToString()).ToArray(),
                eligible=Enum.GetValues<PhaseOption>().Where(a.PhaseDecision.CanOffer).Select(x=>x.ToString()).ToArray(),registered=a.PhaseOffers.Count,
                defaultOption=a.PhaseDecision.DefaultOption.ToString(),scope="option unlock is not implemented content or physical success; unknown build disables Buy"});
        }
    }
    // Content supplies detached scored plans, committed through the SAME runner/movement/aim ports.
    private static bool OfferPhasePlan(Actor a,PhaseActivityPlan plan,Action? onSelected=null,UtilityWinnerLabel winnerLabel=default)
    {
        if(!PhaseGateEnabled||a.PhaseDecision is null)return false;
        return a.PhaseOffers.TryAdd(a.PhaseDecision,plan.Option,plan.Score,new(plan,onSelected,winnerLabel.Family==UtilityWinnerFamily.Unlabelled?UtilityWinnerLabel.Phase(plan.Option):winnerLabel));
    }
    // Compatibility registration for non-movement actions (e.g. a confirmed shop request).
    private static bool OfferPhaseCandidate(Actor a,PhaseOption option,float score,string reason,Action apply)
        =>OfferPhasePlan(a,new(option,ActivityKind.Buy,new(false,0,default,default,false,EstimateStatus.Unknown,HoldOnly:true),0,false,score,reason),apply);
    internal static readonly bool BasePeelLowHealthEnabled=Environment.GetEnvironmentVariable("N5_BASE_PEEL_LOW_HP")=="1";
    private static float BasePeelNextReceipt;
    private static bool BasePeelHoldsNow(Actor a)
    {
        if(!a.Scene.Self.HasValue||OwnHealthFraction(a) is not{} hp)return false;
        var (cx,cy)=Bot.Utility.PatronPitVolume.Centre(a.Team);var self=a.Scene.Self.Value;
        float toBase=System.Numerics.Vector2.Distance(new(self.X,self.Y),new(cx,cy));
        int intruders=a.Admitted.Values.Count(e=>e.Kind=="EnemyHero"&&e.Alive==true&&e.Fields.HasFlag(PolicyField.Position)
            &&System.Numerics.Vector2.Distance(new(e.Position.X,e.Position.Y),new(cx,cy))<=Bot.Utility.OwnBaseThreat.BaseRadius);
        bool offered=a.PhaseOffers.Any(o=>o.Plan.Kind==ActivityKind.BaseDefense);
        bool holds=Bot.Utility.ChooserPriority.BasePeelHoldsAtLowHealth(true,hp,toBase,intruders,offered);
        if((holds||hp<=Bot.Utility.ChooserPriority.SurviveFraction&&toBase<=Bot.Utility.OwnBaseThreat.BaseRadius)&&GlobalVars.CurTime>=BasePeelNextReceipt)
        {
            BasePeelNextReceipt=GlobalVars.CurTime+1;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_BASE_PEEL_LOW_HP",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,hp,toBase,intruders,baseDefenceOffered=offered,holds,
                scope="below 1/8 HP inside own base (3,500 u of the pit centre) with a seen intruder and a base-defence offer: retreat withheld; never pulls a bot in from outside"});
        }
        return holds;
    }
    private static void AppendPhaseOptions(Actor a)
    {
        if(!PhaseGateEnabled||a.PhaseDecision is null)return;
        if(!a.PhaseDecision.CanOffer(PhaseOption.CatchOwnWave))
        {
            // n2 20:21 (i): "not Safe" is a danger, not a mechanical unavailability. Keep the lane candidate and
            // charge its stand the shared danger term. (CatchOwnWave is removed only by the safe-area test.)
            if(DangerRealThreatEnabled&&a.Options[0].Score.TryValue(out float lane))
            {
                float danger=Bot.Utility.DangerRealThreatPolicy.LaneStandDanger(false,a.HealthProfile.ThreatWeight,
                    OptionThreat(a,a.Scene.LanePoint).TryValue(out float laneDps)?laneDps:null,a.Scene.Health.TryValue(out float hp)?hp:float.NaN,
                    a.DangerProfile.IncomingMemorySeconds,a.HealthProfile.UnknownThreatFraction);
                a.Options[0]=a.Options[0] with{Score=Estimate.From(lane-danger,SourceId.Utility,a.Options[0].Score.Spread,a.Options[0].Score.Age,estimated:true)};
                a.ActivityTerms[6]-=danger;
            }
            else a.Options[0]=a.Options[0] with{Score=default,Reason=UnscoredReason.MechanicallyUnavailable};
        }
        if(a.SustainedHealthRetreatSuppressed)
            a.Options[2]=a.Options[2] with{Score=default,Reason=UnscoredReason.MechanicallyUnavailable};
        // Base peel above survive, inside our base only: the retreat options are not candidates this plan.
        bool basePeelHolds=BasePeelLowHealthEnabled&&BasePeelHoldsNow(a);
        if(basePeelHolds)a.Options[2]=a.Options[2] with{Score=default,Reason=UnscoredReason.MechanicallyUnavailable};
        int firstPhaseOption=a.PhaseOptionCount;
        foreach(var offer in a.PhaseOffers)
        {
            int i=a.PhaseOptionCount++;var p=offer.Plan;
            a.Options[i]=new(new(p.Kind,p.Focus,(int)p.Option*1000+p.CandidateId),Estimate.From(p.Score,SourceId.Utility));
            a.WinnerLabels[i]=new(offer.WinnerLabel,p.Option,p.Point.HoldOnly,p.Fire);
            RecordChoiceIdentity(a,i,new((int)p.Kind,(int)p.Option,p.StableSubject));
            a.ActivityTerms.AsSpan(i*ActivityTraceTermCount,ActivityTraceTermCount).Clear();a.ActivityTerms[i*ActivityTraceTermCount]=p.Score;
            a.ActivityApproximate[i]=0;
        }
        if(basePeelHolds)
            for(int j=firstPhaseOption;j<a.PhaseOptionCount;j++)
                if(a.Options[j].Key.Kind==ActivityKind.RetreatHeal)a.Options[j]=a.Options[j] with{Score=default,Reason=UnscoredReason.MechanicallyUnavailable};
        ApplyLanePresenceRamp(a);ApplyOneValueOwnWave(a); // F1+F3 (N5_ONE_VALUE_UNIT)
        ApplyDefendStructureFloor(a); // FIX F: defence outranks walking away while eligible
    }
    private static PhaseOffer? SelectedPhaseOffer(Actor a,OptionKey key)
    {
        if(!PhaseGateEnabled)return null;
        return a.PhaseOffers.FirstOrDefault(x=>x.Plan.Kind==key.Kind&&x.Plan.Focus==key.Target&&(int)x.Plan.Option*1000+x.Plan.CandidateId==key.Goal);
    }
    private static void CommitPhaseOffer(Actor a,PhaseOffer offer)
    {
        var plan=offer.Plan;var point=ApplyCommonGoalPoint(a,plan.Point,new(100+(uint)plan.Kind));
        a.Scene.PhasePlan=plan with{Point=point};a.Scene.UtilityFocusEnabled=false;
        a.Focus=plan.Focus;a.LastFace=default;
        if(!a.PhaseActivities.TryGetValue(plan.Kind,out var activity))a.PhaseActivities[plan.Kind]=activity=new PhaseContentActivity(plan.Kind,a.Port);
        a.Runner.Select(activity,new(plan.Kind,plan.Focus,(int)plan.Option*1000+plan.CandidateId),Context(a),Channel.None);
        offer.OnSelected?.Invoke();
    }
    internal static HookResult PhaseObjectiveDeath(GameEvent e)
    {
        if(!PhaseGateEnabled)return HookResult.Continue;
        int index=e.GetInt("entindex_killed",-1);if(index<0)return HookResult.Continue;
        var victim=CBaseEntity.FromIndex(index);
        if(victim is{IsValid:true}&&victim.Schema is DeadworksManaged.Game.Schema.CNPC_Boss_Tier2 w){PhaseFallenWalkers.Add(victim.EntityHandle);SideWalkersFallen[victim.EntityHandle]=(victim.TeamNum,w.m_iLane);}
        else if(victim is{IsValid:true}&&victim.Schema is DeadworksManaged.Game.Schema.CNPC_BarrackBoss b){PhaseHalfBaseGuardians.Add(victim.EntityHandle);SideT3Half[victim.EntityHandle]=(victim.TeamNum,b.m_iLane);}
        return HookResult.Continue;
    }
    // n4 roaming tuning: rule 6, an uncontested own lane is worth less from 12:00 to 18:00 (up to -3).
    private static void ApplyLanePresenceRamp(Actor a)
    {
        if(!RoamingTuningEnabled&&!RoamingProgressionEnabled||!RoamingTuningStates.TryGetValue(a,out var t)||t.Tick!=GlobalVars.TickCount)return;
        // USER 18:45 (one shared formula): with progression ON the time-based LanePresence discount is off; the
        // progression widens the candidate set instead. Tuning-only runs keep their reviewed behaviour.
        float discount=RoamingProgressionEnabled?0:RoamingTuningPolicy.LanePresenceDiscount(RoamingTuningEnabled,GameRules.GameClock,t.OwnLaneContested);
        if(discount<=0||!a.Options[0].Score.TryValue(out float s))return;
        a.Options[0]=a.Options[0] with{Score=Estimate.From(s-discount,SourceId.Utility,a.Options[0].Score.Spread,a.Options[0].Score.Age,estimated:true)};
        a.ActivityTerms[7]-=discount;
    }
}
internal static partial class LeashingNativeController
{
    // J20 per-side ENDING (n2 06:49), default OFF. Public structure state per side and lane: a Walker death (public),
    // and a T3 (base guardian) destroyed or SEEN at half HP or lower (VisibleResources, the existing age-capped sight).
    internal static readonly bool EndingPerSideEnabled=Environment.GetEnvironmentVariable("N5_ENDING_PER_SIDE")=="1";
    private static readonly Dictionary<uint,(int Team,int? Lane)> SideWalkersFallen=new(),SideT3Half=new();
    private static readonly Dictionary<int,(bool Attack,bool Defence,float At,string Why)> SideReceipts=new();
    private static void ObserveEndingSides(PolicyFrame frame)
    {
        foreach(var e in frame.AdmittedEntities)
        {
            if(e.Kind!="Structure"||!e.Fields.HasFlag(PolicyField.StructureIdentity))continue;
            if(e.StructureRole=="walker"&&e.Alive==false)SideWalkersFallen[e.Handle]=(e.Team,e.Lane);
            else if(e.StructureRole=="barrack"&&(e.Alive==false||e.Fields.HasFlag(PolicyField.VisibleResources)&&
                Bot.Utility.PhaseGatePolicy.BaseGuardianAtOrBelowHalf(e.VisibleHealthFraction,e.VisibleHealth,e.VisibleMaximumHealth)))SideT3Half[e.Handle]=(e.Team,e.Lane);
        }
    }
    private static EndingSideFacts EndingSidesFor(int team)
        =>new(SideWalkersFallen.Values.Count(v=>v.Team!=team),SideWalkersFallen.Values.Count(v=>v.Team==team),
            SideT3Half.Values.Any(v=>v.Team!=team),SideT3Half.Values.Any(v=>v.Team==team));
    // F1: a shrine of the enemy is offered only through an enemy lane with its Walker dead and its T3 dead or at half.
    internal static bool ShrineRouteOpen(int team)
    {
        var lanes=SideWalkersFallen.Values.Where(v=>v.Team!=team&&v.Lane is not null).Select(v=>v.Lane!.Value).Distinct()
            .Select(l=>(l,true,SideT3Half.Values.Any(t=>t.Team!=team&&t.Lane==l)));
        return Bot.Utility.PhaseGatePolicy.ShrineRouteOpen(lanes);
    }
    private static void ReceiptEndingSide(Actor a,PhaseGateDecision d)
    {
        if(!EndingPerSideEnabled)return;
        bool changed=!SideReceipts.TryGetValue(a.Team,out var last)||last.Attack!=d.AttackOpen||last.Defence!=d.DefenceOpen;
        if(!changed)return;
        SideReceipts[a.Team]=(d.AttackOpen,d.DefenceOpen,GameRules.GameClock,d.SideReason??"");
        var f=EndingSidesFor(a.Team);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_ENDING_SIDE",new{team=a.Team,actor=a.Handle,tick=GlobalVars.TickCount,clock=GameRules.GameClock,phase=d.Phase.ToString(),
            attack=d.AttackOpen,defence=d.DefenceOpen,why=d.SideReason,f.EnemyWalkersFallen,f.OwnWalkersFallen,f.EnemyT3AtOrBelowHalf,f.OwnT3AtOrBelowHalf,shrineRouteOpen=ShrineRouteOpen(a.Team),
            scope="per-side ENDING postures from public structure state (deaths public; T3 HP only when seen); attack opens base-assault options, defence opens base-defence candidates"});
    }
}
