namespace MetaBot.Movement.Legacy;

// J13: Hold-only Mantle block (pure rule; executor mechanics only).
internal static class HoldMantleBlock
{
    internal const ulong MantleBit=1UL<<48; // InputButton.Mantle; run 58: 86/86 Hold hops took off on this bit in raw word[2] (n8 05.24).
    // Blocks ONLY Mantle, ONLY while our own executor holds the current life on a fresh, unreleased,
    // Hold-requested inhibit frame. Every other button, executor, Move and released or stale frame passes untouched.
    // Never global: zipline dismount shares this bit (n8).
    internal static ulong Mask(bool enabled,bool ourExecutor,bool current,bool inhibited,bool released,bool holdRequested)
        =>enabled&&ourExecutor&&current&&inhibited&&!released&&holdRequested?MantleBit:0;
}
