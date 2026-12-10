**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs
**Created:** 2026.12.02-00.26
**Updated:** 2026.12.03-11.22
**Purpose:** Chapter 7 of the handover story: the exposed layer, Deadworks and the native bridge. What each exposes, what our bot drives through it, and where the limits are.
**Audience:** The receiving developer who inherits the bot.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n7 (Claude Sonnet 5.5, bound servitor) for n1
RM.prov.grounding: team interface chapter and API inventory (metadata and IL dump of the Deadworks DLLs, v0.6.5, build 6883); native-bridge studies and runs 184 to 187 results; handover state and run ledger of this package; USER rulings of 2026-11-30 13:58 and 14:16 and USER voice of 2026-12-01 23:10
```

# Chapter 7. The exposed layer: Deadworks and the native bridge

**Labels.** **TESTED**: counted from a game run by a script the team ran, on a named run or build. **SUPPORTED**: read in code or in a record, decoded, checked offline, or taken from a team note and not recomputed here. **UNKNOWN**: no file in our records shows it. Where USER decided something, it is written "USER judged" or "USER ruled".

## 1. Why this chapter exists

Chapter 6 gave the reason the final system uses Valve's bot: our own aim and movement were judged too slow to get right, and our tests of them were fairly bad (USER judged). That leaves a practical problem. Valve ships no bot API for the dedicated server. Everything our code does to Valve's bots goes through two layers someone else or we built on top of the game: **Deadworks**, a plugin host that gives C# code hooks and wrappers around the server, and the **native bridge**, our own C++ library that calls a few of Valve's routines directly. This chapter says what each layer exposes, which parts our bot uses, how Valve's aim and movement are driven through them, and where the limits and the USER gates sit.

## 2. What Deadworks is, and what it hands us

Deadworks (version 0.6.5 on build 6883) is a native host plus a managed (C#) API. A plugin overrides virtual methods; the host calls them. Our bot is one such plugin. (SUPPORTED: assembly metadata and IL dump of the deployed DLLs, in the team interface chapter and API inventory.)

1. **Callbacks.** 33 plugin callbacks. Ours override the frame tick, startup and unload, the per-player input command hook (the plugin can read and rewrite a player's commands), the ability-attempt hook (block or force a button), damage and modifier events, entity created and deleted, hero-initialised, transmit checks and client console commands. SUPPORTED.
2. **Bot wrappers.** Add a bot hero; read or flip the match-wide AI switch; get a bot pawn's brain handle; set and read a bot's lane; a managed helper that fills an input command to walk a bot toward a point. SUPPORTED.
3. **Brain and NPC wrappers.** Order the bot to a point (a move order like the engine's debug go command), stop it, set its enemy, set a named schedule, read its running schedule and enemy; and a call that fills an input command by walking the bot along the brain's own path. SUPPORTED.
4. **Engine queries.** Nav mesh (nearest point, path, area, random point) and physics traces. These are the engine's, not Valve's bot navigator. SUPPORTED.
5. **Schema and raw pointers.** Typed views of Valve's class layouts by name, plus raw entity pointers. We read Valve's brain state through schema names where they exist and, where they do not, at offsets decoded from the server library (chapter 8). Reads only; the source has no raw memory writes. SUPPORTED.
6. **Plain server facilities.** Console commands, convars, named game events, entity outputs. SUPPORTED.

One interface matters for the "no Valve decision layer" ruling and is not used: a callback that fires when Valve's brain picks a schedule and lets the plugin replace the pick. Whether it fires for hero bots as well as troopers is UNKNOWN.

## 3. What the layer cannot do

1. **No per-bot goal API.** The bot convars are global. None picks a bot's goal or target. SUPPORTED.
2. **Orders go through Valve's scheduler.** Our move order enters Valve's schedule machinery as a forced-go. While Valve's AI is on, the brain can drop or override it. TESTED: in run 170 (567 s) Valve overwrote our move about 47 ms after each order (per the run ledger, SUPPORTED as a team note). Earlier brain-off runs recorded the scheduler choosing its own schedule in 3 to 13 percent of samples when a forced move failed (SUPPORTED, team brain-off chapter).
3. **Setting the enemy does not stick.** The wrapper's own documentation says the brain re-picks its enemy every think. Effect on our bots: UNKNOWN beyond that note.
4. **No aim, fire-decision or purchase entry.** There is no wrapper that says "aim at this". Aim is inside the brain's per-tick command builder. Purchase had no working route with the AI off (TESTED failure, runs 110 to 112, from the team's brain-off chapter).
5. **Hooks in Valve's code are not ours to add.** Deadworks hooks what it hooks. Anything beyond is native work (section 5).

## 4. How our bot drives Valve's movement and aim through the exposed layer

There are three arrangements in the history. Only the first is the one in the control runs.

1. **Control line (Delegation).** Our decision layer picks a goal; our adapter turns it into a native move order; Valve's navigator and movement code carry it out; Valve's native aim and fire run as they do for any Valve bot. Path: observer, replica control, delegated movement, goal adapter, then the order call on the bot's brain. Our plugin leaves the input command from Valve untouched in this mode. SUPPORTED (code; commit 40a1370, control line). Run results are in the ledger: control runs 162 to 183, last completed run 183 (3f7f431, 622.6 s), with the movement jank bars still failing in 182 (TESTED, n2, n9, n7 scorers). **This line keeps Valve's AI on, which USER's 2026-11-30 rulings call drift for bots our code controls** (SUPPORTED, handover state).
2. **Standalone path follower (AI off).** With the AI switched off, our plugin walks a bot to a point with the managed input helper, or follows the brain's path after one move order. The earlier option B games (runs 109, 125, 127, 130, 133) completed full 6v6 games this way, but used our own pathing and aim (TESTED, run register). Our aim motor in this family is a reconstruction of Valve's aim from a decoded model, with our own priors and a deliberate error-resampling divergence (SUPPORTED, code read); it is neither the earliest from-scratch aim nor the later exact native reconstruction.
3. **Native bridge (brain off, Valve's routines called directly).** Described next.

## 5. The native bridge

The bridge is our C++ library behind one execution interface, loaded by a small C# loader, with Deadworks left unchanged (SUPPORTED, native-bridge determination). It exists to call Valve's own execution routines without Valve's brain deciding, which is what USER's rulings allow. The plan excluded any homebrew aim or movement controller (USER excluded it with reason, 2026-11-30).

1. **Aim.** The bridge calls Valve's per-tick aim update with the brain not ticking, supplying our target. TESTED in run 184 (bridge, AI off, 12 seats, 600 game seconds): the aim routine ran 402,889 times with no fault, output yaw within 0.01 degrees of our target at the 90th percentile, no abort or fault rows. TESTED in run 186 (pure-Valve bots, our code only observing): the pitch the bridge settled on, about 70 units above the target's origin, is Valve's own (Valve's median 70.4). The gap is tracking, not aim point: Valve's bots fight in motion (median yaw error 2.2 degrees, 15.9 percent of samples settled); the bridge's bots stood still facing still targets, so the 97.5 percent settled figure is not a like-for-like win.
2. **Movement.** Not as direct. Driving Valve's navigator without the brain's schedules was studied and recorded as blocked (navigator-direct study; SUPPORTED). In run 184 the bridge moved all 12 seats with Valve's brain off using move orders; every order arrived except the one in flight at game end, and nothing leaked (TESTED, run 184).
3. **Our reconstructions of Valve's routines.** The aim update and the movement step functions were rebuilt in C++ and checked against Valve's original compiled code offline: 197,838 of 197,838 completed aim calls exact; movement step functions 1,000,000 scenarios with 0 mismatches (TESTED offline, not in a game; n3 strict raw-bit equality re-run). In game, run 187 (pure-Valve bots, our movement copy only observing) matched Valve's movement axes on 427,636 of 428,152 commands (99.88 percent), axes only, not full input parity (TESTED). These sit on branches outside the control line.
4. **Costs.** Run 184 ran at 0.50 of real time against 0.93 for run 185; the likely cause is console logging of about 810 rows per game second, which is INFERRED, not isolated (SUPPORTED, run results). The view also snapped to the floor on target acquisition in 1,219 applied commands (TESTED, run 184). Run 187 ran at 0.567 of real time.

## 6. Limits and USER gates

1. **Native code in the server process and hooks into Valve's libraries are a USER gate.** The plan listed them as decisions needed; the record shows the aim comparison runs were held until USER answered yes or no on swapping an import slot and placing a jump at the start of the aim routine. No answer is on file (SUPPORTED, status log; handover state item 3.2).
2. **Calling Valve internals by signature** is the same gate, steps 3 to 5 of the plan.
3. **Build coupling.** Everything native is pinned to builds 6882 and 6883 and refuses to run elsewhere (SUPPORTED, version guard; TESTED probe in run 183 read 6883).
4. **Purchases with the AI off, per-bot targets, and the navigator without the scheduler** have no working route today.
5. **Whether Valve's aim is correct with the brain not ticking in full fights** is not closed: run 184 had fire off and bots standing still. UNKNOWN for moving combat.

## 7. What to take from this

The exposed layer is enough to let our decision layer choose goals and let Valve's movement and aim carry them out (the control line, TESTED but failing its jank bars), and enough for a bridge that makes Valve's aim obey our target with the brain off (TESTED, one smoke run). It is not enough, today and without native work, to run Valve's navigator or purchases brain-free. The native work is built, proven offline and partly in game, and waits on USER for the hooks.

---
[Previous: 6. Why Valve's code is used at all](D132_2026-12-02-00-25_helper_ch06-why-valve-code.md) | [Contents: 00_README.md](D130_00_README.md) | [Next: 8. What the decompilation work gave us](D133_2026-12-02-00-25_helper_ch08-what-the-decompilation-gave-us.md)
