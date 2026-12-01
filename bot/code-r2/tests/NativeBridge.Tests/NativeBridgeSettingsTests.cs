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
