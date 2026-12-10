using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
namespace Bot.Host;

// Temporary step-1 boundary. It forwards existing lifecycle calls only;
// engine-typed callbacks stay in FirstBot until their planned extraction.
public interface ILegacyControllerLifecycle
{
    void Pump();
    void EndFrame();
    void Finish();
    void Reset();
}
public sealed class LegacyControllerHost(ILegacyControllerLifecycle controller)
{
    public void Pump() => controller.Pump();
    public void EndFrame() => controller.EndFrame();
    public void Finish() => controller.Finish();
    public void Reset() => controller.Reset();
}
public static class BotHostRegistration
{
    public static IServiceCollection AddBotContracts(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services; // Pure seam DTOs require no container registrations.
    }
    public static IServiceCollection AddBotHost(this IServiceCollection services,
        ILegacyControllerLifecycle controller)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(controller);
        if (services.Any(d => d.ServiceType == typeof(ILegacyControllerLifecycle)))
            throw new InvalidOperationException("Exactly one legacy controller is required.");
        services.AddBotContracts();
        services.AddSingleton(controller);
        services.TryAddSingleton<LegacyControllerHost>();
        return services;
    }
}
