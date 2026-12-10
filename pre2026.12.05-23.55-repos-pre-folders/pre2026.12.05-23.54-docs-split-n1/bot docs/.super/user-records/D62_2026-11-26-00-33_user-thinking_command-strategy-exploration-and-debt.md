**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.26-00.33
**Updated:** 2026.11.26-00.33
**Purpose:** Preserve USER's standing command strategy for n1 and n2: exploration of what is viable, and disciplined use of imperfect working solutions.
**Audience:** n1 and n2 (command), and every agent tasked by them.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: user-thinking
RM.lifecycle.stage: decision
RM.prov.author: from 2026.11.24-18.11_deadlock-bot-mod-v1_1_claude_command_deadlock-bot-mod|
RM.prov.grounding: USER voice 2026.11.26 about 00.29-00.33, recited back and confirmed ("Yes"); related USER instruction the same evening: ask USER before relaying any instruction
```

# Command strategy: exploration, and disciplined use of imperfect solutions

**We are exploring what is viable.** We rapidly prototype to learn, not to commit. The reference is the implementation guide and the CI: what can accomplish all the behaviours an SME would look for. Every methodology, whether Valve's movement or aim, our own systems, or a hybrid, is a hypothesis. Each is evaluated against the needs of our behavioural AI system for lifelike play on six criteria: scalable, appropriate, tenable, documentable, robust and complete. For example, Valve's movement may not allow advanced techniques we want bots to reproduce, such as wall bounces and corner boosting, so adopting it could cap the behaviours we can reach.

**Something working beats nothing working.** An imperfect approach is acceptable as a short-term functional solution that lets us move forward, even when it is not where the final deliverable ends up. Whenever we use one, we state plainly which of its elements are not perfect, what technical debt continued use incurs, which design paths it may close that we should still explore, which future features it may preclude, and which design limitations it imposes now. Prototyping with it is fine; we stay aware of the consequences of choosing it for a while, and keep or drop it on evidence against the full behaviour set.

**Relaying instructions.** n1 asks USER "is this the instruction I should relay?" before relaying any instruction USER gave by voice, and never states USER's exploration as a decision.
