**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-18.39
**Updated:** 2026.11.30-18.39
**Purpose:** How our C++ reconstruction of Valve's AimUpdate (6883) works, what it covers, and what the side-by-side runs must show to call it proven.
**Audience:** The lead developer reading the code, n1, and the engineers who will schedule and read the comparison runs.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: research
RM.lifecycle.stage: draft
RM.prov.author: reconstruction agent for n1 (Claude)
RM.prov.grounding: objdump reading of the 6883 and 6882 scratch copies of server.dll (AimUpdate 0x1808705d0-0x180870ed7 and the helpers cited below); aim-routine-6883.md; 2026.11.30-17.52_research_reconstructed-aim-math-review.md (n3); offline benchmark runs of reconstructed_aim_test.exe on branch n1/aim-reconstruct at 2f67fea. No game run.
```

# Our reconstruction of AimUpdate (build 6883)

## Summary

`native/botcore/src/reconstructed_aim.{h,cpp}` on branch `n1/aim-reconstruct` is Valve's bot aim routine, AimUpdate (RVA `0x8705d0`), rewritten in C++ as a pure function. It takes one record holding every value the routine reads and returns every brain field the routine writes, plus which way through the routine the call went. It uses no Valve code. Its arithmetic is single-precision float in Valve's operation order, so its results can be bit-identical to Valve's.

Offline, the reconstruction is bit-identical to Valve's original compiled instructions. That covers 197,838 completed AimUpdate calls per build (6883 and 6882), each compared on all ten written floats, the aimed handle and the random draws consumed, plus 5,000,000 calls of the five math helpers per build, with no mismatch. Valve's routine faulted in 2,162 further calls, and the reconstruction predicted every one of those faults. In game it is unproven until the comparison runs in section 6 show the same.

Target choice, the ability-aim hold and the per-shot error remain Valve's and lie outside the proven slice (section 3). Under USER's option A they still have to be reconstructed. Botcore never calls them.

## 1. The routine, step by step

Addresses are 6883 virtual addresses (image base `0x180000000`); 6882 is byte-identical in this body. Each row is reconstructed in `ReconstructAimUpdate` in the same order.

| # | Address | What it computes |
|---|---|---|
| 1 | `0x1808705df` | If byte `+0x17b8` is set, return. Nothing is written. |
| 2 | `0x1808705ef`-`0x180870629` | `now - [+0x1880]` (entity clock minus last ability time, `0x180255b90`). If `VData+0xcb4` is greater, the call goes to the ability-aim hold (row 12). |
| 3 | `0x18087062f`-`0x18087065a` | If the pawn's ability component (`pawn+0x10e0`) reports casting (`0x18055d2e0`) or an active ability (`0x18054b7f0`), the call goes to the hold. |
| 4 | `0x180870660`-`0x180870710` | The target's handle is written to `+0x176c`. If there is no target entity, or the entity has no identity, `-1` is written and the call goes to the path branch (row 11). If the handle is `-1` or `-2`, or does not resolve through the entity list, the handle stays written and the call goes to the path branch. |
| 5 | `0x180870716`-`0x180870767` | Eye position (`0x180b91ab0`). |
| 6 | `0x1808707c8`-`0x1808708b6` | Pitch goal: vector pitch of the target's aim point (vfunc `+0x610`, handed the eye) minus the eye. For a player pawn (vfunc `+0x538`) the vertical-offset ConVar is added to the height difference; x and y get `+0.0`, which cannot change a pitch. |
| 7 | `0x180870914`-`0x180870953` | Yaw goal: vector yaw of target origin minus **brain** origin (`0x180e39490`). |
| 8 | `0x180870958`-`0x180870a43` | Wander. Only if goal `+0x1740` equals current `+0x174c` in all three components: draw yaw then pitch with `RandomFloat(-a, a)` (`a` = inaccuracy ConVar) into the goal, then move each current component one angle-approach step toward it at the inaccuracy-speed ConVar. Otherwise nothing moves. |
| 9 | `0x180870a47`-`0x180870aa6` | Tracked pitch `+0x17b4` moves toward the pitch goal by at most `VData+0x34c` **per call**, or lands on it. View pitch = wander pitch + tracked pitch. |
| 10 | `0x180870aae`-`0x180870bb3` | Current yaw `+0x17ac` and goal yaw (yaw goal + wander yaw) are each wrapped to [0, 360). The yaw approach runs at `10 x VData+0x34c` per second of per-entity frame time (`0x180650670`). `+0x17ac` is written only if the result differs from the wrapped current yaw, so an unwrapped value can survive. `+0x17a8` = view pitch, always. |
| 10b | `0x180870bbc`-`0x180870dc7` | If the Attack bit (`+0x1730` bit 0) is set: for a player-pawn target with no bot behind it (`+0x1f00` null), roll `RandomFloat(0, 1)` and set miss when the difficulty record's `+0x48` is greater. All three angles become AimPerturb's (`0x18082d050`) output. |
| 11 | `0x180870ded`-`0x180870e8b` | Path branch: find the navigator path entry holding id 0 (`0x1806514e0`) and take vector yaw of its node's `+0x20`. Yaw and pitch (toward 0) each move one angle-approach step at `VData+0x34c`. Tracked pitch = pitch. |
| 12 | `0x180870e90`-`0x180870ecd` | Ability-aim hold: all three angles from `0x1808262f0(brain, slot +0x1892)`. Tracked pitch = its pitch. |

Two of Valve's paths dereference null, and the reconstruction reports both instead of computing past them. The first is the path branch with no id-0 entry (`[0+0x20]` at `0x180870e1f`); the second is the miss roll when vfunc `+0xcd8` is true (`[0+0x1f00]` at `0x180870cea`).

The five helpers are reconstructed the same way.

| Helper | Address | Note |
|---|---|---|
| Angle wrap | `0x1803c19d0` | Outside [-180, 180]: subtract `floor(x/360 + 0.5) x 360` (with Valve's `1/360` constant), clamp with `maxss`/`minss`; then add 360 to negatives. A NaN comes out as 180. |
| Angle approach | `0x1825ec4a0` | Both ends wrapped; the step is the speed's magnitude; the shortest arc, with exact +/-180 left unwrapped. Its result is not wrapped, so values up to `360 + speed` occur (run 184's yaw 374.83). |
| Yaw approach | `0x18080e9f0` | Step = speed x dt. An exact +180 difference turns negative and an exact -180 turns positive. The result is wrapped. |
| Vector pitch | `0x181d3fad0` | `asin(-z/len)` in degrees, with length `(y*y + z*z) + x*x`. Lengths outside [1e-17, 1e17] are taken in double precision (`0x1825f4da0`). Zero length gives 0. |
| Vector yaw | `0x181d3fbf0` | `atan2(y, x)` in degrees plus 360 when negative; 0 when x and y are both zero. |

The degrees-per-radian constant is Valve's, `0x42652EE0` (57.2957763671875, one unit in the last place below the correctly rounded value). The arc functions are tier0's `V_atan2f` and `V_asinf`; in game the reconstruction calls those very functions through server.dll's import slots.

Three quirks are faithfully kept because Valve has them. The wander moves at most one step per roll. A negative wander goal, once reached, comes back in its 0-360 form, which stops further rolls. With the inaccuracy ConVar at its default 0 the routine still makes two random draws on every target call.

## 2. Inputs, outputs, and the reader

`AimInputs` holds AimUpdate's own state (`+0x1740` to `+0x17b4`), the brain scalars (`+0x17b8`, `+0x1730` bit 0, `+0x1880`, `+0x1892`, `VData+0xcb4`, `VData+0x34c`), and the world inputs. The world inputs are the entity clock and frame time, the pawn's ability state, the target handle and whether it resolves, the eye, the aim point, the player-pawn test, both origins, three ConVars, the miss inputs (vfunc `+0xcd8`, `+0x1f00`, difficulty `+0x48`), and the path node.

`aim_native.{h,cpp}` reads them. Every address it uses is decoded from an instruction of the AimUpdate body that the existing signature and field anchors have already verified: a call or RIP-relative load at a fixed offset, with its opcode bytes checked first. The same holds for the ConVar data, the entity list, the RandomFloat slot and the arc-function slots. Repeated call sites must agree. Each reconstructed helper's opening 48 bytes and the constants it loads (`1e-17`, `1e17`, degrees per radian, `1/360`, `10`) are checked too. If Valve changes a helper we copied, the binding refuses rather than running a stale copy. The reader writes nothing.

## 3. Reconstructed versus Valve's code

| Part | Status |
|---|---|
| AimUpdate's control flow, arithmetic and state (rows 1-11) | Reconstructed |
| Wrap, angle approach, yaw approach, vector pitch, vector yaw | Reconstructed |
| Path lookup `0x1806514e0` | Reconstructed in the reader (a plain search) |
| Target source `0x18082d7a0` and admission `0x180868b10` (range, line of sight, schedule veto, orb switch) | **Outside the slice.** The routine takes the target as an input handle. In the comparisons it is the handle Valve's call chose; when driving it is our core's choice, with no admission. |
| Ability-aim hold `0x1808262f0` (row 12) | **Outside the slice.** In comparisons its result is Valve's, so the angles on those calls are equal by construction and counted apart. When driving, the view holds. |
| AimPerturb `0x18082d050` (row 10b) | **Outside the slice**, same treatment. The miss roll before it is reconstructed. |
| Engine getters (clock, frame time, ability state, eye, aim point, player-pawn test, origins) | Read through Valve's getters as world facts |
| `RandomFloat`, `V_atan2f`, `V_asinf` | tier0's own, through server.dll's import slots |

None of the three outside-slice routines is called by botcore in any mode. They are resolved only so that the offline benchmark can redirect them.

## 4. Random draws and the floating-point mode

The reconstruction asks for draws through an interface, in Valve's order, each with its bounds.

When comparing, each call of Valve's AimUpdate is captured. Before the call, the code records the brain's state and the MXCSR. During the call, server.dll's RandomFloat import slot points at a recorder. The recorder forwards every call to tier0, so every draw is the real one. It records value and bounds only for calls on the capturing thread whose return address lies inside AimUpdate's body. Draws made inside AimPerturb are counted, not replayed. After the call, the code reads Valve's result and gathers the world, which the call does not change.

Ours then runs on that copy: the pre-call state, Valve's draw values replayed in order, the captured MXCSR. Our run never touches the game or the RNG stream. Valve's routine runs exactly once, unchanged. The comparison requires the same number of draws with bit-identical bounds.

When driving, draws come from tier0's RandomFloat itself, the same generator and stream Valve would use.

## 5. The three modes

| Flag (default off) | Bots | Who drives | What runs |
|---|---|---|---|
| `N1_AIM_RECONSTRUCT_COMPARE=1` with `N1_NATIVE_AIM=1` | Bridge bots, Valve AI off | Valve's AimUpdate, as today | Capture around the bridge's own call; ours on the copy; receipts |
| `N1_AIM_RECONSTRUCT_OBSERVE=1`, bridge off, `N1_NATIVE_BRIDGE_DLL` set | Pure-Valve bots, AI on | Valve's brain throughout | AimUpdate's first 14 bytes jump to a wrapper that captures around the unchanged routine (trampoline of the original 15 opening bytes); comparison on the next game frame |
| `N1_AIM_RECONSTRUCT_DRIVE=1` with `N1_NATIVE_AIM=1` | Bridge bots, Valve AI off | **Ours**; Valve's AimUpdate is not called | Gather with our target, reconstruct, write the brain fields AimUpdate owns. Ability hold, per-shot error and an unresolvable target hold the view |

In observe mode the only writes are the 14-byte code patch and the import-slot swap. Both are in server.dll, neither is game state, and both are undone at shutdown. Valve's routine and its draws are unchanged. The wrapper's extra calls are to the same engine getters AimUpdate itself uses, and they only read. Their cost and any lazy transform refresh they trigger are the only differences from a run without the flag. That this leaves the bots' behaviour unchanged is INFERRED, not measured. This is the only exact route on pure-Valve bots: the post reset at the end of each bot tick clears the Attack bit, and the draws and the call-time state are not visible from the game frame. Use drive mode only after section 6 is met.

Receipts: `N1_AIM_RECONSTRUCT` rows carry the ten compared floats for Valve and ours, their differences, both handles, Valve's draws, the step, `exact` and the input hash. Every mismatch is written, up to 64 per 10 s, with the whole capture in hex; `reconstructed_aim_test.exe --replay <hex>` recomputes it offline. Matches are written at most every 0.25 s per bot. `N1_AIM_RECONSTRUCT_SUMMARY` counts every call each 10 s and in running totals: exact, mismatches, failures, counts by step, counts and exact matches by target range (0-250, 250-500, 500-1000, 1000-2000, 2000+ u), maximum and p50/p90/p99 differences, handle and draw mismatches, and non-default MXCSR.

## 6. What proves it

The standard is bit-identity, not a tolerance. Both sides execute the same IEEE single-precision operations in the same order, call the same tier0 arc functions and run under the same MXCSR. Any difference is therefore a finding to replay, never noise. The reconstruction is proven in game when both runs below hold on the build they were run on.

1. **Observe run** (pure-Valve 6v6, 600 game s, `N1_AIM_RECONSTRUCT_OBSERVE=1`): the final summary's totals show `mismatches 0` and `failures 0`, with no handle or draw mismatch and no dropped call. `target` and `no-target` both appear with at least 10,000 exact calls each, and every range band up to 2,000 u holds at least 1,000 exact target calls. On `target-perturbed` calls (Valve fires) the tracked pitch, the wander state and the draws must still match exactly; the angles on those calls are Valve's by construction.
2. **Bridge compare run** (the run-184 fixture with `N1_AIM_RECONSTRUCT_COMPARE=1`): the same totals, `N1_NATIVE_AIM_SUMMARY` showing `reconstructionMismatch 0`, and the bridge's own behaviour unchanged from run 184.

What stays unproven even then: the three outside-slice routines, and AimPerturb's angles. The ability hold may stay unexercised, because pawns rarely cast without the brain. Drive mode then needs its own run, judged against run 184's aim metrics.

## 7. Offline evidence

`native/botcore/build.sh` builds botcore and runs four test programs: signature_scan 66, valve_aim 46, bot_core 100 and reconstructed_aim 145 checks, all passing. FirstBot builds with 0 warnings and 0 errors. NativeBridge.Tests passes 39, TargetChoice.Tests 1,865, and the ABI harness 52 against the built DLL.

`reconstructed_aim_test.exe --valve-dll <server.dll>` is the differential benchmark against Valve's original instructions. It lays the DLL's sections out in a test process without loading or initializing it. AimUpdate's calls to engine code are redirected to fakes, and its arc imports go to the C runtime (the same functions on both sides). Every page of server.dll's code outside the routine's dependency closure is made inaccessible.

Each of 200,000 random worlds is weighted toward branch switches and special floats (signed zeros, +/-180, 360, huge, tiny, NaN, infinities, raw bit patterns) and run under three MXCSR modes. Each world is checked four ways: the capture path above, the write set (AimUpdate wrote nothing but its own fields), drive mode on the restored brain (bit-identical brain to Valve's, or untouched where it holds), and fault prediction.

Results on both 6883 and 6882: 197,838 exact of 197,838 completed calls, and 2,162 Valve faults, each predicted. There were no write-set violations, drive mismatches or unexpected faults. The 5,000,000 helper calls produced no mismatch. A negative control with an arc sine one unit in the last place off is detected in 1,179 of 9,898 calls.

n3's independent harness (`2026.11.30-17.42_effort_yaw-reconstruction-n3`) also reports 0 bitwise mismatches in 2,022,420 cases on its 6883 and 6882 references for the current wrap and both approach helpers.

This is sampled evidence on a fake world. It does not show that the reader gathers the right values in game, or that the engine runs under a mode the benchmark did not try. Those questions are what section 6 answers.
