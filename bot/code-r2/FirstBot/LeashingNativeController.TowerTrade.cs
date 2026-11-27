using System.Numerics;
using Bot.Contracts;
using Bot.Utility;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Assessments;
using Kind=Bot.Contracts.EntityKind;

internal static partial class LeashingNativeController
{
    private static readonly bool TowerTradeEnabled=Environment.GetEnvironmentVariable("N5_TOWER_TRADE_FIX")=="1";
    private static readonly int TradeGameBuild=ReadTradeBuild();
    private static int ReadTradeBuild()
    {
        if(Environment.GetEnvironmentVariable("N5_TOWER_TRADE_FIX")!="1")return 0;
        if(!int.TryParse(Environment.GetEnvironmentVariable("N5_TOWER_TRADE_GAME_BUILD"),out int build)||build<=0)
            throw new InvalidOperationException("Tower trade requires explicit N5_TOWER_TRADE_GAME_BUILD provenance pin");
        return build;
    }
    private sealed class TradeState
    {
        internal readonly TowerTradePolicy Policy;
        internal readonly Dictionary<uint,EntityRef> Ids=[];
        internal readonly List<TradeDamageObservation> Events=[];
        internal readonly List<Combatant> Defenders=[];internal readonly List<TradeTargetObservation> Targets=[];
        internal readonly Bot.Perception.TowerKillConfirmation Kills=new();
        internal readonly Bot.Perception.StaticTowerKillPerception Forecast=new();
        internal readonly List<Bot.Perception.TowerCover> Covers=[];
        internal long PrimaryTowerDamageAccepted,PrimaryTowerDamageRejected,TowerShotEvents;
        internal double LastForecastQuery=double.NegativeInfinity;
        internal long Frames,IncompleteInputs,IncompleteDecisions,Recoveries,ConfirmedKills;internal bool WasIncomplete;
        internal ulong NextId,NextEvent;internal bool Complete=true;internal float? PreviousHealth;internal uint HealthLife;
        internal TradeState(Actor actor)
        {
            var p=actor.Scene.TargetUtility!;
            Policy=new(new(Enabled:true,UnknownHpOutcome:p.UnknownOutcome,UnknownTankDps:p.UnknownDamage,
                HealthCurveScale:p.HealthCurveScale,TowerBias:actor.Scene.TargetWeights.Tower,
                DistancePenalty:actor.Scene.TargetWeights.DistancePenalty,TowerExposureWeight:p.TowerExposureWeight));
        }
        internal EntityRef Identify(Actor a,uint handle)
        {
            if(Ids.TryGetValue(handle,out var id))return id;
            if(Ids.Count>=512){Complete=false;return default;}
            id=new(new(++NextId),new(1),a.UtilityMatch);Ids.Add(handle,id);return id;
        }
    }
    private static BotSession TradeActor(Actor a)=>new(a.UtilityMatch,a.UtilityIdentity,new(1),new(a.Life));
    private static void RecordTradeObservation(Actor a,float incoming,float outgoing,float tower,bool confirmedKill=false)
    {
        if(!TowerTradeEnabled)return;
        a.Trade??=new(a);
        if(a.Trade.Events.Count>=1024){a.Trade.Complete=false;return;}
        a.Trade.Events.Add(new(TradeActor(a),new(++a.Trade.NextEvent),UtilityNow(),new(incoming),new(outgoing),new(tower),confirmedKill));
        // Only the perception join below may pass confirmedKill=true.
    }
    private static void ObserveTradeLethal(Actor a,uint victim,bool tower,float before,float lost)
    {
        if(!tower)return;
        a.Trade??=new(a);
        a.Trade.Kills.AppliedDamage(TradeActor(a),a.Trade.Identify(a,victim),UtilityNow(),before,lost);
    }
    private static void ConfirmTradeKills(Actor a)
    {
        var state=a.Trade!;var now=UtilityNow();
        foreach(var death in PolicyPerception.ObjectiveDeaths)
        {
            if(death.Team==a.Team||now.Simulation.Value-death.Time is <0 or >.25)continue;
            // Do not allocate identities for unrelated public deaths. The full native handle
            // must already have been seen in this actor's applied damage callback.
            if(!state.Ids.TryGetValue(death.Handle,out var victim))continue;
            var at=new TimePoint(now.Tick,new(death.Time),now.MatchClock);
            if(state.Kills.ConfirmPublicDeath(TradeActor(a),victim,at,now))
            {RecordTradeObservation(a,0,0,0,true);state.ConfirmedKills++;}
        }
    }
    private static void FinishTowerTrade()
    {
        if(!TowerTradeEnabled)return;
        foreach(var a in Actors.Values)if(a.Trade is{} s)
            EvidenceJournalWorker.EnqueueDiagnostic("N5_TOWER_TRADE_FEED_SUMMARY",new{actor=a.Handle,life=a.Life,
                s.Frames,s.IncompleteInputs,s.IncompleteDecisions,s.Recoveries,s.ConfirmedKills,s.PrimaryTowerDamageAccepted,s.PrimaryTowerDamageRejected,s.TowerShotEvents,
                incompleteInputRate=s.Frames==0?0:(double)s.IncompleteInputs/s.Frames,
                scope="incomplete input and suppressed decision counts; no silent promotion to complete"});
    }
    private static TowerTradeDecision PrepareTowerTrade(Actor a,PolicyFrame frame,Vector3 eye,IReadOnlySet<uint> grounded)
    {
        if(TradeGameBuild==0)return new(true,default,-5,0,0,0,0,0,0,0,null,false,false,"PinnedGameBuildRequired");
        a.Trade??=new(a);var state=a.Trade;var now=UtilityNow();ConfirmTradeKills(a);state.Frames++;
        if(ProjectedTowerKillEnabled&&a.Scene.Self.HasValue)state.Forecast.Pose(TradeActor(a),now.Simulation.Value,a.Scene.Self.Value);
        var stamp=new EvidenceStamp(new(now,now.Tick,new(++a.UtilityObservation)),EvidenceSource.SharedAssessment,
            new(new(a.UtilityObservation),new((ulong)Math.Max(0,frame.AuditId)),new(a.UtilityObservation)));
        Fact<T> Known<T>(T value)=>new(KnowledgeState.Known,new(true,value),default,stamp);
        Fact<T> Estimated<T>(T value,double error=0)=>new(KnowledgeState.Estimated,new(true,value),new(true,error),stamp);
        Fact<T> Unknown<T>()=>new(KnowledgeState.Unknown,default,default,stamp);
        float Read(Estimate value)=>value.TryValue(out var v)?v:0;
        var targets=state.Targets;targets.Clear();
        foreach(var e in frame.AdmittedEntities)
        {
            if(e.Kind!="Structure"||e.StructureRole!="guardian"||e.Team==a.Team)continue;
            int wave=0;
            foreach(var ally in frame.AdmittedEntities)
                if(ally.Team==a.Team&&ally.Kind=="Trooper"&&ally.Alive==true&&ally.Lane==e.Lane&&grounded.Contains(ally.Handle)
                    &&Vector3.Distance(ally.Position,e.Position)<=Math.Max(1000,e.StructureRange??0))wave++;
            bool current=e.EvidenceAt is{} at&&frame.Time>=at&&frame.Time-at<=.25f;
            var health=current&&PolicyFields.VisibleHealthIfAdmitted(e) is{} hp?Known(new Hp(hp)):Unknown<Hp>();
            Fact<Fraction> tank=e.Fields.HasFlag(PolicyField.VisibleStructureTarget)&&e.StructureTankedByFriendly==true?Known(new Fraction(1)):
                e.Fields.HasFlag(PolicyField.VisibleStructureTarget)&&e.StructureTargetsSelf==true?Known(new Fraction(0)):Unknown<Fraction>();
            // Modeled admitted defenders only; zero is NOT a certificate that unseen threats do not exist.
            state.Defenders.Clear();foreach(var c in a.Combatants)if(c.Team!=a.Team&&c.Handle!=e.Handle)state.Defenders.Add(c);
            Vector3 stand=a.Scene.TowerPoint.Point.HasValue?a.Scene.TowerPoint.Point.Value:a.Scene.Self.Value;
            var risk=Fields.At(stand,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(state.Defenders),1,500);
            var defenderDps=risk.UnknownThreats==0&&risk.ExpectedDamage.TryValue(out var loss)?Estimated(new HpPerSecond(loss),risk.ExpectedDamage.Spread):Unknown<HpPerSecond>();
            float distance=Vector3.Distance(eye,e.Position);
            var projected=new TradeTargetObservation(state.Identify(a,e.Handle),Known(Kind.Guardian),Known(true),e.Alive is{} alive?Known(alive):Unknown<bool>(),health,
                Known(new Units(distance)),Known(PerceptionRange.InRange(eye,e.Position,a.Range)),Known(wave),tank,
                Estimated(new HpPerSecond(116)),defenderDps,Estimated(new Seconds(Math.Max(0,distance-a.Range)/320)),
                Unknown<Seconds>(),Unknown<bool>(),Unknown<Seconds>(),Unknown<Fraction>(),Unknown<bool>());
            if(ProjectedTowerKillEnabled&&current&&health.Value.HasValue)
            {
                var forecast=ProjectTowerKill(a,frame,e,health.Value.Value.Value);
                projected=Bot.Perception.StaticTowerKillPerception.Apply(projected,forecast,stamp);
                EvidenceJournalWorker.EnqueueDiagnostic("N5_PROJECTED_TOWER_FORECAST",new{actor=a.Handle,life=a.Life,tick=now.Tick.Value,target=e.Handle,forecast,
                    scope="perception public-nav/owned-damage forecast; conditional nominal confidence, not shot accuracy or immunity"});
            }
            targets.Add(projected);
            // Only the separate default-off projected-tower slice may fill these facts; heroes remain unchanged.
        }
        float ownHp=Read(a.Scene.Health);
        if(state.HealthLife!=a.Life){state.HealthLife=a.Life;state.PreviousHealth=null;}
        float capturedLoss=0;foreach(var receipt in state.Events)if(receipt.Actor==TradeActor(a))capturedLoss+=receipt.Incoming.Value;
        if(state.PreviousHealth is{} before&&before-ownHp>capturedLoss+.01f)state.Complete=false;
        state.PreviousHealth=ownHp;
        var observation=new TowerTradeObservation(new(TradeActor(a),now,now.Tick,new(a.UtilityObservation),new(1),new(TradeGameBuild)),
            Known(new Hp(Read(a.Scene.Health))),Known(new Hp(Read(a.Scene.MaximumHealth))),
            a.TradeDpsVerified&&a.TradeBulletVerified&&float.IsFinite(a.Dps)?Estimated(new HpPerSecond(a.Dps)):Unknown<HpPerSecond>(),
            a.TradeBulletVerified?Estimated(new Hp(a.Bullet)):Unknown<Hp>(),Known(state.Complete),
            new(System.Runtime.InteropServices.CollectionsMarshal.AsSpan(targets)),new(System.Runtime.InteropServices.CollectionsMarshal.AsSpan(state.Events)));
        if(!state.Complete)state.IncompleteInputs++;
        var decision=state.Policy.ChoosePressure(observation);
        bool incomplete=decision.Reason=="IncompleteDamageEvidence";
        if(incomplete)state.IncompleteDecisions++;else if(state.WasIncomplete)state.Recoveries++;
        state.WasIncomplete=incomplete;state.Events.Clear();state.Complete=true;
        a.Scene.PressureOverrideEnabled=true;a.Scene.PressureOverrideTarget=0;a.Scene.PressureOverrideRank=decision.Rank;
        if(decision.Target.HasValue)
            foreach(var pair in state.Ids)if(pair.Value==decision.Target.Value){a.Scene.PressureOverrideTarget=pair.Key;break;}
        EvidenceJournalWorker.EnqueueDiagnostic("N5_TOWER_TRADE_DECISION",new{actor=a.Handle,life=a.Life,tick=now.Tick.Value,
            decision,feedComplete=observation.DamageFeedComplete.Value.Value,state.IncompleteInputs,state.IncompleteDecisions,state.Recoveries,state.ConfirmedKills,selectedLegacyTarget=a.Scene.PressureOverrideTarget,scope="flagged Utility trade projection; not shot, kill, safe-exit or native-adherence proof"});
        return decision;
    }
}
