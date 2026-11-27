namespace Bot.Contracts;

// Detached assessments from one admitted Perception revision; no native enemy/readback.
public sealed record TargetChoiceCandidate(EntityRef Entity, Fact<EntityKind> Kind,
    Fact<bool> Admitted, Fact<bool> Enemy, Fact<bool> Alive, Fact<bool> InRange,
    Fact<float> OrdinaryValue, Fact<Hp> EffectiveHpUpper, Fact<HpPerSecond> EffectiveDpsLower,
    Fact<Seconds> AttackLatency, Fact<Seconds> OpportunityWindow,
    Fact<HpPerSecond> DamageToUs, Fact<Fraction> WaveValue);
public sealed record TargetChoiceObservation(MessageEnvelope Envelope, Fact<bool> CombatAllowed,
    Fact<bool> WeaponReady, OwnedValues<TargetChoiceCandidate> Candidates);
public enum TargetChoiceTier { Ordinary, Wave, Threat, ProjectedHeroFinisher }
public sealed record TargetChoiceDecision(bool Enabled, FocusSelection Focus,
    FireDisposition Fire, TargetChoiceTier Tier, float Value, string Reason);
