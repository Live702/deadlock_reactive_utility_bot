using MetaBot.NativeBridge;
using Xunit;

public sealed class NativeBridgeGuardTests
{
    [Theory]
    [InlineData(null, null)]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public void DisabledBridgeNeverDrives(bool? aiEnabled, bool? soloBotMatch)
    {
        BridgeGuardDecision decision = NativeBridgeGuard.Evaluate(false, aiEnabled, soloBotMatch);
        Assert.Equal(BridgeVerdict.Disabled, decision.Verdict);
    }

    [Fact]
    public void DrivesOnlyWhenBothBrainFlagsReadFalse()
    {
        Assert.Equal(BridgeVerdict.Drive, NativeBridgeGuard.Evaluate(true, false, false).Verdict);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(true, null)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    [InlineData(null, true)]
    public void AbortsWhenEitherFlagTurnsTheBrainOn(bool? aiEnabled, bool? soloBotMatch)
    {
        BridgeGuardDecision decision = NativeBridgeGuard.Evaluate(true, aiEnabled, soloBotMatch);
        Assert.Equal(BridgeVerdict.Abort, decision.Verdict);
        Assert.Contains("brain is on", decision.Reason);
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData(false, null)]
    [InlineData(null, null)]
    public void HoldsWithoutDrivingWhenAReadbackIsMissing(bool? aiEnabled, bool? soloBotMatch)
    {
        Assert.Equal(BridgeVerdict.Hold, NativeBridgeGuard.Evaluate(true, aiEnabled, soloBotMatch).Verdict);
    }
}
