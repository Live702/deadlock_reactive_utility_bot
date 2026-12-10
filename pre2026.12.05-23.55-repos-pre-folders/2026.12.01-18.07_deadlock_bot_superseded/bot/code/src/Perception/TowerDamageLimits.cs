namespace Bot.Perception;

// n1 21:0x (follow-up to n6 038b47a, with n8): read the Guardian and Walker player-damage limits LIVE so a game update
// cannot silently move them. Sources (6871/6880 generated schema):
// - Guardian CNPC_TrooperBossVData.m_flInvulRange (6880: 944.882)
// - Walker CNPC_Boss_Tier2VData.m_flInvulModifierRange (6880: 866.142)
// - Guardian height rule: ConVar citadel_t1_boss_attackable_height_diff (default 20; developmentonly, so it may be
//   hidden from ConVar.Find)
// Behaviour-neutral: the caps keep n6's absolute margins, so at the 6880 values they are exactly 900 and 820 and the
// allowance is exactly 20. A missing, non-finite or implausible read falls back to n8's constants and says so.
public readonly record struct TowerDamageLimit(string? Role,float NativeRange,float DamageCap,bool HeightGated,float HeightAllowance,
    string RangeSource,string HeightSource)
{
    public bool FromConstants=>RangeSource.StartsWith("fallback",StringComparison.Ordinal);
}

public static class TowerDamageLimits
{
    // Plausibility bounds for a live read. Outside them the read is treated as failed (not as a new limit).
    public const float MinimumPlausibleRange=300,MaximumPlausibleRange=3000,MaximumPlausibleHeightAllowance=500;
    // n6 038b47a's margins inside the native range. Sterbenz: both subtractions are exact in float, so
    // NativeRange - margin reproduces the 900 / 820 caps exactly.
    public const float GuardianMargin=SustainedFireGeometry.GuardianNativeRange-SustainedFireGeometry.GuardianDamageCap;
    public const float WalkerMargin=SustainedFireGeometry.WalkerNativeRange-SustainedFireGeometry.WalkerDamageCap;

    // n8 23:10 (6880): the SHRINE zeroes player gun and ability damage at or beyond 450 u 3-D (a ranged-armor modifier).
    // Same margin as the Guardian (20 u): fire is admitted within 430 u. Constant (no live read decoded yet); used only by
    // N5_SHRINE_PLINTH_3D, so existing Guardian / Walker callers are unchanged.
    public const float ShrineNativeRange=450;
    public static readonly TowerDamageLimit Shrine=ResolveShrine(null);
    // n2 23:11: read LIVE from the shrine's CDestructableBuildingVData.m_RangedArmorModifier
    // (CCitadel_Modifier_Basic_RangedArmorBonusVData.m_flInvulnRange); fallback 450. Cap = range - 20 u, 3-D, no height rule.
    public static TowerDamageLimit ResolveShrine(float? vdataRange)
    {
        var (range,source)=Range(vdataRange,ShrineNativeRange,"vdata CDestructableBuildingVData.m_RangedArmorModifier.m_flInvulnRange");
        return new("shrine",range,range-SustainedFireGeometry.FireAdmissionMargin,false,0,source,"not gated (shrine: no height rule)");
    }
    public static readonly TowerDamageLimit Unlimited=new(null,float.PositiveInfinity,float.PositiveInfinity,false,0,"no native position gate","not gated");

    // role: "guardian" / "walker" from the perception structure identity; anything else has no native position gate.
    // vdataRange: the struck structure's own VData field (null when unread). heightConVar: null when ConVar.Find fails.
    public static TowerDamageLimit Resolve(string? role,float? vdataRange,float? heightConVar)
    {
        switch(role)
        {
            case "guardian":
            {
                var (range,rangeSource)=Range(vdataRange,SustainedFireGeometry.GuardianNativeRange,"vdata CNPC_TrooperBossVData.m_flInvulRange");
                var (height,heightSource)=Height(heightConVar);
                return new(role,range,range-GuardianMargin,true,height,rangeSource,heightSource);
            }
            case "walker":
            {
                var (range,rangeSource)=Range(vdataRange,SustainedFireGeometry.WalkerNativeRange,"vdata CNPC_Boss_Tier2VData.m_flInvulModifierRange");
                return new(role,range,range-WalkerMargin,false,0,rangeSource,"not gated (Walker handler has no height rule)");
            }
            default:return Unlimited;
        }
    }

    public static bool Plausible(float? range)=>range is{} r&&float.IsFinite(r)&&r>=MinimumPlausibleRange&&r<=MaximumPlausibleRange;

    static (float,string) Range(float? read,float constant,string source)
        =>read is null?(constant,"fallback n8 6880 constant (VData unread)")
        :Plausible(read)?(read.Value,source)
        :(constant,$"fallback n8 6880 constant (VData value {read.Value} implausible)");

    static (float,string) Height(float? read)
        =>read is null?(SustainedFireGeometry.GuardianHeightAllowance,"fallback n8 6880 default (ConVar not found)")
        :float.IsFinite(read.Value)&&read.Value>=0&&read.Value<=MaximumPlausibleHeightAllowance?(read.Value,"convar citadel_t1_boss_attackable_height_diff")
        :(SustainedFireGeometry.GuardianHeightAllowance,$"fallback n8 6880 default (ConVar value {read.Value} implausible)");
}
