using System.Numerics;
using MetaBot.NativeBridge;
using Xunit;

public sealed class NativeBridgeSettingsTests
{
    private static NativeBridgeSettings Parse(params (string Name, string Value)[] variables)
    {
        var map = variables.ToDictionary(v => v.Name, v => v.Value);
        return NativeBridgeSettings.Parse(name => map.GetValueOrDefault(name));
    }

    [Fact]
    public void EverythingIsOffByDefault()
    {
        NativeBridgeSettings settings = Parse();
        Assert.False(settings.Enabled);
        Assert.False(settings.MoveToTestGoal);
        Assert.False(settings.FirstBotYieldsSeats);
        Assert.False(settings.NativeAim);
        Assert.Empty(settings.Problems);
    }

    [Fact]
    public void LaneGoalModeNeedsNoFixedGoal()
    {
        NativeBridgeSettings settings = Parse(
            ("N1_NATIVE_BRIDGE", "1"), ("N1_NATIVE_BRIDGE_DLL", "x.dll"),
            ("N1_NATIVE_BRIDGE_MOVE", "1"), ("N1_NATIVE_BRIDGE_GOAL_MODE", "lane"));
        Assert.Empty(settings.Problems);
        Assert.Equal(BridgeGoalMode.Lane, settings.GoalMode);
        Assert.Equal(BridgeGoalMode.Fixed, Parse().GoalMode);
        Assert.Contains(Parse(("N1_NATIVE_BRIDGE_GOAL_MODE", "nearest")).Problems, p => p.Contains("N1_NATIVE_BRIDGE_GOAL_MODE"));
    }

    [Fact]
    public void NativeAimIsItsOwnSwitch()
    {
        Assert.True(Parse(("N1_NATIVE_AIM", "1")).NativeAim);
        Assert.False(Parse(("N1_NATIVE_BRIDGE", "1"), ("N1_NATIVE_BRIDGE_DLL", "x.dll")).NativeAim);
    }

    [Fact]
    public void AimReconstructionFlagsAreOffByDefaultAndChecked()
    {
        NativeBridgeSettings none = Parse();
        Assert.False(none.AimReconstructCompare || none.AimReconstructDrive || none.AimReconstructObserve);

        var bridge = new[] { ("N1_NATIVE_BRIDGE", "1"), ("N1_NATIVE_BRIDGE_DLL", "x.dll"), ("N1_NATIVE_AIM", "1") };
        NativeBridgeSettings compare = Parse([.. bridge, ("N1_AIM_RECONSTRUCT_COMPARE", "1")]);
        Assert.True(compare.AimReconstructCompare);
        Assert.Empty(compare.Problems);
        Assert.True(Parse([.. bridge, ("N1_AIM_RECONSTRUCT_DRIVE", "1")]).AimReconstructDrive);
        Assert.Contains(Parse([.. bridge, ("N1_AIM_RECONSTRUCT_COMPARE", "1"), ("N1_AIM_RECONSTRUCT_DRIVE", "1")]).Problems,
            p => p.Contains("exclude each other"));
        Assert.Contains(Parse(("N1_NATIVE_BRIDGE", "1"), ("N1_NATIVE_BRIDGE_DLL", "x.dll"), ("N1_AIM_RECONSTRUCT_DRIVE", "1")).Problems,
            p => p.Contains("N1_NATIVE_AIM"));
        Assert.False(compare.AimReconstructDrawCapture);  // compare patches nothing unless asked
        Assert.True(Parse([.. bridge, ("N1_AIM_RECONSTRUCT_COMPARE", "1"), ("N1_AIM_RECONSTRUCT_DRAW_CAPTURE", "1")]).AimReconstructDrawCapture);
        Assert.Contains(Parse([.. bridge, ("N1_AIM_RECONSTRUCT_DRAW_CAPTURE", "1")]).Problems, p => p.Contains("N1_AIM_RECONSTRUCT_COMPARE"));
    }

    [Fact]
    public void ObserveIsForPureValveRuns()
    {
        NativeBridgeSettings observe = Parse(("N1_AIM_RECONSTRUCT_OBSERVE", "1"), ("N1_NATIVE_BRIDGE_DLL", "x.dll"));
        Assert.True(observe.AimReconstructObserve);
        Assert.False(observe.Enabled);
        Assert.False(observe.FirstBotYieldsSeats);  // Valve keeps driving every seat
        Assert.Empty(observe.Problems);
        Assert.Contains(Parse(("N1_AIM_RECONSTRUCT_OBSERVE", "1")).Problems, p => p.Contains("N1_NATIVE_BRIDGE_DLL"));
        Assert.Contains(Parse(("N1_AIM_RECONSTRUCT_OBSERVE", "1"), ("N1_NATIVE_BRIDGE", "1"), ("N1_NATIVE_BRIDGE_DLL", "x.dll")).Problems,
            p => p.Contains("pure-Valve"));
    }

    [Fact]
    public void EnabledBridgeRequiresADllPath()
    {
        NativeBridgeSettings settings = Parse(("N1_NATIVE_BRIDGE", "1"));
        Assert.True(settings.Enabled);
        Assert.Contains(settings.Problems, p => p.Contains("N1_NATIVE_BRIDGE_DLL"));
    }

    [Fact]
    public void MovementRequiresAGoal()
    {
        NativeBridgeSettings settings = Parse(("N1_NATIVE_BRIDGE", "1"), ("N1_NATIVE_BRIDGE_DLL", @"C:\b\botcore.dll"), ("N1_NATIVE_BRIDGE_MOVE", "1"));
        Assert.Contains(settings.Problems, p => p.Contains("N1_NATIVE_BRIDGE_GOAL"));
    }

    [Fact]
    public void ParsesACompleteConfiguration()
    {
        NativeBridgeSettings settings = Parse(
            ("N1_NATIVE_BRIDGE", "1"),
            ("N1_NATIVE_BRIDGE_DLL", @"C:\b\botcore.dll"),
            ("N1_NATIVE_BRIDGE_MOVE", "1"),
            ("N1_NATIVE_BRIDGE_GOAL", "-1520.5, 220, 96"));
        Assert.Empty(settings.Problems);
        Assert.Equal(@"C:\b\botcore.dll", settings.DllPath);
        Assert.Equal(new Vector3(-1520.5f, 220f, 96f), settings.TestGoal);
        Assert.True(settings.FirstBotYieldsSeats);
    }

    [Theory]
    [InlineData("1,2")]
    [InlineData("1,2,3,4")]
    [InlineData("1,x,3")]
    [InlineData("1,NaN,3")]
    [InlineData("1,2,Infinity")]
    [InlineData("1;2;3")]
    public void RejectsMalformedVectors(string text)
    {
        Assert.False(NativeBridgeSettings.TryParseVector(text, out _));
        Assert.Contains(Parse(("N1_NATIVE_BRIDGE_GOAL", text)).Problems, p => p.Contains("N1_NATIVE_BRIDGE_GOAL"));
    }

    [Fact]
    public void YieldCanBeRequestedWithoutTheBridge()
    {
        NativeBridgeSettings settings = Parse(("N1_FIRSTBOT_YIELD", "1"));
        Assert.False(settings.Enabled);
        Assert.True(settings.FirstBotYieldsSeats);
    }
}
