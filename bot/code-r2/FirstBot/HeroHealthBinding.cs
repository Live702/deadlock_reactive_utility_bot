using DeadworksManaged.Api;
// Binding entry: API CBaseEntity.GetMaxHealth(), virtual slot181. 6875 normalized
// body pin is n8 abi-6875 evidence; runtime use remains HELD for n2 binding review.
internal static class HeroHealthBinding
{
    internal const int SupportedBuild=6875,GetMaxHealthSlot=181;
    internal const string ServerSHA256="bf34be9b0d410d249913285a84a26e9cd930a2a087cc44acb349f5b05d7a8407";
    internal static readonly bool PawnOverrideReviewed=false; // concrete6875 slot181 is0xb8f500; n8/n2 review pending
    internal static (int Hp,int Max)? Read(CBaseEntity entity)
    {
        if(!PawnOverrideReviewed||!HeroFinisherAdmission.Enabled||Environment.GetEnvironmentVariable("N5_TOWER_TRADE_GAME_BUILD")!="6875")return null;
        int hp=entity.Health,max=entity.GetMaxHealth();
        return hp>0&&max>0&&hp<=max?(hp,max):null;
    }
}
