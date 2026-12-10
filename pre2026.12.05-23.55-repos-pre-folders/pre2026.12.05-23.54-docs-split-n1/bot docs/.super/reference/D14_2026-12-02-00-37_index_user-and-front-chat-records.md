**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs
**Created:** 2026.12.02-00.37
**Updated:** 2026.12.03-13.36
**Purpose:** Index of USER's chat records and the voice front's chat record in this package, with the exposure tokens each one holds.
**Audience:** The attending developer who inherits the bot; USER (to decide what stays).
**PII Exposure:** 3
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: index
RM.lifecycle.stage: draft
RM.prov.author: n4 (Claude Sonnet 5.5, bound servitor) for n1; package reviewed by n2, as reported by n1
RM.prov.grounding: headers of each record, pattern scans for emails, paths, addresses and names run by n4 on 2026-12-01; the scan cannot catch a name it does not know
```

# USER and front chat records

Per the exposure flow, nothing here was scrubbed. Residual PII across the package: 3 unique tokens (the first name, two public handles); tokens are listed so the retain-or-substitute call stays USER's. Counts are unique tokens. "Product and service names" (Claude, GPT, Opus, Valve, the framework's own name) are not counted as PII.

## 1. Spoken records (root of this package)

1. [USER voice record](D19_2026-12-01-18-24_baf_user-voice-1128-1130.md): USER's spoken turns to the voice front, 2026-11-28 20:34 to 2026-11-30 13:08, 394 lines, verbatim, with speech-to-text errors as captured (for example the framework name appears under several mis-hearings). Exposure: **PII 0 found** by scan (no email, handle, address or personal name; a word scan of capitalised words showed only ordinary words and product names). Machine 0. A scan cannot prove absence; a read for names by n2 is part of the first-party review.
2. [Front-chat record](D20_2026-12-01-18-24_baf_front-chat-turns-2026-11-30.md): the voice front's chat turns (USER's delegated words and the front's replies) around 12:30 on 2026-11-30, 187 lines, verbatim. Exposure: PII 0 found, machine 0.

## 2. Written records of USER's thinking

[Open the 28 preserved records](../user-records/D18_00_README.md).

All are USER's approach to the problem space as the instances recorded it ("user-thinking") plus one back-and-forth. Dates are 2026-11-24 to 2026-11-30. The two newest, [2026.11.30-13.58_user-thinking_valve-code-yes-brain-benchmark-only](../user-records/D52_2026-11-30-13-58_user-thinking_valve-code-yes-brain-benchmark-only.md) and [2026.11.30-14.16_user-thinking_valve-adoptable-native-cpp](../user-records/D53_2026-11-30-14-16_user-thinking_valve-adoptable-native-cpp.md), are the binding rulings on where Valve's code may be used and are the first two to read.

| File | Exposure tokens |
|---|---|
| `2026.11.24-18.30_baf_deadlock-bot-discord-intent` | PII 2: two public GitHub owner handles inside repository references (Oskar-Sterner, paralin), as the file's own header declares |
| `2026.11.24-21.01_user-thinking_deadlock-meta` | PII 1: the first name of a third party, "{third-party}", on two lines (the provenance tag and the opening paragraph). The file's header says PII 0, which is wrong; per n1's ruling the name survives in this copy and is counted here |
| the other 26 user-thinking files | none found by scan; each header says PII 0 |

Machine exposure in these copies: author paths are already written as `{username}` placeholders. The headers declare 1 machine token each for that placeholder path; the placeholder is not a real path.

## 3. Left out (n1 ruling of 2026-12-01 18:16)

1. `2026.11.24-18.32_usercontent_{third-party}-deadlock-surfacing-handoff.md` and its diagram image: a handoff supplied by a third party whose first name is in the file name. Not copied, and they stay out.
2. Full instance chats (the team's own tmux and session records) are not USER's chats and are not included.
