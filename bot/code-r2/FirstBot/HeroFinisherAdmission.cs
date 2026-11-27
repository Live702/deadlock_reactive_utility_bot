internal static class HeroFinisherAdmission
{
    internal static readonly bool Enabled=System.Environment.GetEnvironmentVariable("N5_TOWER_TRADE_FIX")=="1"
        &&System.Environment.GetEnvironmentVariable("N5_HERO_FINISHER")=="1";
}
