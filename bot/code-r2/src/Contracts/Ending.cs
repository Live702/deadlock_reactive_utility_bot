namespace Bot.Contracts;

// Immutable same-Plan scalar copies. Coordinates/ranges are Source world units,
// health/damage are HP, DPS is HP/s, score/costs are dimensionless developer priors.
// The situation envelope owns every objective in the borrowed evaluation span:
// actor/life, capture tick/revision, configuration/build and expiry. The host must
// not retain native entities in this span or deliver a candidate after expiry.
// Nullable facts are Unknown; false damageability is a known current shield.
// Focus+RequestFire is atomic replace intent, never a native cease-fire promise.
public enum EndingObjectiveKind { MidBoss, BaseGuardian, Shrine, Patron, PatronPit }
public enum EndingAction { Approach, Attack, ObserveTransition }

// Detached admitted/public facts only. No entity, adapter, schedule or world-state setter.
public readonly record struct EndingObjective(
    EntityRef Entity, int Team, EndingObjectiveKind Kind, WorldPoint Position,
    bool PositionKnown, bool? Alive, bool SeenNow, bool? Damageable,
    bool Transitioning, bool? OwnPitEligible, float? Health, bool? MidBossDamageWindow=null, float? HealthAgeSeconds=null);

public readonly record struct EndingSituation(
    MessageEnvelope Envelope, bool Unlocked, int Team, WorldPoint Self, float Health, float MaximumHealth,
    float WeaponRange, float Dps, float? ExpectedIncomingDamage, int NearbyAllies);

public readonly record struct EndingCandidate(
    bool Available, EndingObjectiveKind Kind, EndingAction Action, EntityRef Objective,
    WorldPoint Destination, Optional<EntityRef> Focus, bool RequestFire, float Score, string Reason,
    bool UsedDangerPrior, float TravelCost, float DangerCost, float HealthCost);


// n2 22:56 (N5_STRUCTURE_HP_SIGHT): one source for the kill-projection age cap on a remembered structure HP (disclosed prior).
public static class StructureHealthAge { public const float KillProjectionMaximumAgeSeconds=5; }
