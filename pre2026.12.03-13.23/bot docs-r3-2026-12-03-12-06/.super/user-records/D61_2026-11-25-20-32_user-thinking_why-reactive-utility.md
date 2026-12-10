**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.25-20.32
**Updated:** 2026.11.25-20.32
**Purpose:** Preserve USER's architectural rationale for reactive utility and the roles of state, behavior trees and heuristics.
**Audience:** USER and agents designing, implementing or reviewing the Deadlock bot.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed Author root path required by the header interface)

```tags
RM.doc.kind: user-thinking
RM.lifecycle.stage: draft
RM.prov.author: from 2026.11.24-18.26_deadlock-bot-mod-v1_3_codex_servitor_voice-agent|
RM.prov.grounding: USER's 2026.11.25 voice discussion and corrections; research context explicitly distinguished below
```

# Why reactive utility

We center this project on reactive utility because believable Deadlock play requires decisions that change with context. Wave position, enemy pressure, allied support, health, abilities, farm and objectives shift together, and the bot has to weigh their combined effect. Our objective is an intelligent, reactive and engaging bot whose decisions and behavior adapt dynamically to the changing game state, following the [Deadlock meta](D58_2026-11-24-21-01_user-thinking_deadlock-meta.md).

Reactive utility provides a way to compare competing actions and positions as that context changes. A preference can be extremely strong without becoming an unconditional instruction. The decision must remain sensitive to the other considerations that make an activity more or less desirable. Hard-coding a behavior that fundamentally needs to be dynamic misses the architectural objective; polishing that script does not establish the utility model we need.

State and behavior trees are compatible with this approach. State records what the bot is doing and the context it needs to continue. Behavior trees can organize execution and subordinate decisions. Every state can have a rethink and an exit hook, allowing the bot to reconsider, leave cleanly and preserve relevant memory. The architecture must determine how commitment, interruption and transitions work within the actual game's capabilities. Stateful behavior need not mean being locked into an activity.

How heuristics might help initialize utility weights remains an open research question. They could generate provisional examples or preferences for a fitting pipeline. [Data programming](https://proceedings.neurips.cc/paper/2016/hash/6709e8d64a5f47269ed5cea9f625f7ab-Abstract.html) supports generating noisy training signals from domain heuristics, while [preference learning](https://ijcai.org/proceedings/2016/314) provides methods for inferring utility functions from comparisons. These support investigating the components; they do not establish that the proposed pipeline will work for Deadlock. This possibility does not change the rule-based runtime objective in the [project thinking](D56_2026-11-24-18-48_user-thinking_deadlock-bot-project.md).

The resulting architecture must be judged against the meta and SME review of lifelike play. A script passing an agent-created mechanical check is insufficient evidence that this objective has been achieved.
