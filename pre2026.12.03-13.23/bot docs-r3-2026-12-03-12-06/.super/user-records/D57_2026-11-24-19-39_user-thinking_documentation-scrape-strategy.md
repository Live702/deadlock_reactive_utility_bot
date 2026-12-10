**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.24-19.39
**Updated:** 2026.11.24-19.39
**Purpose:** Capture USER's documentation discovery strategy before defining or researching individual bot capabilities.
**Audience:** USER and agents investigating Deadlock's native interfaces and possible integration layers.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: user-thinking
RM.lifecycle.stage: draft
RM.prov.author: from 2026.11.24-18.26_deadlock-bot-mod-v1_3_codex_servitor_voice-agent|
RM.prov.grounding: USER's voice instructions on native API exposure first, nearest Source 2 precedent for gaps, and strategy before an initial informal scrape
```

# Documentation scrape strategy

We want to understand how Valve makes Deadlock's game state and behavior available before choosing the structure of our bot framework. Our bots will read structured game state and execute game actions through available interfaces. The documentation approach should keep our eventual implementation close to Valve's own objects, terminology and orchestration.

1. **Start with what Valve exposes in Deadlock.** Read available official documentation and examine relevant game-provided interfaces, schemas, configurations and scripts. Establish what is exposed, where it runs, and how it is called. Preserve native names, types and relationships.

2. **Trace integration layers to their underlying mechanisms.** Where Modlock, Deadworks or another community source supplies an interface or explanation, identify what it exposes and which native mechanism it uses. Keep the framework's interface distinct from Valve's interface.

3. **Backfill gaps from the nearest relevant Source 2 implementation.** Choose precedents by engine version, subsystem and behavior being investigated. Different questions may have different closest precedents. Community discussion and practitioner accounts can help locate those precedents and explain undocumented behavior; retain the supporting source and seek direct evidence where possible.

4. **Make assumptions visible.** Our working premise is that Valve's established implementation patterns can support a reasonable provisional model where Deadlock documentation is silent. Record the precedent and reasoning. Distinguish direct Deadlock evidence, inference from another implementation, and unresolved questions. A plausible inherited pattern remains an inference until confirmed in Deadlock. Record source dates and versions without treating age alone as proof of incompatibility.

5. **Organize around implementation questions.** A high-level research gives the map of available interfaces and remaining gaps. Focused low-level guides later explain one task in one environment: the relevant objects, state queries or controls, invocation sequence, example and verification. Avoid designing substitute structures before understanding the native ones.

This document is the starting strategy for discussion. Next, clarify USER's expectations for the first quick scrape. That initial pass is reported in chat without requiring a research file; its findings guide the scope of later documentation.
