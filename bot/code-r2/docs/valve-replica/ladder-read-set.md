# Replica ladder: the ACTUAL read set per rule (tip19b, n6)

What the replica's STRICT ladder reads for each rule, from the live observer (FirstBot/NativeBrainObserver.cs) through
ValveHostedThink, and the provenance word each input carries in the row contract. "Unknown" means the rule fails closed
and is listed in replicaUnknown. Order and conditions are n8's 18:14 decode.

| # | Rule | Inputs read (source) | Provenance |
|---|---|---|---|
| 01 | TestOverride | ConVar citadel_bot_brain_force_schedule (ConVar.Find; default -1) | native-read |
| 02 | BrainDisabled | gate 0x841270: force_schedule; takeover m_pBot+0x4ba0; ConVars bot_mimic / bot_puppet / citadel_bot_record and the 8 citadel_bot_* test ConVars; m_pBot +0x4ac0 / +0x4aa8 / +0x4be0 / +0x4940 (handle -> CBaseEntity.FromHandle) / +0x4948; IsBotMatch = Bots.AiEnabled; GameRules +0x134 == 5 or map "start"; citadel_one_on_one_match | native-read (unread item -> Unknown) |
| 03 | PreGameWait | CCitadelGameRules.m_eGameState via the citadel_gamerules proxy's m_pGameRules (== 6) | native-read |
| 04 | NotAlive | pawn.IsAlive | native-read |
| 05 | Reevaluate | brain +0x1898 (guarded NativeFieldReader) | native-read; Unknown if the read is skipped |
| 07 | FountainHeal | pawn.ModifierProp.HasModifierState(InFountain); HP% = 100 x pawn.Health / pawn.GetMaxHealth() | native-read |
| 08 | Retreat | HP%; lane flag F (hosted: derived from the enemy front + heroes; front built on substitute laneNodes); home distance (EXACT: GameRules +0x16b8 / +0x16c4; else spawn-centroid substitute); zipline variant | F derived (from a substitute); variant UNKNOWN in strict (node finder + reachability unhosted); F unread at 15-20 % -> Unknown |
| 09 | PendingAbility | brain +0x1890 != 0xffff | native-read |
| 10 | DefendBase | census: enemy HERO pawns only, alive, < 2000 u (2-D, strict) of the base (n8 18:07 decode, 0x81c350; troopers are NOT counted) (EXACT: GameRules +0x100 / +0x104 entity; else Patron); responders: our heroes ranked by distance to base; self = the pawn handle; literal k+1 | derived (from native-read heroes / troopers and the base) |
| 11 | Riding | pawn.ModifierProp.HasModifierState(UsingZipline) (modifier state 89) ONLY | native-read |
| 12 | ZiplineFromBase | hosted (ValveZipFromBase: InFriendlyBase 54, NOT F, no live enemy < 30 m 2-D, gated node, projection at pawn z) | false outside the base; Unknown only while F (or an input) is unread |
| 13 | ReturnIdol | HasModifierState(HoldingIdol); return sites not hosted | false when not holding; Unknown when holding |
| 14 | SupportAlly | takeover m_pBot+0x4ba0 (not taken over -> false) | native-read; taken over -> Unknown |
| 15 | Attack | gate requires Priority >= 1, always 0 on 6882 / 6883 | decoded constant: false |
| 16 | DefendObjective | m_pBot +0x4998 (objective == 2) AND LaneGoal | objective native-read; LaneGoal as rule 18 |
| 17 | RetrieveIdol | idol-assignment COND not hosted | Unknown |
| 18 | PushLane | LaneGoal: default = hosted StandPoint (Director front from structures + substitute laneNodes, our side draw, SafeSpot AllPass substitute); CAPTURED_STAND=1 = Valve's G1 (brain +0x1714) with the decoded distance test | default derived from substitutes; captured: derived from [stand native-read, position] |
| 19 | Fallback | - | - |

Re-selection instants: a native schedule change or a task reset to 0 (a respawn alone is NOT an instant, n8 18:23).
Each re-selection row carries reselectCause (inferred from the previous frame) and its evidence.

## Read-order classes (n2 19:04 / 19:06; run 154: the observer reads POST-think, lag 0 on 769 / 769)

A = computed inside the think before SelectSchedule (row t); B = written by SelectSchedule (row t-1); C = world state
(row t-1, conditional); D = static. Source of truth: src/Utility/ValveReplica/ValveInputClass.cs (ValveInputClasses.Table).

- A (row t): working lane +0x4990 and lane objective +0x4998 (pre-pass at the top of SelectSchedule); the CAI current
  enemy (ChooseEnemy before SelectSchedule); G1 +0x1714 in captured-stand mode (written during SelectSchedule before the
  arrival test).
- A (row t), n9 156 / n2 20:04: reevaluate +0x1898 and last-ability time +0x1880.
- A (row t), n6 156 audit: alive, health / max health, the modifier states, zipline usable. EXCEPTION: on a respawn frame
  (dead at t-1, alive at t) the respawn lands after the think, so the whole t-1 life state applies (readOrder.lifeState).
- PROVISIONAL A (row t): pending ability +0x1890 (n9 154: row t reproduces Valve 44 / 44; n8 to re-read its writer).
- B (row t-1): the retreat latch +0x1720.
- C (row t-1): gate 0x841270's bot fields and takeover, game state, position,
  the unit census, structures, idols, flag F.
- D: ConVars, home / base points, zipline-node map data, lane polylines.
LIVE SHADOW: B / C come from a one-frame buffer per bot (row readOrder.classBC = "t-1", or "noPrevFrame:t" when the previous
tick was not captured); A comes from the current frame. readOrder.used and readOrder.current carry both values.
REPLAY: frames are logged rows; class B / C inputs for an instant at row t must come from the actor's row at t-1 (n7 / n9).
