namespace MetaBot.NativeBridge;

internal enum BridgeVerdict
{
    // The bridge is not enabled; nothing runs.
    Disabled,
    // Valve's brain is confirmed off; our bot may drive.
    Drive,
    // A readback is unavailable (for example before a map is loaded); do not drive now.
    Hold,
    // Valve's brain is on while our bot is enabled; refuse to drive for the rest of the session.
    Abort,
}

internal readonly record struct BridgeGuardDecision(BridgeVerdict Verdict, string Reason);

// The brain-off invariant: our bot drives only while Valve's bot brain is confirmed off.
// The brain runs when CCitadelGameRules::IsBotMatch is true, which reads the game-rules AI
// byte (Deadworks Bots.AiEnabled) OR ConVar citadel_solo_bot_match, so both must read
// false. The guard only reads; it never turns the brain on or off.
internal static class NativeBridgeGuard
{
    public static BridgeGuardDecision Evaluate(bool bridgeEnabled, bool? aiEnabled, bool? soloBotMatch)
    {
        if (!bridgeEnabled)
            return new(BridgeVerdict.Disabled, "N1_NATIVE_BRIDGE is not 1");
        if (aiEnabled == true)
            return new(BridgeVerdict.Abort, "Bots.AiEnabled reads true: Valve's bot brain is on");
        if (soloBotMatch == true)
            return new(BridgeVerdict.Abort, "citadel_solo_bot_match reads true: Valve's bot brain is on");
        if (aiEnabled is null)
            return new(BridgeVerdict.Hold, "Bots.AiEnabled readback unavailable");
        if (soloBotMatch is null)
            return new(BridgeVerdict.Hold, "citadel_solo_bot_match readback unavailable");
        return new(BridgeVerdict.Drive, "Valve's bot brain is off");
    }
}
