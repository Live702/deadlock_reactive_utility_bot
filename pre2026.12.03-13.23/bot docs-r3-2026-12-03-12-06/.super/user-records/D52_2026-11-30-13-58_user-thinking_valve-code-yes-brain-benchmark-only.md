**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-13.58
**Updated:** 2026.11.30-13.58
**Purpose:** Record USER's ruling that Valve's execution code may be reused but Valve's brain may run only as a benchmark after the replica directive.
**Audience:** Every instance working on the Deadlock bot, and reviewers of its documentation and runs.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: user-thinking
RM.lifecycle.stage: decision
RM.prov.author: from 2026.11.24-18.11_deadlock-bot-mod-v1_1_claude_command_deadlock-bot-mod|
RM.prov.grounding: USER voice in n3 chat 2026.11.30 about 12:35-12:45; USER typed to n1 2026.11.30 about 13:10
```

# Valve's code yes, Valve's brain only as a benchmark

## Ruling

Valve's code and Valve's brain are different things. Valve's execution code, for movement, aiming, firing, ability casting and buying, is undifferentiated heavy lifting that we want to use. We may call it directly, or decompile it and write analogous code that drives the same process in the engine. Valve's brain is the decision layer: gathering conditions, selecting schedules, sequencing tasks, choosing enemies, deciding to buy or cast. It is low value to us and causes behaviour our reactive utility engine did not request. It stays off. A Valve routine may be used only when the brain is not its caller.

The core objective is to decouple movement and aim, and the execution of casting and buying, from the brain, so that our reactive utility engine decides everything.

After the replica directive of 2026.11.28 (2026.11.28-12.52_user-thinking_valve-brain-replica.md), Valve's brain was to be used only for benchmarking: pure-Valve reference games and the shadow comparison of our replica. USER, 2026.11.30: "any use of the brain post decompilation effort/direction to bring the implementation into our code was drift. the brain was only to be used for benchmarking post that directive."

## USER's words, 2026.11.30 (voice, via n3)

"We're fine, we don't care if we're using Valve's code. We're actually happy, our intent is to utilize Valve's code, right? Or to decompile and utilize analogous code, right, that drives some process in engine, right? What we are not happy to do is leave the brain running."

"We're trying to decouple the implementations of movement and aim from the brain. That is a critical and fundamental objective."

## What follows from it

Any mode that keeps the native AI on so that the brain decides for bots our code is meant to control is drift. That includes REPLICA_CONTROL as built, which requires the native AI on and yields decisions back to the brain. Documentation must say, for each execution piece, how it runs with the brain off, whether calling it re-engages the brain, and what has been tested.
