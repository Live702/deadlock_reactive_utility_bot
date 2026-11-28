namespace Bot.Perception;

// N5_TEAM_VISION_NATIVE (n1 plan step; n8 18:57 map-wide vision decode; default OFF). The legitimate-information
// boundary for what our TEAM knows about an enemy:
//   1. our HERO sight: LOS within 2500 u inside a ~162 degree cone (n8: about 162);
//   2. damage: an enemy that damaged one of our heroes or structures is revealed for 1-2 s (1.5 s used);
//   3. our STRUCTURE sensing: Guardian 1339 u, Walker 944-1200 u (lower bound used), Patron 3000 u.
//   Lane TROOPERS do NOT reveal. Base guardian and neutral radii are not decoded, so not used.
// Structure sensing is radius-only here: whether it needs line of sight is not decoded (asked of n8).
public static class NativeTeamVision
{
    public const float HeroConeDegrees=162f,DamageRevealSeconds=1.5f;
    public const float GuardianSenseUnits=1339f,WalkerSenseUnits=944f,PatronSenseUnits=3000f;
    public static float SenseRadius(string? role)=>role switch{"guardian"=>GuardianSenseUnits,"walker"=>WalkerSenseUnits,"patron"=>PatronSenseUnits,_=>0f};
    public static bool StructureSenses(string? role,float distance)
        =>float.IsFinite(distance)&&distance>=0&&SenseRadius(role) is var r&&r>0&&distance<=r;
    public static bool DamageRevealed(float? lastDamageAt,float now)
        =>lastDamageAt is{} t&&float.IsFinite(t)&&float.IsFinite(now)&&now>=t&&now-t<=DamageRevealSeconds;
    // Native vision never comes from our lane troopers.
    public static bool ObserverCounts(bool isHero,bool isTrooper,bool nativeVision)=>isHero||isTrooper&&!nativeVision;
}
