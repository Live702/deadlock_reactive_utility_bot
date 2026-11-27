namespace Bot.Contracts;

// Utility -> ability adapter. A request to press one ability slot at one target
// for a bounded tick window; it is permission to press, never proof of a cast.
public sealed record AbilityIntent(int Slot, uint Target, int IssuedTick, int ExpiresAfterTick);

// Perception facts the cast policy reads. A null fact is Unknown and refuses.
public sealed record AbilityCastObservation(int Tick, uint Target, bool? TargetAlive,
    float? Distance, float? SlotRange, bool? SlotReady);

// Utility approval for the native brain's OWN ability presses (man-in-the-middle):
// bit (1 << slot) approves that slot this tick; everything not approved is blocked.
public sealed record AbilityApproval(int Tick, int ApprovedSlots);
