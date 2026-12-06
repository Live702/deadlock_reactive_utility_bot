**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs-r4-2026-12-03-17-15
**Created:** 2026.12.03-17.15
**Updated:** 2026.12.03-21.47
**Purpose:** Explain aim controller: versions and results within the eight-page module edition.
**Audience:** The attending developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root)

```tags
RM.doc.kind: chapter
RM.lifecycle.stage: maintained
RM.prov.author: n3 (Codex), consolidating the existing documentation under USER’s eight-page instruction
RM.prov.grounding: Existing project documentation, retained bot/code-r2 source and source history; attending developer’s play review; no new game run
```

## Recap

Perception supplies observations and admitted targets. Reactive utility chooses an action or target, and the execution modules carry it out. Native code is compiled machine code; a native adapter connects our code to selected Valve routines.

**Evidence conventions.** TESTED identifies a measurement counted from a named game run by a team script. SUPPORTED identifies code, offline checks or retained reports. UNKNOWN identifies an unestablished result. The attending developer’s play observations are qualitative judgments. This edition reorganizes the existing evidence; it adds no game tests.

# Aim controller: versions and results

Aiming turns an intent such as “attack that trooper” into view angles and an attack command. **Pitch** is the up-and-down angle; **yaw** is left and right. Target admission, sight, reaction delay, aim-point selection and command delivery all affect the result.

## What aiming involves

Aiming is the part of execution that turns a decision such as "attack that trooper" into the controls a player would use. The bot first **admits** a target, meaning it accepts that the target is real, visible and allowed. It then chooses an **aim point** on the target, turns its **view angles** toward that point at a limited rate, and presses **Attack** only once the view is close enough. **Pitch** is the up-and-down view angle and **yaw** the left-and-right one.

A believable bot does not aim perfectly. Valve's bots add a deliberate **shot error**, a small random angle offset, and wait out a short **reaction time** after a new enemy appears before firing. These imperfections are designed. A bot that misses for other reasons, such as aiming at a target's feet or shaking its view, is broken rather than humanlike.

Aiming also depends on **sight**. Before firing, the bot asks the engine whether a straight line from its eye reaches the target. The engine answers these **trace** queries against collision shapes; a **trace mask** selects which collision layers count. Much of the early aim work was really sight work.

## Aim version map

The first custom controller designed its own aim and sight checks. **Option B** was a later C# implementation based on a teammate’s written reading of Valve’s aim, with deliberate differences. The native adapter calls Valve’s original compiled routine. The native reconstruction performs selected calculations in our C++ code and compares them with the original.

| System | Main files | Branch or commit | Switch |
|---|---|---|---|
| From-scratch aim and firing | `FirstBot/LeashFiringAuthority.cs`; custom sight work | 73ff61d (2026-11-25), c4addd6 (2026-11-26) | Superseded; no current switch recorded |
| Option B aim | `FirstBot/Decision/Motor/ValveAimMotor.cs`, `FirstBot/LeashingNativeController.BAim.cs`; tests in `tests/BAim.Tests` | first commit 22f57b9 (2026-11-28); read at bb8d7f0 | `N5_B_AIM=1`, default off |
| Valve's native aim, used by CONTROL runs | `FirstBot/LeashingNativeController.NativeAim.cs`, `FirstBot/LeashAiGuard.cs` | bb8d7f0 | `N5_LEASH_NATIVE_AIM=1` |
| Direct native aim adapter, run 184 | `native/botcore/src/valve_aim.cpp`, `valve_aim.h`; test `native/botcore/tests/valve_aim_test.cpp` | commit e6db99f on branch `n1/native-bridge-3f7f431` (head bb8d7f0, 2026-11-30) | `N1_NATIVE_AIM=1` calls Valve's original; default off (source: that commit's native README) |
| Native aim reconstruction | `native/botcore/src/aim_reconstruct_stage.cpp` and copied calculation helpers | branch `n1/aim-reconstruct`, retained head `eac6877` | `N1_AIM_RECONSTRUCT_COMPARE`, `N1_AIM_RECONSTRUCT_DRIVE` or `N1_AIM_RECONSTRUCT_OBSERVE`; distinct modes, default off |



[![The direct native call and the separate reconstruction path](diagrams/native-bridge-and-reconstruction.svg)](diagrams/native-bridge-and-reconstruction.svg)

## Where the work got to

### From-scratch aim

The first controller selected a point on the target’s body and fired only when the outgoing view ray reached it. Offline geometry checks passed, but the game exposed sight problems: trigger volumes blocked queries, friendly buildings passed an intended exclusion, and map annotations rejected view rays. Nearby enemies could consequently be missed before aiming began. These defects remained open in the last retained accounts.

### Option B: Valve’s design, our code

A teammate read Valve’s aim and described it; another implemented that description in C#. The motor aimed toward the upper body, turned at limited rates, waited through a reaction delay and applied a random shot offset. It also had deliberate differences from the reading, including incomplete threat and distance error scaling.

Game tests exposed target classification errors, recoil feeding back into the view state, lost attack commands and overly frequent offset changes. Fixing those integration problems allowed our aim to participate in full games. Its accuracy against Valve’s aim in matched fights was never measured.

### The native call and the reconstruction

The native adapter executed Valve’s original aim routine on our chosen targets. Its stationary, non-firing workload supported the binding and aim-point comparison. The separate reconstruction agreed on completed offline cases. Moving, firing gameplay with the copied aim remained unfinished.

## Run table

| Run or comparison | Aim implementation and source | What it provides for review |
|---|---|---|
| 5, build 6868 | Valve aim with our utility/movement; `b3db599` | The attending developer described the hybrid as the first lifelike build. |
| 6, 7 and 7b | From-scratch sight and firing checks | Nearby enemies were missed; trigger layers, friendly filtering and map annotations affected sight queries. |
| 107 and 115, build 6882 | Option B | Reaction/view handling and repeated random offsets exposed integration defects. |
| 109, 125, 127, 130 and 133 | Option B; later revision `5512499` | Full matches with our aim and inputs; no matched hit-rate measurement against Valve. Native pathing/tasks remained involved. |
| 134 | Option B demonstration, `5512499` | Stopped with an error before game end. |
| 184, build 6883 | Direct Valve call, `e6db99f` | Original routine ran with firing disabled; movement still used the scheduler. |
| 185 and 186, build 6883 | Pure-Valve aim benchmark | Supported the same aim point; moving and firing differed from the stationary adapter workload. |
| Offline comparisons | `n1/aim-reconstruct`, retained head `eac6877` | Selected helpers and completed update calls matched under the supplied cases. |

## Settings and fix reference

A **convar** is a named engine setting. A **weapon cycle** is the interval between shots. A **view cone** is the angular region in which firing is permitted. **Start-solid** means a collision query began inside a blocking volume. Distances below use the game’s world-coordinate units.

### Option B settings

All defaults are from `ValveAimProfile` in `ValveAimMotor.cs` at bb8d7f0. The source column repeats the code header (lines 15 to 22) and commit e7fc459, "Valve 6882 defaults documented by source". SUPPORTED, read in code. Nobody has measured whether these values reproduce Valve's in-game behavior.

| Constant | Default | Meaning | Source given in code |
|---|---|---|---|
| `TurnRateDegrees` | 15 | Pitch moves at most this many degrees per update | Valve `m_flTurnRate`, run 109 parity work |
| `YawRateMultiplier` | 10 | Yaw moves at most 10 × 15 degrees per second | Valve's approach-angle call, run 109 |
| `AimHeightFraction` | 0.75 | Aim point is the target origin plus 0.75 of its eye height | teammate description of Valve 6882 |
| `HeroReactionSeconds` | 0.75 | Delay before firing on a newly acquired hero; the view turns meanwhile | `citadel_bot_brain_enemy_reaction_time`, read live in run 105 |
| `ShotErrorDegrees` | 3 | Amplitude of the random per-shot offset applied to pitch and yaw | medium `attack_enemies_inaccuracy` at default difficulty 1, read live in run 105 |
| `NonHeroErrorDivisor` | 6 | Shot error is divided by 6 against non-heroes | teammate description |
| `FireConeDot` | 0.9 | Attack is held only while the view lies inside this cone | teammate description |
| `HeadChance` | 0 | Chance of aiming at the eye instead | build 6882 has no head roll, per the header |
| `LeadSeconds` | 0 | No lead on moving targets | build 6882 never reads target velocity, per the header |
| Threat and distance error scales | 1 | Not implemented as separate values | unauthored, never read (UNKNOWN in Valve) |

The live settings were read on build 6880, while the motor header describes build 6882. Consistency between those builds was not established. Commit `e7fc459` attributes specific defaults to those live reads; some older comments still describe them as developer estimates.

### Changes prompted by play

All of these were fixed on 2026-11-28. The fixes are SUPPORTED by commit messages read by n2; the runs named in the code comments are SUPPORTED by those comments.

| Commit | Time | Defect | Effect before the fix |
|---|---|---|---|
| a6bbdd3, ef06a85 | 04:44 | Attack bit was tied to the decision tick, not to the first input callback that consumed the intent | Attack presses were often lost |
| fef4d2d | 05:13 | Fire ray and aim ended at the target's feet | Aim and sight checks used the wrong point |
| 4ce32ed | 05:27 | Base wrapper types made the hero and trooper checks always false | Hero-specific reaction and error rules never applied |
| ad8ee41 | 05:40 | Pitch tracked the native eye angles, which include weapon punch | Recoil fed back until the view reached its vertical limit of −89 degrees |
| ce1480f (in-file comment) | 04:44 | View was frozen during the reaction delay | Run 107 recorded 27 percent "OutsideFov" at the field-of-view gate |
| 9fce307 | 07:12 | Shot offset re-rolled on almost every settled tick | Run 115 showed the view shaking by ±3 degrees per tick and the fire gate lagging one tick |

After 9fce307, the offset re-rolls only when the view has settled on the previous offset and a full weapon cycle has passed (`ValveAimMotor.cs` lines 80 to 92).

### Completed matches

All five runs used Option B with our code moving, aiming and firing. The recorded AI switches were off on build 6882; native pathing and scheduler involvement were not removed, so this was not proof of a stopped native brain. Each reached the game’s normal ending in the retained run register.

| Run | Start (2026-11-28) | Commit | Winner and length | AI guard readbacks off |
|---|---|---|---|---|
| 109 | 05:16 | 84adc00 | Sapphire, 1,109 s | 224 of 224 |
| 125 | 09:54 | 6d0eee5 | Sapphire, 1,340 s | 276 of 276 |
| 127 | 10:34 | b9562a5 | Amber, 1,286 s | not recorded |
| 130 | 11:11 | abb04cb | Amber, 1,176 s | 238 of 238 |
| 133 | 12:31 | 5512499 | Amber, 1,518 s (frozen demo build) | not recorded |

Run 134, the live attending-developer demonstration on the same frozen build as run 133, stopped with an error after 937 s without a game end (TESTED, retained run register). None of these runs measured hit rate, damage per shot or time on target against Valve's bots. Option B's combat accuracy is UNKNOWN.

### Sight measurements

| Finding | Run | Figures | Label |
|---|---|---|---|
| Offline checks of the custom firing sight | c4addd6 | 339 model, 129 decision and 340 leash scoring checks, plus 11 leash-report tests, all passing; the note says they establish "classification and math, not successful native shots" | SUPPORTED |
| Few enemies admitted | 6 | Enemy troopers seen in 214 and 255 raw snapshots, nearest about 163 and 483 units, yet absent from the plan; 214,372 and 245,646 native traces; 269,267 and 404,871 calls cut by the trace quota; "neither the exact blocker nor a single sufficient behavioral fix can be established" | SUPPORTED |
| Trigger volumes in the mask (engine lesson EL001) | 7, 7b | Run 7: 3,209 of 3,209 sampled traces started solid. Run 7b, 90 s window, after excluding trigger layers: 197 start-solid, 2,273 blocked, 532 clear, 293 target | TESTED |
| Friendly filter (EL003) | 7b | All 60 friendly Guardian shapes in the firing queries passed the friendly-team exclusion | TESTED |
| Map markup (EL002) | 7b | All 223 markup refusals were outgoing view rays; 155 map annotations identified | SUPPORTED |

### Native call and reconstruction measurements

| Evidence | Figures | Label |
|---|---|---|
| Three aim helpers against Valve's compiled code | Equal bit for bit over 2,022,420 cases | SUPPORTED (retained offline-comparison report) |
| Rebuilt aim update | 197,838 of 197,838 completed calls equal | SUPPORTED (same source) |
| Direct call to Valve's original: run 184, commit e6db99f, bridge branch `n1/native-bridge-3f7f431` | 600 s; Valve's aim routine called 402,889 times with no fault; yaw within 0.01 degrees of our target at the 90th percentile; server at half speed (0.50), cause inferred as console logging; bots stationary, firing disabled | SUPPORTED ([ledger, runs 183–187](A3_valve_brain.md#run-table)) |
| Runs 185 and 186, pure-Valve benchmarks | Valve's bots settle at 70.4 units of aim height against the bridge's 70.5; in motion, Valve's median yaw error is 2.2 degrees with 15.9 percent of samples settled | SUPPORTED ([ledger, runs 183–187](A3_valve_brain.md#run-table)) |

Runs 185 and 186 compare moving, firing Valve bots with the stationary, non-firing bridge bots of run 184. They support agreement on the aim point only, not on tracking.

Run 184 did not run the reconstructed aim calculation as the bot's aiming controller. It exercised Valve's original through our adapter; the first two rows above concern separate offline comparisons of our copied calculation.

### Remaining questions

| Question | Why it matters | Status |
|---|---|---|
| Does Option B hit as often as Valve's aim in the same fights? | It is the only aim of our own that plays whole matches | UNKNOWN; never measured |
| What are Valve's threat and distance error scales? | Option B sets both to 1 | UNKNOWN; never read |
| Do the build-6880 convar reads hold for build 6882 and later? | The defaults depend on them | UNKNOWN |
| Were the sight defects from runs 6 to 7b fully resolved? | Any revived from-scratch aim depends on sight | UNKNOWN; last records leave them open |
| Do real bullets pass friendly buildings? | It decides the correct friendly filter | UNKNOWN |
| Does the native reconstruction aim well while moving and firing? | Its copied aim calculation has not driven a moving, firing match; run 184 called the original routine instead | UNKNOWN; no such run |

### Reconstruction modes

| Mode | Who supplies the live angles? | Purpose |
|---|---|---|
| `N1_NATIVE_AIM` | Valve’s original routine | Direct-call adapter experiment. |
| `N1_AIM_RECONSTRUCT_COMPARE` | The original; our copy computes a comparison | Compare on captured context. |
| `N1_AIM_RECONSTRUCT_DRIVE` | The copied calculation within its supported slice | Candidate drive path, not demonstrated through a full match. |
| `N1_AIM_RECONSTRUCT_OBSERVE` | Pure-Valve bot | Instrumented observation path. |

Compare and observe capture code includes native hooks. The retained source contains those paths; the previously held instrumented aim run did not occur.

## Hooks

Copy a prompt into your LLM with this bundle available to it. Each one hooks a runbook in the `.super` folder, and pasting it authorizes what that runbook lists; the stop points are described on [D01](D01_overview.md#ask-your-llm-to-get-started).

**Change the aim module**

```text
Follow the runbook 2026.12.03-21.30_program_change-a-module.md in the .super folder of these docs. I want to change the aim module so that [describe the behavior]. Start from the revision D05's version map names for Option B and keep the change behind a default-off switch.
```

**Build and test the native aim binding**

```text
Follow the runbook 2026.12.03-21.30_program_build-and-test-the-bot.md in the .super folder of these docs. Include the native bridge build and report the three native test executables' totals.
```

**Observe Valve's aim in a match**

```text
Follow the runbook 2026.12.03-21.30_program_run-a-match.md in the .super folder of these docs. Run the REF kind so Valve drives the bots and the bridge observes Valve's aim, with my chosen length and speed.
```

**Re-find the aim routine on a new build**

```text
Follow the runbook 2026.12.03-21.30_program_port-to-a-new-game-build.md in the .super folder of these docs. Do the aim routine steps only: run the signature check on my install and report whether the binding still holds.
```

**Reproduce the direct native call**

```text
Follow the runbook 2026.12.03-21.30_program_reproduce-a-historical-run.md in the .super folder of these docs. Use run 184, the run D05 describes for the direct native call, and give me the dossier.
```

## Navigation

1. [Previous: Perception, reactive utility and the meta](D04_perception_reactive_utility_and_meta.md)
2. [Contents](D00_00_README.md)
3. [Next: Movement controller: versions and results](D06_movement_controller.md)
