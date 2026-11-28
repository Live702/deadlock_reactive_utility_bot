namespace Bot.Utility.ValveReplica;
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
    public static readonly float? MinAbilityAimTime=null;     // m_flMinAbilityAimTime: value Unknown
}
// Schedule vocabulary (n8 6872 classification: 17 SCHED_BOT_* names; n8 counts 16 on 6882, which one is absent is Unknown) as DATA only. Selection logic (the
// SelectSchedule ladder) is n6's (n1 12:56 split). The run-106 tally gives the observed mix.
public enum ValveSchedule
{
    Unknown=0, Idle, TestIdle, TestSchedule, FutureIdle, PushLane, AttackEnemy, DefendBase, DefendObjective, RetrieveIdol, ReturnIdol,
    UseAbility, UseZiplineFromBase, Ziplining, RetreatZipline, RetreatWalk, MoveToLocation, TakeoverSupportAlly,
    // Seen in the run-106 tally but not in the SCHED_BOT_* classification list.
    ForcedGo, MoveWithoutGoal,
    // n6 (schedule layer): the decoded fallback and the failure schedule the CAI loop needs (generic loader 0x6e3360).
    WaitForReevaluate, Fail
}
public static class ValveSchedules
{
    public static string NativeName(ValveSchedule s)=>s switch
    {
        ValveSchedule.ForcedGo=>"FORCED_GO",ValveSchedule.MoveWithoutGoal=>"MOVE_WITHOUT_GOAL",ValveSchedule.Unknown=>"",
        ValveSchedule.WaitForReevaluate=>"WAIT_FOR_REEVALUATE",ValveSchedule.Fail=>"FAIL",
        _=>"SCHED_BOT_"+string.Concat(s.ToString().Select((c,i)=>i>0&&char.IsUpper(c)?"_"+c:c.ToString())).ToUpperInvariant()
    };
    public static ValveSchedule FromNative(string? name)
    {
        if(string.IsNullOrEmpty(name))return ValveSchedule.Unknown;
        foreach(var s in Enum.GetValues<ValveSchedule>())if(s!=ValveSchedule.Unknown&&(NativeName(s)==name||NativeName(s)=="SCHED_BOT_"+name))return s;
        return ValveSchedule.Unknown;
    }
    // Run 106 native schedule tally (evidence/n7-brain-off-checklist/run106-native-schedule-tally.txt via n8 12:50).
    public static readonly IReadOnlyDictionary<ValveSchedule,int> Run106Tally=new Dictionary<ValveSchedule,int>
    {
        [ValveSchedule.ForcedGo]=20598,[ValveSchedule.PushLane]=6335,[ValveSchedule.MoveWithoutGoal]=4079,[ValveSchedule.RetrieveIdol]=270,
        [ValveSchedule.ReturnIdol]=212,[ValveSchedule.UseAbility]=199,[ValveSchedule.DefendBase]=102,[ValveSchedule.Ziplining]=98,
        [ValveSchedule.RetreatZipline]=89,[ValveSchedule.Idle]=38,[ValveSchedule.UseZiplineFromBase]=33,[ValveSchedule.RetreatWalk]=24,
    };
}
// The combat decision order (0x854260): the first step that acts wins the update; the gun is last, then movement.
public enum ValveCombatStep { AbilityUse, Parry, Melee, Reload, Roll, GunAttack }
public static class ValveCombatOrder
{
    public static readonly ValveCombatStep[] Order=[ValveCombatStep.AbilityUse,ValveCombatStep.Parry,ValveCombatStep.Melee,ValveCombatStep.Reload,ValveCombatStep.Roll,ValveCombatStep.GunAttack];
    // Returns the first step whose predicate acts, or null.
    public static ValveCombatStep? First(Func<ValveCombatStep,bool> acts){foreach(var s in Order)if(acts(s))return s;return null;}
}
