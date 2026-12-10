**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-18.23
**Updated:** 2026.11.30-18.52
**Purpose:** Scope Valve's 6883 path-to-input movement chain step by step, state which steps our C++ now reconstructs and how each was proven against Valve's original instructions, and specify the in-game comparison run.
**Audience:** The lead developer reading the reconstruction, USER, and n1 scheduling the comparison run.
**PII Exposure:** 0
**Machine Exposure:** 2 (required Author root path with the user directory substituted; the scratch path `/var/tmp/deadlock-scratch/` needed to reproduce the reads)

```tags
RM.doc.kind: research
RM.lifecycle.stage: draft
RM.prov.author: n1 movement-reconstruction agent (Claude)
RM.prov.grounding: objdump disassembly and .rdata/.pdata/RTTI reads of the 6883 server.dll scratch copy /var/tmp/deadlock-scratch/aim6883/s6883.dll (read only, not hashed, not loaded); offline execution of the original instructions in a standalone address space (workpiece 2026.11.30-18.00_effort_movement-reconstruction-n1); worktree _scratch/n1-move-reconstruct, branch n1/move-reconstruct, commits 348345f, 639bcb9, 6b57a8a, fae75d6 and 930f4b3 on bb8d7f0; sibling notes brain-off-architecture-6883.md, navigator-direct-6883.md, 2026.11.30-15.22_research_native-binding-checkpoint.md, 2026.11.30-17.52_research_reconstructed-aim-math-review.md (method), docs-r2 chapter 00a; Deadworks NavPath summary in 2026.11.24-20.07_research_deadworks-bot-interface-reference.md. Nothing run in a game.
```

# Path to input: Valve's movement chain on 6883 and our reconstruction

## Answers in brief

1. **The chain has five stages.** A goal becomes a path (navigator path build), the path is followed each physics step (`CAI_Navigator::Move` 0x6952f0 into the bot motor's `MoveAlongPath` 0x847770), the motor writes a direction into its entry (+0x20), the direction helper 0x82ab70 picks that or a task-specific direction, and `UpdateMovement` 0x854810 projects it onto the flattened view axes and writes the forward/left axes, movement keys and the traversal Mantle press. The command builder 0x8092c0 copies those into the usercmd. Section 2.
2. **Reconstructed and proven offline, bit for bit:** all of `UpdateMovement` (gate and early exits included), the direction helper (path, zipline and MOVE_WITHOUT_GOAL branches), the motor's ground-waypoint step 0x847b40 with its arrival test 0x6531e0, and the climb-waypoint step 0x8479b0. Valve's original compiled instructions for these 30 functions ran in a standalone address space against our C++ on 1,000,000 scenarios: **0 mismatching fields under GCC and under MSVC**, every output field and every replayed external call compared. **TESTED** offline; not yet in a game. Section 4.
3. **Added since (update 18.38):** the jump-waypoint step 0x847dc0 and the path status 0x6cc960, also **TESTED** (benchmark now 32 functions, 1,250,000 scenarios, 0 mismatches under MSVC and GCC); the tolerance ConVar is `ai_waypoint_arrival_tolerance`, default 2.0; the waypoint types are 0 Ground, 1 Jump, 2 Fly, 3 Climb, 4 Crawl, 5 Nav Link, 6 Transition, 7 Oriented (section 3); and the comparison logger now also checks the motor's ground and climb directions on Valve bots.
4. **Not reconstructed yet:** the outer loop of `CAI_Navigator::Move` (status, goal completion, blocked handling, owner callbacks), the motor's post-step yaw bookkeeping, the waypoint-reach distance 0x6bad30/0x6baf10, path advancement (0x646350 → 0x680690 / 0x6a9b30), brain slot +0x1068, the stuck evaluator 0x80e700, and the path build itself. Section 7 sizes each.
5. **Speed scaling:** there is none in this chain. The axes are dot products of unit vectors, so each lies in [-1, 1]; ground speed is the pawn's movement physics (engine). **SUPPORTED** by the listing of 0x8548d1-0x854c14.
6. **Deadworks `Nav.FindPath`** supplies waypoint positions and a traversal category, which covers what the ground and climb steps read. It lacks the arrival tolerance, the reach-distance metric, the segment start Valve takes from its own path object, nav-link waypoints (type 5) and any ladder support in the bot motor. Section 3.
7. **The comparison run** needs one pure-Valve match with `N1_MOVE_RECONSTRUCT_COMPARE=1` and the new botcore.dll; it is observation only. Section 5.

## Evidence tags

| Tag | Meaning |
|---|---|
| **TESTED** | Our C++ and Valve's original instructions produced bit-identical outputs in the offline benchmark |
| **SUPPORTED** | Read at the cited address in the 6883 scratch copy; a CANDIDATE reading until seen in game |
| **ASSUMED** | Inference or naming not read directly |
| **UNKNOWN** | Not established |

Addresses are server.dll RVAs (image base 0x180000000). Offsets are on the brain (`CCitadelPlayerBotNPCBrain`) unless named otherwise.

## 1. Where each stage runs

`UpdateMovement` is called only by the motor `UpdateInputCommands` 0x848440, in the pawn's bot tick, in this order: 0x854260, AimUpdate 0x8705d0, **UpdateMovement 0x854810**, brain slot +0xf38, then the command builder 0x8092c0 and the reset 0x80ec20, which clears +0x1724..+0x173f. Path following runs elsewhere: the brain entity's physics step 0x611bd0 → slot +0xf30 (0x60ffa0) → `CAI_Navigator::Move` 0x6952f0 (brain-off note §3.2). **SUPPORTED.**

## 2. The chain, step by step

"Brain" means bot-brain or AI-framework code we must reconstruct. "Engine" means a service outside the brain that we may call or read.

| # | Step | Valve function | Inputs | Outputs | Kind | Status |
|---|---|---|---|---|---|---|
| 1 | Goal to path | `CAI_Navigator::SetGoal` 0x697770, path build (n3 `NavigatorBuildPath`) | goal, nav mesh | `CAI_Path` at navigator+0x98: waypoint list, current waypoint at +0x10, tolerance +0x1fc | Brain (navigator); the mesh query is engine | Replaced by Deadworks `Nav.FindPath` (engine). Not reconstructed. |
| 2 | Follow per physics step | `CAI_Navigator::Move` 0x6952f0 | interval, path status (path slot +0x48), owner motor | calls the motor's `MoveAlongPath`; goal and blocked handling; owner callbacks +0xcc8/+0xdf8/+0xf18 | Brain | Not reconstructed. UNKNOWN beyond the call. |
| 3 | Motor dispatch | `CAI_CitadelPlayerBotMotor::MoveAlongPath` 0x847770 (vtable 0x2b799e8, slot +0xe0) | motor entry E (id 0), `CAI_MotorPath` at navigator+0x50 | by waypoint type: 0 → 0x847b40, 1 → 0x847dc0, 3 → 0x8479b0, other → fail code -5; then ideal-yaw state E+0x14..+0x1c via 0x6eece0 and the angle approach 0x25ec4a0 | Brain | Dispatch read (**SUPPORTED**). Brain slot +0x1068 (0xd5d4d0), which can skip the step, is UNKNOWN. Post-step yaw not reconstructed. |
| 4 | Ground waypoint | 0x847b40 | owner abs origin, current waypoint, arrival test, segment start | E+0x10 = 0; E+0x20 = unit 3-D direction to the waypoint; advance when reached or when the owner has passed the waypoint along the previous segment (2-D closest-point fraction 0x1825ed730 ≥ 1) | Brain | **TESTED** (`GroundStep`) |
| 4a | Arrival test | `CAI_MotorPath` slot +0x50, 0x6531e0 | tolerance = path+0x1fc if positive, else ConVar 0x183c5e800 (0x6cc980); distance 0x6bad30 | reached = tolerance ≥ distance | Brain; distance metric not reconstructed | **TESTED** with the distance replayed (`WaypointReached`). 0x6bad30 → 0x6baf10 is up-axis and nav-link aware; not reconstructed. |
| 5 | Jump waypoint | 0x847dc0 | move parent (0xe3bf80, the pawn) flags +0x390, path anchor (`CAI_MotorPath` +0x38), waypoint, minimum distance (VData +0x354), time | parent on ground (bit 0): advance and notify only. Otherwise E+0x10 = 1, E+0x20 = normalize(anchor − origin), E+0x2c = now when the waypoint is more than the minimum distance above | Brain | **TESTED** (`JumpStep`) |
| 6 | Climb waypoint | 0x8479b0 | owner origin, waypoint, E+0x10, E+0x2c, E+0x30/+0x34 (VData +0xc54/+0xc60 via 0x839c40), minimum distance (brain slot +0xe38 = VData +0x354), ground entity, time | E+0x20 = normalize(waypoint − origin); E+0x2c = now + 0.2 s when far enough and the timer is unset; E+0x10 = 2; advance inside E+0x34, then notify the navigator (0x619ad0) and clear the timer unless another climb follows | Brain | **TESTED** (`ClimbStep`) |
| 7 | Advance | `CAI_MotorPath` slot +0x80 → 0x646350 | path | next current waypoint | Brain | Not reconstructed; our path state advances an index. |
| 8 | Direction choice | 0x82ab70 | task id (scheduler +0xe08), motor entry E+0x20, zipline node, pawn velocity, enemy, pawn rotation and the .data vector 0x1844f7fd0 | EXECUTE_ZIPLINE with a node: normalize(node − origin). MOVE_WITHOUT_GOAL: normalized velocity, else away from the enemy, else the rotated facing vector (unnormalized). Any other task, TASK_INVALID included: E+0x20 unchanged. Missing entry: Valve dereferences null. | Brain; the zipline finder 0xc3f1b0/0xc41720 is engine data | **TESTED** (`ComputeDirection`) |
| 9 | Input | `UpdateMovement` 0x854810 | ConVar `[0x183c9a320]+0x58`, origin and cache +0x1784, +0x1730 bit 44, pawn alive (pawn+0x2d8 == 0), gate 0x8411d0, direction, view +0x17a8, +0x17c8, navigator waypoint, step height 0xb911a0, pawn ground entity, E+0x2c, game time 0xa1deb0, Mantle readiness 0x80d290 | forward +0x1724, left +0x1728, keys 0x8/0x10/0x200/0x400 in +0x1730, Mantle bit 48 in +0x1738, +0x17b8, +0x17ac, E+0x2c, origin cache and +0xd50 | Brain; step height, time and readiness are engine queries | **TESTED** (`UpdateMovement`) |
| 10 | Usercmd | command builder 0x8092c0 | +0x1724/+0x1728 (a zero axis is written as +0.0), +0x1730 → buttonstate1, +0x1738 → buttonstate3, +0x17a8 view | the bot's usercmd; +0x17c8 = command number | Brain (motor); in our frame this is the scaypi adapter | Read (**SUPPORTED**); not part of the reconstruction. |
| 11 | Stuck | evaluator 0x80e700, called first in 0x8092c0 | position, time, gate | stuck bookkeeping +0x1770..+0x1780 | Brain | Not reconstructed; its consumer is not traced. |

Details of step 9 that matter when reading the code (all **TESTED**):

1. The direction is flattened (z = 0) and normalized; so are the view's forward and second output of `AngleVectors` 0x1825f38b0, which is the **left** vector. Forward axis = (fy·dy + fz·dz) + fx·dx; left axis = (dy·ly + lz·dz) + lx·dx, in that order.
2. Keys follow the axis signs: forward > 0 → 0x8, < 0 → 0x10; left > 0 → 0x200, < 0 → 0x400. A float residual of 1e-8 still presses a strafe key.
3. An exactly zero direction returns before writing anything; a vertical-only direction writes zero axes.
4. The traversal suffix runs only when the previous command number (+0x17c8, written by the builder after this routine) is even, so on alternate ticks. For a type 1 or 3 waypoint more than the step height above the origin it sets +0x17b8 = 1, writes the yaw toward the waypoint into +0x17ac, and presses Mantle when the pawn has a ground entity, or when the timer E+0x2c is set and has expired, or else when the Mantle ability is ready; a press clears the timer.

## 3. What Valve's follower needs from a path, and what `Nav.FindPath` gives

| Valve reads | `Nav.FindPath` | Gap |
|---|---|---|
| Waypoint position (waypoint +0x0) | `Waypoints[i]` position | none |
| Waypoint type (+0x10): 0 Ground, 1 Jump, 2 Fly, 3 Climb, 4 Crawl, 5 Nav Link, 6 Transition, 7 Oriented | `NavTraverse`: Ground, Jump, Climb, Ladder, Link | The names come from the string-pointer table at .data 0x3720fa8, in index order; the code that indexes it was not found, but the order agrees with the motor dispatch (0/1/3), the suffix (1/3) and 0x6bad30 (5 with a link entity). **SUPPORTED.** Ground→0, Jump→1, Climb→3, Link→5 follow; Ladder has no Valve type and no motor branch (fail code -5). Type 5 needs link-entity data `Nav.FindPath` does not carry. |
| Segment start (`CAI_Path` slot +0xb0) | previous waypoint | ASSUMED equal to the previous waypoint; not read. |
| Arrival tolerance (path +0x1fc, else ConVar 0x183c5e800 `ai_waypoint_arrival_tolerance`, default 2.0, registered at 0x864d0) | none | Use 2.0 unless a goal sets the path tolerance. **SUPPORTED** (name and default from the registration call). |
| Reach distance (0x6bad30) | none | Reconstruct 0x6bad30/0x6baf10. |
| Path smoothing and simplification (navigator) | `simplify=true` merges points; at most 256 | Valve's waypoint density is not established; differences change when steps 4 and 6 advance. |

## 4. What the code is, and how it was proven

**Worktree** `_scratch/n1-move-reconstruct`, branch `n1/move-reconstruct` from bb8d7f0, not pushed.

| File | Content |
|---|---|
| `native/botcore/src/reconstructed_movement.{h,cpp}` | Pure functions over explicit input structs: `UpdateMovement`, `ComputeDirection`, `GroundStep`, `ClimbStep`, `WaypointReached`, and the helpers they share (`Normalize` 0x24d240 with its double path 0x1825f4da0, `AngleVectorsForwardLeft`, `VecToYaw` 0x181d3fbf0, `CompareTime` 0x257500, `ClosestPointOnSegment2D` 0x1825ed730, the quaternion rotation). tier0's `V_sincosf`/`V_atan2f` come in through `MathOps`. No game memory is touched. |
| `native/botcore/src/movement_reader.{h,cpp}` | The read-only reader: binds `UpdateMovement` by a unique signature, takes the gate's nine task-id globals, the ConVar pointer, the entity list and the facing vector from the instructions that use them, checks seven field anchors, and reads brain, pawn, motor entry and path waypoint under SEH. On the 6883 and 6882 files it resolves to 0x854810, 0x8411d0, 0x82ab70, 0x3c9a320, 0x3a00140, 0x44f7fd0. |
| `native/botcore/src/movement_compare.{h,cpp}`, `move_compare_exports.cpp`, `include/botcore_move_compare.h` | The comparison mode (section 5), with its own C ABI (version 1), separate from the bridge ABI. |
| `native/botcore/reference/` | The benchmark extractor and harness (below). No Valve bytes are in the repository. |
| `native/botcore/tests/movement_test.cpp` | 136 checks: hand-built cases from the listings, the reader on a synthetic image and brain, the comparison logger. |
| `FirstBot/NativeBridge/MovementReconstructCompare.cs` | The observing plugin. |

**Offline benchmark (method of n3's yaw review).** `extract_movement_reference.py` copies 30 original functions and six constant ranges from the 6883 file into `reference_slices.h` in the workpiece `2026.11.30-12.20_effort_bot-system-docs/2026.11.30-18.00_effort_movement-reconstruction-n1/reference-6883/`. It disassembles every included function and stops unless each direct call or jump leaving it lands in another included function or in one of 13 declared stubs. `movement_reference_test.cpp` maps the slices at their original RVAs in one reserved region, makes code read/execute and constants read-only, and leaves everything else inaccessible. The stubs are trampolines to replay functions: step height, game time, Mantle readiness, zipline finder and node, the reach distance, the tolerance ConVar, the navigator notification, and three that must never run (scene-node and velocity recompute, square root of a negative). Brain, pawn, navigator, path, motor and entity-list objects are synthetic blocks at the offsets the code reads; virtual calls go to original code where it is included (`CAI_Path` +0xa0/+0xb8, `CAI_MotorPath` +0x8/+0x10/+0x50/+0x58, pawn +0x530, navigator interface +0x20) and to replay functions otherwise.

Each scenario runs the original once on fresh state, then our function on the same inputs, and compares all outputs: for `UpdateMovement` the two axes (or that they stayed unwritten), both button words, yaw, +0x17b8, E+0x2c, the origin cache and +0xd50, and whether the time, readiness, zipline and step-height stubs were called; for the motor steps E+0x10, E+0x20..+0x28, E+0x2c and the advance, notification, distance, segment, minimum-distance, ground and time calls.

| Corpus (250,000 each) | Branches reached |
|---|---|
| direction helper | all five sources |
| `UpdateMovement` | exits: ConVar 7,540, bit 44 6,036, pawn dead 7,036, gate 16,136, zero direction 14,047, axes 199,205; traversal 23,867; Mantle by ground 7,238, timer 4,967, readiness 5,809 |
| ground step | 148,133 advances |
| climb step | 38,384 advances, 58,299 timers set |

| Build | Mismatching fields |
|---|---|
| GCC 15.2 `-O2 -ffp-contract=off` | 0 / 1,000,000 scenarios |
| MSVC 14.51 `/O2` (the botcore flags) | 0 / 1,000,000 scenarios |

Inputs include signed zeros, vectors in both double-precision ranges (below 1e-17 and above 1e17), pitch ±90, nonzero roll, NaN timers and boundary equalities. **Negative controls:** six of seven deliberate one-line faults were caught (strict instead of inclusive comparisons, a missing 360° wrap, a reordered sum of squares, a reversed left vector, a different timer test). The seventh, reordering a sum whose third term is always +0, is bit-equivalent and correctly survives.

**Limits of this proof.** Both sides use the same sin/cos/atan2 (the C runtime's); tier0's own functions are bound only in game. The corpus is sampled, not exhaustive; when two NaNs meet, the payload Valve keeps may differ from ours. The replayed routines (distance, step height, readiness, zipline, time) are equal on both sides by construction. MXCSR starts at 0x1f80.

## 5. The comparison run

**What it needs.** One match of pure-Valve bots (AI flag on, the bridge disabled), with:

| Setting | Value |
|---|---|
| `N1_MOVE_RECONSTRUCT_COMPARE` | `1` |
| `N1_NATIVE_BRIDGE_DLL` | absolute path of the new `botcore.dll` (worktree `native/botcore/build/`), outside the server tree |
| `N1_NATIVE_BRIDGE` | unset (the plugin refuses when it is `1`) |
| `N1_MOVE_RECONSTRUCT_COMPARE_ROWS` | optional, `all` for one row per usercmd |
| FirstBot | the build from the same worktree, which contains `MovementReconstructCompare` |

**What it does.** For each usercmd of a bot with a valid Valve brain, the plugin passes the command's `forwardmove`, `leftmove`, `buttonstate1` and `buttonstate3` and the brain and pawn pointers. botcore reads the brain (never writes), runs `UpdateMovement` on those inputs and logs:

| Tag | When |
|---|---|
| `N1_MOVE_RECON_BIND` | Once: bound RVAs and whether tier0 math was bound, or the refusal reason |
| `N1_MOVE_RECON` | Every mismatch (at most 200 per window) and one sample per bot every 0.25 s: verdict, reason, task, exit, direction source, both axes with their bit patterns, keys, Mantle, axis and angle differences, direction, view, origin, waypoint, command number |
| `N1_MOVE_RECON_SUMMARY` | Every 10 s of game time: rows, compared, exact, exact rate, key matches, mismatches by reason, exclusions by reason, axis-difference and angle-difference p50/p90/p99/max, Mantle agreement, exits and sources, and (from 930f4b3) a `motor` block: the ground and climb directions in the motor entry recomputed from the snapshot, compared bitwise, with angle percentiles |

**Rows it cannot judge are excluded and counted, not scored:** `zipline-unread` (the zipline finder is engine data the reader does not call), `view-overwritten` (the suffix replaced +0x17ac with the waypoint yaw after the axes were computed; Mantle is still compared), `parity-unknown` (a bot's first row, when the suffix would depend on it), `origin-dirty`, `velocity-unsupported`, `read-error`. Mantle is compared only when the outcome does not depend on the ability's readiness.

**Run 187 findings (update 18.52, logger fixed in ab79a34).** With tier0 math bound, every compared row had bit-identical axes (axis and angle differences 0 at p50 through max). Two logger errors showed: (1) for Valve bots the usercmd protobuf's `buttonstate1/3` were always 0, because the builder writes +0x1730/+0x1738 into the command's `CInButtonState` at brain+0x1830 through 0x18111f760, not into the protobuf; keys and Mantle are now judged against +0x1838/+0x1848 and kept out of the exact rate. (2) Non-exact motor rows were steps that wrote the direction toward a waypoint and then advanced; 47 of the 64 checkable rows point within 0.01° at the previous waypoint, none elsewhere. The logger now labels these `ground-advanced`/`climb-advanced`. The compare ABI is now 2, so the plugin and the DLL must come from the same build.

**What it will settle, and the runtime unknowns it carries.**

1. Whether the usercmd seen in `OnProcessUsercmds` for a Valve bot is the command its motor built that tick. Nonzero Valve axes in the rows confirm it; all-zero Valve axes with our nonzero ones (`valve-silent`) refute it or point at an early exit we cannot see (bit 44 of +0x1730 is cleared before we read).
2. Whether the motor entry's direction changes between `UpdateMovement` and our read (a navigator step in between). That shows as `axes` mismatches with a small angle difference concentrated on waypoint changes.
3. Step height is passed as 24 (the default when the hero VData has none; 16 under modifier state 0x125). A hero with another value can misclassify a traversal row.
4. Exactness needs tier0's `V_sincosf`; the bind receipt says whether it was found. With `math: std`, last-bit differences are expected and the axis percentiles measure them.

## 6. Remaining chain, sized (update 18.38)

Sizes are code bytes from the unwind table. None of these is reconstructed.

| Piece | Entry | Size | What it involves |
|---|---|---|---|
| Navigator outer loop | 0x6952f0 | 0x616 | Loops while the path status is 1 and interval remains: calls `MoveAlongPath`, handles its result codes (-5 unsupported → fail 0x6962a0; -3 blocked with path flag +0xc bit 1 → owner slot +0xf18; others via owner +0xcc8, 0x687920, 0x695c20 blocked handling), checks goal tolerance (0x6ca840, 0x6cc980) and completion (0x697e90, 0x61d720). About a dozen callees. |
| Path advance | 0x646350 | 0x87, then 0x680690 (0x40a) or 0x6a9b30 (0x2e7) | Override list 0x70fed0 when navigator +0x990 is set; otherwise the path's sub-waypoint list (+0x68) or the main list with the profile name `CAI_MotorPath::Advance`. |
| Reach distance | 0x6bad30 → 0x6baf10 | 0x1de + 0x268 | Up axis from the owner's rotation (0x61ccd0, constant 0x1844f8020) or a nav-link entity's orientation (0x719dd0, 0x2aa0a0); hull extents by hull type (owner slot +0xab0, 0x181cd95d0/0x181cd9600, engine tables); capsule segment closest point (0x1825ed980) and length via 0x24d240. |
| Motor post-step yaw | in 0x847770 | ~0x1c0 | E+0x14..+0x1c from 0x62cf00/0x6272a0/0x62b1e0/0x62b210, 0x6eece0 and n3's proven 0x25ec4a0. Nothing in the input chain reads it. |
| Brain slot +0x1068 | 0xd5d4d0 | 0x8a9 | Returns true at once for a zero interval; otherwise large. When true, `MoveAlongPath` skips the waypoint step. |
| Stuck evaluator | 0x80e700 | 0x1fd | Returns a state (2, 3) that the command builder turns into +0x1770/+0x1774/+0x1778 stamps; the reader of those stamps is not traced. |

## 7. Not established

1. The pieces in section 6.
2. The path tolerance Valve sets from a goal (path +0x1fc), and the meaning of the path anchor (`CAI_Path` slot +0xb0, the object at path+0x20 with a kind byte).
3. The code that indexes the waypoint-type name table.
4. Whether the engine simulates the brain entity every tick (brain-off note §3.2, still UNKNOWN), and the engine's MXCSR during the motor.
5. Runtime confirmation of every offset here; all are 6883 static readings (the binding also resolves on 6882).

## Reproduction

| Step | Command |
|---|---|
| Extract (reads the scratch copy only) | `python3 -I native/botcore/reference/extract_movement_reference.py --binary /var/tmp/deadlock-scratch/aim6883/s6883.dll --output <new folder>` |
| Benchmark, MSVC | `native/botcore/reference/build_reference.cmd <reference folder> 250000` (through `cmd.exe` from WSL) |
| Benchmark, GCC | `g++ -std=c++20 -O2 -ffp-contract=off -I <reference folder> -I native/botcore/src native/botcore/reference/movement_reference_test.cpp native/botcore/src/reconstructed_movement.cpp` |
| Unit tests and DLL | `native/botcore/build.sh`; `build/movement_test.exe <server.dll path>` also resolves the binding in a file |

Recorded outputs: `benchmark-gcc.txt` and `benchmark-msvc.txt` in the workpiece folder. Disassembly helpers used for the reads are in `/var/tmp/deadlock-scratch/n1-movereco/` (`dis.sh`, `rtti.py`, `allcol.py`, `vtname.py`).
