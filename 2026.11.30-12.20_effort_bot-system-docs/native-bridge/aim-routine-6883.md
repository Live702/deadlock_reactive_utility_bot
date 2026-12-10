**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-15.24
**Updated:** 2026.11.30-15.24
**Purpose:** How to call Valve's own aim calculation on build 6883 with the bot brain off.
**Audience:** The engineers binding our native bot to Valve's execution code, and the lead developer.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: research
RM.lifecycle.stage: draft
RM.prov.author: aim-locate agent for n1
RM.prov.grounding: objdump disassembly and .pdata/.rdata reads of scratch copies of bot-6883 and bot-6882 server.dll (AimUpdate 0x8705d0, UpdateInputCommands 0x848440, bot tick 0x856d10, gate 0x841270, AimTargetSource 0x82d7a0, admission 0x868b10, GetEnemy 0x5f6000, AimPerturb 0x82d050 head, ability-aim 0x8262f0, yaw approach 0x80e9f0, time helpers 0x650670/0xa1de10/0xa1deb0, path find 0x6514e0, post reset 0x80ec20, command builder 0x8092c0, brain spawn 0x815440, RunAI 0x6175a0, ConVar registration 0x99fcc-0x9a10c); team notes docs-r2 chapter 00b, reference 06 symbol map, NBR 2026.11.28-02.50 targeting-aim-fire, spec 2026.11.30-07.00. Nothing run.
```

# Calling Valve's aim calculation on 6883 with the brain off

## Evidence tags

| Tag | Meaning |
|---|---|
| **SUPPORTED** | Read in the 6883 disassembly for this document. The address is given. It is a CANDIDATE reading until seen in game. |
| **ASSUMED** | From team notes (cited) or inferred, not re-read here. |
| **UNKNOWN** | Not established. |

Addresses are RVAs. Image base is `0x180000000` (SUPPORTED, PE header), so VA = `0x180000000 + RVA`. Resolve by signature at run time (§3), never by constant.

## Summary

1. **AimUpdate is a separate function, not inlined.** RVA `0x8705d0` to `0x870ed7` (13 contiguous `.pdata` fragments). Its only caller is `UpdateInputCommands` at `0x848516`. No vtable or pointer reference exists. SUPPORTED.
2. **It takes one usable argument: the brain (`rcx`).** The caller also loads frame time into `xmm1`, but AimUpdate overwrites `xmm1` at `0x87061e` before any read. Return is `void`. SUPPORTED.
3. **Its output is three floats in the brain:** pitch `+0x17a8`, yaw `+0x17ac`, roll `+0x17b0`. The command builder `0x8092c0` copies exactly these into the usercmd view angles (`0x809704`-`0x809773`). SUPPORTED.
4. **Most inputs are engine-maintained** (pawn, target entity, brain origin, VData, difficulty record, ConVars, entity time). **Four are brain-maintained and go stale with the brain off:** the aim-disable byte `+0x17b8`, the Attack bit in `+0x1730`, the current schedule (`+0xe08`), and the ability-aim time and slot (`+0x1880`, `+0x1892`). We can set the first two ourselves. The schedule is read only, and two schedule ids veto the target.
5. **One crash path matters.** With no admitted target, AimUpdate faces along the navigator path and dereferences a null pointer if the path lookup fails (`0x870e0c`-`0x870e1f`). Calling only when the target is admitted, or pre-checking the path, avoids it.
6. **6882 and 6883 are the same here.** All seven functions sit at the same RVAs in both builds. Their masked bytes are identical; only callee targets outside them shift (for example eye position `0xb91aa0` on 6882, `0xb91ab0` on 6883). SUPPORTED.

## 1. The aim routines

### 1.1 Where AimUpdate sits

`UpdateInputCommands` `0x848440` (`rcx` = brain, `xmm1` = frame time from `gpGlobals+0x54`, loaded by the bot tick at `0x8574d4`-`0x8574e0`). SUPPORTED.

| Step in 0x848440 | Address | Note |
|---|---|---|
| Read game-rules state `[0x18435a398]+0xfc` | `0x848462`-`0x848471` | state 6: write yaw constant 90 or 270 by team, skip motor; state 7: run motor; other: skip motor |
| CombatDecision `0x854260` | `0x84850b` | sets button bits in `+0x1730` (GunAttack `0x855c46` ORs `0x1`) |
| **AimUpdate `0x8705d0`** | `0x848516` | `movaps xmm1,xmm6; mov rcx,rdi; call` |
| UpdateMovement `0x854810` | `0x84851e` | |
| vfunc `+0xf38` | `0x848529` | |
| Command builder `0x8092c0` | `0x848580` | always runs, copies `+0x17a8..+0x17b0` into the usercmd |
| Usercmd post `0x181beafd0` | `0x848655` | |
| Post reset `0x80ec20` | `0x84865d` | zeroes `+0x1724..+0x172c`, `+0x1730`, `+0x1738` (`0x80ec46`-`0x80ec5b`) |

That state 7 means "match in progress" is ASSUMED. The bot tick reaches `0x848440` only when gate `0x841270` returns 0 (`0x85715b`-`0x85716a`, jump to `0x8574cd`). SUPPORTED.

### 1.2 The functions we would call or rely on

| Function | RVA range (6883 = 6882) | Convention | Returns | Writes |
|---|---|---|---|---|
| **AimUpdate** | `0x8705d0`-`0x870ed7` | `rcx` = brain. `xmm1` unused. | void | brain `+0x176c`, `+0x1740`/`+0x1744`, `+0x174c`/`+0x1750`, `+0x17a8`/`+0x17ac`/`+0x17b0`, `+0x17b4` |
| AimTargetSource | `0x82d7a0`-`0x82d925` | `rcx` = brain | entity pointer or null | none seen in the body; it calls orb pick `0x823a00` (not read) |
| Admission predicate | `0x868b10`-`0x868c8d` | `rcx` = brain | bool | none |
| GetEnemy | `0x5f6000` (leaf) | `rcx` = brain | entity from `[brain+0xd40]+0x48` handle | none |
| AimPerturb | `0x82d050`-`0x82d79a` | `rcx` = bot, `rdx` = hidden return `QAngle*`, `r8` = in `QAngle*`, `r9` = target, `[rsp+0x28]` = miss byte | `rdx` | the return buffer |
| Ability-aim angles | `0x8262f0`-`0x8266a2` | `rcx` = brain, `rdx` = out `QAngle*`, `r8w` = ability slot | `rdx` | the out buffer |
| Yaw approach | `0x80e9f0` (leaf) | `xmm0` = speed, `xmm1` = current, `xmm2` = goal, `xmm3` = dt | `xmm0` | none |

All SUPPORTED, from the code at those addresses and their call sites (`0x87066b`, `0x870dab`, `0x870e9f`, `0x870b7c`).

**Correction to team notes.** TAF reads AimPerturb as `(bot, eye, angles, T, miss)`. At `0x82d0c6`-`0x82d0ce` the callee copies `[r8]` into `[rdx]` first. So `rdx` is the hidden return buffer, and AimPerturb computes the eye itself (it calls `0xb91ab0` four times). At the call site `rdx` points at the stack slot that held the eye earlier (`0x870d90`), which is reused. SUPPORTED.

### 1.3 What AimUpdate does, in order

Read from `0x8705d0`-`0x870ed7`. Every row SUPPORTED.

| # | Address | Action |
|---|---|---|
| 1 | `0x8705df` | If byte `brain+0x17b8` != 0, return. No write. |
| 2 | `0x8705ef`-`0x870629` | `now` = entity curtime (`0xa1deb0` with index `[brain+0x10]+0x38`). If `VData(+0x320)+0xcb4 > now - brain+0x1880`, go to ability-aim hold (row 12). |
| 3 | `0x87062f`-`0x87065a` | `pawn = brain+0x1868`. If `0x55d2e0(pawn+0x10e0)` or `0x54b7f0(pawn+0x10e0)` is non-zero, go to row 12. |
| 4 | `0x870660`-`0x8706b3` | `T = AimTargetSource(brain)`. Store its handle in `+0x176c`. Null goes to row 11. |
| 5 | `0x870716`-`0x870767` | `eye = 0xb91ab0(pawn, &eye, 0, 0)`. |
| 6 | `0x8707c8`-`0x8708b6` | `P = T->vfunc+0x610(&out, &eye, 1)` (hero aim point). If `T->vfunc+0x538` is true, add ConVar `citadel_bot_brain_aim_vertical_offset` to `z`. `pitchGoal = 0x181d3fad0(P - eye)`. |
| 7 | `0x870914`-`0x870958` | `yawGoal = 0x181d3fbf0(origin(T) - origin(brain))`. Origin is `0xe39490` (scene node `+0x270`, `+0xc8`). **The brain's origin, not the pawn's.** |
| 8 | `0x870958`-`0x870a43` | Wander. If current `(+0x174c, +0x1750)` equals goal `(+0x1740, +0x1744)`, roll a new goal with `RandomFloat(-a, a)` (import `0x1829c7230`), `a` = `citadel_bot_brain_aim_inaccuracy`. Approach current to goal at `citadel_bot_brain_aim_inaccuracy_speed` (`0x1825ec4a0`). |
| 9 | `0x870a47`-`0x870aa6` | Tracked pitch `+0x17b4` moves toward `pitchGoal` by at most `VData+0x34c` **per call** (no dt). |
| 10 | `0x870aa6`-`0x870bb3` | Wrap current yaw and goal yaw into (-180, 180]. `yaw = 0x80e9f0(10 * VData+0x34c, yaw, yawGoal + offset.yaw, frametime)`, where frametime is `0x650670(brain)` (per-entity time scale, `0xa1de10`). Write `+0x17ac` if changed, and `+0x17a8 = tracked pitch + offset.pitch`. |
| 10b | `0x870bbc`-`0x870dc7` | If `T` is still valid **and** `brain+0x1730 & 1`: compute miss (target is a player pawn, `T+0x1f00 == 0` meaning no bot behind it, and `RandomFloat(0,1) < bot.record+0x48`). Then `+0x17a8..+0x17b0 = AimPerturb(bot, angles, T, miss)`. |
| 11 | `0x870ded`-`0x870e8b` | No target: `+0x176c = -1`. Find a node in `[brain+0xef8]` (`0x6514e0`). Approach yaw toward its direction and pitch toward 0 at `VData+0x34c`. Write `+0x17ac`, `+0x17a8`, `+0x17b4`. |
| 12 | `0x870e90`-`0x870ecd` | Ability-aim hold: `+0x17a8..+0x17b0 = 0x8262f0(brain, &out, slot = +0x1892)`; `+0x17b4 = pitch`. |

Constants read at the addresses above: 180, -180, 360, 10, 1/360, 0.5, sign mask. SUPPORTED (`.rdata` `0x29fb684`, `0x29fb6d0`, `0x29fb68c`, `0x29fb638`, `0x29fb5ac`, `0x29fb5e0`, `0x29fb750`).

ConVar data pointers (value at `+0x58`): `0x183c9a250` = `citadel_bot_brain_aim_inaccuracy`, `0x183c9a260` = `..._aim_inaccuracy_speed`, `0x183c9a270` = `..._aim_vertical_offset`, `0x183c9a230` = `..._draw_debug`. SUPPORTED by registration code `0x99fcc`, `0x9a072`, `0x9a10c`, `0x9a431` (name in `rdx`, object `0x183c9a248/258/268/228` in `rcx`; the data pointer is object `+8`). Defaults 0, 0.01 and 0 are ASSUMED (symbol map §ConVars; TAF).

The formula agrees with TAF §(b) and with our `ValveAim.cs` reading, except for the brain-origin yaw (row 7), the per-call pitch step (row 9) and the AimPerturb argument order (§1.2).

## 2. State read, and who maintains it

"Brain-only" means its writer runs only inside the brain's tick or think, so with the brain off it holds its last value.

### 2.1 Brain (`CCitadelPlayerBotNPCBrain`, `rcx`)

| Field | Read at | Meaning | Writer | With brain off |
|---|---|---|---|---|
| `+0x17b8` byte | `0x8705df` | aim suppressed | set to 1 by UpdateMovement `0x854d1b` and by `0x8566a0` at `0x85681e`; cleared only by brain vfunc slot 370 `0x873760` (`0x87376e`), called from RunAI `0x6175a0` at `0x61768f` | **Stale. Brain-only clear.** If it is ever 1, AimUpdate does nothing. SUPPORTED. Whether RunAI runs with the AI flag off is UNKNOWN. |
| `+0x10`→`+0x38` | `0x8705ef` | entity index for time | engine | fine |
| `+0x1880` float | `0x870607` | last ability time | brain ability chooser (ASSUMED, SP 11.30-05.38) | stale; only matters inside the 0.5 s window (ASSUMED value) |
| `+0x1892` u16 | `0x870e90` | last ability slot | brain (ASSUMED, symbol map 4.1) | stale; used only in the hold path |
| `+0x320` ptr | `0x870617` | VData: `+0xcb4` ability-aim time, `+0x34c` turn rate, `+0xc6c` aim range (admission `0x868beb`) | spawn | static |
| `+0x1868` ptr | `0x87062f`, `0x870716` | pawn | spawn | engine; null would crash |
| `+0x1870` ptr | `0x870cf3`, `0x870d94` | bot object; `+0x4b98` difficulty record (`+0x48` miss chance, `+0x4c` inaccuracy at `0x82d0ea`) | bot ctor `0x7faf8a` | static per bot |
| `+0xd40`→`+0x48` | `0x5f6000` | current enemy handle | ChooseEnemy (brain) or our `SetEnemy` | ours if nothing else writes it; see risk W4 |
| `+0xe08` scheduler | `0x868c48`, `0x82d7dc` | current schedule id via `0x6f3070` (`[+0x60]`, `[0]`; default `0x183c66820` if none) | brain schedule code | **Stale or IDLE.** Ids `0x183c9a3b8`, `0x183c9a3c0` reject the enemy. Ids `0x183c9a3c8`, `0x183c9a390`, `0x183c9a3a0` can switch the target to a soul orb. SUPPORTED. Names UNKNOWN. |
| `+0x1730` bit 0 | `0x870c27` | Attack held this tick | GunAttack `0x855c46` (brain); cleared by post reset `0x80ec54` (brain path only) | **Stale. Brain-only.** If left at 1, the per-shot error runs every call. |
| `+0xef8` ptr | `0x870df7` | navigator path; node list `+0x68` count, `+0x70` array | NPC init `0x5eae3e`; tasks | used only with no target |
| `+0x176c`, `+0x1740`-`+0x1750`, `+0x17a8`-`+0x17b4` | throughout | AimUpdate's own state | AimUpdate | must be seeded once (§4) |
| origin (`0xe39490`) | `0x87091f`, `0x868bb1` | yaw goal origin; admission distance | engine hierarchy: the brain is spawned with `parentname` = the pawn's handle and `useLocalOffset` = 1 (`0x815704`-`0x81582c`, strings at `0x2a00860` "origin", `0x2b2b828` "parentname", `0x2b2b850` "useLocalOffset") | engine-maintained. That the offset is zero is UNKNOWN. |

### 2.2 Pawn, target, globals

| Object | Read | Writer |
|---|---|---|
| Pawn `+0x10e0` ability component | `0x55d2e0`, `0x54b7f0` (casting or active ability, ASSUMED meaning) | pawn and ability code, engine |
| Pawn eye `0xb91ab0` | `0x870767` | engine |
| Target vfunc `+0x610` aim point, `+0x538` player-pawn test, `+0xcd8`, `+0x1f00` bot back-pointer (`pawn+0x1f00 = bot`, written at `0x7fafbb`) | rows 6, 10b | engine and bot ctor |
| Admission LOS: pawn vfunc `+0x5c8` then `0xc5e4a0(…, enemy, 1)` | `0x868c33`-`0x868c3f` | engine trace |
| AimTargetSource pawn vfunc `+0x648` | `0x82d7cd` | UNKNOWN meaning; non-null enables the orb branch |
| ConVars (§1.3), `RandomFloat` | rows 6, 8, 10b | engine |
| Entity time `0xa1deb0`, frametime `0xa1de10` | rows 2, 10 | engine |

### 2.3 What the target source returns

`AimTargetSource 0x82d7a0`: SUPPORTED.

1. `E = 0` (`0x82d7ad`). If admission `0x868b10(brain)` is true, `E = GetEnemy(brain)`.
2. If pawn vfunc `+0x648` returns null, return `E` (`0x82d7d6`).
3. If the current schedule is one of the three orb ids, pick an orb with `0x823a00(bot, &h, dist2D(E, brain))`. Return the orb if it is valid.
4. Otherwise return `E`.

Admission `0x868b10` is true when an enemy exists and either:

- the ability window is open (`0x868b5f`), or
- the pawn is casting (`0x868b7f`, `0x868b90`), or
- all of these hold: 2D distance from the brain to the enemy is at most `VData+0xc6c` (`0x868c08`), the LOS test passes (`0x868c44`), and the schedule is not one of the two veto ids (`0x868c61`, `0x868c6a`).

**So our enemy is aimed at only if Valve's own range, LOS and schedule rules admit it.** Otherwise AimUpdate takes the no-target branch.

## 3. Signatures

`??` = rel32 or RIP disp32. Each was checked to have exactly one hit in the whole `.text` of both builds. Both hits are at the RVAs listed. SUPPORTED (script `/var/tmp/deadlock-scratch/aim6883/py/sig2.py`).

| Function | RVA 6883 / 6882 | Pattern |
|---|---|---|
| **AimUpdate** | `0x8705d0` / `0x8705d0` | `40 55 57 48 8D 6C 24 B1 48 81 EC E8 00 00 00 80 B9 B8 17 00 00 00 48 8B F9 0F 85 ?? ?? ?? ?? 48 8B 51 10 48 8D 4D 67 48 89 9C 24 08 01 00 00 8B 52 38` |
| UpdateInputCommands | `0x848440` / same | `48 8B C4 48 89 58 08 48 89 68 10 48 89 70 18 57 48 81 EC 90 00 00 00 0F 29 70 E8 48 8D 2D ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 8B F9 33 F6 0F 28 F1` |
| AimTargetSource | `0x82d7a0` / same | `48 89 74 24 18 57 48 83 EC 30 48 8B F1 33 FF E8 ?? ?? ?? ?? 84 C0 74 0B 48 8B CE E8 ?? ?? ?? ?? 48 8B F8 48 8B 8E 68 18 00 00` |
| AimPerturb | `0x82d050` / same | `48 8B C4 48 89 58 10 48 89 70 18 48 89 78 20 55 41 54 41 55 41 56 41 57 48 8D A8 68 FD FF FF 48 81 EC 70 03 00 00 F2 41 0F 10 00 4C 8B F1 80 BD C0 02 00 00 00` |
| Ability-aim angles | `0x8262f0` / same | `40 55 56 41 56 48 8D 6C 24 B9 48 81 EC A0 00 00 00 48 8B F1 4C 8B F2 48 8B 89 68 18 00 00 F2 0F 10 86 A8 17 00 00 48 81 C1 E0 10 00 00` |
| GetEnemy | `0x5f6000` / same | `48 8B 91 40 0D 00 00 33 C9 48 85 D2 74 54 8B 52 48 83 FA FF 74 4C 4C 8B 05 ?? ?? ?? ?? 4D 85 C0` |
| Brain-disabled gate | `0x841270` / same | `40 53 48 83 EC 20 48 8B 05 ?? ?? ?? ?? 48 8B D9 83 78 58 00 0F 8F ?? ?? ?? ?? 80 B9 A0 4B 00 00 00 0F 85 ?? ?? ?? ?? 48 8B 05` |
| Yaw approach | `0x80e9f0` / same | `0F 28 E9 0F 28 E0 0F 2E EA 7A 06 75 04 0F 28 C2 C3 0F 2F D5 0F 28 CA F3 0F 59 E3 F3 0F 5C CD 76 13 0F 2F 0D` |
| Post reset | `0x80ec20` / same | `48 89 5C 24 08 48 89 6C 24 10 48 89 74 24 18 57 41 54 41 55 41 56 41 57 48 83 EC 20 45 33 ED 48 8D 99 C0 17 00 00 4C 89 A9 24 17 00 00 44 89 A9 2C 17 00 00` |

The AimUpdate pattern embeds the offsets `0x17b8`, `0x10`, `0x38`. If Valve moves a field, the pattern breaks. That is deliberate: it fails loudly rather than calling a reshaped function. The full masked bodies of AimUpdate, UpdateInputCommands, AimTargetSource, AimPerturb, ability-aim, the gate and admission are byte-identical between 6882 and 6883 (2311, 660, 389, 1866, 946, 467 and 381 bytes). SUPPORTED.

**Field offsets to verify after each update:** run the pattern match, then check these instructions inside the matched body: `+0x17b8` at entry, `+0x1868` and `+0x176c` near `+0x5f`, and `+0x17a8`/`+0x17ac` at the tail. A mismatch means re-reading the function.

## 4. Proposed call sequence (brain off)

Run once per bot per server tick, on the game thread. That is the same cadence as Valve's bot tick, which matters because the pitch step is per call (row 9). Run it before our usercmd write in `OnProcessUsercmds`, or in a game-frame hook just ahead of it.

| Step | Action | Basis |
|---|---|---|
| 0 | Resolve `bot` (our handle), `brain = [bot+0x4b90]`, `pawn = [brain+0x1868]`. Re-read every tick. Abort if any is null, or if `[brain+0x320]` or `[brain+0x1870]` is null. | SUPPORTED offsets (`0x8574d4`, `0x87062f`, `0x870617`); crash risks C1-C3 |
| 1 | **Seed** on first use, respawn or teleport: write the pawn's current eye angles to `+0x17a8/+0x17ac/+0x17b0`, pitch to `+0x17b4`. Set the wander goal equal to the current offset (`+0x1740 = +0x174c`, `+0x1744 = +0x1750`) so the first roll is clean. Do **not** reseed every tick (view punch would feed back; see run 109). | rows 8-10 |
| 2 | **Enemy**: install our target through `SetEnemy` (Deadworks `NpcSetEnemy`). Read back `[[brain+0xd40]+0x48]`. | ASSUMED path (chapter 00b §2.1); read-back SUPPORTED (`0x5f6000`) |
| 3 | **Clear** `byte [brain+0x17b8] = 0`. | row 1; W1 |
| 4 | **Attack bit**: set `[brain+0x1730]` bit 0 to our fire decision for this tick (1 = apply Valve's per-shot error and miss roll, 0 = none). Leave other bits. | row 10b; W2 |
| 5 | **Guard the no-target branch**: before calling, check that `[brain+0xef8]` is non-null and that its node list holds an entry whose id list contains 0 (the same read as `0x6514e0`: count `+0x68`, array `+0x70`, stride 0x20, inner count `+8`, inner ptr `+0x10`). If not, skip the call and reuse last tick's angles. | C4 |
| 6 | **Call** `AimUpdate(brain)`: `rcx = brain`. Put frametime in `xmm1` for fidelity (unused). A C++ type such as `void (__fastcall*)(void* brain, float dt)` matches. | §1.2 |
| 7 | **Read** pitch `+0x17a8`, yaw `+0x17ac`, roll `+0x17b0` (float degrees, Source convention: positive pitch looks down; yaw wrapped to (-180, 180]). Reject non-finite values. Clamp pitch to ±89. | `0x8092c0` copies the same three |
| 8 | **Check admission**: compare `[brain+0x176c]` to our enemy's handle. If it is -1, Valve rejected the target (range, LOS or schedule); the angles then face the path. Log it, and decide whether to use them. | row 4/11 |
| 9 | **Write** pitch and yaw into the usercmd view angles in `OnProcessUsercmds` (the existing route, `FirstBot.cs:258-261` per chapter 00b). Roll 0. | ASSUMED route, DEMONSTRATED for our own angles in runs 108-134 |

### 4.1 Assumptions and cheapest test for each

Each test is one AI-off match with one controlled bot and a log line per tick, unless stated.

| # | Assumption | Status | Cheapest in-game test |
|---|---|---|---|
| A1 | With the AI flag off, the brain exists and is spawned: `bot+0x4b90`, `brain+0x320`, `+0x1868`, `+0x1870`, `+0xef8` are all non-null. | UNKNOWN | Log the five pointers at spawn and every 10 s. No AimUpdate call needed. |
| A2 | `+0x17b8` is 0, or our clear holds. UpdateMovement sets it, and only RunAI clears it. | UNKNOWN whether RunAI runs AI-off | Log `+0x17b8` per tick, with and without Deadworks `ApplyMovement`. |
| A3 | Our enemy stays in `[+0xd40]+0x48`; nothing re-picks it with the AI off. | UNKNOWN | `SetEnemy` once, read back for 10 s. |
| A4 | The current schedule with AI off is not a veto or orb id. | UNKNOWN | Log `[[brain+0xe08+0x60]]` and compare with `[0x183c9a3b8]`, `[..3c0]`, `[..3c8]`, `[..390]`, `[..3a0]`. |
| A5 | Brain origin equals pawn origin (parent offset 0). Yaw goal depends on it. | UNKNOWN | Log both origins (`entity+0x270 → +0xc8`). |
| A6 | The path guard (step 5) holds whenever the target is absent. | UNKNOWN | Run the guard read only, and count failures per minute. |
| A7 | Calling from our tick hook on the game thread is safe. | ASSUMED | One bot for 60 s, calling AimUpdate every tick; then 12 bots. |
| A8 | The output converges on the target like Valve's. | UNKNOWN | Reuse the `N5_B_AIM_PARITY` receipts: `errorDeg` against a pure-Valve benchmark game. |
| A9 | Game state 7 is not needed inside AimUpdate (only the caller checks it). | SUPPORTED (no `+0xfc` read in `0x8705d0`-`0x870ed7`) | none needed |

## 5. Risks

### 5.1 Could crash the server

| # | Risk | Where | Mitigation |
|---|---|---|---|
| C1 | `pawn` null: `0x55d2e0` is called on `0x10e0`, and `0xb91ab0` on null. | `0x87062f`-`0x870642`, `0x870716` | step 0 |
| C2 | VData `+0x320` null. | `0x87061e` | step 0 |
| C3 | Bot `+0x1870` null when the Attack bit is set. | `0x870cf3`, `0x870d94` | step 0 |
| C4 | **No-target branch null dereference.** If `0x6514e0` returns -1, `rsi = 0`, then `movsd xmm0,[rsi+0x20]`. A null `[brain+0xef8]` also faults inside `0x6514e0` (`[rcx+0x68]`). Valve uses the same unchecked pattern in UpdateMovement (`0x854d8c`) and `0x82ac9e`, so with the brain on it apparently never fails. With the brain off the path may be empty. | `0x870e08`-`0x870e1f` | step 5 |
| C5 | Target where vfunc `+0x538` is true and vfunc `+0xcd8` is true: `rbx` = 0, then `[0x1f00]` is read. Valve's own code; reached only with the Attack bit set and a player-pawn target. | `0x870cdd`-`0x870cea` | set the Attack bit only for hero targets; UNKNOWN what `+0xcd8` is |
| C6 | Stale brain pointer after the bot is kicked or the brain is removed (`0x7fe9ee`). | | re-resolve every tick (step 0) |
| C7 | A call off the game thread races entity and trace state. | | call only from the game-thread hook |
| C8 | A signature hit on a future build whose fields moved. | | patterns embed the offsets; on a miss, disable the call |

### 5.2 Could silently produce wrong angles

| # | Risk | Effect | Mitigation |
|---|---|---|---|
| W1 | `+0x17b8` stuck at 1 | AimUpdate returns at once; angles freeze | step 3; test A2 |
| W2 | Stale `+0x1730` bit 0 | per-shot error and the miss roll every call: jitter, and deliberate misses on human heroes | step 4 |
| W3 | Admission fails (range `VData+0xc6c`, LOS, veto schedule) | target -1; the view turns to the path, not the enemy | step 8 check; test A4 |
| W4 | The brain re-picks the enemy (if gather conditions still run AI-off) | aims at Valve's choice, not ours | test A3 |
| W5 | Orb schedule stale and pawn vfunc `+0x648` non-null | aims at soul orbs | test A4 |
| W6 | Brain origin is not the pawn origin | yaw goal biased | test A5 |
| W7 | Call rate differs from one per tick | pitch speed scales with call count (no dt); yaw does not | step 6 cadence |
| W8 | Pawn casting (`+0x10e0` state) | hold path uses the stale slot `+0x1892`; angles hold or follow the wrong ability | write `+0x1892` with our cast slot and `+0x1880` with now, or accept a hold |
| W9 | Not seeded, or reseeded every tick | a snap from the old yaw, or view-punch feedback (run 109 pitch creep) | step 1 |
| W10 | Per-shot error writes the perturbed angles back into `+0x17a8` | the error carries into the next tick's tracking | Valve's behaviour; keep it for parity |
| W11 | ConVar defaults differ from 0, 0.01 and 0 | wander amplitude differs from the notes | read the ConVar values once at start |

## 6. Side findings

1. **The gate `0x841270` returns 0, which means "run Valve's motor", when byte `bot+0x4ba0` != 0 or ConVar `[0x183c99fc0]+0x58` > 0** (`0x841280`-`0x841291`). This matches spec 2026.11.30-07.00 unknown 1. `+0x4ba0` is a per-bot switch that turns the brain motor ON, not off. SUPPORTED.
2. **With the gate true (brain off), the bot tick builds and posts its own usercmd.** The provider chain `0x824e40` / `0x766650` / `0x8585b0` / `0x845c30`, then `0x8245e0`, `0x856a50`, and the post `0x181beafd0` at `0x857476`. View angles come from `bot+0x492c..+0x4934` (`0x8574bb`). Our `OnProcessUsercmds` write therefore overrides a usercmd that Valve already posted. SUPPORTED, ordering ASSUMED.
3. **`+0x1730` is cleared each tick by post reset `0x80ec20`** (`0x80ec54`). This answers spec 2026.11.30-07.00 unknown 3. SUPPORTED.

## Evidence on disk

Scratch copies and listings (not product files): `/var/tmp/deadlock-scratch/aim6883/` (`aim.asm`, `perturb.asm`, `brainarea.asm`, `py/pe.py`, `py/sig.py`, `py/sig2.py`, `py/cvsite2.py`).
