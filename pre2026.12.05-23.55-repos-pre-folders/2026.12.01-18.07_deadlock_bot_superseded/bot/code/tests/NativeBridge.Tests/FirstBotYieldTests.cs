using System.Reflection;
using MetaBot.NativeBridge;
using Xunit;

// Pins the seat hand-over: with the bridge on, FirstBot drives none of its seats.
public sealed class FirstBotYieldTests
{
    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, true, false)]
    [InlineData(true, false, false)]
    [InlineData(true, true, true)]
    public void FirstBotYieldsExactlyItsOwnSeatsWhenEnabled(bool yieldEnabled, bool seated, bool yields)
    {
        Assert.Equal(yields, SeatDriverPolicy.FirstBotYields(yieldEnabled, seated));
    }

    [Fact]
    public void TheBridgeImpliesTheYield()
    {
        var settings = NativeBridgeSettings.Parse(name => name == "N1_NATIVE_BRIDGE" ? "1" : null);
        Assert.True(settings.FirstBotYieldsSeats);
    }

    // Each FirstBot entry point that drives a seat must consult the gate before it acts.
    [Theory]
    [InlineData("private void PlanCommandIntents()", "NativeBridgeSeats.FirstBotYields(entry.Key)", "ComposeForFrame(")]
    [InlineData("protected override void OnProcessUsercmdsCore(", "NativeBridgeSeats.FirstBotYields(input.Actor)", "foreach(var command in e.Usercmds)")]
    [InlineData("public sealed override void OnAbilityAttempt(", "NativeBridgeSeats.FirstBotYields(seat.EntityHandle)", "LeashingNativeController.")]
    public void EveryDrivingEntryPointChecksTheGateFirst(string signature, string gate, string firstAction)
    {
        string body = MethodBody(FirstBotSource(), signature);
        int gateAt = body.IndexOf(gate, StringComparison.Ordinal);
        int actionAt = body.IndexOf(firstAction, StringComparison.Ordinal);
        Assert.True(gateAt >= 0, $"{signature} does not call {gate}");
        Assert.True(actionAt > gateAt, $"{signature} acts ({firstAction}) before checking the seat gate");
    }

    private static string FirstBotSource()
    {
        using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Fixture.FirstBotSource")
            ?? throw new InvalidOperationException("FirstBot.cs resource missing");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    // The text from the signature to its matching closing brace.
    private static string MethodBody(string source, string signature)
    {
        int start = source.IndexOf(signature, StringComparison.Ordinal);
        Assert.True(start >= 0, $"{signature} not found in FirstBot.cs");
        int open = source.IndexOf('{', start);
        int depth = 0;
        for (int i = open; i < source.Length; i++)
        {
            if (source[i] == '{') depth++;
            else if (source[i] == '}' && --depth == 0) return source[start..(i + 1)];
        }
        throw new InvalidOperationException($"unbalanced braces after {signature}");
    }
}
