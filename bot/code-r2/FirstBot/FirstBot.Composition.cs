using Bot.Host;
using Microsoft.Extensions.DependencyInjection;

public sealed partial class FirstBot
{
    // Construction performs DI wiring only: no native reads/writes or lifecycle calls.
    private readonly ServiceProvider _hostServices = new ServiceCollection()
        .AddBotHost(new ExistingController()).BuildServiceProvider(
            new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
    private LegacyControllerHost ControllerHost { get; }
    public FirstBot() => ControllerHost = _hostServices.GetRequiredService<LegacyControllerHost>();

    private sealed class ExistingController : ILegacyControllerLifecycle
    {
        public void Pump() => LeashingNativeController.Pump();
        public void EndFrame() => LeashingNativeController.EndFrame();
        public void Finish() => LeashingNativeController.Finish();
        public void Reset() => LeashingNativeController.Reset();
    }
}
