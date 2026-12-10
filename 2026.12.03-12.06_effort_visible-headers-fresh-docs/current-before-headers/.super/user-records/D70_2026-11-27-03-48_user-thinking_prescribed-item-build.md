**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.27-03.48
**Updated:** 2026.11.27-03.48
**Purpose:** Record USER's prescribed item build. Every bot hero buys it, in the same order, left to right.
**Audience:** Every instance building or reviewing the bot purchase port.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: user-thinking
RM.lifecycle.stage: decision
RM.prov.author: from 2026.11.24-18.11_deadlock-bot-mod-v1_1_claude_command_deadlock-bot-mod|
RM.prov.grounding: USER image in n3 chat 2026.11.27 about 03:45 (in-game build guide, "Mid Game (L>R)"), and USER voice at about 03:47: "This is the build that you would apply to these heroes. Every hero would buy the same build in the same order left to right for these items."
RM.trace.derives: 2026.11.27-03.22_user-thinking_deadlock-phase-meta-fab.md
```

# Prescribed item build

Every bot hero buys this build in the same order, left to right, top row first. It replaces the interim use of Valve's native Infernus guide. Each item becomes a purchase candidate under the [phase meta](D68_2026-11-27-03-22_user-thinking_deadlock-phase-meta-fab.md) buy rule once the hero's unspent souls reach its cost.

The source image is the "Mid Game (L>R)" section of an in-game build guide. Its note reads: "Toxic and Shredder, then Duration, Exposure, Rend".

| Order | Item | Tier |
|---|---|---|
| 1 | Extra Spirit | I |
| 2 | Extended Magazine | I |
| 3 | Improved Spirit | II |
| 4 | Spirit Lifesteal | II |
| 5 | Mystic Vulnerability | II |
| 6 | Toxic Bullets | III |
| 7 | Spirit Shredder | II |
| 8 | Titanic Magazine | III |
| 9 | Healbane | II |
| 10 | Superior Duration | III |
| 11 | Escalating Exposure | IV |
| 12 | Spirit Rend | III |
| 13 | Debuff Reducer | II |
| 14 | Spirit Resilience | III |
| 15 | Spiritual Overflow | IV |
| 16 | Boundless Spirit | IV |
| 17 | Leech | IV |
| 18 | Spirit Burn | IV |
| 19 | Spellbreaker | IV |

The names are transcribed from the image. The purchase port must map each one to its native item name on the current build, and it must report any name that does not resolve rather than substituting another item.
