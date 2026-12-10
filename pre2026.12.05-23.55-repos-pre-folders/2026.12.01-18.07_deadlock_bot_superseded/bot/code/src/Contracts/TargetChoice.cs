namespace Bot.Contracts;

// Detached assessments from one admitted Perception revision; no native enemy/readback.
public sealed record TargetChoiceCandidate(EntityRef Entity, Fact<EntityKind> Kind,
    Fact<bool> Admitted, Fact<bool> Enemy, Fact<bool> Alive, Fact<bool> InRange,
    Fact<float> OrdinaryValue, Fact<Hp> EffectiveHpUpper, Fact<HpPerSecond> EffectiveDpsLower,
    Fact<Seconds> AttackLatency, Fact<Seconds> OpportunityWindow,
    Fact<HpPerSecond> DamageToUs, Fact<Fraction> WaveValue)
{
    // Kill in progress: our own recent damage on this unit, scaled by how far it is down (0..1).
    // Unknown (default) contributes nothing. Troopers only: hero damage keeps its poke value without a kill.
    public Fact<Fraction>? KillProgress {get;init;}
    // P1 N5_TARGET_KILL_VALUE: the shared-unit kill value (TargetKillValue). Unknown (default) = not eligible
    // while the profile ranks by shared value.
    public Fact<float>? KillValue {get;init;}
    // N5_CHOOSER_PRIORITY (n4, Option B): USER's priority band for this candidate (Bot.Utility.PriorityBand as an
    // integer; 0 or null = not a candidate while the profile ranks by priority). Set only from legitimate facts.
    public int? PriorityBand {get;init;}
}
public sealed record TargetChoiceObservation(MessageEnvelope Envelope, Fact<bool> CombatAllowed,
    Fact<bool> WeaponReady, OwnedValues<TargetChoiceCandidate> Candidates);
public enum TargetChoiceTier { Ordinary, Wave, Threat, ProjectedHeroFinisher }
public sealed record TargetChoiceDecision(bool Enabled, FocusSelection Focus,
    FireDisposition Fire, TargetChoiceTier Tier, float Value, string Reason)
{
    public int PriorityBand {get;init;}
}
