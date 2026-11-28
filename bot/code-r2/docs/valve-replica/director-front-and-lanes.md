# ValveReplica: Director front points and lane assignment (coverage elements 6 and 7)

Source: n8 spec 9, `_scratch/valve-replica/spec/2026.11.28-13.38_spec_valve-bot-director.md`. Re-implemented from the prose; no code copied.

Code: `src/Utility/ValveReplica/ValveDirector.cs`. Tests: `tests/TargetChoice.Tests/ValveDirectorTests.cs`.

| Element | Code | Tests |
|---|---|---|
| FRONT (0x84d880), spec 12 (n8 14:59): S = our OUTERMOST standing Guardian or Walker (farthest from our base), else the base; O = the first lane node at least the enemy outermost tower's m_flSightRangePlayers (1,338.58 / 944) from it, stepping toward our side (no E: our base point); blend when the lane flow at P0 points along d, else P0. EARLIER (13:48): S = the next lane structure, else the base; d = normalise(O − S); r = floor(match minutes) / 8, clamped to 1 (C1 = the laning end time, 8); P0 = S − d × 5 × r (C2 = 5 u, no metre factor). If the nearest node is behind P0, front = P0; else (1 − r) × P0 + r × O. | `ValveDirectorFront.Compute` | 7 tests, including the feed into the spec 3 stand |
| Objective planner (0x817090), steps 1-5: late game = minutes × 360 (as observed); F and not late gives defend_lane; no own structures gives attack_t1; no enemy structures, zip < 0.4 and the predicate gives defend_zipline; otherwise the lane manager decides | `ValveObjectivePlanner` | 5 tests |
| Pre-pass (0x865b30): a forced lane beats training, which beats the assigned lane, then an inactive lane is replaced, then the manager runs. The change is stamped; the notify timer is 20 s. | `ValveLaneAssigner.PrePass` | 5 tests |
| ChangeLane (0x807260): keep the current lane if it changed less than 40 s ago | `ValveLaneAssigner.ChangeLane` | 1 test |
| Base threat (0x807ad0): within 3,000 u of our base; the bot count excludes self and counts heroes respawning within 10 s | `ValveDirectorHelpers` | 2 tests |
| Director ConVar defaults and the objective names 0-8 | `ValveDirectorData`, `ValveLaneObjective` | 1 test |

**Faithful quirk:** late game = minutes × 360 is CONFIRMED (n8 13:48). That is 6,480 s, so it never fires in practice. "Use 60" is a candidate improvement only.

**Inferences:**
- When the node is behind P0, the front's height is the structure's.
- The first lane counts as a change, so it is stamped.
- The base threat is measured 2-D.

**Host-supplied** (not decoded or unnamed):
- the structure (`0x829470`) and the objective point (`0x82e4e0`);
- the nearest-node query;
- flag F;
- S(L, T) and which side it counts;
- the predicate `0xa38150`;
- the lane manager's choice for objectives 4-8;
- `0x867ac0`.
