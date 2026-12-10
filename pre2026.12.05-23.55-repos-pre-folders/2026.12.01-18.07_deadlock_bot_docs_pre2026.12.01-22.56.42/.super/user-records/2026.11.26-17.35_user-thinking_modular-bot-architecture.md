**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.26-17.35
**Updated:** 2026.11.26-17.35
**Purpose:** Record USER's modular bot architecture (perception, reactive utility, movement and aim modules with swappable adapters), the research behind it, and the current code's violations.
**Audience:** n1, n2 and every agent who designs or refactors the bot; USER for review.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: user-thinking
RM.lifecycle.stage: decision
RM.prov.author: from 2026.11.24-18.11_deadlock-bot-mod-v1_1_claude_command_deadlock-bot-mod|
RM.prov.grounding: USER voice 2026.11.26 about 17.21-17.34, after runs 46-48 on 6871; n1 code read of 615372d; n2 executor and sensing inventories 17.22.14 and 17.30.18
```

# Modular bot architecture

## Why this came up
USER watched runs 46 to 48 on 6871. Swapping Amber's walking backend (delegation to Valve, against our own movement executor) visibly changed the bot's decisions, not just its walking.

The code confirms why: the reactive utility branches on which backend is active, and some of its inputs are sensed inside the adapters. USER paused all scoring and build work to correct the architecture first.

## USER's architecture (paraphrased; verbatim fragments quoted)

**1. Perception module.**
- It gathers everything available from the game state. "All perception would go to the perception module."
- It also receives the updates the movement and aim modules report: progress, arrival, blocked, firing outcomes.

**2. Reactive utility module.** It reads only from perception, decides, and issues commands. It does not care which backend executes them.

**3. Movement module and aim module.**
- Each owns its own glue to the utility: schemas, state and the intent translation.
- Each has adapter submodules that can be swapped: the Valve movement adapter, our movement executor, the Valve aim adapter, our homebrew aim.
- "If we chose to use homebrew aim, we'd stop using the aim adapter. The aim adapter is one submodule of aim."
- Most of each module should not change when Valve ships a new build. Only the adapter should.

**4. Version control per module,** so the utility, perception, aim and movement modules and each adapter can be tracked and swapped independently.

**5. Pushback is welcome** where something isn't functional.

### n1's one point of degree (shared with USER at 17:28)
The utility may consume backend **capabilities and outcomes** as plain values that every backend reports: expected hit rate, arrived, stalled, refused. It never branches on backend **identity**.

## Research (best practice)
- **Layering.** Game-AI literature separates **perception, decision and action execution**. The CogBots architecture adds a controller that coordinates components without depending on how each one is implemented, for modularity and reuse. Utility systems are the decision layer and plug into a game's inputs and outputs.
- **Unreal Engine's AI** follows the same split: a Perception component writes to a Blackboard; a Behavior Tree (the decision layer) reads it; a separate PathFollowing component executes movement.
- **C#.** The matching pattern is **ports and adapters** (hexagonal architecture, Cockburn 2005). The core owns interfaces (ports); infrastructure classes implement them (adapters); configuration or dependency injection selects the adapter, so the core never changes. It also allows testing the core without a live server.
- **Language.** Deadlock itself is C++ (Source 2). C# is the plugin language of the Deadworks framework, which hosts .NET in the server. It is not a Valve practice.

### Sources
- [Lightweight agent-based game AI architecture](https://core.ac.uk/works/153571186)
- [CogBots architecture (arXiv 1307.3195)](https://arxiv.org/pdf/1307.3195)
- [Utility system (Wikipedia)](https://en.wikipedia.org/wiki/Utility_system)
- [AI Perception in Unreal Engine](https://dev.epicgames.com/documentation/unreal-engine/ai-perception-in-unreal-engine)
- [UPathFollowingComponent](https://dev.epicgames.com/documentation/unreal-engine/API/Runtime/AIModule/UPathFollowingComponent)
- [Hexagonal architecture (Wikipedia)](https://en.wikipedia.org/wiki/Hexagonal_architecture_(software))
- [Ports and adapters in practice with .NET](https://dev.to/rafaeljcamara/ports-and-adapters-architecture-hexagonal-architecture-in-practice-with-net-1ibe)

## Where the current code (615372d) violates it

**The utility branches on the executor** (n2, 17.22.14; 7 leaks). For example:
- the net-damage position scoring is delegation-only (`PositionValue.cs:10`);
- so are the goal-commitment and hold-penalty terms.

**Sensing happens inside the adapters and feeds the utility** (n2, 17.30.18). The two real leaks:
- the aim adapter re-admits the focus target and writes it back into the utility's target list (`NativeAim.cs:19-28`);
- the utility's route-danger scoring reads our movement executor's private route progress (`Structures.cs:34-39`).

**An in-range check gates the activity score.** `InPrimaryRange`, computed from the current self and target positions and the weapon range during planning and target refresh, gates the PressureStructure opportunity (`LeashingNativeController.cs:219`). That's part of why tower push never wins. Correction, 17:44: n1 first described this as coming from the firing proof; n3 caught it.

## Next steps (proposed; awaiting USER)
1. **A design doc for the four modules and their ports.** n4's interface draft is the starting point: `2026.11.25-23.37_effort_native-bot-reuse/2026.11.26-17.25_spec_utility-executor-interface.md`, with n7's aim review.
2. **A version-control layout** in which each module and each adapter has its own directory and its own history.
3. **A refactor plan** that moves the leaks in order: the 2 sensing leaks first, then the executor branches.
4. **The held fixes** (the tower and trade scoring, the push deadlock, the jump fix) are re-targeted onto the module boundaries afterwards.

## USER lifts the hold (18:31)
> "You may remove the hold, uh, just complete the work once N2 is done with the implementation refactor."

n1's reading:
- Execute the plan, `2026.11.26-17.40_plan_modular-bot-refactor.md` with section 4a, in its step order once n2 marks it final. That includes step 0: the offline replay tool plus the one 8-minute recording run.
- Brief decisions (a) and (b) were not answered explicitly, so the recommended defaults apply until USER says otherwise:
  - **(a1)** keep Valve aim, with its limits declared, and fix target choice;
  - **(b1)** an n3 roster card per run.
