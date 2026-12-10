namespace MetaBot.NativeBridge;

// The FirstBot-side gate of the seat hand-over. FirstBot's fixtures still seat the bots
// (and FirstBot still runs its AI-off guard), but with N1_NATIVE_BRIDGE=1 or
// N1_FIRSTBOT_YIELD=1 every seat belongs to the bridge: FirstBot plans, orders, aims and
// writes input for none of them. FirstBot consults this gate before composing intents,
// before writing usercmds and before rewriting ability attempts.
internal static class NativeBridgeSeats
{
    public static readonly bool YieldEnabled = NativeBridgeSettings.FromEnvironment().FirstBotYieldsSeats;

    public static bool FirstBotYields(uint pawnHandle) =>
        SeatDriverPolicy.FirstBotYields(YieldEnabled, BotOwnership.Contains(pawnHandle));
}
