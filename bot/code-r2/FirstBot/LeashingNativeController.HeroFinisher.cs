using Bot.Contracts;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
internal static partial class LeashingNativeController
{
    private static void ObserveHeroFinisherShot(ModifierEvent e)
    {
        if(!HeroFinisherAdmission.Enabled||e.Event!=EModifierEvent.GunFired)return;
        if(e.Caster is{} caster&&Actors.TryGetValue(caster.EntityHandle,out var a))
        {a.Trade??=new(a);a.Trade.HeroForecast.Shot(TradeActor(a),a.TradeNominalShot);}
    }
    private static void ObserveHeroFinisherDamage(Actor a,CBaseEntity? victim,ModifierDamageEventData damage)
    {
        if(!HeroFinisherAdmission.Enabled||victim is null||!victim.Is<CCitadelPlayerPawn>())return;
        var hero=victim.As<CCitadelPlayerPawn>();if(hero is not{IsValid:true}||hero.TeamNum==a.Team)return;
        a.Trade??=new(a);var state=a.Trade;var id=state.Identify(a,hero.EntityHandle);var now=TradeNow();
        state.HeroKills.AppliedDamage(TradeActor(a),id,now,damage.HealthBefore,damage.HealthLost);
        var info=damage.Info;
        if(a.TradePrimaryWeapon!=0&&info is not null&&info.Handle!=0&&info.Ability?.EntityHandle==a.TradePrimaryWeapon&&info.CitadelDamageType==ECitadelDamageType.Bullet)
        {state.HeroPrimaryAccepted++;state.HeroForecast.Damage(TradeActor(a),id,damage.HealthLost);}
        else state.HeroPrimaryRejected++;
    }
    internal static HookResult HeroPublicDeath(GameEvent e)
    {
        if(!Enabled||!HeroFinisherAdmission.Enabled||e.Name!="entity_killed")return HookResult.Continue;
        int victimIndex=e.GetInt("entindex_killed",-1),attackerIndex=e.GetInt("entindex_attacker",-1);
        var nativeVictim=victimIndex>=0?CBaseEntity.FromIndex(victimIndex):null;
        var pawn=nativeVictim is{IsValid:true}&&nativeVictim.Is<CCitadelPlayerPawn>()?nativeVictim.As<CCitadelPlayerPawn>():null;
        var attacker=attackerIndex>=0?CBaseEntity.FromIndex(attackerIndex):null;
        if(pawn is not{IsValid:true,IsAlive:false}||attacker is not{IsValid:true}||!Actors.TryGetValue(attacker.EntityHandle,out var actor)||actor.Trade is not{} state)return HookResult.Continue;
        var current=CBaseEntity.FromHandle<CCitadelPlayerPawn>(pawn.EntityHandle);
        bool unique=current is{IsValid:true}&&current.Handle==pawn.Handle&&current.EntityHandle==pawn.EntityHandle;
        if(!state.Ids.TryGetValue(pawn.EntityHandle,out var id))return HookResult.Continue;
        var at=TradeNow();bool joined=state.HeroKills.PublicDeath(TradeActor(actor),id,at,at,true,unique,attacker.EntityHandle==actor.Handle);
        state.HeroForecast.Forget(TradeActor(actor),id,at.Simulation.Value);
        if(joined){state.HeroConfirmedKills++;RecordTradeObservation(actor,0,0,0,true);}
        EvidenceJournalWorker.EnqueueDiagnostic("N5_HERO_OWN_KILL_JOIN",new{actor=actor.Handle,life=actor.Life,tick=at.Tick.Value,victim=pawn.EntityHandle,unique,joined,
            source="actual entity_killed callback + current full packed dead pawn + owned attacker/prior lethal; hero delivery supported-untested; absent event gives no credit"});
        return HookResult.Continue;
    }
    private static void ExpireHeroIntent(Actor a)
    {
        if(!HeroFinisherAdmission.Enabled)return;
        uint expired=HeroFinisherCompatibility.Expire(a.Scene,TradeNow().Simulation.Value);
        if(expired!=0&&a.Focus==expired){a.Focus=0;a.LastFace=default;a.NativeChosen=0;a.NativeAdmissionTick=-1;}
    }
    private static void ApplyHeroDecision(Actor a,TowerTradeDecision d,TowerTradeObservation observation)
    {
        var state=a.Trade!;state.HeroDecision=d;
        uint packed=0;
        if(d.Target.HasValue)foreach(var pair in state.Ids)if(pair.Value==d.Target.Value){packed=pair.Key;break;}
        double contact=0;
        if(d.Target.HasValue)foreach(var t in observation.Targets.AsSpan())if(t.Entity==d.Target.Value&&t.TargetAvailableFor.Value.HasValue){contact=t.TargetAvailableFor.Value.Value.Value;break;}
        HeroFinisherCompatibility.Apply(a.Scene,true,d,packed,TradeNow().Simulation.Value,contact,a.HeroSelfPointScore);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_HERO_FINISHER_DECISION",new{actor=a.Handle,life=a.Life,tick=TradeNow().Tick.Value,d,state.HeroConfirmedKills,state.HeroPrimaryAccepted,state.HeroPrimaryRejected,
            appliedToScene=a.Scene.HeroFinisherOverrideEnabled,expiresAt=a.Scene.HeroFinisherExpiresAt,scope="Utility proposal only; common selector may choose retreat; no approach, no aim/fire bypass"});
    }
}
