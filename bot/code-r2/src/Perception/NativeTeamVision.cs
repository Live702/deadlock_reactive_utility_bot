namespace Bot.Perception;

// N5_TEAM_VISION_NATIVE (n1 plan step; n8 21:43 decode of 6880 server.dll; n2 amends 21:47; default OFF).
// What our TEAM legitimately knows about an enemy hero (EMinimapRevealReason):
//   0 our HERO sight: LOS, 3-D range 2500, any direction within 157.5 u, else a ~162 degree cone;
//   1 it damaged one of our HEROES: revealed 1 s;
//   2 our NPC senses it (radius below; lane TROOPERS never sense), or it damaged one of our NPCs: 2 s;
//   3 it damaged one of our OBJECTIVES (shrine, base guardian, Guardian, Walker, Patron): 1 s.
// Target modifier states: 74 VisibleToEnemy forces visible; 33 Obscured, 34 InvisibleToEnemy, 218
// InvisibleOnMinimap hide. NPC sensing is radius-only here (LOS for NPC senses is not decoded; disclosed).
public enum RevealVictim { Hero, Npc, Objective }
public static class NativeTeamVision
{
    public const float HeroConeDegrees=162f,AnyDirectionUnits=157.5f;
    // n8 B (npc_units.vdata 6880 m_flSightRangePlayers): Guardian 1338.58, Walker 944 (1200 is its initial sight
    // range, not used), Patron 3000 in phase 1 and 600 in phase 2, base guardian 1100. Neutrals are on the neutral
    // team and grant no vision to either side.
    public const float GuardianSenseUnits=1338.58f,WalkerSenseUnits=944f,PatronSenseUnits=3000f,PatronPhase2SenseUnits=600f,BaseGuardianSenseUnits=1100f;
    public static float SenseRadius(string? role,bool patronPhase2=false)=>role switch{"guardian"=>GuardianSenseUnits,"walker"=>WalkerSenseUnits,
        "patron"=>patronPhase2?PatronPhase2SenseUnits:PatronSenseUnits,"barrack"=>BaseGuardianSenseUnits,_=>0f};
    public static bool StructureSenses(string? role,float distance,bool patronPhase2=false)
        =>float.IsFinite(distance)&&distance>=0&&SenseRadius(role,patronPhase2) is var r&&r>0&&distance<=r;
    // n8 D (6880 ConVar defaults).
    public static float RevealSeconds(RevealVictim victim)=>victim switch{RevealVictim.Npc=>2f,_=>1f};
    public static bool DamageRevealed(float? revealedUntil,float now)
        =>revealedUntil is{} u&&float.IsFinite(u)&&float.IsFinite(now)&&now<=u;
    public static bool ObserverCounts(bool isHero,bool isTrooper,bool nativeVision)=>isHero||isTrooper&&!nativeVision;
    public static bool AnyDirection(float distance)=>float.IsFinite(distance)&&distance>=0&&distance<=AnyDirectionUnits;
    // n8 E.1: 74 forces visible; else 33 / 34 / 218 hide; else no state verdict (null).
    public static bool? StateVerdict(bool visibleToEnemy,bool obscured,bool invisibleToEnemy,bool invisibleOnMinimap)
        =>visibleToEnemy?true:obscured||invisibleToEnemy||invisibleOnMinimap?false:null;
}
