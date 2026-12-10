**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-14.16
**Updated:** 2026.11.30-14.16
**Purpose:** Record USER's goal that the bot be written as native C++ in Valve's own style, on Valve's infrastructure, so Valve could adopt it with minimal vetting.
**Audience:** Every instance designing or building the Deadlock bot.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: user-thinking
RM.lifecycle.stage: working
RM.prov.author: from 2026.11.24-18.11_deadlock-bot-mod-v1_1_claude_command_deadlock-bot-mod|
RM.prov.grounding: USER voice in n3 chat 2026.11.30 about 14:20-14:35, read verbatim from the Codex thread
```

# Valve-adoptable native C++

## Goal (USER's words, 2026.11.30)

"My inherent desire here is to produce code that is as similar to the code that Valve ships as possible so that Valve can simply take our code, right, and implement it on their side with very little due diligence, right? If I could write the code in C plus plus exactly the way Valve does, right? In a way that Valve would perfectly accept with no with as low a bar as possible for vetting, right? Utilizing as much of the infrastructure as they've already written, Right. That would be my goal."

## The design this rules out, and the one it asks for

USER, same session: "Taking, trying to co-opt Valve's brain, Right. Inside of their native C plus plus code is itself nonsensical, right? What I told you to do was replicate their C plus plus code either in our C sharp in a way that would call their underlying methods, Right? Or, to extend their C, C plus plus code, Right, such that we have hooks in their C plus plus code to homebrew call what we need."

So: Valve's brain is not steered or co-opted. Our decision logic replaces it, and calls Valve's execution code (navigator, locomotion, aim, fire, cast, buy) directly, either from C# through bindings or from native C++ added beside Valve's DLLs. The preferred end state is native C++ that reads like Valve's own code and reuses Valve's existing infrastructure.

## Method

USER re-centred on the containment-and-interfaces diagram (8031, diagrams/a-containment-interfaces.svg): boxes by execution environment and memory owner, every arrow naming the interface it crosses, an arrow with no interface being effectively hacking. USER may finish the engineering first and work back to fuller documentation afterwards.

## Open authority

Adding native code, hooks into Valve's DLLs or Deadworks patches was asked of USER at 05:08 and is not yet answered. This goal depends on it.

See also [[2026.11.30-13.58_user-thinking_valve-code-yes-brain-benchmark-only]].
