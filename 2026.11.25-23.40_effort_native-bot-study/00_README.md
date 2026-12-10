# Native bot study effort

Opened 2026.11.25-23.40 on USER's voice direction (about 23.37-23.39): "Why don't we start there? Start with a multi-tiered approach on the existing bots, starting with research on what API or methods are exposed, or that the Deadlock team has talked about, or that appear in the mod community. If you can't find anything on that, proceed to decompilation. Spin this up in parallel by spawning two additional servitors to do this work, in parallel to the other work. This work should be contained in an effort."

Goal: reuse Valve's native Deadlock bot combat (targeting, aiming, firing, last hits) where possible, so that our reactive utility decides WHERE and WHAT and native code does the shooting, instead of hand-writing all targeting.

## Tiers
1. `tier1-api-research/` (n7): every exposed API, method, cvar, command, schema field and native entry point for Valve's bots: Deadworks and Modlock surfaces, docs.deadworks.net, Valve and Deadlock team statements, the mod community (GitHub, Reddit, wikis), convar and schema dumps, and Dota 2 bot-framework ancestry. Output: a typed research doc listing what can STEER or CALL the native brain, each item with its source and status (established, unverified, absent).
2. `tier2-decompilation/` (n8): only for what Tier 1 cannot answer. Read-only static reverse engineering of the ISOLATED copy of the server binary (`bot/server`, never the live Steam install). Locate the bot brain through RTTI and class names, vtables and cvar references, and map its think, target-selection, aim and fire routines. Tool downloads are proposed to n1 first.
3. `baseline-runs/` (n5, with n2's safety conditions): a research-mode run with native AI ON, recording how Valve's bots aim, pick targets, last-hit and leash.

## Rules
Isolated server copy only; never modify the live install. Native AI ON only in the explicit research mode. No firewall changes. Read-only analysis of binaries. Findings go to n1 and n2, and n1 relays them to USER.

**SUPERSEDED 2026.11.25-23.42:** the canonical effort is ../2026.11.25-23.37_effort_native-bot-reuse/ (created first by n3, holding the first results). This folder is kept for history; all new work goes there.
