namespace Bot.Utility.ValveReplica;
// n7 / n2 20:33 + 05:36 (2026.11.30): retention's inputs are Valve's state on the PREVIOUS server frame (class B), never row t's.
// The store is fed on EVERY frame, before the row sampler decides whether to emit (emission is coalesced, so a store below that
// decision finds t-1 only when t-1 was itself a row). A gap of more than one tick or a new life gives no t-1: BNE, never a guess.
public sealed class ValveRetentionPrev
{
    public readonly record struct Entry(int Tick, uint Life, uint? Enemy, float? Deadline, bool? Dirty);
    private readonly Dictionary<uint, Entry> _last = new();
    // Returns the entry of tick - 1 for the same life (or null), then records this frame as the next frame's t-1.
    public Entry? Step(uint actor, int tick, uint life, uint? enemy, float? deadline, bool? dirty)
    {
        Entry? prev = _last.TryGetValue(actor, out var p) && p.Tick == tick - 1 && p.Life == life ? p : null;
        _last[actor] = new Entry(tick, life, enemy, deadline, dirty);
        return prev;
    }
}
