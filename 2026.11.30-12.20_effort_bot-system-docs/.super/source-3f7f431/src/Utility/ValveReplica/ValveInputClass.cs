namespace Bot.Utility.ValveReplica;
// READ-ORDER CLASSES (n2 19:04 / 19:06; run 154 proved the observer reads POST-think on the tick, lag 0 on 769 / 769):
//  A = computed INSIDE the think BEFORE SelectSchedule   -> row t   (the value the ladder used is still there post-think)
//  B = written BY SelectSchedule                          -> row t-1 (post-think row t already holds the ladder's OUTPUT)
//  C = world state (entities, modifiers, health, native fields written outside the ladder) -> row t-1, CONDITIONAL
//      (row t-1 is the previous tick's post-think state; world simulation between the two reads is not ordered by proof)
//  D = static for the match (map data, ConVars, decoded constants) -> either row
// Writers are n8's decodes. The live shadow uses this table: A from the current frame, B / C from a one-frame buffer.
public enum ValveInputClass { A, B, C, D }
public readonly record struct ValveInputClassRow(string Input,ValveInputClass Class,string Writer,string Row);
public static class ValveInputClasses
{
    static ValveInputClassRow R(string i,ValveInputClass c,string w)=>new(i,c,w,c switch{ValveInputClass.A=>"t",ValveInputClass.D=>"t or t-1",_=>"t-1"});
    public static readonly IReadOnlyList<ValveInputClassRow> Table=
    [
        R("testModeConVar (rule 01)",ValveInputClass.D,"ConVar citadel_bot_brain_force_schedule"),
        R("brainDisabled gate (rule 02)",ValveInputClass.C,"0x841270 over ConVars (D) + m_pBot fields + takeover (written by the bot tick / takeover)"),
        R("gameState (rule 03)",ValveInputClass.C,"GameRules m_eGameState (GameRules::Think)"),
        R("alive (rule 04)",ValveInputClass.A,"pawn life state; n6 156: row t (deaths land before the think), EXCEPT a respawn frame (t-1 dead, t alive: 2 / 2 IDLE) -> the whole t-1 life state"),
        R("reevaluate +0x1898 (rule 05)",ValveInputClass.A,"ability chooser 0x853a40 / GatherConditions; CLASS A per n9 156 (612 rows: t-1 true, t false, Valve sees t) and n2 20:04"),
        R("lastAbilityTime +0x1880",ValveInputClass.A,"ability chooser timer 0x853a40; CLASS A with +0x1898 (n2 20:04)"),
        R("workingLane +0x4990 / laneObjective +0x4998",ValveInputClass.A,"pre-pass 0x865b30 at the TOP of SelectSchedule (step 6), before rules 7-19"),
        R("inFountain / usingZipline / holdingIdol / ziplineIntro (modifier states)",ValveInputClass.A,"modifier system; n6 156: riding agrees with row t 26 / 29 (2 of the 3 are respawn frames, 1 unexplained); respawn frames take t-1"),
        R("health / maxHealth (rules 07, 08)",ValveInputClass.A,"damage / regen; n6 156: the 15 / 20 % retreat thresholds agree with row t 14 / 14"),
        R("position (pawn)",ValveInputClass.C,"movement / physics"),
        R("flag F (rules 08, 16)",ValveInputClass.C,"Director 0x84f340 (time-sliced sub-update of GameRules::Think); DERIVED here"),
        R("home / base points",ValveInputClass.D,"GameRules +0x16b8 / +0x16c4 / +0x100 (map load)"),
        R("pendingAbility +0x1890 (rule 09)",ValveInputClass.A,"ability chooser 0x853a40; PROVISIONAL A: n9 154 shows row t reproduces Valve 44 / 44 (P2 < P3 refuted); n8 to re-read the writer"),
        R("enemy units / our heroes / troopers (rule 10 census)",ValveInputClass.C,"entity positions / life"),
        R("zipline usable (rules 08, 12)",ValveInputClass.A,"zipline ability state; n6 156: the retreat variant agrees with row t 5 / 5"),
        R("zipline nodes (team, lane, position, +0x946)",ValveInputClass.D,"map data (+0x946 may change: C if it does)"),
        R("lane nodes / structures (front, stand)",ValveInputClass.C,"structures die: C; lane polylines: D"),
        R("takeover +0x4ba0 (rule 14)",ValveInputClass.C,"takeover system"),
        R("idols (rule 17)",ValveInputClass.C,"idol entities"),
        R("current enemy (CAI)",ValveInputClass.A,"ChooseEnemy in the brain think before SelectSchedule"),
        R("retreat latch +0x1720",ValveInputClass.B,"set by rule 08, cleared by rule 12 (SelectSchedule)"),
        R("G1 stand slot +0x1714 (captured-stand mode)",ValveInputClass.A,"written by LaneGoal / the rule bodies DURING SelectSchedule, before the arrival test: row t holds the value that select used"),
    ];
    public static ValveInputClass Of(string input)=>Table.First(r=>r.Input.StartsWith(input,StringComparison.Ordinal)).Class;
}
