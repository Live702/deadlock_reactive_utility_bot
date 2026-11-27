namespace Bot.Contracts;

// Perception-owned immutable input. Projections are observations/assessments, not policy scores.
public sealed record TradeTargetObservation(EntityRef Entity, Fact<EntityKind> Kind,
    Fact<bool> Enemy, Fact<bool> Alive, Fact<Hp> Health, Fact<Units> Distance,
    Fact<bool> InWeaponRange, Fact<int> FriendlyWaveCount, Fact<Fraction> FriendlyTankProbability,
    Fact<HpPerSecond> StructureDps, Fact<HpPerSecond> DefenderDps,
    Fact<Seconds> ApproachTime, Fact<Seconds> EscapeTime, Fact<bool> SafeExit,
    Fact<Seconds> TargetAvailableFor, Fact<Fraction> HitProbability, Fact<bool> KillModelComplete)
{
    public Fact<Seconds>? AttackLatency {get;init;}
    public Fact<Hp>? TargetMaximumHealth {get;init;}
    // Optional post-mitigation damage-rate forecast; separate from shot accuracy.
    public Fact<HpPerSecond>? EffectiveDpsLower {get;init;}
    public Fact<Fraction>? DamageModelConfidence {get;init;}
}
public sealed record TradeDamageObservation(BotSession Actor, EventId Event, TimePoint At,
    Hp Incoming, Hp Outgoing, Hp TowerOutgoing, bool ConfirmedOwnKill);
public sealed record TowerTradeObservation(MessageEnvelope Envelope, Fact<Hp> OwnHealth,
    Fact<Hp> MaximumHealth, Fact<HpPerSecond> WeaponDps, Fact<Hp> ShotDamage,
    Fact<bool> DamageFeedComplete, OwnedValues<TradeTargetObservation> Targets,
    OwnedValues<TradeDamageObservation> Damage);

public sealed record TowerTradeDecision(bool Applied, Optional<EntityRef> Target, float Score,
    float Rank, float ProjectedOutgoing, float ProjectedIncoming, float AggregateOutgoing,
    float AggregateIncoming, float CurrentIncomingDps, float ProjectedExitHp,
    float? TimeToKill, bool KillProjected, bool DiveAuthorized, string Reason);

