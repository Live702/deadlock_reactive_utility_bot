internal static class HeroFinisherAdmission
{
    // P4 enables only the finisher; shared trade assessment does not enable tower policy.
    internal static readonly bool Enabled=System.Environment.GetEnvironmentVariable("N5_HERO_FINISHER")=="1";
}
