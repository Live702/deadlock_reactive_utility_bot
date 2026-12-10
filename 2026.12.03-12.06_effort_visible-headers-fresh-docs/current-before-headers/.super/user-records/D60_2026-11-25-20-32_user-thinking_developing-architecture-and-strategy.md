**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.25-20.32
**Updated:** 2026.11.25-20.32
**Purpose:** Preserve USER's approach to researching, developing and testing an architecture that can support the whole bot project.
**Audience:** USER and agents planning, implementing or reviewing the architecture effort.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed Author root path required by the header interface)

```tags
RM.doc.kind: user-thinking
RM.lifecycle.stage: draft
RM.prov.author: from 2026.11.24-18.26_deadlock-bot-mod-v1_3_codex_servitor_voice-agent|
RM.prov.grounding: USER's 2026.11.25 voice instructions on architecture, research, broad prototyping and analysis against the meta
```

# Developing architecture and strategy

Think architecturally about the whole system before committing substantial effort to individual behaviors. Understand where the project is going, research the relevant foundations, and develop a reference architecture that can carry the project forward or provide a sound starting position. This work belongs in a timestamped effort folder at root, where the research, design, prototype and analysis can be considered together.

Research established approaches to reactive utility, behavior trees, state models, theory of mind, and the data science of deriving initial weights from heuristics or preferences. Cross-check the findings against our actual environment: Deadworks C# plugins, available native observations and controls, perception constraints, the server frame budget and input ownership. Distinguish established techniques, what is feasible here, and questions that still need investigation.

Use that understanding to write an end-to-end reference architecture and implementation guide. Describe how decisions are modeled, what the bot must perceive and remember, and the schemas, interfaces and methods the components need. Address utility scoring, the amount of retained state, transition determinism, commitment, reconsideration, interruption and exit handling. The guide should make it possible to implement the design efficiently in this environment.

Break down the [meta](D58_2026-11-24-21-01_user-thinking_deadlock-meta.md), including its [roaming clarification](D59_2026-11-25-00-28_user-thinking_deadlock-roaming-rules.md), into target behaviors and the situational awareness needed to produce them. Cross-check each against the architecture. Prototype broadly across the behavior classes so their interactions expose gaps early. Avoid spending hours perfecting an isolated script before discovering whether its design can support the rest of the game.

Build a repeatable way to analyze the prototype against the meta. Create narrow scenarios that isolate particular circumstances and reveal why a decision occurred, alongside integrated play that shows how behaviors interact. Develop a pipeline for finding and evaluating weights by behavior set, adjusting them incrementally and checking effects on other behaviors. Use those results to expose problems in the architecture as well as in individual values, then revise and repeat. Keep the [reactive utility rationale](D61_2026-11-25-20-32_user-thinking_why-reactive-utility.md) and lifelike-play objective in view throughout.
