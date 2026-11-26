using System;
using System.Collections.Generic;
using System.Linq;
using DeadworksManaged.Api;

// Support only. Invoke from the existing initialized server/game-thread context.
// Compile-checked, never loaded or invoked by n7. No settings are applied.
public static class NativeResearchReadback {
    public sealed record Readback(string Name, string Status, ConVarEntry? Entry);
    public static readonly string[] Names = [
        "citadel_solo_bot_match",
        "citadel_bot_brain_disable_movement",
        "citadel_bot_brain_disable_attacks",
        "citadel_bot_brain_disable_gun_attacks",
        "citadel_bot_brain_stop_shooting_los_time",
        "citadel_bot_brain_enemy_reaction_time",
        "citadel_bot_brain_aim_inaccuracy",
        "citadel_default_bot_difficulty",
        "citadel_bot_brain_force_schedule",
        "bot_puppet",
        "bot_mimic",
        "citadel_bot_attack_enemies",
        "citadel_bot_shop",
        "citadel_bot_use_ability",
        "citadel_bot_use_item_ability",
        "citadel_bot_melee",
        "citadel_bot_parry",
        "citadel_bot_shoot",
        "citadel_bot_use_ability_rate",
        "citadel_bot_use_ability_repeated",
        "citadel_bot_team_sensing_tick_interval",
];
    public static IReadOnlyList<Readback> CaptureConVars() {
        var entries = Server.EnumerateConVars();
        return Names.Select(name => {
            var found = entries.FirstOrDefault(x => x.Name == name);
            return new Readback(name, found == null ? "UNKNOWN_NOT_ENUMERATED" : "READ", found);
        }).ToArray();
    }
}
