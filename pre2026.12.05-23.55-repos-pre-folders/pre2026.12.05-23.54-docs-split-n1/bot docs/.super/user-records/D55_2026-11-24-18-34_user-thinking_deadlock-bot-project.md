**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.24-18.34
**Updated:** 2026.11.24-18.34
**Purpose:** State a concise interpretation of USER's Deadlock bot intent, persona, user stories and implementation approach for correction.
**Audience:** USER and instances working on this project.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: user-thinking
RM.lifecycle.stage: draft
RM.prov.author: from 2026.11.24-18.26_deadlock-bot-mod-v1_3_codex_servitor_voice-agent|
RM.prov.grounding: USER's voice discussion and the intent recorded in 2026.11.24-18.30_baf_deadlock-bot-discord-intent.md; persona and user stories are n3's tentative interpretation
```

# Deadlock bot project thinking

Draft interpretation for USER to correct.

**Intent.** Rapid agentic development and prototyping of a rule-based, reactive utility bot for Deadlock custom games. SMEs author, tune and validate its behavior.

**Target persona.** A Deadlock player seeking a useful practice partner with adjustable decision-making and execution. The SME also uses the development loop to turn expertise into bot behavior.

**User stories.** As a player, I want to practice against particular behaviors and adjust how well the bot decides and executes. As an SME, I want to explain problems during play, with my observations connected to the game state so an implementation agent can investigate them.

**Proposed approach.** Establish enough state access and bot control for a useful prototype. SMEs define situations, actions, heuristics and estimated utility weights. Test in custom matches, record state and spoken observations, diagnose problems in scoring, heuristics or integration, then correct and retest. Defer dataset collection until a functional prototype exists. Assess the supplied handoff before adopting its claims or conceptual framework.
