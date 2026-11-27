// Default-off semantic experiment; captured once per plugin lifetime.
internal static class LeashHotStovePolicy
{
    internal static readonly bool Enabled=Environment.GetEnvironmentVariable("N5_BOUNDED_HOT_STOVE")=="1";
}
