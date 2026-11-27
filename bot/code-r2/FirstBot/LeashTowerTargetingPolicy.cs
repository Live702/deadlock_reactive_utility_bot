// Opt-in semantic experiment. Host policy is captured once for the plugin lifetime.
internal static class LeashTowerTargetingPolicy
{
    internal static readonly bool Enabled=Environment.GetEnvironmentVariable("N5_TOWER_TARGETING_FIX")=="1";
}
