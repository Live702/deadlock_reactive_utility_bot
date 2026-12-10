**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.24-18.30
**Updated:** 2026.11.24-18.30
**Purpose:** Record how the Deadlock bot idea developed among USER and two collaborators over a group chat, 2026.11.21 to 2026.11.24, and where it landed.
**Audience:** Any instance on this root working the Deadlock bot effort, and USER.
**PII Exposure:** 2 (public GitHub owner handles in two repository references: Oskar-Sterner, paralin)
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: baf
RM.lifecycle.stage: &&&tbd&&&
RM.prov.author: from 2026.11.24-18.11_deadlock-bot-mod-v1_1_claude_command_deadlock-bot-mod|, on USER's "baf" over a pasted group-chat transcript, 2026.11.24
RM.prov.grounding: USER-pasted group-chat transcript, 2026.11.21-20.29 to 2026.11.24-16.28; not verbatim, condensed per consideration
```

# Deadlock bot: group-chat baf, 2026.11.21 to 2026.11.24

Participants are named by role, not by handle. **USER** is the owner of this root. **C1** is the collaborator who started the group and wrote the surfacing handoff. **C2** is the collaborator who built the first proof of concept. **SME-L** is a modded-server operator added to the group on 2026.11.24. **SL** is a contact at Statlocker.

## Idea under development

A bot for Deadlock custom (private) matches that serves as a human-like training partner, with adjustable decision-making and execution.

## Considerations

1. **Prior art for multi-agent development.** C2 pointed at ChatDev (arXiv 2307.07924), agents in communicating roles across a waterfall. It frames the agent workforce, not the bot.
2. **Notation.** USER glossed EBNF as Extended Backus–Naur Form, the data-shape notation FAB uses.
3. **The AI model.** USER proposed reactive utility AI: available actions are scored and re-scored as the game state changes (reference: The Shaggy Dev, "An introduction to Utility AI", YouTube 78AcS_0lQSM). C2 independently arrived at "utility system".
4. **C2's first reading of the goal (2026.11.22).** Human-like training partners with controllable execution. That needs an understanding of what makes players effective, the ability to reproduce skill levels and playstyles (movement included), and simple non-learned baselines. C2 flagged the risk that there may not be enough data to get any baseline.
5. **USER's restatement (2026.11.22), which became the intent.** Rapid agentic development and prototyping of a rule-based (reactive utility) custom-match bot, whose behavioural patterns, game states and decision heuristics are authored, tuned and validated by an SME. USER would avoid anything that needs a dataset to be collected or curated until a functional prototype exists. This answers C2's data risk by sidestepping it.
6. **The primary open issue.** What Deadlock exposes through Source 2 for bot control and game-state capture. Dota 2 had a rich bot-scripting API (Valve developer wiki, Dota Bot Scripting); what Deadlock offers was unknown.
7. **Candidate surfacing layers.** USER listed the Deadworks environment (github Oskar-Sterner/deadworks-environment; deadworks.net command database; docs.deadworks.net server features) and the official Deadlock forums. C2 added Modlock (github paralin/modlock).
8. **The dev flow.** USER proposed a human-in-the-loop, agent-driven loop. It is drawn in `target-development-flow.png` at this root: an implementation agent fixes, the build deploys, a custom match starts, the SME plays against the bot while a logger agent hooks the match, a game-state-aware voice agent records the SME's concerns, and an implementation agent reviews the annotated logs for root causes. Those causes are classed as utility weights and thresholds, heuristics, or Source 2 integration.
9. **First proof of concept (C2, 2026.11.23).** A small set of TypeScript files on Modlock. There are two bots, one friendly and one opposing; the friendly one finds the opponent and fires two shots, with logging, plus a started `policy.ts`. C2 chose Modlock for momentum and has not yet written a Modlock-versus-Deadworks trade-off. C2 described it as vibe-coded, inspected by eye and demonstrated in-game.
10. **Surfacing handoff (C1, 2026.11.23).** C1 had Codex map what Deadworks surfaces and wrote a handoff, "Deadlock Bot Surfacing Handoff" (a 7 KB markdown file, not in this root), which C1 has not yet checked against its sources. C1 sees the conceptual framework for effective bots as the more important work, but as moot until surfacing is shown to be sufficient.
11. **C2's next steps (2026.11.23).** Stop firing on loss of line of sight, reacquire the target when it leaves cover, and fire again. Then define overextending in code, have one bot overextend and the other punish it. Then list "lifelike" capabilities as dials.
12. **Outside expertise.** C1 played on SME-L's modded server and raised the bot interest; SME-L joined the group 2026.11.24. C2 contacted SL, who is interested in Stockfish-style modelling.
13. **Repository.** C2 owns the proof-of-concept GitHub repo; USER accepted the collaborator invite on 2026.11.24.

## Resolution

1. **Intent, as USER stated it:** rapid agentic development and prototyping of a rule-based (reactive utility) Deadlock custom-match bot, with behavioural patterns, game states and decision heuristics authored, tuned and validated by an SME.
2. **Decided:** a utility-AI, rule-based design, with no dataset work before a prototype.
3. **Built:** a two-bot find-and-shoot proof of concept on Modlock.
4. **Open:** whether Modlock or Deadworks surfaces enough for bot control and state capture; the trade-off between the two; the conceptual framework for effective bots; C1's handoff, unverified and not in this root; whether SME-L will take part.
