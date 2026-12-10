**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.24-18.48
**Updated:** 2026.11.24-18.48
**Purpose:** Express USER's clarified goal, player persona, user stories and development approach for further correction.
**Audience:** USER and instances working on this project.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: user-thinking
RM.lifecycle.stage: draft
RM.prov.author: from 2026.11.24-18.26_deadlock-bot-mod-v1_3_codex_servitor_voice-agent|
RM.prov.grounding: USER's voice corrections and agreed terminology in 2026.11.24-18.46_helper_deadlock-bot-glossary.md; user-story phrasing is n3's synthesis for correction
RM.prov.supersedes: 2026.11.24-18.34_user-thinking_deadlock-bot-project.md
```

# Deadlock bot project thinking

**Goal.** Rapidly prototype a rule-based, reactive utility bot for Deadlock custom games. Acceptance rests on lifelike, believable play as defined and validated by an SME and perceived by the end user. Effectiveness at playing and winning is a desirable secondary byproduct. Degenerate strategies must be curtailed even when they improve results.

**Player persona and story.** A Deadlock player seeking human-like teammates or opponents for custom-game practice: “I want to select bot behavior that I perceive as believable for the chosen rank.” Rank names label SME-defined behavior groupings; the bot does not acquire a rank or participate in ranked play. Decision-making and execution are adjustable.

**Development toolchain stories.** As an SME, I want to define the intended behaviors, play with the bot, and describe concerns aloud to a voice agent informed by game state. As a developer, I want timestamped observations linked to game logs so an implementation agent can investigate the cause, make corrections and return a candidate for SME validation.

**How we get there.** Establish the state capture and bot controls needed for a functional prototype. SMEs supply heuristics and estimated utility weights. Agents implement, deploy and start custom matches; the logger captures state while the voice agent records SME concerns. Review annotated logs, identify scoring, heuristic or integration problems, correct and retest. Dataset collection waits until a functional prototype exists; ranked data remains an optional later input. The supplied handoff remains input to assess.
