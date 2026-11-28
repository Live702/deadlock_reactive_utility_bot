using System.Numerics;
using Bot.Contracts;
using Bot.Perception;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Assessments;
using Kind=Bot.Contracts.EntityKind;

// Host binding: construct Perception-owned facts, then pass the immutable seam to Utility.
internal static partial class LeashingNativeController
{
    private static TowerTradeObservation CaptureTowerTrade(Actor a,PolicyFrame frame,Vector3 eye,IReadOnlySet<uint> grounded)
    {
        a.Trade??=new(a);var state=a.Trade;var now=TradeNow();ConfirmTradeKills(a);state.Frames++;
        if(ProjectedTowerKillEnabled&&a.Scene.Self.HasValue)state.Forecast.Pose(TradeActor(a),now.Simulation.Value,a.Scene.Self.Value);
        var stamp=new EvidenceStamp(new(now,now.Tick,new(++a.Trade!.Observation)),EvidenceSource.SharedAssessment,
            new(new(a.Trade!.Observation),new((ulong)Math.Max(0,frame.AuditId)),new(a.Trade!.Observation)));
        Fact<T> Known<T>(T value)=>new(KnowledgeState.Known,new(true,value),default,stamp);
        Fact<T> Estimated<T>(T value,double error=0)=>new(KnowledgeState.Estimated,new(true,value),new(true,error),stamp);
        Fact<T> Unknown<T>()=>new(KnowledgeState.Unknown,default,default,stamp);
        float Read(Estimate value)=>value.TryValue(out var v)?v:0;
        var targets=state.Targets;targets.Clear();
        float ownHp=Read(a.Scene.Health);
        if(state.HealthLife!=a.Life){state.HealthLife=a.Life;state.PreviousHealth=null;}
        float capturedLoss=0;foreach(var receipt in state.Events)if(receipt.Actor==TradeActor(a))capturedLoss+=receipt.Incoming.Value;
        if(state.PreviousHealth is{} before&&before-ownHp>capturedLoss+.01f)state.Complete=false;
        state.PreviousHealth=ownHp;
        state.HeroOwnsQuerySlot=false;
        if(HeroFinisherAdmission.Enabled)CaptureHeroFinishers(a,frame,eye,stamp,targets);
        foreach(var e in frame.AdmittedEntities)
        {
            if(e.Kind!="Structure"||e.StructureRole!="guardian"||e.Team==a.Team)continue;
            int wave=0;
            foreach(var ally in frame.AdmittedEntities)
                if(ally.Team==a.Team&&ally.Kind=="Trooper"&&ally.Alive==true&&ally.Lane==e.Lane&&grounded.Contains(ally.Handle)
                    &&Vector3.Distance(ally.Position,e.Position)<=Math.Max(1000,e.StructureRange??0))wave++;
            bool current=e.EvidenceAt is{} at&&frame.Time>=at&&frame.Time-at<=.25f;
            // N5_STRUCTURE_HP_SIGHT age cap (n2 22:56): a last-seen HP older than 5 s is Unknown for the kill projection,
            // the dive decision and the projected-kill finisher (all fed by this one fact).
            bool fresh=!StructureHpSight.Enabled||Bot.Perception.StructureHealthSight.UsableForKillProjection(e.VisibleHealthAt,frame.Time);
            var health=current&&fresh&&PolicyFields.VisibleHealthIfAdmitted(e) is{} hp?Known(new Hp(hp)):Unknown<Hp>();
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
            if(TankedTowerNotDiveEnabled&&TankWindowSeconds(a,frame,e,stand) is{} tankSeconds)projected=projected with{TankWindow=Estimated(new Seconds(tankSeconds))};
            targets.Add(projected);
            // Only the separate default-off projected-tower slice may fill these facts; heroes remain unchanged.
        }
        var observation=new TowerTradeObservation(new(TradeActor(a),now,now.Tick,new(a.Trade!.Observation),new(1),new(TradeGameBuild)),
            Known(new Hp(Read(a.Scene.Health))),Known(new Hp(Read(a.Scene.MaximumHealth))),
            a.TradeDpsVerified&&a.TradeBulletVerified&&float.IsFinite(a.Dps)?Estimated(new HpPerSecond(a.Dps)):Unknown<HpPerSecond>(),
            a.TradeBulletVerified?Estimated(new Hp(a.Bullet)):Unknown<Hp>(),Known(state.Complete),
            new(System.Runtime.InteropServices.CollectionsMarshal.AsSpan(targets)),new(System.Runtime.InteropServices.CollectionsMarshal.AsSpan(state.Events))){MatchSeconds=DeadworksManaged.Api.GameRules.GameClock};
        if(!state.Complete)state.IncompleteInputs++;
        return observation;
    }
}
