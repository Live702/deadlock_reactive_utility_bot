using System.Numerics;
using Bot.Contracts;
using Bot.Perception;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Assessments;
using Kind=Bot.Contracts.EntityKind;

internal static partial class LeashingNativeController
{
    private static void CaptureHeroFinishers(Actor a,PolicyFrame frame,Vector3 eye,EvidenceStamp stamp,List<TradeTargetObservation> targets)
    {
        var state=a.Trade!;var now=TradeNow();
        Fact<T> Known<T>(T v)=>new(KnowledgeState.Known,new(true,v),default,stamp);
        Fact<T> Estimate<T>(T v,double error=0)=>new(KnowledgeState.Estimated,new(true,v),new(true,error),stamp);
        Fact<T> Unknown<T>()=>new(KnowledgeState.Unknown,default,default,stamp);
        if(!a.Scene.Self.HasValue||frame.Sensing!=SensingStatus.Ready)return;
        var ownPawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(a.Handle);
        var primaryAbility=ownPawn?.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.WeaponPrimary);
        var primary=primaryAbility?.Schema as DeadworksManaged.Game.Schema.CCitadel_Ability_PrimaryWeapon;
        bool ready=primaryAbility is{IsValid:true,IsUnlocked:true,IsOnCooldown:false,IsChanneling:false}&&primary is not null&&primary.m_iClip>0&&!primary.m_bInReload&&float.IsFinite(a.HeroCycleSeconds)&&a.HeroCycleSeconds>0;
        var self=a.Scene.Self.Value;state.HeroForecast.Pose(TradeActor(a),now.Simulation.Value,self);
        foreach(var e in frame.AdmittedEntities)
        {
            if(e.Kind!="EnemyHero"||e.Team==a.Team||e.Alive!=true||!e.SelfLineOfFire||e.Observer!=a.Handle||
                !e.Fields.HasFlag(PolicyField.ExactHeroResources)||e.EvidenceAt is not{} seen||frame.Time<seen||frame.Time-seen>.25f)continue;
            var id=state.Identify(a,e.Handle);state.HeroKills.ObserveAlive(TradeActor(a),id,now,true);
            int hp=e.VisibleHealth??0,max=e.VisibleMaximumHealth??0;
            bool resources=hp>0&&max>0&&hp<=max;
            state.HeroForecast.Observe(TradeActor(a),id,now.Simulation.Value,hp,max,a.Dps,(int)(Vector3.Distance(self,e.Position)/400),state.Complete&&resources);
            var contact=state.HeroMotion.Observe(TradeActor(a),id,now.Simulation.Value,self,e.Position,a.Range);
            bool inRange=PerceptionRange.InRange(eye,e.Position,a.Range);
            var defenders=a.Combatants.Where(c=>c.Team!=a.Team).ToArray();
            var risk=Fields.At(self,a.Team,defenders,1,500);
            var defenderDps=risk.UnknownThreats==0&&risk.ExpectedDamage.TryValue(out float loss)?Estimate(new HpPerSecond(loss),risk.ExpectedDamage.Spread):Unknown<HpPerSecond>();
            var t=new TradeTargetObservation(id,Known(Kind.Hero),Known(true),Known(true),resources?Known(new Hp(hp)):Unknown<Hp>(),
                Known(new Units(Vector3.Distance(eye,e.Position))),Known(inRange),Known(0),Known(new Fraction(0)),
                Unknown<HpPerSecond>(),defenderDps,Known(new Seconds(0)),Unknown<Seconds>(),Unknown<bool>(),Unknown<Seconds>(),Unknown<Fraction>(),Unknown<bool>())
                {AttackLatency=ready?Estimate(new Seconds(a.HeroCycleSeconds)):Unknown<Seconds>(),TargetMaximumHealth=resources?Known(new Hp(max)):Unknown<Hp>()};
            if(resources&&ready&&inRange&&contact.Supported)state.HeroOwnsQuerySlot=true;
            var covers=state.HeroCovers;covers.Clear();bool complete=frame.AdmittedEntities.Any(x=>x.Kind=="Structure"&&x.StructureRole=="guardian");
            foreach(var structure in frame.AdmittedEntities)
            {
                if(structure.Kind!="Structure"||structure.Team==a.Team||structure.Alive==false||structure.StructureRole=="shrine")continue;
                if(structure.StructureRange is not >0){complete=false;break;}
                if(Vector3.Distance(self,structure.Position)>structure.StructureRange+1000)continue;
                if(structure.StructureRole!="guardian"){complete=false;break;}
                covers.Add(new(structure.Position,structure.StructureRange.Value,232));
            }
            foreach(var c in a.Combatants)
            {
                if(c.Team==a.Team||c.Handle==e.Handle)continue;
                if(!c.Position.HasValue||!c.Range.TryValue(out float range)||!c.Dps.TryValue(out float dps)){complete=false;break;}
                if(range>0&&dps>0&&Vector3.Distance(self,c.Position.Value)<=range+1000)covers.Add(new(c.Position.Value,range,dps*1.5f));
            }
            var forecast=state.HeroForecast.Forecast(TradeActor(a),id,now.Simulation.Value,self,e.Position,a.Dps,covers,
                (from,to)=>QueryTradeEscape(a,from,to,hero:true),complete&&resources&&inRange&&e.SelfLineOfFire,
                contact.Supported?contact.Seconds:null,hp,ready?a.HeroCycleSeconds:null);
            if(forecast.Complete)t=HeroFinisherPerception.Apply(t,forecast,stamp,Estimate(new Seconds(contact.Seconds)));
            targets.Add(t);
            EvidenceJournalWorker.EnqueueDiagnostic("N5_HERO_FINISHER_FORECAST",new{actor=a.Handle,life=a.Life,tick=now.Tick.Value,target=e.Handle,hp=resources?(int?)hp:null,max=resources?(int?)max:null,
                healthSample=e.HeroHealthSample,
                contact,forecast,nominalDps=a.Dps,appliedLowerFraction=a.Dps>0?forecast.EffectiveDpsLower/a.Dps:0,
                scope="conditional motion prediction; abilities/dashes/escapes Unsupported; max is native snapshot with producer age Unknown, not instantaneous HUD value; not shot/kill/physical-exit proof"});
        }
    }
}
