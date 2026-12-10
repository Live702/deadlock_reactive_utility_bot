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
    private static ulong nextTradeIdentity,tradeMatchGeneration=1;
    private static TimePoint TradeNow()=>new(new(DeadworksManaged.Api.GlobalVars.TickCount),new(DeadworksManaged.Api.GlobalVars.CurTime),default);
    private static void ResetTowerTradeEpoch(){if(TradeCaptureEnabled)tradeMatchGeneration=checked(tradeMatchGeneration+1);}
    private static readonly bool SustainTradeGateEnabled=Environment.GetEnvironmentVariable("N5_SUSTAIN_TRADE_GATE")=="1";
    private static readonly bool TowerTradeEnabled=Environment.GetEnvironmentVariable("N5_TOWER_TRADE_FIX")=="1";
    private static bool TradeCaptureEnabled=>TowerTradeEnabled||HeroFinisherAdmission.Enabled;
    private static readonly int TradeGameBuild=ReadTradeBuild();
    private static int ReadTradeBuild()
    {
        if(!TradeCaptureEnabled)return 0;
        if(!int.TryParse(Environment.GetEnvironmentVariable("N5_TOWER_TRADE_GAME_BUILD"),out int build)||build<=0)
            throw new InvalidOperationException("Tower trade requires explicit N5_TOWER_TRADE_GAME_BUILD provenance pin");
        return build;
    }
    private sealed class TradeState
    {
        internal readonly MatchId Match=new(tradeMatchGeneration);internal readonly BotId Identity=new(++nextTradeIdentity);internal ulong Observation;
        internal readonly Bot.Perception.HeroKillConfirmation HeroKills=new();
        internal readonly Bot.Perception.HeroFinisherPerception HeroForecast=new();
        internal readonly Bot.Perception.HeroMotionPerception HeroMotion=new();
        internal readonly List<Bot.Perception.TowerCover> HeroCovers=[];
        internal readonly HeroFinisherPolicy HeroPolicy;
        internal TowerTradeDecision? HeroDecision;internal bool HeroOwnsQuerySlot;
        internal long HeroConfirmedKills,HeroPrimaryAccepted,HeroPrimaryRejected;
        internal readonly TowerTradePolicy Policy;
        internal readonly Dictionary<uint,TowerTradeDecision> SustainedAssessments=[];internal long SustainedAssessmentTick=-1;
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
            HeroPolicy=new(new(Enabled:HeroFinisherAdmission.Enabled));
            Policy=new(new(Enabled:true,UnknownHpOutcome:p.UnknownOutcome,UnknownTankDps:p.UnknownDamage,
                HealthCurveScale:p.HealthCurveScale,TowerBias:actor.Scene.TargetWeights.Tower,
                DistancePenalty:actor.Scene.TargetWeights.DistancePenalty,TowerExposureWeight:p.TowerExposureWeight,TankedTowerNotDive:TankedTowerNotDiveEnabled,ExchangePriced:TowerExchangePricedEnabled));
        }
        internal EntityRef Identify(Actor a,uint handle)
        {
            if(Ids.TryGetValue(handle,out var id))return id;
            if(Ids.Count>=512){Complete=false;return default;}
            id=new(new(++NextId),new(1),a.Trade!.Match);Ids.Add(handle,id);return id;
        }
    }
    private static BotSession TradeActor(Actor a)=>new(a.Trade!.Match,a.Trade!.Identity,new(1),new(a.Life));
    private static void RecordTradeObservation(Actor a,float incoming,float outgoing,float tower,bool confirmedKill=false)
    {
        if(!TradeCaptureEnabled)return;
        a.Trade??=new(a);
        if(a.Trade.Events.Count>=1024){a.Trade.Complete=false;return;}
        a.Trade.Events.Add(new(TradeActor(a),new(++a.Trade.NextEvent),TradeNow(),new(incoming),new(outgoing),new(tower),confirmedKill));
        // Only the perception join below may pass confirmedKill=true.
    }
    private static void ObserveTradeLethal(Actor a,uint victim,bool tower,float before,float lost)
    {
        if(!tower)return;
        a.Trade??=new(a);
        a.Trade.Kills.AppliedDamage(TradeActor(a),a.Trade.Identify(a,victim),TradeNow(),before,lost);
    }
    private static void ConfirmTradeKills(Actor a)
    {
        var state=a.Trade!;var now=TradeNow();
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
        if(!TradeCaptureEnabled)return;
        foreach(var a in Actors.Values)if(a.Trade is{} s)
            EvidenceJournalWorker.EnqueueDiagnostic("N5_TOWER_TRADE_FEED_SUMMARY",new{actor=a.Handle,life=a.Life,
                s.Frames,s.IncompleteInputs,s.IncompleteDecisions,s.Recoveries,s.ConfirmedKills,s.PrimaryTowerDamageAccepted,s.PrimaryTowerDamageRejected,s.TowerShotEvents,
                incompleteInputRate=s.Frames==0?0:(double)s.IncompleteInputs/s.Frames,
                scope="incomplete input and suppressed decision counts; no silent promotion to complete"});
    }
    private static TowerTradeDecision PrepareTowerTrade(Actor a,PolicyFrame frame,Vector3 eye,IReadOnlySet<uint> grounded)
    {
        if(TradeGameBuild==0)return new(true,default,-5,0,0,0,0,0,0,0,null,false,false,"PinnedGameBuildRequired");
        var observation=CaptureTowerTrade(a,frame,eye,grounded);var state=a.Trade!;var now=TradeNow();
        var decision=TowerTradeEnabled?state.Policy.ChoosePressure(observation):new TowerTradeDecision(false,default,0,0,0,0,0,0,0,0,null,false,false,"TowerTradeDisabled");
        if(HeroFinisherAdmission.Enabled)ApplyHeroDecision(a,state.HeroPolicy.Choose(observation),observation);
        // Reuse this exact detached observation and policy state; no new capture/query or budget.
        state.SustainedAssessments.Clear();state.SustainedAssessmentTick=now.Tick.Value;
        if(SustainTradeGateEnabled&&TowerTradeEnabled)
            foreach(var target in observation.Targets.AsSpan())
                foreach(var pair in state.Ids)
                    if(pair.Value==target.Entity)
                    {state.SustainedAssessments[pair.Key]=state.Policy.Assess(observation,target);break;}
        bool incomplete=decision.Reason=="IncompleteDamageEvidence";
        if(incomplete)state.IncompleteDecisions++;else if(state.WasIncomplete)state.Recoveries++;
        state.WasIncomplete=incomplete;state.Events.Clear();state.Complete=true;
        a.Scene.PressureOverrideEnabled=TowerTradeEnabled;a.Scene.PressureOverrideTarget=0;a.Scene.PressureOverrideRank=decision.Rank;
        if(decision.Target.HasValue)
            foreach(var pair in state.Ids)if(pair.Value==decision.Target.Value){a.Scene.PressureOverrideTarget=pair.Key;break;}
        EvidenceJournalWorker.EnqueueDiagnostic("N5_TOWER_TRADE_DECISION",new{actor=a.Handle,life=a.Life,tick=now.Tick.Value,
            decision,feedComplete=observation.DamageFeedComplete.Value.Value,state.IncompleteInputs,state.IncompleteDecisions,state.Recoveries,state.ConfirmedKills,selectedLegacyTarget=a.Scene.PressureOverrideTarget,scope="flagged Utility trade projection; not shot, kill, safe-exit or native-adherence proof"});
        return decision;
    }
}
