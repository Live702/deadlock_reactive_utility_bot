using Bot.Contracts;
using Bot.Host;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

public sealed class BoundaryTests
{
    [Fact] public void RegistrationIsInertAndForwardsExactOrderAndMultiplicity()
    {
        var legacy = new Fake();
        using var provider = new ServiceCollection().AddBotHost(legacy)
            .BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild=true, ValidateScopes=true });
        var host = provider.GetRequiredService<LegacyControllerHost>();
        Assert.Empty(legacy.Events);
        Assert.Same(host, provider.GetRequiredService<LegacyControllerHost>());
        host.Reset(); host.Pump(); host.Pump(); host.EndFrame(); host.Finish();
        Assert.Equal(new[]{"reset","pump","pump","end","finish"}, legacy.Events);
    }
    [Fact] public void DuplicateControllersFailClosed()
    {
        var services = new ServiceCollection().AddBotHost(new Fake());
        Assert.Throws<InvalidOperationException>(() => services.AddBotHost(new Fake()));
    }
    [Fact] public void LegacyExceptionsPropagateWithoutRetryOrFallback()
    {
        var legacy = new Fake { Fail = true };
        var host = new LegacyControllerHost(legacy);
        Assert.Throws<InvalidOperationException>(() => host.Pump());
        Assert.Equal(new[]{"pump"},legacy.Events);
    }
    [Fact] public void OwnedValuesCopiesCallerStorage()
    {
        int[] source = [1,2]; var owned = new OwnedValues<int>(source);
        source[0]=99;
        Assert.Equal(1,owned[0]); Assert.Equal(2,owned.Count);
    }
    [Fact] public void ContractsDoNotDependOnGameOrDependencyInjection()
    {
        Assert.DoesNotContain(typeof(ActorIntent).Assembly.GetReferencedAssemblies(), a =>
            a.Name!.Contains("Deadworks") || a.Name.Contains("DependencyInjection"));
    }
    private sealed class Fake : ILegacyControllerLifecycle
    {
        public List<string> Events { get; }=[];
        public bool Fail { get; init; }
        public void Pump() { Events.Add("pump"); if(Fail)throw new InvalidOperationException("test"); }
        public void EndFrame()=>Events.Add("end");
        public void Finish()=>Events.Add("finish");
        public void Reset()=>Events.Add("reset");
    }
}
