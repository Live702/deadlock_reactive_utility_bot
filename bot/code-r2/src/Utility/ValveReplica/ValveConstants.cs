namespace Bot.Utility.ValveReplica;
// RVAs (6882, n8 02.50): UpdateInputCommands 0x848440 (combat 0x854260, aim 0x8705d0, serialization 0x8092c0, scratch reset 0x80ec20); AbilityUse 0x853a40, Parry 0x8551f0, Melee 0x854ed0, Reload 0x855cd0, Roll 0x81f230, GunAttack 0x8558b0.
// Registered ConVar defaults and brain VData values, as decoded by n8 (6882 registration code and npc_units
// npc_player_bot_brain). These are resource/registration values, not sampled live values.
public static class ValveConVars
{
    public const float EnemyReactionTime=.75f;      // citadel_bot_brain_enemy_reaction_time
    public const float StopShootingLosTime=.5f;     // citadel_bot_brain_stop_shooting_los_time
    public const float AimAngleAttack=.9f;          // citadel_bot_brain_aim_angle_attack: a dot product, about 25.8 degrees
    public const float AimInaccuracy=0f;            // citadel_bot_brain_aim_inaccuracy (degrees)
    public const float AimInaccuracySpeed=.01f;     // citadel_bot_brain_aim_inaccuracy_speed
    public const float AimVerticalOffset=0f;        // citadel_bot_brain_aim_vertical_offset (world units)
}
public static class ValveBrainData
{
    public const float TurnRate=15f;                // m_flTurnRate (VData +0x34c)
    public const float MinLanePathDistance=250f,MaxPathDistance=1300f,NavGoalTolerance=32f,FaceTargetDistance=1200f;
    public const float ReloadEnemyFarPct=.5f,EnemyDistanceForReload=1200f,ReloadEnemyLoSPct=.5f,ReloadEnemyLosTime=.5f,MinShootTimeToReload=.75f;
    public const float RepickSeconds=.2f;           // BestEnemy sets the re-pick deadline now + 0.2
    public const float SeenGracePeriod=1.75f;       // m_flSeenGracePeriod: candidates kept after sensing stops
    // Brain +0xcb4. n8 02.50 named the VData field read by the aim routine m_flMinAbilityAimTime (value Unknown); spec 6
    // reads the brain constant at +0xcb4 as 0.5 in the ability chooser's timer. Same offset: 0.5 s.
    public const float AbilityTimerConstant=.5f;
    public static readonly float? MinAbilityAimTime=AbilityTimerConstant;
}
// The combat decision order (0x854260): the first step that acts wins the update; the gun is last, then movement.
public enum ValveCombatStep { AbilityUse, Parry, Melee, Reload, Roll, GunAttack }
public static class ValveCombatOrder
{
    public static readonly ValveCombatStep[] Order=[ValveCombatStep.AbilityUse,ValveCombatStep.Parry,ValveCombatStep.Melee,ValveCombatStep.Reload,ValveCombatStep.Roll,ValveCombatStep.GunAttack];
    // Returns the first step whose predicate acts, or null.
    public static ValveCombatStep? First(Func<ValveCombatStep,bool> acts){foreach(var s in Order)if(acts(s))return s;return null;}
}
