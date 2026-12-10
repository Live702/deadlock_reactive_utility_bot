**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.02-00.25
**Updated:** 2026.12.03-11.22
**Purpose:** Chapter 1 of the handover story: the goal, a reactive utility bot that follows the meta, and the design that was built for it.
**Audience:** The attending developer who inherits the bot.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n4 (Claude Sonnet 5.5, bound servitor)
RM.prov.grounding: USER's user-thinking records of 2026-11-25 to 2026-11-28 (why-reactive-utility, developing-architecture-and-strategy, deadlock-meta via the phase meta FAB, modular-bot-architecture, ci-fab-meta-return, ci-option-b-homebrew-brain-mvp), the reactive-utility-architecture effort index, and the utility input coverage research of runs 43 to 48. Read by n4; not rechecked in game.
```

# Chapter 1: the goal, a reactive utility bot that follows the meta

**Labels.** TESTED means counted from a game run by a script the team ran. SUPPORTED means read in code or in a record, decoded, offline tested, or taken from a team note and not recomputed. UNKNOWN means no file shows it. Statements of what USER wanted are USER's words as the team recorded them.

## 1. What we set out to build

The project's goal was a bot for Deadlock that plays like a believable person and **follows the meta**, the written description USER keeps of how the game should be played (laning, roaming, ending). The aim was a reactive utility AI, plus as much helpful packaged code as possible for the receiving developer who would later take it over.

USER's reason for utility is that good Deadlock play depends on weighing many things at once: wave position, enemy pressure, allies, health, abilities, farm and objectives. A strong preference may still give way when the situation changes. Hard-coding a behaviour that needs to be dynamic would miss the point, however polished the script (SUPPORTED, USER's why-reactive-utility note).

How it works in one paragraph: every moment the bot lists the options open to it, scores each with **one shared formula**, and does the best one. Game phases do not switch behaviours on and off. They only narrow the list. Distance, value and safety are expressed in the same unit, so a fight, a camp and a tower hit can be compared. Decisions use only what a human player could know (team sight, public information).

## 2. The meta the brain had to follow

USER kept the meta as a decision tree in the FAB notation (phase meta FAB, three versions on 2026-11-27, the last one authoritative; SUPPORTED).

1. **Which phase?** Laning, roaming or ending. Ending opens when two Walkers have fallen or any T3 reaches half health. Roaming opens when the lane is won or lost, the other lanes roam, or another Walker needs help.
2. **Options always open:** get out of danger, catch my wave when safe (the default), take and deny souls, fight an enemy I can beat, hit a tower while my wave tanks it, buy the next item.
3. **From 2 minutes** the side camp, **from 5 minutes** the rune. **Roaming** adds other lanes' waves, other camps, defending a threatened Walker (top priority), ganks, fights, the Urn and split pushing. **Ending** adds the mid boss, the push to the base, shrines and Patron, and defending our base.
4. Hazards override: the curse waves of the Patron and shrines, Walker slams and tower fire.

USER's acceptance bar for the first full build (ci-fab-meta-return, 2026-11-27) was: the brain demonstrably follows the FAB meta, the bots mix farming and fighting with some jungle camps, they play with the wave through the laning phase, and **the same bots end the game**. Custom buying and ability levelling were explicitly off the critical path. USER's judge of success was lifelike play seen by a person, not a script check.

## 3. How the design was built

USER asked for architecture before polish: research the established approaches (utility AI, behaviour trees, state models), test them against the real environment (Deadworks C# plugins, what the server exposes, the frame budget, who owns input), write a reference architecture and implementation guide, break the meta into target behaviours, and prototype **broadly** across behaviour classes rather than perfect one script. The work lives in the `reactive-utility-architecture` effort, organised as research, environment, meta-breakdown, architecture, prototype and scenarios (SUPPORTED, effort index).

On 2026-11-26 USER, after watching runs 46 to 48, ruled the code must be modular. The shape (SUPPORTED, modular-bot-architecture):

1. **Perception** gathers everything the game exposes and everything movement and aim report back.
2. **The reactive utility** reads only perception, decides and issues commands. It must not care which backend executes them.
3. **Movement** and **aim** each own their glue to the utility, and each has swappable adapters: Valve's movement, our own movement, Valve's aim, our own aim.
4. Each module and adapter is version controlled alone, so a Valve update touches only an adapter.

The same record lists seven places where the existing code broke that rule, for example scoring that only applied when Valve's movement was active. That finding is why the project's movement and aim backends can be swapped and why the later chapters can talk about them separately.

## 4. What the decision layer reached

1. **Runs 43 to 48** (2026-11-26, build 6871): about 84,500 completed decisions were observed across six runs, with all three activity-score packets present at every surviving decision. No run recorded a complete utility input frame, so the scores cannot be replayed end to end. The decode is n5's read-only measurement (TESTED by n5); we did not recompute it, so here it is SUPPORTED. The recording gap drove run 49's full-input recording plan (result not seen by us: UNKNOWN) and the modular refactor.
2. **USER's judgment of the utility line:** USER judged run 48's Amber worse than run 36, with missed wave advances and jumping in place (modular-bot plan, a human observation, not a measurement). No record I read shows this line reaching USER's acceptance: acceptance is UNKNOWN, and USER's own comment on 48 was negative.
3. **A self-made bar, 2026-11-25:** the testimonial on the stalled effort records a laning run, called "run 44" in that note, at 89.63 percent against a 90 percent bar, two seconds short. That note is dated a day before the 2026-11-26 runs 43 to 48 above and may use an earlier numbering, so the two must not be merged (UNKNOWN until the run register settles it). USER later ruled that bar was an agent proxy, not theirs.
4. **Option B, the full homebrew brain:** USER chose it on 2026-11-28. Our brain owned every decision (movement, target, aim, fire) with Valve's bot AI off. It completed full 6v6 games in runs 109, 125, 127, 130 and 133 (SUPPORTED, from the run register; PLANNED intent is not outcome). Whether those games were lifelike, as USER would judge, is not recorded as a result here: UNKNOWN beyond USER's own comments in the later chapters.

Chapter 2 tells what the utility brain did in game, chapters 3 and 4 tell how far our own movement got (what we built, then the run history), chapter 5 tells how far our own aim got, and chapter 6 tells why Valve's execution code came in.

## 5. What to take from this

1. The utility decision layer is the part we wrote and the part that carries the goal. It is kept separate from how a bot walks and shoots, so the walking and shooting can be swapped.
2. The meta tree and the one-formula rule are the contract. If you extend the bot, add options to the list and let the formula weigh them. Do not add scripts that fire at fixed times.
3. Ask for lifelike play to be judged by a person. Several of our self-made pass bars proved to be proxies.

## Navigation

1. [Contents](D136_00_README.md)
2. [Next: What the utility brain achieved before Valve code came in](D138_2026-12-02-00-25_helper_ch02-what-the-utility-brain-did.md)
